//variables globales del documento
var txt_hgi_Documento_Transaccion;
var txt_hgi_Documento_Tercero;
var txt_hgi_Documento_Dependencia;
var txt_hgi_Documento_Tercero_RefCia;
var txt_hgi_Documento_Bodega = '0';
var txt_hgi_Documento_Pedido;
var txt_hgi_Documento_Bodega_D;
var txt_hgi_Documento_Ccosto;
var txt_hgi_Documento_SubCcosto;
var txt_hgi_Documento_CboDocumentoClase;
var txt_hgi_Documento_transaccion_ref;
var txt_hgi_Documento_FormasPagoDIAN;
var txt_hgi_Documento_Sucursal;
var txt_hgi_Documento_Cuotas;
var txt_hgi_Documento_IntervaloCuotas;
var txt_hgi_Documento_NotasDIAN;
var txt_hgi_Documento_CptoDocAdicional;
var txt_hgi_Documento_Transaccion_Pedido;

var documento_idControlProducto = "";
var documento_detalle_activo = {};
var documento_detalle_pendiente = [];
var Datos_F5_SaldosLotes = [];
var Datos_F4_Producto = [];
var Datos_F4_Lotes = [];
var Datos_F4_Tallas = [];
var Datos_F4_Color = [];
var Datos_F4_FormaPago_DocPos = [];
var Datos_F4_Banco_DocPos = [];
var index_pago;

var consecutivoProducto = 0;
var documento_detalle_modificado = false;

var Documento_Indice = 100;
var Documento_Banco_Pago_Indice = 2000;
var documento_productos = [];

var AlmacenDocumentos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: documento_productos,
});

var guardando_detalle_en_proceso = false;

//Variables del formulario
var UltimoDocumentoConsultado = "";
var txt_hgi_Documento_idSeguridad = "";
var txt_hgi_Documento_fecha = new Date().toDateString();
var txt_hgi_DocRef = "0";
var txt_hgi_Documento = "";
var txt_hgi_Documento_Plazo = "0";
var txt_hgi_Documento_Descuento = "0";
var txt_hgi_Documento_Moneda = "0";
var txt_hgi_Documento_fecha_vence = new Date().toDateString();
var txt_hgi_Documento_fecha1 = new Date().toDateString();
var txt_hgi_Documento_fecha2 = new Date().toDateString();
var txt_hgi_Documento_fecha3 = new Date().toDateString();
var txt_hgi_Documento_fecha4 = new Date().toDateString();
var txt_hgi_documento_observaciones = "";
var txt_hgi_Documento_PorIntereses = 0;
var txt_hgi_documento_totales_manuales = 0;
var txt_hgi_Documento_Vendedor = "0";
var txt_hgi_Documento_Puntos = 0;
var txt_hgi_Documento_Puntos_Redimir = 0;
var configuracion_transaccion_documento = {
    configuracion_transaccion_documento: 0,
    fecha_inicial_periodo: txt_hgi_Documento_fecha,
    existencia: false,
    control_existencias: 0,
    tipo_movimiento: 0,
    costo: false,
    control_costo: 0,
    cantidad_minima: 1,
    valida_precio_minimo: false,
    det_mostrar_costo: false,
    det_capturar_costo: false,
    det_valida_cantidad: false,
    det_cantidad_minima: 0,
    det_mostrar_valordesc: false,
    det_mostrar_pordesc: false,
    det_mostrar_sucursal: false,
    det_mostrar_ccosto: false,
    det_mostrar_subccosto: false,
    banco_en_pos: false,
    encabezado_maneja_bodega: false,
    encabezado_maneja_bodega_d: false,
    encabezado_maneja_pedido: false,
    encabezado_pedido_transaccion: "",
    encabezado_captura_cartera: false,
    encabezado_cartera_predeterminada: false,
    encabezado_maneja_sucursal: false,
    encabezado_maneja_ccosto: false,
    encabezado_maneja_Subccosto: false,
    encabezado_totales_manuales: false,
    encabezado_maneja_Vendedor: false,
    encabezado_maneja_terceroRfcia: false,
    encabezado_cartera_mancuotas: false,
    //impuestos_incluidos: false,
    defecto_doc_adicional: "",
    defecto_tercero: "",
    defecto_Clase: "",
    defecto_FPAnticipos: "",
    defecto_bodega: "",
    defecto_bodega_d: "",
    defecto_centro_costo: "",
    defecto_sub_centro_costo: "",
    defecto_sucursales: "",
    defecto_transaccion: "",
    defecto_forma_de_pago: "",
    defecto_concepto_doc_adicional: "",
    mensaje_control_rangos: "",
    ObservacionTercero: ""
};
var documento_maneja_consecutivo = false;
var txt_hgi_Documento_Referencia1 = "";

var DocumentosPagosPos_Storage = [];

var AlmacenDocumentosPagosPos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: DocumentosPagosPos_Storage
});

var
    Datos_DocumentosPago_Fecha,
    Datos_DocumentosPago_F_Pago,
    Datos_DocumentosPago_Banco,
    Datos_DocumentosPago_Pago,
    Datos_DocumentosPago_Diferencia,
    Datos_DocumentosPago_Observaciones;

var detalle_pagoPos_en_blanco = {
    Cambio: "0",
    Pagado: "0",
    pago: [{
        "IdSeguridad": "",
        "IntTransaccion": "",
        "IntDocumento": "",
        "IdRegistro": "",
        "IntForPago": "",
        "StrBanco": "0",
        "StrDocref": "",
        "IntValor": 0,
        "StrTransref": "0",
    }]
};

var guardando_doc_pago_en_proceso = false;
var valor_cambio = 0;

var opciones_btndian = [
    //{ id: 1, name: "Enviar", icon: "check" },
    { id: 2, name: "XML", icon: "file" },
    { id: 3, name: "PDF", icon: "exportpdf" },
];

var opciones_btndian2 = [
    { id: 1, name: "Enviar", icon: "check" },
];

//Objeto para saber en que fila esta el usuario
var detalle_documento_actual = {
    "IdSeguridad": ""
}

// Datos producto vacío
var detalle_en_blanco = {
    habilitar_documento: true,
    detalles: [{
        "StrProducto": "",
        "StrDescripcion": "",
        "IntGratis": 0,
        "IntBienCubierto": 0,
        "IntCantidad": configuracion_transaccion_documento.det_cantidad_minima,
        "IntValorUnitario": 0,
        "IntValorUnitarioSin": 0,
        "IntValorTotal": 0,
        "IntValorIva": 0,
        "IdSeguridad": "",
        "IntValorDescuento": 0,
        "IntVrImpuesto1": 0,
        "IntVrImpuesto2": 0,
        "IntPorDescuento": 0,
        "CantidadMaxima": 0,
        "StrSucursal": "0",
        "StrCCosto": "0",
        "StrSubCCosto": "0"
    }]
};

var txtDocumento_Lista_Transacciones = "";
var txtDocumento_Numero_Documento = "";
var fecha_inicio = new Date().toDateString();
var fecha_fin = new Date().toDateString();
var txt_hgi_Filtro_Documento_Tercero = "";

var prod_maneja_lote = true;
var crea_maestro_documento = false;

//Variables defecto parametros generales
var Documento_tipoIdentificacion_defecto = 0;
var Documento_tipoPersona_defecto = "1";
var Documento_regimenVentas_defecto = 1;
var Documento_emailFE_tercero_defecto = '';
var Documento_emailFE_tercero_requerido_defecto = false;
var Documento_direccion_tercero_defecto = '';
var Documento_direccion_tercero_requerido_defecto = false;
var Documento_telefono_tercero_defecto = 0;
var Documento_telefono_tercero_requerido_defecto = false;
var Documento_tipotercero_tercero_defecto = '';
var Documento_ciudad_tercero_defecto = '';
var Documento_vendedor_tercero_defecto = '';

// Variables modal crear tercereo
var Datos_Tercero_Codigo_Doc,
    Datos_Tercero_Dv_Doc,
    Datos_Tercero_Nombre_Doc,
    Datos_Tercero_PApellido_Doc = "",
    Datos_Tercero_SApellido_Doc = "",
    Datos_Tercero_PNombre_Doc = "",
    Datos_Tercero_SNombre_Doc = "",
    Datos_Tercero_NombreCom_Doc = "",
    Datos_Tercero_Direccion_Doc,
    Datos_Tercero_StrTelefono_Doc,
    Datos_Tercero_TipoPersona_Doc,
    Datos_Tercero_TipoIden_Doc,
    Datos_Tercero_RegimenV_Doc,
    Datos_Tercero_TipoTercero_Doc,
    Datos_Tercero_Vendedor_Doc,
    Datos_Tercero_Ciudad_Doc,
    Datos_Tercero_EmailFE_Doc;

var bandera_vr_unitario = false;

var GrupoValidarTercero = "GrupoValidarTercero";

//Controlador de consulta de documentos
app.controller('DocumentosConsultaController', function DocumentosConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvDocumentos, SrvTransacciones, SrvConceptosNotasDIAN, SrvConceptosDocAdicionalDIAN, SrvDocumentosElectronicos, SrvParametrosAno, SrvTerceros) {

    var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
    if (lista_modulos != undefined || lista_modulos != null) {

        for (var i = 0; i < lista_modulos.length; i++) {
            if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                break;
            }
        }

    }

    txtDocumento_Lista_Transacciones = "";
    txtDocumento_Numero_Documento = "";
    fecha_inicio = new Date().toDateString();
    fecha_fin = new Date().toDateString();

    var now = new Date().toDateString();
    sessionStorage.removeItem("DocEdit");

    //Tercero
    CargarListaLookup("/api/Terceros/Obtener?valida_permiso=false", "Filtro_Documento_Tercero", "Tercero", "StrIdTercero", "StrNombre", 4);
    $("#Filtro_Documento_Tercero").dxLookup({
        label: "Tercero",
        tabIndex: 4,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_Filtro_Documento_Tercero = e.value;
        },
    });

    // Fecha Inicial
    $("#Documento_Consulta_FechaInicial").dxDateBox({
        label: "Fecha Inicial",
        value: now,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            fecha_inicio = new Date(data.value).toDateString();
            $("#Documento_Consulta_FechaFinal").dxDateBox({ min: fecha_inicio });
        }

    });

    // Fecha Final
    $("#Documento_Consulta_FechaFinal").dxDateBox({
        label: "Fecha Final",
        value: now,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            fecha_fin = new Date(data.value).toDateString();
            $("#Documento_Consulta_FechaInicial").dxDateBox({ max: fecha_fin });
        }

    });

    //Carga de transacciones
    SrvTransacciones.ObtenerPorTipo(1).then(function (datos) {
        var DocumentosDatosTransacciones = function () {
            return new DevExpress.data.CustomStore({
                loadMode: "raw",
                key: "Codigo",
                load: function () {
                    return JSON.parse(JSON.stringify(datos));
                }
            });
        };



        $("#filtros_Documento_Transaccion").dxDropDownBox({
            dropDownOptions: { width: 500 },
            label: "Transacción",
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



                    $("#filtros_Documento_Transaccion").dxDropDownBox({
                        buttons: [{
                            name: "btnaceptar",
                            location: "before",
                            options: {
                                icon: "check",
                                type: "default",
                                visible: true,
                                onClick: function () {

                                    var dropDownBoxInstance = $("#filtros_Documento_Transaccion").dxDropDownBox("instance");
                                    dropDownBoxInstance.close();

                                    // Aquí obtenemos la configuración actual de los botones
                                    var buttons = dropDownBoxInstance.option("buttons");

                                    // Buscamos el botón específico y actualizamos su propiedad visible
                                    buttons.forEach(function (button) {
                                        if (button.name === "btnaceptar") {
                                            button.options.visible = false;
                                        }
                                    });

                                    // Actualizamos la configuración de los botones
                                    dropDownBoxInstance.option("buttons", buttons);
                                }
                            }
                        }]
                    });



                });

                return $dataGrid;
            }
        });


        $("#Documento_Consulta_FechaInicial").dxDateBox({ value: new Date().toDateString() });
        $("#Documento_Consulta_FechaFinal").dxDateBox({ value: new Date().toDateString() });
    });


    $("#filtros_Documento_NumeroDocumento").dxNumberBox({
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
            $rootScope.ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Tercero);

            var filtros = {
                transacciones: (txtDocumento_Lista_Transacciones == undefined || txtDocumento_Lista_Transacciones == "") ? "" : txtDocumento_Lista_Transacciones,
                fecha_inicio: new Date(fecha_inicio).toDateString(),
                fecha_fin: new Date(fecha_fin).toDateString(),
                documento: (txtDocumento_Numero_Documento == undefined || txtDocumento_Numero_Documento == "") ? "" : txtDocumento_Numero_Documento,
                tercero: (txt_hgi_Filtro_Documento_Tercero == undefined || txt_hgi_Filtro_Documento_Tercero == "") ? "" : txt_hgi_Filtro_Documento_Tercero
            };
            var filtrojson = JSON.stringify(filtros);
            sessionStorage.setItem("Filtro_Documentos", filtrojson);
        }
    };


    $scope.ButtonOptionsLimpiarFiltro = {
        icon: "clearformat",
        tabIndex: 6,
        onClick: function (e) {
            sessionStorage.removeItem("Filtro_Documentos");
            $("#filtros_Documento_Transaccion").dxDropDownBox({ value: "" });
            $("#Filtro_Documento_Tercero").dxLookup({ value: "" });
            txtDocumento_Lista_Transacciones = "";
            $("#filtros_Documento_NumeroDocumento").dxNumberBox({ value: "" });
            $("#Documento_Consulta_FechaInicial").dxDateBox({ value: new Date().toDateString() });
            $("#Documento_Consulta_FechaFinal").dxDateBox({ value: new Date().toDateString() });

        },
        onInitialized: function (e) {
            setTimeout(function () {
                $('div[data-dx-button="ButtonOptionsLimpiarFiltro"]').prop('title', 'Limpiar Filtros');
            }, 1000);
        }
    };



    //Obtener lista de documentos
    $rootScope.ObtenerDocumentos = function (Transacciones, f_inicio, f_fin, Documento, Tercero) {
        SrvDocumentos.ObtenerGeneral(Transacciones, f_inicio, f_fin, Documento, Tercero).then(function (Documentos) {
            EliminarDoc = Documentos.Eliminar;
            EditarDoc = Documentos.Editar;
            AgregarDoc = Documentos.Ingresar;
            Documentos = Documentos.Datos;
            $("#ListagridDocumentos").dxDataGrid({
                "export": {
                    enabled: true,
                    fileName: "Documentos",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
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
                //paging: {
                //	pageSize: 10000
                //},
                //pager: {
                //	showPageSizeSelector: true,
                //	allowedPageSizes: [10000, 15, 20],
                //	showInfo: true
                //},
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
                                $rootScope.ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Tercero);
                            }
                        }
                    },
                        {
                            location: "after",
                            widget: "dxButton",
                            visible: AgregarDoc,
                            options: {
                                icon: "add", elementAttr: { title: "Nuevo" },
                                onClick: function () {
                                    $("#lbl_documento_ultimo_documento").text('');
                                    Set_Documento_Transaccion('');
                                    txt_hgi_Documento = "";
                                    $("#txtDocumento").val('');
                                    LimpiarDocumentoIngreso();
                                    //LimpiarDocumento();
                                    DocumentosIrAGestion();

                                    // Enfocar por defecto lista Transacciones
                                    var indexTransaccion = $("#Documento_Transaccion").dxLookup("instance").option().tabIndex;
                                    indexTransaccion = indexTransaccion - 1;
                                    envia_foco_al_siguiente_campo(indexTransaccion);
                                }
                            }
                        })
                },
                onContentReady: function (e) {
                    if (AgregarDoc) {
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
                        $("#ListagridDocumentos").dxDataGrid("instance").refresh();
                    }
                }
                , onCellPrepared: function (options) {
                    var fieldData = options.value,
                        fieldHtml = "";
                    try {

                        if (options.column.dataField == "IntTotal" || options.column.dataField == "IntValor" || options.column.dataField == "IntSubtotal" || options.column.dataField == "IntDDescuento" || options.column.dataField == "IntVrImpuesto1" || options.column.dataField == "IntIva" || options.column.dataField == "IntNeto" || options.column.dataField == "IntRetFte") {
                            if (fieldData != undefined) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }
                    } catch (err) {
                    }

                }
                , columns: [
                    {
                        caption: "Gestión",
                        width: 100,
                        showInColumnChooser: false,
                        cellTemplate: function (container, options) {

                            ///***********************************************************************


                            ///***********************************************************************
                            if (options.data.tipo_documento > 0) {
                                if (options.data.tipo_documento == 6) {
                                    var linkPDF = (options.data.url_compraelec != null && options.data.url_compraelec != "") ? '<a style="margin-left:10px; display: inline-block; cursor:pointer;" title="Imprimir" class="icon-file-pdf" title="ver PDF"></a>' : "";
                                } else {
                                    //var linkPDF = (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF != "") ? '<a style="margin-top:-15px; margin-left:10px; display: inline-block;"   href="' + options.data.facturae.StrRutaPDF + '" target="_blank"; class="icon-file-pdf" title="ver PDF"></a>' : ""
                                    var linkPDF = (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF != "" && options.data.facturae.IntEstado == 300) ? '<a style="margin-left:10px; display: inline-block; cursor:pointer;" title="Imprimir" class="icon-file-pdf" title="ver PDF"></a>' : "";
                                }
                            } else {
                                var linkPDF = '<a style="margin-left:10px; display: inline-block; cursor:pointer;" title="Imprimir" class="icon-file-pdf" title="ver PDF"></a>';
                            }


                            //var linkXML = (options.data.facturae.StrRutaXML != null && options.data.facturae.StrRutaXML != "") ? '<a style="margin-top:-15px; margin-left:10px; display: inline-block;"   href="' + options.data.facturae.StrRutaXML + '" target="_blank"; class="icon-file-xml" title="ver XML"></a>' : ""
                            var linkXML = (options.data.facturae.StrRutaXML != null && options.data.facturae.StrRutaXML != "" && options.data.facturae.IntEstado == 300) ? '<a style="margin-left:10px; display: inline-block; cursor:pointer;"    class="icon-file-xml" title="ver XML"></a>' : ""

                            try {
                                EditarDoc = (EditarDoc == true || EditarDoc == "visibility") ? "visibility" : "hidden";
                            } catch (e) { }


                            try {
                                EliminarDoc = (EliminarDoc == true || EliminarDoc == "visibility") ? "visibility" : "hidden";
                            } catch (e) { }


                            $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                                .append(
                                    $("<a style='scale: 1.2; text-decoration: none; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                        elementAttr: { title: "Ver" },
                                        onClick: function () {
                                            sessionStorage.setItem("DocEdit", options.data.IdSeguridad);
                                            $rootScope.EditarDocumento();
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                                )
                                //.append(
                                //	$("<a style='scale: 1.2; display: inline-block; text-decoration: none; margin-right:10px; visibility:" + EditarDoc + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                //		elementAttr: { title: "Editar" },
                                //		onClick: function () {
                                //		    sessionStorage.setItem("DocEdit", options.data.IdSeguridad);
                                //		    $rootScope.EditarDocumento();
                                //		}
                                //	}).removeClass("dx-button dx-button-normal dx-widget")
                                //)
                                //.append(
                                //	$("<a style='scale: 1.2; display: inline-block; text-decoration: none; visibility:" + EliminarDoc + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                //		elementAttr: { title: "Eliminar" },
                                //		onClick: function () {
                                //		    LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDocumento, options.data.IdSeguridad);
                                //		}
                                //	}).removeClass("dx-button dx-button-normal dx-widget")
                                //)
                                .append(
                                    $(linkPDF).dxButton({
                                        elementAttr: { title: "Vista Previa" },
                                        onClick: function () {
                                            if (options.data.tipo_documento > 0) {
                                                if (options.data.tipo_documento == 6) {
                                                    $("#wait").show();
                                                    $.ajax({
                                                        url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosElectronicos/ObtenerRutaAdquriente',
                                                        type: 'POST',
                                                        data: {
                                                            IntDocumento: options.data.documento,
                                                            IntDocRef: options.data.IntDocRef,
                                                            StrTercero: options.data.StrTercero,
                                                            IntTransaccion: options.data.StrTransaccion
                                                        },
                                                        headers:
                                                        {
                                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                                        },
                                                        success: function (datos) {
                                                            //Abrimos url del archivo
                                                            window.open(datos);
                                                            $("#wait").hide();
                                                        },
                                                        error: function (error) {
                                                            $("#wait").hide();
                                                            LoadSwalBasic('error', 'Proceso', error.responseJSON, 'btn btn-danger', 'Aceptar');
                                                        }
                                                    });
                                                } else {
                                                    if (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF) {
                                                        //window.open(options.data.facturae.StrRutaPDF);

                                                        $.ajax({
                                                            url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosElectronicos/ObtenerURLArchivo',
                                                            type: 'POST',
                                                            data: {
                                                                id_transaccion: options.data.StrTransaccion,
                                                                doc_idSeguridad: options.data.facturae.IdSeguridad,
                                                                url_archivo: options.data.facturae.StrRutaPDF,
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

                                                    } else {

                                                        if (options.data.IdSeguridad == null) {
                                                            LoadSwalBasic('error', 'Proceso', "Documento sin Id de Seguridad", 'btn btn-danger', 'Aceptar');
                                                        } else {
                                                            SrvDocumentosElectronicos.ObtenerDocumento(options.data.IdSeguridad, options.data.StrTransaccion).then(function (data) {
                                                                if (data.Ruta_Plataforma != "No se encontró una configuración para el ambiente y la versión solicitados.") {
                                                                    window.open(data.Ruta_Plataforma + "/Views/ReportDesigner/ReportViewer.aspx?Documento=" + data.Documento + "&Configuracion=" + data.Configuracion);
                                                                } else {
                                                                    LoadSwalBasic('error', 'Proceso', "Debe configurar un ambiente en la transacción", 'btn btn-danger', 'Aceptar');
                                                                }
                                                            });
                                                        }
                                                    }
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
                                                            id_seguridad: options.data.IdSeguridad,
                                                            tipo_documento: options.data.tipo_transaccion,
                                                            codigo_transaccion: options.data.StrTransaccion,
                                                            numero_documento: options.data.documento
                                                        });
                                                    }
                                                });
                                            }

                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                                ).append(
                                    $(linkXML).dxButton({
                                        onClick: function () {
                                            $.ajax({
                                                url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosElectronicos/ObtenerURLArchivo', type: 'POST',
                                                data: {
                                                    id_transaccion: options.data.StrTransaccion,
                                                    doc_idSeguridad: options.data.facturae.IdSeguridad,
                                                    url_archivo: options.data.facturae.StrRutaXML,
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
                        caption: "Documento",
                        dataField: "IntDocumento",
                        dataType: "string",
                    }, {
                        caption: "Doc. Ref",
                        dataField: "IntDocRef",
                        dataType: "string",
                        visible: false
                    }
                    , {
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
                        caption: "Total",
                        dataField: "IntTotal",

                    }, {
                        caption: "Valor",
                        dataField: "IntValor",

                        visible: false
                    },
                    {
                        caption: "Sub total",
                        dataField: "IntSubtotal",

                        visible: false
                    },
                    {
                        caption: "Descuento",
                        dataField: "IntDDescuento",

                        visible: false
                    },
                    {
                        caption: "Imp. Consumo",
                        dataField: "IntVrImpuesto1",

                        visible: false
                    },
                    {
                        caption: "Impuesto2",
                        dataField: "IntVrImpuesto2",
                        visible: false
                    },
                    {
                        caption: "Iva",
                        dataField: "IntIva",

                        visible: false
                    },
                    {
                        caption: "Neto",
                        dataField: "IntNeto",

                        visible: false
                    },
                    {
                        caption: "RetFte",
                        dataField: "IntRetFte",

                        visible: false
                    }


                ]

                //Totales
                , summary: {
                    totalItems: [
                        {
                            column: "IntTotal",
                            summaryType: "sum",
                            displayFormat: "{0}",
                            customizeText: function (data) {
                                return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
                            }
                        },
                        {
                            column: "IntValor",
                            summaryType: "sum",
                            displayFormat: "{0}",
                            customizeText: function (data) {
                                return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
                            }
                        },
                        {
                            column: "IntSubtotal",
                            summaryType: "sum",
                            displayFormat: "{0}",
                            customizeText: function (data) {
                                return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
                            }
                        }, {
                            column: "IntDDescuento",
                            summaryType: "sum",
                            displayFormat: "{0}",
                            customizeText: function (data) {
                                return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
                            }
                        },
                        {
                            column: "IntVrImpuesto1",
                            summaryType: "sum",
                            displayFormat: "{0}",
                            customizeText: function (data) {
                                return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
                            }
                        },
                        {
                            column: "IntVrImpuesto2",
                            summaryType: "sum",
                            displayFormat: "{0}",
                            customizeText: function (data) {
                                return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
                            }
                        },
                        {
                            column: "IntIva",
                            summaryType: "sum",
                            displayFormat: "{0}",
                            customizeText: function (data) {
                                return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
                            }
                        },
                        {
                            column: "IntNeto",
                            summaryType: "sum",
                            displayFormat: "{0}",
                            customizeText: function (data) {
                                return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
                            }
                        },
                        {
                            column: "IntRetFte",
                            summaryType: "sum",
                            displayFormat: "{0}",
                            customizeText: function (data) {
                                return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
                            }
                        }
                    ]
                }

            });

            //Se valida nuevamente porque el proceso se ejcuta mas rapido que la carga del tercero, por lo que se hace una segunda validación al terminar de cargar los datos del filtro
            if (sessionStorage.getItem("Filtro_Documentos") != undefined) {
                //Consulta la información guarda en cache
                var datos = JSON.parse(sessionStorage.getItem("Filtro_Documentos"));
                if (datos.tercero != "") {
                    try {
                        $("#Filtro_Documento_Tercero").dxLookup({ value: datos.tercero });
                        //Set_Filtro_Documento_Tercero(datos.tercero);
                    } catch (e) {

                    }
                }
            }


        });
    }

    if (sessionStorage.getItem("Filtro_Documentos") != undefined) {
        //Consulta la información guarda en cache
        var datos = JSON.parse(sessionStorage.getItem("Filtro_Documentos"));
        $rootScope.ObtenerDocumentos(datos.transacciones, datos.fecha_inicio, datos.fecha_fin, datos.documento, datos.tercero);

        setTimeout(function () {

            txtDocumento_Lista_Transacciones = datos.transacciones;
            $("#filtros_Documento_Transaccion").dxDropDownBox({ value: datos.transacciones });
            $("#Documento_Consulta_FechaInicial").dxDateBox({ value: new Date(datos.fecha_inicio).toDateString() });
            $("#Documento_Consulta_FechaFinal").dxDateBox({ value: new Date(datos.fecha_fin).toDateString() });
            $("#filtros_Documento_NumeroDocumento").dxNumberBox({ value: datos.documento });
            if (datos.tercero != "") {
                try {
                    $("#Filtro_Documento_Tercero").dxLookup({ value: datos.tercero });
                    //Set_Filtro_Documento_Tercero(datos.tercero);
                } catch (e) {

                }
            }
        }, 1000);
    } else {
        //Consultar con la fecha actual por defecto
        $rootScope.ObtenerDocumentos("", new Date().toDateString(), new Date().toDateString(), "", "");
    }



    //Eliminar Documento
    function EliminarDocumento(IdSeguridad) {
        SrvDocumentos.Eliminar(IdSeguridad).then(function (data) {
            $("#lbldocumento_existencia").text("");
            $("#lbldocumento_disponible").text("");

            try {
                if (data != "" && data != undefined) {
                    LoadSwalBasic('error', 'Proceso', data, 'btn btn-danger', 'Aceptar');
                }
            } catch (e) {
                //Se coloca esta validación ya que no siempre llega esta propiedad
            }
            $rootScope.ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Tercero);
        });
    }

    //Ajuste Inventario Documento
    function AjusteDocumento(IdSeguridad) {

        SrvDocumentos.AjusteDocumento(IdSeguridad).then(function (data) {

            DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
            $("#txtDocumento").val(data.IntDocumento);
            txt_hgi_Documento = data.IntDocumento;
            txt_hgi_Documento_idSeguridad = data.IdSeguridad;
            ConsultarDetalleProductos(data);
        });

    }


});

var ValidarGestionDocumentoDetalle = "ValidarGestionDocumentoDetalle";
var formImprimirDocsLote = "formImprimirDocsLote";
var Muestra_BtnDian = false;

//Controlador de gestión del documento(Crear, Editar)
app.controller('DocumentosGestionController', function DocumentosGestionController($scope, $routeParams, $rootScope, $location, SrvComboTabla, SrvDocumentos, SrvTransacciones, SrvUsuarios, SrvConceptosNotasDIAN, SrvConceptosDocAdicionalDIAN, SrvDocumentosElectronicos, SrvProductos, SrvTerceros, SrvOpcionesPorUsuario) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));
    var AplicacionCodigo = JSON.parse(sessionStorage.getItem("AplicacionCodigo"));
    Muestra_BtnDian = false;

    if (AplicacionCodigo == 26) {
        imagen_de_carga = false;
        SrvOpcionesPorUsuario.ConsultarPorCodigo('26402111').then(function (resp) {
            imagen_de_carga = true;
            var modal_permisosUsuario = resp;
            // Validar si se obtuvieron permisos del usuario
            if (modal_permisosUsuario && modal_permisosUsuario.length > 0) {
                // Validar si el usuario tiene permisos de consulta saldos inventario
                if (modal_permisosUsuario[0].Activado == true) {
                    Muestra_BtnDian = true;
                } else {
                    Muestra_BtnDian = false;
                }
            } else {
                Muestra_BtnDian = false;
            }
        }).catch(function (data) {
            Muestra_BtnDian = false;
        });

    } else {
        imagen_de_carga = false;
        SrvOpcionesPorUsuario.ConsultarPorCodigo('23102114').then(function (resp) {
            imagen_de_carga = true;
            var modal_permisosUsuario = resp;
            // Validar si se obtuvieron permisos del usuario
            if (modal_permisosUsuario && modal_permisosUsuario.length > 0) {
                // Validar si el usuario tiene permisos de consulta saldos inventario
                if (modal_permisosUsuario[0].Activado == true) {
                    Muestra_BtnDian = true;
                } else {
                    Muestra_BtnDian = false;
                }
            } else {
                Muestra_BtnDian = false;
            }
        }).catch(function (data) {
            Muestra_BtnDian = false;
        });
    }

    crea_maestro_documento = Valores_Defecto.IntCreaMaestroPV;
    Documento_tipoIdentificacion_defecto = Valores_Defecto.StrTerTipoIdDef;
    Documento_tipoPersona_defecto = (Valores_Defecto.IntTipoPersonaDef).toString();
    Documento_emailFE_tercero_defecto = Valores_Defecto.StrTerMailDef;
    Documento_emailFE_tercero_requerido_defecto = Valores_Defecto.IntTerMailDef;
    Documento_direccion_tercero_defecto = Valores_Defecto.StrTerDireccionDef;
    Documento_direccion_tercero_requerido_defecto = Valores_Defecto.IntTerDireccionDef;
    Documento_telefono_tercero_defecto = Valores_Defecto.StrTerTelefonoDef;
    Documento_telefono_tercero_requerido_defecto = Valores_Defecto.IntTerTelefonoDef;
    Documento_regimenVentas_defecto = Valores_Defecto.IntRegimenDef;
    Documento_tipotercero_tercero_defecto = Valores_Defecto.TblTiposTerceroDef;
    Documento_ciudad_tercero_defecto = Valores_Defecto.TblCiudadesDef;
    Documento_vendedor_tercero_defecto = Valores_Defecto.TblVendedoresDef;

    var url_pdf = '';
    var url_xml = '';
    var url_compraelec = '';
    var url_auditoria = '';
    var act_ubi = false;

    var registro_anterior = -1;
    var registro_actual = -1;

    var ValidarGestionDocumento = "ValidarGestionDocumento";
    $("#summary_documento").dxValidationSummary({
        validationGroup: ValidarGestionDocumento
    });

    var ValidarGestionDocumentoPedido = "ValidarGestionDocumentoPedido";
    $("#summary_documento_Pedido").dxValidationSummary({
        validationGroup: ValidarGestionDocumentoPedido
    });

    $("#summary_documento_detalle").dxValidationSummary({
        validationGroup: ValidarGestionDocumentoDetalle,
    });

    $("#summary_Terceros").dxValidationSummary({
        validationGroup: GrupoValidarTercero
    });

    var data_cartera_IntervaloCuotas = [
        { ID: 0, Descripcion: "Semanal" },
        { ID: 1, Descripcion: "Catorcenal" },
        { ID: 2, Descripcion: "Quincenal" },
        { ID: 3, Descripcion: "Mensual" },
        { ID: 4, Descripcion: "Quince Dias" },
    ];


    LimpiarDocumentoCuotas = function () {
        $("#gridDocumentoCuotas").dxDataGrid({
            dataSource: null,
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
                allowUpdating: false,
                allowAdding: false,
                allowDeleting: false,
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
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            ConsultarDocumentoCuotas()
                        }
                    }
                })
            },
            columns: [
                {
                    caption: 'Cuota',
                    dataField: 'IntCuota',
                },
                {
                    caption: 'Vence',
                    dataField: 'DatVencimiento',
                },
                {
                    caption: 'Porcentaje',
                    dataField: 'IntPorcentaje',
                },
                {
                    caption: 'Valor',
                    dataField: 'IntValor',
                },
                {
                    caption: 'Capital',
                    dataField: 'IntCapital',
                },
                {
                    caption: 'Interés',
                    dataField: 'IntInteres',
                }
            ]
        });

    }

    LimpiarDocumentoCuotas();

    //Carga inicial General******************************************************************************************
    //Limpia el formulario Ingresar
    LimpiarDocumentoIngreso = function () {

        LimpiarDocumentoCuotas();

        act_ubi = false;

        // Mostrar pestaña Ubicación
        $("#tabs_documento_Ubicacion").show();

        // Cambiar a la pestaña General
        ActivarTabGeneral();

        // Ocultar botones
        $("#BtnGuardarDocumento").dxButton({ disabled: false });
        //$("#BtnImprimirDocumentoLote").dxButton({ visible: false }); // Imprimir en lote: Inhabilitado temporalmente porque no se ha terminado la funcionalidad
        $("#BtnImprimirDocumento").dxButton({ visible: false });
        $("#BtnEliminarDocumento").dxButton({ visible: false });
        $("#BtnCuotasDocumento").dxButton({ visible: false });
        $("#BtnCuotasDocumento_volver").dxButton({ visible: false });
        $("#BtnDian").dxDropDownButton({ visible: false });
        $("#BtnPago").dxButton({ visible: false });
        $("#BtnAjuste").dxButton({ visible: false });

        $("#Documento_Descargar_Pedido").dxButton({
            icon: "download",
            type: "success",
            visible: false,
            onClick: function (e) {
                LoadSwalConfirm('warning', 'Cargar Pedido', '¿Desea cargar el pedido ' + txt_hgi_Documento_Pedido + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarPedido);
            }
        });

        /**
         * Resetear valores campos formulario
         */
        txt_hgi_Documento_idSeguridad = "";
        $("#lbldocumento_existencia").text("");
        $("#lbldocumento_disponible").text("");


        // Resetar valores variables
        txt_hgi_Documento_fecha = new Date().toDateString();
        txt_hgi_Documento_fecha_vence = new Date().toDateString();
        txt_hgi_Documento_fecha1 = new Date().toDateString();
        txt_hgi_Documento_fecha2 = new Date().toDateString();
        txt_hgi_Documento_fecha3 = new Date().toDateString();
        txt_hgi_Documento_fecha4 = new Date().toDateString();

        // Pestaña General
        //Set_Documento_Tercero(configuracion_transaccion_documento.defecto_tercero);
        $('#Documento_Tercero').dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $('#Documento_Dependencia').dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $('#Documento_Tercero_RefCia').dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        Set_Documento_Vendedor("0");
        $('#Documento_Bodega').dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $('#Documento_Bodega_D').dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $('#Documento_CboDocumentoClase').dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtDocumento_Cartera").dxCheckBox({ value: 0 });
        $('#Documento_Pedido').dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtDocumento_Referencia").dxNumberBox({ value: 0 });
        txt_hgi_DocRef = "0";
        $('#Documento_FormasPagoDIAN').dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $('#Documento_transaccion_ref').dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtDocumento_Fecha").dxDateBox({ value: new Date().toDateString() });
        $("#txtDocumento_Fecha_Vence").dxDateBox({ value: new Date().toDateString() });
        $("#txtDocumento_Plazo").dxNumberBox({ value: "0" });
        $("#txtDocumento_Descuento").dxNumberBox({ value: 0 });

        //Pestaña Ubicación
        $('#Documento_Sucursal').dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $('#Documento_Ccosto').dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $('#Documento_SubCcosto').dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        Set_Documento_Moneda("0");
        $('#Documento_NotasDIAN').dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#Documento_Cuotas").dxNumberBox({ value: 0 });
        $("#Documento_IntervaloCuotas").dxLookup({ value: null }).dxValidator({ validationRules: [] });

        $("#txtDocumento_Referencia1").dxTextBox({ value: "" });
        $('#Documento_Cpto_Doc_Adicional').dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtDocumento_Fecha1").dxDateBox({ value: txt_hgi_Documento_fecha1 });
        $("#txtDocumento_Fecha2").dxDateBox({ value: txt_hgi_Documento_fecha2 });
        $("#txtDocumento_Fecha3").dxDateBox({ value: txt_hgi_Documento_fecha3 });
        $("#txtDocumento_Fecha4").dxDateBox({ value: txt_hgi_Documento_fecha4 });


        //Bloquear campos al limpiar
        $('#Documento_Tercero').dxLookup({ disabled: true, visible: true });
        $('#Documento_Dependencia').dxLookup({ disabled: true, visible: true });
        $('#Documento_Tercero_RefCia').dxLookup({ disabled: true, visible: true });
        $('#Documento_Vendedor').dxLookup({ disabled: true, visible: true });
        $('#Documento_Bodega').dxLookup({ disabled: true, visible: true });
        $('#Documento_Bodega_D').dxLookup({ disabled: true, visible: true });
        $('#Documento_CboDocumentoClase').dxLookup({ disabled: true, visible: true });
        $("#txtDocumento_Cartera").dxCheckBox({ disabled: true, visible: true });
        $('#Documento_Pedido').dxLookup({ disabled: true, visible: true });
        $("#txtDocumento_Referencia").dxNumberBox({ disabled: true, visible: true });
        $('#Documento_FormasPagoDIAN').dxLookup({ disabled: true, visible: true });
        $('#Documento_transaccion_ref').dxLookup({ disabled: true, visible: true });
        $("#txtDocumento_Fecha").dxDateBox({ disabled: true, visible: true });
        $("#txtDocumento_Fecha_Vence").dxDateBox({ visible: false });
        $("#txtDocumento_Plazo").dxNumberBox({ disabled: true, visible: true });
        $("#txtDocumento_Descuento").dxNumberBox({ disabled: true, visible: true });

        //Pestaña Ubicación
        $('#Documento_Sucursal').dxLookup({ disabled: true, visible: true });
        $('#Documento_Ccosto').dxLookup({ disabled: true, visible: true });
        $('#Documento_SubCcosto').dxLookup({ disabled: true, visible: true });
        $("#Documento_Moneda").dxLookup({ disabled: true, visible: true });
        $('#Documento_NotasDIAN').dxLookup({ disabled: true, visible: true });
        $("#Documento_Cuotas").dxNumberBox({ disabled: true, visible: true });
        $("#Documento_IntervaloCuotas").dxLookup({ disabled: true, visible: true });

        $("#txtDocumento_Referencia1").dxTextBox({ disabled: true, visible: true });
        $('#Documento_Cpto_Doc_Adicional').dxLookup({ disabled: true, visible: true });
        $("#txtDocumento_Fecha1").dxDateBox({ disabled: true, visible: true });
        $("#txtDocumento_Fecha2").dxDateBox({ disabled: true, visible: true });
        $("#txtDocumento_Fecha3").dxDateBox({ disabled: true, visible: true });
        $("#txtDocumento_Fecha4").dxDateBox({ disabled: true, visible: true });

        //Ocultar grid cuotas inicio
        $("#gridDocumentoCuotas").hide();

        //Detalle documento
        ConsultarDetalleProductos("");

        //**********************Totales
        $("#txtDocumento_Observaciones").dxTextArea({ value: "" });
        $("#txtDocumento_PorIntereses").dxNumberBox({ value: 0 });
        $("#txtDocumento_IntIntereses").dxNumberBox({ value: 0 });

        $("#txtDocumento_Totales_Manuales").dxRadioGroup({ value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, 0)].Codigo });
        $("#txtDocumento_RteFte").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_RetIva").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_AutReteF").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_RetIca").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_Neto").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_Valor").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txt_documento_totales_Descuento").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_SubTotal").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_Iva").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_ImpCon").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_Total").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_Puntos").dxNumberBox({
            value: 0,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_cantidad_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align:right;",
            },
        });
        //**********************Totales
        $("#gridDocumentos").dxDataGrid({ disabled: false });

    }

    LimpiarDocumentoIngreso();

    // Cargar lista Transacciones
    if (AplicacionCodigo == 26) {
        CargarListaLookupCD("/api/Transacciones/ObtenerLista?tipo=1&valida_pv=true", "Documento_Transaccion", "Transacciones", "IntIdTransaccion", "StrDescripcion", 4000);

    } else {
        CargarListaLookupCD("/api/Transacciones/ObtenerLista?tipo=1", "Documento_Transaccion", "Transacciones", "IntIdTransaccion", "StrDescripcion", 4000);
    }
    $("#Documento_Transaccion").dxLookup({
        label: "Transacciones",
        tabIndex: 1,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {

            act_ubi = false;

            ConfigurarIndexDocumento();
            // A function that is executed after slecct is changed.			
            txt_hgi_Documento_Transaccion = e.value;
            var indexTransaccion = $("#Documento_Transaccion").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_Transaccion == undefined || txt_hgi_Documento_Transaccion == '') {
                // Limpiar documento
                $("#lbl_documento_ultimo_documento").text('');
                Set_Documento_Transaccion('');
                txt_hgi_Documento = "";
                $("#txtDocumento").val('');
                LimpiarDocumentoIngreso();

                // Agregar validación
                $("#Documento_Transaccion").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarGestionDocumento,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la transacción"
                    }]
                });

                // Enfocar Transacciones
                indexTransaccion = indexTransaccion - 1;
                envia_foco_al_siguiente_campo(indexTransaccion);
            } else {
                // True para que entre al proceso de consultar la configuración de la transacción
                Tecla_Enter_Transaccion = true;

                // Cargar configuración de la transacción
                $scope.TeclaEnterDocumentoTransaccionesCtrl(txt_hgi_Documento_Transaccion);

                // Enfocar siguiente campo
                //envia_foco_al_siguiente_campo(indexTransaccion);

            }
        },
    });

    // Enter campo Documento
    $("#txtDocumento").off("keydown");

    $("#txtDocumento").keydown(function (data) {
        // 
        if (data.key == "Enter") {
			//if (!configuracion_transaccion_documento.maneja_consecutivo) {
			var valor = parseInt($("#txtDocumento").val());
			if (valor < 0 || isNaN(valor)) {
				DevExpress.ui.notify("El número de documento debe ser mayor o igual a 0", 'error', 3000);
				$("#txtDocumento").val('');
				return;
			}
			//}

            $("#BtnGuardarDocumento").dxButton({ disabled: false });
            $("#BtnImprimirDocumento").dxButton({ disabled: false });
            $("#BtnEliminarDocumento").dxButton({ disabled: false });
            $("#BtnDian").dxDropDownButton({ disabled: false });
            $("#BtnPago").dxButton({ disabled: false });
            $("#BtnAjuste").dxButton({ disabled: false });

            //Asignamos el valor del textbox a la variable
            txt_hgi_Documento = $("#txtDocumento").val();
            //Activamos el tab de General
            ActivarTabGeneral();
            //Consultamos el documento
            ConsultarDocumento(txt_hgi_Documento);
        }

        // Abrir modal Cargar pedido
        if (data.key == "F9") {
            if (txt_hgi_Documento_Transaccion != "" && configuracion_transaccion_documento.encabezado_maneja_pedido) {
                if (txt_hgi_Documento == "" && !configuracion_transaccion_documento.maneja_consecutivo) {
                    DevExpress.ui.notify("Debe ingresar el documento para descargar el pedido", 'error', 3000);
                } else {
                    abrirModal('modal_Documento_Pedidos');

                    // Limpiar campos modal
                    Set_Documento_Transaccion_Pedido("");
                    $("#Documento_Inicial_Pedido").dxNumberBox({ value: 0 });

                    // Cargar valores campo
                    Set_Documento_Transaccion_Pedido(configuracion_transaccion_documento.encabezado_pedido_transaccion);

                    imagen_de_carga = false;
                    SrvTransacciones.ConsultarDocumentoConsecutivo(configuracion_transaccion_documento.encabezado_pedido_transaccion).then(function (ultimo_consecutivo) {
                        $("#Documento_Inicial_Pedido").dxNumberBox({
                            value: ultimo_consecutivo
                        });
                    });

                    // Enfocar campo Transacción pedido
                    var indexTransPedido = $("#Documento_Transaccion_Pedido").dxLookup("instance").option().tabIndex;
                    indexTransPedido = indexTransPedido - 1;
                    envia_foco_al_siguiente_campo(indexTransPedido);
                }
            }
        }

        // 
        if (data.key == "F8") {
            if (txt_hgi_Documento_Transaccion != "" && configuracion_transaccion_documento.encabezado_carga_documento_F8) {
                abrirModal('modal_Documento_Carga');
                ///Actualiza_Maestro_Documento_Transaccion_Carga(Datos_hgi_Documento_Transaccion);
                //Set_Documento_Transaccion_Carga(txt_hgi_Documento_Transaccion);
                $('#Documento_Transaccion_Carga').dxLookup({ value: txt_hgi_Documento_Transaccion });
                imagen_de_carga = false;
                SrvTransacciones.ConsultarDocumentoConsecutivo(txt_hgi_Documento_Transaccion).then(function (ultimo_consecutivo) {
                    $("#Documento_Carga").dxNumberBox({
                        value: ultimo_consecutivo
                    });
                    txt_hgi_Documento = ultimo_consecutivo;
                });

                $('#txt_filtro_Documento_Transaccion_Carga').focus();
            }
        }
    });

    $("#txtDocumento").change(function (data) {
        if (txt_hgi_Documento_idSeguridad != "" && txt_hgi_Documento_idSeguridad != undefined) {
            $("#BtnGuardarDocumento").dxButton({ disabled: true });
            $("#BtnImprimirDocumento").dxButton({ disabled: true });
            $("#BtnEliminarDocumento").dxButton({ disabled: true });
            $("#BtnDian").dxDropDownButton({ disabled: true });
            $("#BtnPago").dxButton({ disabled: true });
            $("#BtnAjuste").dxButton({ disabled: true });
            $("#gridDocumentos").dxDataGrid({ disabled: true });
        }
    });

    // Cargar lista Terceros
    var listaLookupTercero = CargarListaLookup("api/Terceros/Obtener?valida_permiso=false", "Documento_Tercero", "Terceros", "StrIdTercero", "StrNombre");
    var listaDocumentoTercero = $("#Documento_Tercero").dxLookup({
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
            titleTemplate: function (container, options) {
                $("<div class='dx-toolbar-items-container' style='display:flex;justify-content: space-between; height: 26px'>")
                    .append(
                        $("<p style='font-size:18px;'>Terceros</p>")
                    )
                    .append(
                        $("<a style='display: inline-block; text-decoration: none; visibility:visible; margin: 2px 0px 0px 2px;'></a>").dxButton({
                            elementAttr: { title: "Crear Tercero" },
                            icon: "plus",
                            text: "",
                            type: "success",
                            onClick: function () {
                                const valorDigitado = $('.dx-overlay-wrapper .dx-searchbox .dx-texteditor-input').val().trim();

                                $("#Documento_Tercero").dxLookup("instance").close();
                                abrirModal("Documento_ModalCrearTerceros");
                                setTimeout(function () {
                                    $("#Documento_CrearTercero_Identificacion").dxTextBox("instance").focus()
                                    $("#Documento_CrearTercero_Identificacion").dxTextBox({ value: valorDigitado })
                                }, 200);
                                LimpiarCamposTerceroDoc();
                            }
                        })
                    )
                    .appendTo(container);
            }
        },
        label: 'Tercero',
        onOpened: function (e) {
            setTimeout(function () {
                const input = $('.dx-overlay-content .dx-texteditor-input');
                input.off('keyup.enterDetector');
                input.on('keyup.enterDetector', function (ev) {

                    if (ev.key === "Enter") {
                        const valorDigitado = $(this).val().trim();

                        if (valorDigitado === "") {
                            $("#Documento_Tercero").dxLookup("instance").close();
                        }

                        const resultados = $('.dx-overlay-content .dx-list-item');
                        const hayCoincidencias = resultados.filter(function () {
                            return $(this).text().toLowerCase().includes(valorDigitado.toLowerCase());
                        }).length > 0;

                        if (!hayCoincidencias && valorDigitado !== "") {
                            $("#Documento_Tercero").dxLookup("instance").close();
                            setTimeout(function () {
                                LoadSwalConfirm('warning', 'Tercero no encontrado', '¿Desea crear el tercero con número: ' + valorDigitado + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CrearTerceroDoc, valorDigitado);
                            }, 200);
                        }
                    }
                });
            }, 200);

        },
        onClosed: function (e) {
            const input = $('.dx-overlay-content .dx-texteditor-input');
            input.off('keyup.enterDetector');

            if (txt_hgi_Documento_Tercero != undefined && txt_hgi_Documento_Tercero != '' && txt_hgi_Documento_Tercero != null) {
                var indexCampo = $("#Documento_Tercero").dxLookup("instance").option().tabIndex;
                envia_foco_al_siguiente_campo(indexCampo);
            }
        },
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_Tercero = e.value;
            var index = $("#Documento_Tercero").dxLookup("instance").option().tabIndex;
            $("#Documento_Dependencia").dxLookup("instance").option("value", null);


            if (txt_hgi_Documento_Tercero == undefined || txt_hgi_Documento_Tercero == '') {
                // Agregar validación
                $("#Documento_Tercero").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarGestionDocumento,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar el tercero"
                    }]
                });

                // Enfocar Tercero
                //listaLookupTercero.focus();
                envia_foco_al_siguiente_campo(0);
                CargarListaLookup("/api/Vinculados/ConsultarNew?tercero=" + txt_hgi_Documento_Tercero + "&valida_permiso=false", "Documento_Dependencia", "", "IntIdVinculado", "StrNombre");
                $("#Documento_Dependencia").dxLookup("instance").option("value", null);

            } else {
                $scope.TeclaEnterDocumentoTercerosCtrl(txt_hgi_Documento_Tercero);

                SrvTerceros.ObtenerObservacion(e.value).then(function (obs_tercero) {
                    if (obs_tercero != null && obs_tercero != "") {
                        $('#Documento_Tercero').dxLookup({ hint: obs_tercero });
                        $("#Documento_Tercero").css("color", "red");

                        if (configuracion_transaccion_documento.ObservacionTercero == 1) {
                            $("#txtDocumento_Observaciones").dxTextArea({ value: obs_tercero });
                        }

                    } else {
                        $("#Documento_Tercero").css("color", "black");

                        if (configuracion_transaccion_documento.ObservacionTercero == 1) {
                            $("#txtDocumento_Observaciones").dxTextArea({ value: "" });
                        }
                    }
                });

                CargarListaLookup("/api/Vinculados/ConsultarNew?tercero=" + txt_hgi_Documento_Tercero + "&valida_permiso=false", "Documento_Dependencia", "", "IntIdVinculado", "StrNombre");
            }

			if (e.event) {
            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
			}
        },
    });

    $rootScope.CrearTerceroDoc = function (valorDigitado) {
        abrirModal("Documento_ModalCrearTerceros");
        setTimeout(function () {
            $("#Documento_CrearTercero_Identificacion").dxTextBox("instance").focus()
            $("#Documento_CrearTercero_Identificacion").dxTextBox({ value: valorDigitado })
        }, 500);
        LimpiarCamposTerceroDoc();
    }

    //*** CAMPOS PARA CREAR TERCERO PUNTO DE VENTA ***//
    $scope.Documento_TeclaEnterTerceroTipoPersonaCtrl = function (Datos_Tercero_TipoPersona_Doc) {

        $("#Documento_CrearTercero_PrimerNombre").dxValidator({
            validationGroup: GrupoValidarTercero,
            validationRules: [{
                type: 'custom', validationCallback: function (options) {
                    var nombre = $('input:text[name=Documento_CrearTercero_PrimerNombre]').val();
                    if ((Datos_Tercero_TipoPersona_Doc == '1') && (nombre == '')) {
                        options.rule.message = "El primer Nombre es requerido.";
                        return false;
                    } else {
                        return true;
                    }
                }
            }]
        });
    }

    // Identificación
    $("#Documento_CrearTercero_Identificacion").dxTextBox({
        label: "Identificación",
        tabIndex: 8021301,
        name: "Documento_CrearTercero_Identificacion",
        onValueChanged: function (data) {
            Datos_Tercero_Codigo_Doc = data.value;

            // Validar campo
            $('#Documento_CrearTercero_Identificacion').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTercero,
                validationRules: [{
                    type: "required",
                    message: "La Identificación es requerida."
                },
                {
                    type: "stringLength",
                    max: 50,
                    min: 6,
                    message: "El número de identificación no puede ser mayor a 50 digitos ni menor a 6"
                }]
            });

            if (Datos_Tercero_Codigo_Doc != "" && Datos_Tercero_Codigo_Doc != undefined) {
                CalcularDV_Doc();
                $("#BtnTercero_ConsultaDatosDian_Documento").dxButton({ visible: true, disabled: false })
            }

        },
        onFocusOut: function (data) {
            MaestroExiste(AlmacenTerceros, "StrIdTercero", "StrNombre", data.component._changedValue);
        }
    }).dxValidator({
        validationGroup: GrupoValidarTercero,
        validationRules: [{
            type: "required",
            message: "La Identificación es requerida."
        },
        {
            type: "stringLength",
            max: 50,
            min: 6,
            message: "El número de identificación no puede ser mayor a 50 digitos ni menor a 6"
        }]
    });

    // Digito de verificación
    $("#Documento_CrearTercero_DV").dxTextBox({
        label: "Dígito de Verificación",
        //tabIndex: 1,
        disabled: true,
        name: "Documento_CrearTercero_DV",
        onValueChanged: function (data) {
            Datos_Tercero_Dv_Doc = data.value;
        }
    });

    // Nombre
    $("#Documento_CrearTercero_Nombre").dxTextBox({
        label: "Nombre",
        //tabIndex: 2,
        disabled: true,
        name: "Documento_CrearTercero_Nombre",
        onValueChanged: function (data) {
            Datos_Tercero_Nombre_Doc = data.value;
        }
    });

    // Tipo de identificación
    CargarListaLookup("/api/DatosFijos/TipoIdentificacionNew/", "Documento_CrearTercero_TipoIden", "", "Codigo", "Descripcion", 8021302);
    $("#Documento_CrearTercero_TipoIden").dxLookup({
        label: "Tipo de Identificación",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_TipoIden_Doc = e.value;

            $('#Documento_CrearTercero_TipoIden').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarTercero,
                validationRules: [{
                    type: "required",
                    message: "Campo Tipo de Identificación requerido."
                }]
            });
        },
    }).dxValidator({
        validationGroup: GrupoValidarTercero,
        validationRules: [{
            type: "required",
            message: "Campo Tipo de Identificación requerido."
        }]
    });

    // Primer apellido
    $("#Documento_CrearTercero_PrimerApellido").dxTextBox({
        label: "Primer Apellido",
        tabIndex: 8021303,
        name: "Documento_CrearTercero_PrimerApellido",
        onValueChanged: function (data) {
            Datos_Tercero_PApellido_Doc = data.value;
            ConcatenarDoc();

            // Validar campo
            $('#Documento_CrearTercero_PrimerApellido').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTercero,
                validationRules: [{
                    type: "required",
                    message: "El primer Apellido/Razón Social es requerido."
                },
                {
                    type: "stringLength",
                    max: 150,
                    min: 0,
                    message: "El primer apellido/Razón Social no puede ser mayor a los 150 caracteres"

                }]
            });
        }
    }).dxValidator({
        validationGroup: GrupoValidarTercero,
        validationRules: [{
            type: "required",
            message: "El primer Apellido es requerido."
        },
        {
            type: "stringLength",
            max: 150,
            min: 0,
            message: "El primer apellido/Razón Social no puede ser mayor a los 150 caracteres"

        }]
    });

    // Segundo apellido
    $("#Documento_CrearTercero_SegundoApellido").dxTextBox({
        label: "Segundo Apellido",
        tabIndex: 8021304,
        name: "Documento_CrearTercero_SegundoApellido",
        onValueChanged: function (data) {
            Datos_Tercero_SApellido_Doc = data.value;
            ConcatenarDoc();
            // Validar campo
            $('#Documento_CrearTercero_SegundoApellido').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTercero,
                validationRules: [{
                    type: "stringLength",
                    max: 50,
                    min: 0,
                    message: "El segundo apellido no puede ser mayor a los 50 caracteres"
                }]
            });
        }
    }).dxValidator({
        validationGroup: GrupoValidarTercero,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El segundo apellido no puede ser mayor a los 50 caracteres"
        }]
    });

    // Primer nombre
    $("#Documento_CrearTercero_PrimerNombre").dxTextBox({
        label: "Primer Nombre",
        tabIndex: 8021305,
        name: "Documento_CrearTercero_PrimerNombre",
        onValueChanged: function (data) {
            Datos_Tercero_PNombre_Doc = data.value;
            ConcatenarDoc();

            // Validar campo
            $('#Documento_CrearTercero_PrimerNombre').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTercero,
                validationRules: [{
                    type: 'custom', validationCallback: function (options) {
                        var nombre = $('input:text[name=Documento_CrearTercero_PrimerNombre]').val();
                        if ((Datos_Tercero_TipoPersona_Doc == '1') && (nombre == '')) {
                            options.rule.message = "Campo Primer Nombre requerido.";
                            return false;
                        } else {
                            return true;
                        }
                    }
                }]
            });
        }
    }).dxValidator({
        validationGroup: GrupoValidarTercero,
        validationRules: [
            {
                type: "required",
                message: "Campo Primer Nombre requerido."
            }, {

                type: "stringLength",
                max: 50,
                message: "Primer Nombre no puede ser mayor a los 50 caracteres"
            }]
    });

    // Segundo nombre
    $("#Documento_CrearTercero_SegundoNombre").dxTextBox({
        label: "Segundo Nombre",
        tabIndex: 8021306,
        name: "Documento_CrearTercero_SegundoNombre",
        onValueChanged: function (data) {
            Datos_Tercero_SNombre_Doc = data.value;
            ConcatenarDoc();

            // Validar campo
            $('#Documento_CrearTercero_SegundoNombre').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTercero,
                validationRules: [{
                    type: "stringLength",
                    max: 50,
                    min: 0,
                    message: "El segundo nombre no puede ser mayor a los 50 caracteres"
                }]
            });
        }
    }).dxValidator({
        validationGroup: GrupoValidarTercero,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El segundo nombre no puede ser mayor a los 50 caracteres"
        }]
    });

    // Correo Facturación Electrónica
    $("#Documento_CrearTercero_EmailFE").dxTextBox({
        label: "Email Fac. E",
        tabIndex: 8021307,
        name: "Documento_CrearTercero_EmailFE",
        onValueChanged: function (data) {
            Datos_Tercero_EmailFE_Doc = data.value;

            // Validar campo
            $('#Documento_CrearTercero_EmailFE').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTercero,
                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                validationRules: [
                    {
                        type: "email",
                        message: "El Email de Factura Electrónica no tiene el formato correcto"
                    }, {

                        type: "stringLength",
                        max: 200,
                        message: "El Email de Factura Electrónica no puede ser mayor a los 200 caracteres"

                    }]
            });
        }
    }).dxValidator({
        validationGroup: GrupoValidarTercero,
        validationRules: [
            {
                type: "email",
                message: "El Email de Factura Electrónica no tiene el formato correcto"
            }, {

                type: "stringLength",
                max: 200,
                message: "El Email de Factura Electrónica no puede ser mayor a los 200 caracteres"

            }]
    });


    $("#Documento_CrearTercero_DatosExtras").dxAccordion({
        items: [
            {
                title: "Datos opcionales",
                template: function (itemData, itemIndex, itemElement) {
                    itemElement.append(`
                    <div class="row mt-2">
                        <div class="col-6">
                            <div class="dx-field">
                                <div class="editor_personalizado" id="Documento_CrearTercero_TipoPersona"></div>
                            </div>
                        </div>

                        <div class="col-6">
                            <div class="dx-field">
                                <div class="editor_personalizado" id="Documento_CrearTercero_RegimenV"></div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-6">
                            <div class="dx-field">
                                <div class="editor_personalizado" id="Documento_CrearTercero_NombreComercial"></div>
                            </div>
                        </div>

                        <div class="col-6">
                            <div class="dx-field">
                                <div class="editor_personalizado" id="Documento_CrearTercero_Telefono"></div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-6">
                            <div class="dx-field">
                                <div class="editor_personalizado" id="Documento_CrearTercero_Direccion"></div>
                            </div>
                        </div>

                        <div class="col-6">
                            <div class="dx-field">
                                <div class="editor_personalizado" id="Documento_CrearTercero_Ciudad"></div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-6">
                            <div class="dx-field">
                                <div class="editor_personalizado" id="Documento_CrearTercero_TipoTercero"></div>
                            </div>
                        </div>

                        <div class="col-6">
                            <div class="dx-field">
                                <div class="editor_personalizado" id="Documento_CrearTercero_Vendedor"></div>
                            </div>
                        </div>
                    </div>
                `);

                    // ---- Tipo de Persona
                    CargarListaLookup("/api/DatosFijos/TipoPersonaNew/", "Documento_CrearTercero_TipoPersona", "", "Codigo", "Descripcion", 8021309);
                    $("#Documento_CrearTercero_TipoPersona").dxLookup({
                        label: "Tipo Persona",
                        placeholder: '',
                        dropDownOptions: {
                            hideOnOutsideClick: true,
                            showTitle: true,
                        },
                        onValueChanged: function (e) {
                            Datos_Tercero_TipoPersona_Doc = e.value;

                            Documento_TeclaEnterTerceroTipoPersona();

                            $('#Documento_CrearTercero_TipoPersona').dxLookup({}).dxValidator({
                                validationGroup: GrupoValidarTercero,
                                validationRules: [{
                                    type: "required",
                                    message: "Campo Tipo Persona requerido."
                                }]
                            });
                        },
                    }).dxValidator({
                        validationGroup: GrupoValidarTercero,
                        validationRules: [{
                            type: "required",
                            message: "Campo Tipo Persona requerido."
                        }]
                    });

                    // ---- Régimen de Ventas
                    CargarListaLookup("/api/RegimenVentas/ConsultarNew?valida_permiso=false", "Documento_CrearTercero_RegimenV", "", "IntIdRegimen", "StrDescripcion", 8021310);
                    $("#Documento_CrearTercero_RegimenV").dxLookup({
                        label: "Régimen V.",
                        placeholder: '',
                        dropDownOptions: {
                            hideOnOutsideClick: true,
                            showTitle: true,
                        },
                        onValueChanged: function (e) {
                            Datos_Tercero_RegimenV_Doc = e.value;

                            $('#Documento_CrearTercero_RegimenV').dxLookup({}).dxValidator({
                                validationGroup: GrupoValidarTercero,
                                validationRules: [{
                                    type: "required",
                                    message: "Campo Régimen Venta requerido."
                                }]
                            });
                        },
                    }).dxValidator({
                        validationGroup: GrupoValidarTercero,
                        validationRules: [{
                            type: "required",
                            message: "Campo Régimen Venta requerido."
                        }]
                    });

                    // ---- Nombre comercial
                    $("#Documento_CrearTercero_NombreComercial").dxTextBox({
                        label: "Nombre Comercial",
                        tabIndex: 8021311,
                        name: "Documento_CrearTercero_NombreComercial",
                        onValueChanged: function (data) {
                            Datos_Tercero_NombreCom_Doc = data.value;

                            $('#Documento_CrearTercero_NombreComercial').dxTextBox({}).dxValidator({
                                validationGroup: GrupoValidarTercero,
                                validationRules: [{
                                    type: "stringLength",
                                    max: 150,
                                    min: 0,
                                    message: "El nombre comercial no puede ser mayor a los 150 caracteres"
                                }]
                            });
                        }
                    }).dxValidator({
                        validationGroup: GrupoValidarTercero,
                        validationRules: [{
                            type: "stringLength",
                            max: 150,
                            min: 0,
                            message: "El nombre comercial no puede ser mayor a los 150 caracteres"
                        }]
                    });

                    // ---- Teléfono
                    $("#Documento_CrearTercero_Telefono").dxTextBox({
                        label: "Teléfono",
                        tabIndex: 8021312,
                        name: "Documento_CrearTercero_Telefono",
                        onValueChanged: function (data) {
                            Datos_Tercero_StrTelefono_Doc = data.value;

                            $('#Documento_CrearTercero_Telefono').dxTextBox({}).dxValidator({
                                validationGroup: GrupoValidarTercero,
                                validationRules: [{
                                    type: "stringLength",
                                    max: 80,
                                    message: "El teléfono no puede ser mayor a los 80 caracteres."
                                }]
                            });
                        }
                    }).dxValidator({
                        validationGroup: GrupoValidarTercero,
                        validationRules: [{
                            type: "stringLength",
                            max: 80,
                            message: "El teléfono no puede ser mayor a los 80 caracteres."
                        }]
                    });

                    // ---- Dirección
                    $("#Documento_CrearTercero_Direccion").dxTextBox({
                        label: "Dirección",
                        tabIndex: 8021313,
                        name: "Documento_CrearTercero_Direccion",
                        onValueChanged: function (data) {
                            Datos_Tercero_Direccion_Doc = data.value;

                            $('#Documento_CrearTercero_Direccion').dxTextBox({}).dxValidator({
                                validationGroup: GrupoValidarTercero,
                                validationRules: [{
                                    type: "stringLength",
                                    max: 80,
                                    message: "La dirección no puede ser mayor a los 80 caracteres."
                                }]
                            });
                        }
                    }).dxValidator({
                        validationGroup: GrupoValidarTercero,
                        validationRules: [{
                            type: "stringLength",
                            max: 80,
                            message: "La dirección no puede ser mayor a los 80 caracteres."
                        }]
                    });

                    // ---- Ciudad
                    CargarListaLookup("/api/Ciudades/ConsultarNew?valida_permiso=false", "Documento_CrearTercero_Ciudad", "", "StrIdCiudad", "StrDescripcion", 8021314);
                    $("#Documento_CrearTercero_Ciudad").dxLookup({
                        label: "Ciudad",
                        placeholder: '',
                        dropDownOptions: {
                            hideOnOutsideClick: true,
                            showTitle: true,
                        },
                        onValueChanged: function (e) {
                            Datos_Tercero_Ciudad_Doc = e.value;
                        },
                    });

                    // ---- Tipo Tercero
                    CargarListaLookup("/api/TiposTerceros/ConsultarNew?valida_permiso=false", "Documento_CrearTercero_TipoTercero", "", "IntIdTipoTercero", "StrDescripcion", 8021315);
                    $("#Documento_CrearTercero_TipoTercero").dxLookup({
                        label: "Tipo Tercero",
                        placeholder: '',
                        dropDownOptions: {
                            hideOnOutsideClick: true,
                            showTitle: true,
                        },
                        onValueChanged: function (e) {
                            Datos_Tercero_TipoTercero_Doc = e.value;
                        },
                    });

                    // ---- Vendedor
                    CargarListaLookup("/api/Vendedores/ObtenerListaActivos", "Documento_CrearTercero_Vendedor", "", "StrIdVendedor", "StrNombre", 8021316);
                    $("#Documento_CrearTercero_Vendedor").dxLookup({
                        label: "Vendedor",
                        placeholder: '',
                        dropDownOptions: {
                            hideOnOutsideClick: true,
                            showTitle: true,
                        },
                        onValueChanged: function (e) {
                            Datos_Tercero_Vendedor_Doc = e.value;
                        },
                        onClosed: function (e) {
                            envia_foco_al_siguiente_campo(8021307);
                        }
                    });
                }
            }
        ],
        collapsible: true,
        multiple: false,
        animationDuration: 300,
        deferRendering: false,
        onContentReady: e => {
            e.component.collapseItem(0);
        }
    });

    // Botón aceptar crear terceros
    $("#Documento_ModalCrearTerceros_BtnAceptar").dxButton({
        tabIndex: 8021308,
        text: "Guardar",
        type: "success",
        validationGroup: GrupoValidarTercero,
        onClick: function (e) {

            // Identificación
            $('#Documento_CrearTercero_Identificacion').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTercero,
                validationRules: [{
                    type: "required",
                    message: "La Identificación es requerida."
                }]
            });

            // Tipo de identificación
            $('#Documento_CrearTercero_TipoIden').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarTercero,
                validationRules: [{
                    type: "required",
                    message: "Campo Tipo de Identificación requerido."
                }]
            });

            // Primer apellido
            $('#Documento_CrearTercero_PrimerApellido').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTercero,
                validationRules: [{
                    type: "required",
                    message: "El primer Apellido/Razón Social es requerido."
                },
                {
                    type: "stringLength",
                    max: 150,
                    min: 0,
                    message: "El primer apellido/Razón Social no puede ser mayor a los 150 caracteres"

                }]
            });

            // Segundo apellido
            $("#Documento_CrearTercero_SegundoApellido").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: "stringLength",
                    max: 50,
                    min: 0,
                    message: "El segundo apellido no puede ser mayor a los 50 caracteres"
                }]
            });

            // Primer nombre
            $('#Documento_CrearTercero_PrimerNombre').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTercero,
                validationRules: [{
                    type: 'custom', validationCallback: function (options) {
                        var nombre = $('input:text[name=Documento_CrearTercero_PrimerNombre]').val();
                        if ((Datos_Tercero_TipoPersona_Doc == '1') && (nombre == '')) {
                            options.rule.message = "Campo Primer Nombre requerido.";
                            return false;
                        } else {
                            return true;
                        }
                    }
                }]
            });

            // Segundo nombre
            $("#Documento_CrearTercero_SegundoNombre").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: "stringLength",
                    max: 50,
                    min: 0,
                    message: "El segundo nombre no puede ser mayor a los 50 caracteres"
                }]
            });

            // Correo Facturación Electrónica
            $('#Documento_CrearTercero_EmailFE').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTercero,
                validationRules: [
                    {
                        type: "email",
                        message: "El Email de Factura Electrónica no tiene el formato correcto"
                    }, {

                        type: "stringLength",
                        max: 200,
                        message: "El Email de Factura Electrónica no puede ser mayor a los 200 caracteres"
                    }]
            });

            // ---- Tipo de Persona
            $("#Documento_CrearTercero_TipoPersona").dxLookup({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: "required",
                    message: "Campo Tipo Persona requerido."
                }]
            });

            // Nombre comercial
            $("#Documento_CrearTercero_NombreComercial").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: "stringLength",
                    max: 150,
                    min: 0,
                    message: "El nombre comercial no puede ser mayor a los 150 caracteres"
                }]
            });

            // Teléfono
            $('#Documento_CrearTercero_Telefono').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTercero,
                validationRules: [{
                    type: "stringLength",
                    max: 80,
                    message: "El teléfono no puede ser mayor a los 80 caracteres."
                }]
            });


            // Dirección
            $('#Documento_CrearTercero_Direccion').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTercero,
                validationRules: [{
                    type: "stringLength",
                    max: 80,
                    message: "La dirección no puede ser mayor a los 80 caracteres."
                }]
            });

            // Régimen de Ventas
            $('#Documento_CrearTercero_RegimenV').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarTercero,
                validationRules: [{
                    type: "required",
                    message: "Campo Régimen Venta requerido."
                }]
            });

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarTerceroDoc();
            }
        },
    });

    // Botón para cerrar modal crear terceros
    $("#Documento_ModalCrearTerceros_BtnCancelar").dxButton({
        text: "Cancelar",
        type: "danger",
        onClick: function (e) {
            // Cerrar modal Cargar documento
            cerrarModal('Documento_ModalCrearTerceros');
            LimpiarCamposTerceroDoc();
        },
    });


    $("#BtnTercero_ConsultaDatosDian_Documento").dxButton({
        icon: "search",
        text: "Consulta Dian",
        type: "normal",
        onClick: function (e) {

            const idValidator = $("#Documento_CrearTercero_Identificacion").dxValidator("instance");
            const tipoIdValidator = $("#Documento_CrearTercero_TipoIden").dxValidator("instance");

            const idResult = idValidator.validate();
            const tipoIdResult = tipoIdValidator.validate();

            if (idResult.isValid && tipoIdResult.isValid) {
                SrvTerceros.ObtenerDatosDian(Datos_Tercero_Codigo_Doc, Datos_Tercero_TipoIden_Doc).then(function (response) {
                    descomponerNombre(response.RazonSocial)
                    $("#Documento_CrearTercero_EmailFE").dxTextBox({ value: response.EmailAdmin });
                });
            }
        }
    });

    function descomponerNombre(razonSocial) {
        const partes = razonSocial.trim().split(" ");

        if (partes.length > 0 && partes.length < 5) {
            const primerApellido = partes[0] || "";
            const segundoApellido = partes[1] || "";
            const primerNombre = partes[2] || "";
            const segundoNombre = partes[3] || "";

            $("#Documento_CrearTercero_PrimerApellido").dxTextBox({ value: primerApellido });
            $("#Documento_CrearTercero_SegundoApellido").dxTextBox({ value: segundoApellido });
            $("#Documento_CrearTercero_PrimerNombre").dxTextBox({ value: primerNombre });
            $("#Documento_CrearTercero_SegundoNombre").dxTextBox({ value: segundoNombre });
        } else {
            $("#Documento_CrearTercero_PrimerApellido").dxTextBox({ value: razonSocial });
            $("#Documento_CrearTercero_SegundoApellido").dxTextBox({ value: "" });
            $("#Documento_CrearTercero_PrimerNombre").dxTextBox({ value: "" });
            $("#Documento_CrearTercero_SegundoNombre").dxTextBox({ value: "" });
        }
    }

    var LimpiarCamposTerceroDoc = function () {
        $("#Documento_CrearTercero_Identificacion").dxTextBox({ value: '' }).dxValidator({ validationRules: [] });
        $("#Documento_CrearTercero_DV").dxTextBox({ value: '' });
        $("#Documento_CrearTercero_Nombre").dxTextBox({ value: '' });
        $("#Documento_CrearTercero_PrimerApellido").dxTextBox({ value: '' }).dxValidator({ validationRules: [] });
        $("#Documento_CrearTercero_SegundoApellido").dxTextBox({ value: '' }).dxValidator({ validationRules: [] });
        $("#Documento_CrearTercero_PrimerNombre").dxTextBox({ value: '' }).dxValidator({ validationRules: [] });
        $("#Documento_CrearTercero_SegundoNombre").dxTextBox({ value: '' }).dxValidator({ validationRules: [] });
        $("#Documento_CrearTercero_NombreComercial").dxTextBox({ value: '' }).dxValidator({ validationRules: [] });
        $("#Documento_CrearTercero_Telefono").dxTextBox({ value: Documento_telefono_tercero_defecto }).dxValidator({ validationRules: [] });
        $("#Documento_CrearTercero_Direccion").dxTextBox({ value: Documento_direccion_tercero_defecto }).dxValidator({ validationRules: [] });
        $("#Documento_CrearTercero_EmailFE").dxTextBox({ value: Documento_emailFE_tercero_defecto }).dxValidator({ validationRules: [] });
        $("#Documento_CrearTercero_TipoPersona").dxLookup({ value: Documento_tipoPersona_defecto }).dxValidator({ validationRules: [] });
        $("#Documento_CrearTercero_TipoIden").dxLookup({ value: Documento_tipoIdentificacion_defecto }).dxValidator({ validationRules: [] });
        $("#Documento_CrearTercero_RegimenV").dxLookup({ value: Documento_regimenVentas_defecto }).dxValidator({ validationRules: [] });
        $("#Documento_CrearTercero_TipoTercero").dxLookup({ value: Documento_tipotercero_tercero_defecto }).dxValidator({ validationRules: [] });
        $("#Documento_CrearTercero_Ciudad").dxLookup({ value: Documento_ciudad_tercero_defecto }).dxValidator({ validationRules: [] });
        $("#Documento_CrearTercero_Vendedor").dxLookup({ value: Documento_vendedor_tercero_defecto }).dxValidator({ validationRules: [] });

        $("#BtnTercero_ConsultaDatosDian_Documento").dxButton({ visible: true, disabled: true })

        $("#Documento_CrearTercero_DatosExtras").dxAccordion("instance").collapseItem(0);
    }

    function ConcatenarDoc() {
        var nombre_tercero = Datos_Tercero_PApellido_Doc + " " + Datos_Tercero_SApellido_Doc + " " + Datos_Tercero_PNombre_Doc + " " + Datos_Tercero_SNombre_Doc;
        $("#Documento_CrearTercero_Nombre").dxTextBox({
            value: nombre_tercero
        });
    }

    function CalcularDV_Doc() {
        SrvTerceros.ObtenerDv(Datos_Tercero_Codigo_Doc).then(function (response) {
            $("#Documento_CrearTercero_DV").dxTextBox({
                value: response.dv
            });
        });
    }

    function GuardarTerceroDoc() {
        // Validar tipo de identificación sea NI si tipo de persona es jurídica
        if (Datos_Tercero_TipoPersona_Doc == "2" && Datos_Tercero_TipoIden_Doc != "NI") {
            // Mostrar alerta
            LoadSwalBasic('error', 'Notificación', 'Las personas jurídicas no deben de tener como tipo de documento una cédula.', 'btn btn-danger', 'Aceptar');

            return;
        }

        var ObjTerceroDoc = ({

            StrIdTercero: Datos_Tercero_Codigo_Doc,
            IntDv: Datos_Tercero_Dv_Doc,
            StrNombre: Datos_Tercero_Nombre_Doc,
            StrApellido1: Datos_Tercero_PApellido_Doc,
            StrApellido2: Datos_Tercero_SApellido_Doc,
            StrNombre1: Datos_Tercero_PNombre_Doc,
            StrNombre2: Datos_Tercero_SNombre_Doc,
            StrNombreComercial: Datos_Tercero_NombreCom_Doc,
            StrDireccion: Datos_Tercero_Direccion_Doc,
            StrTelefono: Datos_Tercero_StrTelefono_Doc,
            IntTipoPersona: Datos_Tercero_TipoPersona_Doc,
            StrTipoId: Datos_Tercero_TipoIden_Doc,
            IntRegimen: Datos_Tercero_RegimenV_Doc,
            StrMailFE: Datos_Tercero_EmailFE_Doc,
            IntTipoTercero: Datos_Tercero_TipoTercero_Doc,
            StrCiudad: Datos_Tercero_Ciudad_Doc,
            StrSector: Valores_Defecto.TblSectoresDef,
            StrSucursal: Valores_Defecto.TblSucursalesDef,
            StrBarrio: Valores_Defecto.TblBarriosDef,
            StrVendedor: Datos_Tercero_Vendedor_Doc,
            StrEntidad: Valores_Defecto.TblEntidadesDef,
            StrCiudadBanco: Valores_Defecto.TblCiudadesDef,
            StrProvTecnologico: '0',
            StrCausaRetiro: '0',
            StrActividadEco: '01',
            IntRetenedorIca: 0,
            IntNoManejaBasesReteIva: 0,
            IntNoManejaBases: 0,
            IntContratoEstabilidad: 0,
            IntAutoRetenedor: 0,
            IntGranContribuyente: 0,
            IntTEstado: 1,
        });

        SrvTerceros.Guardar(ObjTerceroDoc).then(function (data) {
            cerrarModal('Documento_ModalCrearTerceros');
            $('#Documento_Tercero').dxLookup({ value: Datos_Tercero_Codigo_Doc });
        });
    }


    //var listaLookupDependencia = CargarListaLookup("/api/Vinculados/ConsultarPorTercero?tercero=" + txt_hgi_Documento_Tercero + "&valida_permiso=false", "Documento_Dependencia", "", "IntIdVinculado", "StrNombre");
    var listaDocumentoDependencia = $("#Documento_Dependencia").dxLookup({
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Dependencia',
        onValueChanged: function (e) {

            txt_hgi_Documento_Dependencia = e.value;
            var index = $("#Documento_Dependencia").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_Dependencia == undefined || txt_hgi_Documento_Dependencia == '') {
                // Agregar validación
                $("#Documento_Dependencia").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarGestionDocumento,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la dependencia"
                    }]
                });

                // Enfocar Dependencia
                listaDocumentoDependencia.focus();

            } else {
                $scope.TeclaEnterDocumentoDependenciaCtrl(txt_hgi_Documento_Dependencia);
            }

			if (e.event) {
            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
			}
        },
    });

    // Cargar lista Vendedores
    var listaLookupVendedor = CargarListaLookup("api/Vendedores/ObtenerLista?valida_permiso=false", "Documento_Vendedor", "Vendedores", "StrIdVendedor", "StrNombre");
    var listaDocumentoVendedor = $("#Documento_Vendedor").dxLookup({
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Vendedor',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_Vendedor = e.value;
            var index = $("#Documento_Vendedor").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_Vendedor == undefined || txt_hgi_Documento_Vendedor == '') {

                // Agregar validación
                $("#Documento_Vendedor").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarGestionDocumento,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar el vendedor"
                    }]
                });

                // Enfocar Vendedor
                listaDocumentoVendedor.focus();

            } else {
                $scope.TeclaEnterDocumentoVendedorCtrl(txt_hgi_Documento_Vendedor);
            }

			if (e.event) {
            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
			}
        },
    });

    // Cargar lista Terceros RefCia
    var listaLookupTerceroRefCia = CargarListaLookup("api/Terceros/Obtener?valida_permiso=false", "Documento_Tercero_RefCia", "Terceros", "StrIdTercero", "StrNombre");
    var listaDocumentoTerceroRefCia = $("#Documento_Tercero_RefCia").dxLookup({
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Tercero RefCia',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_Tercero_RefCia = e.value;
            var index = $("#Documento_Tercero_RefCia").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_Tercero_RefCia == undefined || txt_hgi_Documento_Tercero_RefCia == '') {
                // Agregar validación
                $("#Documento_Tercero_RefCia").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarGestionDocumento,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar el tercero refcia"
                    }]
                });
            } else {
                $scope.TeclaEnterDocumentoTercerosCtrl(txt_hgi_Documento_Tercero_RefCia);
            }

			if (e.event) {
            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
			}
        },
    });

    // Cargar lista Bodegas
    var listaLookupBodega = CargarListaLookup("api/Bodegas/ObtenerLista?valida_permiso=false", "Documento_Bodega", "Bodegas", "IntIdBodega", "StrBodega", 1);
    var listaDocumentoBodega = $("#Documento_Bodega").dxLookup({
        tabIndex: 4,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Bodega',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_Bodega = e.value;
            var index = $("#Documento_Bodega").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_Bodega == undefined || txt_hgi_Documento_Bodega == '') {
                // Agregar validación
                $("#Documento_Bodega").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarGestionDocumento,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la bodega"
                    }]
                });

                // Enfocar Bodega
                listaLookupBodega.focus();
            } else {
                $scope.TeclaEnterDocumentoBodegaCtrl(txt_hgi_Documento_Bodega);
            }

			if (e.event) {
            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
			}
        },
    });

    // Cargar lista BodegasD
    var listaLookupBodegasD = CargarListaLookup("api/Bodegas/ObtenerLista?valida_permiso=false", "Documento_Bodega_D", "Bodegas D", "IntIdBodega", "StrBodega", 1);
    var listaDocumentoBodegaD = $("#Documento_Bodega_D").dxLookup({
        tabIndex: 5,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Bodega D',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_Bodega_D = e.value;
            var index = $("#Documento_Bodega_D").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_Bodega_D == undefined || txt_hgi_Documento_Bodega_D == '') {
                // Agregar validación
                $("#Documento_Bodega_D").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarGestionDocumento,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la Bodega D"
                    }]
                });

                // Enfocar Bodega_D
                listaLookupBodegasD.focus();
            } else {
                //$scope.TeclaEnterDocumentoBodega_DCtrl(txt_hgi_Documento_Bodega_D); // No existe la función
                //$scope.TeclaEnterDocumentoBodegaCtrl(txt_hgi_Documento_Bodega_D);
            }

			if (e.event) {
            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
			}
        },
    });

    // Cargar lista Pedidos
    var listaLookupPedido = CargarListaLookup("", "Documento_Pedido", "Pedidos", "Codigo", "Descripcion", 1);
    var listaDocumentoPedido = $("#Documento_Pedido").dxLookup({
        tabIndex: 7,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Pedidos',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.

            txt_hgi_Documento_Pedido = e.value;
            var index = $("#Documento_Pedido").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_Pedido == undefined || txt_hgi_Documento_Pedido == '') {
                // Enfocar Pedido
                listaLookupPedido.focus();
            } else {
                $scope.TeclaEnterDocumentoPedidoCtrl(txt_hgi_Documento_Pedido);
                mostrar_btn_cargar_pedido();
            }

			if (e.event) {
            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
			}
        },
        onClosed: function (e) {
            var index = $("#Documento_Pedido").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(index);
        }
    });

    // Función para mostrar botón Cargar pedido
    function mostrar_btn_cargar_pedido() {
        const dxLookup_Documento_Pedido = $("#Documento_Pedido").dxLookup({
            fieldTemplate(data) {
                if (data != null) {
                    return getTemplateMarkup(data, 'custom-field');
                }
            },
        }).dxLookup("instance");

        function getTemplateMarkup(data, containerClass) {
            let numero_pedido = data.Descripcion;

            // Obtener número pedido
            if (numero_pedido == undefined) {
                numero_pedido = data.IntPedido;
            }

            return `<div class='${containerClass}'><div id='Documento_Descargar_Pedido' style='float: right; width: 28px; height: 20px;z-index: 99;position: relative;'></div><div>${numero_pedido}</div></div>`;
        }

        // Botón Descargar pedido
        $("#Documento_Descargar_Pedido").dxButton({
            icon: "download",
            type: "success",
            visible: true,
            onClick: function (e) {
                // Deshabilitar lista Pedidos
                $("#Documento_Pedido").dxLookup({ disabled: true });

                //LoadSwalConfirm('warning', 'Cargar Pedido', '¿Desea cargar el pedido ' + txt_hgi_Documento_Pedido + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarPedido);

                // Mostrar modal Cargar pedido
                swal.fire({
                    type: 'warning',
                    title: 'Cargar Pedido',
                    html: '¿Desea cargar el pedido ' + txt_hgi_Documento_Pedido + '?',
                    buttonsStyling: false,
                    confirmButtonClass: 'btn btn-success',
                    confirmButtonText: 'Aceptar',
                    cancelButtonClass: 'btn btn-danger',
                    cancelButtonText: 'Cancelar',
                    showCancelButton: true,
                }).then(function (result) {
                    // Habilitar lista Pedidos
                    $("#Documento_Pedido").dxLookup({ disabled: false });

                    // Cargar pedido
                    if (result.value) {
                        $rootScope.CargarPedido();
                    }
                });
            }
        });
    }

    // Cargar lista Transacciones Referencia
    //var listaLookupTransaccionR = CargarListaLookup("api/Transacciones/ObtenerLista?valida_permiso=false", "Documento_transaccion_ref", "Transacción de referencia", "IntIdTransaccion", "StrDescripcion", 2);
    var listaLookupTransaccionR = CargarListaLookupCD("api/Transacciones/ObtenerLista?tipo=1&valida_permiso=false", "Documento_transaccion_ref", "Transacción de referencia", "IntIdTransaccion", "StrDescripcion", 2);
    var listaDocumentoTransaccionR = $("#Documento_transaccion_ref").dxLookup({
        tabIndex: 8,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Transacción de referencia',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_transaccion_ref = e.value;
            var index = $("#Documento_transaccion_ref").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_transaccion_ref == undefined || txt_hgi_Documento_transaccion_ref == '') {
                // Agregar validación
                $("#Documento_transaccion_ref").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarGestionDocumento,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la transacción de referencia"
                    }]
                });

                // Enfocar Transacción de Referencia
                listaDocumentoTransaccionR.focus();
            } else {
                $scope.TeclaEnterDocumentoTransaccionAuxCtrl(txt_hgi_Documento_transaccion_ref);
            }

			if (e.event) {
            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
			}
        },
    });

    //Documento Referencia
    $("#txtDocumento_Referencia").dxNumberBox({
        value: 0,
        tabIndex: 9,
        accessKey: "txtDocumento_Referencia",
        inputAttr: {
            style: "text-align: right;",
        },
        label: 'Documento de referencia',
        onValueChanged: function (data) {
            txt_hgi_DocRef = data.value;
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Referencia");
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionDocumento,
        validationRules: [
            {
                type: "required",
                message: "Debe Indicar el documento Referencia"
            },
            {
                type: "stringLength",
                max: 10,
                min: 0,
                message: "Documento referencia no puede ser mayo a 10 digitos"
            },
            {
                type: "range",
                min: 0,
                message: "Documento referencia no puede ser negativo"
            }
        ]
    });

    // Cartera
    $("#txtDocumento_Cartera").dxCheckBox({
        value: false,
        tabIndex: 6,
        accessKey: "txtDocumento_Cartera",
        text: 'Cartera',
        iconSize: 20,
        onKeyDown: function (data) {
            if (data.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Cartera");
            }
        },
        onValueChanged: function (e) {
            ConfigurarIndexDocumento();
            $("#txtDocumento_Fecha_Vence").dxDateBox({ visible: e.value })
        }
    });

    // Cargar lista Clases
    var listaLookupClase = CargarListaLookup("api/Clases/ObtenerLista?valida_permiso=false", "Documento_CboDocumentoClase", "Clases", "StrIdClase", "StrDescripcion", 10);
    var listaDocumentoClase = $("#Documento_CboDocumentoClase").dxLookup({
        tabIndex: 10,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Clase',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_CboDocumentoClase = e.value;
            var index = $("#Documento_CboDocumentoClase").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_CboDocumentoClase == undefined || txt_hgi_Documento_CboDocumentoClase == '') {
                // Agregar validación
                $("#Documento_CboDocumentoClase").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarGestionDocumento,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la clase"
                    }]
                });

                // Enfocar clase
                listaDocumentoClase.focus();
            } else {
                $scope.TeclaEnterCboDocumentoClaseCtrl(txt_hgi_Documento_CboDocumentoClase);
            }

			if (e.event) {
            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
			}
        },
    });

    //Fecha del documento
    $("#txtDocumento_Fecha").dxDateBox({
        value: txt_hgi_Documento_fecha,
        dataType: "date",
        accessKey: "txtDocumento_Fecha",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 11,
        label: 'Fecha',
        onValueChanged: function (data) {
            if (data.value == "") {
                txt_hgi_Documento_fecha = "";
            } else {
                txt_hgi_Documento_fecha = new Date(data.value).toDateString();
                $("#txtDocumento_Fecha_Vence").dxDateBox({ min: txt_hgi_Documento_fecha });
                if (txt_hgi_Documento_Plazo != '') {
                    var fecha = new Date(txt_hgi_Documento_fecha);
                    var dias = txt_hgi_Documento_Plazo;
                    fecha.setDate(fecha.getDate() + parseInt(dias));
                    $("#txtDocumento_Fecha_Vence").dxDateBox({ value: new Date(fecha).toDateString() });
                } else {
                    $("#txtDocumento_Fecha_Vence").dxDateBox({ value: new Date(txt_hgi_Documento_fecha).toDateString() });
                }
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Fecha");
            }
        }
    });

    //Fecha vence	
    $("#txtDocumento_Fecha_Vence").dxDateBox({
        value: txt_hgi_Documento_fecha_vence,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        accessKey: "txtDocumento_Fecha_Vence",
        tabIndex: 12,
        label: 'Fecha de vencimiento',
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Documento_fecha_vence = null;
                $("#txtDocumento_Plazo").dxNumberBox({ value: 0 });
            } else {
                txt_hgi_Documento_fecha_vence = new Date(data.value).toDateString();

                var fecha1 = new Date(txt_hgi_Documento_fecha_vence).toISOString();
                var fecha2 = new Date(txt_hgi_Documento_fecha).toISOString();

                var diferencia = new Date(fecha1) - new Date(fecha2);

                var diferenciaDias = diferencia / (1000 * 3600 * 24);

                $("#txtDocumento_Plazo").dxNumberBox({ value: Math.round(diferenciaDias) });
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Fecha_Vence");
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionDocumento,
    });

    //Plazo
    $("#txtDocumento_Plazo").dxNumberBox({
        value: "0",
        tabIndex: 13,
        accessKey: "txtDocumento_Plazo",
        label: 'Plazo',
        inputAttr: {
            style: "text-align: right;",
        },
        onValueChanged: function (data) {
            txt_hgi_Documento_Plazo = data.value;
            if (txt_hgi_Documento_Plazo != '') {
                var fecha = new Date(txt_hgi_Documento_fecha);
                var dias = txt_hgi_Documento_Plazo;
                fecha.setDate(fecha.getDate() + parseInt(dias));
                $("#txtDocumento_Fecha_Vence").dxDateBox({ value: new Date(fecha).toDateString() });
            } else {
                $("#txtDocumento_Fecha_Vence").dxDateBox({ value: new Date(txt_hgi_Documento_fecha).toDateString() });
            }

        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Plazo");
            }
        }
    });

    //Descuento
    $("#txtDocumento_Descuento").dxNumberBox({
        value: 0,
        tabIndex: 14,
        label: 'Descuento',
        inputAttr: {
            style: "text-align: right;",
        },
        min: 0,
        max: 1,
        step: 0.01,
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        accessKey: "txtDocumento_Descuento",
        onValueChanged: function (data) {
            txt_hgi_Documento_Descuento = data.value;
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Descuento");
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionDocumento,
        validationRules: [{
            type: "range",
            max: 1,
            min: 0,
            message: "Porcentaje de descuento fuera de rango"
        }]
    });

    //General*********************************************************************************************************
    //Carga inicial Ubicación******************************************************************************************

    // Cargar lista Sucursales
    var listaLookupSucursal = CargarListaLookup("api/Sucursales/ObtenerLista?valida_permiso=false", "Documento_Sucursal", "Sucursales", "StrIdSucursal", "StrDescripcion", 8);
    //var listaLookupSucursal = CargarListaLookup("api/Sucursales/Consultar?valida_permiso=false", "Documento_Sucursal", "Sucursales", "Codigo", "Descripcion", 8);    
    var listaDocumentoSucursal = $("#Documento_Sucursal").dxLookup({
        tabIndex: 15,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Sucursal',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_Sucursal = e.value;
            var index = $("#Documento_Sucursal").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_Sucursal == undefined || txt_hgi_Documento_Sucursal == '') {
                // Agregar validación
                $("#Documento_Sucursal").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarGestionDocumento,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la sucursal"
                    }]
                });

                // Enfocar Sucursal
                listaLookupSucursal.focus();
            } else {
                $scope.TeclaEnterDocumentoSucursalCtrl(txt_hgi_Documento_Sucursal);
            }

			if (e.event) {
            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
			}
        },
    });

    // Cargar lista Centros de Costo
    var listaLookupCcosto = CargarListaLookup("api/CentrosCostos/ObtenerLista?valida_permiso=false", "Documento_Ccosto", "Centros de costo", "StrIdCCosto", "StrDescripcion", 8);
    //var listaLookupCcosto = CargarListaLookup("api/CentrosCostos/Consultar?valida_permiso=false", "Documento_Ccosto", "Centros de costo", "Codigo", "Descripcion", 8);
    var listaDocumentoCcosto = $("#Documento_Ccosto").dxLookup({
        tabIndex: 16,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Centro de costo',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_Ccosto = e.value;
            var index = $("#Documento_Ccosto").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_Ccosto == undefined || txt_hgi_Documento_Ccosto == '') {
                // Agregar validación
                $("#Documento_Ccosto").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarGestionDocumento,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar el centro de costo"
                    }]
                });

                // Enfocar Centro de costo
                listaLookupCcosto.focus();
            } else {
                //$scope.TeclaEnterDocumentoCcostoCtrl(txt_hgi_Documento_Ccosto);
            }

			if (e.event) {
            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
			}
        },
    });

    // Cargar lista Subcentros de Costo
    var listaLookupSubCcosto = CargarListaLookup("api/SubCentrosCostos/ObtenerLista?valida_permiso=false", "Documento_SubCcosto", "Subcentros de costo", "StrIdSubCCosto", "StrDescripcion", 8);
    var listaDocumentoSubCcosto = $("#Documento_SubCcosto").dxLookup({
        tabIndex: 17,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Subcentro de costo',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_SubCcosto = e.value;
            var index = $("#Documento_SubCcosto").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_SubCcosto == undefined || txt_hgi_Documento_SubCcosto == '') {
                // Agregar validación
                $("#Documento_SubCcosto").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarGestionDocumento,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar el subcentro de costo"
                    }]
                });

                // Enfocar Subcentro de Costo
                listaLookupSubCcosto.focus();
            } else {
                //$scope.TeclaEnterDocumentoSubCcostoCtrl(txt_hgi_Documento_SubCcosto);
            }

			if (e.event) {
            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
			}
        },
    });

    // Cargar lista Monedas
    var listaLookupMoneda = CargarListaLookup("api/Monedas/ObtenerLista?valida_permiso=false", "Documento_Moneda", "Monedas", "StrIdMoneda", "StrDescripcion", 8);
    //var listaLookupMoneda = CargarListaLookup("api/Monedas/Consultar?valida_permiso=false", "Documento_Moneda", "Monedas", "Codigo", "Descripcion", 8);
    var listaDocumentoMoneda = $("#Documento_Moneda").dxLookup({
        tabIndex: 18,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Moneda',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_Moneda = e.value;
            var index = $("#Documento_Moneda").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_Moneda == undefined || txt_hgi_Documento_Moneda == '') {
                $("#Documento_Moneda").dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionDocumento,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la moneda"
                    }]
                });
                listaLookupMoneda.focus();
            } else {
                $scope.TeclaEnterDocumentoMonedaCtrl(txt_hgi_Documento_Moneda);
            }

			if (e.event) {
            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
			}
        },
    });

    // Cargar lista Notas DIAN
    //var listaLookupNotasDIAN = CargarListaLookup("api/ConceptosNotasDIAN/Consultar?valida_permiso=false", "Documento_NotasDIAN", "Notas DIAN", "IntIdCodigo", "StrDescripcion", 8);
    var listaLookupNotasDIAN = CargarListaLookup("", "Documento_NotasDIAN", "Notas DIAN", "Codigo", "Descripcion", 8);
    var listaDocumentoNotasDIAN = $("#Documento_NotasDIAN").dxLookup({
        tabIndex: 19,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Notas DIAN',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_NotasDIAN = e.value;
            var index = $("#Documento_NotasDIAN").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_NotasDIAN == undefined || txt_hgi_Documento_NotasDIAN == '') {
                listaLookupNotasDIAN.focus();
            } else {
                $scope.TeclaEnterDocumentoNotasDIANCtrl(txt_hgi_Documento_NotasDIAN);
            }

			if (e.event) {
            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
			}
        },
    }).dxValidator({
        validationGroup: ValidarGestionDocumento,
        validationRules: [
            {
                type: 'custom',
                validationCallback: function (options) {
                    if (ValidarReqeuridoNotasDIAN()) {
                        options.rule.message = "Debe seleccionar la nota DIAN";
                        return false;
                    } else {
                        return true;
                    }
                }
            }
        ]
    });

    ///Se hace validaciones para que las notas dian sean requeridas, solo cuando la transaccion es de tipo nota.
    function ValidarReqeuridoNotasDIAN() {
        if (configuracion_transaccion_documento.notas_dian) {
            var valor_notas_dian = $("#Documento_NotasDIAN").dxLookup("instance").option().value;
            if (valor_notas_dian == '' || valor_notas_dian == null || valor_notas_dian == undefined) {
                return true;
            } else {
                return false;
            }
        } else {
            return false;
        }
    }

    //Documento Referencia1
    $("#txtDocumento_Referencia1").dxTextBox({
        tabIndex: 20,
        accessKey: "txtDocumento_Referencia1",
        inputAttr: {
            style: "text-align:right;",
            id: "txtDocumento_Referencia1_Index"
        },
        label: 'Referencia 1',
        onValueChanged: function (data) {
            txt_hgi_Documento_Referencia1 = data.value;
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Referencia1");
            }
        }
    });

    // Cargar cuotas
    $("#Documento_Cuotas").dxNumberBox({
        label: "Cuotas",
        value: 0,
        min: 0,
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
        onValueChanged: function (data) {
            txt_hgi_Documento_Cuotas = data.value;
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                var index = $("#Documento_Cuotas").dxNumberBox("instance").option().tabIndex;
                envia_foco_al_siguiente_campo(index);
            }
        }
    });

    // Cargar lista intervalo cuotas
    var listaLookupIntervaloCuotas = CargarListaLookup("", "Documento_IntervaloCuotas", "", "ID", "Descripcion");
    var listaDocumentoIntervaloCuotas = $("#Documento_IntervaloCuotas").dxLookup({
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: data_cartera_IntervaloCuotas
        }),
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Intervalo',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_IntervaloCuotas = e.value;
            var index = $("#Documento_IntervaloCuotas").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_IntervaloCuotas == undefined || txt_hgi_Documento_IntervaloCuotas == '') {
                // Agregar validación
                $("#Documento_IntervaloCuotas").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarGestionDocumento,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar el intervalo de cuotas"
                    }]
                });

                // Enfocar Intervalo
                listaLookupIntervaloCuotas.focus();
            } else {
                TeclaEnterDocumento("Documento_IntervaloCuotas");
            }

			if (e.event) {
            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
			}
        },
        onClosed: function (e) {
            var index = $("#Documento_IntervaloCuotas").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(index);
        }
    });

    // Formas de pago
    var listaLookupFormaPago = CargarListaLookup("api/FEListasApi/ConsultarListaNew?codigo_lista=2", "Documento_FormasPagoDIAN", "Formas de pago DIAN", "CodigoItem", "DescripcionItem", 10);
    var listaDocumentoFormaPago = $("#Documento_FormasPagoDIAN").dxLookup({
        tabIndex: 21,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Forma de pago',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.

            txt_hgi_Documento_FormasPagoDIAN = e.value;
            var index = $("#Documento_FormasPagoDIAN").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_FormasPagoDIAN === null || txt_hgi_Documento_FormasPagoDIAN === '') {
                // Agregar validación
                $("#Documento_FormasPagoDIAN").dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionDocumento,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar una forma de pago"
                    }]
                });

                // Enfocar Formaas de Pago
                listaLookupFormaPago.focus();
            } else {
                TeclaEnterDocumento("Documento_FormasPagoDIAN");
            }

			if (e.event) {
            // Enfocar siguiente campo
            envia_foco_al_siguiente_campo(index);
			}
        },
        onClosed: function (e) {
            TeclaEnterDocumento("Documento_FormasPagoDIAN");
            var index = $("#Documento_FormasPagoDIAN").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(index);
        }
    });

    // Cargar lista Conceptos documento adicional
    //var listaLookupCptoDocAdicional = CargarListaLookup("api/ConceptosDocAdicionalDIAN/Consultar", "Documento_Cpto_Doc_Adicional", "Conceptos documento adicional", "Codigo", "Descripcion", 11);
    var listaLookupCptoDocAdicional = CargarListaLookup("api/ConceptosDocAdicionalDIAN/ConsultarNew", "Documento_Cpto_Doc_Adicional", "Conceptos documento adicional", "StrIdCodigo", "StrDescripcion", 11);
    var listaDocumentoCptoDocAdicional = $("#Documento_Cpto_Doc_Adicional").dxLookup({
        tabIndex: 22,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Concepto documento adicional',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Documento_CptoDocAdicional = e.value;
            var index = $("#Documento_Cpto_Doc_Adicional").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_CptoDocAdicional == undefined || txt_hgi_Documento_CptoDocAdicional == '') {
                listaLookupCptoDocAdicional.focus();
            } else {
                $scope.TeclaEnterDocumento_Cpto_Doc_AdicionalCtrl(txt_hgi_Documento_CptoDocAdicional);
            }

			if (e.event) {
            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
			}
        },
    });

    $("#txtDocumento_Fecha1").dxDateBox({
        value: txt_hgi_Documento_fecha1,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 23,
        accessKey: "txtDocumento_Fecha1",
        label: 'Fecha 1',
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Documento_fecha1 = null;
            } else {
                txt_hgi_Documento_fecha1 = new Date(data.value).toDateString();
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Fecha1");
            }
        }
    });

    $("#txtDocumento_Fecha2").dxDateBox({
        value: txt_hgi_Documento_fecha2,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 24,
        accessKey: "txtDocumento_Fecha2",
        label: 'Fecha 2',
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Documento_fecha2 = null;
            } else {
                txt_hgi_Documento_fecha2 = new Date(data.value).toDateString();
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Fecha2");
            }
        }
    });

    $("#txtDocumento_Fecha3").dxDateBox({
        value: txt_hgi_Documento_fecha3,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 25,
        accessKey: "txtDocumento_Fecha3",
        label: 'Fecha 3',
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Documento_fecha3 = null;
            } else {
                txt_hgi_Documento_fecha3 = new Date(data.value).toDateString();
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Fecha3");
            }
        }
    });

    $("#txtDocumento_Fecha4").dxDateBox({
        value: txt_hgi_Documento_fecha4,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 26,
        accessKey: "txtDocumento_Fecha4",
        label: 'Fecha 4',
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Documento_fecha4 = null;
            } else {
                txt_hgi_Documento_fecha4 = new Date(data.value).toDateString();
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento("txtDocumento_Fecha4");
            }
        }
    });

    //Ubicación******************************************************************************************

    //Detalle documento			
    //Consultar Detalle de productos
    //ConsultarDetalleProductos("");
    function ConsultarDetalleProductos(data) {
        var enter_ultimo = 0;

        if (data == undefined || data == "") {
            // Agregar fila vacía al grid
            documento_productos = detalle_en_blanco.detalles;
            //$("#Documento_Bodega").dxLookup({ disabled: false });
        } else {
            if (data.detalles.length === 0) {
                // Agregar fila vacía al grid
                documento_productos = detalle_en_blanco.detalles;
                $("#Documento_Bodega").dxLookup({ disabled: false });
            } else {
                documento_productos = data.detalles;
                if (configuracion_transaccion_documento.control_existencias === 2 && (configuracion_transaccion_documento.tipo_movimiento === 20 || configuracion_transaccion_documento.tipo_movimiento === 4)) {
                    $("#Documento_Bodega").dxLookup({ disabled: true });
                }
            }
        }

        AlmacenDocumentos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: documento_productos,
            onPush: function (changes) {
                $("#gridDocumentos").dxDataGrid("instance").refresh();
            },
        });

        consecutivoProducto = 0;
        $("#gridDocumentos").dxDataGrid({
            dataSource: {
                store: AlmacenDocumentos,
                reshapeOnPush: true,
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: false,
            noDataText: "Sin productos para mostrar",
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 1000
            },
            //scrolling: {
            //	mode: "virtual"
            //},
            onFocusedCellChanging: function (e) {

                var dataField = e.component.getVisibleColumns()[e.newColumnIndex].dataField;
                var valor = e.rows[e.newRowIndex].data.StrProducto;
                var valorlote = e.rows[e.newRowIndex].data.StrLote;
                var valortalla = e.rows[e.newRowIndex].data.StrTalla;
                var valorcolor = e.rows[e.newRowIndex].data.StrColor;

                try {
                    detalle_documento_actual = e.rows[e.newRowIndex].data;
                } catch (e) {
                    console.log("Error: ", e);
                }

                registro_anterior = e.prevRowIndex + 1;
                registro_actual = e.newRowIndex + 1;

                if (registro_anterior != registro_actual) {
                    prod_maneja_lote = true;
                    if (registro_anterior > 0) {
                        try {
                            var datos = $("#txtDocumento_Detalle_Boton_" + registro_anterior);
                            setTimeout(function () {
                                if (datos[0].accessKey == "si") {
                                    $("#wait").show();
                                    ActualizarDocumentoDetalle(e.rows[e.prevRowIndex].data, registro_anterior);
                                }
                            }, 10);
                        } catch (e) {
                        }
                    }
                } else {
                    if (e.prevColumnIndex != e.newColumnIndex) {
                        if (dataField == 'StrProducto') {
                            $rootScope.validaExistencia(valor, registro_actual, false);
                        } else if (dataField == 'StrLote' || dataField == 'StrTalla' || dataField == 'StrColor') {
                            $rootScope.validaExistenciaLotes(valor, registro_actual, valorlote, valortalla, valorcolor, true);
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
                $('#gridDocumentos tr td').keydown(function (data) {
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

                    if (data.key === "Escape" || data.key === "F1") {

                        data.preventDefault();

                        const tdElement = $(this);
                        const trElement = tdElement.closest("tr");
                        const rowIndex = trElement.index();

                        const rowData = $("#gridDocumentos").dxDataGrid("instance").getVisibleRows()[rowIndex].data;

                        if (!rowData.IdSeguridad || rowData.IdSeguridad === "") {
                            limpiarFila(rowIndex);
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
                        if (!options.row.isNewRow) {
                            // Obtener consecutivo
                            consecutivoProducto = (options.row.loadIndex + 1);

                            // Mostrar consecutivo
                            $('<span>' + (consecutivoProducto) + '</span>').appendTo(container);
                        }
                    },
                    allowEditing: false,
                    cssClass: "centrarTextoVerticalmente"
                },

                //IdSeguridad
                {
                    caption: "",
                    dataField: "IdSeguridad",
                    width: 0,
                    visible: false,
                    cellTemplate: function (container, options) {
                        $('<hidden>')
                            .append($('<hidden  id="txtIdSeguridad_' + consecutivoProducto + '">' + options.data.IdSeguridad + '</hidden>'))
                            .appendTo(container);
                    },
                },

                //Código Producto
                {
                    caption: "Producto",
                    dataField: "StrProducto",
                    width: "15%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    cssClass: 'remover_padding',
                    cellTemplate: function (container, options) {
                        Documento_Indice++;
                        $('<div id="txtDocumento_Detalle_Producto_' + consecutivoProducto + '"></div>').dxTextBox({
                            value: options.data.StrProducto,
                            name: "txtDocumento_Detalle_Producto_" + consecutivoProducto,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtDocumento_Detalle_Producto_cursor_" + consecutivoProducto,
                            },
                            tabIndex: Documento_Indice,
                            accessKey: "codigo_producto",
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_cantidad_decimales
                            },
                            onValueChanged: function (data) {

                                if (data.previousValue != "") {
                                    $("#txtDocumento_Detalle_Boton_" + consecutivoProducto).dxButton({ disabled: true })
                                }

                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrProducto = data.value;
                                ValidarCodigo(indice);
                                if ($('#txtDocumento_Detalle_Descripcion_' + indice).text() != "") {
                                    //ActualizarDocumentoDetalle(detalle);
                                    Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                    IrAlSiguienteRegistro(options.row.rowIndex + 1);
                                }

                            },
                            onFocusIn: function (data) {
                                var valor = options.data.StrProducto;
                                var index = options.row.rowIndex + 1;

                                if (valor != '' && (registro_anterior != registro_actual)) {
                                    registro_anterior = index;
                                    registro_actual = index;
                                    $rootScope.validaExistencia(valor, index, true);
                                }
                            },
                            onFocusOut: function (data) {
                                //if ($('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == "" || $('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == undefined) {
                                //    ValidarCodigo(options.row.rowIndex + 1);
                                //}
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    var valorProducto = data.event.target.value;

                                    if (valorProducto && valorProducto.trim() !== "") {
                                        IrAlSiguienteRegistro(options.row.rowIndex + 1);
                                    } else {

                                        data.event.preventDefault();

                                        $('#txtDocumento_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text("");
                                        $('#txtDocumento_Detalle_ValorUnitario_' + (options.row.rowIndex + 1)).dxNumberBox("instance").option("value", 0);
                                        if (configuracion_transaccion_documento.det_mostrar_pordesc) {
                                            $('#txtDocumento_Detalle_Porcentaje_Des_' + (options.row.rowIndex + 1)).dxNumberBox("instance").option("value", 0);
                                        }
                                        if (configuracion_transaccion_documento.det_mostrar_valordesc) {
                                            $('#txtDocumento_Detalle_VrDes_' + (options.row.rowIndex + 1)).dxNumberBox("instance").option("value", 0);
                                        }
                                        $('#txtDocumento_Detalle_total_' + (options.row.rowIndex + 1)).text(FormatoHgi.monto(0, ptro_gen_valor_decimales_d));
                                        $('#txtDocumento_Detalle_VrIva_' + (options.row.rowIndex + 1)).text(FormatoHgi.monto(0, ptro_gen_valor_decimales_d));
                                        $('#txtDocumento_Detalle_VrImpuesto_' + (options.row.rowIndex + 1)).text(FormatoHgi.monto(0, ptro_gen_valor_decimales_d));
                                        $('#txtDocumento_Detalle_VrImpuesto2_' + (options.row.rowIndex + 1)).text(FormatoHgi.monto(0, ptro_gen_valor_decimales_d));
                                        if (configuracion_transaccion_documento.det_mostrar_costo) {
                                            $('#txtDocumento_Detalle_VrCosto_' + (options.row.rowIndex + 1)).dxNumberBox("instance").option("value", "");
                                        }
                                        $('#txtDocumento_Detalle_VrImpPlastico_' + (options.row.rowIndex + 1)).text(FormatoHgi.monto(0, ptro_gen_valor_decimales_d));
                                        $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                    }
                                }

                                if (data.event.key == "F4") {
                                    documento_detalle_activo = options.data;
                                    AbrirModalDocumentoDetalleProductos(options.row.rowIndex + 1, "");
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_Detalle_Producto_" + consecutivoProducto,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        AbrirModalDocumentoDetalleProductos(options.row.rowIndex + 1, "Boton");
                                    }
                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                            validationRules: [
                                {
                                    type: "required",
                                    min: configuracion_transaccion_documento.det_cantidad_minima,
                                    message: "La cantidad minima es " + configuracion_transaccion_documento.det_cantidad_minima
                                },
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Producto invalido"
                                }]
                        }).appendTo(container);
                    }
                },

                //Nombre Producto
                {
                    caption: "Descripción",
                    dataField: "StrDescripcion",
                    width: "35%",
                    visible: true,
                    allowFiltering: false,
                    allowSorting: false,
                    cssClass: "centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        var titulo = "title = '" + options.data.StrDescripcion.toString() + "'";
                        $("<span class='ng-pristine ng-untouched ng-valid ng-empty'  id='txtDocumento_Detalle_Descripcion_" + consecutivoProducto + "'" + titulo + "  >" + options.data.StrDescripcion + "</span>").appendTo(container);
                    }
                },

                //Producto Gratis
                {
                    caption: "Gratis",
                    dataField: "IntGratis",
                    width: "7%",
                    visible: configuracion_transaccion_documento.det_mostrar_producto_gratis,
                    allowFiltering: true,
                    allowSorting: false,
                    cssClass: "centrarTextoVerticalmente",
                    disabled: !data.habilitar_documento,
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_mostrar_producto_gratis) {
                            Documento_Indice++;
                        }
                        $('<div id="txtDocumento_Detalle_Producto_Gratis_' + consecutivoProducto + '"></div>').dxCheckBox({
                            value: options.data.IntGratis,
                            name: "txtDocumento_Detalle_Producto_Gratis_cursor_" + consecutivoProducto,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                style: "text-align:center;",
                                accessKey: "txtDocumento_Detalle_Producto_Gratis_" + consecutivoProducto,
                                id: "txtDocumento_Detalle_Producto_Gratis_" + consecutivoProducto,
                            },
                            tabIndex: Documento_Indice,
                            onValueChanged: function (data) {
                                detalle = options.data;
                                detalle.IntGratis = data.value;
                                options.value = data.component._parsedValue;
                                Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            onContentReady: function (data) {
                                var indice = options.row.rowIndex + 1;
                                setTimeout(function () {

                                    $("input[name='txtDocumento_Detalle_Producto_Gratis_cursor_" + indice + "']").parent().keydown(function (event) {
                                        event.preventDefault();
                                        if (configuracion_transaccion_documento.compra_electronica) {
                                            var datos = $("#txtDocumento_Detalle_Boton_" + (indice));
                                            detalle = options.data;
                                            detalle.IntGratis = data.component._parsedValue;
                                            ActualizarDocumentoDetalle(detalle, (indice));
                                        } else {
                                            if (configuracion_transaccion_documento.det_producto_cubierto) {
                                                setTimeout(function () { $('input[name="txtDocumento_Detalle_Producto_Cubierto_cursor_' + indice + '"]').parent().focus() }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote && prod_maneja_lote == true) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_Lote_cursor_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_Talla_cursor_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_Color_cursor_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_serie) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_Serie_cursor_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_serie1) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_Serie1_cursor_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_serie2) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_Serie2_cursor_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_serie3) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_Serie3_cursor_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_manejadocref) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_DocRefD_cursor_' + indice).focus(); }, 200);
                                            } else if ((configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor != 1)) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_Cantidad_cursor_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_factor) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_Factor_cursor_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_capturar_valor_unitario) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_ValorUnitario_cursor_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_capturar_pordesc) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_Porcentaje_Des_cursor_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_capturar_valordesc) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_VrDes_cursor_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_intfecha1) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_Fecha1_cursor_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_intfecha2) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_Fecha2_cursor_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_sucursal) {
                                                setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_ccosto) {
                                                setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_subccosto) {
                                                setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_VrCosto_cursor_' + indice).focus(); }, 200);
                                            } else {
                                                setTimeout(function () { $('#txtDocumento_Detalle_Boton_' + indice).focus(); }, 200);
                                            }

                                        }
                                    });
                                }, 1000);
                            },
                        }).appendTo(container);
                    }
                },

                //Producto Cubiertos (Dias sin Iva)
                {
                    caption: "Cubierto",
                    dataField: "IntBienCubierto",
                    width: "6%",
                    visible: configuracion_transaccion_documento.det_producto_cubierto,
                    allowFiltering: false,
                    allowSorting: false,
                    cssClass: "centrarTextoVerticalmente",
                    alignment: 'center',
                    disabled: !data.habilitar_documento,
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_producto_cubierto) {
                            Documento_Indice++;
                        }
                        $('<div id="txtDocumento_Detalle_Producto_Cubierto_' + consecutivoProducto + '"></div>').dxCheckBox({
                            value: (options.data.IntBienCubierto == 1) ? true : false,
                            name: "txtDocumento_Detalle_Producto_Cubierto_cursor_" + consecutivoProducto,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                style: "text-align:center;",
                                accessKey: "txtDocumento_Detalle_Producto_Cubierto_" + consecutivoProducto,
                                id: "txtDocumento_Detalle_Producto_Cubierto_" + consecutivoProducto,
                            },
                            tabIndex: Documento_Indice,
                            onValueChanged: function (data) {
                                detalle = options.data;
                                detalle.IntBienCubierto = (data.value) ? 1 : 0;
                                options.value = data.component._parsedValue;
                                Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            onContentReady: function (data) {
                                var indice = options.row.rowIndex + 1;
                                setTimeout(function () {
                                    $("input[name='txtDocumento_Detalle_Producto_Cubierto_cursor_" + indice + "']").parent().keydown(function (event) {
                                        event.preventDefault();
                                        if (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote && prod_maneja_lote == true) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_Lote_cursor_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_Talla_cursor_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_Color_cursor_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_serie) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_Serie_cursor_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_serie1) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_Serie1_cursor_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_serie2) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_Serie2_cursor_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_serie3) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_Serie3_cursor_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_manejadocref) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_DocRefD_cursor_' + indice).focus(); }, 200);
                                        } else if ((configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor != 1)) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_Cantidad_cursor_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_factor) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_Factor_cursor_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_capturar_valor_unitario) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_ValorUnitario_cursor_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_capturar_pordesc) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_Porcentaje_Des_cursor_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_capturar_valordesc) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_VrDes_cursor_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_intfecha1) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_Fecha1_cursor_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_intfecha2) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_Fecha2_cursor_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_sucursal) {
                                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_ccosto) {
                                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_subccosto) {
                                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_VrCosto_cursor_' + indice).focus(); }, 200);
                                        } else {
                                            setTimeout(function () { $('#txtDocumento_Detalle_Boton_' + indice).focus(); }, 200);
                                        }
                                    });
                                }, 1000);
                            }
                        }).appendTo(container);
                    }
                },

                //Lote
                {
                    caption: (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote) ? Valores_Defecto.StrNombreLote : "",
                    dataField: "StrLote",
                    width: "15%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote) ? true : false,
                    cssClass: 'remover_padding',
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                            Documento_Indice++;
                        }
                        //Documento_Indice++;
                        $('<div id="txtDocumento_Detalle_Lote_' + consecutivoProducto + '"></div>').dxTextBox({
                            value: options.data.StrLote,
                            name: "txtDocumento_Detalle_Lote_" + consecutivoProducto,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtDocumento_Detalle_Lote_cursor_" + consecutivoProducto,
                            },
                            tabIndex: Documento_Indice,
                            accessKey: "codigo_lote",
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrLote = data.value;
                                ValidarCodigoLote(indice);
                                Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                                    $('#txtDocumento_Detalle_Talla_' + indice).dxTextBox({ value: "" });
                                }

                                if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                                    $('#txtDocumento_Detalle_Color_' + indice).dxTextBox({ value: "" });
                                }
                            },
                            onFocusOut: function (data) {
                                //ValidarCodigoLote(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var codigo_producto = options.data.StrProducto;
                                var codigo_lote = options.data.StrLote;
                                var codigo_talla = options.data.StrTalla;
                                var codigo_color = options.data.StrColor;
                                var index = options.row.rowIndex + 1;

                                if (codigo_producto != '' && codigo_lote != '' && (registro_anterior != registro_actual)) {
                                    registro_anterior = index;
                                    registro_actual = index;
                                    $rootScope.validaExistenciaLotes(codigo_producto, index, codigo_lote, codigo_talla, codigo_color, true);
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "F4") {
                                    documento_detalle_activo = options.data;
                                    var filtro_producto = $('#txtDocumento_Detalle_Producto_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value')
                                    if (filtro_producto != "") {
                                        AbrirModalDocumentoLotes(options.row.rowIndex + 1, "");
                                        $rootScope.ConsultarLotes(filtro_producto)
                                    }
                                }

                                //if (data.event.key == "Enter") {
                                //    if ((!configuracion_transaccion_documento.det_mostrar_intfecha1) && (!configuracion_transaccion_documento.det_mostrar_intfecha2) && (!configuracion_transaccion_documento.det_mostrar_talla || Valores_Defecto.IntInvTalla == 0) && (!configuracion_transaccion_documento.det_mostrar_color || Valores_Defecto.IntInvColor == 0) && (!configuracion_transaccion_documento.det_mostrar_serie) && (!configuracion_transaccion_documento.det_mostrar_serie1) && (!configuracion_transaccion_documento.det_mostrar_serie2) && (!configuracion_transaccion_documento.det_mostrar_serie3) && (!configuracion_transaccion_documento.det_mostrar_manejadocref) && (!configuracion_transaccion_documento.compra_electronica || (configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor == 1)) && (!configuracion_transaccion_documento.det_mostrar_factor || configuracion_transaccion_documento.asigna_factor == 2) && (!configuracion_transaccion_documento.det_capturar_valor_unitario) && (!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo) && (!configuracion_transaccion_documento.det_capturar_valordesc) && !configuracion_transaccion_documento.det_capturar_pordesc) {
                                //        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                //            detalle = options.data;
                                //            console.log(detalle)
                                //            //detalle.IntCantidad = data.component._parsedValue;
                                //            GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                //            $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                //        } else {
                                //            //var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                //            //if (datos[0].accessKey == "si") {
                                //            detalle = options.data;
                                //            //detalle.IntCantidad = data.component._parsedValue;
                                //            ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                                //            //}
                                //        }
                                //    }
                                //}

                                if (data.event.key == "F5") {
                                    data.event.preventDefault();

                                    documento_detalle_activo = options.data;
                                    var filtro_producto = $('#txtDocumento_Detalle_Producto_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value')
                                    if (filtro_producto != "") {
                                        AbrirModalDocumentoSaldosLotes(options.row.rowIndex + 1, "");
                                        $rootScope.ConsultarSaldosLotes(filtro_producto)
                                    }
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_Detalle_Lote_" + consecutivoProducto,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        var filtro_producto = $('#txtDocumento_Detalle_Producto_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value')
                                        if (filtro_producto != "") {
                                            AbrirModalDocumentoLotes(options.row.rowIndex + 1, "Boton");
                                            $rootScope.ConsultarLotes(filtro_producto);
                                        }
                                    }
                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                            validationRules: [
                                {
                                    type: "required",
                                    message: "Campo Lote es requerido"
                                }]
                        }).appendTo(container);
                    }
                },

                //Talla
                {
                    caption: (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) ? Valores_Defecto.StrInvDesTalla : "",
                    dataField: "StrTalla",
                    width: "15%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) ? true : false,
                    cssClass: 'remover_padding',
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                            Documento_Indice++;
                        }
                        //Documento_Indice++;
                        $('<div id="txtDocumento_Detalle_Talla_' + consecutivoProducto + '"></div>').dxTextBox({
                            value: options.data.StrTalla,
                            name: "txtDocumento_Detalle_Talla_" + consecutivoProducto,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtDocumento_Detalle_Talla_cursor_" + consecutivoProducto,
                            },
                            tabIndex: Documento_Indice,
                            accessKey: "codigo_talla",
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrTalla = data.value;
                                ValidarCodigoTalla(indice);
                                Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                                    $('#txtDocumento_Detalle_Color_' + indice).dxTextBox({ value: "" });
                                }
                            },
                            onFocusOut: function (data) {
                                //ValidarCodigoTalla(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var codigo_producto = options.data.StrProducto;
                                var codigo_lote = options.data.StrLote;
                                var codigo_talla = options.data.StrTalla;
                                var codigo_color = options.data.StrColor;
                                var index = options.row.rowIndex + 1;

                                if (codigo_producto != '' && codigo_talla != '' && (registro_anterior != registro_actual)) {
                                    registro_anterior = index;
                                    registro_actual = index;
                                    $rootScope.validaExistenciaLotes(codigo_producto, index, codigo_lote, codigo_talla, codigo_color, true);
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "F4") {
                                    documento_detalle_activo = options.data;
                                    var filtro_producto = $('#txtDocumento_Detalle_Producto_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value')
                                    var filtro_lote = "*";
                                    if (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                                        filtro_lote = $('#txtDocumento_Detalle_Lote_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value');
                                    }
                                    if (filtro_producto != "") {
                                        AbrirModalDocumentoTallas(options.row.rowIndex + 1, "");
                                        $rootScope.ConsultarTallas(filtro_producto, filtro_lote);
                                    }
                                }

                                //if (data.event.key == "Enter") {
                                //    if ((!configuracion_transaccion_documento.det_mostrar_intfecha1) && (!configuracion_transaccion_documento.det_mostrar_intfecha2) && (!configuracion_transaccion_documento.det_mostrar_color || Valores_Defecto.IntInvColor == 0) && (!configuracion_transaccion_documento.det_mostrar_serie) && (!configuracion_transaccion_documento.det_mostrar_serie1) && (!configuracion_transaccion_documento.det_mostrar_serie2) && (!configuracion_transaccion_documento.det_mostrar_serie3) && (!configuracion_transaccion_documento.det_mostrar_manejadocref) && (!configuracion_transaccion_documento.compra_electronica || (configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor == 1)) && (!configuracion_transaccion_documento.det_mostrar_factor || configuracion_transaccion_documento.asigna_factor == 2) && (!configuracion_transaccion_documento.det_capturar_valor_unitario) && (!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo) && (!configuracion_transaccion_documento.det_capturar_valordesc) && !configuracion_transaccion_documento.det_capturar_pordesc) {
                                //        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                //            detalle = options.data;
                                //            GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                //            $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                //        } else {
                                //            //var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                //            //if (datos[0].accessKey == "si") {
                                //            detalle = options.data;
                                //            ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                                //            //}
                                //        }
                                //    }
                                //}
                            },
                            buttons: [{
                                name: "BtnDocumento_Detalle_Talla_" + consecutivoProducto,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        var filtro_producto = $('#txtDocumento_Detalle_Producto_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value');
                                        var filtro_lote = "*";
                                        if (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                                            filtro_lote = $('#txtDocumento_Detalle_Lote_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value');
                                        }
                                        if (filtro_producto != "") {
                                            AbrirModalDocumentoTallas(options.row.rowIndex + 1, "Boton");
                                            $rootScope.ConsultarTallas(filtro_producto, filtro_lote);
                                        }
                                    }
                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                            validationRules: [
                                {
                                    type: "required",
                                    message: "Campo Talla es requerido"
                                }]
                        }).appendTo(container);
                    }
                },

                //Color
                {
                    caption: (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) ? Valores_Defecto.StrInvDesColor : "",
                    dataField: "StrColor",
                    width: "15%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) ? true : false,
                    cssClass: 'remover_padding',
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                            Documento_Indice++;
                        }
                        //Documento_Indice++;
                        $('<div id="txtDocumento_Detalle_Color_' + consecutivoProducto + '"></div>').dxTextBox({
                            value: options.data.StrColor,
                            name: "txtDocumento_Detalle_Color_" + consecutivoProducto,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtDocumento_Detalle_Color_cursor_" + consecutivoProducto,
                            },
                            tabIndex: Documento_Indice,
                            accessKey: "codigo_Color",
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrColor = data.value;
                                ValidarCodigoColor(indice);
                                Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            onFocusOut: function (data) {
                                //ValidarCodigoColor(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var codigo_producto = options.data.StrProducto;
                                var codigo_lote = options.data.StrLote;
                                var codigo_talla = options.data.StrTalla;
                                var codigo_color = options.data.StrColor;
                                var index = options.row.rowIndex + 1;

                                if (codigo_producto != '' && codigo_color != '' && (registro_anterior != registro_actual)) {
                                    registro_anterior = index;
                                    registro_actual = index;
                                    $rootScope.validaExistenciaLotes(codigo_producto, index, codigo_lote, codigo_talla, codigo_color, true);
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "F4") {
                                    documento_detalle_activo = options.data;
                                    var filtro_producto = $('#txtDocumento_Detalle_Producto_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value')
                                    var filtro_lote = "*";
                                    var filtro_talla = "*";
                                    if (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                                        filtro_lote = $('#txtDocumento_Detalle_Lote_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value');
                                    }

                                    if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                                        filtro_talla = $('#txtDocumento_Detalle_Talla_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value');
                                    }

                                    if (filtro_producto != "") {
                                        AbrirModalDocumentoColores(options.row.rowIndex + 1, "");
                                        $rootScope.ConsultarColores(filtro_producto, filtro_lote, filtro_talla);
                                    }
                                }

                                //if (data.event.key == "Enter") {
                                //    if ((!configuracion_transaccion_documento.det_mostrar_intfecha1) && (!configuracion_transaccion_documento.det_mostrar_intfecha2) && (!configuracion_transaccion_documento.det_mostrar_serie) && (!configuracion_transaccion_documento.det_mostrar_serie1) && (!configuracion_transaccion_documento.det_mostrar_serie2) && (!configuracion_transaccion_documento.det_mostrar_serie3) && (!configuracion_transaccion_documento.det_mostrar_manejadocref) && (!configuracion_transaccion_documento.compra_electronica || (configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor == 1)) && (!configuracion_transaccion_documento.det_mostrar_factor || configuracion_transaccion_documento.asigna_factor == 2) && (!configuracion_transaccion_documento.det_capturar_valor_unitario) && (!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo) && (!configuracion_transaccion_documento.det_capturar_valordesc) && !configuracion_transaccion_documento.det_capturar_pordesc) {
                                //        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                //            detalle = options.data;
                                //            GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                //            $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                //        } else {
                                //            //var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                //            //if (datos[0].accessKey == "si") {
                                //            detalle = options.data;
                                //            ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                                //            //}
                                //        }
                                //    }
                                //}
                            },
                            buttons: [{
                                name: "BtnDocumento_Detalle_Color_" + consecutivoProducto,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        var filtro_producto = $('#txtDocumento_Detalle_Producto_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value');
                                        var filtro_lote = "*";
                                        var filtro_talla = "*";

                                        if (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                                            filtro_lote = $('#txtDocumento_Detalle_Lote_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value');
                                        }

                                        if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                                            filtro_talla = $('#txtDocumento_Detalle_Talla_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value');
                                        }
                                        if (filtro_producto != "") {
                                            AbrirModalDocumentoColores(options.row.rowIndex + 1, "Boton");
                                            $rootScope.ConsultarColores(filtro_producto, filtro_lote, filtro_talla);
                                        }
                                    }
                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                            validationRules: [
                                {
                                    type: "required",
                                    message: "Campo Color es requerido"
                                }]
                        }).appendTo(container);
                    }
                },

                //Maneja Serie
                {
                    caption: (configuracion_transaccion_documento.det_mostrar_serie) ? ptro_gen_StrDescSerie : "",
                    dataField: "StrSerie",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_documento.det_mostrar_serie,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_mostrar_serie) {
                            Documento_Indice++;
                        }
                        $('<div id="txtDocumento_Detalle_Serie_' + consecutivoProducto + '"></div>').dxTextBox({
                            readOnly: !configuracion_transaccion_documento.det_mostrar_serie,
                            value: options.data.StrSerie,
                            name: "txtDocumento_Detalle_Serie_" + consecutivoProducto,
                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                            inputAttr: {
                                id: "txtDocumento_Detalle_Serie_cursor_" + consecutivoProducto,
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Indice,
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrSerie = data.value;
                                Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            //onKeyDown: function (data) {
                            //    if (data.event.key == "Enter") {
                            //        if ((!configuracion_transaccion_documento.det_mostrar_intfecha1) && (!configuracion_transaccion_documento.det_mostrar_intfecha2) && (!configuracion_transaccion_documento.det_mostrar_serie1) && (!configuracion_transaccion_documento.det_mostrar_serie2) && (!configuracion_transaccion_documento.det_mostrar_serie3) && (!configuracion_transaccion_documento.det_mostrar_manejadocref) && (!configuracion_transaccion_documento.compra_electronica || (configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor == 1)) && (!configuracion_transaccion_documento.det_mostrar_factor || configuracion_transaccion_documento.asigna_factor == 2) && (!configuracion_transaccion_documento.det_capturar_valor_unitario) && (!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo) && (!configuracion_transaccion_documento.det_capturar_valordesc) && !configuracion_transaccion_documento.det_capturar_pordesc) {
                            //            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                            //                detalle = options.data;
                            //                detalle.StrSerie = data.component._parsedValue;
                            //                GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                            //                $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                            //            } else {
                            //                //var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                            //                //if (datos[0].accessKey == "si") {
                            //                detalle = options.data;
                            //                detalle.StrSerie = data.component._parsedValue;
                            //                ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                            //                //}
                            //            }
                            //        }
                            //    }
                            //}
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                            validationRules: [
                                //{
                                //    type: "numeric",
                                //    message: "El campo debe ser numerico"
                                //},
                                //{
                                //    type: "range",
                                //    min: 0,
                                //    message: "El campo no puede ser negativo"
                                //}
                            ]
                        }).appendTo(container);
                    }
                },

                //Serie1
                {
                    caption: (configuracion_transaccion_documento.det_mostrar_serie1) ? ptro_gen_StrDescSerie1 : "",
                    dataField: "StrSerie1",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_documento.det_mostrar_serie1,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_mostrar_serie1) {
                            Documento_Indice++;
                        }
                        $('<div id="txtDocumento_Detalle_Serie1_' + consecutivoProducto + '"></div>').dxTextBox({
                            readOnly: !configuracion_transaccion_documento.det_mostrar_serie1,
                            value: options.data.StrSerie1,
                            name: "txtDocumento_Detalle_Serie1_" + consecutivoProducto,
                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                            inputAttr: {
                                id: "txtDocumento_Detalle_Serie1_cursor_" + consecutivoProducto,
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Indice,
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrSerie1 = data.value;
                                Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            //onKeyDown: function (data) {
                            //    if (data.event.key == "Enter") {
                            //        if ((!configuracion_transaccion_documento.det_mostrar_intfecha1) && (!configuracion_transaccion_documento.det_mostrar_intfecha2) && (!configuracion_transaccion_documento.det_mostrar_serie2) && (!configuracion_transaccion_documento.det_mostrar_serie3) && (!configuracion_transaccion_documento.det_mostrar_manejadocref) && (!configuracion_transaccion_documento.compra_electronica || (configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor == 1)) && (!configuracion_transaccion_documento.det_mostrar_factor || configuracion_transaccion_documento.asigna_factor == 2) && (!configuracion_transaccion_documento.det_capturar_valor_unitario) && (!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo) && (!configuracion_transaccion_documento.det_capturar_valordesc) && !configuracion_transaccion_documento.det_capturar_pordesc) {
                            //            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                            //                detalle = options.data;
                            //                detalle.StrSerie1 = data.component._parsedValue;
                            //                GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                            //                $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                            //            } else {
                            //                //var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                            //                //if (datos[0].accessKey == "si") {
                            //                detalle = options.data;
                            //                detalle.StrSerie1 = data.component._parsedValue;
                            //                ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                            //                //}
                            //            }
                            //        }
                            //    }
                            //}
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                            validationRules: [
                                //{
                                //    type: "numeric",
                                //    message: "El campo debe ser numerico"
                                //},
                                //{
                                //    type: "range",
                                //    min: 0,
                                //    message: "El campo no puede ser negativo"
                                //}
                            ]
                        }).appendTo(container);
                    }
                },

                //Serie2
                {
                    caption: (configuracion_transaccion_documento.det_mostrar_serie2) ? ptro_gen_StrDescSerie2 : "",
                    dataField: "StrSerie2",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_documento.det_mostrar_serie2,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_mostrar_serie2) {
                            Documento_Indice++;
                        }
                        $('<div id="txtDocumento_Detalle_Serie2_' + consecutivoProducto + '"></div>').dxTextBox({
                            readOnly: !configuracion_transaccion_documento.det_mostrar_serie2,
                            value: options.data.StrSerie2,
                            name: "txtDocumento_Detalle_Serie2_" + consecutivoProducto,
                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                            inputAttr: {
                                id: "txtDocumento_Detalle_Serie2_cursor_" + consecutivoProducto,
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Indice,
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrSerie2 = data.value;
                                Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            //onKeyDown: function (data) {
                            //    if (data.event.key == "Enter") {
                            //        if ((!configuracion_transaccion_documento.det_mostrar_intfecha1) && (!configuracion_transaccion_documento.det_mostrar_intfecha2) && (!configuracion_transaccion_documento.det_mostrar_serie3) && (!configuracion_transaccion_documento.det_mostrar_manejadocref) && (!configuracion_transaccion_documento.compra_electronica || (configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor == 1)) && (!configuracion_transaccion_documento.det_mostrar_factor || configuracion_transaccion_documento.asigna_factor == 2) && (!configuracion_transaccion_documento.det_capturar_valor_unitario) && (!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo) && (!configuracion_transaccion_documento.det_capturar_valordesc) && !configuracion_transaccion_documento.det_capturar_pordesc) {
                            //            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                            //                detalle = options.data;
                            //                detalle.StrSerie2 = data.component._parsedValue;
                            //                GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                            //                $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                            //            } else {
                            //                //var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                            //                //if (datos[0].accessKey == "si") {
                            //                detalle = options.data;
                            //                detalle.StrSerie2 = data.component._parsedValue;
                            //                ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                            //                //}
                            //            }
                            //        }
                            //    }
                            //}
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                            validationRules: [
                                //{
                                //    type: "numeric",
                                //    message: "El campo debe ser numerico"
                                //},
                                //{
                                //    type: "range",
                                //    min: 0,
                                //    message: "El campo no puede ser negativo"
                                //}
                            ]
                        }).appendTo(container);
                    }
                },

                //Serie3
                {
                    caption: (configuracion_transaccion_documento.det_mostrar_serie3) ? ptro_gen_StrDescSerie3 : "",
                    dataField: "StrSerie3",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_documento.det_mostrar_serie3,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_mostrar_serie3) {
                            Documento_Indice++;
                        }
                        $('<div id="txtDocumento_Detalle_Serie3_' + consecutivoProducto + '"></div>').dxTextBox({
                            readOnly: !configuracion_transaccion_documento.det_mostrar_serie3,
                            value: options.data.StrSerie3,
                            name: "txtDocumento_Detalle_Serie3_" + consecutivoProducto,
                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                            inputAttr: {
                                id: "txtDocumento_Detalle_Serie3_cursor_" + consecutivoProducto,
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Indice,
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrSerie3 = data.value;
                                Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            //onKeyDown: function (data) {
                            //    if (data.event.key == "Enter") {
                            //        if ((!configuracion_transaccion_documento.det_mostrar_intfecha1) && (!configuracion_transaccion_documento.det_mostrar_intfecha2) && (!configuracion_transaccion_documento.det_mostrar_manejadocref) && (!configuracion_transaccion_documento.compra_electronica || (configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor == 1)) && (!configuracion_transaccion_documento.det_mostrar_factor || configuracion_transaccion_documento.asigna_factor == 2) && (!configuracion_transaccion_documento.det_capturar_valor_unitario) && (!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo) && (!configuracion_transaccion_documento.det_capturar_valordesc) && !configuracion_transaccion_documento.det_capturar_pordesc) {
                            //            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                            //                detalle = options.data;
                            //                detalle.StrSerie3 = data.component._parsedValue;
                            //                GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                            //                $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                            //            } else {
                            //                //var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                            //                //if (datos[0].accessKey == "si") {
                            //                detalle = options.data;
                            //                detalle.StrSerie3 = data.component._parsedValue;
                            //                ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                            //                //}
                            //            }
                            //        }
                            //    }
                            //}
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                            validationRules: [
                                //{
                                //    type: "numeric",
                                //    message: "El campo debe ser numerico"
                                //},
                                //{
                                //    type: "range",
                                //    min: 0,
                                //    message: "El campo no puede ser negativo"
                                //}
                            ]
                        }).appendTo(container);
                    }
                },

                //DocRefD
                {
                    caption: "Doc Ref D",
                    dataField: "IntDocRefD",
                    width: "15%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? true : false,
                    visible: (configuracion_transaccion_documento.det_mostrar_manejadocref) ? true : false,
                    cssClass: 'remover_padding',
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_mostrar_manejadocref) {
                            Documento_Indice++;
                        }
                        $('<div id="txtDocumento_Detalle_DocRefD_' + consecutivoProducto + '"></div>').dxNumberBox({
                            value: options.data.IntDocRefD,
                            name: "txtDocumento_Detalle_DocRefD_" + consecutivoProducto,
                            disabled: (!data.habilitar_documento) ? true : false,
                            inputAttr: {
                                id: "txtDocumento_Detalle_DocRefD_cursor_" + consecutivoProducto,
                            },
                            tabIndex: Documento_Indice,
                            accessKey: "codigo_DocRefD",
                            onValueChanged: function (data) {
                                detalle = options.data;
                                detalle.IntDocRefD = data.component.option("value");
                                options.value = data.component.option("value");
                                Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            //onFocusOut: function (data) {
                            //    detalle = options.data;
                            //    detalle.IntDocRefD = data.component.option("value");
                            //    options.value = data.component.option("value");
                            //    Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            //},
                            //onFocusIn: function (data) {
                            //    var valor = options.data.IntDocRefD;
                            //    var index = options.row.rowIndex + 1;
                            //},
                            //onKeyDown: function (data) {

                            //    if (data.event.key == "Enter") {
                            //        if ((!configuracion_transaccion_documento.det_mostrar_intfecha1) && (!configuracion_transaccion_documento.det_mostrar_intfecha2) && (!configuracion_transaccion_documento.det_capturar_valor_unitario) && (!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo) && (!configuracion_transaccion_documento.det_capturar_valordesc) && !configuracion_transaccion_documento.det_capturar_pordesc) {
                            //            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                            //                detalle = options.data;
                            //                detalle.IntDocRefD = data.component.option("value");
                            //                GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                            //                $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                            //            } else {
                            //                //var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                            //                //if (datos[0].accessKey == "si") {
                            //                detalle = options.data;
                            //                detalle.IntDocRefD = data.component.option("value");
                            //                ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                            //                //}
                            //            }
                            //        }
                            //    }
                            //}
                        }).appendTo(container);
                    }
                },

                //Cantidad
                {
                    caption: "Cantidad",
                    dataField: "IntCantidad",
                    width: "9%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica || (configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor == 1)) ? true : false,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (!(configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor)) {
                            Documento_Indice++;
                        }
                        $('<div id="txtDocumento_Detalle_Cantidad_' + consecutivoProducto + '"></div>').dxNumberBox({
                            value: options.data.IntCantidad,
                            name: "txtDocumento_Detalle_Cantidad_" + consecutivoProducto,
                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica || (configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor == 1)) ? true : false,
                            inputAttr: {
                                id: "txtDocumento_Detalle_Cantidad_cursor_" + consecutivoProducto,
                                style: "text-align: right;",
                            },
                            tabIndex: Documento_Indice,
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_cantidad_decimales
                            },
                            onValueChanged: function (data) {
                                if (options.value != data.component._parsedValue) {
                                    detalle = options.data;
                                    detalle.IntCantidad = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                    //$rootScope.validaExistencia(detalle.StrProducto, options.row.rowIndex + 1, false);
                                    $rootScope.validaCantidad(detalle.StrProducto, detalle.StrLote, detalle.StrTalla, detalle.StrColor, detalle.IntCantidad, options.row.rowIndex + 1, false)
                                }
                            },
                            onFocusOut: function (data) {
                                if (options.value != data.component._parsedValue) {
                                    detalle = options.data;
                                    detalle.IntCantidad = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                }
                                //if (txt_hgi_Documento_Descuento > 0 && configuracion_transaccion_documento.impuestos_incluidos == false) {
                                //	//txtDocumento_Detalle_VrDes_
                                //	detalle.IntValorDescuento = ($("#txtDocumento_Detalle_ValorUnitario_" + (options.row.rowIndex + 1)).dxNumberBox("instance").option().value * txt_hgi_Documento_Descuento) * detalle.IntCantidad;
                                //	$("#txtDocumento_Detalle_VrDes_" + documento_idControlProducto).dxNumberBox({ value: detalle.IntValorDescuento });
                                //}
                                //else if (configuracion_transaccion_documento.impuestos_incluidos == true) {
                                //	detalle.IntValorDescuento = ($("#txtDocumento_Detalle_ValorUnitario_Sin_" + (options.row.rowIndex + 1)).dxNumberBox("instance").option().value * txt_hgi_Documento_Descuento) * detalle.IntCantidad;
                                //	$("#txtDocumento_Detalle_VrDes_" + documento_idControlProducto).dxNumberBox({ value: detalle.IntValorDescuento });
                                //}
                            },
                            onFocusIn: function (data) {
                                if (options.data.IdSeguridad == "") {
                                    if (configuracion_transaccion_documento.det_asume_cantidad == 1 && Datos_F4_Producto[i].CapturaCantidad != 1) {

                                        envia_foco_al_siguiente_campo_new(data.event.target.tabIndex);

                                        if ((!configuracion_transaccion_documento.det_mostrar_intfecha1) && (!configuracion_transaccion_documento.det_mostrar_intfecha2) && (!configuracion_transaccion_documento.det_mostrar_factor || configuracion_transaccion_documento.asigna_factor == 2) && (!configuracion_transaccion_documento.det_capturar_valor_unitario) && (!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo) && (!configuracion_transaccion_documento.det_capturar_valordesc) && !configuracion_transaccion_documento.det_capturar_pordesc) {
                                            detalle = options.data;
                                            detalle.IntCantidad = data.component._parsedValue;
                                            Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);

                                            if (!guardando_detalle_en_proceso) {
                                                let intervalo = setInterval(function () {
                                                    if (bandera_vr_unitario) {
                                                        clearInterval(intervalo);
                                                        GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                                        $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                                    }
                                                }, 10);
                                            }
                                        }
                                    }
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    var cantidad_doc = parseFloat(data.event.target.value.replace(",", "."));
                                    var det_cantidad_minima = parseFloat(configuracion_transaccion_documento.det_cantidad_minima);

                                    if (cantidad_doc >= det_cantidad_minima) {
                                        if ((!configuracion_transaccion_documento.det_mostrar_intfecha1) && (!configuracion_transaccion_documento.det_mostrar_intfecha2) && (!configuracion_transaccion_documento.det_mostrar_factor || configuracion_transaccion_documento.asigna_factor == 2) && (!configuracion_transaccion_documento.det_capturar_valor_unitario) && (!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo) && (!configuracion_transaccion_documento.det_capturar_valordesc) && !configuracion_transaccion_documento.det_capturar_pordesc) {
                                            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                                detalle = options.data;
                                                detalle.IntCantidad = data.component._parsedValue;
                                                GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                                $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                            } else {
                                                setTimeout(function () {
                                                    var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                    if (datos[0].accessKey == "si") {
                                                        detalle = options.data;
                                                        detalle.IntCantidad = data.component._parsedValue;
                                                        ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                                                    }
                                                }, 10);
                                            }
                                        }
                                    } else {
                                        DevExpress.ui.notify("La cantidad minima es de " + configuracion_transaccion_documento.det_cantidad_minima, 'error', 1000);
                                        data.event.preventDefault();
                                    }
                                }
                            }
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                            validationRules: [{
                                type: "range",
                                min: configuracion_transaccion_documento.det_cantidad_minima,
                                message: "La cantidad minima es de : " + configuracion_transaccion_documento.det_cantidad_minima
                            }]
                        }).appendTo(container);
                    },
                },

                //Factor
                {
                    caption: configuracion_transaccion_documento.det_str_factor,
                    dataField: "IntFactor",
                    width: "15%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? true : (configuracion_transaccion_documento.asigna_factor == 2) ? true : false,
                    visible: (configuracion_transaccion_documento.det_mostrar_factor) ? true : false,
                    cssClass: 'remover_padding',
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_mostrar_factor && configuracion_transaccion_documento.asigna_factor != 2) {
                            Documento_Indice++;
                        }
                        $('<div id="txtDocumento_Detalle_Factor_' + consecutivoProducto + '"></div>').dxNumberBox({
                            value: options.data.IntFactor,
                            name: "txtDocumento_Detalle_Factor_" + consecutivoProducto,
                            disabled: (!data.habilitar_documento) ? true : (configuracion_transaccion_documento.asigna_factor == 2) ? true : false,
                            inputAttr: {
                                id: "txtDocumento_Detalle_Factor_cursor_" + consecutivoProducto,
                            },
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_cantidad_decimales
                            },
                            tabIndex: Documento_Indice,
                            accessKey: "codigo_factor",
                            onValueChanged: function (data) {
                                if (options.value != data.component._parsedValue) {
                                    detalle = options.data;
                                    detalle.IntFactor = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                }

                            },
                            onFocusOut: function (data) {
                                if (options.value != data.component._parsedValue) {
                                    detalle = options.data;
                                    detalle.IntFactor = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                }
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.IntFactor;
                                var index = options.row.rowIndex + 1;
                            },
                            onKeyDown: function (data) {

                                if (data.event.key == "Enter") {
                                    if ((!configuracion_transaccion_documento.det_mostrar_intfecha1) && (!configuracion_transaccion_documento.det_mostrar_intfecha2) && (!configuracion_transaccion_documento.det_capturar_valor_unitario) && (!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo) && (!configuracion_transaccion_documento.det_capturar_valordesc) && !configuracion_transaccion_documento.det_capturar_pordesc) {
                                        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                            detalle = options.data;
                                            GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                            $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                        } else {
                                            setTimeout(function () {
                                                var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                if (datos[0].accessKey == "si") {
                                                    detalle = options.data;
                                                    ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                                                }
                                            }, 10);
                                        }
                                    }
                                }
                            }
                        }).appendTo(container);
                    }
                },

                //Vr Unitario
                {
                    caption: "Valor unitario",
                    dataField: "IntValorUnitario",
                    width: "15%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? true : (!configuracion_transaccion_documento.compra_electronica) ? false : true,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d
                    },
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_capturar_valor_unitario) {
                            Documento_Indice++;
                        }
                        $('<div id="txtDocumento_Detalle_ValorUnitario_' + consecutivoProducto + '"></div>').dxNumberBox({
                            value: options.data.IntValorUnitario,
                            name: "txtDocumento_Detalle_ValorUnitario_" + consecutivoProducto,
                            disabled: (!data.habilitar_documento) ? true : (!configuracion_transaccion_documento.det_capturar_valor_unitario || configuracion_transaccion_documento.compra_electronica) ? true : false,
                            buttons: [{
                                name: id = "txtDocumento_Detalle_ValorUnitario_Button_" + consecutivoProducto,
                                location: 'after',
                                disabled: (!data.habilitar_documento) ? false : (!configuracion_transaccion_documento.det_capturar_valor_unitario || configuracion_transaccion_documento.compra_electronica) ? true : false,
                                options: {
                                    icon: 'find',
                                    //type: 'default',
                                    onClick() {
                                        var deshabilita = (!data.habilitar_documento) ? true : (!configuracion_transaccion_documento.det_capturar_valor_unitario || configuracion_transaccion_documento.compra_electronica) ? true : false;
                                        if (!deshabilita) {
                                            var index = options.row.rowIndex + 1;
                                            MostrarlistadePrecio(index, $('#txtDocumento_Detalle_Producto_' + index).dxTextBox('instance').option('value'));
                                        } else { }
                                    },
                                },
                            }],
                            inputAttr: {
                                id: "txtDocumento_Detalle_ValorUnitario_cursor_" + consecutivoProducto,
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Indice,
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_valor_decimales_d
                            },
                            onValueChanged: function (data) {
                                if (options.value != data.component._parsedValue) {
                                    detalle = options.data;
                                    detalle.IntValorUnitario = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                }
                            },
                            onFocusOut: function (data) {
                                if (options.value != data.component._parsedValue) {
                                    detalle = options.data;
                                    detalle.IntValorUnitario = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                }
                                //if (txt_hgi_Documento_Descuento > 0 && configuracion_transaccion_documento.impuestos_incluidos == false) {
                                //	//txtDocumento_Detalle_VrDes_
                                //	detalle.IntValorDescuento = (detalle.IntValorUnitario * txt_hgi_Documento_Descuento) * $("#txtDocumento_Detalle_Cantidad_" + (options.row.rowIndex + 1)).dxNumberBox("instance").option().value;
                                //	$("#txtDocumento_Detalle_VrDes_" + documento_idControlProducto).dxNumberBox({ value: detalle.IntValorDescuento });
                                //}
                                //else if (configuracion_transaccion_documento.impuestos_incluidos == true) {
                                //	detalle.IntValorDescuento = ($("#txtDocumento_Detalle_ValorUnitario_Sin_" + (options.row.rowIndex + 1)).dxNumberBox("instance").option().value * txt_hgi_Documento_Descuento) * $("#txtDocumento_Detalle_Cantidad_" + (options.row.rowIndex + 1)).dxNumberBox("instance").option().value;
                                //	$("#txtDocumento_Detalle_VrDes_" + documento_idControlProducto).dxNumberBox({ value: detalle.IntValorDescuento });
                                //}
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    //% descuento
                                    if ((!configuracion_transaccion_documento.det_mostrar_intfecha1) && (!configuracion_transaccion_documento.det_mostrar_intfecha2) && (!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo) && (!configuracion_transaccion_documento.det_capturar_valordesc) && !configuracion_transaccion_documento.det_capturar_pordesc) {
                                        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                            detalle = options.data;
                                            detalle.IntValorUnitario = data.component._parsedValue;
                                            GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                            $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                        } else {
                                            setTimeout(function () {
                                                var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                if (datos[0].accessKey == "si") {
                                                    detalle = options.data;
                                                    detalle.IntValorUnitario = data.component._parsedValue;
                                                    ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                                                }
                                            }, 10);
                                        }
                                    }
                                }
                            }
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                            validationRules:
                                [
                                    //{
                                    //	type: 'async',
                                    //	message: "",
                                    //	validationCallback: function (n) {
                                    //		return sendRequest(options, n);
                                    //	}
                                    //}
                                ]
                        }).appendTo(container);
                    },
                },

                //Vlr. Unitario sin IVA
                {
                    caption: "",
                    dataField: "IntValorUnitarioSin",
                    width: 0,
                    visible: false,
                    cssClass: "centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        $('<hidden>')
                            .append($('<hidden id="txtDocumento_Detalle_ValorUnitario_Sin_' + consecutivoProducto + '">' + options.data.IntValorUnitarioSin, + '</hidden>'))
                            .appendTo(container);
                    }
                },

                //Vr Total
                {
                    caption: "Valor total",
                    dataField: "IntValorTotal",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    cssClass: "centrarTextoVerticalmente",
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                    cellTemplate: function (container, options) {
                        var titulo = "title = '" + FormatoHgi.monto(options.data.IntValorTotal, ptro_gen_valor_decimales) + "'";
                        $('<span type="text"  ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty"  id="txtDocumento_Detalle_total_' + consecutivoProducto + '">' + FormatoHgi.monto(options.data.IntValorTotal, ptro_gen_valor_decimales) + '</span>').appendTo(container);
                    },
                },

                //PDes
                {
                    caption: "% descuento",
                    dataField: "IntPorDescuento",
                    width: "10%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_documento.det_mostrar_pordesc,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        var titulo = "";
                        try {
                            titulo = "title = '" + FormatoHgi.monto(options.data.IntPorDescuento, ptro_gen_porcentaje_decimales) + "'";
                        } catch (e) { }
                        if (configuracion_transaccion_documento.det_mostrar_pordesc && configuracion_transaccion_documento.det_capturar_pordesc) {
                            Documento_Indice++;
                        }
                        $('<div id="txtDocumento_Detalle_Porcentaje_Des_' + consecutivoProducto + '"></div>').dxNumberBox({
                            readOnly: !configuracion_transaccion_documento.det_capturar_pordesc,
                            value: options.data.IntPorDescuento,
                            name: "txtDocumento_Detalle_Porcentaje_Des_" + consecutivoProducto,
                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                            inputAttr: {
                                id: "txtDocumento_Detalle_Porcentaje_Des_cursor_" + consecutivoProducto,
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Indice,
                            min: 0,
                            max: 1,
                            step: 0.01,
                            format: {
                                type: "percent",
                                precision: ptro_gen_porcentaje_decimales
                            },
                            onValueChanged: function (data) {
                                detalle = options.data;
                                detalle.IntPorDescuento = data.component._parsedValue;
                                options.value = data.component._parsedValue;
                                Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            //onFocusOut: function (data) {
                            //    if (options.value != data.component._parsedValue) {
                            //        detalle = options.data;
                            //        detalle.IntPorDescuento = data.component._parsedValue;
                            //        options.value = data.component._parsedValue;
                            //        Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            //    }
                            //},
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    //% descuento
                                    if ((!configuracion_transaccion_documento.det_mostrar_intfecha1) && (!configuracion_transaccion_documento.det_mostrar_intfecha2) && (!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo) && (!configuracion_transaccion_documento.det_capturar_valordesc)) {
                                        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                            detalle = options.data;
                                            detalle.IntPorDescuento = data.component._parsedValue;
                                            GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                            $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                        } else {
                                            setTimeout(function () {
                                                var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                if (datos[0].accessKey == "si") {
                                                    detalle = options.data;
                                                    detalle.IntPorDescuento = data.component._parsedValue;
                                                    ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                                                }
                                            }, 10);
                                        }
                                    }
                                }
                            }
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                            validationRules: [{
                                type: "range",
                                max: 1,
                                min: 0,
                                message: "Porcentaje de descuento fuera de rango"
                            }]
                        }).appendTo(container);
                    },
                },

                //Vr Des
                {
                    caption: "Valor descuento",
                    dataField: "IntValorDescuento",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_documento.det_mostrar_valordesc,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_mostrar_valordesc && configuracion_transaccion_documento.det_capturar_valordesc) {
                            Documento_Indice++;
                        }
                        $('<div id="txtDocumento_Detalle_VrDes_' + consecutivoProducto + '"></div>').dxNumberBox({
                            readOnly: !configuracion_transaccion_documento.det_capturar_valordesc,
                            value: options.data.IntValorDescuento,
                            name: "txtDocumento_Detalle_VrDes_" + consecutivoProducto,
                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                            inputAttr: {
                                id: "txtDocumento_Detalle_VrDes_cursor_" + consecutivoProducto,
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Indice,
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_valor_decimales_d
                            },
                            onValueChanged: function (data) {
                                detalle = options.data;
                                detalle.IntValorDescuento = data.component._parsedValue;
                                options.value = data.component._parsedValue;
                                Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            //onFocusOut: function (data) {
                            //    if (options.value != data.component._parsedValue) {
                            //        detalle = options.data;
                            //        detalle.IntValorDescuento = data.component._parsedValue;
                            //        options.value = data.component._parsedValue;
                            //        Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            //    }
                            //},
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    if ((!configuracion_transaccion_documento.det_mostrar_intfecha1) && (!configuracion_transaccion_documento.det_mostrar_intfecha2) && (!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo)) {
                                        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                            detalle = options.data;
                                            detalle.IntValorDescuento = data.component._parsedValue;
                                            GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                            $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                        } else {
                                            setTimeout(function () {
                                                var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                if (datos[0].accessKey == "si") {
                                                    detalle = options.data;
                                                    detalle.IntValorDescuento = data.component._parsedValue;
                                                    ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                                                }
                                            }, 10);
                                        }
                                    }
                                }
                            }
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                            validationRules: [
                                {
                                    type: "numeric",
                                    message: "El campo debe ser numerico"
                                },
                                {
                                    type: "range",
                                    min: 0,
                                    message: "Valor de descuento no puede ser negativo"
                                }
                            ]
                        }).appendTo(container);
                    }
                },

                //Vr Iva
                {
                    caption: "IVA",
                    dataField: "IntValorIva",
                    width: "10%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                    cssClass: "centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        var titulo = "title = '" + FormatoHgi.monto(options.data.IntValorIva) + "'";
                        $('<span type="number" ' + titulo + ' class="ng-pristine ng-untouched ng-valid ng-empty" id="txtDocumento_Detalle_VrIva_' + consecutivoProducto + '">' + FormatoHgi.monto(options.data.IntValorIva, ptro_gen_valor_decimales_d) + '</span>').appendTo(container);
                    },
                },

                //Fecha1
                {
                    caption: "Fecha 1",
                    dataField: "DatFecha1",
                    width: "15%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? true : false,
                    visible: (configuracion_transaccion_documento.det_mostrar_intfecha1) ? true : false,
                    cssClass: 'remover_padding',
                    cellTemplate: function (container, options) {

                        if (configuracion_transaccion_documento.det_mostrar_intfecha1) {
                            Documento_Indice++;
                        }
                        $('<div id="txtDocumento_Detalle_Fecha1_' + consecutivoProducto + '"></div>').dxDateBox({
                            value: options.data.DatFecha1,
                            displayFormat: "yyyy-MM-dd",
                            useMaskBehavior: true,
                            name: "txtDocumento_Detalle_Fecha1_" + consecutivoProducto,
                            disabled: (!data.habilitar_documento) ? true : false,
                            inputAttr: {
                                id: "txtDocumento_Detalle_Fecha1_cursor_" + consecutivoProducto,
                            },
                            tabIndex: Documento_Indice,
                            accessKey: "codigo_Fecha1",
                            onValueChanged: function (data) {
                                detalle = options.data;
                                detalle.DatFecha1 = data.component.option("value");
                                options.value = data.component.option("value");
                                Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.DatFecha1;
                                var index = options.row.rowIndex + 1;

                                const inputElement = data.component._input().get(0);
                                if (inputElement) {
                                    inputElement.setSelectionRange(0, 4);
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    const dateBox = data.component;
                                    const inputElement = data.event.target;
                                    const startPosition = inputElement.selectionStart;
                                    const endPosition = inputElement.selectionEnd;

                                    var indice = options.row.rowIndex + 1;

                                    detalle = options.data;
                                    detalle.DatFecha1 = data.component.option("value");
                                    options.value = data.component.option("value");

                                    if (endPosition == 10 && startPosition == 8) {
                                        enter_ultimo++;
                                        if (enter_ultimo == 2) {

                                            enter_ultimo = 0;

                                            if (configuracion_transaccion_documento.det_mostrar_intfecha2) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_Fecha2_cursor_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_sucursal) {
                                                setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_ccosto) {
                                                setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_subccosto) {
                                                setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_VrCosto_cursor_' + indice).focus(); }, 200);
                                            } else {
                                                if ((!configuracion_transaccion_documento.det_mostrar_intfecha2) && (!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo)) {
                                                    const nextIndex = options.row.rowIndex + 2;

                                                    if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                                        GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                                        $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                                    } else {
                                                        setTimeout(function () {
                                                            var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                            if (datos[0].accessKey == "si") {
                                                                ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                                                                $('#txtDocumento_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
                                                            }
                                                        }, 10);
                                                    }
                                                }
                                            }
                                        }
                                    } else if (endPosition == 0 && startPosition == 0) {
                                        enter_ultimo = 0;

                                        if (configuracion_transaccion_documento.det_mostrar_intfecha2) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_Fecha2_cursor_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_sucursal) {
                                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_ccosto) {
                                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_subccosto) {
                                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_VrCosto_cursor_' + indice).focus(); }, 200);
                                        } else {
                                            if ((!configuracion_transaccion_documento.det_mostrar_intfecha2) && (!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo)) {
                                                const nextIndex = options.row.rowIndex + 2;

                                                if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                                    GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                                    $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                                } else {
                                                    setTimeout(function () {
                                                        var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                        if (datos[0].accessKey == "si") {
                                                            ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                                                            $('#txtDocumento_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
                                                        }
                                                    }, 10);
                                                }
                                            }
                                        }
                                    } else {
                                        enter_ultimo = 0;
                                    }
                                }
                            }
                        }).appendTo(container);
                    }
                },

                //Fecha2
                {
                    caption: "Fecha 2",
                    dataField: "DatFecha2",
                    width: "15%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? true : false,
                    visible: (configuracion_transaccion_documento.det_mostrar_intfecha2) ? true : false,
                    cssClass: 'remover_padding',
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_mostrar_intfecha2) {
                            Documento_Indice++;
                        }
                        $('<div id="txtDocumento_Detalle_Fecha2_' + consecutivoProducto + '"></div>').dxDateBox({
                            value: options.data.DatFecha2,
                            displayFormat: "yyyy-MM-dd",
                            useMaskBehavior: true,
                            name: "txtDocumento_Detalle_Fecha2_" + consecutivoProducto,
                            disabled: (!data.habilitar_documento) ? true : false,
                            inputAttr: {
                                id: "txtDocumento_Detalle_Fecha2_cursor_" + consecutivoProducto,
                            },
                            tabIndex: Documento_Indice,
                            accessKey: "codigo_Fecha2",
                            onValueChanged: function (data) {
                                detalle = options.data;
                                detalle.DatFecha2 = data.component.option("value");
                                options.value = data.component.option("value");
                                Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.DatFecha2;
                                var index = options.row.rowIndex + 1;
                            },
                            onKeyDown: function (data) {

                                if (data.event.key == "Enter") {
                                    const dateBox = data.component;
                                    const inputElement = data.event.target;
                                    const startPosition = inputElement.selectionStart;
                                    const endPosition = inputElement.selectionEnd;

                                    var indice = options.row.rowIndex + 1;

                                    detalle = options.data;
                                    detalle.DatFecha2 = data.component.option("value");
                                    options.value = data.component.option("value");

                                    if (endPosition == 10 && startPosition == 8) {
                                        enter_ultimo++;
                                        if (enter_ultimo == 2) {

                                            enter_ultimo = 0;

                                            if (configuracion_transaccion_documento.det_mostrar_sucursal) {
                                                setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_ccosto) {
                                                setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_subccosto) {
                                                setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + indice).focus(); }, 200);
                                            } else if (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) {
                                                setTimeout(function () { $('#txtDocumento_Detalle_VrCosto_cursor_' + indice).focus(); }, 200);
                                            } else {
                                                if ((!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo)) {
                                                    const nextIndex = options.row.rowIndex + 2;

                                                    if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                                        GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                                        $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                                    } else {
                                                        setTimeout(function () {
                                                            var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                            if (datos[0].accessKey == "si") {
                                                                ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                                                                $('#txtDocumento_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
                                                            }
                                                        }, 10);
                                                    }
                                                }
                                            }
                                        }
                                    } else if (endPosition == 0 && startPosition == 0) {
                                        enter_ultimo = 0;

                                        if (configuracion_transaccion_documento.det_mostrar_sucursal) {
                                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_ccosto) {
                                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_subccosto) {
                                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + indice).focus(); }, 200);
                                        } else if (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) {
                                            setTimeout(function () { $('#txtDocumento_Detalle_VrCosto_cursor_' + indice).focus(); }, 200);
                                        } else {
                                            if ((!configuracion_transaccion_documento.det_mostrar_sucursal) && (!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo)) {
                                                const nextIndex = options.row.rowIndex + 2;

                                                if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                                    GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                                    $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                                    //$('#txtDocumento_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
                                                } else {
                                                    setTimeout(function () {
                                                        var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                        if (datos[0].accessKey == "si") {
                                                            ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                                                            $('#txtDocumento_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
                                                        }
                                                    }, 10);
                                                }
                                            }
                                        }
                                    } else {
                                        enter_ultimo = 0;
                                    }
                                }
                            }
                        }).appendTo(container);
                    }
                },

                //Vr Impuesto1
                {
                    caption: "Impuesto1",
                    dataField: "IntVrImpuesto1",
                    width: "10%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_documento.det_mostrar_vrimpuesto1,
                    cssClass: "centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        var titulo = "title = '" + FormatoHgi.monto(options.data.IntVrImpuesto1) + "'";
                        $('<span type="number" ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty" id="txtDocumento_Detalle_VrImpuesto_' + consecutivoProducto + '">' + FormatoHgi.monto(options.data.IntVrImpuesto1, ptro_gen_valor_decimales_d) + '</span>').appendTo(container);
                    },
                },

                //Vr Impuesto2
                {
                    caption: "Impuesto2",
                    dataField: "IntVrImpuesto2",
                    width: "10%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_documento.det_mostrar_vrimpuesto2,
                    cssClass: "centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        var titulo = "title = '" + FormatoHgi.monto(options.data.IntVrImpuesto2) + "'";
                        $('<span type="number" ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty" id="txtDocumento_Detalle_VrImpuesto2_' + consecutivoProducto + '">' + FormatoHgi.monto(options.data.IntVrImpuesto2, ptro_gen_valor_decimales_d) + '</span>').appendTo(container);
                    },
                },

                //Sucursal
                {
                    caption: "Sucursal",
                    dataField: "StrSucursal",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    visible: configuracion_transaccion_documento.det_mostrar_sucursal,
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_mostrar_sucursal) {
                            Documento_Indice++;
                        }
                        SrvComboTabla.ObtenerFiltro3({
                            Titulo: "Sucursal",
                            Nombre: 'Documento_Detalle_Sucursal_' + consecutivoProducto,
                            urlapi2: '/api/Sucursales/Consultar?valida_permiso=false',
                            urlapi3: '/api/Sucursales/ConsultarPorCodigo?valida_permiso=false&codigo_objeto=',
                            ValidarVacio: true,
                            index: Documento_Indice,
                            LargoCodigo: 12,
                            Ocultar_Lista: true,
                            Valor: options.data.StrSucursal,
                            Contenedor: "gridDocumentos",
                        }).then(function (Datos) {
                            $('<div>').append(Datos).appendTo(container);
                            var index = (options.row.rowIndex + 1);
                            $("#txt_filtro_Documento_Detalle_Sucursal_" + index).off("change").on("change", function () {
                                Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                detalle = options.data;
                                detalle.StrSucursal = $(this).val();
                                if ((!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo)) {
                                    GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                    $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                }
                            });

                            $("#txt_filtro_Documento_Detalle_Sucursal_" + index).on("keydown", function (event) {
                                if (event.key === "Enter") {
                                    if ((!configuracion_transaccion_documento.det_mostrar_ccosto) && (!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo)) {
                                        if (options.data.IdSeguridad === "" || options.data.IdSeguridad === undefined) {
                                            detalle = options.data;
                                            detalle.StrSucursal = $(this).val();
                                            GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                            $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                        } else {
                                            setTimeout(function () {
                                                var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                if (datos[0].accessKey == "si") {
                                                    detalle = options.data;
                                                    detalle.StrSucursal = $(this).val();;
                                                    ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                                                }
                                            }, 10);
                                        }
                                    }   
                                    }
                            });
                        })
                    }
                },

                //Ccosto
                {
                    caption: "Centro de costo",
                    dataField: "StrCCosto",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: configuracion_transaccion_documento.det_mostrar_ccosto,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_mostrar_ccosto) {
                            Documento_Indice++;
                        }
                        SrvComboTabla.ObtenerFiltro3({
                            Titulo: "Centro de costo",
                            Nombre: 'Documento_Detalle_Ccosto_' + consecutivoProducto,
                            urlapi2: '/api/CentrosCostos/Consultar?valida_permiso=false',
                            urlapi3: '/api/CentrosCostos/ConsultarPorCodigo?valida_permiso=false&codigo_objeto=',
                            ValidarVacio: true,
                            index: Documento_Indice,
                            LargoCodigo: 12,
                            Ocultar_Lista: true,
                            Valor: options.data.StrCCosto,
                            Contenedor: "gridDocumentos",
                        }).then(function (Datos) {
                            $('<div>').append(Datos).appendTo(container);
                            var index = (options.row.rowIndex + 1);
                            $("#txt_filtro_Documento_Detalle_Ccosto_" + index).off("change").on("change", function () {
                                Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                detalle = options.data;
                                detalle.StrCCosto = $(this).val();
                                if ((!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo)) {
                                    GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                    $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                }
                            });

                            $("#txt_filtro_Documento_Detalle_Ccosto_" + index).on("keydown", function (event) {
                                if (event.key === "Enter") {
                                    if ((!configuracion_transaccion_documento.det_mostrar_subccosto) && (!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo)) {

                                        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                            detalle = options.data;
                                            detalle.StrCCosto = $(this).val();
                                            GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                            $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                            //$('#txtDocumento_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
                                        } else {
                                            setTimeout(function () {
                                                var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                if (datos[0].accessKey == "si") {
                                                    detalle = options.data;
                                                    detalle.StrCCosto = $(this).val();;
                                                    ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                                                }
                                            }, 10);
                                        }
                                    }
                                }
                            });
                        })
                    }
                },

                //SubCcosto
                {
                    caption: "Subcentro de costo",
                    dataField: "StrSubCCosto",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: configuracion_transaccion_documento.det_mostrar_subccosto,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_mostrar_subccosto) {
                            Documento_Indice++;
                        }
                        SrvComboTabla.ObtenerFiltro3({
                            Titulo: "Sub Ccosto",
                            Nombre: 'Documento_Detalle_SubCcosto_' + consecutivoProducto,
                            urlapi2: '/api/SubCentrosCostos/Consultar?valida_permiso=false',
                            urlapi3: '/api/SubCentrosCostos/ConsultarPorCodigo?valida_permiso=false&codigo_objeto=',
                            ValidarVacio: true,
                            index: Documento_Indice,
                            LargoCodigo: 12,
                            Ocultar_Lista: true,
                            Valor: options.data.StrSubCCosto,
                            Contenedor: "gridDocumentos"
                        }).then(function (Datos) {
                            $('<div>').append(Datos).appendTo(container);
                            var index = (options.row.rowIndex + 1);
                            $("#txt_filtro_Documento_Detalle_SubCcosto_" + index).off("change").on("change", function () {
                                Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                detalle = options.data;
                                detalle.StrSubCCosto = $(this).val();
                                if ((!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo)) {
                                    GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                    $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                }
                            });

                            $("#txt_filtro_Documento_Detalle_SubCcosto_" + index).on("keydown", function (event) {
                                if (event.key === "Enter") {
                                    if ((!configuracion_transaccion_documento.det_mostrar_costo || !configuracion_transaccion_documento.det_capturar_costo)) {
                                        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                            detalle = options.data;
                                            detalle.StrSubCCosto = $(this).val();
                                            GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                            $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                            //$('#txtDocumento_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
                                        } else {
                                            setTimeout(function () {
                                                var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                if (datos[0].accessKey == "si") {
                                                    detalle = options.data;
                                                    detalle.StrSubCCosto = $(this).val();;
                                                    ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                                                }
                                            }, 10);
                                        }
                                    }
                                }
                            });
                        })
                    }
                },

                //Vr Costo
                {
                    caption: "Costo",
                    dataField: "IntValorCosto",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_documento.det_mostrar_costo,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) {
                            Documento_Indice++;
                        }
                        $('<div id="txtDocumento_Detalle_VrCosto_' + consecutivoProducto + '"></div>').dxNumberBox({
                            readOnly: !configuracion_transaccion_documento.det_capturar_costo,
                            value: options.data.IntValorCosto,
                            name: "txtDocumento_Detalle_VrCosto_" + consecutivoProducto,
                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_documento.compra_electronica) ? true : false,
                            inputAttr: {
                                id: "txtDocumento_Detalle_VrCosto_cursor_" + consecutivoProducto,
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Indice,
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_valor_decimales_d
                            },
                            onValueChanged: function (data) {
                                if (options.value != data.component._parsedValue) {
                                    detalle = options.data;
                                    detalle.IntValorCosto = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                }
                            },
                            onFocusOut: function (data) {
                                if (options.value != data.component._parsedValue) {
                                    detalle = options.data;
                                    detalle.IntValorCosto = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    Detalle_Pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    //Valor Costo es el ultimo campo del grid
                                    if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                        detalle = options.data;
                                        detalle.IntValorCosto = data.component._parsedValue;
                                        GuardarDocumentoDetalle(detalle, options.row.rowIndex + 1);
                                        $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                    } else {
                                        setTimeout(function () {
                                            var datos = $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
                                            if (datos[0].accessKey == "si") {
                                                detalle = options.data;
                                                detalle.IntValorCosto = data.component._parsedValue;
                                                ActualizarDocumentoDetalle(detalle, (options.row.rowIndex + 1));
                                            }
                                        }, 10);
                                    }
                                }
                            }
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                            validationRules: [{
                                type: "numeric",
                                message: "El campo debe ser numérico"
                            }, {
                                type: "range",
                                min: 0,
                                message: "Valor del costo no puede ser negativo"
                            }]
                        }).appendTo(container);
                    }
                },

                //Vr Imp. Plastico
                {
                    caption: "Imp. Plástico",
                    dataField: "IntValorImpPlastico",
                    width: "10%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: configuracion_transaccion_documento.det_mostrar_impPlastico,
                    cssClass: "centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        var titulo = "title = '" + FormatoHgi.monto(options.data.IntValorImpPlastico) + "'";
                        $('<span type="number" ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty" id="txtDocumento_Detalle_VrImpPlastico_' + consecutivoProducto + '">' + FormatoHgi.monto(options.data.IntValorImpPlastico, ptro_gen_valor_decimales_d) + '</span>').appendTo(container);
                    },
                },

                //Botón Guardar
                {
                    width: "7%",
                    disabled: !data.habilitar_documento,
                    alignment: 'center',
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        //Documento_Indice++;
                        $("<div id='txtDocumento_Detalle_Boton_" + consecutivoProducto + "' style='display:none;'></div>").dxButton({
                            icon: "check",
                            type: "success",
                            name: "txtDocumento_Detalle_Boton" + consecutivoProducto,
                            id: "txtDocumento_Detalle_Boton" + consecutivoProducto,
                            tabIndex: Documento_Indice + 1,
                            disabled: !data.habilitar_documento,
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                            inputAttr: {
                                id: "txtDocumento_Detalle_Boton" + consecutivoProducto,
                                style: "width: 100%; text-align:center;",
                            },
                            accessKey: "No",
                            onClick: function (e) {
                                var index = options.row.rowIndex + 1;
                                var result = e.validationGroup.validate();
                                if (result.isValid) {
                                    GuardaOActualiza(options);
                                } else {
                                    var permite_guardar = true;
                                    try {
                                        result.brokenRules.forEach(function (v) {
                                            if (configuracion_transaccion_documento.control_existencias == 2 && v.message == "Saldo Inexistente") {
                                                permite_guardar = false;
                                                DevExpress.ui.notify(v.message, 'error', 3000);
                                                setTimeout(function () {
                                                    $("#txtDocumento_Detalle_Cantidad_cursor_" + index).focus();
                                                }, 500);
                                                throw "Salir del forEach";
                                            }

                                            if (configuracion_transaccion_documento.control_existencias == 3 && v.message == "Saldo Inexistente") {
                                                permite_guardar = false;
                                                DevExpress.ui.notify(v.message, 'error', 3000);
                                                setTimeout(function () {
                                                    $("#txtDocumento_Detalle_Cantidad_cursor_" + index).focus();
                                                }, 500);
                                                throw "Salir del forEach";
                                            }

                                            if ((configuracion_transaccion_documento.control_costo == 2 && v.message == " Precio por Debajo Del costo")) {//Bloqueo
                                                permite_guardar = false;
                                                DevExpress.ui.notify(v.message, 'error', 3000);
                                                try {
                                                    DevExpress.ui.notify(result.brokenRules[0].message, 'error', 3000);
                                                } catch (e) {
                                                    DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
                                                }
                                                setTimeout(function () {
                                                    switch (v.message) {
                                                        case "Precio por debajo del costo":
                                                            $("#txtDocumento_Detalle_ValorUnitario_cursor_" + index).focus();
                                                            break;
                                                        case " Precio por Debajo Del costo":
                                                            $("#txtDocumento_Detalle_ValorUnitario_cursor_" + index).focus();
                                                            break;
                                                        case "Precio por debajo del Registrado al Producto":
                                                            $("#txtDocumento_Detalle_ValorUnitario_cursor_" + index).focus();
                                                            break;
                                                        case "Saldo Inexistente":
                                                            $("#txtDocumento_Detalle_Cantidad_cursor_" + index).focus();
                                                            break;
                                                        default:
                                                            // code block
                                                    }
                                                }, 500);
                                                throw "Salir del forEach";
                                            }

                                            if ($("#txtDocumento_Detalle_Lote_cursor_" + index).val() == "") {
                                                permite_guardar = false;
                                            }

                                            if ($("#txtDocumento_Detalle_Talla_cursor_" + index).val() == "") {
                                                permite_guardar = false;
                                            }

                                            if ($("#txtDocumento_Detalle_Color_cursor_" + index).val() == "") {
                                                permite_guardar = false;
                                            }
                                        });
                                    } catch (e) { $("#wait").hide() }
                                    if (permite_guardar) {
                                        GuardaOActualiza(options);
                                    }
                                }
                            },
                            onContentReady: function (e) {
                                setTimeout(function () {
                                    $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                }, 200);
                            }
                        }).appendTo(container);
                    },
                },

                //Botón Eliminar
                {
                    caption: "",
                    width: "3%",
                    alignment: 'center',
                    cssClass: "centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Eliminar_Det = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "" && data.habilitar_documento) ? "visibility" : "hidden";
                        $("<div>")
                            .append($('<a style="text-decoration: none; visibility:' + Eliminar_Det + ';" title="Eliminar Producto" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
                                onClick: function () {
                                    LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDetalle, options.data.IdSeguridad);
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                            ).appendTo(container);
                    }
                },
            ]
        });

        //Crear Nueva linea en blanco
        CrearNuevoDetalle(detalle_en_blanco.detalles);
    }

    function focusEnProducto() {
        const selector = 'input[accesskey="codigo_producto"]';
        let intentos = 0;
        const maxIntentos = 10;

        const intentarFocus = setInterval(() => {
            const input = document.querySelector(selector);
            if (input) {
                input.focus();
                clearInterval(intentarFocus);
            } else if (++intentos >= maxIntentos) {
                clearInterval(intentarFocus);
                console.warn("No se encontró el campo para enfocar");
            }
        }, 100);
    }

    function limpiarFila(rowIndex) {

        var gridDetalle = $("#gridDocumentos").dxDataGrid("instance");
        var fila = gridDetalle.getVisibleRows()[rowIndex].data;

        // Lista de campos a limpiar
        fila.StrProducto = "";
        fila.StrDescripcion = "";
        fila.IntGratis = 0;
        fila.IntBienCubierto = 0;
        fila.IntCantidad = 0;
        fila.IntValorUnitario = 0;
        fila.IntValorUnitarioSin = 0;
        fila.IntValorTotal = 0;
        fila.IntValorIva = 0;
        fila.IdSeguridad = "";
        fila.IntValorDescuento = 0;
        fila.IntVrImpuesto1 = 0;
        fila.IntVrImpuesto2 = 0;
        fila.IntPorDescuento = 0;
        fila.CantidadMaxima = 0;
        fila.StrSucursal = "0";
        fila.StrCCosto = "0";
        fila.StrSubCCosto = "0";

        gridDetalle.refresh();

        setTimeout(function () {
            $('input[accesskey="codigo_producto"]:last').focus();
        }, 500);
    }

    //Consultar Cuotas documento
    function ConsultarDocumentoCuotas() {

        var button = $("#BtnGuardarDocumento").dxButton("instance");
        var doc_habili = button.option("disabled");

        //Grid Contactos
        $("#gridDocumentoCuotas").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/DocumentosCuotas/ConsultarNew',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/DocumentosCuotas/Insertar?transaccion=' + txt_hgi_Documento_Transaccion + '&documento=' + txt_hgi_Documento,
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/DocumentosCuotas/ActualizarNew',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/DocumentosCuotas/EliminarNew',
                onBeforeSend: function (method, ajaxOptions) {

                    var filtros = [
                        ['IntDocumento', '=', txt_hgi_Documento],
                        'and',
                        ['IntTransaccion', '=', txt_hgi_Documento_Transaccion]
                    ];

                    ajaxOptions.data.filter = JSON.stringify(filtros);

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
                allowUpdating: !doc_habili,
                allowAdding: !doc_habili,
                allowDeleting: !doc_habili,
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
                $("#gridDocumentoCuotas").dxDataGrid({ focusedRowKey: "" });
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

            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            ConsultarDocumentoCuotas();
                        }
                    }
                })
            },
            columns: [
                {
                    caption: 'Cuota',
                    dataField: 'IntCuota',
                },
                {
                    caption: 'Vence',
                    dataField: 'DatVencimiento',
                    dataType: "date",
                    format: "yyyy-MM-dd",
                },
                {
                    caption: 'Porcentaje',
                    dataField: 'IntPorcentaje',
                    format: {
                        type: "percent",
                        precision: ptro_gen_porcentaje_decimales,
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
                {
                    caption: 'Capital',
                    dataField: 'IntCapital',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales,
                    },
                },
                {
                    caption: 'Interés',
                    dataField: 'IntInteres',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales,
                    },
                }
            ]
        });
    }

    function IrAlSiguienteRegistro(index) {

        var producto_gratis = (configuracion_transaccion_documento.det_mostrar_producto_gratis) ? false : true;
        //var bien_cubierto = (configuracion_transaccion_documento.det_producto_cubierto) ? false : true;
        var muestra_lote = (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote) ? false : true;
        var muestra_talla = (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) ? false : true;
        var muestra_color = (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) ? false : true;
        var muestra_serie = (configuracion_transaccion_documento.det_mostrar_serie) ? false : true;
        var muestra_serie1 = (configuracion_transaccion_documento.det_mostrar_serie1) ? false : true;
        var muestra_serie2 = (configuracion_transaccion_documento.det_mostrar_serie2) ? false : true;
        var muestra_serie3 = (configuracion_transaccion_documento.det_mostrar_serie3) ? false : true;
        var muestra_docRefD = (configuracion_transaccion_documento.det_mostrar_manejadocref) ? false : true;
        var cantidad = (configuracion_transaccion_documento.compra_electronica || (configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor == 1)) ? true : false;
        var muestra_factor = (configuracion_transaccion_documento.det_mostrar_factor && configuracion_transaccion_documento.asigna_factor == 2) ? false : true;
        var valor_unitario = (configuracion_transaccion_documento.det_capturar_valor_unitario) ? false : true;
        var descuento = (configuracion_transaccion_documento.det_capturar_pordesc) ? false : true;
        var valor_descuento = (configuracion_transaccion_documento.det_capturar_valordesc) ? false : true;
        var muestra_fecha1 = (configuracion_transaccion_documento.det_mostrar_intfecha1) ? false : true;
        var muestra_fecha2 = (configuracion_transaccion_documento.det_mostrar_intfecha2) ? false : true;
        var muestra_sucursal = (configuracion_transaccion_documento.det_mostrar_sucursal) ? false : true;
        var muestra_ccosto = (configuracion_transaccion_documento.det_mostrar_ccosto) ? false : true;
        var muestra_subccosto = (configuracion_transaccion_documento.det_mostrar_subccosto) ? false : true;
        var muestra_costo = (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) ? false : true;


        if (producto_gratis && muestra_lote && muestra_talla && muestra_color && muestra_serie && muestra_serie1 && muestra_serie2 && muestra_serie3 && muestra_docRefD && cantidad && muestra_factor && valor_unitario && descuento && valor_descuento && muestra_fecha1 && muestra_fecha2 && muestra_sucursal && muestra_ccosto && muestra_subccosto && muestra_costo) {
            if (ValidarCodigo(index)) {
                document.getElementById("txtDocumento_Detalle_Boton_" + index).click();
            }
        }
    }

    var popup = null;
    function MostrarlistadePrecio(index, producto) {

        if (producto != '' && producto != undefined) {

            popup = $('#lista_precio').dxPopup({
                //contentTemplate: popupContentTemplate,
                width: 700,
                height: 170,
                container: '.gridDocumentos',
                showTitle: true,
                title: 'Lista de Precios de ' + producto + ' - ' + $('#txtDocumento_Detalle_Descripcion_' + index).text(),
                visible: false,
                dragEnabled: false,
                closeOnOutsideClick: true,
                showCloseButton: true,
                //position: {
                //	at: 'bottom',
                //	my: 'center',
                //},
                toolbarItems: [
                    {
                        widget: 'dxButton',
                        toolbar: 'bottom',
                        location: 'before',
                        options: {
                            inputAttr: {
                                title: "Este es el valor del precio 1",
                            },
                            icon: 'money',
                            text: '1',
                            onClick() {
                                ActualizarPrecioDeLista(index, producto, 1);
                            },
                        },
                    }, {
                        widget: 'dxButton',
                        toolbar: 'bottom',
                        location: 'before',
                        options: {
                            icon: 'money',
                            text: '2',
                            onClick() {
                                ActualizarPrecioDeLista(index, producto, 2);
                            },
                        },
                    }, {
                        widget: 'dxButton',
                        toolbar: 'bottom',
                        location: 'before',
                        options: {
                            icon: 'money',
                            text: '3',
                            onClick() {
                                ActualizarPrecioDeLista(index, producto, 3);
                            },
                        },
                    }, {
                        widget: 'dxButton',
                        toolbar: 'bottom',
                        location: 'before',
                        options: {
                            icon: 'money',
                            text: '4',
                            onClick() {
                                ActualizarPrecioDeLista(index, producto, 4);
                            },
                        },
                    }, {
                        widget: 'dxButton',
                        toolbar: 'bottom',
                        location: 'before',
                        options: {
                            icon: 'money',
                            text: '5',
                            onClick() {
                                ActualizarPrecioDeLista(index, producto, 5);
                            },
                        },
                    }, {
                        widget: 'dxButton',
                        toolbar: 'bottom',
                        location: 'before',
                        options: {
                            icon: 'money',
                            text: '6',
                            onClick() {
                                ActualizarPrecioDeLista(index, producto, 6);
                            },
                        },
                    }, {
                        widget: 'dxButton',
                        toolbar: 'bottom',
                        location: 'before',
                        options: {
                            icon: 'money',
                            text: '7',
                            onClick() {
                                ActualizarPrecioDeLista(index, producto, 7);
                            },
                        },
                    }, {
                        widget: 'dxButton',
                        toolbar: 'bottom',
                        location: 'before',
                        options: {
                            icon: 'money',
                            text: '8',
                            onClick() {
                                ActualizarPrecioDeLista(index, producto, 8);
                            },
                        },
                    }],
            }).dxPopup('instance');

            popup.show();
        }

    }

    function ActualizarPrecioDeLista(index, producto, lista) {

        SrvProductos.ObtenerPrecioLista(producto, lista).then(function (precio) {
            $('#txtDocumento_Detalle_ValorUnitario_' + index).dxNumberBox({ value: precio });
            $('#txtDocumento_Detalle_ValorUnitario_cursor_' + index).focus();

            popup.hide();
        });
    }

    function GuardaOActualiza(options) {
        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {

            var serie = "Null"
            if (configuracion_transaccion_documento.det_mostrar_serie == true) {
                serie = detalle.StrSerie
            }

            //Crear Nuevo Detalle
            detalle = {
                "IntTransaccion": txt_hgi_Documento_Transaccion,
                "IntDocumento": txt_hgi_Documento,
                "StrProducto": detalle.StrProducto,
                "IntGratis": detalle.IntGratis,
                "IntBienCubierto": detalle.IntBienCubierto,
                "IntCantidad": detalle.IntCantidad,
                "IntValorUnitario": detalle.IntValorUnitario,
                "IdSeguridad": detalle.IdSeguridad,
                "IntPorDescuento": detalle.IntPorDescuento,
                "IntValorDescuento": detalle.IntValorDescuento,
                "CantidadMaxima": detalle.CantidadMaxima,
                "IntValorCosto": detalle.IntValorCosto,
                "StrSucursal": detalle.StrSucursal,
                "StrCCosto": detalle.StrCCosto,
                "StrSubCCosto": detalle.StrSubCCosto,
                "IntValorImpPlastico": detalle.IntValorImpPlastico,
                "StrLote": detalle.StrLote,
                "StrTalla": detalle.StrTalla,
                "StrColor": detalle.StrColor,
                "IntFactor": detalle.IntFactor,
                "StrSerie": serie,
                "StrSerie1": detalle.StrSerie1,
                "StrSerie2": detalle.StrSerie2,
                "StrSerie3": detalle.StrSerie3,
                "DatFecha1": detalle.DatFecha1,
                "DatFecha2": detalle.DatFecha2,
                "IntDocRefD": detalle.IntDocRefD,
            }

            angular.element('#DocumentosGestionController').scope().GuardarDetalleDocumentoCtrl(detalle);

            $("#txtDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();


        } else {
            //ActualizarDocumentoDetalle(options.data, (options.row.rowIndex + 1));
            //Actualizar
            if (detalle.IdSeguridad != "" && detalle.IdSeguridad != undefined) {

                if (detalle.IdSeguridad == "null") {
                    DevExpress.ui.notify("El detalle actual no tiene id de seguridad", 'error', 3000);
                    return false;
                }
                detalle = {
                    "IdSeguridad": detalle.IdSeguridad,
                    "IntTransaccion": detalle.IntTransaccion,
                    "IntDocumento": detalle.IntDocumento,
                    "StrProducto": detalle.StrProducto,
                    "IntGratis": detalle.IntGratis,
                    "IntBienCubierto": detalle.IntBienCubierto,
                    "IntCantidad": detalle.IntCantidad,
                    "IntValorUnitario": detalle.IntValorUnitario,
                    "IdSeguridad": detalle.IdSeguridad,
                    "IntPorDescuento": detalle.IntPorDescuento,
                    "IntValorDescuento": detalle.IntValorDescuento,
                    "IntValorCosto": detalle.IntValorCosto,
                    "StrSucursal": detalle.StrSucursal,
                    "StrCCosto": detalle.StrCCosto,
                    "StrSubCCosto": detalle.StrSubCCosto,
                    "IntValorImpPlastico": detalle.IntValorImpPlastico,
                    "StrLote": detalle.StrLote,
                    "StrTalla": detalle.StrTalla,
                    "StrColor": detalle.StrColor,
                    "IntFactor": detalle.IntFactor,
                    "StrSerie": detalle.StrSerie,
                    "StrSerie1": detalle.StrSerie1,
                    "StrSerie2": detalle.StrSerie2,
                    "StrSerie3": detalle.StrSerie3,
                    "DatFecha1": detalle.DatFecha1,
                    "DatFecha2": detalle.DatFecha2,
                    "IntDocRefD": detalle.IntDocRefD,
                }

                angular.element('#DocumentosGestionController').scope().GuardarDetalleDocumentoCtrl(detalle, options.row.rowIndex + 1);
            }
        }
    }

    //Eliminar Detalle
    function EliminarDetalle(IdSeguridad) {
        $("#lbldocumento_existencia").text("");
        $("#lbldocumento_disponible").text("");

        SrvDocumentos.EliminarDetalle(IdSeguridad).then(function (data) {
            AlmacenDocumentos.push([{
                type: "remove",
                key: IdSeguridad
            }]);
            try {
                ConsultarDetalleProductos(data);
            } catch (e) { }

            try {
                LlenarEncabezado_Documento(data);
            } catch (e) {

            }

        });
    }

    //Campos de totales y observaciones
    $("#txtDocumento_Observaciones").dxTextArea({
        label: "Observaciones",
        height: 100,
        value: "",
        onValueChanged: function (data) {
            txt_hgi_documento_observaciones = data.value;
        }
    }).dxTextArea("instance");

    $("#txtDocumento_PorIntereses").dxNumberBox({
        label: "Tasa Interés",
        value: 0,
        inputAttr: {
            style: "text-align: right;",
        },
        min: 0,
        max: 1,
        step: 0.01,
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        onValueChanged: function (data) {
            txt_hgi_Documento_PorIntereses = data.value;
        },
    });

    $("#txtDocumento_IntIntereses").dxNumberBox({
        label: "Intereses",
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align: right;",
        },
    });

    $("#txtDocumento_Totales_Manuales").dxRadioGroup({
        items: datos_totales_manuales,
        layout: "horizontal",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        disabled: !configuracion_transaccion_documento.encabezado_totales_manuales,
        value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, txt_hgi_documento_totales_manuales)].Codigo,
        onValueChanged: function (data) {
            txt_hgi_documento_totales_manuales = data.value;

            if (txt_hgi_documento_totales_manuales == 1) {
                $("#txtDocumento_RteFte").dxNumberBox({
                    readOnly: false,
                });

                $("#txtDocumento_RetIva").dxNumberBox({
                    readOnly: false,
                });
            }


        },
        //onContentReady: function (data) {
        //	txt_hgi_documento_totales_manuales = datos_totales_manuales[SeleccionarItem(datos_totales_manuales, datos.IntModoGral)].Codigo;

        //$('#txtDocumento_Totales_Manuales').keydown(function (data) {
        //	if (data.keyCode == 13 || data.keyCode == 113) {
        //		TeclaEnterParametrosGenerales("txtDocumento_Totales_Manuales");
        //	}
        //});
        //},
    });

    $("#txtDocumento_RteFte").dxNumberBox({
        label: "Rte Fte",
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    });

    $("#txtDocumento_RetIva").dxNumberBox({
        label: "Ret Iva",
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    });

    $("#txtDocumento_AutReteF").dxNumberBox({
        label: "Aut. Rete Fte",
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    });

    $("#txtDocumento_RetIca").dxNumberBox({
        label: "Ret Ica",
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    });

    $("#txtDocumento_Neto").dxNumberBox({
        label: "Neto",
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    });

    $("#txtDocumento_Valor").dxNumberBox({
        label: "Valor",
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    });

    $("#txt_documento_totales_Descuento").dxNumberBox({
        label: "Descuento",
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    });

    $("#txtDocumento_SubTotal").dxNumberBox({
        label: "Sub Total",
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    });

    $("#txtDocumento_Iva").dxNumberBox({
        label: "Iva",
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    });

    $("#txtDocumento_ImpCon").dxNumberBox({
        label: "Imp Con",
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    });

    $("#txtDocumento_Total").dxNumberBox({
        label: "Total",
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    });

    $("#txtDocumento_Puntos").dxNumberBox({
        label: "Puntos",
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_cantidad_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
        onValueChanged: function (data) {
            txt_hgi_Documento_Puntos = data.value;
        },
    });

    //Botón guardar
    $("#BtnGuardarDocumento").dxButton({
        icon: "save",
        text: "Guardar",
        type: "success",
        validationGroup: ValidarGestionDocumento,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarEncabezado();
                //Se debe Validar si se va a colocar dentro del tecla enter del tercero
                $rootScope.ConsultarProductos();
                $rootScope.ConsultarFormaPagosDocPos();
                $rootScope.ConsultarBancosDocPos();

                if (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                    $rootScope.ConsultarLotes("");
                }

                if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                    $rootScope.ConsultarTallas("", "");
                }

                if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                    $rootScope.ConsultarColores("", "", "");
                }


            } else {
                abrirModal("modal_Documento_validacion");
            }
        },

    });

    $("#BtnEliminarDocumento").dxButton({
        icon: "close",
        text: "Eliminar",
        type: "danger",
        visible: false,
        validationGroup: ValidarGestionDocumento,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                LoadSwalConfirm('warning', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-warning', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDocumento, txt_hgi_Documento_idSeguridad);
            } else {
                abrirModal("modal_Documento_validacion");
            }
        }
    });

    //Eliminar Documento
    function EliminarDocumento(IdSeguridad) {
        SrvDocumentos.Eliminar(IdSeguridad).then(function (data) {
            try {
                if (data != "" && data != undefined) {
                    //LoadSwalBasic('error', 'Proceso', data, 'btn btn-danger', 'Aceptar');
                    DevExpress.ui.notify(data, 'success', 3000);

                }
            } catch (e) {
                //Se coloca esta validación ya que no siempre llega esta propiedad
            }
            DocumentosIrAConsulta();
            $rootScope.ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Tercero);
        });
    }

    $("#BtnCuotasDocumento").dxButton({
        icon: "percent",
        text: "Cuotas",
        onClick: function (e) {
            $("#gridDocumentos").hide();
            $("#gridDocumentoCuotas").show();
            $("#BtnCuotasDocumento").dxButton({ visible: false });
            $("#BtnCuotasDocumento_volver").dxButton({ visible: true });
            ConsultarDocumentoCuotas();
        }
    });

    $("#BtnCuotasDocumento_volver").dxButton({
        icon: "fields",
        text: "Detalle",
        visible: false,
        onClick: function (e) {
            $("#gridDocumentos").show();
            $("#gridDocumentoCuotas").hide();
            $("#BtnCuotasDocumento").dxButton({ visible: true });
            $("#BtnCuotasDocumento_volver").dxButton({ visible: false });
        }
    });

    $("#BtnAtrasDocumento").dxButton({
        icon: "undo",
        text: "Atras",
        type: "default",
        onClick: function (e) {
            DocumentosIrAConsulta();
            $rootScope.ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Tercero);
        }
    });

    $("#BtnNuevoDocumento").dxButton({
        icon: "add",
        text: "Nuevo",
        //type: "default",
        onClick: function (e) {
            $("#lbl_documento_ultimo_documento").text('');
            Set_Documento_Transaccion('');
            txt_hgi_Documento = "";
            $("#txtDocumento").val('');
            LimpiarDocumentoIngreso();
            DocumentosIrAGestion();

            // Enfocar campo Transacciones
            var indexTransaccion = $("#Documento_Transaccion").dxLookup("instance").option().tabIndex;
            indexTransaccion = indexTransaccion - 1;
            envia_foco_al_siguiente_campo(indexTransaccion);
        }
    });

    $("#BtnImprimirDocumento").dxButton({
        icon: "print",
        text: "Imprimir",
        visible: false,
        onClick: function (e) {
            Documento_impreso = true;
            //Actualizar Documento antes de enviar a la DIAN
            try {
                SrvDocumentos.RecalcularValores(txt_hgi_Documento_idSeguridad).then(function (data) {
                    if (configuracion_transaccion_documento.tipo_documento > 0) {
                        if (configuracion_transaccion_documento.tipo_documento == 6) {
                            $("#wait").show();
                            $.ajax({
                                url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosElectronicos/ObtenerRutaAdquriente',
                                type: 'POST',
                                data: {
                                    IntDocumento: txt_hgi_Documento,
                                    IntDocRef: txt_hgi_DocRef,
                                    StrTercero: txt_hgi_Documento_Tercero,
                                    IntTransaccion: txt_hgi_Documento_Transaccion
                                },
                                headers:
                                {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                },
                                success: function (datos) {
                                    //Abrimos url del archivo
                                    window.open(datos);
                                    $("#wait").hide();
                                },
                                error: function (error) {
                                    $("#wait").hide();
                                    LoadSwalBasic('error', 'Proceso', error.responseJSON, 'btn btn-danger', 'Aceptar');
                                }
                            });
                        }
                        else {
                            if (url_pdf != "" && url_pdf != undefined && url_pdf != null) {
                                $.ajax({
                                    url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosElectronicos/ObtenerURLArchivo', type: 'POST',
                                    data: {
                                        id_transaccion: txt_hgi_Documento_Transaccion,
                                        doc_idSeguridad: txt_hgi_Documento_idSeguridad,
                                        url_archivo: url_pdf,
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
                            } else {
                                SrvDocumentosElectronicos.ObtenerDocumento(txt_hgi_Documento_idSeguridad, txt_hgi_Documento_Transaccion).then(function (data) {

                                    //ConsultarDocumento(txt_hgi_Documento_idSeguridad);
                                    if (data.Ruta_Plataforma != "No se encontró una configuración para el ambiente y la versión solicitados.") {
                                        window.open(data.Ruta_Plataforma + "/Views/ReportDesigner/ReportViewer.aspx?Documento=" + data.Documento + "&Configuracion=" + data.Configuracion);
                                    } else {
                                        LoadSwalBasic('error', 'Proceso', "Debe configurar un ambiente en la transacción", 'btn btn-danger', 'Aceptar');
                                    }
                                });

                            }
                            //$('<form method="post" action="http://habilitacion.mifacturaenlinea.com.co/Views/ReportDesigner/ReportViewer.aspx" target="TheWindow"> <input type="hidden" name="Documento" value="' + data + '"></form>').appendTo('body').submit().remove();			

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
                                    id_seguridad: txt_hgi_Documento_idSeguridad,
                                    tipo_documento: configuracion_transaccion_documento.tipo_transaccion,
                                    codigo_transaccion: txt_hgi_Documento_Transaccion,
                                    numero_documento: txt_hgi_Documento
                                });


                            }
                        });
                    }
                });
            } catch (e) {
                console.log(" Error en proceso RecalcularValores : ", e);
            }

        }
    });

    // Imprimir en lote: Inhabilitado temporalmente porque no se ha terminado la funcionalidad
    //// Imprimir documentos en lote
    //$("#BtnImprimirDocumentoLote").dxButton({
    //	icon: "print",
    //	text: "Imprimir en lote",
    //	visible: false,
    //	onClick: function (e) {

    //		if (txt_hgi_Documento_Transaccion != "") {
    //			abrirModal('modal_Impresion_Lote');

    //			// Cargar impresión en lote por defecto con el último documento
    //			var id_Documento = $('#txtDocumento').val();
    //			$("#imprimir_lote_hasta").dxNumberBox({
    //				value: id_Documento,
    //				min: 1,
    //				max: id_Documento,
    //			});

    //			$("#imprimir_lote_desde").dxNumberBox({
    //				value: id_Documento,
    //				min: 1,
    //				max: id_Documento,
    //			});
    //		}
    //	}
    //});
    // Imprimir en lote: Inhabilitado temporalmente porque no se ha terminado la funcionalidad

    // Cargar campo Imprimir lote desde
    $("#imprimir_lote_desde").dxNumberBox({
        placeholder: "Imprimir desde...",
        displayExpr: "Texto",
        value: null,
        min: 1,
        showSpinButtons: true,
        invalidValueMessage: "El valor debe de ser un número",
        dataSource: imprimir_lote_desde,
        onValueChanged: function (data) {
            imprimir_lote_desde = data.value;

            // Validar que el documento inicial no esté vacío
            if (!imprimir_lote_desde) {
                $("#imprimir_lote_desde").dxNumberBox({
                    value: 1,
                });
            }

            // Validar que el documento inicial sea menor al último
            if (imprimir_lote_desde > imprimir_lote_hasta) {
                $("#imprimir_lote_desde").dxNumberBox({
                    value: imprimir_lote_hasta,
                    min: 1,
                    max: imprimir_lote_hasta,
                });
            }
        },
        elementAttr: {
            id: "imprimir_lote_desde",
            title: "Número del documento desde donde se hará la impresión en lote",
            style: "text-align: right; margin-bottom: 10px;",
            //  class: "class-name"
        }
    }).dxValidator({
        validationGroup: formImprimirDocsLote,
        validationRules: [{
            type: 'required',
            message: 'Documento requerido',
        }, {
            type: "range",
            min: 1,
            message: "Documento no válido"
        }]
    });

    // Cargar campo Imprimir lote hasta
    $("#imprimir_lote_hasta").dxNumberBox({
        placeholder: "Imprimir hasta...",
        displayExpr: "Texto",
        value: null,
        min: 1,
        showSpinButtons: true,
        invalidValueMessage: "El valor debe de ser un número",
        dataSource: imprimir_lote_hasta,
        onValueChanged: function (data) {
            imprimir_lote_hasta = data.value;

            // Validar que el documento inicial no esté vacío
            if (!imprimir_lote_hasta) {
                $("#imprimir_lote_hasta").dxNumberBox({
                    value: 1,
                });
            }

            // Validar que el documento inicial sea menor al último
            if (imprimir_lote_desde > imprimir_lote_hasta) {
                $("#imprimir_lote_desde").dxNumberBox({
                    value: imprimir_lote_hasta,
                    min: 1,
                    max: imprimir_lote_hasta,
                });
            }

            // Actualizar nuevo máximo hasta donde Imprimir en lote
            $("#imprimir_lote_desde").dxNumberBox({ max: imprimir_lote_hasta });
        },
        elementAttr: {
            id: "imprimir_lote_hasta",
            title: "Número del documento hasta donde se hará la impresión en lote",
            style: "text-align: right; margin-bottom: 10px;",
            //  class: "class-name"
        }
    }).dxValidator({
        validationGroup: formImprimirDocsLote,
        validationRules: [{
            type: 'required',
            message: 'Documento requerido',
        }, {
            type: "range",
            min: 1,
            message: "Documento no válido"
        }]
    });

    // Cargar campo Formato de impresión
    //SrvComboTabla.ObtenerFiltro({
    //    Titulo: "Formatos de impresión",
    //    Nombre: 'formato_impresion_lote',
    //    urlapi: '/api/FormatosNet/ConsultarTodo?valida_permiso=false',
    //    ValidarVacio: true,
    //    //index: 2000,
    //    //LargoCodigo: 3,
    //    //LargoTexto: 9,
    //    //Nombre_Function: "TeclaEnterFormatosImpresionCarga();",
    //    elementAttr: {
    //        id: "formato_impresion_lote",
    //        title: "Elige el formato de impresión",
    //        style: "margin-bottom: 10px;",
    //        //  class: "class-name"
    //    },
    //    Grupo_Validacion: "formImprimirDocsLote"
    //}).then(function (Datos) {
    //    $scope.formato_impresion_lote = Datos;
    //});

    $("#summaryImpresionLote").dxValidationSummary({
        validationGroup: formImprimirDocsLote
    });

    // Botón Aceptar para confirmar la impresión en lote
    $("#Btn_Imprimir_Lote_Aceptar").dxButton({
        text: "Aceptar",
        type: "success",
        //tabIndex: 2002,
        //ValidarVacio: true,
        validationGroup: formImprimirDocsLote,
        onClick: function (e) {

            var result = e.validationGroup.validate();
            if (result.isValid) {

                // Validar que el documento inicial sea menor al último
                if (imprimir_lote_desde > imprimir_lote_hasta) {
                    $("#imprimir_lote_desde").dxNumberBox({
                        value: imprimir_lote_hasta,
                        min: 1,
                        max: imprimir_lote_hasta,
                    });
                }

                if (imprimir_lote_desde && imprimir_lote_hasta && txt_hgi_formato_impresion_lote) {

                    $.ajax({
                        url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
                        headers:
                        {
                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                        },
                        success: function (datos) {
                            OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
                                auth: JSON.stringify(datos),
                                impresionLote: true,
                                codigo_transaccion: txt_hgi_Documento_Transaccion,
                                imprimir_lote_desde: imprimir_lote_desde,
                                imprimir_lote_hasta: imprimir_lote_hasta,
                                formato_impresion_lote: txt_hgi_formato_impresion_lote,
                            });
                        }
                    });
                }
            }
        },
    });

    // Botón Cancelar para cancelar la impresión en lote
    $("#Btn_Imprimir_Lote_Cancelar").dxButton({
        text: "Cancelar",
        type: "danger",
        //tabIndex: 2003,
        //validationGroup: ValidarGestionDocumentoPedido,
        onClick: function (e) {
            cerrarModal('modal_Impresion_Lote');
        },
    });

    $("#BtnDian").dxDropDownButton({
        items: opciones_btndian,
        splitButton: true,
        onItemClick: function (e) {

            if (e.itemData.id == 1) {
                EnviarDian();
            }
            else if (e.itemData.id == 2) {
                if (url_xml != "" && url_xml != undefined) {
                    window.open(url_xml);
                } else {
                    DevExpress.ui.notify("Documento Invalido", 'error', 3000);
                }
            }
            else if (e.itemData.id == 3) {
                if (url_pdf != "" && url_pdf != undefined) {
                    window.open(url_pdf);
                } else {
                    DevExpress.ui.notify("Documento Invalido", 'error', 3000);
                }
            }
            //DevExpress.ui.notify(e.itemData.id, "success", 600);
        },
        text: "DIAN",
        icon: "fieldchooser",
        displayExpr: "name",
        keyExpr: "id",
        visible: false,
        useSelectMode: false
    });

    $("#BtnPago").dxButton({
        text: "PAGO",
        icon: "money",
        visible: false,
        onClick: function (e) {
            abrirModal('modal_Documento_Pagos');
            if (txt_hgi_Documento != "") {
                SrvDocumentos.ObtenerPorDocumentoPagoPos(txt_hgi_Documento_Transaccion, txt_hgi_Documento).then(function (data) {

                    ConsultarDocumentosPagoPos(data);
                    setTimeout(function (e) {
                        $('#txtDocumentosPagoPos_Detalle_FPago_cursor_' + DocumentosPagosPos_Storage.length).focus();
                    }, 2000);
                }).catch(
                    //abrirModal('modal_Documento_Pagos')
                );
            }

        }
    });

    $("#BtnAjuste").dxButton({
        text: "AJUSTE",
        icon: "fieldchooser",
        visible: false,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                LoadSwalConfirm('error', 'Proceso', '¿Desea Realizar el Ajuste de Inventario ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', AjusteDocumento, txt_hgi_Documento_idSeguridad);
            } else {
                abrirModal("modal_Documento_validacion");
            }
        }
    });

    //Ajuste Inventario Documento
    function AjusteDocumento(IdSeguridad) {

        SrvDocumentos.AjusteDocumento(IdSeguridad).then(function (data) {

            DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
            $("#txtDocumento").val(data.IntDocumento);
            txt_hgi_Documento = data.IntDocumento;
            txt_hgi_Documento_idSeguridad = data.IdSeguridad;
            ConsultarDetalleProductos(data);
        });

    }

    //
    $scope.ConsultarDocumentoCtrl = function () {
        ConsultarDocumento(txt_hgi_Documento);
    }

    //Consultar Documento
    ConsultarDocumento = function (Codigo) {
        // Limpiar campo documento
        LimpiarDocumento();

        txt_hgi_Documento = $('#txtDocumento').val();

        if (txt_hgi_Documento_Transaccion == undefined || txt_hgi_Documento_Transaccion == "") {
            DevExpress.ui.notify("Debe seleccionar la transaccion", 'error', 3000);
            return false;
        }
        if (txt_hgi_Documento == undefined || txt_hgi_Documento == "") {
            //DevExpress.ui.notify("Debe ingresar el numero del documento", 'error', 3000);
            return false;
        }

        SrvDocumentos.ObtenerPorDocumento(txt_hgi_Documento_Transaccion, txt_hgi_Documento).then(function (data) {

            //Se debe Validar si se va a colocar dentro del tecla enter del tercero
            txt_hgi_Documento_Tercero = data.StrTercero;
            txt_hgi_Documento_Tercero_RefCia = data.StrTerceroAux;
            txt_hgi_Documento_Dependencia = data.IntVinculado;
            txt_hgi_Documento_Vendedor = data.StrDVendedor;
            txt_hgi_Documento_Bodega = data.IntBodega;
            txt_hgi_Documento_Bodega_D = data.IntBodegaDes;
            txt_hgi_Documento_idSeguridad = data.IdSeguridad;
            $rootScope.ConsultarProductos();

            if (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                $rootScope.ConsultarLotes("");
            }

            if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                $rootScope.ConsultarTallas("", "");
            }

            if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                $rootScope.ConsultarColores("", "", "");
            }

            $rootScope.ConsultarFormaPagosDocPos();
            $rootScope.ConsultarBancosDocPos();

            if (data.facturae.IntEstado == 0) {
                $("#BtnDian").dxDropDownButton({
                    items: opciones_btndian2,
                });
            } else {
                $("#BtnDian").dxDropDownButton({
                    items: opciones_btndian,
                    visible: Muestra_BtnDian

                });
            }

            $("#BtnEliminarDocumento").dxButton({ visible: true });

            $("#BtnCuotasDocumento").dxButton({ visible: data.habilitar_btncuotas });
            $("#BtnImprimirDocumento").dxButton({ disabled: data.inactivar_btnimprimir });

            $("#txtDocumento").val(data.IntDocumento);
            try {
				if (!data.consecutivo_manual) {
                ConsultarDetalleProductos(data);
				}
            } catch (e) { }

            try {
                LlenarEncabezado_Documento(data);
            } catch (e) { }

            try {
                ValidaTopeUVT(data.IntSubtotal);
            } catch (e) { }

			if (!data.consecutivo_manual) {
            setTimeout(function () {
					console.log("Foco Grid")
                $('input[accesskey="codigo_producto"]:last').focus();
            }, 500);
			}
			else {
				$('#Documento_Tercero').dxLookup("instance").focus();
			}

		}).catch(function (error) {
			if (typeof error === "string" && error.toLowerCase().includes("consecutivo")) {
				$("#txtDocumento").val("");
				txt_hgi_Documento = "";
			}
        });
    }

    function llenarSoloTotales(data) {
        $("#txtDocumento_Observaciones").dxTextArea({ value: data.StrObservaciones });
        $("#txtDocumento_PorIntereses").dxNumberBox({ value: data.intPorIntereses });
        $("#txtDocumento_IntIntereses").dxNumberBox({ value: data.IntIntereses });
        $("#txtDocumento_Puntos").dxNumberBox({ value: data.IntPuntos });

        $("#txtDocumento_Totales_Manuales").dxRadioGroup({ value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, data.IntTotalesManual)].Codigo });

        $("#txtDocumento_RteFte").dxNumberBox({
            readOnly: true,
            value: data.IntRetFte,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align:right;",
            },
        });

        $("#txtDocumento_RetIva").dxNumberBox({
            readOnly: true,
            value: data.IntRetIva,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align:right;",
            },
        });

        $("#txtDocumento_AutReteF").dxNumberBox({
            readOnly: true,
            value: data.IntRetCree,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align:right;",
            },
        });

        $("#txtDocumento_RetIca").dxNumberBox(
            {
                readOnly: true,
                value: data.IntRetIca,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_Neto").dxNumberBox(
            {
                readOnly: true,
                value: data.IntNeto,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_Valor").dxNumberBox(
            {
                readOnly: true,
                value: data.IntValor,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txt_documento_totales_Descuento").dxNumberBox({
            readOnly: true,
            value: data.IntDDescuento,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align:right;",
            },
        });

        $("#txtDocumento_SubTotal").dxNumberBox({
            readOnly: true,
            value: data.IntSubtotal,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align:right;",
            },
        });

        $("#txtDocumento_Iva").dxNumberBox({
            readOnly: true,
            value: data.IntIva,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align:right;",
            },
        });

        $("#txtDocumento_ImpCon").dxNumberBox({
            readOnly: true,
            value: data.IntVrImpuesto1,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align:right;",
            },
        });

        $("#txtDocumento_Total").dxNumberBox({
            readOnly: true,
            value: data.IntTotal,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align:right;",
            },
        });

        ValidaTopeUVT(data.IntSubtotal);
    }

    //LLenar Encabezado = Cargar documento
    function LlenarEncabezado_Documento(data) {

        // Imprimir en lote: Inhabilitado temporalmente porque no se ha terminado la funcionalidad
        //// Anexos
        //// Validar si transacción maneja Anexos
        //if (data['IntTransaccion'] != '' && configuracion_transaccion_documento.transaccion_maneja_anexo == true) {
        //	// Habilitar pestaña Anexos
        //	$('#tabs_documento_Anexos').css("display", "block");
        //	//$('#tabs_documento_Anexos').attr('style', 'display: block;');

        //	// Desactivar tab Anexos
        //	$("#tabs_documento_Anexos").removeClass("active");
        //	$("#tabs_documento_content_Anexos").removeClass("active");

        //	// Cargar anexos
        //	if (data['IntDocumento'] != '') {
        //		ConsultarAnexos(data['IntTransaccion'], data['IntDocumento']);
        //	}
        //} else {
        //	// Deshabilitar pestaña Anexos
        //	$('#tabs_documento_Anexos').css("display", "none");

        //	//// Limpiar dataGrid Anexos
        //	//var gridAnexos = $('#gridAnexos').dxDataGrid('instance');
        //	//gridAnexos.option('dataSource', null);
        //	//gridAnexos.refresh();
        //}
        // Imprimir en lote: Inhabilitado temporalmente porque no se ha terminado la funcionalidad

        try {
            if (data.mensaje_contable != "" && data.mensaje_contable != undefined) {
                LoadSwalBasic('error', 'Proceso', data.mensaje_contable, 'btn btn-danger', 'Aceptar');
            }
        } catch (e) {
            //Se coloca esta validación ya que no siempre llega esta propiedad
        }

        $("#BtnImprimirDocumento").dxButton({ visible: data.Permiso.Imprimir });

        $("#BtnEliminarDocumento").dxButton({ visible: true });

        //// Validar estado opción Impresión en Lote para de-habilitar botón en consecuencia
        //$("#BtnImprimirDocumentoLote").dxButton({
        //	visible: configuracion_transaccion_documento.permite_impresion_lote
        //});

        url_compraelec = data.url_compraelec;
        url_pdf = data.facturae.StrRutaPDF;
        url_xml = data.facturae.StrRutaXML;
        //url_auditoria = data.facturae.StrUrlAuditoria;

        if (configuracion_transaccion_documento.tipo_documento != 0 && configuracion_transaccion_documento.tipo_documento != 6) {
            if (data.facturae.IntEstado == 0) {
                $("#BtnDian").dxDropDownButton({
                    text: "DIAN",
                    disabled: false,
                    items: opciones_btndian2,
                    visible: Muestra_BtnDian
                });
            } else {
                $("#BtnDian").dxDropDownButton({
                    text: "DIAN",
                    disabled: false,
                    items: opciones_btndian,
                    visible: Muestra_BtnDian
                });
            }
        }


        if (configuracion_transaccion_documento.punto_venta == true) {
            $("#BtnPago").dxButton({
                visible: true,
                disabled: !data.habilitar_documento
            });
        }

        if (configuracion_transaccion_documento.permite_ajuste == true) {
            $("#BtnAjuste").dxButton({
                visible: true,
                disabled: !data.habilitar_documento
            });
        }

        txt_hgi_Documento_idSeguridad = data.IdSeguridad;
        $('#Documento_Tercero').dxLookup({ value: data.StrTercero, disabled: true });

        $('#Documento_Dependencia').dxLookup({ value: data.IntVinculado, disabled: true });

        $("#txtDocumento_Referencia").dxNumberBox({ value: data.IntDocRef });
        if (configuracion_transaccion_documento.documento_referencia) {
            $("#txtDocumento_Referencia").dxNumberBox({ disabled: !data.habilitar_documento });
        }
        //mostrar_documento_referencia(!data.habilitar_documento);

        $("#txtDocumento_Fecha").dxDateBox({
            type: "date",
            displayFormat: "yyyy-MM-dd",
            value: new Date(data.DatFecha).toDateString(),
            disabled: !data.habilitar_documento
        });

        Set_Documento_transaccion_ref(data.IntTranAux);

        $("#txtDocumento_Fecha_Vence").dxDateBox({
            type: "date",
            displayFormat: "yyyy-MM-dd",
            value: data.DatVencimiento,
            disabled: !data.habilitar_documento
        });

        $("#txtDocumento_Plazo").dxNumberBox({ value: (data.StrPlazo == null) ? "0" : data.StrPlazo, disabled: !data.habilitar_documento });

        $("#txtDocumento_Descuento").dxNumberBox({ value: data.IntPorDescuento, disabled: !data.habilitar_documento });

        $("#lbl_documento_estado_Dian").text(data.facturae.descripcion_estado);

        if (data.StrMoneda != "") {
            Set_Documento_Moneda(data.StrMoneda);
        }

        if (data.IntConceptoNotasDian > 0) {
            Set_Documento_NotasDIAN(data.IntConceptoNotasDian);
            setTimeout(function () {
                Set_Documento_NotasDIAN(data.IntConceptoNotasDian);
            }, 1000);
        }

        $("#txtDocumento_Referencia1").dxTextBox({
            value: (data.StrReferencia1 == null || data.StrReferencia1 == "") ? "" : data.StrReferencia1,
        });

        $("#txtDocumento_Cartera").dxCheckBox({ value: data.IntCartera });

        if (data.StrFormaDePagoDian > 0) {
            Set_Documento_FormasPagoDIAN(data.StrFormaDePagoDian);
        }

        try {
            Set_Documento_CboDocumentoClase(data.StrClase);
        } catch (e) { }

        try {
            Set_Documento_Cpto_Doc_Adicional(data.StrConceptoDocAdicional);
        } catch (e) { }

        try {
            Set_Documento_Bodega(data.IntBodega);
        } catch (e) { }

        try {
            Set_Documento_Bodega_D(data.IntBodegaDes);
        } catch (e) { }

        try {
            Set_Documento_Sucursal(data.StrSucursal);
        } catch (e) { }

        try {
            Set_Documento_Ccosto(data.StrCCosto);
        } catch (e) { }

        try {
            Set_Documento_SubCcosto(data.StrSubCCosto);
        } catch (e) { }

        try {
            Set_Documento_Vendedor(data.StrDVendedor);
        } catch (e) { }

        $("#Documento_Cuotas").dxNumberBox({ value: data.IntCuotas });

        $("#Documento_IntervaloCuotas").dxLookup({ value: data.IntIntervaloCuotas });

        $("#Documento_Tercero_RefCia").dxLookup({ value: data.StrTerceroAux });

        $("#txtDocumento_Fecha1").dxDateBox({
            type: "date",
            displayFormat: "yyyy-MM-dd",
            value: (data.DatFecha1 == "1900-01-01T00:00:00") ? "" : data.DatFecha1,
            disabled: !data.habilitar_documento
        });

        $("#txtDocumento_Fecha2").dxDateBox({
            type: "date",
            displayFormat: "yyyy-MM-dd",
            value: (data.DatFecha2 == "1900-01-01T00:00:00") ? "" : data.DatFecha2,
            disabled: !data.habilitar_documento
        });

        $("#txtDocumento_Fecha3").dxDateBox({
            type: "date",
            displayFormat: "yyyy-MM-dd",
            value: (data.DatFecha3 == "1900-01-01T00:00:00") ? "" : data.DatFecha3,
            disabled: !data.habilitar_documento
        });

        $("#txtDocumento_Fecha4").dxDateBox({
            type: "date",
            displayFormat: "yyyy-MM-dd",
            value: (data.DatFecha4 == "1900-01-01T00:00:00") ? "" : data.DatFecha4,
            disabled: !data.habilitar_documento
        });

        //**********************Totales
        $("#txtDocumento_Observaciones").dxTextArea({ value: data.StrObservaciones });
        $("#txtDocumento_PorIntereses").dxNumberBox({ value: data.intPorIntereses });
        $("#txtDocumento_IntIntereses").dxNumberBox({ value: data.IntIntereses });
        $("#txtDocumento_Puntos").dxNumberBox({ value: data.IntPuntos });

        $("#txtDocumento_Totales_Manuales").dxRadioGroup({ value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, data.IntTotalesManual)].Codigo });

        $("#txtDocumento_RteFte").dxNumberBox(
            {
                readOnly: true,
                value: data.IntRetFte,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_RetIva").dxNumberBox(
            {
                readOnly: true,
                value: data.IntRetIva,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_AutReteF").dxNumberBox(
            {
                readOnly: true,
                value: data.IntRetCree,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_RetIca").dxNumberBox(
            {
                readOnly: true,
                value: data.IntRetIca,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_Neto").dxNumberBox(
            {
                readOnly: true,
                value: data.IntNeto,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_Valor").dxNumberBox(
            {
                readOnly: true,
                value: data.IntValor,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txt_documento_totales_Descuento").dxNumberBox(
            {
                readOnly: true,
                value: data.IntDDescuento,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_SubTotal").dxNumberBox(
            {
                readOnly: true,
                value: data.IntSubtotal,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_Iva").dxNumberBox(
            {
                readOnly: true,
                value: data.IntIva,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_ImpCon").dxNumberBox(
            {
                readOnly: true,
                value: data.IntVrImpuesto1,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_Total").dxNumberBox(
            {
                readOnly: true,
                value: data.IntTotal,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        //**********************Totales
        $("#BtnGuardarDocumento").dxButton({
            disabled: !data.habilitar_documento
        });

        $("#BtnEliminarDocumento").dxButton({
            disabled: !data.habilitar_documento
        });

        $("#BtnCuotasDocumento").dxButton({
            visible: data.habilitar_btncuotas
        });

        $("#BtnCuotasDocumento_volver").dxButton({
            visible: false
        });

        $("#BtnImprimirDocumento").dxButton({ disabled: data.inactivar_btnimprimir });

        $("#gridDocumentos").show();
        $("#gridDocumentoCuotas").hide();

        if (configuracion_transaccion_documento.tipo_documento > 0) {
            $("#BtnDian").dxButton({
                disabled: !data.habilitar_btndian
            });
        }

        // Para que cargue el valor del campo al cargar el documento
        // Clase
        configuracion_transaccion_documento.StrClase = data.StrClase;
        // Cartera
        configuracion_transaccion_documento.IntCartera = data.IntCartera;
        // Observaciones
        configuracion_transaccion_documento.observaciones = data.StrObservaciones;
        // Transacción auxiliar
        configuracion_transaccion_documento.IntTranAux = data.IntTranAux;
        // Forma de pago
        configuracion_transaccion_documento.StrFormaDePagoDian = data.StrFormaDePagoDian;
        // Concepto documento adicional
        configuracion_transaccion_documento.StrConceptoDocAdicional = data.StrConceptoDocAdicional;

        // Configura campos encabezado según configuración de la transacción
        ConfiguraDocumentoTransaccion(configuracion_transaccion_documento);

        //Bloquear todos los combo tabla si el documento esta deshabilitado
        if (!data.habilitar_documento) {
            // Bloquear campos pestaña General
            $('#Documento_Tercero').dxLookup({ disabled: true });
            $('#Documento_Tercero_RefCia').dxLookup({ disabled: true });
            $('#Documento_Dependencia').dxLookup({ disabled: true });
            $("#Documento_Vendedor").dxLookup({ disabled: true });
            $("#Documento_Bodega").dxLookup({ disabled: true });
            $("#Documento_Bodega_D").dxLookup({ disabled: true });
            $("#txtDocumento_Cartera").dxCheckBox({ disabled: true, tabIndex: -1 });
            $("#Documento_Pedido").dxLookup({ disabled: true });
            $("#Documento_transaccion_ref").dxLookup({ disabled: true });
            $("#txtDocumento_Referencia").dxNumberBox({ disabled: true });
            $("#Documento_CboDocumentoClase").dxLookup({ disabled: true });
            $("#txtDocumento_Fecha").dxDateBox({ disabled: true });
            $("#txtDocumento_Fecha_Vence").dxDateBox({ disabled: true });
            $("#txtDocumento_Plazo").dxNumberBox({ disabled: true });
            $("#txtDocumento_Descuento").dxNumberBox({ disabled: true });
            $("#Documento_FormasPagoDIAN").dxLookup({ disabled: true });

            // Bloquear campos pestaña Ubicación
            $("#Documento_Sucursal").dxLookup({ disabled: true });
            $("#Documento_Ccosto").dxLookup({ disabled: true });
            $("#Documento_SubCcosto").dxLookup({ disabled: true });
            $("#Documento_NotasDIAN").dxLookup({ disabled: true });
            $("#Documento_Cuotas").dxNumberBox({ disabled: true });
            $("#Documento_IntervaloCuotas").dxLookup({ disabled: true });
            $("#txtDocumento_Referencia1").dxTextBox({ disabled: true });
            $("#Documento_Moneda").dxLookup({ disabled: true });
            $("#Documento_Cpto_Doc_Adicional").dxLookup({ disabled: true });
            $("#txtDocumento_Fecha1").dxDateBox({ disabled: true });
            $("#txtDocumento_Fecha2").dxDateBox({ disabled: true });
            $("#txtDocumento_Fecha3").dxDateBox({ disabled: true });
            $("#txtDocumento_Fecha4").dxDateBox({ disabled: true });

            setTimeout(function (e) {
                // Bloquear campos pestaña General
                $('#Documento_Tercero').dxLookup({ disabled: true });
                $('#Documento_Tercero_RefCia').dxLookup({ disabled: true });
                $('#Documento_Dependencia').dxLookup({ disabled: true });
                $("#Documento_Vendedor").dxLookup({ disabled: true });
                $("#Documento_Bodega").dxLookup({ disabled: true });
                $("#Documento_Bodega_D").dxLookup({ disabled: true });
                $("#txtDocumento_Cartera").dxCheckBox({ disabled: true, tabIndex: -1 });
                $("#Documento_Pedido").dxLookup({ disabled: true });
                $("#Documento_transaccion_ref").dxLookup({ disabled: true });
                $("#txtDocumento_Referencia").dxNumberBox({ disabled: true });
                $("#Documento_CboDocumentoClase").dxLookup({ disabled: true });
                $("#txtDocumento_Fecha").dxDateBox({ disabled: true });
                $("#txtDocumento_Fecha_Vence").dxDateBox({ disabled: true });
                $("#txtDocumento_Plazo").dxNumberBox({ disabled: true });
                $("#txtDocumento_Descuento").dxNumberBox({ disabled: true });
                $("#Documento_FormasPagoDIAN").dxLookup({ disabled: true });

                // Bloquear campos pestaña Ubicación
                $("#Documento_Sucursal").dxLookup({ disabled: true });
                $("#Documento_Ccosto").dxLookup({ disabled: true });
                $("#Documento_SubCcosto").dxLookup({ disabled: true });
                $("#Documento_NotasDIAN").dxLookup({ disabled: true });
                $("#Documento_Cuotas").dxNumberBox({ disabled: true });
                $("#Documento_IntervaloCuotas").dxLookup({ disabled: true });
                $("#txtDocumento_Referencia1").dxTextBox({ disabled: true });
                $("#Documento_Moneda").dxLookup({ disabled: true });
                $("#Documento_Cpto_Doc_Adicional").dxLookup({ disabled: true });
                $("#txtDocumento_Fecha1").dxDateBox({ disabled: true });
                $("#txtDocumento_Fecha2").dxDateBox({ disabled: true });
                $("#txtDocumento_Fecha3").dxDateBox({ disabled: true });
                $("#txtDocumento_Fecha4").dxDateBox({ disabled: true });
            }, 1000);
        } else {
            // Desbloquear campos pestaña General
            $("#Documento_Vendedor").dxLookup({ disabled: false });
            $("#Documento_Bodega").dxLookup({ disabled: false });
            $("#Documento_Bodega_D").dxLookup({ disabled: false });
            $("#Documento_Pedido").dxLookup({ disabled: false });
            $("#Documento_transaccion_ref").dxLookup({ disabled: false });
            $("#txtDocumento_Referencia").dxNumberBox({ disabled: false });
            $("#Documento_CboDocumentoClase").dxLookup({ disabled: false });
            $("#txtDocumento_Fecha").dxDateBox({ disabled: false });
            $("#txtDocumento_Fecha_Vence").dxDateBox({ disabled: false });
            $("#txtDocumento_Plazo").dxNumberBox({ disabled: false });
            $("#txtDocumento_Descuento").dxNumberBox({ disabled: false });
            $("#Documento_FormasPagoDIAN").dxLookup({ disabled: false });

            // Desbloquear campos pestaña Ubicación
            $("#Documento_Sucursal").dxLookup({ disabled: false });
            $("#Documento_Ccosto").dxLookup({ disabled: false });
            $("#Documento_SubCcosto").dxLookup({ disabled: false });
            $("#Documento_NotasDIAN").dxLookup({ disabled: false });
            $("#txtDocumento_Referencia1").dxTextBox({ disabled: false });
            $("#Documento_Moneda").dxLookup({ disabled: false });
            $("#Documento_Cpto_Doc_Adicional").dxLookup({ disabled: false });
            $("#txtDocumento_Fecha1").dxDateBox({ disabled: false });
            $("#txtDocumento_Fecha2").dxDateBox({ disabled: false });
            $("#txtDocumento_Fecha3").dxDateBox({ disabled: false });
            $("#txtDocumento_Fecha4").dxDateBox({ disabled: false });

            //Se deben validar si realmente se deben habilitar estos campos según la configuración de la transacción                        
            if (configuracion_transaccion_documento.codigo_transaccion_aux) {
                Desbloquear_Documento_transaccion_ref();
            }

            if (configuracion_transaccion_documento.notas_dian) {
                Desbloquear_Documento_NotasDIAN();
            }

            if (configuracion_transaccion_documento.concepto_adicional) {
                Desbloquear_Documento_Cpto_Doc_Adicional();
            }

            if (configuracion_transaccion_documento.encabezado_maneja_Vendedor) {
                Desbloquear_Documento_Vendedor();
            }

            if (configuracion_transaccion_documento.encabezado_maneja_bodega) {
                if (data.detalles.length != 0) {
                    if (configuracion_transaccion_documento.control_existencias === 2 && (configuracion_transaccion_documento.tipo_movimiento === 20 || configuracion_transaccion_documento.tipo_movimiento === 4)) {
                        $("#Documento_Bodega").dxLookup({ disabled: true });
                    } else {
                        Desbloquear_Documento_Bodega();
                    }
                } else {
                    Desbloquear_Documento_Bodega();
                }
            }

            if (configuracion_transaccion_documento.encabezado_maneja_bodega_d) {
                Desbloquear_Documento_Bodega_D();
            }

            if (configuracion_transaccion_documento.encabezado_maneja_pedido) {
                Desbloquear_Documento_Pedido();
            }

            if (configuracion_transaccion_documento.formas_pago) {
                setTimeout(function (e) { Desbloquear_Documento_FormasPagoDIAN(); }, 1000);
            }

            if (configuracion_transaccion_documento.transaccion_maneja_puntos != 0) {
                if (configuracion_transaccion_documento.transaccion_maneja_puntos == 1 || configuracion_transaccion_documento.transaccion_maneja_puntos == 2) {
                    $("#txtDocumento_Puntos").dxNumberBox({ visible: true, disabled: true });
                } else {
                    $("#txtDocumento_Puntos").dxNumberBox({ visible: true, disabled: false });
                }
            } else {
                $("#txtDocumento_Puntos").dxNumberBox({ visible: false });
            }

        }

        // Mostrar botón Descargar pedido
        try {
            if (configuracion_transaccion_documento.encabezado_maneja_pedido) {
                if (data.IntPedido != "") {

                    txt_hgi_Documento_Pedido = data.IntPedido.toString();

                    setTimeout(function () {
                        Set_Documento_Pedido(data.IntPedido);
                    }, 500);

                    setTimeout(function () {
                        Set_Documento_Pedido(data.IntPedido);
                    }, 1000);

                    setTimeout(function () {
                        Set_Documento_Pedido(data.IntPedido);
                    }, 1500);

                    setTimeout(function () {
                        Set_Documento_Pedido(data.IntPedido);
                    }, 2000);
                }
            }
        } catch (e) { }

    }

    //Cargar Detalle del Pedido
    $rootScope.CargarPedido = function () {
        var transaccion_pedido = configuracion_transaccion_documento.encabezado_pedido_transaccion;
        var txt_hgi_Documento = $('#txtDocumento').val();
        SrvDocumentos.CargarPedido(transaccion_pedido, txt_hgi_Documento_Pedido, txt_hgi_Documento_Bodega, "119", txt_hgi_Documento_Transaccion, txt_hgi_Documento, txt_hgi_Documento_Tercero).then(function (data) {
            //Guardamos el documento para recalcularlo
            GuardarEncabezado();
        });
    }

    //Cargar Encabezado del Pedido
    $rootScope.CargarEncabezadoPedido = function () {
        var transaccion_pedido = txt_hgi_Documento_Transaccion_Pedido;
        var documento_pedido = $('#Documento_Inicial_Pedido').dxNumberBox("instance").option().value;
        var txt_hgi_Documento = $('#txtDocumento').val();
        if (txt_hgi_Documento == undefined || txt_hgi_Documento == "") {
            txt_hgi_Documento = 0;
        }
        SrvDocumentos.CargarEncabezadoPedido(transaccion_pedido, documento_pedido, txt_hgi_Documento_Bodega, "119", txt_hgi_Documento_Transaccion, txt_hgi_Documento, "0").then(function (data) {
            try {
                if (data.mensaje_contable != "" && data.mensaje_contable != undefined) {
                    LoadSwalBasic('error', 'Proceso', data.mensaje_contable, 'btn btn-danger', 'Aceptar');
                } else {
                    DevExpress.ui.notify("Pedido cargado con exito", 'success', 3000);
                }
            } catch (e) {
                //Se coloca esta validación ya que no siempre llega esta propiedad
            }

            $("#txtDocumento").val(data.IntDocumento);
            txt_hgi_Documento = data.IntDocumento;
            ConsultarDocumento(data.IntDocumento);
            //GuardarEncabezado();
        });
    }

    //Cargar Encabezado del Pedido
    $rootScope.CargarDocumentoF8 = function () {
        var documento_carga = $('#Documento_Carga').dxNumberBox("instance").option().value;
        var transaccion_carga = $('#Documento_Transaccion_Carga').dxLookup("instance").option().value;
        SrvDocumentos.CargarDocumentoF8(txt_hgi_Documento_Transaccion, txt_hgi_Documento + 1, transaccion_carga, documento_carga).then(function (data) {
            try {
                if (data.mensaje_contable != "" && data.mensaje_contable != undefined) {
                    LoadSwalBasic('error', 'Proceso', data.mensaje_contable, 'btn btn-danger', 'Aceptar');
                } else {
                    DevExpress.ui.notify("Documento cargado con exito", 'success', 3000);
                }
            } catch (e) {
                //Se coloca esta validación ya que no siempre llega esta propiedad
            }

            $("#txtDocumento").val(data.IntDocumento);
            txt_hgi_Documento = data.IntDocumento;
            ConsultarDocumento(data.IntDocumento);
            //GuardarEncabezado();
        });
    }

    // Consultar anexos
    function ConsultarAnexos(idTransaccion, numeroDocumento) {
        function logEvent(eventName) {
            //const logList = $('#events ul');
            //const newItem = $('<li>', { text: eventName });


            //logList.prepend(newItem);
        }

        var gridAnexos = $('#gridAnexos').dxDataGrid({
            key: 'IdSeguridad',
            disabled: false,
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + 'Api/DocumentosAnexos/Consultar?transaccion=' + idTransaccion + '&documento=' + numeroDocumento + '',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/DocumentosAnexos/Insertar',
                //uploadUrl: sessionStorage.getItem("RutaServicios") + "/api/DocumentosAnexos/SubirAnexo?transaccion=" + idTransaccion + "&documento=" + numeroDocumento + "&descripcion=" + 1,
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/DocumentosAnexos/Actualizar',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/DocumentosAnexos/Eliminar',
                onBeforeSend(method, ajaxOptions) {
                    ajaxOptions.headers = { 'Authorization': 'Bearer ' + sessionStorage.getItem("Token") }
                },
                //onLoadError: function (error) {
                //    // A function that is executed when data loading fails.
                //    console.log(error.message);
                //},
                //onLoadingChanged: function (isLoading) {
                //    // A function that is executed when the data loading status changes.
                //    console.log(isLoading);
                //},
                //postProcess: function (data) {
                //    // Your code goes here
                //    console.log(data);
                //},
                //onChanged: function () {
                //    // A function that is executed after data is loaded.
                //    console.log("Cargado");
                //},
            }),
            //dataSource: datos,
            //height: 725,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            //focusedRowEnabled: true,
            noDataText: "No se encontraron archivos anexos a la transacción.",
            onDataErrorOccurred: function (e) {
                // A function that is executed after data is loaded.
                console.log(e);
            },
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 10
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [10, 15, 20],
                showInfo: true
            },
            editing: {
                refreshMode: 'reshape',
                mode: 'popup',
                //mode: 'row',
                allowAdding: true,
                allowUpdating: true,
                allowDeleting: true,
                popup: {
                    title: 'Detalles del archivo anexo',
                    showTitle: true,
                    width: 750,
                    height: 300,
                },
                useIcons: true,
                texts: {
                    addRow: "Agregar anexo",
                    cancelAllChanges: "Descartar",
                    cancelRowChanges: "Cancelar",
                    confirmDeleteTitle: 'ADVERTENCIA',
                    confirmDeleteMessage: "Está a punto de eliminar este anexo y esta acción no se puede deshacer. <br></br>¿Está seguro de eliminarlo?",
                    deleteRow: "Eliminar anexo",
                    editRow: "Editar anexo",
                    //saveAllChanges: "Guardar cambios",
                    //saveRowChanges: "Guardar",
                    //undeleteRow: "Recuperar",
                    validationCancelChanges: "Cancelar cambios"
                },
                form: {
                    labelLocation: 'top',
                    elementAttr: {
                        id: "formAnexosId",
                        //class: "class-name"
                    },
                    items: [{
                        itemType: 'group',
                        colCount: 2,
                        colSpan: 2,
                        items: [
                            {
                                dataField: 'IdSeguridad',
                                caption: 'ID de seguridad',
                                dataType: 'string',
                                visible: false,
                            },
                            {
                                dataField: 'IntTransaccion',
                                caption: 'Transacción',
                                visible: true,
                                disable: true,
                                placeholder: 'ID de la transacción',
                                dataType: 'number',
                                validationRules: [{ type: 'required' }],
                            },
                            {
                                dataField: 'IntDocumento',
                                caption: 'Documento',
                                visible: true,
                                disable: true,
                                placeholder: 'ID del documento',
                                dataType: 'number',
                                validationRules: [{ type: 'required' }],
                            },
                            {
                                dataField: 'StrDescripcion',
                                caption: 'Descripción',
                                validationRules: [{ type: 'required' }],
                            },
                            {
                                dataField: 'StrArchivo',
                                editorType: 'dxFileUploader',
                                disable: true,
                                validationRules: [{ type: 'required' }],
                                //editorOptions: {
                                //    selectButtonText: 'Seleccionar archivo',
                                //    labelText: 'o arrástrelo aquí',
                                //    multiple: false,
                                //    //accept: '*',
                                //    allowedFileExtensions: ['.docx', '.jpg', '.png', '.jpeg', '.pdf'], // Specifies the allowed upload file extensions.
                                //    value: [],
                                //    maxFileSize: 2000000,
                                //    uploadMode: 'instantly',
                                //    //uploadMode: 'useForm',
                                //    //uploadUrl: sessionStorage.getItem("RutaServicios") + "/api/DocumentosAnexos/SubirAnexo?transaccion=" + idTransaccion + "&documento=" + numeroDocumento + "&descripcion=" + StrDescripcion,
                                //    uploadUrl: sessionStorage.getItem("RutaServicios") + "/api/DocumentosAnexos/SubirAnexo?transaccion=" + idTransaccion + "&documento=" + numeroDocumento + "&descripcion=" + 1,
                                //    uploadedMessage: "Archivo cargado",
                                //    uploadHeaders: { 'Authorization': 'Bearer ' + sessionStorage.getItem("Token") },
                                //    onUploaded(e) {

                                //        ConsultarAnexos();
                                //        console.log(e);

                                //        //const files = e.value;
                                //        //if (files.length > 0) {
                                //        //    //$('#selected-files .selected-item').remove();
                                //        //    $.each(files, (i, file) => {
                                //        //        const $selectedItem = $('<div />').addClass('selected-item');
                                //        //        $selectedItem.append(
                                //        //          $('<span />').html(`Name: ${file.name}<br/>`),
                                //        //          $('<span />').html(`Size ${file.size} bytes<br/>`),
                                //        //          $('<span />').html(`Type ${file.type}<br/>`),
                                //        //          $('<span />').html(`Last Modified Date: ${file.lastModifiedDate}`),
                                //        //        );
                                //        //        $selectedItem.appendTo($('#selected-files'));
                                //        //    });
                                //        //    $('#selected-files').show();
                                //        //} else { $('#selected-files').hide(); }
                                //    },
                                //},
                            },
                            {
                                dataField: 'StrNombreArchivo',
                                caption: 'Nombre archivo',
                                visible: true,
                                //disable: true,
                                placeholder: 'Nombre del archivo anexo',
                                dataType: 'string',
                                validationRules: [{ type: 'required' }],
                            },
                            {
                                dataField: 'StrTipoArchivo',
                                caption: 'Tipo archivo',
                                visible: true,
                                disable: true,
                                placeholder: 'Tipo de archivo anexo',
                                dataType: 'string',
                                validationRules: [{ type: 'required' }],
                            },
                        ],
                    }],
                },
            },
            columns: [
                {
                    dataField: 'IdSeguridad',
                    caption: 'ID de seguridad',
                    dataType: 'string',
                    visible: false,
                },
                {
                    caption: 'ID',
                    dataType: 'number',
                    width: 40,
                    alignment: 'center',
                    //width: "3%",
                    visible: true,
                    //allowFiltering: false,
                    //allowSorting: false,
                    cellTemplate: function (container, options) {
                        idAnexo = (options.row.rowIndex + 1);
                        //console.log(options.row.rowIndex);
                        $('<div style=\"width: "100%"\">')
                            .append($('<label class="ng-pristine ng-untouched ng-valid ng-empty"  style=\"width: 100%;" >' + idAnexo + '</label>'))
                            .appendTo(container);
                    },
                },
                {
                    dataField: 'IntTransaccion',
                    caption: 'Transacción',
                    visible: false,
                    editCellTemplate: function (rowData, cellInfo) {
                        return $("<div id='IntTransaccion'>").dxTextBox({
                            readOnly: true,
                            visible: true,
                            value: idTransaccion,
                            //disable: true,
                            onContentReady: function (e) {
                                cellInfo.setValue(txt_hgi_Documento_Transaccion);
                            },
                        });
                    }
                },
                {
                    dataField: 'IntDocumento',
                    caption: 'Documento',
                    visible: false,
                    editCellTemplate: function (rowData, cellInfo) {
                        return $("<div id='IntDocumento'>").dxNumberBox({
                            readOnly: true,
                            visible: true,
                            value: numeroDocumento,
                            //disable: true,
                            onContentReady: function (e) {
                                cellInfo.setValue(txt_hgi_Documento);
                            },
                        });
                    }
                },
                {
                    dataField: 'StrDescripcion',
                    caption: 'Descripción',
                    editCellTemplate: function (rowData, cellInfo) {
                        return $("<div id='StrDescripcion'>").dxTextBox({
                            //disabled: cellInfo.item.disabled,
                            value: cellInfo.value,
                            placeholder: 'Ingresar descripción del archivo anexo',
                            onValueChanged: function (e) {
                                cellInfo.setValue(e.value);
                            },
                            onKeyUp: function (e) {
                                // Validar si el campo Descripción está lleno
                                if ($("#StrDescripcion_input").val() != '' && $("#StrDescripcion_input").val() != undefined) {
                                    //console.log('Activar', $("#StrDescripcion_input").val());

                                    // Habilitar botón para cargar anexos
                                    $('#StrArchivo').dxFileUploader({
                                        disabled: false,
                                        validationRules: [{ type: 'required' }],
                                    });

                                } else {
                                    //console.log('Desactivar', $("#StrDescripcion_input").val());

                                    // Deshabilitar botón para cargar anexos
                                    $('#StrArchivo').dxFileUploader({
                                        disabled: true,
                                    });
                                }
                            },
                            inputAttr: {
                                id: 'StrDescripcion_input',
                            },
                        });
                    }
                },
                {
                    dataField: 'StrArchivo',
                    caption: 'Anexo',
                    //dataType: 'string',
                    cellTemplate(container, options) {
                        $('<div><a href="' + options.value + '" target="_blank" title="Haz clic para ver el archivo">' + options.data.nombre_archivo + '</a>')
                            //.append($('<a>', { href: options.value }))
                            .appendTo(container);
                    },
                    editCellTemplate: function (rowData, cellInfo) {
                        //console.log(cellInfo);
                        //console.log(cellInfo.row.data.nombre_archivo);
                        return $("<div id='StrArchivo'>").dxFileUploader({
                            //caption: '',
                            //OnUploadStarted("onUploadStarted")
                            //.OnUploadError("onUploadError")
                            //.OnProgress("onUploadProgress")

                            multiple: false,
                            accept: "[pdf]",
                            //accept: 'image/*',
                            accessKey: "StrArchivoAnexo",
                            allowedFileExtensions: ['.doc', '.jpg', '.png', '.jpeg', '.pdf'], // Specifies the allowed upload file extensions.
                            //allowedFileExtensions: ['.pdf'], // Specifies the allowed upload file extensions.
                            uploadMode: "form",
                            //uploadMode: 'instantly',
                            //uploadMode: 'useForm',
                            maxFileSize: 2000000,
                            selectButtonText: 'Seleccionar archivo',
                            labelText: 'o arrástrelo aquí',
                            //value: cellInfo.value,                                                      
                            //disabled: cellInfo.item.disabled,
                            disabled: true,
                            uploadedMessage: "Archivo cargado exitosamente.",
                            invalidFileExtensionMessage: "Tipo de archivo no permitido.",
                            invalidMaxFileSizeMessage: "El archivo supera el máximo peso permitido.",
                            validationRules: [{ type: 'required' }],
                            onValueChanged: function (e) {
                                var files = e.value;
                                //console.log(files);

                                var reader = new FileReader();
                                //console.log(reader);

                                reader.onloadend = function () {
                                    cellInfo.setValue(reader.result);
                                }

                                // Validar si cargaron archivo
                                if (files.length != 0) {
                                    //console.log("Nombre: " + files[0].name);

                                    // Asignar nombre archivo al campo
                                    $('#StrNombreArchivo').dxTextBox({
                                        value: files[0].name,
                                    });

                                    //console.log("Tipo: " + files[0].type);
                                    // Asignar tipo archivo al campo
                                    $('#StrTipoArchivo').dxTextBox({
                                        value: files[0].type,
                                    });

                                    //console.log("Peso: " + files[0].size);

                                    reader.readAsDataURL(files[0]);
                                } else {
                                    // Mostrar mensaje
                                    //console.log("Cargue un archivo anexo.");

                                    // Limpiar campo Nombre archivo
                                    $('#StrNombreArchivo').dxTextBox({
                                        value: '',
                                    });

                                    // Limpiar campo Tipo archivo
                                    $('#StrTipoArchivo').dxTextBox({
                                        value: '',
                                    });

                                    // 
                                }
                            },
                            onKeyUp: function (e) {
                                if ($("#StrArchivo_input").val() != '' && $("#StrArchivo_input").val() != undefined) {
                                    $('#StrArchivo').dxTextBox({
                                        disabled: false,
                                    });
                                }
                                //else {
                                //	//console.log('Desactivar', $("#StrArchivo_input").val());
                                //}
                            },
                            inputAttr: {
                                id: 'StrArchivo_input',
                            },
                            //onUploadStarted,
                        });
                    }
                },
                {
                    dataField: 'StrNombreArchivo',
                    caption: 'Nombre archivo',
                    visible: false,
                    editCellTemplate: function (rowData, cellInfo) {
                        return $("<div id='StrNombreArchivo'>").dxTextBox({
                            readOnly: true,
                            visible: true,
                            //value: idTransaccion,
                            //disable: true,
                            onValueChanged: function (e) {
                                cellInfo.setValue($('#StrNombreArchivo').dxTextBox('instance').option('value'));
                            },
                            //onContentReady: function (e) {
                            //    console.log("onContentReady...");
                            //    //cellInfo.setValue( $('#StrNombreArchivo').dxTextBox('instance').option('value') );
                            //},
                        });
                    }
                },
                {
                    dataField: 'StrTipoArchivo',
                    caption: 'Tipo archivo',
                    visible: false,
                    editCellTemplate: function (rowData, cellInfo) {
                        return $("<div id='StrTipoArchivo'>").dxTextBox({
                            readOnly: true,
                            visible: true,
                            //value: idTransaccion,
                            //disable: true,
                            onValueChanged: function (e) {
                                cellInfo.setValue($('#StrTipoArchivo').dxTextBox('instance').option('value'));
                            },
                        });
                    }
                },
            ],
            //onEditingStart() {
            //    logEvent('EditingStart');
            //},
            //onInitNewRow() {
            //    logEvent('InitNewRow');

            //    //LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdBarrio + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarBarrio, options.data.StrIdBarrio);
            //},
            //onRowInserting() {
            //    logEvent('RowInserting');
            //},
            onRowInserted() {
                //logEvent('RowInserted');

                // Mostrar aviso			    
                DevExpress.ui.notify("Anexo agregado correctamente.", 'success', 3000);
            },
            //onRowUpdating() {
            //    logEvent('RowUpdating');
            //},
            onRowUpdated() {
                //logEvent('RowUpdated');

                // Mostrar aviso			    
                DevExpress.ui.notify("Anexo actualizado correctamente.", 'success', 3000);
            },
            //onRowRemoving() {
            //    logEvent('RowRemoving');
            //},
            onRowRemoved() {
                //logEvent('RowRemoved');

                //DevExpress.ui.notify("Documento invalido", 'error', 6000);

                // Mostrar aviso			    
                DevExpress.ui.notify("Anexo eliminado correctamente.", 'success', 3000);
            },
            //onSaving() {
            //    logEvent('Saving');
            //},
            onSaved() {
                //logEvent('Saved');

                //ConsultarAnexos(idTransaccion, numeroDocumento);
                //console.log('Saved');
                //gridAnexos.refresh();
                $("#gridAnexos").dxDataGrid("instance").refresh();
                //console.log('DataGrid refresh');
            },
            //onEditCanceling() {
            //    logEvent('EditCanceling');
            //},
            //onEditCanceled() {
            //    logEvent('EditCanceled');
            //},
            showBorders: true,
        });

        //// Cargar contenido HTML formulario anexos
        //function onUploadStarted() {
        //    getPanelAnexo().innerHTML = '<div>AddContentAnexos</div>';
        //}

        //function addChunkInfo(segmentSize, loaded, total) {
        //    const result = document.createElement('DIV');

        //    result.appendChild(createSpan('Chunk size:'));
        //    result.appendChild(createSpan(getValueInKb(segmentSize), 'segment-size'));
        //    result.appendChild(createSpan(', Uploaded:'));
        //    result.appendChild(createSpan(getValueInKb(loaded), 'loaded-size'));
        //    result.appendChild(createSpan('/'));
        //    result.appendChild(createSpan(getValueInKb(total), 'total-size'));

        //    return result;
        //}
        //function getValueInKb(value) {
        //    return `${(value / 1024).toFixed(0)}kb`;
        //}
        //function createSpan(text, className) {
        //    const result = document.createElement('SPAN');
        //    if (className) { result.className = `${className} dx-theme-accent-as-text-color`; }
        //    result.innerText = text;
        //    return result;
        //}

        //function getPanelAnexo() {
        //    return document.querySelector('#formAnexosId .dx-fileuploader-content .dx-fileuploader-files-container');
        //}
    }

    //Limpia el formulario 
    LimpiarDocumento = function () {

        LimpiarDocumentoCuotas();

        $("#gridDocumentos").show();
        $("#gridDocumentoCuotas").hide();

        // Mostrar pestaña Ubicación
        $("#tabs_documento_Ubicacion").show();

        // Cambiar a la pestaña General
        ActivarTabGeneral();

        // Ocultar botones
        $("#BtnGuardarDocumento").dxButton({ disabled: false });
        //$("#BtnImprimirDocumentoLote").dxButton({ visible: false }); // Imprimir en lote: Inhabilitado temporalmente porque no se ha terminado la funcionalidad
        $("#BtnImprimirDocumento").dxButton({ visible: false });
        $("#BtnEliminarDocumento").dxButton({ visible: false });
        $("#BtnCuotasDocumento").dxButton({ visible: false });
        $("#BtnCuotasDocumento_volver").dxButton({ visible: false });

        $("#BtnDian").dxDropDownButton({ visible: false });
        $("#BtnPago").dxButton({ visible: false });
        $("#BtnAjuste").dxButton({ visible: false });

        $("#Documento_Descargar_Pedido").dxButton({
            icon: "download",
            type: "success",
            visible: false,
            onClick: function (e) {
                LoadSwalConfirm('warning', 'Cargar Pedido', '¿Desea cargar el pedido ' + txt_hgi_Documento_Pedido + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarPedido);
            }
        });

        /**
         * Resetear valores campos formulario
         */
        txt_hgi_Documento_idSeguridad = "";
        $("#lbldocumento_existencia").text("");
        $("#lbldocumento_disponible").text("");


        // Resetar valores variables
        txt_hgi_Documento_fecha = new Date().toDateString();
        txt_hgi_Documento_fecha_vence = new Date().toDateString();
        txt_hgi_Documento_fecha1 = new Date().toDateString();
        txt_hgi_Documento_fecha2 = new Date().toDateString();
        txt_hgi_Documento_fecha3 = new Date().toDateString();
        txt_hgi_Documento_fecha4 = new Date().toDateString();

        // Pestaña General
        Set_Documento_Tercero(configuracion_transaccion_documento.defecto_tercero);
        $("#Documento_Tercero_RefCia").dxLookup({ value: configuracion_transaccion_documento.defecto_terceroAux });
        $('#Documento_Dependencia').dxLookup({ value: "" });
        Set_Documento_Vendedor("0");
        Set_Documento_Bodega(configuracion_transaccion_documento.defecto_bodega);
        Set_Documento_Bodega_D(configuracion_transaccion_documento.defecto_bodega_d);
        Set_Documento_CboDocumentoClase(configuracion_transaccion_documento.defecto_Clase);
        $("#txtDocumento_Cartera").dxCheckBox({ value: 0 });
        Set_Documento_Pedido("");
        $("#txtDocumento_Referencia").dxNumberBox({ value: 0 });
        txt_hgi_DocRef = "0";
        Set_Documento_FormasPagoDIAN(configuracion_transaccion_documento.defecto_forma_de_pago);
        Set_Documento_transaccion_ref(configuracion_transaccion_documento.defecto_transaccion);
        $("#txtDocumento_Fecha").dxDateBox({ value: new Date().toDateString() });
        $("#txtDocumento_Fecha_Vence").dxDateBox({ value: new Date().toDateString() });
        $("#txtDocumento_Plazo").dxNumberBox({ value: "0" });
        $("#txtDocumento_Descuento").dxNumberBox({ value: 0 });

        //Pestaña Ubicación
        Set_Documento_Sucursal(configuracion_transaccion_documento.defecto_sucursales);
        Set_Documento_Ccosto(configuracion_transaccion_documento.defecto_centro_costo);
        Set_Documento_SubCcosto(configuracion_transaccion_documento.defecto_sub_centro_costo);
        Set_Documento_NotasDIAN("");
        $("#Documento_Cuotas").dxNumberBox({ value: 0 });
        $("#Documento_IntervaloCuotas").dxLookup({ value: configuracion_transaccion_documento.encabezado_cartera_intervalocuotas });
        $("#txtDocumento_Referencia1").dxTextBox({ value: "" });
        Set_Documento_Moneda("0");
        Set_Documento_Cpto_Doc_Adicional(configuracion_transaccion_documento.defecto_concepto_doc_adicional);
        $("#txtDocumento_Fecha1").dxDateBox({ value: txt_hgi_Documento_fecha1 });
        $("#txtDocumento_Fecha2").dxDateBox({ value: txt_hgi_Documento_fecha2 });
        $("#txtDocumento_Fecha3").dxDateBox({ value: txt_hgi_Documento_fecha3 });
        $("#txtDocumento_Fecha4").dxDateBox({ value: txt_hgi_Documento_fecha4 });

        /**
         * Desbloquear campos para su edición
         */
        // Pestaña General
        Desbloquear_Documento_Tercero();
        Desbloquear_Documento_Dependencia();
        Desbloquear_Documento_Vendedor();
        Desbloquear_Documento_Bodega();
        Desbloquear_Documento_Bodega_D();
        Desbloquear_Documento_CboDocumentoClase();
        mostrar_documento_cartera(false);
        Desbloquear_Documento_Pedido();
        mostrar_documento_referencia(false);
        Desbloquear_Documento_FormasPagoDIAN();
        Desbloquear_Documento_transaccion_ref();
        mostrar_documento_fecha(false);
        mostrar_documento_fecha_vence(false);
        mostrar_documento_plazo(false);
        mostrar_documento_descuento(false);
        // Pestaña Ubicación
        Desbloquear_Documento_Sucursal();
        Desbloquear_Documento_Ccosto();
        Desbloquear_Documento_SubCcosto();
        Desbloquear_Documento_Moneda();
        Desbloquear_Documento_NotasDIAN();
        mostrar_documento_referencia1(false);
        Desbloquear_Documento_Cpto_Doc_Adicional();
        mostrar_documento_fecha1(false);
        mostrar_documento_fecha2(false);
        mostrar_documento_fecha3(false);
        mostrar_documento_fecha4(false);

        //Detalle documento
        ConsultarDetalleProductos("");

        //**********************Totales
        $("#txtDocumento_Observaciones").dxTextArea({ value: "" });
        $("#txtDocumento_PorIntereses").dxNumberBox({ value: 0 });
        $("#txtDocumento_IntIntereses").dxNumberBox({ value: 0 });
        $("#txtDocumento_Puntos").dxNumberBox({ value: 0 });


        $("#txtDocumento_Totales_Manuales").dxRadioGroup({ value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, 0)].Codigo });
        $("#txtDocumento_RteFte").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_RetIva").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_AutReteF").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_RetIca").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_Neto").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_Valor").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txt_documento_totales_Descuento").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_SubTotal").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_Iva").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_ImpCon").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        $("#txtDocumento_Total").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        //**********************Totales
        $("#gridDocumentos").dxDataGrid({ disabled: false });
    }

    //Guarda Encabezado del documento
    GuardarEncabezado = function () {

        if (documento_maneja_consecutivo == false) {
            txt_hgi_Documento = $("#txtDocumento").val();
        }

        var ObjDocumento = ({
            IdSeguridad: txt_hgi_Documento_idSeguridad,
            IntDocumento: txt_hgi_Documento,
            IntTransaccion: txt_hgi_Documento_Transaccion,
            StrTercero: txt_hgi_Documento_Tercero,
            StrTerceroAux: txt_hgi_Documento_Tercero_RefCia,
            IntVinculado: txt_hgi_Documento_Dependencia,
            StrDVendedor: txt_hgi_Documento_Vendedor,
            IntTranAux: txt_hgi_Documento_transaccion_ref,
            IntDocRef: txt_hgi_DocRef,
            DatFecha: txt_hgi_Documento_fecha,
            DatVencimiento: txt_hgi_Documento_fecha_vence,
            StrPlazo: txt_hgi_Documento_Plazo,
            IntPorDescuento: txt_hgi_Documento_Descuento,
            StrMoneda: txt_hgi_Documento_Moneda,
            IntConceptoNotasDian: txt_hgi_Documento_NotasDIAN,
            StrFormaDePagoDian: txt_hgi_Documento_FormasPagoDIAN,
            StrConceptoDocAdicional: txt_hgi_Documento_CptoDocAdicional,
            DatFecha1: txt_hgi_Documento_fecha1,
            DatFecha2: txt_hgi_Documento_fecha2,
            DatFecha3: txt_hgi_Documento_fecha3,
            DatFecha4: txt_hgi_Documento_fecha4,
            StrObservaciones: txt_hgi_documento_observaciones,
            intPorIntereses: txt_hgi_Documento_PorIntereses,
            StrReferencia1: txt_hgi_Documento_Referencia1,
            IntBodega: txt_hgi_Documento_Bodega,
            IntBodegaDes: txt_hgi_Documento_Bodega_D,
            IntPedido: txt_hgi_Documento_Pedido,
            IntCartera: ($("#txtDocumento_Cartera").dxCheckBox("instance").option().value) ? 1 : 0,
            StrSucursal: txt_hgi_Documento_Sucursal,
            StrCCosto: txt_hgi_Documento_Ccosto,
            StrSubCCosto: txt_hgi_Documento_SubCcosto,
            IntCuotas: txt_hgi_Documento_Cuotas,
            IntIntervaloCuotas: txt_hgi_Documento_IntervaloCuotas,
            IntTotalesManual: txt_hgi_documento_totales_manuales,
            IntRetFte: (txt_hgi_documento_totales_manuales == 1) ? $("#txtDocumento_RteFte").dxNumberBox("instance").option().value : 0,
            IntRetIva: (txt_hgi_documento_totales_manuales == 1) ? $("#txtDocumento_RetIva").dxNumberBox("instance").option().value : 0,
            StrClase: txt_hgi_Documento_CboDocumentoClase,
            IntPuntos: txt_hgi_Documento_Puntos
        });

        if (txt_hgi_Documento_idSeguridad == "" || txt_hgi_Documento_idSeguridad == undefined) {
            $("#wait2").show();
            $("#BtnGuardarDocumento").dxButton({ disabled: true });
            SrvDocumentos.Guardar(ObjDocumento).then(function (data) {
                DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
                $("#txtDocumento").val(data.IntDocumento);
                txt_hgi_Documento = data.IntDocumento;
                txt_hgi_Documento_idSeguridad = data.IdSeguridad;
                txt_hgi_documento_observaciones = data.StrObservaciones;
                txt_hgi_Documento_PorIntereses = data.intPorIntereses;
                txt_hgi_Documento_Puntos = data.IntPuntos
                $("#txtDocumento_Observaciones").dxTextArea({ value: data.StrObservaciones });
                $("#txtDocumento_PorIntereses").dxNumberBox({ value: data.intPorIntereses });
                $("#txtDocumento_IntIntereses").dxNumberBox({ value: data.IntIntereses });
                $("#txtDocumento_Puntos").dxNumberBox({ value: data.IntPuntos });
                ConsultarDetalleProductos(data);
                LlenarEncabezado_Documento(data);
                ValidaTopeUVT(data.IntSubtotal);
                setTimeout(function () {
                    $('input[accesskey="codigo_producto"]:last').focus();
                    $("#BtnGuardarDocumento").dxButton({ disabled: false });
                    $("#wait2").hide();
                }, 500);
            }).catch(function (data) {
                $("#BtnGuardarDocumento").dxButton({ disabled: false });
                $("#wait2").hide();
            });
        } else {
            if (txt_hgi_Documento == "" || txt_hgi_Documento == undefined) {
                DevExpress.ui.notify("Documento invalido", 'error', 6000);
            } else {
                $("#wait2").show();
                $("#BtnGuardarDocumento").dxButton({ disabled: true });
                SrvDocumentos.Editar(ObjDocumento).then(function (data) {
                    DevExpress.ui.notify("Documento actualizado con exito", 'success', 3000);
                    $("#txtDocumento").val(data.IntDocumento);
                    txt_hgi_Documento_idSeguridad = data.IdSeguridad;
                    ConsultarDetalleProductos(data);
                    LlenarEncabezado_Documento(data);
                    ValidaTopeUVT(data.IntSubtotal);
                    setTimeout(function () {
                        $('input[accesskey="codigo_producto"]:last').focus();
                        $("#BtnGuardarDocumento").dxButton({ disabled: false });
                        $("#wait2").hide();
                    }, 500);
                }).catch(function (data) {
                    $("#BtnGuardarDocumento").dxButton({ disabled: false });
                    $("#wait2").hide();
                });
            }
        }
    }

    //Guardar Detalle del documento
    $scope.GuardarDetalleDocumentoCtrl = function (detalle, index) {
        //Validar Maximos y Minimos
        if (detalle.IntCantidad < configuracion_transaccion_documento.det_cantidad_minima) {
            DevExpress.ui.notify("La cantidad minima es de " + configuracion_transaccion_documento.det_cantidad_minima, 'error', 3000);
            return false;
        }

        //if (detalle.IntCantidad > detalle.CantidadMaxima) {
        //	DevExpress.ui.notify("Saldo Inexistente ", 'error', 3000);
        //	return false;
        //}


        if (detalle.IntPorDescuento < 0 || detalle.IntPorDescuento > 1) {
            DevExpress.ui.notify("Porcentaje de descuento errado", 'error', 3000);
            return false;
        }
        if (detalle.StrProducto == "" || detalle.StrProducto == undefined) {
            DevExpress.ui.notify("Debe seleccionar el producto", 'error', 3000);
            return false;
        }

        if (detalle.IdSeguridad == undefined || detalle.IdSeguridad == "") {
            //validación para que no guarde dos veces el mismo detalle
            if (guardando_detalle_en_proceso) {
                //DevExpress.ui.notify("El proceso anterior, aun no ha terminado", 'error', 3000);
                return false;
            } else {
                guardando_detalle_en_proceso = true;
                bandera_vr_unitario = false;
                imagen_de_carga = false;
                SrvDocumentos.GuardarDetalle(detalle).then(function (data) {
                    bandera_vr_unitario = false;
                    guardando_detalle_en_proceso = false;

                    consecutivoProducto = 0;
                    ConsultarDetalleProductos(data);
                    //665347
                    //LlenarEncabezado_Documento(data);
                    llenarSoloTotales(data);

                    setTimeout(function () {
                        $('input[accesskey="codigo_producto"]:last').focus();
                    }, 1000);

                }, function (response) {
                    bandera_vr_unitario = false;
                    guardando_detalle_en_proceso = false;

                });
            }

        } else {
            imagen_de_carga = false;
            SrvDocumentos.EditarDetalle(detalle).then(function (data) {
                var lista_detalles_actualizados = data.detalles;
                consecutivoProducto = 0;
                //665347
                //LlenarEncabezado_Documento(data)
                llenarSoloTotales(data);

                documento_detalle_modificado = true;
                documento_detalle_pendiente = data.detalles;
                ActualizarGridDocumento(index);

                setTimeout(function () {
                    //$('input[accesskey="codigo_producto"]:last').focus();
                    $('#gridDocumentos').focus();
                }, 1000);
            });
        }

        if (configuracion_transaccion_documento.existencia) {
            $("#lbldocumento_existencia").text("Existencia: ");

            if (configuracion_transaccion_documento.control_existencias == 3) {
                $("#lbldocumento_disponible").text("Disponible: ");
            }
        }
    }

    //Enviar documento a la Plataforma de FE
    EnviarDian = function () {

        if (txt_hgi_Documento_idSeguridad != "" || txt_hgi_Documento_idSeguridad != undefined) {

            var datos = txt_hgi_Documento_idSeguridad;
            var list_doc_idSeguridad = [];
            list_doc_idSeguridad.push(datos);

            $("#BtnDian").dxDropDownButton({
                text: "ENVIANDO",
                disabled: true
            });

            //Actualizar Documento antes de enviar a la DIAN
            try {
                SrvDocumentos.RecalcularValores(txt_hgi_Documento_idSeguridad).then(function (data) {

                    SrvDocumentosElectronicos.Enviar_List_FE_Doc(list_doc_idSeguridad, txt_hgi_Documento_Transaccion).then(function (data) {
                        if (data[0].Enviado == true) {
                            DevExpress.ui.notify("El documento se sincronizó correctamente a la DIAN", 'success', 3000);
                            sessionStorage.setItem("DocEdit", txt_hgi_Documento_idSeguridad);
                            $rootScope.EditarDocumento();

                        } else {
                            DevExpress.ui.notify(data[0].Strmensaje, 'error', 6000);
                            sessionStorage.setItem("DocEdit", txt_hgi_Documento_idSeguridad);
                            $rootScope.EditarDocumento();
                        }

                        $("#BtnDian").dxDropDownButton({
                            text: "DIAN",
                            disabled: false
                        });

                    });

                });
            } catch (e) {
                console.log(" Error en proceso RecalcularValores : ", e);
                $("#BtnDian").dxDropDownButton({
                    text: "DIAN",
                    disabled: false
                });
            }




        } else {
            DevExpress.ui.notify("Documento invalido", 'error', 3000);
        }
    }

    //Actualizar Grid
    function ActualizarGridDocumento(index) {

        var fLen = documento_detalle_pendiente.length;
        for (i = 0; i < fLen; i++) {
            if (documento_detalle_pendiente[i].IdSeguridad == detalle.IdSeguridad) {

                $("#txtDocumento_Detalle_Producto_" + index).dxTextBox({ value: documento_detalle_pendiente[i].StrProducto });
                $("#txtDocumento_Detalle_Producto_Gratis_" + index).dxCheckBox({ value: documento_detalle_pendiente[i].IntGratis });
                $("#txtDocumento_Detalle_Producto_Cubierto_" + index).dxCheckBox({ value: documento_detalle_pendiente[i].IntBienCubierto });
                $("#txtDocumento_Detalle_Cantidad_" + index).dxNumberBox({ value: documento_detalle_pendiente[i].IntCantidad });
                $("#txtDocumento_Detalle_ValorUnitario_" + index).dxNumberBox({ value: documento_detalle_pendiente[i].IntValorUnitario });
                $("#txtDocumento_Detalle_ValorUnitario_Sin_" + index).dxNumberBox({ value: documento_detalle_pendiente[i].IntValorUnitarioSin });
                $("#txtDocumento_Detalle_total_" + index).text(FormatoHgi.monto(documento_detalle_pendiente[i].IntValorTotal, ptro_gen_valor_decimales));
                $("#txtDocumento_Detalle_Porcentaje_Des_" + index).dxNumberBox({ value: documento_detalle_pendiente[i].IntPorDescuento });
                $("#txtDocumento_Detalle_VrDes_" + index).dxNumberBox({ value: documento_detalle_pendiente[i].IntValorDescuento });
                $("#txtDocumento_Detalle_VrIva_" + index).text(FormatoHgi.monto(documento_detalle_pendiente[i].IntValorIva, ptro_gen_valor_decimales));
                $("#txtDocumento_Detalle_VrImpuesto_" + index).text(FormatoHgi.monto(documento_detalle_pendiente[i].IntVrImpuesto1, ptro_gen_valor_decimales));
                $("#txtDocumento_Detalle_VrImpuesto2_" + index).text(FormatoHgi.monto(documento_detalle_pendiente[i].IntVrImpuesto2, ptro_gen_valor_decimales));
                $("#txtDocumento_Detalle_VrImpPlastico_" + index).text(FormatoHgi.monto(documento_detalle_pendiente[i].IntValorImpPlastico, ptro_gen_valor_decimales));
                $("#txtDocumento_Detalle_Lote_" + index).dxTextBox({ value: documento_detalle_pendiente[i].StrLote });
                $("#txtDocumento_Detalle_Talla_" + index).dxTextBox({ value: documento_detalle_pendiente[i].StrTalla });
                $("#txtDocumento_Detalle_Color_" + index).dxTextBox({ value: documento_detalle_pendiente[i].StrColor });
                $("#txtDocumento_Detalle_Factor_" + index).dxNumberBox({ value: documento_detalle_pendiente[i].IntFactor });
                $("#txtDocumento_Detalle_Serie_" + index).dxTextBox({ value: documento_detalle_pendiente[i].StrSerie });
                $("#txtDocumento_Detalle_Serie1_" + index).dxTextBox({ value: documento_detalle_pendiente[i].StrSerie1 });
                $("#txtDocumento_Detalle_Serie2_" + index).dxTextBox({ value: documento_detalle_pendiente[i].StrSerie2 });
                $("#txtDocumento_Detalle_Serie3_" + index).dxTextBox({ value: documento_detalle_pendiente[i].StrSerie3 });
                $("#txtDocumento_Detalle_Fecha1_" + index).dxDateBox({ value: documento_detalle_pendiente[i].DatFecha1 });
                $("#txtDocumento_Detalle_Fecha2_" + index).dxDateBox({ value: documento_detalle_pendiente[i].DatFecha2 });
                $("#txtDocumento_Detalle_DocRefD_" + index).dxNumberBox({ value: documento_detalle_pendiente[i].IntDocRefD });


                Detalle_Documento_actualizado(index);
                break;
            }
        }
    }

    //Configura el documento habilitando y deshabilitando campos según la transacción
    function ConfiguraDocumentoTransaccion(datos) {

        let ocultar_tab_ubicacion = true;

        /*
         * Pestaña GENERAL
         */
        // Sección Control
        // Si bloquea fecha, solo permitirá hacer documentos con la fecha actual
        if (datos.bloquea_fecha) {
            datos.fecha_inicial_periodo = txt_hgi_Documento_fecha;
            datos.fecha_final_periodo = txt_hgi_Documento_fecha;
        }

        // Si controla fecha, solo permitirá hacer documentos con una fecha superior a la fecha del último documento
        if (datos.controla_fecha) {
            datos.fecha_inicial_periodo = datos.fecha_ultimo_documento;
        }

        // Si ambas opciones (Control fecha y Bloqueo Fecha) están activas, solo dejará generar documentos con la fecha actual
        if (datos.bloquea_fecha && datos.controla_fecha) {
            datos.fecha_inicial_periodo = txt_hgi_Documento_fecha;
            datos.fecha_final_periodo = txt_hgi_Documento_fecha;
        }

        // Fecha documento
        $("#txtDocumento_Fecha").dxDateBox({
            // Si ninguna de las dos opciones (Control fecha y Bloqueo Fecha) están activas, permitirá generar documentos en el periodo actual
            min: datos.fecha_inicial_periodo,
            max: datos.fecha_final_periodo,
        }).dxValidator({
            validationGroup: ValidarGestionDocumento,
        });

        $("#lbldocumento_existencia").text("");
        $("#lbldocumento_disponible").text("");

        if (datos.existencia) {
            $("#lbldocumento_existencia").attr('style', 'display:block ; margin-bottom: 16px; padding-left: 7px');
            $("#lbldocumento_existencia").text("Existencia: ");

            if (datos.control_existencias == 3) {
                $("#lbldocumento_disponible").attr('style', 'display:block ; margin-bottom: 16px; padding-left: 7px; margin-left: 16px');
                $("#lbldocumento_disponible").text("Disponible: ");
            } else {
                $("#lbldocumento_disponible").attr('style', 'display:none');
                $("#lbldocumento_disponible").text("");
            }

        } else {
            $("#lbldocumento_existencia").attr('style', 'display:none');
            $("#lbldocumento_existencia").text("");

            $("#lbldocumento_disponible").attr('style', 'display:none');
            $("#lbldocumento_disponible").text("");
        }

        //General
        if (datos.codigo_tercero) {
            Desbloquear_Documento_Tercero();
        } else {
            Bloquear_Documento_Tercero();
        }

        if (configuracion_transaccion_documento.encabezado_maneja_dependencia) {
            Desbloquear_Documento_Dependencia();
        } else {
            Bloquear_Documento_Dependencia();
        }


        $("#txtDocumento_Observaciones").dxTextArea({ value: datos.observaciones });

        if (datos.encabezado_cartera_origeninteres == 2) {
            $("#txtDocumento_PorIntereses").dxNumberBox({ visible: true, disabled: false });
        } else {
            $("#txtDocumento_PorIntereses").dxNumberBox({ visible: false, disabled: true });
        }

        if (datos.encabezado_cartera_manintereses == 0) {
            $("#txtDocumento_IntIntereses").dxNumberBox({ visible: false, disabled: true });
        } else {
            $("#txtDocumento_IntIntereses").dxNumberBox({ visible: true, disabled: false });
        }

        //Puntos
        if (datos.transaccion_maneja_puntos != 0) {
            if (datos.transaccion_maneja_puntos == 1 || datos.transaccion_maneja_puntos == 2) {
                $("#txtDocumento_Puntos").dxNumberBox({ visible: true, disabled: true });
            } else {
                $("#txtDocumento_Puntos").dxNumberBox({ visible: true, disabled: false });
            }
        } else {
            $("#txtDocumento_Puntos").dxNumberBox({ visible: false });
        }

        $("#txtDocumento_Totales_Manuales").dxRadioGroup(
            {
                disabled: !datos.encabezado_totales_manuales
            });

        mostrar_documento_referencia(!datos.documento_referencia);

        // Mostrar/ocultar Clase en encabezado documento según configuración de la transacción
        if (datos.encabezado_maneja_clase) {
            if (!datos.StrClase) {
                Set_Documento_CboDocumentoClase(datos.defecto_Clase);
            } else {
                Set_Documento_CboDocumentoClase(datos.StrClase);
            }

            // Mostrar campo
            Desbloquear_Documento_CboDocumentoClase();
        } else {
            Bloquear_Documento_CboDocumentoClase();
            Set_Documento_CboDocumentoClase("0");
        }

        // Transacción auxiliar
        if (datos.codigo_transaccion_aux) {
            //Por el momento, asigno la misma data de transacciones a transacción aux
            //Actualiza_Maestro_Documento_transaccion_ref(Datos_hgi_Documento_Transaccion); // MIRAR
            if (!datos.IntTranAux) {
                Set_Documento_transaccion_ref(datos.defecto_transaccion);
            } else {
                Set_Documento_transaccion_ref(datos.IntTranAux);
            }
            Desbloquear_Documento_transaccion_ref();
        } else {
            Bloquear_Documento_transaccion_ref();
            Set_Documento_transaccion_ref(datos.defecto_transaccion);
        }

        // Validar si captura cartera está activa para que cargue marcada de forma predeterminada
        if (datos.encabezado_cartera_predeterminada) {
            if (datos.IntCartera != null && datos.IntCartera != undefined) {
                $("#txtDocumento_Cartera").dxCheckBox({ value: datos.IntCartera });
            } else {
                $("#txtDocumento_Cartera").dxCheckBox({ value: true });
            }
        } else {
            if (datos.IntCartera != null && datos.IntCartera != undefined) {
                $("#txtDocumento_Cartera").dxCheckBox({ value: datos.IntCartera });
            } else {
                $("#txtDocumento_Cartera").dxCheckBox({ value: false });
            }
        }
        //mostrar_documento_cartera(!datos.encabezado_captura_cartera);
        $("#txtDocumento_Cartera").dxCheckBox({ disabled: !datos.encabezado_captura_cartera });

        mostrar_documento_fecha(!datos.fecha_doc);

        $("#txtDocumento_Fecha_Vence").dxDateBox({ min: txt_hgi_Documento_fecha });
        mostrar_documento_fecha_vence($("#txtDocumento_Cartera").dxCheckBox("instance").option().value);

        mostrar_documento_plazo(!datos.plazo_doc);

        mostrar_documento_descuento(!datos.descuento);

        /// Pestaña Ubicación
        // Sucursal
        if (datos.encabezado_maneja_sucursal) {
            Desbloquear_Documento_Sucursal();
            // Habilita pestaña
            ocultar_tab_ubicacion = false;
        } else {
            Bloquear_Documento_Sucursal();
            Set_Documento_Sucursal(datos.defecto_sucursales);
        }

        // Centro de costo
        if (datos.encabezado_maneja_ccosto) {
            Desbloquear_Documento_Ccosto();
            // Habilita pestaña
            ocultar_tab_ubicacion = false;
        } else {
            Bloquear_Documento_Ccosto();
            Set_Documento_Ccosto(datos.defecto_centro_costo);
        }

        // Subcentro de costo
        if (datos.encabezado_maneja_Subccosto) {
            Desbloquear_Documento_SubCcosto();
            // Habilita pestaña
            ocultar_tab_ubicacion = false;
        } else {
            Bloquear_Documento_SubCcosto();
            Set_Documento_SubCcosto(datos.defecto_sub_centro_costo);
        }

        //Moneda
        if (datos.maneja_moneda) {
            Desbloquear_Documento_Moneda();
            // Habilita pestaña
            ocultar_tab_ubicacion = false;
        } else {
            Bloquear_Documento_Moneda();
        }

        //Notas DIAN
        if (datos.notas_dian) {
            Desbloquear_Documento_NotasDIAN();
            // Habilita pestaña
            ocultar_tab_ubicacion = false;
            SrvConceptosNotasDIAN.Obtener(datos.tipo_documento).then(function (data) {
                Actualiza_Maestro_Documento_NotasDIAN(data);
            });
        } else {
            Bloquear_Documento_NotasDIAN();
        }

        $("#Documento_NotasDIAN").dxLookup({}).dxValidator({
            validationGroup: ValidarGestionDocumento,
            validationRules: [
                {
                    type: 'custom',
                    validationCallback: function (options) {
                        if (ValidarReqeuridoNotasDIAN()) {
                            options.rule.message = "Debe seleccionar la nota DIAN";
                            return false;
                        } else {
                            return true;
                        }
                    }
                }
            ]
        });

        // Concepto documento adicional
        if (datos.concepto_adicional) {
            if (!datos.StrConceptoDocAdicional) {
                Set_Documento_Cpto_Doc_Adicional(datos.defecto_doc_adicional);
            } else {
                Set_Documento_Cpto_Doc_Adicional(datos.StrConceptoDocAdicional);
            }

            // Habilitar campo
            Desbloquear_Documento_Cpto_Doc_Adicional();

            // Habilita pestaña
            ocultar_tab_ubicacion = false;
        } else {
            Bloquear_Documento_Cpto_Doc_Adicional();
            Set_Documento_Cpto_Doc_Adicional(datos.defecto_doc_adicional);
        }

        //Formas de Pago
        if (datos.formas_pago) {
            if (!datos.StrFormaDePagoDian) {
                Set_Documento_FormasPagoDIAN(datos.defecto_forma_de_pago);
            } else {
                Set_Documento_FormasPagoDIAN(datos.StrFormaDePagoDian);
            }

            // Habilitar campo
            setTimeout(function (e) { Desbloquear_Documento_FormasPagoDIAN(); }, 1000);
        } else {
            Bloquear_Documento_FormasPagoDIAN();
            Set_Documento_FormasPagoDIAN(datos.defecto_forma_de_pago);
        }

        if (configuracion_transaccion_documento.encabezado_maneja_Vendedor) {
            Desbloquear_Documento_Vendedor();
        } else {
            Bloquear_Documento_Vendedor();
            Set_Documento_Vendedor("0");
        }

        if (configuracion_transaccion_documento.encabezado_maneja_terceroRfcia) {
            $("#Documento_Tercero_RefCia").dxLookup({ disabled: false, visible: true, label: configuracion_transaccion_documento.encabezado_nombre_terceroRfcia });
        } else {
            $("#Documento_Tercero_RefCia").dxLookup({ value: "0", disabled: true, visible: false });
        }


        if (configuracion_transaccion_documento.encabezado_maneja_bodega) {
            Desbloquear_Documento_Bodega();
        } else {
            Bloquear_Documento_Bodega();
            Set_Documento_Bodega(datos.defecto_bodega);
        }

        if (configuracion_transaccion_documento.encabezado_maneja_bodega_d) {
            Desbloquear_Documento_Bodega_D();
        } else {
            Bloquear_Documento_Bodega_D();
            Set_Documento_Bodega_D(datos.defecto_bodega_d);
        }

        if (configuracion_transaccion_documento.encabezado_maneja_pedido) {
            //Desbloquear_Documento_Pedido()
            $("#Documento_Pedido").dxLookup({ disabled: true, visible: true });
        } else {
            Bloquear_Documento_Pedido();
            Set_Documento_Pedido("0");
        }

        // Fechas
        if ($rootScope.Edicion >= 1) {
            mostrar_documento_fecha1(!configuracion_transaccion_documento.fechas_adicional);
            mostrar_documento_fecha2(!configuracion_transaccion_documento.fechas_adicional);
            mostrar_documento_fecha3(!configuracion_transaccion_documento.fechas_adicional);
            mostrar_documento_fecha4(!configuracion_transaccion_documento.fechas_adicional);
        } else {
            mostrar_documento_fecha1(true);
            mostrar_documento_fecha2(true);
            mostrar_documento_fecha3(true);
            mostrar_documento_fecha4(true);
        }

        if (configuracion_transaccion_documento.fechas_adicional && ($rootScope.Edicion >= 1)) {
            // Habilita pestaña
            ocultar_tab_ubicacion = false;
        }

        //Cuotas
        if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {

            // Habilita pestaña
            ocultar_tab_ubicacion = false;

            $("#Documento_Cuotas").dxNumberBox({ disabled: false, visible: true });
            $("#Documento_IntervaloCuotas").dxLookup({ disabled: false, visible: true });
        } else {
            $("#Documento_Cuotas").dxNumberBox({ value: 0, disabled: true, visible: false });
            $("#Documento_IntervaloCuotas").dxLookup({ value: 0, disabled: true, visible: false });
        }

        //Documento Referencia 1
        mostrar_documento_referencia1(!datos.encabezado_referencia1_maneja);
        $("#txtDocumento_Referencia1").dxTextBox({ label: datos.encabezado_referencia1_texto });
        if (datos.encabezado_referencia1_maneja) {
            // Habilita pestaña
            ocultar_tab_ubicacion = false;
        }

        if (datos.encabezado_referencia1_maneja) {
            if (datos.encabezado_referencia1_alfa == false) {

                $("#txtDocumento_Referencia1").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionDocumento,
                    validationRules: [{
                        type: "pattern",
                        pattern: "^[0-9]+$",
                        message: "El campo " + datos.encabezado_referencia1_texto + " no debe contener letras ni caracteres especiales."
                    }]
                });
            } else {
                $("#txtDocumento_Referencia1").dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionDocumento,
                    validationRules: [{
                        type: "required",
                        message: "El campo " + datos.encabezado_referencia1_texto + " es requerido"
                    }]
                });
            }
        }

        if (datos.punto_venta == true) {
            $("#BtnPago").dxButton({ visible: true });
        }

        if (datos.permite_ajuste == true) {
            $("#BtnAjuste").dxButton({ disabled: false, visible: true });
        }

        // Ocultar pestaña Ubicación si la transacción no maneja ninguno de esos campos
        if (ocultar_tab_ubicacion) {
            // Ocultar pestaña
            $("#tabs_documento_Ubicacion").hide();

            ActivarTabGeneral();
        }

    }

    //Función para validar cual es el siguiente campo
    function TeclaEnterDocumento(campo) {
        var intervalo_cambio = 100;
        switch (campo) {
            case "txtDocumento_Plazo":

                //Foco a Descuento
                if (configuracion_transaccion_documento.descuento) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Descuento"]').focus(); }, intervalo_cambio);
                } else if (configuracion_transaccion_documento.formas_pago) {
                    setTimeout(function () { $('#Documento_FormasPagoDIAN').focus(); }, intervalo_cambio);
                } else {
                    if (configuracion_transaccion_documento.encabezado_maneja_sucursal) {
                        act_ubi = true;
                        ActivarTabUbicacion();
                        setTimeout(function () { $('#Documento_Sucursal').focus(); }, intervalo_cambio);
                        break;
                    }

                    if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
                        act_ubi = true;
                        ActivarTabUbicacion();
                        setTimeout(function () { $('#Documento_Ccosto').focus(); }, intervalo_cambio);
                        break;
                    }

                    if (configuracion_transaccion_documento.encabezado_maneja_Subccosto) {
                        act_ubi = true;
                        ActivarTabUbicacion();
                        setTimeout(function () { $('#Documento_SubCcosto').focus(); }, intervalo_cambio);
                        break;
                    }

                    if (configuracion_transaccion_documento.notas_dian) {
                        act_ubi = true;
                        ActivarTabUbicacion();
                        setTimeout(function () { $('#Documento_NotasDIAN').focus(); }, intervalo_cambio);
                        break;
                    }

                    if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                        act_ubi = true;
                        ActivarTabUbicacion();
                        setTimeout(function () { $('#Documento_Cuotas').focus(); }, intervalo_cambio);
                        break;
                    }

                    if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                        act_ubi = true;
                        ActivarTabUbicacion();
                        setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                        break;
                    }

                    if (configuracion_transaccion_documento.maneja_moneda) {
                        act_ubi = true;
                        ActivarTabUbicacion();
                        setTimeout(function () { $('#Documento_Moneda').focus(); }, intervalo_cambio);
                        break;
                    }

                    if (configuracion_transaccion_documento.formas_pago) {
                        act_ubi = true;
                        ActivarTabUbicacion();
                        setTimeout(function () { $('#Documento_FormasPagoDIAN').focus(); }, intervalo_cambio);
                        break;
                    }

                    if (configuracion_transaccion_documento.concepto_adicional) {
                        act_ubi = true;
                        ActivarTabUbicacion();
                        setTimeout(function () { $('#Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                        break;
                    }
                    if (configuracion_transaccion_documento.fechas_adicional) {
                        act_ubi = true;
                        ActivarTabUbicacion();
                        setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                        break;
                    }
                    TeclaEnterDocumentoUbicacion("");
                }
                break;
            case "txtDocumento_Descuento":
                if (configuracion_transaccion_documento.formas_pago) {
                    setTimeout(function () { $('#Documento_FormasPagoDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_maneja_sucursal) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#Documento_Sucursal').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#Documento_Ccosto').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_maneja_Subccosto) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#Documento_SubCcosto').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.notas_dian) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#Documento_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#Documento_Cuotas').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.maneja_moneda) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }

                //if (configuracion_transaccion_documento.formas_pago) {
                //    act_ubi = true;
                //    ActivarTabUbicacion();
                //    setTimeout(function () { $('#Documento_FormasPagoDIAN').focus(); }, intervalo_cambio);
                //    break;
                //}

                if (configuracion_transaccion_documento.concepto_adicional) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                TeclaEnterDocumentoUbicacion("");
                break;

            case "Documento_FormasPagoDIAN":
                if (configuracion_transaccion_documento.encabezado_maneja_sucursal) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#Documento_Sucursal').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#Documento_Ccosto').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_maneja_Subccosto) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#Documento_SubCcosto').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.notas_dian) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#Documento_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#Documento_Cuotas').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.maneja_moneda) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }

                //if (configuracion_transaccion_documento.formas_pago) {
                //    ActivarTabUbicacion();
                //    setTimeout(function () { $('#Documento_FormasPagoDIAN').focus(); }, intervalo_cambio);
                //    break;
                //}

                if (configuracion_transaccion_documento.concepto_adicional) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('#Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    act_ubi = true;
                    ActivarTabUbicacion();
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                TeclaEnterDocumentoUbicacion("");
                break;
                //Tab Ubicación 

            case "Documento_Sucursal":
                TeclaEnterDocumentoUbicacion("Documento_Sucursal");
                break;

            case "Documento_Ccosto":
                TeclaEnterDocumentoUbicacion("Documento_Ccosto");
                break;

            case "Documento_SubCcosto":
                TeclaEnterDocumentoUbicacion("Documento_SubCcosto");
                break;
            case "Documento_NotasDIAN":
                TeclaEnterDocumentoUbicacion("Documento_NotasDIAN");
                break;
            case "Documento_Cuotas":
                TeclaEnterDocumentoUbicacion("Documento_Cuotas");
                break;
            case "Documento_IntervaloCuotas":
                TeclaEnterDocumentoUbicacion("Documento_IntervaloCuotas");
                break;
            case "txtDocumento_Referencia1":
                TeclaEnterDocumentoUbicacion("txtDocumento_Referencia1");
                break;
            case "Documento_Moneda":
                TeclaEnterDocumentoUbicacion("Documento_Moneda");
                break;
            case "Documento_FormasPagoDIAN":
                TeclaEnterDocumentoUbicacion("Documento_FormasPagoDIAN");
                break;
            case "Documento_Cpto_Doc_Adicional":
                TeclaEnterDocumentoUbicacion("Documento_Cpto_Doc_Adicional");
                break;
            case "txtDocumento_Fecha1":
                TeclaEnterDocumentoUbicacion("txtDocumento_Fecha1");
                break;
            case "txtDocumento_Fecha2":
                TeclaEnterDocumentoUbicacion("txtDocumento_Fecha2");
                break;
            case "txtDocumento_Fecha3":
                TeclaEnterDocumentoUbicacion("txtDocumento_Fecha3");
                break;
            case "txtDocumento_Fecha4":
                setTimeout(function () { $('#BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;
            default:
                //setTimeout(function () { $('#BtnGuardarDocumento').focus(); }, intervalo_cambio);
        }
    }

    //Valida el siguiente foco en el tab de ubicación
    function TeclaEnterDocumentoUbicacion(campo) {
        var intervalo_cambio = 100;
        switch (campo) {
            //Tab Ubicación 
            case "":

                if (configuracion_transaccion_documento.encabezado_maneja_sucursal) {
                    setTimeout(function () { $('#Documento_Sucursal').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
                    setTimeout(function () { $('#Documento_Ccosto').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_maneja_subccosto) {
                    setTimeout(function () { $('#Documento_SubCcosto').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.notas_dian) {
                    setTimeout(function () { $('#Documento_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    setTimeout(function () { $('#Documento_Cuotas').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    setTimeout(function () { $('#Documento_IntervaloCuotas').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.maneja_moneda) {
                    setTimeout(function () { $('#Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }

                //if (configuracion_transaccion_documento.formas_pago) {
                //    setTimeout(function () { $('#Documento_FormasPagoDIAN').focus(); }, intervalo_cambio);
                //    break;
                //}

                if (configuracion_transaccion_documento.concepto_adicional) {
                    setTimeout(function () { $('#Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
            case "Documento_Sucursal":
                if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
                    setTimeout(function () { $('#Documento_Ccosto').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.encabezado_maneja_Subccosto) {
                    setTimeout(function () { $('#Documento_SubCcosto').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.notas_dian) {
                    setTimeout(function () { $('#Documento_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    setTimeout(function () { $('#Documento_Cuotas').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    setTimeout(function () { $('#Documento_IntervaloCuotas').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.maneja_moneda) {
                    setTimeout(function () { $('#Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }

                //if (configuracion_transaccion_documento.formas_pago) {
                //    setTimeout(function () { $('#Documento_FormasPagoDIAN').focus(); }, intervalo_cambio);
                //    break;
                //}

                if (configuracion_transaccion_documento.concepto_adicional) {
                    setTimeout(function () { $('#Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;
            case "Documento_Ccosto":
                if (configuracion_transaccion_documento.encabezado_maneja_Subccosto) {
                    setTimeout(function () { $('#Documento_SubCcosto').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.notas_dian) {
                    setTimeout(function () { $('#Documento_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    setTimeout(function () { $('#Documento_Cuotas').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    setTimeout(function () { $('#Documento_IntervaloCuotas').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.maneja_moneda) {
                    setTimeout(function () { $('#Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }

                //if (configuracion_transaccion_documento.formas_pago) {
                //    setTimeout(function () { $('#Documento_FormasPagoDIAN').focus(); }, intervalo_cambio);
                //    break;
                //}

                if (configuracion_transaccion_documento.concepto_adicional) {
                    setTimeout(function () { $('#Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;
            case "Documento_SubCcosto":

                if (configuracion_transaccion_documento.notas_dian) {
                    setTimeout(function () { $('#Documento_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    setTimeout(function () { $('#Documento_Cuotas').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    setTimeout(function () { $('#Documento_IntervaloCuotas').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.maneja_moneda) {
                    setTimeout(function () { $('#Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }

                //if (configuracion_transaccion_documento.formas_pago) {
                //    setTimeout(function () { $('#Documento_FormasPagoDIAN').focus(); }, intervalo_cambio);
                //    break;
                //}

                if (configuracion_transaccion_documento.concepto_adicional) {
                    setTimeout(function () { $('#Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;

            case "Documento_NotasDIAN":

                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    setTimeout(function () { $('#Documento_Cuotas').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    setTimeout(function () { $('#Documento_IntervaloCuotas').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.maneja_moneda) {
                    setTimeout(function () { $('#Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.concepto_adicional) {
                    setTimeout(function () { $('#Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;

            case "Documento_Cuotas":
                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    setTimeout(function () { $('#Documento_IntervaloCuotas').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.maneja_moneda) {
                    setTimeout(function () { $('#Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.concepto_adicional) {
                    setTimeout(function () { $('#Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;

            case "Documento_IntervaloCuotas":
                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.maneja_moneda) {
                    setTimeout(function () { $('#Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.concepto_adicional) {
                    setTimeout(function () { $('#Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;

            case "txtDocumento_Referencia1":
                //if (configuracion_transaccion_documento.formas_pago) {
                //	setTimeout(function () { $('#Documento_FormasPagoDIAN').focus(); }, intervalo_cambio);
                //	break;
                //}

                if (configuracion_transaccion_documento.maneja_moneda) {
                    setTimeout(function () { $('#Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_documento.concepto_adicional) {
                    setTimeout(function () { $('#Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;

            case "Documento_Moneda":
                //if (configuracion_transaccion_documento.formas_pago) {
                //    setTimeout(function () { $('#Documento_FormasPagoDIAN').focus(); }, intervalo_cambio);
                //    break;
                //}

                if (configuracion_transaccion_documento.concepto_adicional) {
                    setTimeout(function () { $('#Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;

                //case "Documento_FormasPagoDIAN":
                //    if (configuracion_transaccion_documento.concepto_adicional) {
                //        setTimeout(function () { $('#Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                //        break;
                //    }
                //    setTimeout(function () { $('#BtnGuardarDocumento').focus(); }, intervalo_cambio);
                //    break;

            case "Documento_Cpto_Doc_Adicional":
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;

            case "txtDocumento_Fecha1":
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha2"]').focus(); }, intervalo_cambio);
                    break;
                }

            case "txtDocumento_Fecha2":
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha3"]').focus(); }, intervalo_cambio);
                    break;
                }

            case "txtDocumento_Fecha3":
                if (configuracion_transaccion_documento.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha4"]').focus(); }, intervalo_cambio);
                    break;
                }

            case "txtDocumento_Fecha4":
                setTimeout(function () { $('#BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;
            default:
                setTimeout(function () { $('#BtnGuardarDocumento').focus(); }, intervalo_cambio);
        }
    }

    //Tecla Enter Transacciones = Carga transacción
    $scope.TeclaEnterDocumentoTransaccionesCtrl = function (codigo_transaccion, documento) {

        if (Tecla_Enter_Transaccion) {

            //Validamos que la transacción no este vacia para ir a buscar la configuración
            if (codigo_transaccion != undefined && codigo_transaccion != "") {
                $('#txtDocumento').val("");
                txt_hgi_Documento = "";
                SrvTransacciones.ConsultarConfiguracion(codigo_transaccion).then(function (datos) {
                    if (datos.mensaje_control_rangos != "" && datos.mensaje_control_rangos != undefined) {
                        LoadSwalBasic('error', 'Notificación', datos.mensaje_control_rangos, 'btn btn-danger', 'Aceptar');
                    }

                    $("#lbl_documento_ultimo_documento").text(datos.ultimo_consecutivo);
                    //Se valida si manesa control de consecutivo
                    documento_maneja_consecutivo = datos.maneja_consecutivo;

                    configuracion_transaccion_documento = datos;

                    LimpiarDocumento();

                    //Envia los datos de configuración al metodo que configura el documento según la trnasacción
                    ConfiguraDocumentoTransaccion(datos);

                    consecutivoProducto = 0;
                    ConsultarDetalleProductos("");

                    //Configura los indices de los campos
                    ConfigurarIndexDocumento();

                    var indexTransacciones = $("#Documento_Transaccion").dxLookup("instance").option().tabIndex;
					//envia_foco_al_siguiente_campo(indexTransacciones);

                    //Coloco el tab de General activo--se debe validar ya que aun tiene un pequeño detalle
                    $("#tabs_documento_Ubicacion").removeClass("active");
                    $("#tabs_documento_content_Ubicacion").removeClass("active");

                    // Desactivar tab Anexos
                    $("#tabs_documento_Anexos").removeClass("active");
                    $("#tabs_documento_content_Anexos").removeClass("active");

                    // Ocultar tab Anexos					
                    $("#tabs_documento_Anexos").css("display", "none");

                    $("#tabs_documento_General").addClass("active");
                    $("#tabs_documento_content_General").addClass("active");
                    $('#tabs_documento_General').click();

					if (documento_maneja_consecutivo) {
                    $('#Documento_Tercero').focus();
					}
					else {
						setTimeout(function () {
							$('#txtDocumento').focus();
						}, 100);
					}

                });
            }

        } else {
            //Se coloca nuevamente esta variable en true para que se pueda consultar la transacción
            Tecla_Enter_Transaccion = true;
        }
    }

    // Función para actualizar índice campos gestión documento
    function ConfigurarIndexDocumento() {
        var intervalo_cambio = 100;
        var index = 1000;

        var manejaCartera = $("#txtDocumento_Cartera").dxCheckBox("instance").option().value;

        Actualiza_TabIndex_Documento_Transaccion(999);
        Actualiza_TabIndex_Documento_Tercero(index);
        index += 1;

        // Dependencia
        if (configuracion_transaccion_documento.encabezado_maneja_dependencia) {
            Actualiza_TabIndex_Documento_Dependencia(index);
            index += 1;
        }

        // Tercero Rcia
        if (configuracion_transaccion_documento.encabezado_maneja_terceroRfcia) {
            $("#Documento_Tercero_RefCia").dxLookup({ tabIndex: index });
            index += 1;
        }

        // Vendedor
        if (configuracion_transaccion_documento.encabezado_maneja_Vendedor) {
            Actualiza_TabIndex_Documento_Vendedor(index);
            index += 1;
        }
        // Bodega
        if (configuracion_transaccion_documento.encabezado_maneja_bodega) {
            Actualiza_TabIndex_Documento_Bodega(index);
            index += 1;
        } else {
            Actualiza_TabIndex_Documento_Bodega(-1);
        }
        // BodegaD
        if (configuracion_transaccion_documento.encabezado_maneja_bodega_d) {
            Actualiza_TabIndex_Documento_Bodega_D(index);
            index += 1;
        }
        // Cartera
        if (configuracion_transaccion_documento.encabezado_captura_cartera) {
            $("#txtDocumento_Cartera").dxCheckBox({ tabIndex: index });
            index += 1;
            if (manejaCartera) {
                // Pedido
                if (configuracion_transaccion_documento.encabezado_maneja_pedido && txt_hgi_Documento != null && txt_hgi_Documento != "") {
                    Actualiza_TabIndex_Documento_Pedido(index);
                    index += 1;
                    ActivarF8Pedido();
                }
                // Transacción aúxiliar
                if (configuracion_transaccion_documento.codigo_transaccion_aux) {
                    Actualiza_TabIndex_Documento_transaccion_ref(index);
                    index += 1;
                }
                //Documento referencia
                if (configuracion_transaccion_documento.documento_referencia) {
                    $("#txtDocumento_Referencia").dxNumberBox({ tabIndex: index });
                    index += 1;
                }
                // Clase
                if (configuracion_transaccion_documento.encabezado_maneja_clase) {
                    Actualiza_TabIndex_Documento_CboDocumentoClase(index);
                    index += 1;
                }
                //fecha documento
                if (configuracion_transaccion_documento.fecha_doc) {
                    $("#txtDocumento_Fecha").dxDateBox({ tabIndex: index });
                    index += 1;
                }
                //fecha vence
                if (configuracion_transaccion_documento.fecha_vence) {
                    $("#txtDocumento_Fecha_Vence").dxDateBox({ tabIndex: index });
                    index += 1;
                }
                //plazo
                if (configuracion_transaccion_documento.plazo_doc) {
                    $("#txtDocumento_Plazo").dxNumberBox({ tabIndex: index });
                    index += 1;
                }
                //Descuento
                if (configuracion_transaccion_documento.descuento) {
                    $("#txtDocumento_Descuento").dxNumberBox({ tabIndex: index });
                    index += 1;
                }
                // Forma de pago
                if (configuracion_transaccion_documento.formas_pago) {
                    Actualiza_TabIndex_Documento_FormasPagoDIAN(index);
                    index += 1;
                }
                //Ubicación
                // Sucursal
                if (configuracion_transaccion_documento.encabezado_maneja_sucursal) {
                    Actualiza_TabIndex_Documento_Sucursal(index);
                    index += 1;
                }
                // Centro de Costo
                if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
                    Actualiza_TabIndex_Documento_Ccosto(index);
                    index += 1;
                }
                // Subcentro de Costo
                if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
                    Actualiza_TabIndex_Documento_SubCcosto(index);
                    index += 1;
                }

                // Notas DIAN
                if (configuracion_transaccion_documento.notas_dian) {
                    Actualiza_TabIndex_Documento_NotasDIAN(index);
                    index += 1;
                }

                // Cuotas
                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    $("#Documento_Cuotas").dxNumberBox({ tabIndex: index });
                    index += 1;
                }

                //Intervalo Cuotas
                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    $("#Documento_IntervaloCuotas").dxLookup({ tabIndex: index });
                    index += 1;
                }

                // Referencia 1
                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    $("#txtDocumento_Referencia1").dxTextBox({ tabIndex: index });
                    index += 1;
                }

                // Moneda
                if (configuracion_transaccion_documento.maneja_moneda) {
                    Actualiza_TabIndex_Documento_Moneda(index);
                    index += 1;
                }

                // Concepto Doc. Adicional
                if (configuracion_transaccion_documento.concepto_adicional) {
                    Actualiza_TabIndex_Documento_Cpto_Doc_Adicional(index);
                    index += 1;
                }

                // Fechas
                if (configuracion_transaccion_documento.fechas_adicional && ($rootScope.Edicion >= 1)) {
                    $("#txtDocumento_Fecha1").dxDateBox({ tabIndex: index });
                    index += 1;
                    $("#txtDocumento_Fecha2").dxDateBox({ tabIndex: index });
                    index += 1;
                    $("#txtDocumento_Fecha3").dxDateBox({ tabIndex: index });
                    index += 1;
                    $("#txtDocumento_Fecha4").dxDateBox({ tabIndex: index });
                    index += 1;
                }
                $("#BtnGuardarDocumento").attr("tabindex", index);
            } else {
                $("#txtDocumento_Fecha_Vence").dxDateBox({ tabIndex: -1 });

                // Pedido
                if (configuracion_transaccion_documento.encabezado_maneja_pedido && txt_hgi_Documento != null && txt_hgi_Documento != "") {
                    Actualiza_TabIndex_Documento_Pedido(index);
                    index += 1;
                    ActivarF8Pedido();
                }
                // Transacción aúxiliar
                if (configuracion_transaccion_documento.codigo_transaccion_aux) {
                    Actualiza_TabIndex_Documento_transaccion_ref(index);
                    index += 1;
                }
                //Documento referencia
                if (configuracion_transaccion_documento.documento_referencia) {
                    $("#txtDocumento_Referencia").dxNumberBox({ tabIndex: index });
                    index += 1;
                }
                // Clase
                if (configuracion_transaccion_documento.encabezado_maneja_clase) {
                    Actualiza_TabIndex_Documento_CboDocumentoClase(index);
                    index += 1;
                }
                //fecha documento
                if (configuracion_transaccion_documento.fecha_doc) {
                    $("#txtDocumento_Fecha").dxDateBox({ tabIndex: index });
                    index += 1;
                }
                //fecha vence
                //if (configuracion_transaccion_documento.fecha_vence) {
                //    $("#txtDocumento_Fecha_Vence").dxDateBox({ tabIndex: index });
                //    index += 1;
                //}
                //plazo
                if (configuracion_transaccion_documento.plazo_doc) {
                    $("#txtDocumento_Plazo").dxNumberBox({ tabIndex: index });
                    index += 1;
                }
                //Descuento
                if (configuracion_transaccion_documento.descuento) {
                    $("#txtDocumento_Descuento").dxNumberBox({ tabIndex: index });
                    index += 1;
                }
                // Forma de pago
                if (configuracion_transaccion_documento.formas_pago) {
                    Actualiza_TabIndex_Documento_FormasPagoDIAN(index);
                    index += 1;
                }
                //Ubicación
                // Sucursal
                if (configuracion_transaccion_documento.encabezado_maneja_sucursal) {
                    Actualiza_TabIndex_Documento_Sucursal(index);
                    index += 1;
                }
                // Centro de Costo
                if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
                    Actualiza_TabIndex_Documento_Ccosto(index);
                    index += 1;
                }
                // Subcentro de Costo
                if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
                    Actualiza_TabIndex_Documento_SubCcosto(index);
                    index += 1;
                }

                // Notas DIAN
                if (configuracion_transaccion_documento.notas_dian) {
                    Actualiza_TabIndex_Documento_NotasDIAN(index);
                    index += 1;
                }

                // Cuotas
                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    $("#Documento_Cuotas").dxNumberBox({ tabIndex: index });
                    index += 1;
                }

                //Intervalo Cuotas
                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    $("#Documento_IntervaloCuotas").dxLookup({ tabIndex: index });
                    index += 1;
                }

                // Referencia 1
                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    $("#txtDocumento_Referencia1").dxTextBox({ tabIndex: index });
                    index += 1;
                }

                // Moneda
                if (configuracion_transaccion_documento.maneja_moneda) {
                    Actualiza_TabIndex_Documento_Moneda(index);
                    index += 1;
                }

                // Concepto Doc. Adicional
                if (configuracion_transaccion_documento.concepto_adicional) {
                    Actualiza_TabIndex_Documento_Cpto_Doc_Adicional(index);
                    index += 1;
                }

                // Fechas
                if (configuracion_transaccion_documento.fechas_adicional && ($rootScope.Edicion >= 1)) {
                    $("#txtDocumento_Fecha1").dxDateBox({ tabIndex: index });
                    index += 1;
                    $("#txtDocumento_Fecha2").dxDateBox({ tabIndex: index });
                    index += 1;
                    $("#txtDocumento_Fecha3").dxDateBox({ tabIndex: index });
                    index += 1;
                    $("#txtDocumento_Fecha4").dxDateBox({ tabIndex: index });
                    index += 1;
                }
                $("#BtnGuardarDocumento").attr("tabindex", index);
            }
        } else {
            $("#txtDocumento_Cartera").dxCheckBox({ tabIndex: -1 });
            if (manejaCartera) {
                // Pedido
                if (configuracion_transaccion_documento.encabezado_maneja_pedido && txt_hgi_Documento != null && txt_hgi_Documento != "") {
                    Actualiza_TabIndex_Documento_Pedido(index);
                    index += 1;
                    ActivarF8Pedido();
                }
                // Transacción aúxiliar
                if (configuracion_transaccion_documento.codigo_transaccion_aux) {
                    Actualiza_TabIndex_Documento_transaccion_ref(index);
                    index += 1;
                }
                //Documento referencia
                if (configuracion_transaccion_documento.documento_referencia) {
                    $("#txtDocumento_Referencia").dxNumberBox({ tabIndex: index });
                    index += 1;
                }
                // Clase
                if (configuracion_transaccion_documento.encabezado_maneja_clase) {
                    Actualiza_TabIndex_Documento_CboDocumentoClase(index);
                    index += 1;
                }
                //fecha documento
                if (configuracion_transaccion_documento.fecha_doc) {
                    $("#txtDocumento_Fecha").dxDateBox({ tabIndex: index });
                    index += 1;
                }
                //fecha vence
                if (configuracion_transaccion_documento.fecha_vence) {
                    $("#txtDocumento_Fecha_Vence").dxDateBox({ tabIndex: index });
                    index += 1;
                }
                //plazo
                if (configuracion_transaccion_documento.plazo_doc) {
                    $("#txtDocumento_Plazo").dxNumberBox({ tabIndex: index });
                    index += 1;
                }
                //Descuento
                if (configuracion_transaccion_documento.descuento) {
                    $("#txtDocumento_Descuento").dxNumberBox({ tabIndex: index });
                    index += 1;
                }
                // Forma de pago
                if (configuracion_transaccion_documento.formas_pago) {
                    Actualiza_TabIndex_Documento_FormasPagoDIAN(index);
                    index += 1;
                }
                //Ubicación
                // Sucursal
                if (configuracion_transaccion_documento.encabezado_maneja_sucursal) {
                    Actualiza_TabIndex_Documento_Sucursal(index);
                    index += 1;
                }
                // Centro de Costo
                if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
                    Actualiza_TabIndex_Documento_Ccosto(index);
                    index += 1;
                }
                // Subcentro de Costo
                if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
                    Actualiza_TabIndex_Documento_SubCcosto(index);
                    index += 1;
                }

                // Notas DIAN
                if (configuracion_transaccion_documento.notas_dian) {
                    Actualiza_TabIndex_Documento_NotasDIAN(index);
                    index += 1;
                }

                // Cuotas
                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    $("#Documento_Cuotas").dxNumberBox({ tabIndex: index });
                    index += 1;
                }

                //Intervalo Cuotas
                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    $("#Documento_IntervaloCuotas").dxLookup({ tabIndex: index });
                    index += 1;
                }

                // Referencia 1
                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    $("#txtDocumento_Referencia1").dxTextBox({ tabIndex: index });
                    index += 1;
                }

                // Moneda
                if (configuracion_transaccion_documento.maneja_moneda) {
                    Actualiza_TabIndex_Documento_Moneda(index);
                    index += 1;
                }

                // Concepto Doc. Adicional
                if (configuracion_transaccion_documento.concepto_adicional) {
                    Actualiza_TabIndex_Documento_Cpto_Doc_Adicional(index);
                    index += 1;
                }

                // Fechas
                if (configuracion_transaccion_documento.fechas_adicional && ($rootScope.Edicion >= 1)) {
                    $("#txtDocumento_Fecha1").dxDateBox({ tabIndex: index });
                    index += 1;
                    $("#txtDocumento_Fecha2").dxDateBox({ tabIndex: index });
                    index += 1;
                    $("#txtDocumento_Fecha3").dxDateBox({ tabIndex: index });
                    index += 1;
                    $("#txtDocumento_Fecha4").dxDateBox({ tabIndex: index });
                    index += 1;
                }
                $("#BtnGuardarDocumento").attr("tabindex", index);
            }
            else {
                $("#txtDocumento_Fecha_Vence").dxDateBox({ tabIndex: -1 });
                // Pedido
                if (configuracion_transaccion_documento.encabezado_maneja_pedido && txt_hgi_Documento != null && txt_hgi_Documento != "") {
                    Actualiza_TabIndex_Documento_Pedido(index);
                    index += 1;
                    ActivarF8Pedido();
                }
                // Transacción aúxiliar
                if (configuracion_transaccion_documento.codigo_transaccion_aux) {
                    Actualiza_TabIndex_Documento_transaccion_ref(index);
                    index += 1;
                }
                //Documento referencia
                if (configuracion_transaccion_documento.documento_referencia) {
                    $("#txtDocumento_Referencia").dxNumberBox({ tabIndex: index });
                    index += 1;
                }
                // Clase
                if (configuracion_transaccion_documento.encabezado_maneja_clase) {
                    Actualiza_TabIndex_Documento_CboDocumentoClase(index);
                    index += 1;
                }
                //fecha documento
                if (configuracion_transaccion_documento.fecha_doc) {
                    $("#txtDocumento_Fecha").dxDateBox({ tabIndex: index });
                    index += 1;
                }
                //plazo
                if (configuracion_transaccion_documento.plazo_doc) {
                    $("#txtDocumento_Plazo").dxNumberBox({ tabIndex: index });
                    index += 1;
                }
                //Descuento
                if (configuracion_transaccion_documento.descuento) {
                    $("#txtDocumento_Descuento").dxNumberBox({ tabIndex: index });
                    index += 1;
                }
                // Forma de pago
                if (configuracion_transaccion_documento.formas_pago) {
                    Actualiza_TabIndex_Documento_FormasPagoDIAN(index);
                    index += 1;
                }

                //Ubicación
                // Sucursal
                if (configuracion_transaccion_documento.encabezado_maneja_sucursal) {
                    Actualiza_TabIndex_Documento_Sucursal(index);
                    index += 1;
                }
                // Centro de Costo
                if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
                    Actualiza_TabIndex_Documento_Ccosto(index);
                    index += 1;
                }
                // Subcentro de Costo
                if (configuracion_transaccion_documento.encabezado_maneja_ccosto) {
                    Actualiza_TabIndex_Documento_SubCcosto(index);
                    index += 1;
                }

                // Notas DIAN
                if (configuracion_transaccion_documento.notas_dian) {
                    Actualiza_TabIndex_Documento_NotasDIAN(index);
                    index += 1;
                }

                // Cuotas
                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    $("#Documento_Cuotas").dxNumberBox({ tabIndex: index });
                    index += 1;
                }

                //Intervalo Cuotas
                if (configuracion_transaccion_documento.encabezado_cartera_mancuotas) {
                    $("#Documento_IntervaloCuotas").dxLookup({ tabIndex: index });
                    index += 1;
                }

                // Referencia 1
                if (configuracion_transaccion_documento.encabezado_referencia1_maneja) {
                    $("#txtDocumento_Referencia1").dxTextBox({ tabIndex: index });
                    index += 1;
                }

                // Moneda
                if (configuracion_transaccion_documento.maneja_moneda) {
                    Actualiza_TabIndex_Documento_Moneda(index);
                    index += 1;
                }

                // Concepto Doc. Adicional
                if (configuracion_transaccion_documento.concepto_adicional) {
                    Actualiza_TabIndex_Documento_Cpto_Doc_Adicional(index);
                    index += 1;
                }

                // Fechas
                if (configuracion_transaccion_documento.fechas_adicional && ($rootScope.Edicion >= 1)) {
                    $("#txtDocumento_Fecha1").dxDateBox({ tabIndex: index });
                    index += 1;
                    $("#txtDocumento_Fecha2").dxDateBox({ tabIndex: index });
                    index += 1;
                    $("#txtDocumento_Fecha3").dxDateBox({ tabIndex: index });
                    index += 1;
                    $("#txtDocumento_Fecha4").dxDateBox({ tabIndex: index });
                    index += 1;
                }
                $("#BtnGuardarDocumento").attr("tabindex", index);
            }
        }

    }

    function ActivarF8Pedido() {

        //$("#Documento_Pedido").dxLookup({
        //	onKeyDown: function (data) {
        //	console.log("F8 Pedido ", data);
        //		if (data.event.key == "F8") {
        //			LoadSwalConfirm('warning', 'Cargar Pedido', '¿Desea cargar el pedido ' + txt_hgi_Documento_Pedido + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarPedido);
        //		}
        //	}
        //});

        //$("#txt_filtro_Documento_Pedido").off("keydown");
        $("#Documento_Pedido").keydown(function (data) {
            //console.log("F8 Pedido ..");
            if (data.key == 'F8') {
                LoadSwalConfirm('warning', 'Cargar Pedido', '¿Desea cargar el pedido ' + txt_hgi_Documento_Pedido + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarPedido);
            }
        });
    }

    $scope.AsignarUltimoDocumento = function () {
        $("#txtDocumento").val(configuracion_transaccion_documento.ultimo_consecutivo);
        $("#txtDocumento").focus();
    }

    //Tecla Enter Terceros
    $scope.TeclaEnterDocumentoTercerosCtrl = function (data) {

        /// Vendedor Usuario en Transacciones y Vendedor en el formulario Usuarios
        var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
        if (txt_hgi_Documento_Transaccion != "") {

            SrvTransacciones.ConsultarPorCodigo(txt_hgi_Documento_Transaccion).then(function (datoss) {

                if (datoss.Datos.IntVendedorUsuario == "1") {
                    SrvUsuarios.ObtenerPorCodigoPermiso(datos_usuario[0].StrIdUsuario, false).then(function (datos) {
                        txt_hgi_Documento_Vendedor = datos.Datos.StrVendedor;
                        Set_Documento_Vendedor(datos.Datos.StrVendedor);
                        Bloquear_Documento_Vendedor();
                        Documento();
                    });
                } else if (data = "0" && txt_hgi_Documento == "" || txt_hgi_Documento == undefined || configuracion_transaccion_documento.encabezado_maneja_Vendedor == true) {
                    SrvTerceros.ObtenerIdentificacion(txt_hgi_Documento_Tercero).then(function (datosv) {
                        txt_hgi_Documento_Vendedor = datosv[0].StrVendedor;
                        Set_Documento_Vendedor(datosv[0].StrVendedor);
                        Documento();

                    });
                }

                function Documento() {
                    if (!txt_hgi_Documento == "") {
                        SrvDocumentos.ObtenerPorDocumento(txt_hgi_Documento_Transaccion, txt_hgi_Documento).then(function (datos) {
                            txt_hgi_Documento_Vendedor = datos.StrDVendedor;
                            Set_Documento_Vendedor(datos.StrDVendedor);
                        });
                    }
                }
            });

            //if (data != "0" && txt_hgi_Documento == "" || txt_hgi_Documento == undefined) {

            //	SrvTerceros.ObtenerIdentificacion(txt_hgi_Documento_Tercero).then(function (datosv) {
            //		txt_hgi_Documento_Vendedor = datosv[0].StrVendedor;
            //		Set_Documento_Vendedor(datosv[0].StrVendedor);
            //	});
            //}

            //if (configuracion_transaccion_documento.encabezado_maneja_bodega) {
            if ((txt_hgi_Documento_Bodega != "" && txt_hgi_Documento_Bodega != undefined) && (txt_hgi_Documento_Tercero != "" && txt_hgi_Documento_Tercero != undefined) && (txt_hgi_Documento_Transaccion != "" && txt_hgi_Documento_Transaccion != undefined)) {
                SrvDocumentos.ConsultarQrySaldoPedidos(txt_hgi_Documento_Bodega, txt_hgi_Documento_Tercero, configuracion_transaccion_documento.encabezado_pedido_transaccion).then(function (data) {
                    Actualiza_Maestro_Documento_Pedido(data);
                });
            }
            //}
        }

    }

    $scope.TeclaEnterDocumentoDependenciaCtrl = function (data) {
        TeclaEnterDocumento("txt_hgi_Documento_Dependencia");
    }

    $scope.TeclaEnterDocumentoVendedorCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_Documento_Vendedor");
    }

    $scope.TeclaEnterDocumentoBodegaCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_Documento_Bodega");

        //if (configuracion_transaccion_documento.encabezado_maneja_bodega) {
        if ((txt_hgi_Documento_Bodega != "" && txt_hgi_Documento_Bodega != undefined) && (txt_hgi_Documento_Tercero != "" && txt_hgi_Documento_Tercero != undefined) && (txt_hgi_Documento_Transaccion != "" && txt_hgi_Documento_Transaccion != undefined)) {
            SrvDocumentos.ConsultarQrySaldoPedidos(txt_hgi_Documento_Bodega, txt_hgi_Documento_Tercero, configuracion_transaccion_documento.encabezado_pedido_transaccion).then(function (data) {
                Actualiza_Maestro_Documento_Pedido(data);
            });
        }
        //}
    }

    $scope.TeclaEnterDocumentoPedidoCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_Documento_Pedido");
    }

    //Tecla Enter Transacción aux
    $scope.TeclaEnterDocumentoTransaccionAuxCtrl = function (data) {
        TeclaEnterDocumento("txt_filtro_Documento_transaccion_ref");
    }

    $scope.TeclaEnterDocumentoMonedaCtrl = function (data) {
        TeclaEnterDocumento("Documento_Moneda");
    }

    $scope.TeclaEnterDocumentoNotasDIANCtrl = function (data) {
        TeclaEnterDocumento("Documento_NotasDIAN");
    }

    $scope.TeclaEnterDocumentoFormasPagoDIANCtrl = function (data) {
        TeclaEnterDocumento("Documento_FormasPagoDIAN");
    }

    //Tecla enter en  Documento Cpto Doc Adicional
    $scope.TeclaEnterDocumento_Cpto_Doc_AdicionalCtrl = function (data) {
        TeclaEnterDocumento("Documento_Cpto_Doc_Adicional");
    }

    //TeclaEnterDocumentoSucursal
    $scope.TeclaEnterDocumentoSucursalCtrl = function (data) {
        TeclaEnterDocumento("Documento_Sucursal");
    }

    $scope.TeclaEnterCboDocumentoClaseCtrl = function (data) {
        TeclaEnterDocumento("Documento_CboDocumentoClase");
    }


    $scope.TeclaEnterDocumentoCcostolCtrl = function (data) {
        TeclaEnterDocumento("Documento_Ccosto");
    }

    $scope.TeclaEnterDocumentoSubCcostolCtrl = function (data) {
        TeclaEnterDocumento("Documento_SubCcosto");
    }

    //Activa el tab de ubicación
    function ActivarTabUbicacion(tab) {
        if (act_ubi) {
            $("#tabs_documento_General").removeClass("active");
            $("#tabs_documento_content_General").removeClass("active");
            $("#tabs_documento_Ubicacion").addClass("active");
            $("#tabs_documento_content_Ubicacion").addClass("active");
            $('#tabs_documento_Ubicacion').click();
            act_ubi = false
        }
    }

    //Activa el Tab General
    function ActivarTabGeneral(tab) {
        $("#tabs_documento_Ubicacion").removeClass("active");
        $("#tabs_documento_content_Ubicacion").removeClass("active");
        $("#tabs_documento_General").addClass("active");
        $("#tabs_documento_content_General").addClass("active");
        $('#tabs_documento_General').click();
    }

    var Tecla_Enter_Transaccion = true;

    $rootScope.EditarDocumento = function () {

        DocumentosIrAGestion();

        var id_doc_edit = sessionStorage.getItem("DocEdit");
        if (id_doc_edit != undefined && id_doc_edit != '') {
            SrvDocumentos.ObtenerPorIdSeguridad(id_doc_edit).then(function (doc) {
                CargarConfiguracionTransaccion(doc).then(function (documento) {
                    //Edición del formulario desde la lista de documentos
                    if (documento != "" && documento != undefined) {
                        txt_hgi_Documento_idSeguridad = documento.IdSeguridad;
                        txt_hgi_Documento = documento.IntDocumento;
                        //Se debe Validar si se va a colocar dentro del tecla enter del tercero
                        txt_hgi_Documento_Tercero = documento.StrTercero;
                        txt_hgi_Documento_Tercero_RefCia = documento.StrTerceroAux;
                        txt_hgi_Documento_Dependencia = documento.IntVinculado;
                        txt_hgi_Documento_Vendedor = documento.StrDVendedor;
                        txt_hgi_Documento_Bodega = documento.IntBodega;
                        txt_hgi_Documento_Bodega_D = documento.IntBodegaDes;
                        $rootScope.ConsultarProductos();

                        if (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                            $rootScope.ConsultarLotes("");
                        }

                        if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                            $rootScope.ConsultarTallas("", "");
                        }

                        if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                            $rootScope.ConsultarColores("", "", "");
                        }
                        $rootScope.ConsultarFormaPagosDocPos();
                        $rootScope.ConsultarBancosDocPos();

                        $("#txtDocumento").val(documento.IntDocumento);
                        try {
                            setTimeout(function () {
                                ConsultarDetalleProductos(documento);
                            }, 700);
                        } catch (e) { }
                        try {
                            setTimeout(function () {
                                LlenarEncabezado_Documento(documento);
                            }, 700);
                        } catch (e) { }
                    }
                    try {
                        ValidaTopeUVT(doc.IntSubtotal);
                    } catch (e) { }

                    setTimeout(function () {
                        $('input[accesskey="codigo_producto"]:last').focus();
                    }, 1000);

                    //Configura los indices de los campos
                    ConfigurarIndexDocumento();
                }, function (reason) {
                    console.log(reason); // Error!
                    Tecla_Enter_Transaccion = true;
                });
            });
        }

    };

    function CargarConfiguracionTransaccion(documento) {
        return new Promise(function (resolve, reject) {
            //SrvDocumentos.ObtenerPorIdSeguridad($routeParams.IdSeguridad).then(function (documento) {
            Tecla_Enter_Transaccion = false;
            Set_Documento_Transaccion(documento.IntTransaccion);
            txt_hgi_Documento_Transaccion = documento.IntTransaccion;
            var indexTransacciones = $("#Documento_Transaccion").dxLookup("instance").option().tabIndex;

            //Validamos que la transacción no este vacia para ir a buscar la configuración
            if (txt_hgi_Documento_Transaccion != undefined && txt_hgi_Documento_Transaccion != "") {
                $('#txtDocumento').val("");
                txt_hgi_Documento = "";
                SrvTransacciones.ConsultarConfiguracion(txt_hgi_Documento_Transaccion).then(function (datos) {

                    //Coloco el tab de General activo--se debe validar ya que aun tiene un pequeño detalle
                    $("#tabs_documento_Ubicacion").removeClass("active");
                    $("#tabs_documento_content_Ubicacion").removeClass("active");

                    $("#tabs_documento_General").addClass("active");
                    $("#tabs_documento_content_General").addClass("active");
                    $('#tabs_documento_General').click();

                    //$('#txt_filtro_Documento_Tercero').focus();
                    envia_foco_al_siguiente_campo(indexTransacciones);

                    $("#lbl_documento_ultimo_documento").text(datos.ultimo_consecutivo);
                    //Se valida si manesa control de consecutivo
                    documento_maneja_consecutivo = datos.maneja_consecutivo;
                    //if (datos.maneja_consecutivo) {
                    //$("#txtDocumento").val(datos.ultimo_consecutivo + 1); //datos.ultimo_consecutivo
                    //txt_hgi_Documento = datos.ultimo_consecutivo + 1;
                    //}

                    configuracion_transaccion_documento = datos;

                    LimpiarDocumento();

                    //Envia los datos de configuración al metodo que configura el documento según la trnasacción
                    ConfiguraDocumentoTransaccion(datos);

                    consecutivoProducto = 0;
                    ConsultarDetalleProductos("");

                    resolve(documento);
                });
            }

            //setTimeout(function () { $('#txt_filtro_Documento_Tercero').focus(); }, 1000);


            envia_foco_al_siguiente_campo(indexTransacciones);

            //});
        });
    }

    $rootScope.ActualizarCantidadMaxima = function (index, cantidad, mensaje) {
        if (configuracion_transaccion_documento.control_existencias > 0 && configuracion_transaccion_documento.det_valida_cantidad) { //Bloquea y Alerta
            if (cantidad != undefined) {
                $('#txtDocumento_Detalle_Cantidad_' + index).dxNumberBox().dxValidator({
                    validationGroup: "ValidarGestionDocumentoDetalle_" + index,
                    validationRules: [{
                        type: "numeric",
                        message: "El campo debe ser numerico"
                    }, {
                        type: "range",
                        min: configuracion_transaccion_documento.det_cantidad_minima,
                        message: "La cantidad minima es " + configuracion_transaccion_documento.det_cantidad_minima
                    },
                    {
                        type: "range",
                        min: 1,
                        message: "Debe indicar la cantidad del producto"
                    },
                    {
                        type: "range",
                        max: cantidad,
                        message: "Saldo Inexistente"
                    }
                    ]
                });

                if (mensaje == null || mensaje == "" || mensaje == undefined) {
                    mensaje = "Saldo Inexistente"
                }


                if (configuracion_transaccion_documento.control_existencias == 1) {//Alerta
                    if ($("#txtDocumento_Detalle_Cantidad_" + index).dxNumberBox("instance").option().value > cantidad) {
                        DevExpress.ui.notify("Cantidad Inexistente", 'warning', 3000);
                    }
                }
                if (configuracion_transaccion_documento.control_existencias == 2) {//Bloqueo
                    if ($("#txtDocumento_Detalle_Cantidad_" + index).dxNumberBox("instance").option().value > cantidad) {
                        DevExpress.ui.notify("Cantidad Inexistente", 'error', 3000);
                    }
                }

                if (configuracion_transaccion_documento.control_existencias == 3) {//Bloqueo Saldo - Pedidos
                    if ($("#txtDocumento_Detalle_Cantidad_" + index).dxNumberBox("instance").option().value > cantidad) {
                        DevExpress.ui.notify(mensaje, 'error', 3000);
                    }
                }
            }
        }
    }

    $rootScope.validaCantidad = function (Producto, Lote, Talla, Color, Cantidad, index, focus) {
        if (configuracion_transaccion_documento.det_valida_cantidad) {
            if (Producto != "") {
                imagen_de_carga = false;
                SrvDocumentos.ValidarCantidad(txt_hgi_Documento_Transaccion, Producto, txt_hgi_Documento_Bodega, Lote, Talla, Color, Cantidad).then(function (data) {
                    if (!focus) {
                        $rootScope.ActualizarCantidadMaxima(index, data.Saldo, data.Mensaje);
                    }
                });
            }
        }
    }

    $rootScope.validaExistencia = function (Producto, index, focus) {
        if (configuracion_transaccion_documento.existencia || configuracion_transaccion_documento.det_valida_cantidad) {
            if (Producto != "") {
                imagen_de_carga = false;
                SrvProductos.ConsultarExistencia(Producto, txt_hgi_Documento_Transaccion, txt_hgi_Documento_Bodega).then(function (data) {

                    var existencia = (data.inventario == undefined) ? '' : data.inventario;
                    var disponible = (data.saldo == undefined) ? '' : data.saldo;

                    $("#lbldocumento_existencia").text("Existencia: " + existencia);

                    if (configuracion_transaccion_documento.control_existencias == 3) {
                        $("#lbldocumento_disponible").text("Disponible: " + disponible);
                    } else {
                        $("#lbldocumento_disponible").text("");
                    }

                    if (!focus) {
                        $rootScope.ActualizarCantidadMaxima(index, data.inventario);
                    }
                });
            } else {
                $("#lbldocumento_existencia").text("Existencia: ");
            }
        } else {
            $("#lbldocumento_existencia").text("");
        }


        if (configuracion_transaccion_documento.det_capturar_costo || configuracion_transaccion_documento.det_mostrar_costo || configuracion_transaccion_documento.det_costo_precio_unitario) {
            if (Producto != "") {
                if (configuracion_transaccion_documento.costeo_registro || configuracion_transaccion_documento.det_costo_precio_unitario) {
                    imagen_de_carga = false;
                    SrvProductos.ConsultarCosto(Producto, txt_hgi_Documento_Bodega).then(function (costo) {
                        try {
                            if (detalle_documento_actual.IdSeguridad == "" || detalle_documento_actual.IdSeguridad == undefined) {
                                if (configuracion_transaccion_documento.costeo_registro) {
                                    $('#txtDocumento_Detalle_VrCosto_' + index).dxNumberBox({ value: costo });
                                } else {
                                    $('#txtDocumento_Detalle_VrCosto_' + index).dxNumberBox({ value: 0 });
                                }

                                if (configuracion_transaccion_documento.det_costo_precio_unitario) {
                                    $('#txtDocumento_Detalle_ValorUnitario_' + index).dxNumberBox({ value: costo });
                                }
                            }
                        } catch (e) {
                            console.log("sendRequest: ", e);
                        }
                    });
                } else {
                    $('#txtDocumento_Detalle_VrCosto_' + index).dxNumberBox({ value: 0 });
                }
            }
        }
    }

    $rootScope.validaExistenciaLotes = function (Producto, index, lote, talla, color, focus) {
        if (configuracion_transaccion_documento.existencia || configuracion_transaccion_documento.det_valida_cantidad) {
            if (Producto != "") {
                imagen_de_carga = false;
                SrvProductos.ConsultarExistenciaxlotes(Producto, txt_hgi_Documento_Transaccion, txt_hgi_Documento_Bodega, lote, talla, color).then(function (data) {
                    var existencia = (data.inventario == undefined) ? '' : data.inventario;
                    var disponible = (data.saldo == undefined) ? '' : data.saldo;

                    $("#lbldocumento_existencia").text("Existencia: " + existencia);

                    if (configuracion_transaccion_documento.control_existencias == 3) {
                        $("#lbldocumento_disponible").text("Disponible: " + disponible);
                    } else {
                        $("#lbldocumento_disponible").text("");
                    }

                    if (!focus) {
                        $rootScope.ActualizarCantidadMaxima(index, data.inventario);
                    }
                });
            } else {
                $("#lbldocumento_existencia").text("Existencia: ");
            }
        } else {
            $("#lbldocumento_existencia").text("");
        }

        if (configuracion_transaccion_documento.det_capturar_costo || configuracion_transaccion_documento.det_mostrar_costo || configuracion_transaccion_documento.det_costo_precio_unitario) {
            if (Producto != "") {
                            if (configuracion_transaccion_documento.costeo_registro || configuracion_transaccion_documento.det_costo_precio_unitario) {
                    imagen_de_carga = false;
                    SrvProductos.ConsultarCosto(Producto, txt_hgi_Documento_Bodega, lote).then(function (costo) {
                        try {
                            if (detalle_documento_actual.IdSeguridad == "" || detalle_documento_actual.IdSeguridad == undefined) {
                                if (configuracion_transaccion_documento.costeo_registro) {
                                    $('#txtDocumento_Detalle_VrCosto_' + index).dxNumberBox({ value: costo });
                                } else {
                                    $('#txtDocumento_Detalle_VrCosto_' + index).dxNumberBox({ value: 0 });
                                }

                                if (configuracion_transaccion_documento.det_costo_precio_unitario) {
                                    $('#txtDocumento_Detalle_ValorUnitario_' + index).dxNumberBox({ value: costo });
                                }
                            }
                        } catch (e) {
                            console.log("sendRequest: ", e);
                        }
                    });
                } else {
                    $('#txtDocumento_Detalle_VrCosto_' + index).dxNumberBox({ value: 0 });
                }
            }
        }

    }

    var sendRequest = function (options, n) {
        //var d = $.Deferred();

        try {
            if (configuracion_transaccion_documento.control_costo > 0 || valida_precio_minimo == true) {
                var fecha_doc = $("#txtDocumento_Fecha").dxDateBox("instance").option().value;
                imagen_de_carga = false;
                SrvDocumentos.ValidaVlrUnitario(txt_hgi_Documento_Transaccion, options.data.StrProducto, txt_hgi_Documento_Bodega, txt_hgi_Documento_Tercero, fecha_doc, n.value).then(function (data) {
                    if (data.Resultado > 0) {

                        var index = options.rowIndex + 1;
                        $('#txtDocumento_Detalle_ValorUnitario_' + index).dxNumberBox().dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + index,
                            validationRules: [
                                {
                                    type: "range",
                                    max: n.value - 1,
                                    message: data.Mensaje
                                },
                            ]
                        });
                        if (data.Resultado == 1) {//Alerta de precio por debajo del Costo o por debajo del precio
                            DevExpress.ui.notify(data.Mensaje, 'warning', 3000);
                        }

                    } else {

                        var index = options.rowIndex + 1;
                        $('#txtDocumento_Detalle_ValorUnitario_' + index).dxNumberBox().dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + index,
                            validationRules: [
                                {
                                    type: "range",
                                    max: n.value + 1,
                                    message: data.Mensaje
                                },
                            ]
                        });

                    }
                });
            }
        } catch (e) {
        }

    }

    $rootScope.validaCosto = function (Producto, Precio, index) {
        if (configuracion_transaccion_documento.control_costo > 0 || configuracion_transaccion_documento.preciominimo > 0) {
            if (Producto != "") {

                //transaccion, producto, bodega, tercero, fecha, valor_unitario
                var fecha_doc = $("#txtDocumento_Fecha").dxDateBox("instance").option().value;
                SrvDocumentos.ValidaVlrUnitario(txt_hgi_Documento_Transaccion, Producto, txt_hgi_Documento_Bodega, txt_hgi_Documento_Tercero, fecha_doc, Precio).then(function (data) {
                    return false;
                });
            }
        }
    }

    $rootScope.ActualizarPrecioMinimo = function (index) {
        if (configuracion_transaccion_documento.control_costo > 0 || configuracion_transaccion_documento.valida_precio_minimo > 0) {
            $('#txtDocumento_Detalle_ValorUnitario_' + index).dxNumberBox().dxValidator({
                validationGroup: "ValidarGestionDocumentoDetalle_" + index,
            }).dxValidator({
                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
            }).dxValidator({
                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto,
                validationRules: [{
                    type: "numeric",
                    message: "El campo debe ser numerico"
                }, {
                    type: "range",
                    min: configuracion_transaccion_documento.det_cantidad_minima,
                    message: "El valor minimo debe ser cero "
                }]
            }).appendTo(container);

            //if (configuracion_transaccion_documento.control_costo == 1) {//Alerta
            //	if ($("#txtDocumento_Detalle_Cantidad_" + index).dxNumberBox("instance").option().value > cantidad) {
            //		DevExpress.ui.notify("Cantidad Inexistente", 'warning', 3000);
            //	}
            //}
            //if (configuracion_transaccion_documento.control_costo == 2) {//Bloqueo
            //	if ($("#txtDocumento_Detalle_Cantidad_" + index).dxNumberBox("instance").option().value > cantidad) {
            //		DevExpress.ui.notify("Cantidad Inexistente", 'error', 3000);
            //	}
            //}
        }
    }

    $scope.TeclaEnterDocumentoTransaccionesPedidosCtrl = function (codigo_transaccion) {

        if ((codigo_transaccion != "" && codigo_transaccion != undefined) && configuracion_transaccion_documento.encabezado_maneja_pedido) {
            imagen_de_carga = false;
            SrvTransacciones.ConsultarDocumentoConsecutivo(codigo_transaccion).then(function (ultimo_consecutivo) {
                $("#Documento_Inicial_Pedido").dxNumberBox({
                    value: ultimo_consecutivo
                });
            });
        }
    }

    $scope.TeclaEnterDocumentoTransaccionesCargaCtrl = function (codigo_transaccion) {

        if ((codigo_transaccion != "" && codigo_transaccion != undefined) && configuracion_transaccion_documento.encabezado_maneja_pedido) {
            imagen_de_carga = false;
            SrvTransacciones.ConsultarDocumentoConsecutivo(codigo_transaccion).then(function (ultimo_consecutivo) {
                $("#Documento_Carga").dxNumberBox({
                    value: ultimo_consecutivo
                });
            });
        }
    }

    // Transacción pedido
    CargarListaLookupCD("/api/Transacciones/ObtenerLista?tipo=1", "Documento_Transaccion_Pedido", "Transacción", "IntIdTransaccion", "StrDescripcion", 2000);
    $("#Documento_Transaccion_Pedido").dxLookup({
        label: "Transacción",
        tabIndex: 2000,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.			
            txt_hgi_Documento_Transaccion_Pedido = e.value;
            var indexTransPedido = $("#Documento_Transaccion_Pedido").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Documento_Transaccion_Pedido == undefined || txt_hgi_Documento_Transaccion_Pedido == '') {

                // Limpiar campos modal
                Set_Documento_Transaccion_Pedido("");
                $("#Documento_Inicial_Pedido").dxNumberBox({ value: 0 });

                // Enfocar campo Transacción pedido
                indexTransPedido = indexTransPedido - 1;
                envia_foco_al_siguiente_campo(indexTransPedido);
            } else {
                $scope.TeclaEnterDocumentoTransaccionesPedidosCtrl(txt_hgi_Documento_Transaccion_Pedido);

                // Enfocar siguiente campo
                envia_foco_al_siguiente_campo(indexTransPedido);
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionDocumentoPedido,
        validationRules: [{
            type: "required",
            message: "Debe seleccionar la transacción del Pedido"
        }]
    });

    // Documento inicial
    $("#Documento_Inicial_Pedido").dxNumberBox({
        label: "Documento Inicial",
        value: 0,
        tabIndex: 2001,
        inputAttr: {
            style: "text-align:right;",
        }
    }).dxValidator({
        validationGroup: ValidarGestionDocumentoPedido,
        validationRules: [{
            type: "required",
            message: "Documento Requerido"
        }, {
            type: "range",
            min: 0,
            message: "Documento no Valido"
        }]
    });

    $("#Btn_Documento_Pedido_Aceptar").dxButton({
        text: "Aceptar",
        type: "success",
        tabIndex: 2002,
        validationGroup: ValidarGestionDocumentoPedido,
        onClick: function (e) {
            //Proceso de Pedido
            try {
                var result = e.validationGroup.validate();
                if (result.isValid) {
                    if (configuracion_transaccion_documento.encabezado_maneja_pedido) {
                        var documento = $('#Documento_Inicial_Pedido').dxNumberBox("instance").option().value;
                        LoadSwalConfirm('warning', 'Cargar Pedido', '¿Desea cargar el pedido ' + documento + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarEncabezadoPedido);
                        cerrarModal('modal_Documento_Pedidos');
                    }
                }
            } catch (e) {

            }
        },
    });

    $("#Btn_Documento_Pedido_Cancelar").dxButton({
        text: "Cancelar",
        type: "danger",
        tabIndex: 2003,
        validationGroup: ValidarGestionDocumentoPedido,
        onClick: function (e) {
            cerrarModal('modal_Documento_Pedidos');
        },

    });

    $("#Btn_Documento_Carga_Aceptar").dxButton({
        text: "Aceptar",
        type: "success",
        tabIndex: 2002,
        validationGroup: ValidarGestionDocumentoPedido,
        onClick: function (e) {
            //Proceso Cargar documento F8
            try {

                if (configuracion_transaccion_documento.encabezado_carga_documento_F8) {
                    var documento = $('#Documento_Carga').dxNumberBox("instance").option().value;
                    LoadSwalConfirm('warning', 'Cargar Documento', '¿Desea cargar el documento ' + documento + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarDocumentoF8);
                    cerrarModal('modal_Documento_Carga');
                }
            } catch (e) {

            }
        },
    });

    $("#Btn_Documento_Carga_Cancelar").dxButton({
        text: "Cancelar",
        type: "danger",
        tabIndex: 2003,
        validationGroup: ValidarGestionDocumentoPedido,
        onClick: function (e) {
            cerrarModal('modal_Documento_Carga');
        },
    });

    CargarListaLookupCD("/api/Transacciones/ObtenerLista?tipo=1", "Documento_Transaccion_Carga", "Transacción", "IntIdTransaccion", "StrDescripcion", 2000);
    $("#Documento_Transaccion_Carga").dxLookup({
        tabIndex: 2000,
        label: "Transacción",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
    });

    $("#Documento_Carga").dxNumberBox({
        label: "Documento",
        value: 0,
        tabIndex: 2001,
        inputAttr: {
            style: "text-align:right;",
        }
    }).dxValidator({
        validationGroup: ValidarGestionDocumentoPedido,
        validationRules: [{
            type: "required",
            message: "Documento Requerido"
        }, {
            type: "range",
            min: 0,
            message: "Documento no Valido"
        }]
    });

    function ConsultarPuntosDoc() {
        SrvDocumentos.ObtenerPuntosDoc(txt_hgi_Documento_Transaccion, txt_hgi_Documento).then(function (resp) {
            $("#txtDocumento_Puntos").dxNumberBox({ value: resp })
        })
    }

    //Pago en Documento Tipo Pos
    function ConsultarDocumentosPagoPos(data) {

        valor_cambio = $('#txtDocumento_Total').dxNumberBox("instance").option().value * -1;
        data.habilitar_documento = true;//JAFM Se debe quitar
        if (data == undefined || data == "") {
            DocumentosPagosPos_Storage = detalle_pagoPos_en_blanco.pago;
        } else {
            DocumentosPagosPos_Storage = data.pago;
            valor_cambio = data.Cambio;
        }
        AlmacenDocumentosPagosPos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: DocumentosPagosPos_Storage
        });

        consecutivoPagoPos = 0;

        $("#txtdocumento_banco_pago_Total_doc").dxNumberBox(
            {
                readOnly: true,
                //text: "Total Documento",
                value: $('#txtDocumento_Total').dxNumberBox("instance").option().value,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right; font-weight: bold;",
                },
            });

        $("#CambioPos").dxNumberBox(
            {
                readOnly: true,
                //text: "Cambio",
                value: valor_cambio,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        //Botón Redimir
        $("#Btn_Documento_Pos_Redimir").dxButton({
            icon: "redo",
            text: "Redimir Puntos",
            type: "default",
            visible: (configuracion_transaccion_documento.transaccion_maneja_puntos != 0) ? true : false,
            onClick: function (e) {
                cerrarModal('modal_Documento_Pagos');
                ConsultarDispoRedimir();
            },
        });

        //Botón Aceptar
        $("#Btn_Documento_Pos_Aceptar").dxButton({
            icon: "check",
            text: "Aceptar",
            type: "success",
            onClick: function (e) {

                if (valor_cambio < 0) {
                    if (configuracion_transaccion_documento.transaccion_maneja_puntos != 0) {
                        ConsultarPuntosDoc()
                    }
                    ErrorGeneral('El documento no ha sido cancelado en su totalidad');
                } else {
                    //$("#BtnImprimirDocumento").click();
                    ConsultarDocumento(txt_hgi_Documento);

                }
                cerrarModal('modal_Documento_Pagos');
            },

        });

        //Botón Cancelar
        $("#Btn_Documento_Pos_Cancelar").dxButton({
            icon: "close",
            text: "Cancelar",
            type: "danger",
            onClick: function (e) {

                if (configuracion_transaccion_documento.transaccion_maneja_puntos != 0) {
                    ConsultarPuntosDoc()
                }

                if (valor_cambio < 0) {
                    ErrorGeneral('El documento no ha sido cancelado en su totalidad');
                }
                cerrarModal('modal_Documento_Pagos');
            },

        });

        //Cargar Grid Movimiento Bancario
        $("#gridMovimiento_Pagos").dxDataGrid({
            dataSource: {
                store: AlmacenDocumentosPagosPos,
                reshapeOnPush: true
            },
            columnFixing: {
                enabled: true
            },
            focusedRowEnabled: false,
            columnAutoWidth: true,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            onFocusedCellChanging: function (e) {
                var registro_anterior = e.prevRowIndex + 1;
                var registro_actual = e.newRowIndex + 1;
                index_pago = e.newRowIndex + 1;

                if (registro_anterior != registro_actual) {

                    if (registro_anterior > 0) {

                        try {
                            var datos = $("#txtdocumento_banco_pago_Boton_" + registro_anterior);
                            if (datos[0].accessKey == "si") {
                                ActualizarDocumentoBancoPago(e.rows[e.prevRowIndex].data, registro_anterior);
                            }
                        } catch (e) {
                        }
                    }
                }
            },
            onContentReady: function (e) {

                $('#txtDocumentosPagoPos_Detalle_FPago_cursor_' + DocumentosPagosPos_Storage.length).focus();

                $("input[type=text]").focus(function () {
                    this.select();
                });
                //Texto seleccionado al tener Foco
                $("input[type=number]").focus(function () {
                    this.select();
                });
                $('#gridMovimiento_Pagos tr td').keydown(function (data) {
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
                    width: "25px",
                    visible: true,
                    allowFiltering: false,
                    allowSorting: false,
                    alignment: 'center',
                    allowEditing: false,
                    cssClass: "centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        consecutivoPagoPos = (options.row.rowIndex + 1);
                        $('<div style="padding-top: 9px;">')
                            .append($('<label class="ng-pristine ng-untouched ng-valid ng-empty">' + (options.row.rowIndex + 1) + '</label>'))
                            .appendTo(container);
                    }
                },
                //Id de Seguridad
                {
                    caption: "",
                    dataField: "IdSeguridad",
                    visible: false,
                    allowColumnResizing: false,
                    cellTemplate: function (container, options) {
                        $('<hidden>')
                            .append($('<hidden  id="txtIdSeguridad_' + consecutivoPagoPos + '">' + options.data.IdSeguridad + '</hidden>'))
                            .appendTo(container);
                    },
                },
                //Forma de Pago 
                {
                    caption: "Forma de Pago",
                    dataField: "IntForPago",
                    //fixed: true,
                    //width: "160px",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    cellTemplate: function (container, options) {
                        Documento_Banco_Pago_Indice++;

                        $('<div style="border: none;" id="txtDocumentosPagoPos_Detalle_FPago_' + consecutivoPagoPos + '"></div>').dxTextBox({
                            value: options.data.IntForPago,
                            name: "txtDocumentosPagoPos_Detalle_FPago_" + consecutivoPagoPos,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtDocumentosPagoPos_Detalle_FPago_cursor_" + consecutivoPagoPos,
                            },
                            tabIndex: Documento_Banco_Pago_Indice,
                            accessKey: "codigo_FormaPago",
                            onValueChanged: function (data) {
                                index = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.IntForPago = data.value;

                                ValidarFormaPago(index, false, false)

                                documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.IntForPago;
                                var index = options.row.rowIndex + 1;
                            },
                            onFocusOut: function (data) {
                                //var index = options.row.rowIndex + 1;
                                //ValidarFormaPago(index)
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    ValidarFormaPago(options.row.rowIndex + 1, true, false)
                                }

                                if (data.event.key == "F4") {
                                    data.event.preventDefault();
                                    documento_detalle_activo = options.data;
                                    AbrirModalPagosFormaPagosPos(options.row.rowIndex + 1, "", false);
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_DocumentosPagoPos_Detalle_FPago_" + consecutivoPagoPos,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        AbrirModalPagosFormaPagosPos(options.row.rowIndex + 1, "Boton", false);
                                    }
                                }
                            }]
                        }).appendTo(container);
                    }
                },
                //Banco
                {
                    dataField: "StrBanco",
                    caption: "Banco",
                    //fixed: true,
                    //width: "160px",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: configuracion_transaccion_documento.banco_en_pos,
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_documento.banco_en_pos) {
                            Documento_Banco_Pago_Indice++;
                        }

                        $('<div style="border: none;" id="txtDocumentosPagoPos_Detalle_Banco_' + consecutivoPagoPos + '"></div>').dxTextBox({
                            value: options.data.StrBanco,
                            name: "txtDocumentosPagoPos_Detalle_Banco_" + consecutivoPagoPos,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtDocumentosPagoPos_Detalle_Banco_cursor_" + consecutivoPagoPos,
                            },
                            tabIndex: Documento_Banco_Pago_Indice,
                            accessKey: "codigo_Banco",
                            onValueChanged: function (data) {
                                index = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrBanco = data.value;

                                ValidarBanco(index, false, false)

                                documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.StrBanco;
                                var index = options.row.rowIndex + 1;
                            },
                            onFocusOut: function (data) {
                                //var index = options.row.rowIndex + 1;
                                //ValidarBanco(index)
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    ValidarBanco(options.row.rowIndex + 1, true, false)
                                }

                                if (data.event.key == "F4") {
                                    data.event.preventDefault();
                                    documento_detalle_activo = options.data;
                                    AbrirModalPagosBancosPos(options.row.rowIndex + 1, "", false);
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_DocumentosPagoPos_Detalle_Banco_" + consecutivoPagoPos,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        AbrirModalPagosBancosPos(options.row.rowIndex + 1, "Boton", false);
                                    }
                                }
                            }]
                        }).appendTo(container);
                    }
                },
                //Documento Referencia
                {
                    caption: "Doc Referencia",
                    dataField: "StrDocref",
                    //width: "100px",
                    allowFiltering: false,
                    allowSorting: false,
                    //disabled: !data.habilitar_documento,
                    cellTemplate: function (container, options) {
                        Documento_Banco_Pago_Indice++;
                        $('<div style="border: none;" id="txtdocumento_DocRef_pagoPos_DocRef_' + consecutivoPagoPos + '"></div>').dxTextBox({
                            value: options.data.StrDocref,
                            name: "txtdocumento_DocRef_pagoPos_DocRef_" + consecutivoPagoPos,
                            //disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtdocumento_DocRef_pagoPos_DocRef_cursor_" + consecutivoPagoPos,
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
                                //var valor = $("#txt_filtro_DocumentosPagoPos_Detalle_FPago_" + index).val();
                                //if (options.data.IntForPago != valor) {
                                //    documento_banco_pago_pendiente_Por_Actualizar(index);
                                //}
                            },
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrDocref = data.value;
                                //ValidarConDocumentoTercero(indice);
                                //if ($('#txtdocumento_detalle_pago_Descripcion_Tercero_' + indice).text() != "") {
                                documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                //}
                            },


                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoBancoPagos_" + consecutivoPagoPos,
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Documento supera tamaño maximo"
                                }]
                        }).appendTo(container);
                    }
                },
                {
                    caption: "Observaciones",
                    dataField: "StrObservaciones",
                    //width: "190px",
                    //visible: configuracion_recibo_documento_pago.pagos_maneja_detalle,
                    allowFiltering: false,
                    allowSorting: false,
                    cellTemplate: function (container, options) {
                        Documento_Banco_Pago_Indice++;

                        $('<div style="border: none;" id="txtdocumento_observacion_pagoPos_' + consecutivoPagoPos + '"></div>').dxTextBox({
                            value: options.data.StrObservaciones,
                            name: "txtdocumento_observacion_pagoPos_" + consecutivoPagoPos,
                            //disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtdocumento_observacion_pagoPos_cursor_" + consecutivoPagoPos,
                                style: "width: 100%;",
                            },

                            tabIndex: Documento_Banco_Pago_Indice,
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrObservaciones = data.value;
                                //if ($('#txtdocumento_detalle_pago_' + indice).text() != "") {								
                                documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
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
                                    irAlSiguienteCampoConDocumento("Detalle", $("#txtdocumento_banco_pagoPos_Valor_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));
                                }
                            }


                        }).appendTo(container);
                    }
                },
                {
                    caption: "Valor",
                    dataField: "IntValor",
                    //width: "160px",
                    allowFiltering: false,
                    allowSorting: false,
                    //disabled: !data.habilitar_documento,
                    cellTemplate: function (container, options) {
                        Documento_Banco_Pago_Indice++;
                        $('<div style="border: none;" id="txtdocumento_banco_pagoPos_Valor_' + consecutivoPagoPos + '"></div>').dxNumberBox({
                            value: options.data.IntValor,
                            name: "txtdocumento_banco_pagoPos_Valor_" + consecutivoPagoPos,
                            //disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtdocumento_banco_pagoPos_Valor_cursor_" + consecutivoPagoPos,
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
                                detalle.IntValor = data.value;
                                documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                            },
                            onFocusOut: function (data) {
                                if (options.value != data.component._parsedValue) {
                                    detalle = options.data;
                                    detalle.IntValor = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    documento_banco_pago_pendiente_Por_Actualizar(options.row.rowIndex + 1);
                                }
                            },
                            onFocusIn: function (data) {
                                //Valida si cambio
                                var index = options.row.rowIndex + 1;
                                var valor = $("#txtdocumento_observacion_pagoPos_cursor_" + index).val();
                                if (options.data.StrObservaciones != valor) {
                                    documento_banco_pago_pendiente_Por_Actualizar(index);
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {

                                }
                            }


                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoBancoPagos_" + consecutivoPagoPos,
                            validationRules: [{
                                type: "numeric",
                                message: "El campo debe ser numerico"
                            }]
                        }).appendTo(container);
                    },


                },
                //Botón Eliminar
                {
                    caption: "",
                    width: "25px",
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        Eliminar_MovPago = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "" && data.habilitar_documento) ? "visibility" : "hidden";
                        $("<div>")
                            .append(
                                $('<a style="display: inline-block; text-decoration: none; visibility:' + Eliminar_MovPago + '; margin-top:10px;" title="Eliminar Cuenta" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
                                    onClick: function () {


                                        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar la forma de pago  ' + options.data.IntForPago + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarPagoPos, options.data.IdSeguridad);
                                        //LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarConDetalle, options.data.IdSeguridad);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append($(""))
                            .appendTo(container);
                    }
                },
                //Botón
                {
                    width: '40px',
                    alignment: 'center',
                    //disabled: !data.habilitar_documento,
                    cellTemplate: function (container, options) {
                        //Documento_Pago_Indice++;
                        $("<div id='txtdocumento_banco_pagoPos_Boton_" + consecutivoPagoPos + "' style='display:none;'></div>").dxButton({
                            icon: "check",
                            type: "success",
                            tabIndex: Documento_Banco_Pago_Indice + 1,
                            name: "txtdocumento_banco_pagoPos_Boton" + consecutivoPagoPos,
                            id: "txtdocumento_banco_pagoPos_Boton" + consecutivoPagoPos,
                            //disabled: !data.habilitar_documento,
                            validationGroup: "ValidarGestionDocumentoBancoPagos_" + consecutivoPagoPos,
                            inputAttr: {
                                id: "txtdocumento_banco_pagoPos_Boton" + consecutivoPagoPos,
                                style: "width: 100%; text-align:center;",
                            },
                            accessKey: "No",
                            onClick: function (e) {
                                var result = e.validationGroup.validate();
                                if (result.isValid) {

                                    var index = (options.row.rowIndex + 1);

                                    if ($("#txtDocumentosPagoPos_Detalle_FPago_cursor_" + index).val() == "" || $("#txtDocumentosPagoPos_Detalle_FPago_cursor_" + index).val() == undefined) {
                                        DevExpress.ui.notify("Debe indicar la Forma de Pago", 'error', 6000);
                                        $("#txtDocumentosPagoPos_Detalle_FPago_cursor_" + (options.row.rowIndex + 1)).focus();
                                    } else {

                                        //******Para la version actual no es necesario el banco
                                        //if (detalle.StrBanco == "" || detalle.StrBanco == undefined) {
                                        //	DevExpress.ui.notify("Debe indicar el Banco", 'error', 6000);
                                        //	$("#txt_filtro_DocumentosPagoPos_Detalle_Banco_" + (options.row.rowIndex + 1)).focus();
                                        //} else {
                                        //	ActualizarDocumentoBancoPago(options.data, (options.row.rowIndex + 1));
                                        //}

                                        ActualizarDocumentoBancoPago(options.data, (options.row.rowIndex + 1));
                                    }

                                } else {
                                    DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
                                }

                            },
                            onContentReady: function (e) {

                                setTimeout(function () {
                                    $("#txtdocumento_banco_pagoPos_Boton_" + (options.row.rowIndex + 1)).hide();
                                }
                                    , 200);

                            }
                        }).appendTo(container);
                    }
                }
            ]
            , summary: {
                groupItems: [
                    {
                        column: "IntValor",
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
                            $('#TotalBanco').dxNumberBox(0);
                        }
                        if (options.summaryProcess === "calculate") {
                            options.totalValue = options.totalValue + options.value.IntValor;
                            //$('#TotalBanco').text("PAGO:  " + FormatoHgi.monto(options.totalValue).replace("$-", "-$"));
                            $("#TotalBanco").dxNumberBox(
                                {
                                    readOnly: true,
                                    //text: "Cambio",
                                    value: options.totalValue,
                                    format: {
                                        type: "fixedPoint",
                                        precision: ptro_gen_valor_decimales
                                    },
                                    inputAttr: {
                                        style: "width: 100%; text-align:right;",
                                    },
                                });
                        }
                    }
                }
            }
        });

        //Crear Nueva linea en blanco
        CrearNuevoDocumentoPago(detalle_pagoPos_en_blanco.pago);

        //});
    }

    function ConsultarDispoRedimir() {
        abrirModal("modal_redimir_puntos");

        //Puntos Disponibles a redimir
        $("#interno_redimir_disponible").dxNumberBox(
            {
                label: "Disponibles",
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_cantidad_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
            });

        SrvTerceros.ObtenerDatosPuntos(txt_hgi_Documento_Tercero, true, false).then(function (response) {
            $("#interno_redimir_disponible").dxNumberBox({ value: response });
        });


        //Puntos a redimir
        $("#interno_redimir_puntos").dxNumberBox(
            {
                label: "Puntos",
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_cantidad_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align:right;",
                },
                onValueChanged: function (e) {
                    txt_hgi_Documento_Puntos_Redimir = e.value;
                }
            });

        //Botón Aceptar Redimir
        $("#Btn_Redimir_Aceptar").dxButton({
            icon: "check",
            text: "Aceptar",
            type: "success",
            onClick: function (e) {
                var data = {
                    IntTransaccion: txt_hgi_Documento_Transaccion,
                    IntDocumento: txt_hgi_Documento,
                    IntPuntos: txt_hgi_Documento_Puntos_Redimir
                }
                SrvDocumentos.InsertarPagoPuntos(data).then(function (data) {
                    //SrvDocumentos.ObtenerPorDocumentoPagoPos(txt_hgi_Documento_Transaccion, txt_hgi_Documento).then(function (data) {
                    ConsultarDocumentosPagoPos(data);
                    cerrarModal('modal_redimir_puntos');
                    abrirModal("modal_Documento_Pagos");
                    //});
                }).catch(function (error) {
                    cerrarModal('modal_redimir_puntos');
                    abrirModal("modal_Documento_Pagos");
                })
            },
        });

        //Botón Cancelar Redimir
        $("#Btn_Redimir_Cancelar").dxButton({
            icon: "close",
            text: "Cancelar",
            type: "danger",
            onClick: function (e) {
                cerrarModal('modal_redimir_puntos');
                abrirModal("modal_Documento_Pagos");
            },
        });
    }

    //Carga nuevo Detalle Banco de Pago en Blanco
    function CrearNuevoDocumentoPago(data) {
        consecutivoPago = 0;
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenDocumentosPagosPos.push([{ type: "insert", data: Documentos }]);
            });
        }
        $('#txtDocumentosPagoPos_Detalle_FPago_cursor_' + DocumentosPagosPos_Storage.length).focus();

    }

    function documento_banco_pago_pendiente_Por_Actualizar(index) {
        $("#txtdocumento_banco_pagoPos_Boton_" + index).show();
        $("#txtdocumento_banco_pagoPos_Boton_" + index).dxButton({ accessKey: "si" });
    }

    //Actualizar Documento Banco Pago
    function ActualizarDocumentoBancoPago(detalle, index) {

        detalle = {
            "IdSeguridad": detalle.IdSeguridad,
            "IntTransaccion": txt_hgi_Documento_Transaccion,
            "IntDocumento": txt_hgi_Documento,//$("#TxtDocumentosPago_Documento").dxNumberBox("instance").option().value,
            "IdRegistro": index,
            "IntForPago": $("#txtDocumentosPagoPos_Detalle_FPago_cursor_" + index).val(),//detalle.FPago,
            "StrDocRef": (detalle.StrDocref == undefined || detalle.StrDocref == "") ? "0" : detalle.StrDocref,
            "StrBanco": $("#txtDocumentosPagoPos_Detalle_Banco_cursor_" + index).val(),//detalle.StrBanco,
            "IntValor": $('#txtdocumento_banco_pagoPos_Valor_' + index).dxNumberBox("instance").option().value,//detalle.Valor,
            "StrObservaciones": ($("#txtdocumento_observacion_pagoPos_cursor_" + index).val() == undefined || $("#txtdocumento_observacion_pagoPos_cursor_" + index).val() == "") ? "" : $("#txtdocumento_observacion_pagoPos_cursor_" + index).val(),//detalle.StrObservaciones//detalle.N
            "StrTransref": "0",

        }
        //angular.element('#DocumentosPagoController').scope().GuardarDetallePagoDocumentoCtrl(detalle, index);		
        $rootScope.GuardarPagoDocumentoCtrl(detalle, index);
    }

    $rootScope.GuardarPagoDocumentoCtrl = function (detalle, index) {

        if (detalle.IdSeguridad == undefined || detalle.IdSeguridad == "") {
            //validación para que no guarde dos veces el mismo detalle
            if (guardando_doc_pago_en_proceso) {
                DevExpress.ui.notify("El proceso anterior, aun no ha terminado", 'error', 3000);
                return false;
            } else {
                guardando_doc_pago_en_proceso = true;
            }
            $("#txtdocumento_banco_pago_Boton_" + index).hide();
            SrvDocumentos.GuardarPago(detalle).then(function (data) {
                //$("#txtdocumento_banco_pago_Boton_" + index).hide();
                consecutivoPagoPos = 0;
                valor_cambio = data.Cambio;
                //$('#TotalBanco').text("PAGO:  " + FormatoHgi.monto(data.Pagado).replace("$-", "-$"));
                $('#TotalBanco').dxNumberBox({ value: FormatoHgi.monto(data.Pagado) });
                $("#CambioPos").dxNumberBox({ value: FormatoHgi.monto(data.Cambio) });

                ConsultarDocumentosPagoPos(data);

                setTimeout(function () {

                    $('#txtDocumentosPagoPos_Detalle_FPago_cursor_' + (index + 1)).focus();
                    guardando_doc_pago_en_proceso = false;
                }, 2000);

            }, function (response) {
                guardando_doc_pago_en_proceso = false;
            });
        } else {
            SrvDocumentos.EditarPago(detalle).then(function (data) {
                //$("#txtdocumento_banco_pago_Boton_" + index).hide();
                var lista_detalles_actualizados = data.detalles;
                consecutivoPagoPos = 0;
                valor_cambio = data.Cambio;
                //$('#TotalBanco').text("PAGO:  " + FormatoHgi.monto(data.Pagado).replace("$-", "-$"));
                $('#TotalBanco').dxNumberBox({ value: FormatoHgi.monto(data.Pagado) });
                $("#CambioPos").dxNumberBox({ value: FormatoHgi.monto(data.Cambio) });

                ConsultarDocumentosPagoPos(data);

                setTimeout(function () {
                    $('#txtDocumentosPagoPos_Detalle_FPago_cursor_' + (index + 1)).focus();
                    guardando_doc_pago_en_proceso = false;
                }, 2000);
            });
        }

    }

    function EliminarPagoPos(IdSeguridad) {
        SrvDocumentos.EliminarPagoPos(IdSeguridad).then(function (data) {
            valor_cambio = data.Cambio;
            //$('#TotalBanco').text("PAGO:  " + FormatoHgi.monto(data.Pagado).replace("$-", "-$"));
            $('#TotalBanco').dxNumberBox({ value: FormatoHgi.monto(data.Pagado) });
            $("#CambioPos").dxNumberBox({ value: FormatoHgi.monto(data.Cambio) });
            ConsultarDocumentosPagoPos(data);
        });
    }

    function ValidaTopeUVT(total_doc) {
        //$("#BtnImprimirDocumento").dxButton({ disabled: false });
        //$("#BtnPago").dxButton({ disabled: false });

        if (configuracion_transaccion_documento.punto_venta == 1 && configuracion_transaccion_documento.transaccion_control_uvt > 0) {

            var tope_uvt = (configuracion_transaccion_documento.valor_uvt > 0) ? (configuracion_transaccion_documento.valor_uvt * 5) : 0;

            if (total_doc > tope_uvt) {

                if (configuracion_transaccion_documento.transaccion_control_uvt == 1) {
                    LoadSwalBasic('error', 'Notificación', "Total del Documento supera las 5 UVT según Resolución 001092, este Documento debe ser una Factura Electrónica", 'btn btn-danger', 'Aceptar');
                }
                else if (configuracion_transaccion_documento.transaccion_control_uvt == 2) {
                    LoadSwalBasic('error', 'Notificación', "Total del Documento supera las 5 UVT según Resolución 001092, este Documento debe ser una Factura Electrónica", 'btn btn-danger', 'Aceptar');
                    $("#BtnImprimirDocumento").dxButton({ disabled: true });
                    $("#BtnPago").dxButton({ disabled: true });
                }
            }
        }

    }
});


//Controlador de Productos
var foco_campo_actual_ = 1;
app.controller('F4ProductosController', function F4ProductosController($scope, $rootScope, $location, SrvUnidades, SrvProductos, SrvConceptosNotasDIAN, SrvDocumentos, SrvLotes) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $rootScope.ConsultarProductos = function () {
        SrvProductos.ObtenerPorLista(txt_hgi_Documento_Tercero, txt_hgi_Documento_Bodega, txt_hgi_Documento_Transaccion).then(function (data) {
            Datos_F4_Producto = data;

            $("#gridF4Productos").dxDataGrid({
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
                        Obtener_F4_Prodcuto(CodigoProductoGlobal);
                        cerrarModal('modal_F4_Productos');
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Productos").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_Prodcuto(e.key);
                    cerrarModal('modal_F4_Productos');
                },
                columns: [
                    {
                        caption: "Codigo",
                        dataField: "Codigo"
                    }, {
                        caption: "Descripcion",
                        dataField: "Descripcion"
                    }
                    //, {
                    //	caption: "Precio",
                    //	dataField: "Precio"
                    //}
                ]
            });


        });
    }

    //Proceso que gestiona el producto seleccionado
    Obtener_F4_Prodcuto = function (Codigo) {
        var item = { codigo_producto: Codigo }
        return seleccionarProducto(item);
    };

    var cant_busquedas = 0;
    function seleccionarProducto(Codigo) {
        fLen = Datos_F4_Producto.length;
        var ProductoExiste = false;
        for (i = 0; i < fLen; i++) {
            if (Datos_F4_Producto[i].Codigo == Codigo.codigo_producto) {

                if (Datos_F4_Producto[i].ManejaLote == 1) {
                    prod_maneja_lote = true;
                } else {
                    prod_maneja_lote = false;
                }

                if (configuracion_transaccion_documento.det_mostrar_producto_gratis) {
                    setTimeout(function () { $('input[name="txtDocumento_Detalle_Producto_Gratis_cursor_' + documento_idControlProducto + '"]').parent().focus() }, 200);
                } else if (configuracion_transaccion_documento.det_producto_cubierto) {
                    setTimeout(function () { $('input[name="txtDocumento_Detalle_Producto_Cubierto_cursor_' + documento_idControlProducto + '"]').parent().focus() }, 200);
                } else if (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote && prod_maneja_lote == true) {
                    setTimeout(function () { $('#txtDocumento_Detalle_Lote_cursor_' + documento_idControlProducto).focus(); }, 200);
                } else if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                    setTimeout(function () { $('#txtDocumento_Detalle_Talla_cursor_' + documento_idControlProducto).focus(); }, 200);
                } else if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                    setTimeout(function () { $('#txtDocumento_Detalle_Color_cursor_' + documento_idControlProducto).focus(); }, 200);
                } else if (configuracion_transaccion_documento.det_mostrar_serie) {
                    setTimeout(function () { $('#txtDocumento_Detalle_Serie_cursor_' + documento_idControlProducto).focus(); }, 200);
                } else if (configuracion_transaccion_documento.det_mostrar_serie1) {
                    setTimeout(function () { $('#txtDocumento_Detalle_Serie1_cursor_' + documento_idControlProducto).focus(); }, 200);
                } else if (configuracion_transaccion_documento.det_mostrar_serie2) {
                    setTimeout(function () { $('#txtDocumento_Detalle_Serie2_cursor_' + documento_idControlProducto).focus(); }, 200);
                } else if (configuracion_transaccion_documento.det_mostrar_serie3) {
                    setTimeout(function () { $('#txtDocumento_Detalle_Serie3_cursor_' + documento_idControlProducto).focus(); }, 200);
                } else if (configuracion_transaccion_documento.det_mostrar_manejadocref) {
                    setTimeout(function () { $('#txtDocumento_Detalle_DocRefD_cursor_' + documento_idControlProducto).focus(); }, 200);
                } else if ((configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor != 1)) {
                    setTimeout(function () { $('#txtDocumento_Detalle_Cantidad_cursor_' + documento_idControlProducto).focus(); }, 200);
                } else if (configuracion_transaccion_documento.det_mostrar_factor) {
                    setTimeout(function () { $('#txtDocumento_Detalle_Factor_cursor_' + documento_idControlProducto).focus(); }, 200);
                } else if (configuracion_transaccion_documento.det_capturar_valor_unitario) {
                    setTimeout(function () { $('#txtDocumento_Detalle_ValorUnitario_cursor_' + documento_idControlProducto).focus(); }, 200);
                } else if (configuracion_transaccion_documento.det_capturar_pordesc) {
                    setTimeout(function () { $('#txtDocumento_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto).focus(); }, 200);
                } else if (configuracion_transaccion_documento.det_capturar_valordesc) {
                    setTimeout(function () { $('#txtDocumento_Detalle_VrDes_cursor_' + documento_idControlProducto).focus(); }, 200);
                } else if (configuracion_transaccion_documento.det_mostrar_intfecha1) {
                    setTimeout(function () { $('#txtDocumento_Detalle_Fecha1_cursor_' + documento_idControlProducto).focus(); }, 200);
                } else if (configuracion_transaccion_documento.det_mostrar_intfecha2) {
                    setTimeout(function () { $('#txtDocumento_Detalle_Fecha2_cursor_' + documento_idControlProducto).focus(); }, 200);
                } else if (configuracion_transaccion_documento.det_mostrar_sucursal) {
                    setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto).focus(); }, 200);
                } else if (configuracion_transaccion_documento.det_mostrar_ccosto) {
                    setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto).focus(); }, 200);
                } else if (configuracion_transaccion_documento.det_mostrar_subccosto) {
                    setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto).focus(); }, 200);
                } else if (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) {
                    setTimeout(function () { $('#txtDocumento_Detalle_VrCosto_cursor_' + documento_idControlProducto).focus(); }, 200);
                } else {
                    setTimeout(function () { $('#txtDocumento_Detalle_Boton_' + documento_idControlProducto).focus(); }, 200);
                }

                $("#txtDocumento_Detalle_Producto_" + documento_idControlProducto).dxTextBox({ value: Datos_F4_Producto[i].Codigo });
                $('#txtDocumento_Detalle_Descripcion_' + documento_idControlProducto).text(Datos_F4_Producto[i].Descripcion.toString());

                if (configuracion_transaccion_documento.det_asume_cantidad == 1 && Datos_F4_Producto[i].CapturaCantidad == 1) {
                    $("#txtDocumento_Detalle_Cantidad_" + documento_idControlProducto).dxNumberBox({ value: 0 });
                } else {
                    if (configuracion_transaccion_documento.det_asume_cantidad == 0) {
                        $("#txtDocumento_Detalle_Cantidad_" + documento_idControlProducto).dxNumberBox({ value: 0 });
                    } else {
                        $("#txtDocumento_Detalle_Cantidad_" + documento_idControlProducto).dxNumberBox({ value: 1 });
                    }
                }

                $("#txtDocumento_Detalle_Fecha1_" + documento_idControlProducto).dxDateBox({ value: new Date(txt_hgi_Documento_fecha).toDateString() });
                $("#txtDocumento_Detalle_Fecha2_" + documento_idControlProducto).dxDateBox({ value: new Date(txt_hgi_Documento_fecha).toDateString() });
                $("#txtDocumento_Detalle_ValorUnitario_Sin_" + documento_idControlProducto).dxNumberBox({ value: Datos_F4_Producto[i].PreciosinIva });

                if ($rootScope.Edicion <= 1) {
                    $("#txtDocumento_Detalle_Boton_" + consecutivoProducto).dxButton({
                        disabled: false
                    })

                    if (Codigo.Precio != undefined && configuracion_transaccion_documento.det_origen_valor_unitario == 3) {
                        $("#txtDocumento_Detalle_ValorUnitario_" + documento_idControlProducto).dxNumberBox({ value: Codigo.Precio });
                    } else {
                        $("#txtDocumento_Detalle_ValorUnitario_" + documento_idControlProducto).dxNumberBox({ value: Datos_F4_Producto[i].Precio });
                    }

                    documento_detalle_activo.StrProducto = Codigo.codigo_producto;

                    if (txt_hgi_Documento_Descuento > 0) {
                        $("#txtDocumento_Detalle_Porcentaje_Des_" + documento_idControlProducto).dxNumberBox({ value: txt_hgi_Documento_Descuento });
                        detalle.IntPorDescuento = txt_hgi_Documento_Descuento;
                    }
                } else {
                    imagen_de_carga = false;
                    if (configuracion_transaccion_documento.det_precio_unitario != 0) {

                        SrvProductos.ObtenerValorUnitario(txt_hgi_Documento_Bodega, txt_hgi_Documento_Tercero, txt_hgi_Documento_Dependencia, Codigo.codigo_producto, "0", "0", "0", configuracion_transaccion_documento.det_cantidad_minima, txt_hgi_Documento_fecha, txt_hgi_Documento_Transaccion).then(function (resp) {
                            $("#txtDocumento_Detalle_ValorUnitario_" + documento_idControlProducto).dxNumberBox({ value: resp });

                            $("#txtDocumento_Detalle_Boton_" + consecutivoProducto).dxButton({
                                disabled: false
                            })
                            documento_detalle_activo.StrProducto = Codigo.codigo_producto;

                            if (txt_hgi_Documento_Descuento > 0) {
                                $("#txtDocumento_Detalle_Porcentaje_Des_" + documento_idControlProducto).dxNumberBox({ value: txt_hgi_Documento_Descuento });
                                detalle.IntPorDescuento = txt_hgi_Documento_Descuento;
                            }

                            bandera_vr_unitario = true;
                        });
                    }
                    else {
                        $("#txtDocumento_Detalle_Boton_" + consecutivoProducto).dxButton({
                            disabled: false
                        })
                        $("#txtDocumento_Detalle_ValorUnitario_" + documento_idControlProducto).dxNumberBox({ value: 0 });
                        bandera_vr_unitario = true;
                        documento_detalle_activo.StrProducto = Codigo.codigo_producto;
                    }
                }

                if (configuracion_transaccion_documento.det_mostrar_serie) {
                    if (configuracion_transaccion_documento.maneja_incremento_serie) {
                        //SrvDocumentos.ObtenerUltimaSerie(txt_hgi_Documento_Transaccion, txt_hgi_Documento).then(function (resp) {
                        $("#txtDocumento_Detalle_Serie_" + documento_idControlProducto).dxTextBox({ value: documento_idControlProducto });
                        //});
                    }
                } else {
                    if (configuracion_transaccion_documento.maneja_incremento_serie) {
                        detalle.StrSerie = documento_idControlProducto;
                    }
                }


                $("#txt_filtro_Documento_Detalle_Sucursal_" + documento_idControlProducto).val(txt_hgi_Documento_Sucursal);
                detalle.StrSucursal = txt_hgi_Documento_Sucursal;

                $("#txt_filtro_Documento_Detalle_Ccosto_" + documento_idControlProducto).val(txt_hgi_Documento_Ccosto);
                detalle.StrCCosto = txt_hgi_Documento_Ccosto;

                $("#txt_filtro_Documento_Detalle_SubCcosto_" + documento_idControlProducto).val(txt_hgi_Documento_SubCcosto);
                detalle.StrSubCCosto = txt_hgi_Documento_SubCcosto;


                if (configuracion_transaccion_documento.maneja_lote_vencimiento && configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote && Valores_Defecto.IntFechaLote) {
                    SrvLotes.ObtenerLoteVencimiento(Codigo.codigo_producto, txt_hgi_Documento_Bodega, 0).then(function (item) {
                        if (item) {
                            $("#txtDocumento_Detalle_Lote_" + documento_idControlProducto).dxTextBox("instance").option("value", item);
                        } else {

                            if (configuracion_transaccion_documento.control_existencias > 0 && configuracion_transaccion_documento.det_valida_cantidad) {
                                setTimeout(function () {
                                    DevExpress.ui.notify("El lote próximo a vencer no tiene existencias", 'warning', 3000);
                                }, 3000);
                            } else {
                                //DevExpress.ui.notify("El lote próximo a vencer no tiene existencias", 'warning', 3000);
                                $("#txtDocumento_Detalle_Lote_" + documento_idControlProducto).dxTextBox("instance").option("value", "0");
                            }
                        }

                        if (Codigo.Talla != undefined) {
                            $("#txtDocumento_Detalle_Talla_" + documento_idControlProducto).dxTextBox({ value: Codigo.Talla });
                        }

                        if (Codigo.Color != undefined) {
                            $("#txtDocumento_Detalle_Color_" + documento_idControlProducto).dxTextBox({ value: Codigo.Color });
                        }

                        if (Codigo.Factor != undefined && configuracion_transaccion_documento.asigna_factor == 2) {
                            $("#txtDocumento_Detalle_Factor_" + documento_idControlProducto).dxNumberBox({ value: Codigo.Factor });
                        }

                    });
                } else {
                    if (Codigo.Lote != undefined) {
                        $("#txtDocumento_Detalle_Lote_" + documento_idControlProducto).dxTextBox({ value: Codigo.Lote });
                    } else {
                        $("#txtDocumento_Detalle_Lote_" + documento_idControlProducto).dxTextBox({ value: "0" });
                    }

                    if (Codigo.Talla != undefined) {
                        $("#txtDocumento_Detalle_Talla_" + documento_idControlProducto).dxTextBox({ value: Codigo.Talla });
                    } else {
                        $("#txtDocumento_Detalle_Talla_" + documento_idControlProducto).dxTextBox({ value: "0" });
                    }

                    if (Codigo.Color != undefined) {
                        $("#txtDocumento_Detalle_Color_" + documento_idControlProducto).dxTextBox({ value: Codigo.Color });
                    } else {
                        $("#txtDocumento_Detalle_Color_" + documento_idControlProducto).dxTextBox({ value: "0" });
                    }

                    if (Codigo.Factor != undefined && configuracion_transaccion_documento.asigna_factor == 2) {
                        $("#txtDocumento_Detalle_Factor_" + documento_idControlProducto).dxNumberBox({ value: Codigo.Factor });
                    } else {
                        $("#txtDocumento_Detalle_Factor_" + documento_idControlProducto).dxNumberBox({ value: 1 });
                    }
                }

                ProductoExiste = true;
                $rootScope.validaExistencia(Codigo.codigo_producto, documento_idControlProducto, false);
                if (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                    $rootScope.ConsultarLotes(Codigo.codigo_producto);
                }
                break;
            }
        }

        if (ProductoExiste == false) {
            //Si el codigo de producto, no existe, entonces se busca en todos los codigos relacionados(EAN,Equivalente)
            SrvProductos.ConsultarProductoItem(Codigo.codigo_producto, txt_hgi_Documento_Tercero).then(function (item) {
                if (item == "" || item.codigo_producto == "" || item.codigo_producto == null) {
                    $('#txtDocumento_Detalle_Descripcion_' + documento_idControlProducto).text("");
                    $('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).focus();
                    DevExpress.ui.notify("Producto No Existe.", 'error', 3000);
                    $('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).val("")

                    //$('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).attr('placeholder', Codigo);
                    return false;
                } else {
                    cant_busquedas += 1;
                    //Se hace esta validación, ya que si el producto se modifica mientras la vista de documentos
                    //ya esta cargada, entonces no se podria ubicar el producto en la lista local del F4
                    if (cant_busquedas < 2) {
                        seleccionarProducto(item);
                    }
                }
            });
        } else {
            //$('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).attr('placeholder', '');
            cant_busquedas = 0;
        }
        return true;
    }

});

app.controller('F4LotesController', function F4LotesController($scope, $rootScope, $location, SrvProductos, SrvLotes) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $rootScope.ConsultarLotes = function (producto) {
        imagen_de_carga = false;
        SrvLotes.ObtenerPorProductoDoc(producto).then(function (data) {
            imagen_de_carga = true;
            Datos_F4_Lotes = data;

            $("#gridF4Lotes").dxDataGrid({
                dataSource: data,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "IdSeguridad",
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
                onToolbarPreparing: function (e) {
                    setTimeout(function () {
                        $('#gridF4Lotes :input:first').attr('id', 'txtFiltroCodigoLote_');
                        $('#gridF4Lotes :input:eq(1)').attr('id', 'txtFiltroFechaLote_');
                        $('#txtFiltroCodigoLote_').focus();

                        $('#gridF4Lotes :input:first').attr('tabindex', '1000000');
                        $('#gridF4Lotes :input:eq(1)').attr('tabindex', '1000001');


                        $('#txtFiltroCodigoLote_').keydown(function (event) {
                            if (event.keyCode == 39) {
                                $('#txtFiltroFechaLote_').focus();
                            }
                            if (event.keyCode == 40) {
                                $('#gridF4Lotes').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF4Lotes tr:eq(2)').focus();
                            }
                        });
                        $('#txtFiltroFechaLote_').keydown(function (event) {
                            if (event.keyCode == 37) {
                                $('#txtFiltroCodigoLote_').focus();
                            } if (event.keyCode == 40) {
                                $('#gridF4Lotes').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF4Lotes tr:eq(2)').focus();
                            }
                        });
                    }, 500);
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        Obtener_F4_Lote(CodigoProductoGlobal);
                        cerrarModal('modal_F4_Lotes');

                        if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Talla_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Color_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_serie) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Serie_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_serie1) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Serie1_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_serie2) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Serie2_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_serie3) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Serie3_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_manejadocref) {
                            setTimeout(function () { $('#txtDocumento_Detalle_DocRefD_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if ((configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor != 1)) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Cantidad_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_factor) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Factor_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_capturar_valor_unitario) {
                            setTimeout(function () { $('#txtDocumento_Detalle_ValorUnitario_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_capturar_pordesc) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_capturar_valordesc) {
                            setTimeout(function () { $('#txtDocumento_Detalle_VrDes_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_intfecha1) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Fecha1_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_intfecha2) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Fecha2_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_sucursal) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_ccosto) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_subccosto) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) {
                            setTimeout(function () { $('#txtDocumento_Detalle_VrCosto_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else {
                            setTimeout(function () { $('#txtDocumento_Detalle_Boton_' + documento_idControlProducto).focus(); }, 200);
                        }
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Lotes").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_Lote(e.key);
                    cerrarModal('modal_F4_Lotes');

                    if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Talla_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Color_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie1) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie1_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie2) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie2_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie3) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie3_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_manejadocref) {
                        setTimeout(function () { $('#txtDocumento_Detalle_DocRefD_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if ((configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor != 1)) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Cantidad_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_factor) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Factor_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_capturar_valor_unitario) {
                        setTimeout(function () { $('#txtDocumento_Detalle_ValorUnitario_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_capturar_pordesc) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_capturar_valordesc) {
                        setTimeout(function () { $('#txtDocumento_Detalle_VrDes_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_intfecha1) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Fecha1_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_intfecha2) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Fecha2_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_sucursal) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_ccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_subccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) {
                        setTimeout(function () { $('#txtDocumento_Detalle_VrCosto_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else {
                        setTimeout(function () { $('#txtDocumento_Detalle_Boton_' + documento_idControlProducto).focus(); }, 200);
                    }
                },
                columns: [
                    {
                        caption: "Codigo",
                        dataField: "StrLote"
                    },
                    {
                        caption: (!Valores_Defecto.IntFechaLote) ? "Fecha de Producción" : "Fecha de Vencimiento",
                        dataField: (!Valores_Defecto.IntFechaLote) ? "DatProduccion" : "DatVencimiento",
                        dataType: 'date',
                        format: "yyyy-MM-dd",
                        sortOrder: "asc"
                    }
                ]
            });

        });
    }

    Obtener_F4_Lote = function (Codigo) {
        return seleccionarLote(Codigo);
    };

    var cant_busquedas_lote = 0;
    function seleccionarLote(Codigo) {

        fLen = Datos_F4_Lotes.length;

        var LoteExiste = false;
        for (n = 0; n < fLen; n++) {
            if (Datos_F4_Lotes[n].IdSeguridad == Codigo || Datos_F4_Lotes[n].StrLote == Codigo) {
                $("#txtDocumento_Detalle_Lote_" + documento_idControlProducto).dxTextBox({ value: Datos_F4_Lotes[n].StrLote });

                var codigo_producto = $('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).val()
                var codigo_lote = $('#txtDocumento_Detalle_Lote_cursor_' + documento_idControlProducto).val()
                var codigo_talla = "0";
                var codigo_color = "0";

                LoteExiste = true;

                if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                    $rootScope.ConsultarTallas(codigo_producto, codigo_lote);
                }

                if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                    $rootScope.ConsultarColores(codigo_producto, codigo_lote, "*");
                }

                imagen_de_carga = false;
                SrvProductos.ObtenerValorUnitario(txt_hgi_Documento_Bodega, txt_hgi_Documento_Tercero, txt_hgi_Documento_Dependencia, codigo_producto, codigo_lote, codigo_talla, codigo_color, configuracion_transaccion_documento.det_cantidad_minima, txt_hgi_Documento_fecha, txt_hgi_Documento_Transaccion).then(function (resp) {
                    $("#txtDocumento_Detalle_ValorUnitario_" + documento_idControlProducto).dxNumberBox({ value: resp });

                    if (txt_hgi_Documento_Descuento > 0) {
                        $("#txtDocumento_Detalle_Porcentaje_Des_" + documento_idControlProducto).dxNumberBox({ value: txt_hgi_Documento_Descuento });
                        detalle.IntPorDescuento = txt_hgi_Documento_Descuento;
                    }
                    imagen_de_carga = true;
                });

                break;
            }
        }

        if (LoteExiste == false) {
            var codigo_producto = $('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).val()
            var codigo_talla = "0";
            var codigo_color = "0";

            if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                codigo_talla = $('#txtDocumento_Detalle_Talla_cursor_' + documento_idControlProducto).val();
            }

            if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                codigo_color = $('#txtDocumento_Detalle_Color_cursor_' + documento_idControlProducto).val()
            }

            imagen_de_carga = false;
            SrvLotes.ObtenerExistencia(codigo_producto, Codigo).then(function (resp) {
                if (resp == "no existe" || resp == "no asociado") {

                    if (cant_busquedas_lote == 0) {
                        LoadSwalConfirm('warning', 'Notificacion', 'Lote no existe, ¿Desea crearlo?', 'btn btn-warning', 'Aceptar', 'btn btn-light', 'Cancelar', AbrirModalLoteDocumento, Codigo, CancelarAlertaLote);
                        cant_busquedas_lote++
                    }


                    $('#txtDocumento_Detalle_Lote_cursor_' + documento_idControlProducto).val("");
                    $('#txtDocumento_Detalle_Lote_cursor_' + documento_idControlProducto).focus();
                    imagen_de_carga = true;
                    return false;
                }

                if (resp == "asociado") {
                    imagen_de_carga = false;
                    SrvProductos.ObtenerValorUnitario(txt_hgi_Documento_Bodega, txt_hgi_Documento_Tercero, txt_hgi_Documento_Dependencia, codigo_producto, Codigo, "0", "0", configuracion_transaccion_documento.det_cantidad_minima, txt_hgi_Documento_fecha, txt_hgi_Documento_Transaccion).then(function (resp) {
                        $("#txtDocumento_Detalle_ValorUnitario_" + documento_idControlProducto).dxNumberBox({ value: resp });

                        if (txt_hgi_Documento_Descuento > 0) {
                            $("#txtDocumento_Detalle_Porcentaje_Des_" + documento_idControlProducto).dxNumberBox({ value: txt_hgi_Documento_Descuento });
                            detalle.IntPorDescuento = txt_hgi_Documento_Descuento;
                        }
                        imagen_de_carga = true;
                    });
                }
            });
        }

        return true;
    }

    function CancelarAlertaLote() {
        cant_busquedas_lote = 0;
        $('#txtDocumento_Detalle_Lote_cursor_' + documento_idControlProducto).focus();

    }

    function AbrirModalLoteDocumento(codigo_lote) {
        //cant_busquedas_lote = 0;
        var codigo_producto = $('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).val()
        var fechafab_nuevoLote = new Date();
        var fechavence_nuevoLote = new Date();

        popup_crearlote_documentos.show();

        $("#Producto_NuevoLoteDocumento").dxTextBox({
            label: "Producto",
            readOnly: true,
            value: codigo_producto
        });

        $("#Lote_NuevoLoteDocumento").dxTextBox({
            label: "Lote",
            readOnly: true,
            value: codigo_lote
        });

        $("#FechaFab_NuevoLoteDocumento").dxDateBox({
            label: "Fecha de fabricación",
            value: fechafab_nuevoLote,
            onValueChanged: function (e) {
                fechafab_nuevoLote = e.value
            }
        });

        $("#FechaVence_NuevoLoteDocumento").dxDateBox({
            label: "Fecha de vencimiento",
            value: fechavence_nuevoLote,
            onValueChanged: function (e) {
                fechavence_nuevoLote = e.value
            }
        });

        $("#BtnAceptar_NuevoLoteDocumento").dxButton({
            text: "Aceptar",
            type: "success",
            onClick: function (e) {

                $("#txtDocumento_Detalle_Lote_" + documento_idControlProducto).dxTextBox({ value: "" });

                var ObjNewLote = ({
                    StrProducto: codigo_producto,
                    StrLote: codigo_lote,
                    DatProduccion: fechafab_nuevoLote,
                    DatVencimiento: fechavence_nuevoLote,
                    IntEstado: 1,
                    IntPeso: 1,
                });

                SrvLotes.Guardar(ObjNewLote).then(function (res) {
                    cant_busquedas_lote = 0;
                    popup_crearlote_documentos.hide();
                    $("#txtDocumento_Detalle_Lote_" + documento_idControlProducto).dxTextBox({ value: res.StrLote });
                    DevExpress.ui.notify("Lote creado exitosamente", 'success', 3000);

                    if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Talla_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Color_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie1) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie1_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie2) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie2_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie3) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie3_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_manejadocref) {
                        setTimeout(function () { $('#txtDocumento_Detalle_DocRefD_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if ((configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor != 1)) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Cantidad_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_factor) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Factor_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_capturar_valor_unitario) {
                        setTimeout(function () { $('#txtDocumento_Detalle_ValorUnitario_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_capturar_pordesc) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_capturar_valordesc) {
                        setTimeout(function () { $('#txtDocumento_Detalle_VrDes_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_intfecha1) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Fecha1_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_intfecha2) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Fecha2_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_sucursal) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_ccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_subccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) {
                        setTimeout(function () { $('#txtDocumento_Detalle_VrCosto_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else {
                        setTimeout(function () { $('#txtDocumento_Detalle_Boton_' + documento_idControlProducto).focus(); }, 200);
                    }
                });
            }
        });

        $("#BtnCancelar_NuevoLoteDocumento").dxButton({
            text: "Cancelar",
            type: "normal",
            onClick: function (e) {
                cant_busquedas_lote = 0;
                popup_crearlote_documentos.hide();
                $('#txtDocumento_Detalle_Lote_cursor_' + documento_idControlProducto).focus();
            }
        });

        return true;
    }

    $('#popup_crearlote_documentos').dxScrollView({
        width: '100%',
        height: '100%',
        showScrollbar: 'onScroll',
        direction: 'vertical',
    });

    const popup_crearlote_documentos = $('#popup_crearlote_documentos').dxPopup({
        width: 500,
        height: 270,
        container: '.content-wrapper',
        showTitle: true,
        title: 'Creación de Lotes',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: true,
    }).dxPopup('instance');

});

app.controller('F4TallasController', function F4TallasController($scope, $rootScope, $location, SrvLotes, SrvProductos) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $rootScope.ConsultarTallas = function (producto, lote) {
        imagen_de_carga = false;
        SrvLotes.ObtenerPorProductoLote(producto, lote).then(function (data) {
            imagen_de_carga = true;
            Datos_F4_Tallas = data;

            $("#gridF4Tallas").dxDataGrid({
                dataSource: data,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "IdSeguridad",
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
                onToolbarPreparing: function (e) {
                    setTimeout(function () {
                        $('#gridF4Tallas :input:first').attr('id', 'txtFiltroCodigoTalla_');
                        $('#gridF4Tallas :input:eq(1)').attr('id', 'txtFiltroDescrTalla_');
                        $('#txtFiltroCodigoTalla_').focus();

                        $('#gridF4Tallas :input:first').attr('tabindex', '1000000');
                        $('#gridF4Tallas :input:eq(1)').attr('tabindex', '1000001');


                        $('#txtFiltroCodigoTalla_').keydown(function (event) {
                            if (event.keyCode == 39) {
                                $('#txtFiltroDescrTalla_').focus();
                            }
                            if (event.keyCode == 40) {
                                $('#gridF4Tallas').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF4Tallas tr:eq(2)').focus();
                            }
                        });
                        $('#txtFiltroDescrTalla_').keydown(function (event) {
                            if (event.keyCode == 37) {
                                $('#txtFiltroCodigoTalla_').focus();
                            } if (event.keyCode == 40) {
                                $('#gridF4Tallas').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF4Tallas tr:eq(2)').focus();
                            }
                        });
                    }, 200);
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        Obtener_F4_Talla(CodigoProductoGlobal);
                        cerrarModal('modal_F4_Tallas');

                        if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Color_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_serie) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Serie_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_serie1) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Serie1_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_serie2) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Serie2_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_serie3) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Serie3_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_manejadocref) {
                            setTimeout(function () { $('#txtDocumento_Detalle_DocRefD_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if ((configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor != 1)) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Cantidad_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_factor) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Factor_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_capturar_valor_unitario) {
                            setTimeout(function () { $('#txtDocumento_Detalle_ValorUnitario_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_capturar_pordesc) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_capturar_valordesc) {
                            setTimeout(function () { $('#txtDocumento_Detalle_VrDes_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_intfecha1) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Fecha1_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_intfecha2) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Fecha2_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_sucursal) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_ccosto) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_subccosto) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) {
                            setTimeout(function () { $('#txtDocumento_Detalle_VrCosto_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else {
                            setTimeout(function () { $('#txtDocumento_Detalle_Boton_' + documento_idControlProducto).focus(); }, 200);
                        }
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Tallas").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_Talla(e.key);
                    cerrarModal('modal_F4_Tallas');

                    if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Color_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie1) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie1_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie2) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie2_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie3) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie3_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_manejadocref) {
                        setTimeout(function () { $('#txtDocumento_Detalle_DocRefD_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if ((configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor != 1)) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Cantidad_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_factor) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Factor_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_capturar_valor_unitario) {
                        setTimeout(function () { $('#txtDocumento_Detalle_ValorUnitario_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_capturar_pordesc) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_capturar_valordesc) {
                        setTimeout(function () { $('#txtDocumento_Detalle_VrDes_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_intfecha1) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Fecha1_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_intfecha2) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Fecha2_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_sucursal) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_ccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_subccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) {
                        setTimeout(function () { $('#txtDocumento_Detalle_VrCosto_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else {
                        setTimeout(function () { $('#txtDocumento_Detalle_Boton_' + documento_idControlProducto).focus(); }, 200);
                    }
                },
                columns: [
                    {
                        caption: "Código",
                        dataField: "StrIdTalla"
                    },
                    {
                        caption: "Descripción",
                        dataField: "StrDescripcion"
                    }]
            });


        });
    }

    Obtener_F4_Talla = function (Codigo) {
        return seleccionarTalla(Codigo);
    };

    var cant_busquedas_talla = 0;
    function seleccionarTalla(Codigo) {

        fLen = Datos_F4_Tallas.length;
        var TallaExiste = false;
        for (k = 0; k < fLen; k++) {
            if (Datos_F4_Tallas[k].IdSeguridad == Codigo || Datos_F4_Tallas[k].StrIdTalla == Codigo) {
                $("#txtDocumento_Detalle_Talla_" + documento_idControlProducto).dxTextBox({ value: Datos_F4_Tallas[k].StrIdTalla });

                var codigo_producto = $('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).val();
                var codigo_lote = "0";
                var codigo_talla = $('#txtDocumento_Detalle_Talla_cursor_' + documento_idControlProducto).val();
                var codigo_color = "0";

                if (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                    codigo_lote = $('#txtDocumento_Detalle_Lote_cursor_' + documento_idControlProducto).val()
                }

                TallaExiste = true;

                if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                    if (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                        $rootScope.ConsultarColores(codigo_producto, codigo_lote, codigo_talla);
                    } else {
                        $rootScope.ConsultarColores(codigo_producto, "*", codigo_talla);
                    }
                }

                if (configuracion_transaccion_documento.det_origen_valor_unitario == 3) {
                    imagen_de_carga = false;
                    SrvProductos.ObtenerValorUnitario(txt_hgi_Documento_Bodega, txt_hgi_Documento_Tercero, txt_hgi_Documento_Dependencia, codigo_producto, codigo_lote, Codigo, codigo_color, configuracion_transaccion_documento.det_cantidad_minima, txt_hgi_Documento_fecha, txt_hgi_Documento_Transaccion).then(function (resp) {
                        $("#txtDocumento_Detalle_ValorUnitario_" + documento_idControlProducto).dxNumberBox({ value: resp });
                        imagen_de_carga = true;
                    });
                }
                break;
            }
        }

        if (TallaExiste == false && $("#txtDocumento_Detalle_Talla_" + documento_idControlProducto).dxTextBox("instance").option().value != "") {

            var codigo_producto = $('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).val()
            var codigo_lote = "0";
            var codigo_color = "0";

            if (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                codigo_lote = $('#txtDocumento_Detalle_Lote_cursor_' + documento_idControlProducto).val()
            }

            if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                codigo_color = $('#txtDocumento_Detalle_Color_cursor_' + documento_idControlProducto).val()
            }

            imagen_de_carga = false;
            SrvLotes.ObtenerExistenciaTalla(codigo_producto, codigo_lote, Codigo).then(function (resp) {
                if (resp == "no existe" || resp == "no asociado") {
                    $('#txtDocumento_Detalle_Talla_cursor_' + documento_idControlProducto).focus();
                    DevExpress.ui.notify("Talla no existe.", 'error', 3000);
                    $('#txtDocumento_Detalle_Talla_cursor_' + documento_idControlProducto).val("")
                    imagen_de_carga = true;
                    return false;
                }

                if (resp == "asociado" && (configuracion_transaccion_documento.det_origen_valor_unitario == 3)) {
                    imagen_de_carga = false;
                    SrvProductos.ObtenerValorUnitario(txt_hgi_Documento_Bodega, txt_hgi_Documento_Tercero, txt_hgi_Documento_Dependencia, codigo_producto, codigo_lote, Codigo, codigo_color, configuracion_transaccion_documento.det_cantidad_minima, txt_hgi_Documento_fecha, txt_hgi_Documento_Transaccion).then(function (resp) {
                        $("#txtDocumento_Detalle_ValorUnitario_" + documento_idControlProducto).dxNumberBox({ value: resp });
                        imagen_de_carga = true;
                    });
                }
            });
        }

        return true;
    }

});

app.controller('F4ColoresController', function F4ColoresController($scope, $rootScope, $location, SrvLotes, SrvColores, SrvProductos) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $rootScope.ConsultarColores = function (producto, lote, talla) {

        imagen_de_carga = false;
        SrvLotes.ObtenerPorProductoLoteTalla(producto, lote, talla).then(function (data) {
            imagen_de_carga = true;
            Datos_F4_Colores = data.Datos;

            $("#gridF4Colores").dxDataGrid({
                dataSource: data.Datos,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "IdSeguridad",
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
                onToolbarPreparing: function (e) {
                    setTimeout(function () {
                        $('#gridF4Colores :input:first').attr('id', 'txtFiltroCodigoColor_');
                        $('#gridF4Colores :input:eq(1)').attr('id', 'txtFiltroDescrColor_');
                        $('#txtFiltroCodigoColor_').focus();

                        $('#gridF4Colores :input:first').attr('tabindex', '1000000');
                        $('#gridF4Colores :input:eq(1)').attr('tabindex', '1000001');

                        $('#txtFiltroCodigoColor_').keydown(function (event) {
                            if (event.keyCode == 39) {
                                $('#txtFiltroDescrColor_').focus();
                            }
                            if (event.keyCode == 40) {
                                $('#gridF4Colores').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF4Colores tr:eq(2)').focus();
                            }
                        });
                        $('#txtFiltroDescrColor_').keydown(function (event) {
                            if (event.keyCode == 37) {
                                $('#txtFiltroCodigoColor_').focus();
                            } if (event.keyCode == 40) {
                                $('#gridF4Colores').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF4Colores tr:eq(2)').focus();
                            }
                        });
                    }, 200);
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        Obtener_F4_Color(CodigoProductoGlobal);
                        cerrarModal('modal_F4_Colores');

                        if (configuracion_transaccion_documento.det_mostrar_serie) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Serie_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_serie1) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Serie1_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_serie2) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Serie2_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_serie3) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Serie3_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_manejadocref) {
                            setTimeout(function () { $('#txtDocumento_Detalle_DocRefD_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if ((configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor != 1)) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Cantidad_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_factor) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Factor_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_capturar_valor_unitario) {
                            setTimeout(function () { $('#txtDocumento_Detalle_ValorUnitario_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_capturar_pordesc) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_capturar_valordesc) {
                            setTimeout(function () { $('#txtDocumento_Detalle_VrDes_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_intfecha1) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Fecha1_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_intfecha2) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Fecha2_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_sucursal) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_ccosto) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_subccosto) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) {
                            setTimeout(function () { $('#txtDocumento_Detalle_VrCosto_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else {
                            setTimeout(function () { $('#txtDocumento_Detalle_Boton_' + documento_idControlProducto).focus(); }, 200);
                        }
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Colores").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_Color(e.key);
                    cerrarModal('modal_F4_Colores');

                    if (configuracion_transaccion_documento.det_mostrar_serie) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie1) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie1_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie2) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie2_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie3) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie3_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_manejadocref) {
                        setTimeout(function () { $('#txtDocumento_Detalle_DocRefD_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if ((configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor != 1)) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Cantidad_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_factor) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Factor_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_capturar_valor_unitario) {
                        setTimeout(function () { $('#txtDocumento_Detalle_ValorUnitario_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_capturar_pordesc) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_capturar_valordesc) {
                        setTimeout(function () { $('#txtDocumento_Detalle_VrDes_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_intfecha1) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Fecha1_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_intfecha2) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Fecha2_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_sucursal) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_ccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_subccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) {
                        setTimeout(function () { $('#txtDocumento_Detalle_VrCosto_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else {
                        setTimeout(function () { $('#txtDocumento_Detalle_Boton_' + documento_idControlProducto).focus(); }, 200);
                    }
                },
                columns: [
                    {
                        caption: "Código",
                        dataField: "StrIdColor"
                    },
                    {
                        caption: "Descripción",
                        dataField: "StrDescripcion"
                    },
                    {
                        caption: 'Color',
                        dataField: 'Color',
                        alignment: 'center',
                        allowFiltering: false,
                        allowSorting: false,
                        cellTemplate: colorcelda
                    }
                ]
            });


        });
    }

    var colorcelda = function (container, options) {

        var color = options.data.Color;

        $("<div class='d-inline-flex justify-content-center align-items-center'>")
            .append(
                $("<div title='" + color + "' style='height: 20px; width: 20px; border-radius: 50%; background-color:" + color + ";'>")
            )
            .appendTo(container);
    }

    Obtener_F4_Color = function (Codigo) {
        return seleccionarColor(Codigo);
    };

    var cant_busquedas_color = 0;
    function seleccionarColor(Codigo) {

        fLen = Datos_F4_Colores.length;
        var ColorExiste = false;
        for (j = 0; j < fLen; j++) {
            if (Datos_F4_Colores[j].IdSeguridad == Codigo || Datos_F4_Colores[j].StrIdColor == Codigo) {
                $("#txtDocumento_Detalle_Color_" + documento_idControlProducto).dxTextBox({ value: Datos_F4_Colores[j].StrIdColor });

                var codigo_producto = $('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).val();
                var codigo_lote = "0";
                var codigo_talla = "0";
                var codigo_color = $('#txtDocumento_Detalle_Color_cursor_' + documento_idControlProducto).val();

                if (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                    codigo_lote = $('#txtDocumento_Detalle_Lote_cursor_' + documento_idControlProducto).val();
                }

                if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                    codigo_talla = $('#txtDocumento_Detalle_Talla_cursor_' + documento_idControlProducto).val();
                }

                ColorExiste = true;
                imagen_de_carga = false;
                if (configuracion_transaccion_documento.det_origen_valor_unitario == 3) {
                    imagen_de_carga = false;
                    SrvProductos.ObtenerValorUnitario(txt_hgi_Documento_Bodega, txt_hgi_Documento_Tercero, txt_hgi_Documento_Dependencia, codigo_producto, codigo_lote, codigo_talla, Codigo, configuracion_transaccion_documento.det_cantidad_minima, txt_hgi_Documento_fecha, txt_hgi_Documento_Transaccion).then(function (resp) {
                        $("#txtDocumento_Detalle_ValorUnitario_" + documento_idControlProducto).dxNumberBox({ value: resp });
                        imagen_de_carga = true;
                    });
                }

                break;
            }
        }

        if (ColorExiste == false && $("#txtDocumento_Detalle_Color_" + documento_idControlProducto).dxTextBox("instance").option().value != "") {

            var codigo_producto = $('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).val()
            var codigo_lote = "0";
            var codigo_talla = "0";

            if (configuracion_transaccion_documento.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                codigo_lote = $('#txtDocumento_Detalle_Lote_cursor_' + documento_idControlProducto).val()
            }

            if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                codigo_talla = $('#txtDocumento_Detalle_Talla_cursor_' + documento_idControlProducto).val()
            }

            imagen_de_carga = false;
            SrvLotes.ObtenerExistenciaColor(codigo_producto, codigo_lote, codigo_talla, Codigo).then(function (resp) {
                if (resp == "no existe" || resp == "no asociado") {
                    $('#txtDocumento_Detalle_Color_cursor_' + documento_idControlProducto).focus();
                    DevExpress.ui.notify("Color no existe.", 'error', 3000);
                    $('#txtDocumento_Detalle_Color_cursor_' + documento_idControlProducto).val("")
                    imagen_de_carga = true;
                    return false;
                }

                if (resp == "asociado" && (configuracion_transaccion_documento.det_origen_valor_unitario == 3)) {
                    imagen_de_carga = false;
                    SrvProductos.ObtenerValorUnitario(txt_hgi_Documento_Bodega, txt_hgi_Documento_Tercero, txt_hgi_Documento_Dependencia, codigo_producto, codigo_lote, codigo_talla, Codigo, configuracion_transaccion_documento.det_cantidad_minima, txt_hgi_Documento_fecha, txt_hgi_Documento_Transaccion).then(function (resp) {
                        $("#txtDocumento_Detalle_ValorUnitario_" + documento_idControlProducto).dxNumberBox({ value: resp });
                        imagen_de_carga = true;
                    });
                }
            });
        }

        return true;
    }

});

app.controller('F4FormaPagosDocPosController', function F4FormaPagosDocPosController($scope, $rootScope, $location, SrvFormasPago) {
    $rootScope.ConsultarFormaPagosDocPos = function () {
        imagen_de_carga = false;
        SrvFormasPago.ObtenerActivas().then(function (data) {
            imagen_de_carga = true;
            Datos_F4_FormaPago_DocPos = data;

            $("#gridF4FormaPagos_DocPos").dxDataGrid({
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
                        cerrarModal('modal_F4_FormaPago_DocPos');
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoFormaPagoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4FormaPagos_DocPos").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_FormaPago(e.key);
                    cerrarModal('modal_F4_FormaPago_DocPos');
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
        fLen = Datos_F4_FormaPago_DocPos.length;
        var FormaPagoExiste = false;

        for (i = 0; i < fLen; i++) {
            if (Datos_F4_FormaPago_DocPos[i].Codigo == Codigo) {

                $('#txtDocumentosPagoPos_Detalle_FPago_' + index_pago).dxTextBox({ value: Codigo });

                if (configuracion_transaccion_documento.banco_en_pos) {
                    setTimeout(function () {
                        $('#txtDocumentosPagoPos_Detalle_Banco_cursor_' + index_pago).focus();
                    }, 200);
                } else {
                    setTimeout(function () {
                        $('#txtdocumento_DocRef_pagoPos_DocRef_cursor_' + index_pago).focus();
                    }, 200);
                }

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
                $('#txtDocumentosPagoPos_Detalle_FPago_' + index_pago).dxTextBox({ value: null });

                setTimeout(function () {
                    $('#txtDocumentosPagoPos_Detalle_FPago_cursor_' + index_pago).focus()
                }, 500);

                return false;
            });
        } else {
            cant_busquedas = 0;
        }

        return true;
    }

});

app.controller('F4BancosDocPosController', function F4BancosDocPosController($scope, $rootScope, $location, SrvBancos) {
    $rootScope.ConsultarBancosDocPos = function () {
        imagen_de_carga = false;
        SrvBancos.ObtenerSinPermiso().then(function (data) {
            imagen_de_carga = true;
            Datos_F4_Banco_DocPos = data;

            $("#gridF4Bancos_DocPos").dxDataGrid({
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
                        cerrarModal('modal_F4_Banco_DocPos');
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoBancoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Bancos_DocPos").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_Banco(e.key);
                    cerrarModal('modal_F4_Banco_DocPos');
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
        fLen = Datos_F4_Banco_DocPos.length;
        var BancoExiste = false;

        for (i = 0; i < fLen; i++) {
            if (Datos_F4_Banco_DocPos[i].Codigo == Codigo) {

                $('#txtDocumentosPagoPos_Detalle_Banco_' + index_pago).dxTextBox({ value: Codigo });

                setTimeout(function () {
                    $('#txtdocumento_DocRef_pagoPos_DocRef_cursor_' + index_pago).focus();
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
                $('#txtDocumentosPagoPos_Detalle_Banco_' + index_pago).dxTextBox({ value: null });

                setTimeout(function () {
                    $('#txtDocumentosPagoPos_Detalle_Banco_cursor_' + index_pago).focus()
                }, 500);

                return false;
            });
        } else {
            cant_busquedas = 0;
        }

        return true;
    }

});

app.controller('F5SaldosLotesController', function F5SaldosLotesController($scope, $rootScope, $location, SrvProductos, SrvLotes) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $rootScope.ConsultarSaldosLotes = function (producto) {
        imagen_de_carga = false;
        SrvLotes.ObtenerSaldosLotes(producto, txt_hgi_Documento_Bodega).then(function (data) {
            imagen_de_carga = true;
            Datos_F5_SaldosLotes = data;

            $("#gridF5SaldosLotes").dxDataGrid({
                dataSource: data,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "IdSeguridad",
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
                onToolbarPreparing: function (e) {
                    setTimeout(function () {
                        $('#gridF5SaldosLotes :input:first').attr('id', 'txtFiltroCodigoSaldosLote_');
                        $('#gridF5SaldosLotes :input:eq(1)').attr('id', 'txtFiltroFechaSaldosLote_');
                        $('#txtFiltroCodigoLote_').focus();

                        $('#gridF5SaldosLotes :input:first').attr('tabindex', '1000000');
                        $('#gridF5SaldosLotes :input:eq(1)').attr('tabindex', '1000001');


                        $('#txtFiltroCodigoSaldosLote_').keydown(function (event) {
                            if (event.keyCode == 39) {
                                $('#txtFiltroFechaSaldosLote_').focus();
                            }
                            if (event.keyCode == 40) {
                                $('#gridF5SaldosLotes').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF5SaldosLotes tr:eq(2)').focus();
                            }
                        });
                        $('#txtFiltroFechaSaldosLote_').keydown(function (event) {
                            if (event.keyCode == 37) {
                                $('#txtFiltroCodigoSaldosLote_').focus();
                            } if (event.keyCode == 40) {
                                $('#gridF5SaldosLotes').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF5SaldosLotes tr:eq(2)').focus();
                            }
                        });
                    }, 500);
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        Obtener_F5_SaldosLote(CodigoProductoGlobal);
                        cerrarModal('modal_F5_SaldosLotes');

                        if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Talla_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Color_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_serie) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Serie_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_serie1) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Serie1_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_serie2) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Serie2_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_serie3) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Serie3_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_manejadocref) {
                            setTimeout(function () { $('#txtDocumento_Detalle_DocRefD_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if ((configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor != 1)) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Cantidad_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_factor) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Factor_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_capturar_valor_unitario) {
                            setTimeout(function () { $('#txtDocumento_Detalle_ValorUnitario_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_capturar_pordesc) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_capturar_valordesc) {
                            setTimeout(function () { $('#txtDocumento_Detalle_VrDes_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_intfecha1) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Fecha1_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_intfecha2) {
                            setTimeout(function () { $('#txtDocumento_Detalle_Fecha2_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_sucursal) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_ccosto) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_subccosto) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto).focus(); }, 200);
                        } else if (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) {
                            setTimeout(function () { $('#txtDocumento_Detalle_VrCosto_cursor_' + documento_idControlProducto).focus(); }, 200);
                        } else {
                            setTimeout(function () { $('#txtDocumento_Detalle_Boton_' + documento_idControlProducto).focus(); }, 200);
                        }
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF5SaldosLotes").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F5_SaldosLote(e.key);
                    cerrarModal('modal_F5_SaldosLotes');

                    if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Talla_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Color_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie1) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie1_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie2) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie2_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_serie3) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Serie3_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_manejadocref) {
                        setTimeout(function () { $('#txtDocumento_Detalle_DocRefD_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if ((configuracion_transaccion_documento.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_documento.transaccion_maneja_IntCantidadxFactor != 1)) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Cantidad_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_factor) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Factor_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_capturar_valor_unitario) {
                        setTimeout(function () { $('#txtDocumento_Detalle_ValorUnitario_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_capturar_pordesc) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_capturar_valordesc) {
                        setTimeout(function () { $('#txtDocumento_Detalle_VrDes_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_intfecha1) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Fecha1_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_intfecha2) {
                        setTimeout(function () { $('#txtDocumento_Detalle_Fecha2_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_sucursal) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_ccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_subccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto).focus(); }, 200);
                    } else if (configuracion_transaccion_documento.det_mostrar_costo && configuracion_transaccion_documento.det_capturar_costo) {
                        setTimeout(function () { $('#txtDocumento_Detalle_VrCosto_cursor_' + documento_idControlProducto).focus(); }, 200);
                    } else {
                        setTimeout(function () { $('#txtDocumento_Detalle_Boton_' + documento_idControlProducto).focus(); }, 200);
                    }
                },
                columns: [
                    {
                        caption: "Codigo",
                        dataField: "StrLote"
                    },
                    {
                        caption: (!Valores_Defecto.IntFechaLote) ? "Fecha de Producción" : "Fecha de Vencimiento",
                        dataField: (!Valores_Defecto.IntFechaLote) ? "DatProduccion" : "DatVencimiento",
                        dataType: 'date',
                        format: "yyyy-MM-dd",
                        sortOrder: "asc"
                    },
                    {
                        caption: "Bodega",
                        dataField: "IntBodega"
                    },
                    {
                        caption: "Saldo",
                        dataField: "IntCantidadFinal"
                    },
                ]
            });

        });
    }

    //Proceso que gestiona el producto seleccionado
    Obtener_F5_SaldosLote = function (Codigo) {
        return seleccionarLote(Codigo);
    };

    var cant_busquedas_lote = 0;
    function seleccionarLote(Codigo) {

        fLen = Datos_F5_SaldosLotes.length;

        var LoteExiste = false;
        for (n = 0; n < fLen; n++) {
            if (Datos_F5_SaldosLotes[n].IdSeguridad == Codigo || Datos_F5_SaldosLotes[n].StrLote == Codigo) {
                $("#txtDocumento_Detalle_Lote_" + documento_idControlProducto).dxTextBox({ value: Datos_F5_SaldosLotes[n].StrLote });

                var codigo_producto = $('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).val()
                var codigo_lote = $('#txtDocumento_Detalle_Lote_cursor_' + documento_idControlProducto).val()
                var codigo_talla = "0";
                var codigo_color = "0";

                LoteExiste = true;
                //$rootScope.validaExistenciaLotes(codigo_producto, documento_idControlProducto, codigo_lote, codigo_talla, codigo_color, false);

                if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                    $rootScope.ConsultarTallas(codigo_producto, codigo_lote);
                }

                if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                    $rootScope.ConsultarColores(codigo_producto, codigo_lote, "*");
                }


                break;
            }
        }

        if (LoteExiste == false) {

            var codigo_producto = $('#txtDocumento_Detalle_Producto_cursor_' + documento_idControlProducto).val()
            var codigo_talla = "0";
            var codigo_color = "0";

            if (configuracion_transaccion_documento.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                codigo_talla = $('#txtDocumento_Detalle_Talla_cursor_' + documento_idControlProducto).val();
            }

            if (configuracion_transaccion_documento.det_mostrar_color && Valores_Defecto.IntInvColor) {
                codigo_color = $('#txtDocumento_Detalle_Color_cursor_' + documento_idControlProducto).val()
            }

            imagen_de_carga = false;
            SrvLotes.ObtenerExistencia(codigo_producto, Codigo).then(function (resp) {
                if (resp == "no existe" || resp == "no asociado") {

                    //$('#txtDocumento_Detalle_Lote_cursor_' + documento_idControlProducto).focus();
                    if (cant_busquedas_lote == 0) {
                        LoadSwalConfirm('warning', 'Notificacion', 'Lote no existe, ¿Desea crearlo?', 'btn btn-warning', 'Aceptar', 'btn btn-light', 'Cancelar', AbrirModalLoteDocumento, Codigo, CancelarAlertaLote);
                        cant_busquedas_lote++
                    }


                    $('#txtDocumento_Detalle_Lote_cursor_' + documento_idControlProducto).val("")
                    imagen_de_carga = true;
                    return false;
                }

                if (resp == "asociado" && (configuracion_transaccion_documento.det_origen_valor_unitario == 3)) {
                    imagen_de_carga = false;
                    SrvLotes.PrecioLoteProducto(codigo_producto, Codigo, codigo_talla, codigo_color).then(function (resp) {
                        $("#txtDocumento_Detalle_ValorUnitario_" + documento_idControlProducto).dxNumberBox({ value: resp });
                        imagen_de_carga = true;
                    })
                }
            });
        }

        return true;
    }

});

$(window).focus(function (e) {
    try {

        var selectedTab = $('#TabsMenu').dxTabPanel('instance').option('selectedItem').Permiso;

        if (Documento_impreso && (selectedTab == "2310211" || selectedTab == "2640211")) {
            $("#wait2").show();
            setTimeout(function () {
                angular.element('#DocumentosGestionController').scope().ConsultarDocumentoCtrl();
                Documento_impreso = false;
                $("#wait2").hide();
            }, 4000);

        }
    } catch (e) {
        $("#wait2").hide();
    }
});

//Tecla Enter Transacciones
function TeclaEnterDocumentoTransacciones() {

    angular.element('#DocumentosGestionController').scope().TeclaEnterDocumentoTransaccionesCtrl(txt_hgi_Documento_Transaccion, txt_hgi_Documento);
}

function TeclaEnterDocumentoTransaccionesPedidos() {

    angular.element('#DocumentosGestionController').scope().TeclaEnterDocumentoTransaccionesPedidosCtrl(txt_hgi_Documento_Transaccion_Pedido);
}

function TeclaEnterDocumentoTransaccionesCarga() {

    angular.element('#DocumentosGestionController').scope().TeclaEnterDocumentoTransaccionesCargaCtrl(txt_hgi_Documento_Transaccion);
}



////Tecla Enter Tercero
//function TeclaEnterDocumentoTerceros() {
//	angular.element('#DocumentosGestionController').scope().TeclaEnterDocumentoTercerosCtrl(txt_hgi_Documento_Tercero);
//}

//Tecla Enter Bodega
function TeclaEnterDocumentoVendedor() {
    angular.element('#DocumentosGestionController').scope().TeclaEnterDocumentoVendedorCtrl(txt_hgi_Documento_Vendedor);
}

//Tecla Enter Bodega
function TeclaEnterDocumentoBodega() {
    angular.element('#DocumentosGestionController').scope().TeclaEnterDocumentoBodegaCtrl(txt_hgi_Documento_Bodega);
}
//Tecla Enter Bodega_D
function TeclaEnterDocumentoBodega_D() {
    angular.element('#DocumentosGestionController').scope().TeclaEnterDocumentoBodega_DCtrl(txt_hgi_Documento_Bodega_D);
}
//Tecla Enter Transacciones
function TeclaEnterDocumentoPedido() {
    angular.element('#DocumentosGestionController').scope().TeclaEnterDocumentoPedidoCtrl(txt_hgi_Documento_Pedido);
}

//Tecla Enter Transaccion Aux
function TeclaEnterDocumentoTransaccionAux() {
    angular.element('#DocumentosGestionController').scope().TeclaEnterDocumentoTransaccionAuxCtrl(txt_hgi_Documento_transaccion_ref);
}

function TeclaEnterDocumentoMoneda() {
    angular.element('#DocumentosGestionController').scope().TeclaEnterDocumentoMonedaCtrl(txt_hgi_Documento_Moneda);
}

//TeclaEnterDocumentoSucursal
function TeclaEnterDocumentoSucursal() {
    angular.element('#DocumentosGestionController').scope().TeclaEnterDocumentoSucursalCtrl(txt_hgi_Documento_Sucursal);
}

function TeclaEnterCboDocumentoClase() {
    angular.element('#DocumentosGestionController').scope().TeclaEnterCboDocumentoClaseCtrl(txt_hgi_Documento_CboDocumentoClase);
}

function TeclaEnterDocumentoCcosto() {
    angular.element('#DocumentosGestionController').scope().TeclaEnterDocumentoCcostoCtrl(txt_hgi_Documento_Ccosto);
}

function TeclaEnterDocumentoSubCcosto() {
    angular.element('#DocumentosGestionController').scope().TeclaEnterDocumentoSubCcostoCtrl(txt_hgi_Documento_SubCcosto);
}

function TeclaEnterDocumentoNotasDIAN() {
    angular.element('#DocumentosGestionController').scope().TeclaEnterDocumentoNotasDIANCtrl(txt_hgi_Documento_NotasDIAN);
}

function TeclaEnterDocumentoFormasPagoDIAN() {
    angular.element('#DocumentosGestionController').scope().TeclaEnterDocumentoFormasPagoDIANCtrl(txt_hgi_Documento_FormasPagoDIAN);
}


function TeclaEnterDocumento_Cpto_Doc_Adicional() {
    angular.element('#DocumentosGestionController').scope().TeclaEnterDocumento_Cpto_Doc_AdicionalCtrl(txt_filtro_Documento_Cpto_Doc_Adicional);
}

//Carga nuevo Producto
function CrearNuevoDetalle(data) {
    consecutivoProducto = 0;
    if (data != "") {
        data.forEach(function (d) {
            d.StrProducto = "";
            d.StrDescripcion = "";
            d.IntGratis = 0;
            d.IntBienCubierto = 0;
            //d.IntCantidad = (configuracion_transaccion_documento.det_asume_cantidad == 0) ? 0 : (configuracion_transaccion_documento.det_cantidad_minima == 0) ? 1 : configuracion_transaccion_documento.det_cantidad_minima;
            d.IntCantidad = 0;
            d.IntValorUnitario = 0;
            d.IntValorUnitarioSin = 0;
            d.IntValorTotal = 0;
            d.IntValorIva = 0;
            d.IdSeguridad = "";
            d.IntValorDescuento = 0;
            d.IntVrImpuesto1 = 0;
            d.IntVrImpuesto2 = 0;
            d.IntPorDescuento = 0;
            d.CantidadMaxima = 0;
            d.StrSucursal = "0";
            d.StrCCosto = "0";
            d.StrSubCCosto = "0";
            d.IntValorImpPlastico = 0;
            d.StrLote = "";
            d.StrTalla = "";
            d.StrColor = "";
            d.IntFactor = 1;
            d.StrSerie = "0";
            d.StrSerie1 = "0";
            d.StrSerie2 = "0";
            d.StrSerie3 = "0";
            d.IntDocRefD = 0;
            d.DatFecha1 = "";
            d.DatFecha2 = "";
            d.IntValorCosto = 0;

            Documentos = d;
            AlmacenDocumentos.push([{ type: "insert", data: Documentos }]);
        });
    }
}

function GuardarDocumentoDetalle(detalle, id) {
    $("#txtDocumento_Detalle_Boton_" + id).trigger("dxclick");
}


//Actualizar Detalle fuera del controlador
function ActualizarDocumentoDetalle(detalle, id) {
    $("#txtDocumento_Detalle_Boton_" + id).trigger("dxclick");
}

function AbrirModalDocumentoDetalleProductos(control, tipo) {
    //Asignamos el nombre del control que esta solicitando la busqueda del producto
    documento_idControlProducto = control;

    if (event.keyCode == "115" || tipo == "Boton") {

        //Obtener_F4_Prodcuto(0);
        abrirModal("modal_F4_Productos");

        $("#gridF4Productos").dxDataGrid({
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

        var txtconId = $('#txtFiltroCodigo_F4Producto');
        if (txtconId.length == 0) {
            $('#gridF4Productos :input:first').attr('id', 'txtFiltroCodigo_F4Producto');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4Productos :input:first').attr('id', 'txtFiltroCodigo_');
        $('#gridF4Productos :input:eq(1)').attr('id', 'txtFiltroDescripcion_');
        $('#gridF4Productos :input:eq(1)').focus();

        $('#gridF4Productos :input:first').attr('tabindex', '1000000');
        $('#gridF4Productos :input:eq(1)').attr('tabindex', '1000001');

        $('#txtFiltroCodigo_').attr('title', 'Para buscar por la descripción presione la tecla enter o la tecla Tab');

        $('#txtFiltroCodigo_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescripcion_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Productos').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Productos tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescripcion_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigo_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4Productos').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Productos tr:eq(2)').focus();
            }
        });
        $('#txtFiltroCodigo_').focus(function () {
            $('#gridF4Productos').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescripcion_').focus(function () {
            $('#gridF4Productos').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4Productos').dxDataGrid("instance").clearFilter();


    }
}

function AbrirModalDocumentoSaldosLotes(control, tipo) {
    //Asignamos el nombre del control que esta solicitando la busqueda del producto
    documento_idControlProducto = control;

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    if (event.keyCode == "116" || tipo == "Boton") {

        abrirModal("modal_F5_SaldosLotes");

        $("#gridF5SaldosLotes").dxDataGrid({
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "IdSeguridad",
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
                    dataField: "StrLote"
                },
                {
                    caption: (!Valores_Defecto.IntFechaLote) ? "Fecha de Producción" : "Fecha de Vencimiento",
                    dataField: (!Valores_Defecto.IntFechaLote) ? "DatProduccion" : "DatVencimiento",
                    dataType: 'date',
                    format: "yyyy-MM-dd",
                    sortOrder: "asc"
                },
                {
                    caption: "Bodega",
                    dataField: "IntBodega"
                },
                {
                    caption: "Saldo",
                    dataField: "IntCantidadFinal"
                },
            ]
        });

        var txtconId = $('#txtFiltroCodigo_F5SaldosLote');
        if (txtconId.length == 0) {
            $('#gridF5SaldosLotes :input:first').attr('id', 'txtFiltroCodigo_F5SaldosLote');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF5SaldosLotes :input:first').attr('id', 'txtFiltroCodigoSaldosLote_');
        $('#gridF5SaldosLotes :input:eq(1)').attr('id', 'txtFiltroFechaSaldosLote_');
        $('#txtFiltroCodigoSaldosLote_').focus();

        $('#gridF5SaldosLotes :input:first').attr('tabindex', '1000000');
        $('#gridF5SaldosLotes :input:eq(1)').attr('tabindex', '1000001');


        $('#txtFiltroCodigoSaldosLote_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroFechaSaldosLote_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF5SaldosLotes').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF5SaldosLotes tr:eq(2)').focus();
            }
        });
        $('#txtFiltroFechaSaldosLote_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoSaldosLote_').focus();
            } if (event.keyCode == 40) {
                $('#gridF5SaldosLotes').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF5SaldosLotes tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoSaldosLote_').focus(function () {
            $('#gridF5SaldosLotes').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroFechaSaldosLote_').focus(function () {
            $('#gridF5SaldosLotes').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF5SaldosLotes').dxDataGrid("instance").clearFilter();

    }
}

function AbrirModalDocumentoLotes(control, tipo) {
    //Asignamos el nombre del control que esta solicitando la busqueda del producto
    documento_idControlProducto = control;

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModal("modal_F4_Lotes");

        $("#gridF4Lotes").dxDataGrid({
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "IdSeguridad",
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
                    caption: "Codigo",
                    dataField: "StrLote"
                },
                {
                    caption: (!Valores_Defecto.IntFechaLote) ? "Fecha de Producción" : "Fecha de Vencimiento",
                    dataField: (!Valores_Defecto.IntFechaLote) ? "DatProduccion" : "DatVencimiento",
                    dataType: 'date',
                    format: "yyyy-MM-dd",
                    sortOrder: "asc"
                }
            ]
        });

        var txtconId = $('#txtFiltroCodigo_F4Lote');
        if (txtconId.length == 0) {
            $('#gridF4Lotes :input:first').attr('id', 'txtFiltroCodigo_F4Lote');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        //$('#gridF4Lotes :input:eq(1)').focus();
        $('#gridF4Lotes :input:first').attr('id', 'txtFiltroCodigoLote_');
        $('#gridF4Lotes :input:eq(1)').attr('id', 'txtFiltroFechaLote_');
        $('#txtFiltroCodigoLote_').focus();

        $('#gridF4Lotes :input:first').attr('tabindex', '1000000');
        $('#gridF4Lotes :input:eq(1)').attr('tabindex', '1000001');


        $('#txtFiltroCodigoLote_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroFechaLote_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Lotes').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Lotes tr:eq(2)').focus();
            }
        });
        $('#txtFiltroFechaLote_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoLote_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4Lotes').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Lotes tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoLote_').focus(function () {
            $('#gridF4Lotes').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroFechaLote_').focus(function () {
            $('#gridF4Lotes').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4Lotes').dxDataGrid("instance").clearFilter();


    }
}

function AbrirModalDocumentoTallas(control, tipo) {
    //Asignamos el nombre del control que esta solicitando la busqueda del producto
    documento_idControlProducto = control;

    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModal("modal_F4_Tallas");

        $("#gridF4Tallas").dxDataGrid({
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "IdSeguridad",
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
                    dataField: "StrIdTalla"
                },
                {
                    caption: "Descripción",
                    dataField: "StrDescripcion"
                }]
        });

        var txtconId = $('#txtFiltroCodigo_F4Talla');
        if (txtconId.length == 0) {
            $('#gridF4Tallas :input:first').attr('id', 'txtFiltroCodigo_F4Talla');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4Tallas :input:first').attr('id', 'txtFiltroCodigoTalla_');
        $('#gridF4Tallas :input:first').attr('tabindex', '1000000');
        $('#gridF4Tallas :input:eq(1)').attr('tabindex', '1000001');
        $('#gridF4Tallas :input:eq(1)').attr('id', 'txtFiltroDescrTalla_');


        $('#txtFiltroCodigoTalla_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrTalla_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Tallas').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Tallas tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrTalla_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoTalla_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4Tallas').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Tallas tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoTalla_').focus(function () {
            $('#gridF4Tallas').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrTalla_').focus(function () {
            $('#gridF4Tallas').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4Tallas').dxDataGrid("instance").clearFilter();


    }
}

function AbrirModalDocumentoColores(control, tipo) {
    //Asignamos el nombre del control que esta solicitando la busqueda del producto
    documento_idControlProducto = control;

    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModal("modal_F4_Colores");

        $("#gridF4Colores").dxDataGrid({
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "IdSeguridad",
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
                    dataField: "StrIdColor"
                },
                {
                    caption: "Descripción",
                    dataField: "StrDescripcion"
                },
                {
                    caption: 'Color',
                    dataField: 'Color',
                    alignment: 'center',
                    allowFiltering: false,
                    allowSorting: false,
                }
            ]
        });

        var txtconId = $('#txtFiltroCodigo_F4Color');
        if (txtconId.length == 0) {
            $('#gridF4Colores:input:first').attr('id', 'txtFiltroCodigo_F4Color');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4Colores :input:first').attr('id', 'txtFiltroCodigoColor_');
        $('#gridF4Colores :input:first').attr('tabindex', '1000000');
        $('#gridF4Colores :input:eq(1)').attr('tabindex', '1000001');
        $('#gridF4Colores :input:eq(1)').attr('id', 'txtFiltroDescrColor_');


        $('#txtFiltroCodigoColor_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrColor_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Colores').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Colores tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrColor_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoColor_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4Colores').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Colores tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoColor_').focus(function () {
            $('#gridF4Colores').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrColor_').focus(function () {
            $('#gridF4Colores').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4Colores').dxDataGrid("instance").clearFilter();


    }
}

function AbrirModalPagosFormaPagosPos(control, tipo) {

    index_pago = control;
    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModalNew("modal_F4_FormaPago_DocPos");

        $("#gridF4FormaPagos_DocPos").dxDataGrid({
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

        var txtconId = $('#txtFiltroCodigo_F4FormaPago_DocPos');
        if (txtconId.length == 0) {
            $('#gridF4FormaPagos_DocPos :input:first').attr('id', 'txtFiltroCodigo_F4FormaPago_DocPos');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4FormaPagos_DocPos :input:first').attr('id', 'txtFiltroCodigoFormaPago_DocPos_');
        $('#gridF4FormaPagos_DocPos :input:eq(1)').attr('id', 'txtFiltroDescrFormaPago_DocPos_');
        $('#txtFiltroCodigoFormaPago_DocPos_').focus();

        $('#gridF4FormaPagos_DocPos :input:first').attr('tabindex', '1000000');
        $('#gridF4FormaPagos_DocPos :input:eq(1)').attr('tabindex', '1000001');


        $('#txtFiltroCodigoFormaPago_DocPos_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrFormaPago_DocPos_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4FormaPagos_DocPos').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4FormaPagos_DocPos tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrFormaPago_DocPos_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoFormaPago_DocPos_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4FormaPagos_DocPos').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4FormaPagos_DocPos tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoFormaPago_DocPos_').focus(function () {
            $('#gridF4FormaPagos_DocPos').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrFormaPago_DocPos_').focus(function () {
            $('#gridF4FormaPagos_DocPos').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4FormaPagos_DocPos').dxDataGrid("instance").clearFilter();
    }
}

function AbrirModalPagosBancosPos(control, tipo) {

    index_pago = control;
    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModalNew("modal_F4_Banco_DocPos");

        $("#gridF4Bancos_DocPos").dxDataGrid({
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

        var txtconId = $('#txtFiltroCodigo_F4Banco_DocPos');
        if (txtconId.length == 0) {
            $('#gridF4Bancos_DocPos :input:first').attr('id', 'txtFiltroCodigo_F4Banco_DocPos');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4Bancos_DocPos :input:first').attr('id', 'txtFiltroCodigoBanco_DocPos_');
        $('#gridF4Bancos_DocPos :input:eq(1)').attr('id', 'txtFiltroDescrBanco_DocPos_');
        $('#txtFiltroCodigoBanco_DocPos_').focus();

        $('#gridF4Bancos_DocPos :input:first').attr('tabindex', '1000000');
        $('#gridF4Bancos_DocPos :input:eq(1)').attr('tabindex', '1000001');


        $('#txtFiltroCodigoBanco_DocPos_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrBanco_DocPos_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Bancos_DocPos').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Bancos_DocPos tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrBanco_DocPos_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoBanco_DocPos_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Bancos_DocPos').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Bancos_DocPos tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoBanco_DocPos_').focus(function () {
            $('#gridF4Bancos_DocPos').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrBanco_DocPos_').focus(function () {
            $('#gridF4Bancos_DocPos').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4Bancos_DocPos').dxDataGrid("instance").clearFilter();
    }
}

//************Validaciones
//Tecla Enter Producto
function ValidarCodigo(indice) {
    documento_idControlProducto = indice;
    var Producto = $('#txtDocumento_Detalle_Producto_cursor_' + indice).val();
    $('#txtDocumento_Detalle_Descripcion_' + indice).text("");
    if (Producto != undefined && Producto != "") {
        Obtener_F4_Prodcuto(Producto);
    }
}

function ValidarCodigoLote(indice) {
    documento_idControlProducto = indice;
    var Lote = $('#txtDocumento_Detalle_Lote_cursor_' + indice).val();
    if (Lote != undefined && Lote != "") {
        Obtener_F4_Lote(Lote);
    }
}

function ValidarCodigoTalla(indice) {
    documento_idControlProducto = indice;
    var Talla = $('#txtDocumento_Detalle_Talla_cursor_' + indice).val();
    if (Talla != undefined && Talla != "") {
        Obtener_F4_Talla(Talla);
    }
}

function ValidarCodigoColor(indice) {
    documento_idControlProducto = indice;
    var Color = $('#txtDocumento_Detalle_Color_cursor_' + indice).val();
    if (Color != undefined && Color != "") {
        Obtener_F4_Color(Color);
    }
}

function ValidarFormaPago(indice) {
    index_pago = indice
    var FormaPago = $('#txtDocumentosPagoPos_Detalle_FPago_cursor_' + indice).val();
    if (FormaPago != undefined && FormaPago != "") {
        Obtener_F4_FormaPago(FormaPago)
    }
}

function ValidarBanco(indice) {
    index_pago = indice
    var Banco = $('#txtDocumentosPagoPos_Detalle_Banco_cursor_' + indice).val();
    if (Banco != undefined && Banco != "") {
        Obtener_F4_Banco(Banco)
    }
}

function Detalle_Pendiente_Por_Actualizar(index) {
    $("#txtDocumento_Detalle_Boton_" + index).show();
    $("#txtDocumento_Detalle_Boton_" + index).dxButton({ accessKey: "si" });
    //$("#txtDocumento_Detalle_Boton_" + index).dxButton({ visible: true });
}

function Detalle_Documento_actualizado(index) {
    $("#txtDocumento_Detalle_Boton_" + index).hide();
    $("#txtDocumento_Detalle_Boton_" + index).dxButton({ accessKey: "no" });
    //$("#txtDocumento_Detalle_Boton_" + index).dxButton({ visible: false });
}

var datos_totales_manuales = [
    { Codigo: 0, Descripcion: 'A', },
    { Codigo: 1, Descripcion: 'M', },
    { Codigo: 2, Descripcion: 'NB', },
];


function Documento_TeclaEnterTerceroTipoPersona() {
    angular.element('#DocumentosGestionController').scope().Documento_TeclaEnterTerceroTipoPersonaCtrl(Datos_Tercero_TipoPersona_Doc);
}


/**
 * Funciones para configurar listas en la vista Documentos
 */
// GENERAL
// Lista Transacciones
function Set_Documento_Transaccion(IntTransaccion) {
    $('#Documento_Transaccion').dxLookup({ value: IntTransaccion });
}
function Actualiza_TabIndex_Documento_Transaccion(index) {
    $("#Documento_Transaccion").dxLookup({ tabIndex: index });
}

// Lista Terceros
function Desbloquear_Documento_Tercero() {
    $('#Documento_Tercero').dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_Tercero() {
    $('#Documento_Tercero').dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_Tercero(index) {
    $("#Documento_Tercero").dxLookup({ tabIndex: index });
}
function Set_Documento_Tercero(Tercero) {
    $('#Documento_Tercero').dxLookup({ value: Tercero });
}

// Lista Dependencias
function Desbloquear_Documento_Dependencia() {
    $('#Documento_Dependencia').dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_Dependencia() {
    $('#Documento_Dependencia').dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_Dependencia(index) {
    $("#Documento_Dependencia").dxLookup({ tabIndex: index });
}
function Set_Documento_Dependencia(Dependencia) {
    $('#Documento_Dependencia').dxLookup({ value: Dependencia });
}

// Lista Vendedores
function Desbloquear_Documento_Vendedor() {
    $("#Documento_Vendedor").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_Vendedor() {
    $("#Documento_Vendedor").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_Vendedor(index) {
    $("#Documento_Vendedor").dxLookup({ tabIndex: index });
}
function Set_Documento_Vendedor(Vendedor) {
    $("#Documento_Vendedor").dxLookup({ value: Vendedor });
}

// Lista Bodegas
function Desbloquear_Documento_Bodega() {
    $("#Documento_Bodega").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_Bodega() {
    $("#Documento_Bodega").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_Bodega(index) {
    $("#Documento_Bodega").dxLookup({ tabIndex: index });
}
function Set_Documento_Bodega(Bodega) {
    $("#Documento_Bodega").dxLookup({ value: Bodega });
}

// Lista BodegasD
function Desbloquear_Documento_Bodega_D() {
    $("#Documento_Bodega_D").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_Bodega_D() {
    $("#Documento_Bodega_D").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_Bodega_D(index) {
    $("#Documento_Bodega_D").dxLookup({ tabIndex: index });
}
function Set_Documento_Bodega_D(BodegaD) {
    $("#Documento_Bodega_D").dxLookup({ value: BodegaD });
}

// Documento de referencia
function mostrar_documento_referencia(habilitar_doc_referencia) {
    $("#txtDocumento_Referencia").dxNumberBox({ disabled: habilitar_doc_referencia, visible: !habilitar_doc_referencia });
}

// Fecha de vencimiento
function mostrar_documento_fecha_vence(mostrar_fecha_vence) {
    $("#txtDocumento_Fecha_Vence").dxDateBox({ visible: mostrar_fecha_vence });
}

// Lista Transacciones Referencia
function Desbloquear_Documento_transaccion_ref() {
    $("#Documento_transaccion_ref").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_transaccion_ref() {
    $("#Documento_transaccion_ref").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_transaccion_ref(index) {
    $("#Documento_transaccion_ref").dxLookup({ tabIndex: index });
}
function Set_Documento_transaccion_ref(transaccion_ref) {
    $("#Documento_transaccion_ref").dxLookup({ value: transaccion_ref });
}

// Descuento
function mostrar_documento_descuento(mostrar_descuento) {
    $("#txtDocumento_Descuento").dxNumberBox({ disabled: mostrar_descuento, visible: !mostrar_descuento });
}

// Lista Clases
function Desbloquear_Documento_CboDocumentoClase() {
    $("#Documento_CboDocumentoClase").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_CboDocumentoClase() {
    $("#Documento_CboDocumentoClase").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_CboDocumentoClase(index) {
    $("#Documento_CboDocumentoClase").dxLookup({ tabIndex: index });
}
function Set_Documento_CboDocumentoClase(clase) {
    $("#Documento_CboDocumentoClase").dxLookup({ value: clase });
}

// Fecha
function mostrar_documento_fecha(habilitar_fecha_doc) {
    $("#txtDocumento_Fecha").dxDateBox({ disabled: habilitar_fecha_doc, visible: !habilitar_fecha_doc, });
}

// Lista Formas de pago
function Desbloquear_Documento_FormasPagoDIAN() {
    $("#Documento_FormasPagoDIAN").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_FormasPagoDIAN() {
    $("#Documento_FormasPagoDIAN").dxLookup({ disabled: true, visible: false }).dxValidator({ validationRules: [] });
}
function Actualiza_TabIndex_Documento_FormasPagoDIAN(index) {
    $("#Documento_FormasPagoDIAN").dxLookup({ tabIndex: index });
}
function Set_Documento_FormasPagoDIAN(FormaPagoDIAN) {
    $("#Documento_FormasPagoDIAN").dxLookup({ value: FormaPagoDIAN });
}

// Plazo
function mostrar_documento_plazo(mostrar_plazo) {
    $("#txtDocumento_Plazo").dxNumberBox({ disabled: mostrar_plazo, visible: !mostrar_plazo });
}

// Cartera
function mostrar_documento_cartera(deshabilitar) {
    //$("#txtDocumento_Cartera").dxCheckBox({ disabled: mostrar_cartera, visible: !mostrar_cartera });
    $("#txtDocumento_Cartera").dxCheckBox({ disabled: deshabilitar, tabIndex: -1 });
}

// UBICACIÓN
// Lista Sucursales
function Desbloquear_Documento_Sucursal() {
    $("#Documento_Sucursal").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_Sucursal() {
    $("#Documento_Sucursal").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_Sucursal(index) {
    $("#Documento_Sucursal").dxLookup({ tabIndex: index });
}
function Set_Documento_Sucursal(Sucursal) {
    $("#Documento_Sucursal").dxLookup({ value: Sucursal });
}

// Lista Centros de Costo
function Desbloquear_Documento_Ccosto() {
    $("#Documento_Ccosto").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_Ccosto() {
    $("#Documento_Ccosto").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_Ccosto(index) {
    $("#Documento_Ccosto").dxLookup({ tabIndex: index });
}
function Set_Documento_Ccosto(Ccosto) {
    $("#Documento_Ccosto").dxLookup({ value: Ccosto });
}

// Lista Subcentros de Costo
function Desbloquear_Documento_SubCcosto() {
    $("#Documento_SubCcosto").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_SubCcosto() {
    $("#Documento_SubCcosto").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_SubCcosto(index) {
    $("#Documento_SubCcosto").dxLookup({ tabIndex: index });
}
function Set_Documento_SubCcosto(SubCcosto) {
    $("#Documento_SubCcosto").dxLookup({ value: SubCcosto });
}

// Lista Monedas
function Desbloquear_Documento_Moneda() {
    $("#Documento_Moneda").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_Moneda() {
    $("#Documento_Moneda").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_Moneda(index) {
    $("#Documento_Moneda").dxLookup({ tabIndex: index });
}
function Set_Documento_Moneda(Moneda) {
    $("#Documento_Moneda").dxLookup({ value: Moneda });
}

// Lista Notas DIAN
function Desbloquear_Documento_NotasDIAN() {
    $("#Documento_NotasDIAN").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_NotasDIAN() {
    $("#Documento_NotasDIAN").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_NotasDIAN(index) {
    $("#Documento_NotasDIAN").dxLookup({ tabIndex: index });
}
function Set_Documento_NotasDIAN(NotasDIAN) {
    $("#Documento_NotasDIAN").dxLookup({ value: NotasDIAN.toString() });
}
function Actualiza_Maestro_Documento_NotasDIAN(listaNotasDIAN) {
    $("#Documento_NotasDIAN").dxLookup({ dataSource: listaNotasDIAN });
}

// Referencia 1
function mostrar_documento_referencia1(mostrar_referencia_1) {
    $("#txtDocumento_Referencia1").dxTextBox({ disabled: mostrar_referencia_1, visible: !mostrar_referencia_1 });
}

// Lista Pedidos
function Desbloquear_Documento_Pedido() {
    $("#Documento_Pedido").dxLookup({ disabled: false, visible: true });
    //$("#Documento_Pedido").dxLookup({ disabled: false });
}
function Bloquear_Documento_Pedido() {
    $("#Documento_Pedido").dxLookup({ disabled: true, visible: false });
    //$("#Documento_Pedido").dxLookup({ disabled: true });
}
function Actualiza_TabIndex_Documento_Pedido(index) {
    $("#Documento_Pedido").dxLookup({ tabIndex: index });
}
function Set_Documento_Pedido(Pedido) {
    $("#Documento_Pedido").dxLookup({ value: "" });
    $("#Documento_Pedido > div.dx-lookup-field-wrapper > div.dx-lookup-field").text(Pedido);
}
function Actualiza_Maestro_Documento_Pedido(listaPedidos) {
    $("#Documento_Pedido").dxLookup({ dataSource: listaPedidos });
}

// Lista Conceptos documento adicional
function Desbloquear_Documento_Cpto_Doc_Adicional() {
    $("#Documento_Cpto_Doc_Adicional").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_Cpto_Doc_Adicional() {
    $("#Documento_Cpto_Doc_Adicional").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_Cpto_Doc_Adicional(index) {
    $("#Documento_Cpto_Doc_Adicional").dxLookup({ tabIndex: index });
}
function Set_Documento_Cpto_Doc_Adicional(ConceptoDocAdicional) {
    $("#Documento_Cpto_Doc_Adicional").dxLookup({ value: ConceptoDocAdicional });
}
//function Actualiza_Maestro_Documento_Cpto_Doc_Adicional(listaConceptos) {
//    $("#Documento_Cpto_Doc_Adicional").dxLookup({ dataSource: listaConceptos });
//}

// Fecha 1
function mostrar_documento_fecha1(mostrar_fecha1) {
    $("#txtDocumento_Fecha1").dxDateBox({ disabled: mostrar_fecha1, visible: !mostrar_fecha1 });
}

// Fecha 2
function mostrar_documento_fecha2(mostrar_fecha2) {
    $("#txtDocumento_Fecha2").dxDateBox({ disabled: mostrar_fecha2, visible: !mostrar_fecha2 });
}

// Fecha 3
function mostrar_documento_fecha3(mostrar_fecha3) {
    $("#txtDocumento_Fecha3").dxDateBox({ disabled: mostrar_fecha3, visible: !mostrar_fecha3 });
}

// Fecha 4
function mostrar_documento_fecha4(mostrar_fecha4) {
    $("#txtDocumento_Fecha4").dxDateBox({ disabled: mostrar_fecha4, visible: !mostrar_fecha4 });
}

/**
 * Modal Cargar Pedidos
 */
// Transacción pedido
function Set_Documento_Transaccion_Pedido(transaccion) {
    $("#Documento_Transaccion_Pedido").dxLookup({ value: transaccion });
}

//Gestionar consulta y edición
function DocumentosIrAConsulta() {
    sessionStorage.removeItem("DocEdit");
    $("#PnlConsultaDocumentos").show();
    $("#PnlGestionDocumentos").hide();
}

function DocumentosIrAGestion() {
    $("#PnlConsultaDocumentos").hide();
    $("#PnlGestionDocumentos").show();
}
