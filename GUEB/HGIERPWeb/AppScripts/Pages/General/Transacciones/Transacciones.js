
//DevExpress.localization.locale(navigator.language);
var opcion_permiso = 10153;
var Transacciones = [];
var AgregarTrx = false;
var EditarTrx = false;
var EliminarTrx = false;

var CodigoTransaccionGlobal;
var GrupoValidarTransaccionGestion = "GrupoValidarTransaccionGestion";
var GrupoValidarConsultaDian = "GrupoValidarConsultaDian";


Transacciones_Storage = [];
AlmacenTransacciones = new DevExpress.data.ArrayStore({
    key: "IntIdTransaccion",
    data: Transacciones_Storage
});


var
    Datos_Codigo = "",
    Datos_Descripcion = "",
    Datos_Tipo_Causacion = 0,
    Lista_Datos_Tipo_Causacion = [],
    Datos_PuntoVenta = 0,
    Datos_Precio_Unitario,
    Datos_Origen_Precio_Unitario,
    //Lista_Datos_Validacion_F3 = [],
    Lista_Datos_Tipo_Precio_Unitario = [],
    Datos_Activa = 0,
    Datos_Transaccion_TipoDocElectronico = 0
Datos_Transaccion_Formato = 0,
    Datos_Transaccion_IntFormatoPlataformaFE = 0,
    Datos_ControlConsecutivo = 0,
    Datos_ControlFecha = 0,
    Datos_BloqueoFecha = 0,
    //Datos_NoControlPeriodo = 0,
    Datos_ValidaDocRef = 0,
    Datos_IntControlFechaLote = 0,
    Datos_IntControlCreaEncabezadoDoc = 0,
    Datos_Visible = 1,
    Datos_ControlCambios = 0,
    Datos_ImprimeCantidad = 0,
    Datos_EmailAutomatico = 0,
    Datos_ImpresionLote = 0,
    Datos_Resumen = 0,
    Datos_ValidaEstado = 0,
    Datos_PermitePedidoCero = 0,
    Datos_NoCeroCcosto = 0,

    //Documentos - Encabezado
    Datos_Doc_Sucursal = 0,
    Datos_Doc_CCosto = 0,
    Datos_Doc_SubCCosto = 0,
    Datos_Doc_Clase = 0,
    Datos_Doc_Vendedor = 0,
    Datos_Doc_VendedorUsuario = 0,
    Datos_Doc_Dependencia = 0,
    Datos_Doc_Imagenes = 0,
    Datos_Doc_Casos = 0,
    Datos_Doc_AlertaCasos = 0,
    Datos_Doc_ManejaDocRef = 0,
    Datos_Doc_ManejaMoneda = 0,
    //Datos_Doc_ManejaParametro1 = 0,
    Datos_Doc_Pagos = 0,
    Datos_Doc_FormaPago = 1,
    Datos_Doc_CptoAdicional = 0,
    Datos_Doc_Bodega = 0,
    Datos_Doc_Bodega_Aux = 0,
    Datos_Doc_Inmueble = 0,
    Datos_Doc_Tipo_Evento = 0,
    Datos_Doc_Maneja_ref = 0,

    //Documentos - Detalle
    Datos_Det_Sucursal = 0,
    Datos_Det_CCosto = 0,
    Datos_Det_SubCCosto = 0,
    Datos_Det_Vendedor = 0,
    Datos_Det_Tercero = 0,
    Datos_Det_Dependencia = 0,
    Datos_Det_Existencias = 0,
    Datos_Det_Descripcion1 = 0,
    Datos_Det_Talla = 0,
    Datos_Det_Lote = 0,
    Datos_Det_LoteVence = 0,
    Datos_Det_BaseVisible = 0,
    Datos_Det_Ubicacion = 0,
    Datos_Det_Peso = 0,
    Datos_Det_Fecha1 = 0,
    Datos_Det_Fecha2 = 0,
    Datos_Det_Bodega = 0,
    Datos_Det_IntManSerie = 0,
    Datos_Det_AutoincSerie = 0,
    Datos_Det_ManejaDocRef = 0,
    Datos_Det_IntManSerie1 = 0,
    Datos_Det_IntManSerie2 = 0,
    Datos_Det_IntManSerie3 = 0,
    Datos_Det_Color = 0,
    Datos_Det_ProductoGratis = 0,
    Datos_Det_ActivoFijo = 0,
    Datos_Det_ImpPlastico = 0,
    Datos_IntCampoProdDet = 0,

    //Documentos - Tributarios
    Datos_Doc_TributariosIva = 1,
    Datos_TributariosFactura = 0,
    Datos_Doc_IntIvaIncluido = 0,
    Datos_Doc_IntManImpuesto1 = 0,
    Datos_Doc_IntManImpuesto2 = 0,
    Datos_Tribu_Actualiza_Iva_Incluido = 0,
    Datos_Tribu_BasesTrip = 0,
    Datos_Tribu_Iva_Monofasico = 0,

    //Documentos - Otros (Sueltos)
    Datos_Tribu_FormatoFecha_Corta_Larga = 0,
    Datos_Doc_IngresoTicket = 0,
    Datos_Doc_BusPosTactil = 0,
    Datos_Doc_Decimales_Detalle = 0,
    Datos_Doc_Decimales_Cartera = 0,
    Datos_Doc_Decimales_Totales = 0,
    Datos_Doc_Plazo = 0,
    Datos_Doc_Margen = -1,
    Datos_Doc_Consecutivo = 0,
    Datos_Observacion_Tercero = 0,
    Datos_Doc_Observaciones = "",
    Datos_Doc_ActPosVenta = 0,
    Datos_Doc_ManejaPresupuesto = 0,
    Datos_Doc_VendedorCaja = 0,

    //Cartera - Cartera
    Datos_Cartera_CuentaCobrar = 0,
    Datos_Cartera_CuentaPagar = 0,
    Datos_Cartera_CapturaCartera = 0,
    Datos_Cartera_AplicacionDescuento = 0,
    Datos_Cartera_CapturaCarteraOtroPeriodo = 0,
    Datos_Cartera_CarteraPredeterm = 0,
    Datos_Cartera_IntManCuotas = 0,
    Datos_Cartera_IntIntervaloCuotas = 0,
    Datos_Cartera_IntCapPorIntereses = 0,
    Datos_Cartera_IntManInteres = 0,
    Datos_IntSoloNeto = 0,

    //Cartera - Reglas
    Datos_Cartera_CapturaValorT = 0,
    Datos_Cartera_TotalManual = 0,
    Datos_Cartera_MuestraCantidadK = 0,
    Datos_Cartera_Fletes = 0,
    Datos_Cartera_IvaEnFletes = 0,
    Datos_Cartera_FleteXCiudad = 0,
    Datos_CarteraAsumeCantidad = 0,
    Datos_Cartera_CantidadMinima = 0,
    Datos_Cartera_ValidaPrecioMinimo = 0,
    Datos_Cartera_ListaPrecioMin = 0,
    Datos_Cartera_ValidacionPrMin = 0,
    Datos_Cartera_ValidaPrecioMaximo = 0,
    Datos_Cartera_ListaPrecioMax = 0,
    Datos_Cartera_Importar = 0,
    Datos_Cartera_CostoImportar = 0,
    Datos_Cartera_ActualizaMoneda = 0,
    Datos_Cartera_CargarConF8 = 0,
    Datos_Cartera_Ajuste = 0,
    Datos_Cartera_AjusteValor = 0,

    //Cartera - Descuentos
    Datos_Cartera_Maneja_Descuento = 0,
    Datos_Cartera_Captura_Porcentaje_Descuento = 0,
    Datos_Cartera_Captura_Descuento = 0,
    Lista_Datos_Cartera_Captura_Porcentaje_Descuento = [],
    Lista_Datos_Cartera_Maneja_Descuento = [],
    Datos_Cartera_DescuentoAplicacion = 0,
    Datos_Cartera_DescuentoPrioridad1 = 0,
    Datos_Cartera_DescuentoPrioridad2 = 0,
    Datos_Cartera_DescuentoPrioridad3 = 0,
    Datos_Cartera_ManejaDctoFin = 0,
    Datos_Cartera_DctoFinProducto = 0,
    Datos_Cartera_PlazoTerceroDctoFin = 0,
    Datos_Cartera_ValidaDescuentoMax = 0,
    Datos_Cartera_DescuentosMaxPrioridad1 = 0,
    Datos_Cartera_DescuentosMaxPrioridad2 = 0,
    Datos_Cartera_DescuentosMaxPrioridad3 = 0,
    Datos_Cartera_DescuentosMaxPrioridad4 = 0,

    //Cartera - Control Dias
    Datos_Cartera_ControlDias = 0,
    Datos_Cartera_Dias = 0,
    Datos_Cartera_PorDependencia = 0,

    //Cartera - Otros (Sueltos)
    Datos_Cartera_PermitePago = 0,
    Datos_Cartera_Transaccion = "",
    data_Cartera_numero = 0,

    //Inventarios
    Lista_Datos_Tipo_Mvto = [],
    Datos_Costeo = 0,
    Datos_Control_Existencias = 0,
    Datos_Permite_Ajuste = 0,
    Datos_Mensaje_Minimo = 0,
    Datos_Mensaje_Maximo = 0,
    Datos_Maneja_Menudeo = 0,
    Datos_Validad_Cantidad = 0,
    Datos_Unidad_Media = 0,
    Datos_CambiarVr_Unitario = 0,
    Datos_Regraba_Doc = 0,
    Datos_Promocion_Cantidad = 0,
    Datos_Ensamble = 0,
    Datos_Transaccion_Inventario = "",
    Datos_TipoEnsamble_Inventario = 0,
    Datos_IncluyeProducto_Ensamble = 0,
    Datos_PorBodega_Ensamble = 0,
    Datos_Impuestos_En_Costo = 0,
    Datos_Impuestos_En_Costo1 = 0,
    Datos_Impuestos_En_Costo2 = 0,
    Datos_Inv_CostoAgregado = 0,
    Datos_Inv_CostoAValidar = 0,
    Datos_Total_Cantidad_Factor = 0,
    Datos_Valida_Cantidad_Factor = 0,
    Datos_Muestra_Costo = 0,
    Datos_Captura_Costo = 0,
    //Datos_Impuestos_Costo = 0,
    Datos_Valida_Costo = 0,
    Datos_IntManFactor = 0,
    Datos_IntCalculoFactor = 0,
    Datos_StrFactorTexto = '',
    Datos_IntNoCantidadFactor = 0,
    Datos_IntCantidadxFactor = 0,
    Datos_IntAsignaFactor = 0,

    //Pedidos
    Datos_Pedido = 0,
    Datos_ManejaPedido = 0,
    Datos_GestionPedido = 0,
    Datos_GeneraDocAux = 0,
    Datos_BodegaAux = 0,
    Datos_TerceroAux = 0,
    Datos_DocAuxCartera = 0,
    Datos_porcentaje = 0,
    Datos_Transaccion_Transaccion = "",
    Datos_Transaccion_TransaccionPedidos = "",
    Datos_Transaccion_StrMonedaDocAux = "",
    Datos_Pagos_Concepto = "",
    Datos_Pagos_StrTipoCarteraDiferencia = "",
    Datos_Pedidos_ManejaPuntos = 0,
    Datos_Pedidos_VencePuntos = new Date().toDateString(),
    Datos_IntAccionGestionPedido = 0,

    //Produccion
    Datos_IntProductoProduccion = 0,
    Datos_tr_IntCantidadProduccion = 0,
    Datos_IntBtnTerminar = 0,
    Datos_IntCostoXEtapas = 0,
    Datos_tr_IntVrUnitarioProduccion = 0,

    //Dian
    Datos_Dian_NroResolucion = "",
    Datos_Dian_Prefijo = "",
    Datos_Dian_FechaInicial = "",
    Datos_Dian_FechaFinal = "",
    Datos_Dian_FechaAprobacion = "",
    Datos_Dian_Desde = "",
    Datos_Dian_Hasta = "",
    Datos_Dian_ClaveTecnica = "",
    Datos_Dian_AvisoRango = "",
    Datos_Dian_AvisoDias = "",
    Datos_Dian_Ambiente = "",
    Datos_Dian_IdSetDia = "",
    Datos_Dian_FormatoResolucion = "",
    Datos_Dian_ControlRangos = 0,
    Datos_Dian_ManejaAnexos = 0,
    Datos_Dian_EnviaEmailDependencia = 0,
    Datos_Dian_Mandatario = 0,
    Datos_Dian_AgrupaDetalle = 0,
    Datos_Pagos_ManejaMoneda = 0,

    Datos_Dian_OrderReference = "0",
    Datos_Dian_DespatchDocumentReference = "0",
    Datos_Dian_ReceiptDocumentReference = "0",
    Datos_Dian_AdditionalDocumentReference = "0",
    Datos_Dian_FechaAdditionalDocument = "0",
    Datos_tr_IntValorPagoPasarela = 0,
    Datos_tr_IntExtensionDIAN = 0,
    Datos_tr_IntFormaPagoDian = 0,
    Datos_IntAlertaAnexos = 0,
    Datos_Tr_StrCodPrestadorSalud = "",

    //Parametros
    Datos_Parametros_TReferencia1 = 0,
    Datos_Texto1 = "0",
    Datos_Parametros_TRef1 = 0,
    Datos_Parametros_TReferencia2 = 0,
    Datos_Texto2 = "0",
    Datos_Parametros_TRef2 = 0,
    Datos_Parametros_TReferencia3 = 0,
    Datos_Texto3 = "0",
    Datos_Parametros_TRef3 = 0,
    Datos_Parametros_IntReferenciaDatosLote = 0,
    Datos_Parametros_IntValParametro1 = 0,
    Datos_Parametros_IntValParametro2 = 0,
    Datos_Parametros_IntValParametro3 = 0,
    Datos_Parametros_IntValParametro4 = 0,
    Datos_Parametros_StrValParametro1 = "",
    Datos_Parametros_StrValParametro2 = "",
    Datos_Parametros_StrValParametro3 = "",
    Datos_Parametros_StrValParametro4 = "",
    Datos_parametros_IntAplicaValParametro1 = 0,
    Datos_parametros_IntAplicaValParametro2 = 0,
    Datos_parametros_IntAplicaValParametro3 = 0,
    Datos_parametros_IntAplicaValParametro4 = 0,
    Datos_Parametros_IntPorValParametro1 = 0,
    Datos_Parametros_IntPorValParametro2 = 0,
    Datos_Parametros_IntPorValParametro3 = 0,
    Datos_Parametros_IntPorValParametro4 = 0,
    Datos_Parametros_IntPorOrigen1 = 0,
    Datos_Parametros_IntPorMaximo = 0,
    Datos_Parametros_IntEditableValor1 = 0,
    Datos_Parametros_IntEditableValor2 = 0,
    Datos_Parametros_IntEditableValor3 = 0,
    Datos_Parametros_IntEditableValor4 = 0,
    Datos_Parametros_IntSumValaTotal = 0,
    Datos_Parametros_IntAfectaCosto = 0,
    Datos_Parametros_IntMuestraTexto1 = 0,
    Datos_Parametros_IntDependenciaTerceroAux = 0,
    Datos_Parametros_IntSmartPdfAdjunto = 0,
    //Datos_Parametros_ActualizaRef = 0,
    Datos_Parametros_Fechas = 0,
    Datos_Fecha1 = "0",
    Datos_Fecha2 = "0",
    Datos_Fecha3 = "0",
    Datos_Fecha4 = "0",
    //Datos_TextoDoc = 0,
    Datos_Parametros_TerceroRefCia = 0,
    Datos_TextoNombre = "",
    Datos_Parametros_StrTipoTerceroRef = "",
    Datos_Parametros_StrCampania = "",
    //Datos_Parametros_AdjuntaFormatoPDF = 0,

    //Pagos
    Datos_Pagos_AplicaA = 0,
    Datos_Pagos_TerceroDetalle = 0,
    Datos_Pagos_Tercero2Detalle = 0,
    Datos_Pagos_Cuenta = 0,
    Datos_Pagos_Base = 0,
    Datos_Pagos_Beneficiario = 0,
    Datos_Pagos_Detalle = 0,
    Datos_Pagos_MuestraCP = 0,
    Datos_Pagos_IntBloqueaPagoNoTercero = 0,
    Datos_Pagos_IntMonedaPago = 0,
    Datos_Pagos_IntManCartera = 0,
    Datos_Pagos_IntEdadxFechaPago = 0,
    Datos_Pagos_IntGestionPagos = 0,
    //Datos_Pagos_IntParametro1 = 0,
    Datos_Transaccion_IntParametro1 = 0,
    //Datos_Pagos_Comision = 0,
    //Datos_Pagos_BloqueaPagos = 0,
    //Datos_Pagos_ManejaMoneda = 0,
    //Datos_Pagos_NoMuestraCarrera = 0,
    Datos_Pagos_Accion = 0,
    Datos_Pagos_ReversaCartera = 0,
    Datos_Transaccion_Pagos_IntTipoReciboAux = "",
    Datos_OrConcepto = 0,
    Datos_DocRefF9 = 0,
    Datos_Pagos_IntFormaPagoCap = 0,
    //Datos_Pagos_Abrev = 0,
    Datos_Pagos_FormaPago = 0,

    //Impuestos
    Datos_Impto_ReteFteTercero = 0,
    Datos_Impto_ReteIvaTercero = 0,
    Datos_Impto_ReteCreeProducto = 0,

    //Defecto
    Datos_Transaccion_TerceroDef = "",
    Datos_Transaccion_TerceroAuxDef = "",
    Datos_Transaccion_FP_Anticipos = 0,
    Datos_Transaccion_BodegaDef = "",
    Datos_Transaccion_ClaseDef = "",
    Datos_Transaccion_BodegaAuxDef = "",
    Datos_Transaccion_SucursalDef = "",
    Datos_Transaccion_CCostoDef = "",
    Datos_Transaccion_SubCCostoDef = "",
    Datos_Transaccion_TransaccionDef = "",
    Datos_Transaccion_FPagoDef = "",
    Datos_Transaccion_CboCptoDocAdicional = "",
    Datos_Pagos_StrTipoCarteraDef = "",

    //Movil
    Datos_Transaccion_StrTextoFormatoMovil = "",
    Datos_tr_IntPosicionTextoFormatoMovil = 0,

    //Campos Formatos
    Datos_Tercero_StrNombreComercialAdd = "",
    Datos_Tercero_StrDireccionAdd = "",
    Datos_Tercero_StrTelefonoAdd = "",
    Datos_Transaccion_StrCorreoAdd = "",
    Datos_Tercero_StrCiudadAdd = "",
    Datos_Transaccion_StrDetalleAddFE1 = "",
    Datos_Transaccion_StrDetalleAddFE2 = "",
    Datos_Transaccion_StrDetalleAddFE3 = "",
    Datos_Transaccion_StrDetalleAddFE4 = "",
    Datos_Transaccion_StrDetalleAddFE5 = "";

var tzoffset = (new Date()).getTimezoneOffset() * 60000;
var fecha_actual = (new Date(Date.now() - tzoffset)).toISOString().slice(0, -1);

var Datos_Grid;

var NuevoImpuesto = {
    "IntEmpresa": "",
    "IntTransaccion": "",
    "IntTerceroReg": "",
    "IntTerceroResp05": "",
    "IntTerceroResp07": "",
    "IntTerceroResp09": "",
    "IntTerceroGranC": "",
    "IntTerceroAutoR": "",
    "IntIva": 0,
    "IntRetIva": 0,
    "BolRetFuente": 0,
    "BolRetCree": 0,
    "IntRetIvaSubTotal": 0,
    "IntRetIca": 0,
    "IntRestaRetFte": 0,
    "IntRestaRetIva": 0,
    "IntRestaRetIca": 0,
    "IntPersonaReg": 0,
    "IdSeguridad": "1"
}

app.controller('TransaccionesConsultaController', function TransaccionesConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvTransacciones, SrvDatosFijos, SrvFormatosNet) {

    var Permisos_Transaccion;

    SrvTransacciones.ObtenerPermisos().then(function (permisos) {
        Permisos_Transaccion = permisos[0];

        var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
        $rootScope.Aplicativo = JSON.parse(sessionStorage.getItem("AplicacionCodigo"));

        if (lista_modulos != undefined || lista_modulos != null) {

            for (var i = 0; i < lista_modulos.length; i++) {
                if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                    $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                    break;
                }
            }
        }

        try {
            $rootScope.ValidaEdicionAplicativoTransacciones($rootScope.Edicion);
        } catch (e) {

        }

        $rootScope.obtenerTransacciones();
    });

    $rootScope.obtenerTransacciones = function () {
        Transacciones_Storage = [];
        AlmacenTransacciones = new DevExpress.data.ArrayStore({
            key: "IntIdTransaccion",
            data: Transacciones_Storage,
            onPush: function (changes) {
                $("#gridTransacciones").dxDataGrid("instance").refresh();
            },
        });

        $rootScope.consultarTransacciones();
    }


    //Consultar Transacciones
    $rootScope.consultarTransacciones = function () {

        function initRadioGroup() {
            $("#TxtTransaccion_Control_Existencias").dxRadioGroup({
                tabIndex: 1019,
                items: ($rootScope.Edicion > 1) ? datos_control_existencias_erp : datos_control_existencias,
                layout: "vertical",
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                onValueChanged: function (data) {
                    Datos_Control_Existencias = data.value;
                },
            });
        }

        setTimeout(function () {
            initRadioGroup();
        }, 500);

        $("#gridTransacciones").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IntIdTransaccion',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Transacciones/ConsultarNew',
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            "export": {
                enabled: true,
                fileName: "Transacciones",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            remoteOperations: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            allowColumnResizing: true,
            keyExpr: "IntIdTransaccion",
            filterRow: {
                visible: true,
                applyFilter: "auto"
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
                            $rootScope.obtenerTransacciones();
                        }
                    }
                },
                    {
                        location: "after",
                        widget: "dxButton",
                        //visible: Permisos_Transaccion.Ingresar,
                        options: {
                            icon: "add", elementAttr: { title: "Nuevo" },
                            onClick: function () {
                                TransaccionesIrAGestion();
                                $rootScope.nuevaTransaccion();
                            }
                        }
                    });
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoTransaccionGlobal = e.row.key;
                } catch (e) {
                    $("#gridTransacciones").dxDataGrid("instance").refresh();
                }
            },
            columns: [
                {
                    caption: "Gestión",
                    width: 120,
                    showInColumnChooser: false,
                    cellTemplate: function (container, options) {

                        EditarTrx = Permisos_Transaccion.Editar;
                        EliminarTrx = Permisos_Transaccion.Eliminar;

                        //Agregar = options.data.Permiso.Ingresar;
                        EditarTrx = (EditarTrx == true || EditarTrx == "inline-block") ? "inline-block" : "none";
                        EliminarTrx = (EliminarTrx == true || EliminarTrx == "inline-block") ? "inline-block" : "none";

                        $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                            .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Ver" },
                                    onClick: function () {
                                        TransaccionesIrAGestion();
                                        try {
                                            $rootScope.editarTransaccion(options.data, true);
                                        } catch (e) {

                                        }
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + EditarTrx + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    hint: 'Editar',
                                    onClick: function () {
                                        TransaccionesIrAGestion();
                                        try {
                                            $rootScope.editarTransaccion(options.data);
                                        } catch (e) {

                                        }
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            ).append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + EliminarTrx + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
                                    hint: 'Eliminar',
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdTransaccion + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTransaccion, options.data.IntIdTransaccion);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            ).append(
                                $("<a style='scale: 1.2; display: inline-block; text-decoration: none;' title='Copiar' class='dx-link dx-link-delete dx-icon-columnchooser'></a>").dxButton({
                                    hint: 'Copiar',
                                    onClick: function () {

                                        swal.fire({
                                            title: 'Nueva Transacción',
                                            text: 'Por favor ingrese el código para el nuevo registro.',
                                            input: 'text',
                                            showCancelButton: true,
                                            inputClass: 'form-control',
                                            confirmButtonClass: 'btn btn-warning',
                                            confirmButtonText: 'Aceptar',
                                            cancelButtonClass: 'btn btn-light',
                                            cancelButtonText: 'Cerrar',
                                            inputValidator: function (value) {
                                                return !value && 'El código es requerido.'
                                            }
                                        }).then(function (result) {
                                            if (result.value) {
                                                CopiarTransaccion(options.data, result.value);
                                            } else {
                                                swal.close
                                            }
                                        });
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            ).append($("")).appendTo(container);
                    }
                },
                {
                    dataField: "IntIdTransaccion",
                    caption: "Transacción",
                    dataType: "string",
                    width: "auto",
                    minWidth: 200
                }, {
                    caption: "Descripción",
                    dataField: "StrDescripcion",
                    dataType: "string",
                    minWidth: 200
                },
                {
                    caption: "Consecutivo",
                    dataField: "IntManConsecutivo",
                    width: 150,
                    alignment: "center",
                    cellTemplate: function (container, options) {
                        Documento_Indice++;
                        $('<div ></div>').dxCheckBox({
                            value: options.data.IntManConsecutivo,
                            readOnly: true,
                        }).appendTo(container);
                    }
                }, {
                    caption: "Activo",
                    dataField: "IntEstado",
                    width: 150,
                    alignment: "center",
                    cellTemplate: function (container, options) {
                        Documento_Indice++;
                        $('<div ></div>').dxCheckBox({
                            value: options.data.IntEstado,
                            readOnly: true,
                        }).appendTo(container);
                    }
                },

            ]
        });
        $("#gridTransacciones").dxDataGrid("instance").refresh();

    }


    $scope.CodigoTransaccion;

    //Eliminar Transacción
    $rootScope.EliminarTransaccion = function (Transaccion) {
        SrvTransacciones.Eliminar(Transaccion).then(function (data) {

            AlmacenTransacciones.push([{
                type: "remove",
                key: Transaccion
            }]);

            $rootScope.obtenerTransacciones();
            $("#gridTransacciones").dxDataGrid("instance").refresh();

        });
    }

    //Carga los Datos al array
    $rootScope.cargarTransacciones = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Transacciones_Storage = d;
                AlmacenTransacciones.push([{ type: "insert", data: Transacciones_Storage }]);
            });
        }
    }

    //Copiar Transacción
    function CopiarTransaccion(datos, codigo_destino) {

        var ObjTransacciones = ({
            //General
            IntEmpresa: datos.IntEmpresa,
            IntIdTransaccion: codigo_destino,
            StrDescripcion: datos.StrDescripcion,
            IntCausacion: datos.IntCausacion,
            IntPuntoVenta: datos.IntPuntoVenta,
            IntPagoF3: datos.IntPagoF3,
            IntOrigenPrecioUnitario: datos.IntOrigenPrecioUnitario,
            IntPrecioUnitario: datos.IntPrecioUnitario,
            IntCuadre: datos.IntCuadre,
            IntFormatoFactura: datos.IntFormatoFactura,
            IntFormatoPlataformaFE: datos.IntFormatoPlataformaFE,
            IntOperacionDoc: datos.IntOperacionDoc,
            IntTipoDocumentoElectronico: datos.IntTipoDocumentoElectronico,
            IntEstado: datos.IntEstado,
            IntManConsecutivo: (datos.IntManConsecutivo == true) ? 1 : 0,
            IntContFecha: datos.IntContFecha,
            IntBloqueoFecha: datos.IntBloqueoFecha,
            IntControlPeriodo: datos.IntControlPeriodo,
            IntValidaDocRef: datos.IntValidaDocRef,
            IntOpcionImpresion: datos.IntOpcionImpresion,
            IntVisible: datos.IntVisible,
            //IntControlUVT: datos.IntControlUVT,
            IntControlFechaLote: datos.IntControlFechaLote,
            IntCreaEncabezadoDoc: datos.IntCreaEncabezadoDoc,
            IntControlCambios: datos.IntControlCambios,
            IntImprimeCant0: datos.IntImprimeCant0,
            IntEmailAuto: datos.IntEmailAuto,
            IntImpresionLote: datos.IntImpresionLote,
            IntResumen: datos.IntResumen,
            IntValidaEstado: datos.IntValidaEstado,
            IntPermitePedidoCero: datos.IntPermitePedidoCero,
            IntNoPermite0: datos.IntNoPermite0,

            //Documentos - Encabezado
            IntManSucursal: datos.IntManSucursal,
            IntManCCosto: datos.IntManCCosto,
            IntManSubCCosto: datos.IntManSubCCosto,
            IntManClase: datos.IntManClase,
            IntVendedor: datos.IntVendedor,
            IntVendedorUsuario: datos.IntVendedorUsuario,
            IntVinculado: datos.IntVinculado,
            IntImagenes: datos.IntImagenes,
            IntCasos: datos.IntCasos,
            IntEditAlertaCasos: datos.IntEditAlertaCasos,
            IntDctoRef: datos.IntDctoRef,
            IntManMoneda: datos.IntManMoneda,
            IntParametro1: datos.IntParametro1,
            IntPagos: datos.IntPagos,
            IntForPagoDIAN: datos.IntForPagoDIAN,
            IntConceptoDocAdicional: datos.IntConceptoDocAdicional,
            IntBodega: datos.IntBodega,
            IntBodegaDestino: datos.IntBodegaDestino,
            IntTipoEvento: datos.IntTipoEvento,
            IntManReferencia: datos.IntManReferencia,

            //Documentos - Detalle
            IntSucursalDet: datos.IntSucursalDet,
            IntCCostoDet: datos.IntCCostoDet,
            IntSubCCostoDet: datos.IntSubCCostoDet,
            IntVendedorDet: datos.IntVendedorDet,
            IntTerceroDet: datos.IntTerceroDet,
            IntVinculadoDet: datos.IntVinculadoDet,
            IntMuestraExistencias: datos.IntMuestraExistencias,
            IntCargaDescripcion1: datos.IntCargaDescripcion1,
            IntTalla: datos.IntTalla,
            IntLote: datos.IntLote,
            IntLotexVencimiento: datos.IntLotexVencimiento,
            IntBaseImptoDet: datos.IntBaseImptoDet,
            IntManUbicacion: datos.IntManUbicacion,
            IntPeso: datos.IntPeso,
            IntFecha1: datos.IntFecha1,
            IntFecha2: datos.IntFecha2,
            IntBodegaDet: datos.IntBodegaDet,
            IntManSerie: datos.IntManSerie,
            IntIncrementaSerie: datos.IntIncrementaSerie,
            IntManDocRefD: datos.IntManDocRefD,
            IntManSerie1: datos.IntManSerie1,
            IntManSerie2: datos.IntManSerie2,
            IntManSerie3: datos.IntManSerie3,
            IntColor: datos.IntColor,
            IntGratis: datos.IntGratis,
            IntActivoFijo: datos.IntActivoFijo,
            IntImpPlastico: datos.IntImpPlastico,
            IntCampoProdDet: datos.IntCampoProdDet,

            //Documentos - Tributarios
            IntIva: datos.IntIva,
            IntFactura: datos.IntFactura,
            IntIvaIncluido: datos.IntIvaIncluido,
            IntManImpuesto1: datos.IntManImpuesto1,
            IntManImpuesto2: datos.IntManImpuesto2,
            IntActualizaIvaIncluido: datos.IntActualizaIvaIncluido,
            IntBasesTerceroReferencia: datos.IntBasesTerceroReferencia,
            IntIvaMonofasico: datos.IntIvaMonofasico,

            //Documentos - Otros (Sueltos)
            IntFormatoFecha: datos.IntFormatoFecha,
            IntIngresoTicket: datos.IntIngresoTicket,
            IntBusquedaPosTactil: datos.IntBusquedaPosTactil,
            IntDecimalesDet: datos.IntDecimalesDet,
            IntDecimalesCartera: datos.IntDecimalesCartera,
            IntDecimalesTotales: datos.IntDecimalesTotales,
            IntPlazoDoc: datos.IntPlazoDoc,
            IntUtilidad: datos.IntUtilidad,
            IntObservacionTercero: datos.IntObservacionTercero,
            StrObservaciones: datos.StrObservaciones,
            IntActPosVenta: datos.IntActPosVenta,
            IntManPresupuesto: datos.IntManPresupuesto,
            IntVendedorPorCaja: datos.IntVendedorPorCaja,


            //Cartera - Cartera
            IntCxC: datos.IntCxC,
            IntCxP: datos.IntCxP,
            IntCapCartera: datos.IntCapCartera,
            IntCarteraOtroPeriodo: datos.IntCarteraOtroPeriodo,
            IntDefaultCartera: datos.IntDefaultCartera,
            IntManCuotas: datos.IntManCuotas,
            IntIntervaloCuotas: datos.IntIntervaloCuotas,
            IntSoloNeto: datos.IntSoloNeto,

            //Cartera - Reglas
            IntCapturaTotal: datos.IntCapturaTotal,
            IntTotalesManual: datos.IntTotalesManual,
            IntMuestraCantidad: datos.IntMuestraCantidad,
            IntFletes: datos.IntFletes,
            IntFleteNoBases: datos.IntFleteNoBases,
            IntFleteXCiudad: datos.IntFleteXCiudad,
            IntCantidadUno: datos.IntCantidadUno,
            IntCantidadMinima: datos.IntCantidadMinima,
            IntValidaPrecio1: datos.IntValidaPrecio1,
            IntListaPreciosMinimo: datos.IntListaPreciosMinimo,
            IntValidacionPrMin: datos.IntValidacionPrMin,
            IntValidaPrecioMaximo: datos.IntValidaPrecioMaximo,
            IntListaPreciosMaximo: datos.IntListaPreciosMaximo,
            IntImportar: datos.IntImportar,
            IntCostoAlImportar: datos.IntCostoAlImportar,
            IntMoneda: datos.IntMoneda,
            IntCargarF8: datos.IntCargarF8,
            IntAjuste: datos.IntAjuste,
            IntAjusteValor: datos.IntAjusteValor,

            //Cartera - Descuentos
            IntDescuento: datos.IntDescuento,
            IntCapPorDescuento: datos.IntCapPorDescuento,
            IntCapPorIntereses: datos.IntCapPorIntereses,
            IntCapturaDescuento: datos.IntCapturaDescuento,
            IntDescuentoAplicacion: datos.IntDescuentoAplicacion,
            IntDescuentoPrioridad1: datos.IntDescuentoPrioridad1,
            IntDescuentoPrioridad2: datos.IntDescuentoPrioridad2,
            IntDescuentoPrioridad3: datos.IntDescuentoPrioridad3,
            IntDescuentoFin: datos.IntDescuentoFin,
            IntDescuentoFinProd: datos.IntDescuentoFinProd,
            IntPlazoDesFinanciero: datos.IntPlazoDesFinanciero,
            IntValidaPorDescuento: datos.IntValidaPorDescuento,
            IntDescMaxPrioridad1: datos.IntDescMaxPrioridad1,
            IntDescMaxPrioridad2: datos.IntDescMaxPrioridad2,
            IntDescMaxPrioridad3: datos.IntDescMaxPrioridad3,
            IntDescMaxPrioridad4: datos.IntDescMaxPrioridad4,

            //Cartera - Control Dias
            IntControlDiasCartera: datos.IntControlDiasCartera,
            IntDiasBloqueoCartera: datos.IntDiasBloqueoCartera,
            IntDiasXDependencia: datos.IntDiasXDependencia,

            //Cartera - Otros(Sueltos)
            IntPermitePago: datos.IntPermitePago,
            IntTipoReciboPago: datos.IntTipoReciboPago,

            //Inventarios
            IntTipoTransaccion: datos.IntTipoTransaccion,
            IntTipoCosteo: datos.IntTipoCosteo,
            IntControlExistencias: datos.IntControlExistencias,
            IntPermiteAjuste: datos.IntPermiteAjuste,
            IntValidaCantidad: datos.IntValidaCantidad,
            IntMensajeMin: datos.IntMensajeMin,
            IntMensajeMAx: datos.IntMensajeMAx,
            IntManMenudeo: datos.IntManMenudeo,
            IntUndMedida: datos.IntUndMedida,
            IntCambiaVrUnitario: datos.IntCambiaVrUnitario,
            IntRegrabaDoc: datos.IntRegrabaDoc,
            IntPromocionxCantidad: datos.IntPromocionxCantidad,
            IntManEnsamble: datos.IntManEnsamble,
            IntMuestraCosto: datos.IntMuestraCosto,
            IntCapturaCosto: datos.IntCapturaCosto,
            IntIvaenCosto: datos.IntIvaenCosto,
            IntValidaCosto: datos.IntValidaCosto,
            IntManFactor: datos.IntManFactor,
            IntCalculoFactor: datos.IntCalculoFactor,
            StrFactorTexto: datos.StrFactorTexto,
            IntNoCantidadFactor: datos.IntNoCantidadFactor,
            IntAsignaFactor: datos.IntAsignaFactor,
            IntCantidadxFactor: datos.IntCantidadxFactor,

            //Pedidos
            IntPedido: datos.IntPedido,
            IntTransaccionPedido: datos.IntTransaccionPedido,
            IntTipoPedido: datos.IntTipoPedido,
            IntGestionPedidos: datos.IntGestionPedidos,
            IntGenDocumento: datos.IntGenDocumento,
            IntBodegaAux: datos.IntBodegaAux,
            IntDocumentoAuxTerceroAux: datos.IntDocumentoAuxTerceroAux,
            IntGenDocumentoCar: datos.IntGenDocumentoCar,
            IntTransaccionGenDocumento: datos.IntTransaccionGenDocumento,
            StrMonedaDocAux: datos.StrMonedaDocAux,
            IntPorcentajeGen: datos.IntPorcentajeGen,
            IntManejaPuntos: datos.IntManejaPuntos,
            DatVencePuntos: datos.DatVencePuntos,
            IntAccionGestionPedido: datos.IntAccionGestionPedido,

            //Produccion
            IntProductoProduccion: datos.IntProductoProduccion,
            IntCantidadProduccion: datos.IntCantidadProduccion,
            IntBtnTerminar: datos.IntBtnTerminar,
            IntCostoXEtapas: datos.IntCostoXEtapas,
            IntVrUnitarioProduccion: datos.IntVrUnitarioProduccion,

            //Dian
            StrNumResolucion: datos.StrNumResolucion,
            StrPrefijo: datos.StrPrefijo,
            DatFechaIniResol: datos.DatFechaIniResol,
            DatFechaResol: datos.DatFechaResol,
            DatFechaAprob: datos.DatFechaAprob,
            IntDocI: datos.IntDocI,
            IntDocF: datos.IntDocF,
            StrClaveTecnicaDIAN: datos.StrClaveTecnicaDIAN,
            IntAvisoRango: datos.IntAvisoRango,
            IntAvisoRangoDias: datos.IntAvisoRangoDias,
            IntEstadoFacturaE: datos.IntEstadoFacturaE,
            StrIdSetDian: datos.StrIdSetDian,
            StrResolucion: datos.StrResolucion,
            IntControlRangos: datos.IntControlRangos,
            IntManejaAnexos: datos.IntManejaAnexos,
            IntEmailDependencia: datos.IntEmailDependencia,
            IntMandatario: datos.IntMandatario,
            IntAgrupaDetalle: datos.IntAgrupaDetalle,
            IntDocRefDian: datos.IntDocRefDian,
            InDespatchReference: datos.InDespatchReference,
            IntReceiptDocument: datos.IntReceiptDocument,
            IntAdditionalReference: datos.IntAdditionalReference,
            IntFechaAdditionalReference: datos.IntFechaAdditionalReference,
            IntValorPagoPasarela: datos.IntValorPagoPasarela,
            IntOpcionEnvioDianPos: datos.IntOpcionEnvioDianPos,

            //Parametros
            IntManReferencia1: datos.IntManReferencia1,
            StrTextoReferencia1: datos.StrTextoReferencia1,
            IntAlfaRef1: datos.IntAlfaRef1,
            IntManReferencia2: datos.IntManReferencia2,
            StrTextoReferencia2: datos.StrTextoReferencia2,
            IntAlfaRef2: datos.IntAlfaRef2,
            IntManReferencia3: datos.IntManReferencia3,
            StrTextoReferencia3: datos.StrTextoReferencia3,
            IntAlfaRef3: datos.IntAlfaRef3,
            IntReferenciaDatosLote: datos.IntReferenciaDatosLote,
            IntValParametro1: datos.IntValParametro1,
            IntValParametro2: datos.IntValParametro2,
            IntValParametro3: datos.IntValParametro3,
            IntValParametro4: datos.IntValParametro4,
            IntFechas: datos.IntFechas,
            StrFecha1: datos.StrFecha1,
            StrFecha2: datos.StrFecha2,
            StrFecha3: datos.StrFecha3,
            StrFecha4: datos.StrFecha4,
            IntMuestraTexto1: datos.IntMuestraTexto1,
            IntDependenciaTerceroAux: datos.IntDependenciaTerceroAux,
            IntTerceroRfcia: datos.IntTerceroRfcia,
            StrNombreTerceroRef: datos.StrNombreTerceroRef,
            StrTipoTerceroRef: datos.StrTipoTerceroRef,
            StrCampania: datos.StrCampania,
            IntSmartPdfAdjunto: datos.IntSmartPdfAdjunto,

            //Pagos
            IntTipoPago: datos.IntTipoPago,
            IntNit: datos.IntNit,
            IntTercero2Detalle: datos.IntTercero2Detalle,
            IntCuenta: datos.IntCuenta,
            IntBase: datos.IntBase,
            IntBeneficiario: datos.IntBeneficiario,
            IntDetalle: datos.IntDetalle,
            IntMuestraCxcYCxp: datos.IntMuestraCxcYCxp,
            IntComision: datos.IntComision,
            IntBloqueaPagoNoTercero: datos.IntBloqueaPagoNoTercero,
            IntMonedaPago: datos.IntMonedaPago,
            IntManCartera: datos.IntManCartera,
            IntEdadxFechaPago: datos.IntEdadxFechaPago,
            IntGestionPagos: datos.IntGestionPagos,
            IntAccion: datos.IntAccion,
            IntRevCartera: datos.IntRevCartera,
            StrConceptoPago: datos.StrConceptoPago,
            StrTipoCarteraDiferencia: datos.StrTipoCarteraDiferencia,
            IntOrigenConceptoPago: datos.IntOrigenConceptoPago,
            IntDocRefF9: datos.IntDocRefF9,
            StrPagoAbr: datos.StrPagoAbr,
            IntFormaPagoCap: datos.IntFormaPagoCap,

            //Impuestos
            IntBaseReteFteXTercero: datos.IntBaseReteFteXTercero,
            IntBaseReteIvaXTercero: datos.IntBaseReteIvaXTercero,
            IntBaseReteCreeAIU: datos.IntBaseReteCreeAIU,

            //Defecto
            StrTerceroDef: datos.StrTerceroDef,
            StrTerceroAuxDef: datos.StrTerceroAuxDef,
            StrClaseDef: datos.StrClaseDef,
            StrFPAnticiposDef: datos.StrFPAnticiposDef,
            StrBodegaDef: datos.StrBodegaDef,
            StrBodegaDDef: datos.StrBodegaDDef,
            StrCCostoDef: datos.StrCCostoDef,
            StrSubCCostoDef: datos.StrSubCCostoDef,
            StrSucursalesDef: datos.StrSucursalesDef,
            StrTransaccionDef: datos.StrTransaccionDef,
            StrFormaDePagoDef: datos.StrFormaDePagoDef,
            StrConceptoDocAdicionalDef: datos.StrConceptoDocAdicionalDef,

            //Movil
            StrTextoFormatoMovil: datos.StrTextoFormatoMovil,
            IntPosicionTextoFormatoMovil: datos.IntPosicionTextoFormatoMovil,

            //Campos Formatos
            StrNombreComercialAdd: datos.StrNombreComercialAdd,
            StrDireccionAdd: datos.StrDireccionAdd,
            StrTelefonoAdd: datos.StrTelefonoAdd,
            StrCorreoAdd: datos.StrCorreoAdd,
            StrCiudadAdd: datos.StrCiudadAdd,
            StrDetalleAddFE1: datos.StrDetalleAddFE1,
            StrDetalleAddFE2: datos.StrDetalleAddFE2,
            StrDetalleAddFE3: datos.StrDetalleAddFE3,
            StrDetalleAddFE4: datos.StrDetalleAddFE4,
            StrDetalleAddFE5: datos.StrDetalleAddFE5,

            //???
            IntActualizaConsecutivo: datos.IntActualizaConsecutivo,
            IntOpControlReferencia: datos.IntOpControlReferencia,
            IntVlrBaseImpto: datos.IntVlrBaseImpto,
            StrValParametro1: datos.StrValParametro1,
            StrValParametro2: datos.StrValParametro2,
            StrValParametro3: datos.StrValParametro3,
            StrValParametro4: datos.StrValParametro4,
            IntEditableValor1: datos.IntEditableValor1,
            IntEditableValor2: datos.IntEditableValor2,
            IntEditableValor3: datos.IntEditableValor3,
            IntEditableValor4: datos.IntEditableValor4,
            IntSumValaTotal: datos.IntSumValaTotal,
            IntAfectaCosto: datos.IntAfectaCosto,
            IntTrEnsamble: datos.IntTrEnsamble,
            IntTipoEnsamble: datos.IntTipoEnsamble,
            IntIncluyeProductoEnsamble: datos.IntIncluyeProductoEnsamble,
            IntEnsamblexBodega: datos.IntEnsamblexBodega,
            IntImpuesto1Costo: datos.IntImpuesto1Costo,
            IntImpuesto2Costo: datos.IntImpuesto2Costo,
            IntCostoAgregado: datos.IntCostoAgregado,
            IntCostoAValidar: datos.IntCostoAValidar,
            IntTotalCantidadXFactor: datos.IntTotalCantidadXFactor,
            IntValidaCantidadFactor: datos.IntValidaCantidadFactor,
            IntTipoComprobante: datos.IntTipoComprobante,
            IntVersionFe: datos.IntVersionFe,
            StrMonedaDocAux: datos.StrMonedaDocAux,
            IntAplicaValParametrodatos: datos.IntAplicaValParametrodatos,
            IntAplicaValParametro1: datos.IntAplicaValParametro1,
            IntAplicaValParametro2: datos.IntAplicaValParametro2,
            IntAplicaValParametro3: datos.IntAplicaValParametro3,
            IntAplicaValParametro4: datos.IntAplicaValParametro4,
            IntPorValParametro1: datos.IntPorValParametro1,
            IntPorValParametro2: datos.IntPorValParametro2,
            IntPorValParametro3: datos.IntPorValParametro3,
            IntPorValParametro4: datos.IntPorValParametro4,
            IntPorOrigen1: datos.IntPorOrigen1,
            IntPorMaximo: datos.IntPorMaximo,
            IntTipoReciboAux: datos.IntTipoReciboAux,
        });

        SrvTransacciones.Guardar(ObjTransacciones).then(function (data) {

            $rootScope.obtenerTransacciones();
            FocoRegistro(data.IntIdTransaccion);

            $("#gridTransacciones").dxDataGrid("instance").refresh();
            $("#gridTransacciones").dxDataGrid("instance").focus();

            TransaccionesIrAConsulta();
            LoadSwalBasic('success', 'Notificación', 'Registro duplicado correctamente.', 'btn btn-success', 'Aceptar');
        }, function (response) {
            $('#txtIntIdTransaccion').focus();
        });
    }
});

var transaccion_impuestos = [];

var AlmacenImpuestos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: transaccion_impuestos,
});
var Lista_Impuestos_Transaccion = [];

//var Impuestos_Indice = 100;

var impuestos_en_blanco = [{
    "IntEmpresa": null,
    "IntTransaccion": null,
    "IntTerceroReg": null,
    "IntTerceroResp05": null,
    "IntTerceroResp07": null,
    "IntTerceroResp09": null,
    "IntTerceroGranC": null,
    "IntTerceroAutoR": null,
    "IntIva": null,
    "IntRetIva": null,
    "BolRetFuente": null,
    "BolRetCree": null,
    "IntRetIvaSubTotal": null,
    "IntRetIca": null,
    "IntRestaRetFte": null,
    "IntRestaRetIva": null,
    "IntRestaRetIca": null,
    "IntPersonaReg": null,
    "IdSeguridad": null
}];


var CampoProdDet = [];

app.controller('TransaccionesGestionController', function TransaccionesGestionController($scope, $rootScope, $routeParams, $location, SrvComboTabla, SrvListaGenerica, SrvTransacciones, SrvRegimenTrib, SrvFEResolucion, SrvDatosFijos, SrvTiposTerceros, SrvTerceros, SrvClases, SrvFormasPago, SrvBodegas, SrvSucursales, SrvCentrosCostos, SrvSubCentrosCostos, SrvConceptosDocAdicionalDIAN, SrvFormatosNet, SrvConceptosPago, SrvParametrosGenerales, SrvRegistro, SrvRetRegimen) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    SrvParametrosGenerales.Obtener().then(function (data) {

        CampoProdDet = [{ Codigo: 0, Descripcion: 'Ninguno', }, { Codigo: 1, Descripcion: data.Datos.StrParam3Producto, }, { Codigo: 2, Descripcion: 'Precio1', },];

        //MUESTRA
        CargarListaLookupC("", "TxtTransaccion_Detalle_IntCampoProdDet", "", "Codigo", "Descripcion");
        $("#TxtTransaccion_Detalle_IntCampoProdDet").dxLookup({
            label: "Muestra",
            dataSource: new DevExpress.data.ArrayStore({
                key: "Codigo",
                data: CampoProdDet
            }),
            value: Datos_IntCampoProdDet,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            onValueChanged: function (data) {
                Datos_IntCampoProdDet = data.value;
            },
            onClosed: function (e) {
                var index = $("#TxtTransaccion_Detalle_IntCampoProdDet").dxLookup("instance").option().tabIndex;
                envia_foco_al_siguiente_campo(Number(index));
            }
        });

    });

    $("#summary_transaccion").dxValidationSummary({ validationGroup: GrupoValidarTransaccionGestion });

    $scope.Edicion;
    $rootScope.Aplicativo;

    //Validar Edición
    $rootScope.ValidaEdicionAplicativoTransacciones = function (edicion) {

        $scope.Edicion = edicion;
        //Controlar Tab según la edición del aplicativo		
        switch (edicion) {
            case -1: //Happgi Factura

                //General
                $("#TxtTransaccion_Activa").dxCheckBox({ tabIndex: 1015303 });
                $("#TxtTransaccion_Cuadre").dxLookup({ tabIndex: 1015304 });
                $("#TxtTransaccion_OperacionDoc").dxLookup({ tabIndex: 1015305 });
                $("#TxtTransaccion_TipoDocElectronico").dxLookup({ tabIndex: 1015306 });
                //$("#TxtTransaccion_ControlUVT").dxLookup({ tabIndex: 1015307 });
                $("#TxtTransaccion_ControlConsecutivo").dxCheckBox({ tabIndex: 1015307 });

                //Documentos
                $("#TxtTransaccion_Doc_ManejaDocRef").dxCheckBox({ tabIndex: 1015308 });
                $("#TxtTransaccion_Doc_ManejaMoneda").dxCheckBox({ tabIndex: 1015309 });
                $("#TxtTransaccion_Doc_Forma_Pago_Documento").dxCheckBox({ tabIndex: 1015310 });
                $("#TxtTransaccion_Doc_Cpto_Doc_Adicional").dxCheckBox({ tabIndex: 1015311 });
                $("#TxtTransaccion_Doc_Producto_Gratis").dxCheckBox({ tabIndex: 1015312 });
                $("#TxtTransaccion_Detalle_ImpPlastico").dxCheckBox({ tabIndex: 1015313 });
                $("#TxtTransaccion_Doc_Tributarios_Iva").dxLookup({ tabIndex: 1015314 });
                $("#TxtTransaccion_Doc_Tributarios_Factura").dxLookup({ tabIndex: 1015315 });
                $("#TxtTransaccion_Doc_IntIvaIncluido").dxCheckBox({ tabIndex: 1015316 });
                $("#TxtTransaccion_Doc_IntManImpuesto1").dxCheckBox({ tabIndex: 1015317 });
                $("#TxtTransaccion_Doc_IntManImpuesto2").dxCheckBox({ tabIndex: 1015318 });
                $("#TxtTransaccion_Doc_Decimales_Detalle").dxNumberBox({ tabIndex: 1015319 });
                $("#TxtTransaccion_Doc_Decimales_Cartera").dxNumberBox({ tabIndex: 1015320 });
                $("#TxtTransaccion_Doc_Decimales_Totales").dxNumberBox({ tabIndex: 1015321 });
                $("#TxtTransaccion_Doc_Plazo").dxRadioGroup({ tabIndex: 1015322 });
                $("#TxtTransaccion_Doc_Margen").dxRadioGroup({ tabIndex: 1015323 });
                $("#TxtTransaccion_Doc_Observaciones").dxTextArea({ tabIndex: 1015324 });

                //Cartera
                $("#TxtTransaccion_Cartera_Maneja_Descuento").dxLookup({ tabIndex: 1015325 });
                $("#TxtTransaccion_Cartera_Captura_Porcentaje_Descuento").dxLookup({ tabIndex: 1015326 });
                $("#TxtTransaccion_Cartera_Captura_Descuento").dxCheckBox({ tabIndex: 1015327 });

                //Dian 
                $("#TxtTransaccion_Dian_NroResolucion").dxTextBox({ tabIndex: 1015328 });
                $("#TxtTransaccion_Dian_Prefijo").dxTextBox({ tabIndex: 1015329 });
                $("#TxtTransaccion_Dian_FechaInicial").dxDateBox({ tabIndex: 1015330 });
                $("#TxtTransaccion_Dian_FechaFinal").dxDateBox({ tabIndex: 1015331 });
                $("#TxtTransaccion_Dian_FechaAprobacion").dxDateBox({ tabIndex: 1015332 });
                $("#TxtTransaccion_Dian_Desde").dxNumberBox({ tabIndex: 1015333 });
                $("#TxtTransaccion_Dian_Hasta").dxNumberBox({ tabIndex: 1015334 });
                $("#TxtTransaccion_Dian_ClaveTecnica").dxTextBox({ tabIndex: 1015335 });
                $("#TxtTransaccion_Dian_Ambiente").dxLookup({ tabIndex: 1015336 });
                $("#TxtTransaccion_Dian_OrderReference").dxLookup({ tabIndex: 1015337 });
                $("#TxtTransaccion_Dian_IdSetDian").dxTextBox({ tabIndex: 1015338 });
                $("#TxtTransaccion_Dian_FormatoResolucion").dxTextBox({ tabIndex: 1015339 });
                $("#TxtTransaccion_Doc_Formato_Factura").dxNumberBox({ tabIndex: 1015340 });

                //Parametros
                $("#TxtTransaccion_Parametros_Referencia1").dxCheckBox({ tabIndex: 1015341 });
                $("#TxtTransaccion_Texto1").dxTextBox({ tabIndex: 1015342 });
                $("#TxtTransaccion_Parametros_AlfaRef1").dxCheckBox({ tabIndex: 1015343 });

                //Impuestos
                $("#TxtTransaccion_Impto_ReteFteTercero").dxCheckBox({ tabIndex: 1015344 });
                $("#TxtTransaccion_Impto_ReteIvaTercero").dxCheckBox({ tabIndex: 1015345 });
                $("#TxtTransaccion_Impto_ReteCreeProducto").dxCheckBox({ tabIndex: 1015346 });

                //Defecto
                $("#TxtTransaccion_CboCptoDocAdicional").dxLookup({ tabIndex: 1015347 });

                //Botón de guardar registro
                $("#BtnGuardarTransaccion").dxButton({ tabIndex: 1015348 });

                $('#TxtTransaccion_ControlConsecutivo').keydown(function (data) {
                    if (data.keyCode == 13 || data.keyCode == 113) {
                        CambiarTab("Documentos", $rootScope.Edicion);
                        setTimeout(function (e) {
                            $("#TxtTransaccion_Doc_ManejaDocRef").focus();
                        }, 400);
                    }
                });

                $('#TxtTransaccion_Doc_Decimales_Totales').keydown(function (data) {
                    if (data.keyCode == 13 || data.keyCode == 113) {
                        $("#TxtTransaccion_Doc_Plazo").focus();
                    }
                });

                $('#TxtTransaccion_Doc_Plazo').keydown(function (data) {
                    if (data.keyCode == 13 || data.keyCode == 113) {
                        $("#TxtTransaccion_Doc_Margen").focus();
                    }
                });

                $('#TxtTransaccion_Doc_Margen').keydown(function (data) {
                    if (data.keyCode == 13 || data.keyCode == 113) {
                        $('textarea[name="controlTxtTransaccion_Observaciones"]').focus();
                    }
                });

                $('#TxtTransaccion_Doc_Observaciones').keydown(function (data) {
                    if (data.keyCode == 13 || data.keyCode == 113) {
                        CambiarTab("Cartera", $rootScope.Edicion);
                        $("#TxtTransaccion_Cartera_Maneja_Descuento").dxLookup({ tabIndex: 1015325 });
                        $("#TxtTransaccion_Cartera_Captura_Porcentaje_Descuento").dxLookup({ tabIndex: 1015326 });
                        $("#TxtTransaccion_Cartera_Captura_Descuento").dxCheckBox({ tabIndex: 1015327 });
                        setTimeout(function (e) {
                            $("#TxtTransaccion_Cartera_Maneja_Descuento").focus();
                        }, 400);
                    }
                });

                $('#TxtTransaccion_Cartera_Captura_Descuento').keydown(function (data) {
                    if (data.keyCode == 13 || data.keyCode == 113) {
                        CambiarTab("Dian", $rootScope.Edicion);
                    }
                });

                $('#TxtTransaccion_Parametros_Referencia1').keydown(function (data) {
                    if (data.keyCode == 13 || data.keyCode == 113) {

                        var isChecked = $("#TxtTransaccion_Parametros_Referencia1").dxCheckBox('instance').option('value');
                        if (!isChecked) {
                            CambiarTab("Impuestos", $rootScope.Edicion);
                            setTimeout(function (e) {
                                $("#TxtTransaccion_Impto_ReteFteTercero").focus();
                            }, 400);
                        }


                    }
                });

                $('#TxtTransaccion_Parametros_AlfaRef1').keydown(function (data) {
                    if (data.keyCode == 13 || data.keyCode == 113) {
                        CambiarTab("Impuestos", $rootScope.Edicion);
                        setTimeout(function (e) {
                            $("#TxtTransaccion_Impto_ReteFteTercero").focus();
                        }, 400);

                    }
                });

                $('#TxtTransaccion_Impto_ReteCreeProducto').keydown(function (data) {
                    if (data.keyCode == 13 || data.keyCode == 113) {
                        CambiarTab("Defecto", $rootScope.Edicion);
                        setTimeout(function (e) {
                            $("#TxtTransaccion_CboCptoDocAdicional").focus();
                        }, 400);
                    }
                });

                break;

            case 1://Happgi Plus
                setTimeout(function () {

                    //General
                    $("#txtTransaccion_Tipo").dxLookup({ tabIndex: 1015303 });
                    $("#TxtTransaccion_PuntoVenta").dxCheckBox({ tabIndex: 1015304 });
                    $("#TxtTransaccion_Activa").dxCheckBox({ tabIndex: 1015305 });
                    $("#TxtTransaccion_Precio_Unitario").dxLookup({ tabIndex: 1015306 });

                    SrvRegistro.Obtener().then(function (data) {

                        let registro = data.Datos[0];

                        ClienteTramitado = registro.IntClienteTramitado;

                        $("#TxtTransaccion_Precio_Unitario").dxLookup({
                            onClosed: function (e) {
                                var tipo_docelec = $("#TxtTransaccion_TipoDocElectronico").dxLookup("instance").option("value")

                                if (tipo_docelec != 0) {
                                    $("#TxtTransaccion_Formato_lista").dxLookup({ tabIndex: -1 });
                                    if (ClienteTramitado == true) {
                                        $("#TxtTransaccion_Formato_centralizado").dxLookup({ tabIndex: 1015307 });
                                        $("#TxtTransaccion_Formato").dxNumberBox({ tabIndex: -1 });
                                        envia_foco_al_siguiente_campo(1015306);
                                    } else {
                                        $("#TxtTransaccion_Formato_centralizado").dxLookup({ tabIndex: -1 });
                                        $("#TxtTransaccion_Formato").dxNumberBox({ tabIndex: 1015307 });
                                        envia_foco_al_siguiente_campo(1015306);
                                    }
                                } else {
                                    $("#TxtTransaccion_Formato_lista").dxLookup({ tabIndex: 1015307 });
                                    $("#TxtTransaccion_Formato").dxNumberBox({ tabIndex: -1 });
                                    $("#TxtTransaccion_Formato_centralizado").dxLookup({ tabIndex: -1 });

                                    envia_foco_al_siguiente_campo(1015306);
                                }
                            }
                        });

                        var tipo_docelec = $("#TxtTransaccion_TipoDocElectronico").dxLookup("instance").option("value")

                        if (tipo_docelec != 0) {
                            if (ClienteTramitado == true) {
                                $("#TxtTransaccion_Formato_centralizado").dxLookup({
                                    onClosed: function (e) {
                                        envia_foco_al_siguiente_campo(1015307);
                                    }
                                });
                            } else {
                                $('#TxtTransaccion_Formato').keydown(function (data) {
                                    if (data.keyCode == 13 || data.keyCode == 113) {
                                        setTimeout(function (e) {
                                            $("#TxtTransaccion_Cuadre").focus();
                                        }, 400);
                                    }
                                });
                            }
                        } else {
                            $("#TxtTransaccion_Formato_lista").dxLookup({
                                onClosed: function (e) {
                                    envia_foco_al_siguiente_campo(1015307);
                                }
                            });
                        }
                    });

                    $("#TxtTransaccion_Cuadre").dxLookup({ tabIndex: 1015308 });
                    $("#TxtTransaccion_OperacionDoc").dxLookup({ tabIndex: 1015309 });
                    $("#TxtTransaccion_TipoDocElectronico").dxLookup({ tabIndex: 1015310 });
                    //$("#TxtTransaccion_ControlUVT").dxLookup({ tabIndex: 1015311 });

                    $("#TxtTransaccion_ControlConsecutivo").dxCheckBox({ tabIndex: 1015311 });
                    $("#TxtTransaccion_ControlFecha").dxCheckBox({ tabIndex: 1015312 });
                    $("#TxtTransaccion_BloqueoFecha").dxCheckBox({ tabIndex: 1015313 });
                    $("#TxtTransaccion_ValidaDocRef").dxCheckBox({ tabIndex: 1015314 });

                    if (Valores_Defecto.IntTempxUsuario) {
                        $("#TxtTransaccion_IntControlCreaEncabezadoDoc").dxCheckBox({ tabIndex: 1015315 });

                        $('#TxtTransaccion_IntControlCreaEncabezadoDoc').keydown(function (data) {
                            if (data.keyCode == 13 || data.keyCode == 113) {
                                CambiarTab("Documentos", $rootScope.Edicion);
                                setTimeout(function (e) {
                                    $("#TxtTransaccion_Sucursal").focus();
                                }, 400);
                            }
                        });
                    } else {
                        $("#TxtTransaccion_IntControlCreaEncabezadoDoc").dxCheckBox({ tabIndex: -1 });

                        $('#TxtTransaccion_ValidaDocRef').keydown(function (data) {
                            if (data.keyCode == 13 || data.keyCode == 113) {
                                CambiarTab("Documentos", $rootScope.Edicion);
                                setTimeout(function (e) {
                                    $("#TxtTransaccion_Sucursal").focus();
                                }, 400);
                            }
                        });
                    }

                    ////Documentos
                    $("#TxtTransaccion_Sucursal").dxCheckBox({ tabIndex: 1015316 });
                    $("#TxtTransaccion_CCosto").dxCheckBox({ tabIndex: 1015317 });
                    $("#TxtTransaccion_SubCCosto").dxCheckBox({ tabIndex: 1015318 });
                    $("#TxtTransaccion_Clase").dxCheckBox({ tabIndex: 1015319 });
                    $("#TxtTransaccion_Vendedor").dxCheckBox({ tabIndex: 1015320 });
                    $("#TxtTransaccion_VendedorUsuario").dxCheckBox({ tabIndex: 1015321 });
                    $("#TxtTransaccion_Doc_ManejaDocRef").dxCheckBox({ tabIndex: 1015322 });
                    $("#TxtTransaccion_Doc_ManejaMoneda").dxCheckBox({ tabIndex: 1015323 });
                    $("#TxtTransaccion_Doc_Parametro1").dxCheckBox({ tabIndex: 1015324 });
                    $("#TxtTransaccion_Doc_Forma_Pago_Documento").dxCheckBox({ tabIndex: 1015325 });
                    $("#TxtTransaccion_Doc_Cpto_Doc_Adicional").dxCheckBox({ tabIndex: 1015326 });
                    $("#TxtTransaccion_Doc_Bodega").dxCheckBox({ tabIndex: 1015327 });
                    $("#TxtTransaccion_Doc_Bodega_Aux").dxCheckBox({ tabIndex: 1015328 });
                    //
                    $("#TxtTransaccion_Detalle_Sucursal").dxCheckBox({ tabIndex: 1015329 });
                    $("#TxtTransaccion_Detalle_CCosto").dxCheckBox({ tabIndex: 1015330 });
                    $("#TxtTransaccion_Detalle_SubCCosto").dxCheckBox({ tabIndex: 1015331 });
                    $("#TxtTransaccion_Detalle_Existencias").dxCheckBox({ tabIndex: 1015332 });
                    $("#TxtTransaccion_Detalle_AutoincSerie").dxCheckBox({ tabIndex: 1015333 });
                    $("#TxtTransaccion_Doc_Producto_Gratis").dxCheckBox({ tabIndex: 1015334 });
                    $("#TxtTransaccion_Detalle_ImpPlastico").dxCheckBox({ tabIndex: 1015335 });
                    //
                    $("#TxtTransaccion_Doc_Tributarios_Iva").dxLookup({ tabIndex: 1015336 });
                    $("#TxtTransaccion_Doc_Tributarios_Factura").dxLookup({ tabIndex: 1015337 });
                    $("#TxtTransaccion_Doc_IntIvaIncluido").dxCheckBox({ tabIndex: 1015338 });
                    $("#TxtTransaccion_Doc_IntManImpuesto1").dxCheckBox({ tabIndex: 1015339 });
                    $("#TxtTransaccion_Doc_IntManImpuesto2").dxCheckBox({ tabIndex: 1015340 });
                    //
                    $("#TxtTransaccion_Tribu_FormatoFecha_Corta_Larga").dxCheckBox({ tabIndex: 1015341 });
                    $("#TxtTransaccion_Doc_Decimales_Detalle").dxNumberBox({ tabIndex: 1015342 });
                    $("#TxtTransaccion_Doc_Decimales_Cartera").dxNumberBox({ tabIndex: 1015343 });
                    $("#TxtTransaccion_Doc_Decimales_Totales").dxNumberBox({ tabIndex: 1015344 });
                    $("#TxtTransaccion_Doc_Plazo").dxRadioGroup({ tabIndex: 1015345 });
                    $("#TxtTransaccion_Doc_Margen").dxRadioGroup({ tabIndex: 1015346 });

                    $('#TxtTransaccion_Doc_Margen').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            $("#TxtTransaccion_Observacion_Tercero").focus();
                        }
                    });

                    $("#TxtTransaccion_Observacion_Tercero").dxCheckBox({ tabIndex: 1015347 });

                    $("#TxtTransaccion_Doc_Observaciones").dxTextArea({ tabIndex: 1015348 });

                    $('#TxtTransaccion_Doc_Observaciones').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            CambiarTab("Cartera", $rootScope.Edicion);
                            setTimeout(function (e) {
                                $("#TxtTransaccion_Cartera_CuentaCobrar").focus();
                            }, 400);
                        }
                    });

                    //Cartera
                    $("#TxtTransaccion_Cartera_CuentaCobrar").dxCheckBox({ tabIndex: 1015349 });
                    $("#TxtTransaccion_Cartera_CuentaPagar").dxCheckBox({ tabIndex: 1015350 });
                    $("#TxtTransaccion_Cartera_CapturaCartera").dxCheckBox({ tabIndex: 1015351 });
                    $("#TxtTransaccion_Cartera_CarteraPredeterm").dxCheckBox({ tabIndex: 1015352 });
                    $("#TxtTransaccion_Cartera_TotalNeto").dxRadioGroup({ tabIndex: 1015353 });

                    $('#TxtTransaccion_Cartera_TotalNeto').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            $("#TxtTransaccion_Cartera_TotalManual").focus();
                        }
                    });

                    $("#TxtTransaccion_Cartera_TotalManual").dxCheckBox({ tabIndex: 1015354 });
                    $("#TxtTransaccion_Cartera_AsumeCantidad").dxLookup({ tabIndex: 1015355 });
                    $("#TxtTransaccion_Cartera_CantidadMinima").dxNumberBox({ tabIndex: 1015356 });
                    $("#TxtTransaccion_Cartera_CargarConF8").dxCheckBox({ tabIndex: 1015357 });
                    $("#TxtTransaccion_Cartera_Maneja_Descuento").dxLookup({ tabIndex: 1015358 });
                    $("#TxtTransaccion_Cartera_Captura_Porcentaje_Descuento").dxLookup({ tabIndex: 1015359 });
                    $("#TxtTransaccion_Cartera_Captura_Descuento").dxCheckBox({ tabIndex: 1015360 });

                    $('#TxtTransaccion_Cartera_Captura_Descuento').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            CambiarTab("Inventarios", $rootScope.Edicion);
                            setTimeout(function (e) {
                                $("#txtTransaccion_TipoMvto").focus();
                            }, 100);
                        }
                    });

                    //Inventarios
                    $("#txtTransaccion_TipoMvto").dxLookup({ tabIndex: 1015361 });
                    $("#txtTransaccion_Costeo").dxLookup({ tabIndex: 1015362 });
                    $("#TxtTransaccion_Control_Existencias").dxRadioGroup({ tabIndex: 1015363 });

                    $('#TxtTransaccion_Control_Existencias').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            $("#TxtTransaccion_PermiteAjuste").focus();
                        }
                    });

                    $("#TxtTransaccion_PermiteAjuste").dxCheckBox({ tabIndex: 1015364 });
                    $("#TxtTransaccion_MuestraCosto").dxCheckBox({ tabIndex: 1015365 });
                    $("#TxtTransaccion_CapturaCosto").dxCheckBox({ tabIndex: 1015366 });
                    $("#TxtTransaccion_Valida_Costo").dxRadioGroup({ tabIndex: 1015367 });

                    $('#TxtTransaccion_Valida_Costo').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            CambiarTab("Pedidos", $rootScope.Edicion);
                            setTimeout(function (e) {
                                $("#TxtTransaccion_ManejaPedido").focus();
                            }, 400);
                        }
                    });

                    //Pedidos
                    $("#TxtTransaccion_ManejaPedido").dxCheckBox({ tabIndex: 1015368 });
                    $("#TxtTransaccion_Transaccion").dxLookup({ tabIndex: 1015369 });
                    $("#TxtTransaccion_GestionPedidos").dxCheckBox({ tabIndex: 1015370 });
                    $("#TxtTransaccion_Pedido").dxLookup({ tabIndex: 1015371 });

                    $('#TxtTransaccion_ManejaPedido').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            var isChecked = $("#TxtTransaccion_ManejaPedido").dxCheckBox('instance').option('value');
                            if (!isChecked) {
                                setTimeout(function (e) {
                                    $("#TxtTransaccion_GestionPedidos").focus();
                                }, 400);
                            } else {
                                setTimeout(function (e) {
                                    $("#TxtTransaccion_Transaccion").focus();
                                }, 400);
                            }
                        }
                    });

                    $("#TxtTransaccion_GeneraDocAux").dxCheckBox({ tabIndex: 1015372 });
                    $("#TxtTransaccion_BodegaAux").dxCheckBox({ tabIndex: 1015373 });
                    $("#TxtTransaccion_TerceroAux").dxCheckBox({ tabIndex: 1015374 });
                    $("#TxtTransaccion_DocAuxCartera").dxCheckBox({ tabIndex: 1015375 });
                    $("#TxtTransaccion_TransaccionPedidos").dxLookup({ tabIndex: 1015376 });
                    $("#TxtTransaccion_Porcentaje").dxNumberBox({ tabIndex: 1015377 });

                    $('#TxtTransaccion_Porcentaje').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            CambiarTab("Dian", $rootScope.Edicion);
                            setTimeout(function (e) {
                                $("#TxtTransaccion_Dian_NroResolucion").focus();
                            }, 400);
                        }
                    });

                    //Dian 
                    $("#TxtTransaccion_Dian_NroResolucion").dxTextBox({ tabIndex: 1015378 });
                    $("#TxtTransaccion_Dian_Prefijo").dxTextBox({ tabIndex: 1015379 });
                    $("#TxtTransaccion_Dian_FechaInicial").dxDateBox({ tabIndex: 1015380 });
                    $("#TxtTransaccion_Dian_FechaFinal").dxDateBox({ tabIndex: 1015381 });
                    $("#TxtTransaccion_Dian_FechaAprobacion").dxDateBox({ tabIndex: 1015382 });
                    $("#TxtTransaccion_Dian_Desde").dxNumberBox({ tabIndex: 1015383 });
                    $("#TxtTransaccion_Dian_Hasta").dxNumberBox({ tabIndex: 1015384 });
                    $("#TxtTransaccion_Dian_ClaveTecnica").dxTextBox({ tabIndex: 1015385 });
                    $("#TxtTransaccion_Dian_AvisoRango").dxNumberBox({ tabIndex: 1015386 });
                    $("#TxtTransaccion_Dian_AvisoDias").dxNumberBox({ tabIndex: 1015387 });
                    $("#TxtTransaccion_Dian_Ambiente").dxLookup({ tabIndex: 1015388 });
                    $("#TxtTransaccion_Dian_ControlRangos").dxCheckBox({ tabIndex: 1015389 });
                    $("#TxtTransaccion_Dian_OrderReference").dxLookup({ tabIndex: 1015390 });
                    $("#TxtTransaccion_Dian_DespatchDocumentReference").dxLookup({ tabIndex: 1015391 });
                    $("#TxtTransaccion_Dian_ReceiptDocumentReference").dxLookup({ tabIndex: 1015392 });
                    $("#TxtTransaccion_Dian_AdditionalDocumentReference").dxLookup({ tabIndex: 1015393 });
                    $("#TxtTransaccion_Dian_Fecha_AdditionalDocument").dxLookup({ tabIndex: 1015394 });
                    $("#TxtTransaccion_Dian_IdSetDian").dxTextBox({ tabIndex: 1015395 });
                    $("#TxtTransaccion_Dian_FormatoResolucion").dxTextBox({ tabIndex: 1015396 });
                    $("#TxtTransaccion_Dian_POS_Tipo_Envio").dxLookup({ tabIndex: 1015397 });

                    $("#TxtTransaccion_Dian_POS_Tipo_Envio").dxLookup({
                        onClosed: function (e) {
                            setTimeout(function () {
                                CambiarTab("Parametros", $rootScope.Edicion);
                                $("#TxtTransaccion_Parametros_Referencia1").focus();
                            }, 400);
                        }
                    });

                    //Parametros
                    $("#TxtTransaccion_Parametros_Referencia1").dxCheckBox({ tabIndex: 1015398 });
                    $("#TxtTransaccion_Texto1").dxTextBox({ tabIndex: 1015399 });
                    $("#TxtTransaccion_Parametros_AlfaRef1").dxCheckBox({ tabIndex: 1015400 });
                    $("#TxtTransaccion_Parametros_Fechas").dxCheckBox({ tabIndex: 1015401 });
                    $("#TxtTransaccion_Fecha1").dxTextBox({ tabIndex: 1015402 });
                    $("#TxtTransaccion_Fecha2").dxTextBox({ tabIndex: 1015403 });
                    $("#TxtTransaccion_Fecha3").dxTextBox({ tabIndex: 1015404 });
                    $("#TxtTransaccion_Fecha4").dxTextBox({ tabIndex: 1015405 });

                    $('#TxtTransaccion_Parametros_Referencia1').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            var isChecked = $("#TxtTransaccion_Parametros_Referencia1").dxCheckBox('instance').option('value');
                            if (!isChecked) {
                                setTimeout(function (e) {
                                    $("#TxtTransaccion_Parametros_Fechas").focus();
                                }, 400);
                            }
                        }
                    });

                    $('#TxtTransaccion_Parametros_Fechas').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            var isChecked = $("#TxtTransaccion_Parametros_Fechas").dxCheckBox('instance').option('value');
                            if (!isChecked) {
                                setTimeout(function (e) {
                                    CambiarTab("Pagos", $rootScope.Edicion);
                                    $("#TxtTransaccion_Pagos_AplicaA").focus();
                                }, 400);
                            }
                        }
                    });

                    $('#TxtTransaccion_Fecha4').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            CambiarTab("Pagos", $rootScope.Edicion);
                            setTimeout(function (e) {
                                $("#TxtTransaccion_Pagos_AplicaA").focus();
                            }, 400);

                        }
                    });

                    //Pagos
                    $("#TxtTransaccion_Pagos_AplicaA").dxRadioGroup({ tabIndex: 1015406 });

                    $('#TxtTransaccion_Pagos_AplicaA').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            $("#TxtTransaccion_Pagos_TerceroDetalle").focus();
                        }
                    });

                    $("#TxtTransaccion_Pagos_TerceroDetalle").dxCheckBox({ tabIndex: 1015407 });
                    $("#TxtTransaccion_Pagos_Cuenta").dxCheckBox({ tabIndex: 1015408 });
                    $("#TxtTransaccion_Pagos_Base").dxCheckBox({ tabIndex: 1015409 });
                    $("#TxtTransaccion_Pagos_Detalle").dxCheckBox({ tabIndex: 1015410 });
                    $("#TxtTransaccion_Pagos_MuestraCxc_CxP").dxCheckBox({ tabIndex: 1015411 });
                    $("#TxtTransaccion_Pagos_Accion").dxRadioGroup({ tabIndex: 1015412 });

                    $('#TxtTransaccion_Pagos_Accion').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            $("#TxtTransaccion_Pagos_ReversaCartera").focus();
                        }
                    });

                    $("#TxtTransaccion_Pagos_ReversaCartera").dxCheckBox({ tabIndex: 1015413 });
                    $("#TxtTransaccion_Pagos_Concepto").dxLookup({ tabIndex: 1015414 });

                    $('#TxtTransaccion_Pagos_ReversaCartera').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            var isDisabled = $("#TxtTransaccion_Pagos_Concepto").dxLookup("instance").option("disabled");

                            if (isDisabled) {
                                CambiarTab("Impuestos", $rootScope.Edicion);
                                setTimeout(function (e) {
                                    $("#TxtTransaccion_Impto_ReteFteTercero").focus();
                                }, 400);
                            }
                        }
                    });

                    $("#TxtTransaccion_Pagos_Concepto").dxLookup({
                        onClosed: function (e) {
                            setTimeout(function (e) {
                                CambiarTab("Impuestos", $rootScope.Edicion);
                                $("#TxtTransaccion_Impto_ReteFteTercero").focus();
                            }, 400);
                        }
                    });

                    //Impuestos
                    $("#TxtTransaccion_Impto_ReteFteTercero").dxCheckBox({ tabIndex: 1015415 });
                    $("#TxtTransaccion_Impto_ReteIvaTercero").dxCheckBox({ tabIndex: 1015416 });
                    $("#TxtTransaccion_Impto_ReteCreeProducto").dxCheckBox({ tabIndex: 1015417 });

                    $('#TxtTransaccion_Impto_ReteCreeProducto').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            CambiarTab("Defecto", $rootScope.Edicion);
                            $("#TerceroDef").focus();
                        }
                    });

                    //Defecto
                    $("#TxtTransaccion_TerceroDef").dxLookup({ tabIndex: 1015418 });
                    $("#TxtTransaccion_FP_Anticipos").dxLookup({ tabIndex: 1015419 });
                    $("#TxtTransaccion_BodegaDef").dxLookup({ tabIndex: 1015420 });
                    $("#TxtTransaccion_BodegaAuxDef").dxLookup({ tabIndex: 1015421 });
                    $("#TxtTransaccion_SucursalDef").dxLookup({ tabIndex: 1015422 });
                    $("#TxtTransaccion_CCostoDef").dxLookup({ tabIndex: 1015423 });
                    $("#TxtTransaccion_SubCCostoDef").dxLookup({ tabIndex: 1015424 });
                    $("#TxtTransaccion_TransaccionDef").dxLookup({ tabIndex: 1015425 });
                    $("#TxtTransaccion_FPagoDef").dxLookup({ tabIndex: 1015426 });
                    $("#TxtTransaccion_CboCptoDocAdicional").dxLookup({ tabIndex: 1015427 });

                    //Botón de guardar registro
                    $("#BtnGuardarTransaccion").dxButton({ tabIndex: 1015428 });

                }, 500);
                break;
            case 2:
            case 3:
                setTimeout(function () {

                    //General
                    $("#txtTransaccion_Tipo").dxLookup({ tabIndex: 1015303 });
                    $("#TxtTransaccion_PuntoVenta").dxCheckBox({ tabIndex: 1015304 });
                    $("#TxtTransaccion_Activa").dxCheckBox({ tabIndex: 1015305 });
                    $("#TxtTransaccion_Precio_Unitario").dxLookup({ tabIndex: 1015306 });
                    $("#TxtTransaccion_Origen_Precio_Unitario").dxLookup({ tabIndex: 1015307 });

                    SrvRegistro.Obtener().then(function (data) {

                        let registro = data.Datos[0];

                        ClienteTramitado = registro.IntClienteTramitado;

                        $("#TxtTransaccion_Origen_Precio_Unitario").dxLookup({
                            onClosed: function (e) {
                                var tipo_docelec = $("#TxtTransaccion_TipoDocElectronico").dxLookup("instance").option("value")

                                if (tipo_docelec != 0) {
                                    $("#TxtTransaccion_Formato_lista").dxLookup({ tabIndex: -1 });
                                    if (ClienteTramitado == true) {
                                        $("#TxtTransaccion_Formato_centralizado").dxLookup({ tabIndex: 1015308 });
                                        $("#TxtTransaccion_Formato").dxNumberBox({ tabIndex: -1 });
                                        envia_foco_al_siguiente_campo(1015307);
                                    } else {
                                        $("#TxtTransaccion_Formato_centralizado").dxLookup({ tabIndex: -1 });
                                        $("#TxtTransaccion_Formato").dxNumberBox({ tabIndex: 1015308 });
                                        envia_foco_al_siguiente_campo(1015307);
                                    }
                                } else {
                                    $("#TxtTransaccion_Formato_lista").dxLookup({ tabIndex: 1015308 });
                                    $("#TxtTransaccion_Formato").dxNumberBox({ tabIndex: -1 });
                                    $("#TxtTransaccion_Formato_centralizado").dxLookup({ tabIndex: -1 });

                                    envia_foco_al_siguiente_campo(1015307);
                                }
                            }
                        });

                        var tipo_docelec = $("#TxtTransaccion_TipoDocElectronico").dxLookup("instance").option("value")

                        if (tipo_docelec != 0) {
                            if (ClienteTramitado == true) {
                                $("#TxtTransaccion_Formato_centralizado").dxLookup({
                                    onClosed: function (e) {
                                        envia_foco_al_siguiente_campo(1015308);
                                    }
                                });
                            } else {
                                $('#TxtTransaccion_Formato').keydown(function (data) {
                                    if (data.keyCode == 13 || data.keyCode == 113) {
                                        setTimeout(function (e) {
                                            $("#TxtTransaccion_Cuadre").focus();
                                        }, 400);
                                    }
                                });
                            }
                        } else {
                            $("#TxtTransaccion_Formato_lista").dxLookup({
                                onClosed: function (e) {
                                    envia_foco_al_siguiente_campo(1015308);
                                }
                            });
                        }
                    });



                    $("#TxtTransaccion_Cuadre").dxLookup({ tabIndex: 1015309 });
                    $("#TxtTransaccion_OperacionDoc").dxLookup({ tabIndex: 1015310 });
                    $("#TxtTransaccion_TipoDocElectronico").dxLookup({ tabIndex: 1015311 });
                    //$("#TxtTransaccion_ControlUVT").dxLookup({ tabIndex: 1015312 });

                    $("#TxtTransaccion_ControlConsecutivo").dxCheckBox({ tabIndex: 1015312 });
                    $("#TxtTransaccion_ControlFecha").dxCheckBox({ tabIndex: 1015313 });
                    $("#TxtTransaccion_BloqueoFecha").dxCheckBox({ tabIndex: 1015314 });
                    $("#TxtTransaccion_ValidaDocRef").dxCheckBox({ tabIndex: 1015315 });
                    $("#TxtTransaccion_IntControlFechaLote").dxCheckBox({ tabIndex: 1015316 });

                    if (Valores_Defecto.IntTempxUsuario) {
                        $("#TxtTransaccion_IntControlCreaEncabezadoDoc").dxCheckBox({ tabIndex: 1015317 });

                        $('#TxtTransaccion_IntControlCreaEncabezadoDoc').keydown(function (data) {
                            if (data.keyCode == 13 || data.keyCode == 113) {
                                CambiarTab("Documentos", $rootScope.Edicion);
                                setTimeout(function (e) {
                                    $("#TxtTransaccion_Sucursal").focus();
                                }, 400);
                            }
                        });
                    } else {
                        $("#TxtTransaccion_IntControlCreaEncabezadoDoc").dxCheckBox({ tabIndex: -1 });

                        $('#TxtTransaccion_IntControlFechaLote').keydown(function (data) {
                            if (data.keyCode == 13 || data.keyCode == 113) {
                                CambiarTab("Documentos", $rootScope.Edicion);
                                setTimeout(function (e) {
                                    $("#TxtTransaccion_Sucursal").focus();
                                }, 400);
                            }
                        });
                    }

                    ////Documentos
                    $("#TxtTransaccion_Sucursal").dxCheckBox({ tabIndex: 1015318 });
                    $("#TxtTransaccion_CCosto").dxCheckBox({ tabIndex: 1015319 });
                    $("#TxtTransaccion_SubCCosto").dxCheckBox({ tabIndex: 1015320 });
                    $("#TxtTransaccion_Clase").dxCheckBox({ tabIndex: 1015321 });
                    $("#TxtTransaccion_Vendedor").dxCheckBox({ tabIndex: 1015322 });
                    $("#TxtTransaccion_VendedorUsuario").dxCheckBox({ tabIndex: 1015323 });
                    $("#TxtTransaccion_Dependencia").dxCheckBox({ tabIndex: 1015324 });
                    $("#TxtTransaccion_Doc_ManejaDocRef").dxCheckBox({ tabIndex: 1015325 });
                    $("#TxtTransaccion_Doc_ManejaMoneda").dxCheckBox({ tabIndex: 1015326 });
                    $("#TxtTransaccion_Doc_Parametro1").dxCheckBox({ tabIndex: 1015327 });
                    $("#TxtTransaccion_Doc_Forma_Pago_Documento").dxCheckBox({ tabIndex: 1015328 });
                    $("#TxtTransaccion_Doc_Cpto_Doc_Adicional").dxCheckBox({ tabIndex: 1015329 });
                    $("#TxtTransaccion_Doc_Bodega").dxCheckBox({ tabIndex: 1015330 });
                    $("#TxtTransaccion_Doc_Bodega_Aux").dxCheckBox({ tabIndex: 1015331 });

                    //
                    $("#TxtTransaccion_Detalle_Sucursal").dxCheckBox({ tabIndex: 1015332 });
                    $("#TxtTransaccion_Detalle_CCosto").dxCheckBox({ tabIndex: 1015333 });
                    $("#TxtTransaccion_Detalle_SubCCosto").dxCheckBox({ tabIndex: 1015334 });
                    $("#TxtTransaccion_Detalle_Existencias").dxCheckBox({ tabIndex: 1015335 });
                    $("#TxtTransaccion_Detalle_Lote").dxCheckBox({ tabIndex: 1015336 });
                    $("#TxtTransaccion_Detalle_LoteVence").dxCheckBox({ tabIndex: 1015337 });
                    $("#TxtTransaccion_Detalle_Talla").dxCheckBox({ tabIndex: 1015338 });
                    $("#TxtTransaccion_Detalle_Color").dxCheckBox({ tabIndex: 1015339 });
                    $("#TxtTransaccion_Detalle_IntManSerie").dxCheckBox({ tabIndex: 1015340 });
                    $("#TxtTransaccion_Detalle_AutoincSerie").dxCheckBox({ tabIndex: 1015341 });
                    $("#TxtTransaccion_Detalle_IntManSerie1").dxCheckBox({ tabIndex: 1015342 });
                    $("#TxtTransaccion_Detalle_IntManSerie2").dxCheckBox({ tabIndex: 1015343 });
                    $("#TxtTransaccion_Detalle_IntManSerie3").dxCheckBox({ tabIndex: 1015344 });
                    $("#TxtTransaccion_Doc_Producto_Gratis").dxCheckBox({ tabIndex: 1015345 });
                    $("#TxtTransaccion_Detalle_ImpPlastico").dxCheckBox({ tabIndex: 1015346 });
                    $("#TxtTransaccion_Detalle_Fecha1").dxCheckBox({ tabIndex: 1015347 });
                    $("#TxtTransaccion_Detalle_Fecha2").dxCheckBox({ tabIndex: 1015348 });
                    $("#TxtTransaccion_Detalle_ManejaDocRef").dxCheckBox({ tabIndex: 1015349 });
                    $("#TxtTransaccion_Detalle_IntCampoProdDet").dxLookup({ tabIndex: 1015350 });

                    $('#TxtTransaccion_Detalle_Lote').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            var isChecked = $("#TxtTransaccion_Detalle_Lote").dxCheckBox('instance').option('value');
                            if (!isChecked) {
                                setTimeout(function (e) {
                                    $("#TxtTransaccion_Detalle_Talla").focus();
                                }, 400);
                            }
                        }
                    });
                    //
                    $("#TxtTransaccion_Doc_Tributarios_Iva").dxLookup({ tabIndex: 1015351 });
                    $("#TxtTransaccion_Doc_Tributarios_Factura").dxLookup({ tabIndex: 1015352 });
                    $("#TxtTransaccion_Doc_IntIvaIncluido").dxCheckBox({ tabIndex: 1015353 });
                    $("#TxtTransaccion_Doc_IntManImpuesto1").dxCheckBox({ tabIndex: 1015354 });
                    $("#TxtTransaccion_Doc_IntManImpuesto2").dxCheckBox({ tabIndex: 1015355 });
                    $("#TxtTransaccion_Tribu_Actualiza_Iva_Incluido").dxCheckBox({ tabIndex: 1015356 });
                    $("#TxtTransaccion_Tribu_FormatoFecha_Corta_Larga").dxCheckBox({ tabIndex: 1015357 });
                    $("#TxtTransaccion_Doc_Decimales_Detalle").dxNumberBox({ tabIndex: 1015358 });
                    $("#TxtTransaccion_Doc_Decimales_Cartera").dxNumberBox({ tabIndex: 1015359 });
                    $("#TxtTransaccion_Doc_Decimales_Totales").dxNumberBox({ tabIndex: 1015360 });
                    //
                    $("#TxtTransaccion_Doc_Plazo").dxRadioGroup({ tabIndex: 1015361 });
                    $("#TxtTransaccion_Doc_Margen").dxRadioGroup({ tabIndex: 1015362 });

                    $('#TxtTransaccion_Doc_Margen').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            $("#TxtTransaccion_Observacion_Tercero").focus();
                        }
                    });

                    $("#TxtTransaccion_Observacion_Tercero").dxCheckBox({ tabIndex: 1015363 });

                    $("#TxtTransaccion_Doc_Observaciones").dxTextArea({ tabIndex: 1015364 });

                    $('#TxtTransaccion_Doc_Observaciones').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            CambiarTab("Cartera", $rootScope.Edicion);
                            setTimeout(function (e) {
                                $("#TxtTransaccion_Cartera_CuentaCobrar").focus();
                            }, 400);
                        }
                    });

                    //Cartera
                    $("#TxtTransaccion_Cartera_CuentaCobrar").dxCheckBox({ tabIndex: 1015365 });
                    $("#TxtTransaccion_Cartera_CuentaPagar").dxCheckBox({ tabIndex: 1015366 });
                    $("#TxtTransaccion_Cartera_CapturaCartera").dxCheckBox({ tabIndex: 1015367 });
                    $("#TxtTransaccion_Cartera_CarteraPredeterm").dxCheckBox({ tabIndex: 1015368 });
                    $("#TxtTransaccion_Cartera_IntManCuotas").dxCheckBox({ tabIndex: 1015369 });
                    $("#TxtTransaccion_Cartera_IntIntervaloCuotas").dxLookup({ tabIndex: 1015370 });
                    $("#TxtTransaccion_Cartera_IntCapPorIntereses").dxLookup({ tabIndex: 1015371 });
                    $("#TxtTransaccion_Cartera_IntManInteres").dxLookup({ tabIndex: 1015372 });
                    $("#TxtTransaccion_Cartera_TotalNeto").dxRadioGroup({ tabIndex: 1015373 });

                    $('#TxtTransaccion_Cartera_TotalNeto').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            $("#TxtTransaccion_Cartera_TotalManual").focus();
                        }
                    });

                    $("#TxtTransaccion_Cartera_TotalManual").dxCheckBox({ tabIndex: 1015374 });
                    $("#TxtTransaccion_Cartera_AsumeCantidad").dxLookup({ tabIndex: 1015375 });
                    $("#TxtTransaccion_Cartera_CantidadMinima").dxNumberBox({ tabIndex: 1015376 });
                    $("#TxtTransaccion_Cartera_CargarConF8").dxCheckBox({ tabIndex: 1015377 });
                    $("#TxtTransaccion_Cartera_Maneja_Descuento").dxLookup({ tabIndex: 1015378 });
                    $("#TxtTransaccion_Cartera_Captura_Porcentaje_Descuento").dxLookup({ tabIndex: 1015379 });
                    $("#TxtTransaccion_Cartera_Captura_Descuento").dxCheckBox({ tabIndex: 1015380 });
                    $("#TxtTransaccion_Cartera_Descuento_Aplicacion").dxLookup({ tabIndex: 1015381 });
                    $("#TxtTransaccion_Cartera_Descuento_Prioridad1").dxLookup({ tabIndex: 1015382 });
                    $("#TxtTransaccion_Cartera_Descuento_Prioridad2").dxLookup({ tabIndex: 1015383 });
                    $("#TxtTransaccion_Cartera_Descuento_Prioridad3").dxLookup({ tabIndex: 1015384 });

                    $("#TxtTransaccion_Cartera_Descuento_Prioridad3").dxLookup({
                        onClosed: function (e) {
                            setTimeout(function (e) {
                                CambiarTab("Inventarios", $rootScope.Edicion);
                                envia_foco_al_siguiente_campo(1015384);
                            }, 400);
                        }
                    });

                    //Inventarios
                    $("#txtTransaccion_TipoMvto").dxLookup({ tabIndex: 1015385 });
                    $("#txtTransaccion_Costeo").dxLookup({ tabIndex: 1015386 });
                    $("#TxtTransaccion_Control_Existencias").dxRadioGroup({ tabIndex: 1015387 });

                    $('#TxtTransaccion_Control_Existencias').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            $("#TxtTransaccion_PermiteAjuste").focus();
                        }
                    });


                    $("#TxtTransaccion_PermiteAjuste").dxCheckBox({ tabIndex: 1015388 });
                    $("#TxtTransaccion_Mensaje_Minimo").dxCheckBox({ tabIndex: 1015389 });
                    $("#TxtTransaccion_Validad_Cantidad").dxCheckBox({ tabIndex: 1015390 });
                    $("#TxtTransaccion_MuestraCosto").dxCheckBox({ tabIndex: 1015391 });
                    $("#TxtTransaccion_CapturaCosto").dxCheckBox({ tabIndex: 1015392 });
                    $("#TxtTransaccion_Valida_Costo").dxRadioGroup({ tabIndex: 1015393 });

                    $('#TxtTransaccion_Valida_Costo').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            setTimeout(function (e) {
                                $("#txtTransaccion_IntCalculoFactor").focus();
                            }, 400);
                        }
                    });

                    $("#txtTransaccion_IntCalculoFactor").dxCheckBox({ tabIndex: 1015394 });
                    $("#txtTransaccion_IntManFactor").dxCheckBox({ tabIndex: 1015395 });
                    $("#txtTransaccion_StrFactorTexto").dxTextBox({ tabIndex: 1015396 });
                    $("#txtTransaccion_IntAsignaFactor").dxLookup({ tabIndex: 1015397 });
                    $("#txtTransaccion_IntNoCantidadFactor").dxCheckBox({ tabIndex: 1015398 });
                    $("#txtTransaccion_IntCantidadxFactor").dxCheckBox({ tabIndex: 1015399 });

                    $('#txtTransaccion_IntCantidadxFactor').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            CambiarTab("Pedidos", $rootScope.Edicion);
                            setTimeout(function (e) {
                                $("#TxtTransaccion_ManejaPedido").focus();
                            }, 400);
                        }
                    });

                    //Pedidos
                    $("#TxtTransaccion_ManejaPedido").dxCheckBox({ tabIndex: 1015400 });
                    $("#TxtTransaccion_Transaccion").dxLookup({ tabIndex: 1015401 });
                    $("#TxtTransaccion_GestionPedidos").dxCheckBox({ tabIndex: 1015402 });
                    $("#TxtTransaccion_Pedido").dxLookup({ tabIndex: 1015403 });

                    $('#TxtTransaccion_ManejaPedido').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            var isChecked = $("#TxtTransaccion_ManejaPedido").dxCheckBox('instance').option('value');
                            if (!isChecked) {
                                setTimeout(function (e) {
                                    $("#TxtTransaccion_GestionPedidos").focus();
                                }, 400);
                            } else {
                                setTimeout(function (e) {
                                    $("#TxtTransaccion_Transaccion").focus();
                                }, 400);
                            }
                        }
                    });


                    $("#TxtTransaccion_ManejaPuntos").dxLookup({ tabIndex: 1015404 });
                    $("#TxtTransaccion_DatVencePuntos").dxDateBox({ tabIndex: 1015405 });
                    $("#TxtTransaccion_GeneraDocAux").dxCheckBox({ tabIndex: 1015406 });
                    $("#TxtTransaccion_BodegaAux").dxCheckBox({ tabIndex: 1015407 });
                    $("#TxtTransaccion_TerceroAux").dxCheckBox({ tabIndex: 1015408 });
                    $("#TxtTransaccion_DocAuxCartera").dxCheckBox({ tabIndex: 1015409 });
                    $("#TxtTransaccion_TransaccionPedidos").dxLookup({ tabIndex: 1015410 });
                    $("#TxtTransaccion_Porcentaje").dxNumberBox({ tabIndex: 1015411 });

                    $('#TxtTransaccion_Porcentaje').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            CambiarTab("Dian", $rootScope.Edicion);
                            setTimeout(function (e) {
                                $("#TxtTransaccion_Dian_NroResolucion").focus();
                            }, 400);
                        }
                    });

                    //Dian 
                    $("#TxtTransaccion_Dian_NroResolucion").dxTextBox({ tabIndex: 1015412 });
                    $("#TxtTransaccion_Dian_Prefijo").dxTextBox({ tabIndex: 1015413 });
                    $("#TxtTransaccion_Dian_FechaInicial").dxDateBox({ tabIndex: 1015414 });
                    $("#TxtTransaccion_Dian_FechaFinal").dxDateBox({ tabIndex: 1015415 });
                    $("#TxtTransaccion_Dian_FechaAprobacion").dxDateBox({ tabIndex: 1015416 });
                    $("#TxtTransaccion_Dian_Desde").dxNumberBox({ tabIndex: 1015417 });
                    $("#TxtTransaccion_Dian_Hasta").dxNumberBox({ tabIndex: 1015418 });
                    $("#TxtTransaccion_Dian_ClaveTecnica").dxTextBox({ tabIndex: 1015419 });
                    $("#TxtTransaccion_Dian_AvisoRango").dxNumberBox({ tabIndex: 1015420 });
                    $("#TxtTransaccion_Dian_AvisoDias").dxNumberBox({ tabIndex: 1015421 });
                    $("#TxtTransaccion_Dian_Ambiente").dxLookup({ tabIndex: 1015422 });
                    $("#TxtTransaccion_Dian_ControlRangos").dxCheckBox({ tabIndex: 1015423 });
                    $("#TxtTransaccion_Dian_ManejaAnexos").dxCheckBox({ tabIndex: 1015424 });
                    $("#TxtTransaccion_Dian_EnviaEmailDependencia").dxCheckBox({ tabIndex: 1015425 });
                    $("#TxtTransaccion_Dian_Mandatario").dxCheckBox({ tabIndex: 1015426 });
                    $("#TxtTransaccion_Dian_AgrupaDetalle").dxCheckBox({ tabIndex: 1015427 });
                    $("#TxtTransaccion_Dian_OrderReference").dxLookup({ tabIndex: 1015428 });
                    $("#TxtTransaccion_Dian_DespatchDocumentReference").dxLookup({ tabIndex: 1015429 });
                    $("#TxtTransaccion_Dian_ReceiptDocumentReference").dxLookup({ tabIndex: 1015430 });
                    $("#TxtTransaccion_Dian_AdditionalDocumentReference").dxLookup({ tabIndex: 1015431 });
                    $("#TxtTransaccion_Dian_Fecha_AdditionalDocument").dxLookup({ tabIndex: 1015432 });
                    $("#TxtTransaccion_Dian_IdSetDian").dxTextBox({ tabIndex: 1015433 });
                    $("#TxtTransaccion_Dian_FormatoResolucion").dxTextBox({ tabIndex: 1015434 });
                    $("#TxtTransaccion_Dian_POS_Tipo_Envio").dxLookup({ tabIndex: 1015435 });

                    $("#TxtTransaccion_Dian_POS_Tipo_Envio").dxLookup({
                        onClosed: function (e) {
                            setTimeout(function () {
                                CambiarTab("Parametros", $rootScope.Edicion);
                                $("#TxtTransaccion_Parametros_Referencia1").focus();
                            }, 400);
                        }
                    });

                    //Parametros
                    $("#TxtTransaccion_Parametros_Referencia1").dxCheckBox({ tabIndex: 1015436 });
                    $("#TxtTransaccion_Texto1").dxTextBox({ tabIndex: 1015437 });
                    $("#TxtTransaccion_Parametros_AlfaRef1").dxCheckBox({ tabIndex: 1015438 });
                    $("#TxtTransaccion_Parametros_Fechas").dxCheckBox({ tabIndex: 1015439 });
                    $("#TxtTransaccion_Fecha1").dxTextBox({ tabIndex: 1015440 });
                    $("#TxtTransaccion_Fecha2").dxTextBox({ tabIndex: 1015441 });
                    $("#TxtTransaccion_Fecha3").dxTextBox({ tabIndex: 1015442 });
                    $("#TxtTransaccion_Fecha4").dxTextBox({ tabIndex: 1015443 });
                    $("#TxtTransaccion_TerceroRefCia").dxCheckBox({ tabIndex: 1015444 });
                    $("#TxtTransaccion_TextoNombre").dxTextBox({ tabIndex: 1015445 });

                    $('#TxtTransaccion_Parametros_Referencia1').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            var isChecked = $("#TxtTransaccion_Parametros_Referencia1").dxCheckBox('instance').option('value');
                            if (!isChecked) {
                                setTimeout(function (e) {
                                    $("#TxtTransaccion_Parametros_Fechas").focus();
                                }, 400);
                            }
                        }
                    });

                    $('#TxtTransaccion_Parametros_Fechas').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            var isChecked = $("#TxtTransaccion_Parametros_Fechas").dxCheckBox('instance').option('value');
                            if (!isChecked) {
                                setTimeout(function (e) {
                                    $("#TxtTransaccion_TerceroRefCia").focus();
                                }, 400);
                            }
                        }
                    });

                    $('#TxtTransaccion_TerceroRefCia').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            var isChecked = $("#TxtTransaccion_TerceroRefCia").dxCheckBox('instance').option('value');
                            if (!isChecked) {
                                setTimeout(function (e) {
                                    CambiarTab("Pagos", $rootScope.Edicion);
                                    $("#TxtTransaccion_Pagos_AplicaA").focus();
                                }, 400);
                            }
                        }
                    });

                    $('#TxtTransaccion_TextoNombre').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            CambiarTab("Pagos", $rootScope.Edicion);
                            setTimeout(function (e) {
                                $("#TxtTransaccion_Pagos_AplicaA").focus();
                            }, 400);

                        }
                    });

                    //Pagos
                    $("#TxtTransaccion_Pagos_AplicaA").dxRadioGroup({ tabIndex: 1015446 });

                    $('#TxtTransaccion_Pagos_AplicaA').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            $("#TxtTransaccion_Pagos_TerceroDetalle").focus();
                        }
                    });

                    $("#TxtTransaccion_Pagos_TerceroDetalle").dxCheckBox({ tabIndex: 1015447 });
                    $("#TxtTransaccion_Pagos_Tercero2Detalle").dxCheckBox({ tabIndex: 1015448 });
                    $("#TxtTransaccion_Pagos_Cuenta").dxCheckBox({ tabIndex: 1015449 });
                    $("#TxtTransaccion_Pagos_Base").dxCheckBox({ tabIndex: 1015450 });
                    $("#TxtTransaccion_Pagos_Beneficiario").dxCheckBox({ tabIndex: 1015451 });
                    $("#TxtTransaccion_Pagos_Detalle").dxCheckBox({ tabIndex: 1015452 });
                    $("#TxtTransaccion_Pagos_MuestraCxc_CxP").dxCheckBox({ tabIndex: 1015453 });
                    $("#TxtTransaccion_Pagos_Bloqueo_NoTercero").dxCheckBox({ tabIndex: 1015454 });
                    $("#TxtTransaccion_Pagos_Accion").dxRadioGroup({ tabIndex: 1015455 });

                    $('#TxtTransaccion_Pagos_Accion').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            $("#TxtTransaccion_Pagos_ReversaCartera").focus();
                        }
                    });

                    $("#TxtTransaccion_Pagos_ReversaCartera").dxCheckBox({ tabIndex: 1015456 });
                    $("#TxtTransaccion_Pagos_Concepto").dxLookup({ tabIndex: 1015457 });
                    $("#TxtTransaccion_Pagos_OrigenConcepto").dxLookup({ tabIndex: 1015458 });


                    $('#TxtTransaccion_Pagos_ReversaCartera').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            var isDisabled = $("#TxtTransaccion_Pagos_Concepto").dxLookup("instance").option("disabled");

                            if (isDisabled) {
                                envia_foco_al_siguiente_campo(1015458);
                            }
                        }
                    });

                    $("#TxtTransaccion_Pagos_OrigenConcepto").dxLookup({
                        onClosed: function (e) {
                            setTimeout(function (e) {
                                CambiarTab("Impuestos", $rootScope.Edicion);
                                $("#TxtTransaccion_Impto_ReteFteTercero").focus();
                            }, 400);
                        }
                    });

                    //Impuestos
                    $("#TxtTransaccion_Impto_ReteFteTercero").dxCheckBox({ tabIndex: 1015459 });
                    $("#TxtTransaccion_Impto_ReteIvaTercero").dxCheckBox({ tabIndex: 1015460 });
                    $("#TxtTransaccion_Impto_ReteCreeProducto").dxCheckBox({ tabIndex: 1015461 });


                    $('#TxtTransaccion_Impto_ReteCreeProducto').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            CambiarTab("Defecto", $rootScope.Edicion);
                            $("#TerceroDef").focus();
                        }
                    });

                    //Defecto
                    $("#TxtTransaccion_TerceroDef").dxLookup({ tabIndex: 1015462 });
                    $("#TxtTransaccion_TerceroAuxDef").dxLookup({ tabIndex: 1015463 });
                    $("#TxtTransaccion_FP_Anticipos").dxLookup({ tabIndex: 1015464 });
                    $("#TxtTransaccion_BodegaDef").dxLookup({ tabIndex: 1015465 });
                    $("#TxtTransaccion_BodegaAuxDef").dxLookup({ tabIndex: 1015466 });
                    $("#TxtTransaccion_SucursalDef").dxLookup({ tabIndex: 1015467 });
                    $("#TxtTransaccion_CCostoDef").dxLookup({ tabIndex: 1015468 });
                    $("#TxtTransaccion_SubCCostoDef").dxLookup({ tabIndex: 1015469 });
                    $("#TxtTransaccion_TransaccionDef").dxLookup({ tabIndex: 1015470 });
                    $("#TxtTransaccion_FPagoDef").dxLookup({ tabIndex: 1015471 });
                    $("#TxtTransaccion_CboCptoDocAdicional").dxLookup({ tabIndex: 1015472 });

                    $("#TxtTransaccion_CboCptoDocAdicional").dxLookup({
                        onClosed: function (e) {
                            setTimeout(function (e) {
                                CambiarTab("CamposFormatos", $rootScope.Edicion);
                                envia_foco_al_siguiente_campo(1015472);
                            }, 400);
                        }
                    });

                    //Campos Formatos
                    $("#TxtTransaccion_CamposFormatos_StrNombreComercialAdd").dxTextBox({ tabIndex: 1015473 });
                    $("#TxtTransaccion_CamposFormatos_StrDireccionAdd").dxTextBox({ tabIndex: 1015474 });
                    $("#TxtTransaccion_CamposFormatos_StrTelefonoAdd").dxTextBox({ tabIndex: 1015475 });
                    $("#TxtTransaccion_CamposFormatos_StrCorreoAdd").dxTextBox({ tabIndex: 1015476 });
                    $("#TxtTransaccion_CamposFormatos_StrCiudadAdd").dxTextBox({ tabIndex: 1015477 });

                    //Botón de guardar registro
                    $("#BtnGuardarTransaccion").dxButton({ tabIndex: 1015478 });

                }, 1000);
                break;
            default:
        }
    }

    /**
     * Campos del formulario
     **/
    // Código
    $("#TxtTransaccion_Codigo").dxTextBox({
        label: "Código",
        tabIndex: 1015301,
        name: "controlTxtTransaccion_Codigo",
        accessKey: "IntIdTransaccion",
        onValueChanged: function (data) {
            Datos_Codigo = data.value;

            $('#TxtTransaccion_Codigo').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTransaccionGestion,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
                    }, {
                        type: 'stringLength',
                        max: 50,
                        min: 1,
                        message: "Código no puede ser mayor a 50 caracteres."
                    }, {
                        type: "pattern",
                        pattern: "^[a-zA-Z0-9]+$",
                        message: "Código no permite caracteres especiales."
                    }]
            });
        },
    }).dxValidator({
        validationGroup: GrupoValidarTransaccionGestion,
        validationRules: [
            {
                type: 'required',
                message: 'Código requerido.'
            }, {
                type: 'stringLength',
                max: 50,
                min: 1,
                message: "Código no puede ser mayor a 50 caracteres."
            }, {
                type: "pattern",
                pattern: "^[a-zA-Z0-9]+$",
                message: "Código no permite caracteres especiales."
            }]
    });

    // Descripción
    $("#TxtTransaccion_Descripcion").dxTextBox({
        label: "Descripción",
        tabIndex: 1015302,
        name: "controlTxtTransaccion_Descripcion",
        onValueChanged: function (data) {
            Datos_Descripcion = data.value;

            $('#TxtTransaccion_Descripcion').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTransaccionGestion,
                validationRules: [{
                    type: "required",
                    message: "Descripción requerida."
                }, {
                    type: "stringLength",
                    max: 50,
                    min: 1,
                    message: "Descripción no puede ser mayor a 50 caracteres."
                }]
            });
        },
        onKeyDown: function (data) {
            if (data.event.keyCode == "13") {
                CambiarTab("General", $rootScope.Edicion);
            }
        },

    }).dxValidator({
        validationGroup: GrupoValidarTransaccionGestion,
        validationRules: [{
            type: "required",
            message: "Descripción requerida."
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Descripción no puede ser mayor a 50 caracteres."
        }]
    });

    /**
     * Pestaña General
     * Campos Happgi plus
     **/
    // Tipo transacción
    SrvTransacciones.ObtenerPermiso('2310213').then(function (permiso) {
        //SrvDatosFijos.ConsultarTipoCausacion().then(function (Datos) {
        //Se debe validar como es la negociacion con algunos clientes que si tienen tipo documento: causacion
        var Datos = [
            { Codigo: 1, Descripcion: "Documentos" },
            { Codigo: 2, Descripcion: "Pagos" }
        ];
        //Si el usuario tiene permisos de causaciones entonces le debe permitir seleccionar la opcion de causacion
        try {
            if (permiso[0].Activado) {
                Datos = [
                    { Codigo: 1, Descripcion: "Documentos" },
                    { Codigo: 2, Descripcion: "Pagos" },
                    { Codigo: 3, Descripcion: "Causaciones" }
                ];
            } else {
                Datos = [
                    { Codigo: 1, Descripcion: "Documentos" },
                    { Codigo: 2, Descripcion: "Pagos" }
                ];
            }
        } catch (e) {

        }


        Lista_Datos_Tipo_Causacion = Datos;
        CargarListaLookupC("", "txtTransaccion_Tipo", "", "Codigo", "Descripcion");
        $("#txtTransaccion_Tipo").dxLookup({
            label: "Tipo",
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            items: Datos,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            searchEnabled: true,
            onValueChanged: function (data) {
                Datos_Tipo_Causacion = data.value;

                if (Datos_Tipo_Causacion == 2) {
                    $("#TxtTransaccion_Pagos_Concepto").dxLookup({ disabled: false });
                } else {

                    try {
                        $("#TxtTransaccion_Pagos_Concepto").dxLookup({ disabled: true });
                    } catch (e) {

                    }

                    if (Datos_Pagos_ReversaCartera == 1) {
                        $("#TxtTransaccion_Pagos_Concepto").dxLookup({ disabled: false });
                        $("#TxtTransaccion_Pagos_StrTipoCarteraDiferencia").dxLookup({ disabled: false });
                    } else {
                        $("#TxtTransaccion_Pagos_Concepto").dxLookup({ disabled: true });
                        $("#TxtTransaccion_Pagos_StrTipoCarteraDiferencia").dxLookup({ disabled: true });
                    }
                }
            }
        });

        $("#txtTransaccion_Tipo").dxLookup({ value: Lista_Datos_Tipo_Causacion[SeleccionarItem(Lista_Datos_Tipo_Causacion, 1)].Codigo });
    });
    // Punto Venta
    $("#TxtTransaccion_PuntoVenta").dxCheckBox({
        //tabIndex: 100,
        text: 'Punto Venta',
        onValueChanged: function (data) {
            Datos_PuntoVenta = (data.value == true || data.value == "1") ? 1 : 0;
        }
    });

    // No se están usando en el HTML
    //SrvDatosFijos.ConsultarValidacionF3().then(function (Datos) {
    //    Lista_Datos_Validacion_F3 = Datos;
    //    $("#TxtTransaccion_ValidacionF3").dxSelectBox({
    //        //tabIndex: 100,
    //        dataSource: Datos,
    //        visible: false,
    //        displayExpr: "Descripcion",
    //        valueExpr: "Codigo",
    //        value: 0,
    //        searchEnabled: true,
    //        onValueChanged: function (data) {
    //            Datos_Validacion_F3 = data.value;
    //        }
    //    });
    //    $("#TxtTransaccion_ValidacionF3").dxSelectBox({ value: Lista_Datos_Validacion_F3[SeleccionarItem(Lista_Datos_Validacion_F3, 0)].Codigo });
    //});


    // Precio Unitario
    SrvDatosFijos.ConsultarTipoPrecioUnitario().then(function (Datos) {
        Lista_Datos_Tipo_Precio_Unitario = Datos;
        CargarListaLookupC("", "TxtTransaccion_Precio_Unitario", "", "Codigo", "Descripcion");
        $("#TxtTransaccion_Precio_Unitario").dxLookup({
            label: "Precio Unitario",
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            items: Datos,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            searchEnabled: true,
            onValueChanged: function (data) {
                Datos_Precio_Unitario = data.value;
                if (Datos_Precio_Unitario == 1 || Datos_Precio_Unitario == 3 || Datos_Precio_Unitario == 6) {
                    $("#TxtTransaccion_Origen_Precio_Unitario").dxLookup({ disabled: false })
                } else {
                    $("#TxtTransaccion_Origen_Precio_Unitario").dxLookup({ disabled: true })
                }
            }
        });
        $("#TxtTransaccion_Precio_Unitario").dxLookup({ value: Lista_Datos_Tipo_Precio_Unitario[SeleccionarItem(Lista_Datos_Tipo_Precio_Unitario, 0)].Codigo });
    });


    CargarListaLookupC("", "TxtTransaccion_Origen_Precio_Unitario", "", "Codigo", "Descripcion");
    $("#TxtTransaccion_Origen_Precio_Unitario").dxLookup({
        label: "Origen Precio Unitario",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        items: Lista_Origen_Precio_Unitario,
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        value: 0,
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Origen_Precio_Unitario = data.value;
        }
    });

    // Estado transacción
    $("#TxtTransaccion_Activa").dxCheckBox({
        tabIndex: 3,
        text: 'Activa',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Activa = data.value;
        }
    });

    /**
     * Formato para edición Happgi Plus y Happgi Lite
     * Happgi Plus
     **/
    // Formato no electronico
    CargarListaLookupC("/api/FormatosNet/ConsultarTodoNew?valida_permiso=false", "TxtTransaccion_Formato_lista", "", "IntIdFormato", "StrNombre");
    $("#TxtTransaccion_Formato_lista").dxLookup({
        label: "Formato",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        displayExpr: "StrNombre",
        valueExpr: "IntIdFormato",
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Transaccion_Formato = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Formato_lista").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(index);
        },
    });

    //Formato Plataforma FE
    $("#TxtTransaccion_Formato").dxNumberBox({
        label: "Formato",
        min: 0,
        onValueChanged: function (data) {
            Datos_Transaccion_IntFormatoPlataformaFE = data.value;
        }
    });

    //Formato electronico centralizado   
    CargarListaLookupC("", "TxtTransaccion_Formato_centralizado", "", "IntIdFormato", "StrNombre");
    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/FormatosNet/ConsultarFormatosCen',
        headers:
        {
            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
        },
        success: function (datos) {
            $("#TxtTransaccion_Formato_centralizado").dxLookup({
                label: "Formato Electrónico",
                dataSource: datos,
                placeholder: "",
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                displayExpr: "StrNombre",
                valueExpr: "IntIdFormato",
                searchEnabled: true,
                onValueChanged: function (data) {
                    Datos_Transaccion_Formato = data.value;
                },
                onClosed: function (e) {
                    var index = $("#TxtTransaccion_Formato_centralizado").dxLookup("instance").option().tabIndex;
                    envia_foco_al_siguiente_campo(index);
                },
            });
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    /**
     * Formato para Happgi Lite
     **/
    // Formato
    $("#TxtTransaccion_Doc_Formato_Factura").dxNumberBox({
        label: "Formato Factura",
        tabIndex: 38,
        onValueChanged: function (data) {
            Datos_Transaccion_Formato = data.value;
        },
        onContentReady: function (e) {
            $('#TxtTransaccion_Doc_Formato_Factura').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    CambiarTab("Parametros", $rootScope.Edicion);
                    $("#TxtTransaccion_Parametros_Referencia1").focus();
                }
            });
        }
    });

    // Cuadre
    CargarListaLookupC("/api/DatosFijos/ConsultarOperacionesNew/", "TxtTransaccion_Cuadre", "", "Codigo", "Descripcion");
    $("#TxtTransaccion_Cuadre").dxLookup({
        label: "Cuadre",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        valueExpr: "Codigo",
        displayExpr: "Descripcion",
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Transaccion_Cuadre = data.value;
        },
    });


    // Operación Documento
    CargarListaLookupC("/api/DatosFijos/ConsultarOperacionesNew/", "TxtTransaccion_OperacionDoc", "", "Codigo", "Descripcion");
    $("#TxtTransaccion_OperacionDoc").dxLookup({
        label: "Operación Doc.",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        valueExpr: "Codigo",
        displayExpr: "Descripcion",
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Transaccion_OperacionDoc = data.value;
        },
    });

    // Tipo Documento Electrónico
    CargarListaLookupC("/api/DatosFijos/ConsultarTipoDocumentoElectronicoNew/", "TxtTransaccion_TipoDocElectronico", "", "Codigo", "Descripcion");
    $("#TxtTransaccion_TipoDocElectronico").dxLookup({
        label: "Tipo Documento Electrónico",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        valueExpr: "Codigo",
        displayExpr: "Descripcion",
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Transaccion_TipoDocElectronico = data.value;
            TeclaEnterTransacciones_TipoDocElectronico();
        },
    });

    // Control UVT
    //CargarListaLookupC("/api/DatosFijos/ControlUvtNew/", "TxtTransaccion_ControlUVT", "", "Codigo", "Descripcion");
    //$("#TxtTransaccion_ControlUVT").dxLookup({
    //    label: "Control UVT",
    //    dropDownOptions: {
    //        hideOnOutsideClick: true,
    //        showTitle: true,
    //    },
    //    valueExpr: "Codigo",
    //    displayExpr: "Descripcion",
    //    searchEnabled: true,
    //    onValueChanged: function (data) {
    //        Datos_Transaccion_ControlUVT = data.value;
    //    },
    //});

    // Control Consecutivo
    $("#TxtTransaccion_ControlConsecutivo").dxCheckBox({
        tabIndex: 7,
        text: 'Control Consecutivo',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_ControlConsecutivo = data.value;
        }
    });

    //Campos Happgi Plus

    $("#TxtTransaccion_ControlFecha").dxCheckBox({
        //tabIndex: 1006,
        text: 'Control Fecha',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_ControlFecha = data.value;
        }
    });

    $("#TxtTransaccion_BloqueoFecha").dxCheckBox({
        //tabIndex: 1006,
        text: 'Bloqueo Fecha',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_BloqueoFecha = data.value;
        }
    });

    $("#TxtTransaccion_NoControlPeriodo").dxCheckBox({
        //tabIndex: 1006,
        text: 'No Control Periodo',
        visible: false,
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_NoControlPeriodo = data.value;
        }
    });

    $("#TxtTransaccion_ValidaDocRef").dxCheckBox({
        //tabIndex: 1006,
        text: 'Valida Doc Ref',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_ValidaDocRef = data.value;
        }
    });

    $("#TxtTransaccion_IntControlFechaLote").dxCheckBox({
        //tabIndex: 1006,
        text: 'Control Fecha Lote',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_IntControlFechaLote = data.value;
        }
    });

    var Datos_IntOpcionImpresion = 0;   // TEMPORAL, BORRAR CUANDO SE HABILITE LA OPCIÓN
    // Opciones de impresión
    $("#Transaccion_IntOpcionImpresion").dxRadioGroup({
        //tabIndex: 20,
        items: datos_opcionesImpresion,
        hint: 'Controla lo que pasará con la factura de venta (documento o archivo PDF) después de enviado a la DIAN.',
        layout: "horizontal",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_IntOpcionImpresion = data.value;

            // Abrir documento en una nueva pestaña
            if (Datos_IntOpcionImpresion == 0) {
                $("#Transaccion_OpcionImpresion_NuevaPestana").show();
                $("#Transaccion_OpcionImpresion_MismaPestana").hide();
                $("#Transaccion_OpcionImpresion_ImpresionDirecta").hide();
            }

            // Abrir documento en la misma pestaña dentro de una ventana modal
            if (Datos_IntOpcionImpresion == 1) {
                $("#Transaccion_OpcionImpresion_NuevaPestana").hide();
                $("#Transaccion_OpcionImpresion_MismaPestana").show();
                $("#Transaccion_OpcionImpresion_ImpresionDirecta").hide();
            }

            // Impresión directa
            if (Datos_IntOpcionImpresion == 2) {
                // Mostrar pasos configuración agente
                $("#Transaccion_OpcionImpresion_NuevaPestana").hide();
                $("#Transaccion_OpcionImpresion_MismaPestana").hide();
                $("#Transaccion_OpcionImpresion_ImpresionDirecta").show();
            }
        }
    });

    if (Valores_Defecto.IntTempxUsuario) {
        $("#TxtTransaccion_IntControlCreaEncabezadoDoc").dxCheckBox({
            //tabIndex: 1006,
            disabled: false,
            text: 'Crea Encabezado POS',
            onValueChanged: function (data) {
                if (data.value == true)
                    data.value = 1;
                else
                    data.value = 0;
                Datos_IntControlCreaEncabezadoDoc = data.value;
            }
        });

        $("#Transaccion_IntOpcionImpresion").dxRadioGroup({ disabled: false });
    } else {
        $("#TxtTransaccion_IntControlCreaEncabezadoDoc").dxCheckBox({
            //tabIndex: 1006,
            disabled: true,
            value: false,
            text: 'Crea Encabezado POS',
        });

        $("#Transaccion_IntOpcionImpresion").dxRadioGroup({ disabled: true });
    }

    ///////
    //$("#TxtTransaccion_Visible").dxCheckBox({
    //    //tabIndex: 7,
    //    text: 'Visible',
    //    visible: false,
    //    onValueChanged: function (data) {
    //        if (data.value == true)
    //            data.value = 1;
    //        else
    //            data.value = 0;
    //        Datos_Visible = data.value;
    //    },
    //    onClick: function () {
    //        CambiarTab("Documentos", $rootScope.Edicion);
    //    },
    //});


    //Campos ERP WEB
    $("#TxtTransaccion_ControlCambios").dxCheckBox({
        text: '**Control Cambios**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_ControlCambios = data.value;
        }
    });

    $("#TxtTransaccion_ImprimeCantidad").dxCheckBox({
        text: '**Imprime Cantidad 0**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_ImprimeCantidad = data.value;
        }
    });

    $("#TxtTransaccion_EmailAutomatico").dxCheckBox({
        text: '**Email Automático**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_EmailAutomatico = data.value;
        }
    });

    // Imprimir en lote
    $("#TxtTransaccion_ImpresionLote").dxCheckBox({
        text: '**Impresión en lote**',
        onValueChanged: function (data) {
            Datos_ImpresionLote = data.value ? 1 : 0;
        }
    });

    $("#TxtTransaccion_Resumen").dxCheckBox({
        text: '**Resumen**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Resumen = data.value;
        }
    });

    $("#TxtTransaccion_ValidaEstado").dxCheckBox({
        text: '**Valida Estado**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_ValidaEstado = data.value;
        }
    });

    $("#TxtTransaccion_PermitePedidoCero").dxCheckBox({
        text: '**Permite Pedido 0**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_PermitePedidoCero = data.value;
        }
    });

    $("#TxtTransaccion_NoceroCcosto").dxCheckBox({
        text: '**No 0 CCos SubCC y Suc**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_NoCeroCcosto = data.value;
        }
    });

    /**
     * Pestaña Documentos
     * Happgi plus
     **/
    // Sucursal
    $("#TxtTransaccion_Sucursal").dxCheckBox({
        //tabIndex: 1007,
        text: 'Sucursal',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_Sucursal = data.value;
        }
    });

    // Centro de costo
    $("#TxtTransaccion_CCosto").dxCheckBox({
        //tabIndex: 1007,
        text: 'Centro de costo',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_CCosto = data.value;
        }
    });

    // Subcentro de costo
    $("#TxtTransaccion_SubCCosto").dxCheckBox({
        //tabIndex: 1007,
        text: 'Subcentro de costo',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_SubCCosto = data.value;
        }
    });

    $("#TxtTransaccion_Clase").dxCheckBox({
        //tabIndex: 1007,
        text: 'Clase',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_Clase = data.value;
        }
    });

    $("#TxtTransaccion_Vendedor").dxCheckBox({
        //tabIndex: 1007,
        text: 'Vendedor',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_Vendedor = data.value;
        }
    });

    $("#TxtTransaccion_VendedorUsuario").dxCheckBox({
        //tabIndex: 1007,
        text: 'Vendedor Usuario',
        //visible: false,
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_VendedorUsuario = data.value;
        }
    });

    $("#TxtTransaccion_Dependencia").dxCheckBox({
        text: 'Dependencia',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_Dependencia = data.value;
        }
    });

    $("#TxtTransaccion_Imagenes").dxCheckBox({
        //tabIndex: 1007,
        text: '**Imagenes**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_Imagenes = data.value;
        }
    });

    $("#TxtTransaccion_Casos").dxCheckBox({
        // tabIndex: 1007,
        text: '**Casos**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_Casos = data.value;
            $("#TxtTransaccion_AlertaCasos").dxCheckBox({ disabled: !Datos_Doc_Casos })

        }
    });

    $("#TxtTransaccion_AlertaCasos").dxCheckBox({
        // tabIndex: 1007,
        text: '**Edita Alerta Casos**',
        disabled: !Datos_Doc_Casos,
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_AlertaCasos = data.value;
        }
    });

    ///
    $("#TxtTransaccion_Doc_ManejaDocRef").dxCheckBox({
        tabIndex: 7,
        text: 'Maneja Doc Ref',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_ManejaDocRef = data.value;
        }
    });

    // Moneda
    $("#TxtTransaccion_Doc_ManejaMoneda").dxCheckBox({
        tabIndex: 8,
        text: 'Maneja Moneda',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_ManejaMoneda = data.value;
        }
    });

    // Parámetro 1
    $("#TxtTransaccion_Doc_Parametro1").dxCheckBox({
        tabIndex: 9,
        text: 'Parámetro 1',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Transaccion_IntParametro1 = data.value;
        }
    });

    $("#TxtTransaccion_Doc_Pagos").dxCheckBox({
        // tabIndex: 1007,
        text: '**Pagos**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_Pagos = data.value;
        }
    });

    //
    $("#TxtTransaccion_Doc_Forma_Pago_Documento").dxCheckBox({
        tabIndex: 9,
        text: 'Forma de pago Documento',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_FormaPago = data.value;
        }
    });

    $("#TxtTransaccion_Doc_Cpto_Doc_Adicional").dxCheckBox({
        tabIndex: 10,
        text: 'Cpto. Doc. Adicional',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_CptoAdicional = data.value;
        }
    });

    $("#TxtTransaccion_Doc_Bodega").dxCheckBox({
        //tabIndex: 1010,
        text: 'Bodega',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_Bodega = data.value;
        }
    });

    $("#TxtTransaccion_Doc_Bodega_Aux").dxCheckBox({
        //tabIndex: 1010,
        text: 'Bodega Aux',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_Bodega_Aux = data.value;
        }
    });

    $("#TxtTransaccion_Doc_Inmueble").dxCheckBox({
        //tabIndex: 1010,
        text: '**Inmueble**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_Inmueble = data.value;
        }
    });

    $("#TxtTransaccion_Doc_Tipo_Evento").dxCheckBox({
        // tabIndex: 1010,
        text: '**Tipo Evento**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_Tipo_Evento = data.value;
        }
    });

    $("#TxtTransaccion_Doc_Maneja_ref").dxCheckBox({
        //tabIndex: 1010,
        text: '**Maneja Referencia**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Doc_Maneja_ref = data.value;
        }
    });

    //Campos Detalle
    // Sucursal
    $("#TxtTransaccion_Detalle_Sucursal").dxCheckBox({
        //tabIndex: 1007,
        text: 'Sucursal',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_Sucursal = data.value;
        }
    });

    // Centro de costo
    $("#TxtTransaccion_Detalle_CCosto").dxCheckBox({
        // tabIndex: 1007,
        text: 'Centro de costo',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_CCosto = data.value;
        }
    });

    // Subcentro de costo
    $("#TxtTransaccion_Detalle_SubCCosto").dxCheckBox({
        // tabIndex: 1007,
        text: 'Subcentro de costo',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_SubCCosto = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_Vendedor").dxCheckBox({
        //tabIndex: 1007,
        text: '**Vendedor**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_Vendedor = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_Tercero").dxCheckBox({
        // tabIndex: 1007,
        text: '**Tercero**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_Tercero = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_Dependencia").dxCheckBox({
        //tabIndex: 1007,
        text: '**Dependencia**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_Dependencia = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_Existencias").dxCheckBox({
        //tabIndex: 1007,
        text: 'Existencias',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_Existencias = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_Talla").dxCheckBox({
        //tabIndex: 1007,
        text: ptro_gen_StrInvDesTalla,
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_Talla = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_Lote").dxCheckBox({
        //tabIndex: 1007,
        text: ptro_gen_StrNombreLote,
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_Lote = data.value;
            $("#TxtTransaccion_Detalle_LoteVence").dxCheckBox({ disabled: !Datos_Det_Lote })
        }
    });

    $("#TxtTransaccion_Detalle_LoteVence").dxCheckBox({
        //tabIndex: 1007,
        text: 'Lote por Vencimiento',
        disabled: !Datos_Det_Lote,
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_LoteVence = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_Color").dxCheckBox({
        //tabIndex: 1007,
        text: ptro_gen_StrInvDesColor,
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_Color = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_Bodega").dxCheckBox({
        //tabIndex: 1007,
        text: '**Bodega**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_Bodega = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_IntManSerie").dxCheckBox({
        //tabIndex: 1007,
        text: 'Maneja Serie',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_IntManSerie = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_AutoincSerie").dxCheckBox({
        //tabIndex: 1007,
        text: 'Autoincrementa Serie',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_AutoincSerie = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_IntManSerie1").dxCheckBox({
        //tabIndex: 1007,
        text: ptro_gen_StrDescSerie1,
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_IntManSerie1 = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_IntManSerie2").dxCheckBox({
        //tabIndex: 1007,
        text: ptro_gen_StrDescSerie2,
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_IntManSerie2 = data.value;
        }
    });


    $("#TxtTransaccion_Detalle_IntManSerie3").dxCheckBox({
        //tabIndex: 1007,
        text: ptro_gen_StrDescSerie3,
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_IntManSerie3 = data.value;
        }
    });

    $("#TxtTransaccion_Doc_Producto_Gratis").dxCheckBox({
        tabIndex: 11,
        text: 'Producto Gratis',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_ProductoGratis = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_ImpPlastico").dxCheckBox({
        tabIndex: 12,
        text: 'Imp. Plástico',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_ImpPlastico = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_Fecha1").dxCheckBox({
        text: 'Fecha 1',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_Fecha1 = data.value;
        }
    });


    $("#TxtTransaccion_Detalle_Fecha2").dxCheckBox({
        text: 'Fecha 2',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_Fecha2 = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_ManejaDocRef").dxCheckBox({
        text: 'Maneja Doc Ref',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_ManejaDocRef = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_Descripcion1").dxCheckBox({
        text: '**Descripcion1**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_Descripcion1 = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_BaseVisible").dxCheckBox({
        text: '**Base Visible**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_BaseVisible = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_Ubicacion").dxCheckBox({
        text: '**Ubicación**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_Ubicacion = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_Peso").dxCheckBox({
        text: '**Peso**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_Peso = data.value;
        }
    });

    $("#TxtTransaccion_Detalle_ActivoFijo").dxCheckBox({
        text: '**Activo Fijo**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Det_ActivoFijo = data.value;
        }
    });

    // IVA
    CargarListaLookupC("/api/DatosFijos/ConsultarTipoIvaNew/", "TxtTransaccion_Doc_Tributarios_Iva", "", "Codigo", "Descripcion");
    $("#TxtTransaccion_Doc_Tributarios_Iva").dxLookup({
        label: "IVA",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Transaccion_TributariosIva = e.value;
        },
    });

    // Factura
    CargarListaLookupC("/api/DatosFijos/ConsultarFacturaNew/", "TxtTransaccion_Doc_Tributarios_Factura", "", "Codigo", "Descripcion");
    $("#TxtTransaccion_Doc_Tributarios_Factura").dxLookup({
        label: "Factura",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Transaccion_TributariosFactura = e.value;
        },
    });

    $("#TxtTransaccion_Doc_IntIvaIncluido").dxCheckBox({
        tabIndex: 15,
        text: 'Imp. Incluidos',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Doc_IntIvaIncluido = data.value;
        }
    });

    $("#TxtTransaccion_Doc_IntManImpuesto1").dxCheckBox({
        tabIndex: 16,
        text: 'Impuesto1',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Doc_IntManImpuesto1 = data.value;
        }
    });

    $("#TxtTransaccion_Doc_IntManImpuesto2").dxCheckBox({
        tabIndex: 16,
        text: 'Impuesto2',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Doc_IntManImpuesto2 = data.value;
        }
    });

    $("#TxtTransaccion_Tribu_Actualiza_Iva_Incluido").dxCheckBox({
        //tabIndex: 1015,
        text: 'Actualiza Iva Incluido',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Tribu_Actualiza_Iva_Incluido = data.value;
        }
    });

    $("#TxtTransaccion_Tribu_BasesTrip").dxCheckBox({
        text: '**Bases Trib x Ter Ref**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Tribu_BasesTrip = data.value;
        }
    });

    $("#TxtTransaccion_Tribu_Iva_Monofasico").dxCheckBox({
        text: '**Iva Monofásico**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Tribu_Iva_Monofasico = data.value;
        }
    });

    $("#TxtTransaccion_Tribu_FormatoFecha_Corta_Larga").dxCheckBox({
        text: 'Formato de Fecha Corta o Larga',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Tribu_FormatoFecha_Corta_Larga = data.value;
        }
    });

    $("#TxtTransaccion_Doc_IngresoTicket").dxCheckBox({
        text: 'Ingreso Ticket',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Doc_IngresoTicket = data.value;
        }
    });

    $("#TxtTransaccion_Doc_BusPosTactil").dxCheckBox({
        text: '**Búsqueda POS Táctil**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Doc_BusPosTactil = data.value;
        }
    });

    $("#TxtTransaccion_Doc_ActPosVenta").dxCheckBox({
        text: '**Actividad PosVenta**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Doc_ActPosVenta = data.value;
        }
    });

    $("#TxtTransaccion_Doc_ManPresupuesto").dxCheckBox({
        text: '**Maneja Presupuesto**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Doc_ManejaPresupuesto = data.value;
        }
    });

    $("#TxtTransaccion_Doc_VendedorCaja").dxCheckBox({
        text: '**Vendedor por Caja**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Doc_VendedorCaja = data.value;
        }
    });

    $("#TxtTransaccion_Doc_Decimales_Detalle").dxNumberBox({
        label: "Detalle",
        tabIndex: 16,
        showSpinButtons: true,
        onValueChanged: function (data) {
            Datos_Doc_Decimales_Detalle = data.value;
        }
    });

    $("#TxtTransaccion_Doc_Decimales_Cartera").dxNumberBox({
        label: "Cartera",
        tabIndex: 17,
        showSpinButtons: true,
        onValueChanged: function (data) {
            Datos_Doc_Decimales_Cartera = data.value;
        }
    });

    $("#TxtTransaccion_Doc_Decimales_Totales").dxNumberBox({
        label: "Totales",
        tabIndex: 18,
        showSpinButtons: true,
        onValueChanged: function (data) {
            Datos_Doc_Decimales_Totales = data.value;
        }
    });

    setTimeout(function () {
        $("#TxtTransaccion_Doc_Plazo").dxRadioGroup({
            tabIndex: 19,
            items: $rootScope.Edicion > 1 ? datos_plazo2 : datos_plazo,
            layout: "vertical",
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            onValueChanged: function (data) {
                Datos_Doc_Plazo = data.value;
            },
            onContentReady: function (e) {
                $('#TxtTransaccion_Doc_Plazo').keydown(function (data) {
                    if (data.keyCode == 13 || data.keyCode == 113) {
                        $("#TxtTransaccion_Doc_Margen").focus();
                    }
                });
            }
        });
    }, 500);



    $("#TxtTransaccion_Doc_Margen").dxRadioGroup({
        tabIndex: 20,
        items: datos_operaciones,
        layout: "vertical",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_Doc_Margen = data.value;
        },
        //onContentReady: function (e) {
        //    $('#TxtTransaccion_Doc_Margen').keydown(function (data) {
        //        if (data.keyCode == 13 || data.keyCode == 113) {
        //            $('textarea[name="controlTxtTransaccion_Observaciones"]').focus();
        //        }
        //    });
        //}

    });

    // Happgi plus
    $("#TxtTransaccion_Doc_Consecutivo").dxRadioGroup({
        tabIndex: 1021,
        items: datos_consecutivo,
        visible: false,
        layout: "horizontal",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_Doc_Consecutivo = data.value;
        }
    });

    $("#TxtTransaccion_Observacion_Tercero").dxCheckBox({
        tabIndex: 1015,
        text: 'Observación Tercero',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Observacion_Tercero = data.value;
        }
    });

    $("#TxtTransaccion_Doc_Observaciones").dxTextArea({
        tabIndex: 20,
        placeholder: 'Observaciones',
        name: "controlTxtTransaccion_Observaciones",
        onValueChanged: function (data) {
            Datos_Doc_Observaciones = data.value;
        },
        //onKeyDown: function (data) {
        //    if (data.event.keyCode == "13") {
        //        CambiarTab("Cartera");
        //    }
        //},
    });


    /*PESTAÑA CARTERA*/

    //Happgi  Plus
    $("#TxtTransaccion_Cartera_CuentaCobrar").dxCheckBox({
        //tabIndex: 1015,
        text: 'Cuenta por cobrar',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_CuentaCobrar = data.value;
        }
    });

    $("#TxtTransaccion_Cartera_CuentaPagar").dxCheckBox({
        //  tabIndex: 1015,
        text: 'Cuentas por pagar',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_CuentaPagar = data.value;
        }
    });

    $("#TxtTransaccion_Cartera_CapturaCartera").dxCheckBox({
        //  tabIndex: 1015,
        text: 'Captura Cartera',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_CapturaCartera = data.value;
        }
    });

    $("#TxtTransaccion_Cartera_CapturaCarteraOtroPeriodo").dxCheckBox({
        text: '**Captura Cartera otro Periodo**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_CapturaCarteraOtroPeriodo = data.value;
        }
    });

    $("#TxtTransaccion_Cartera_CarteraPredeterm").dxCheckBox({
        //  tabIndex: 1015,
        text: 'Cartera Predeterm',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_CarteraPredeterm = data.value;
        }
    });

    $("#TxtTransaccion_Cartera_IntManCuotas").dxCheckBox({
        //  tabIndex: 1015,
        text: 'Maneja Cuotas',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_IntManCuotas = data.value;
        }
    });

    CargarListaLookupC("", "TxtTransaccion_Cartera_IntIntervaloCuotas", "", "ID", "Descripcion");
    $("#TxtTransaccion_Cartera_IntIntervaloCuotas").dxLookup({
        label: "Intervalo",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: data_cartera_IntervaloCuotas
        }),
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Cartera_IntIntervaloCuotas = e.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Cartera_IntIntervaloCuotas").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(index);
        },
    });

    CargarListaLookupC("", "TxtTransaccion_Cartera_IntCapPorIntereses", "", "ID", "Descripcion");
    $("#TxtTransaccion_Cartera_IntCapPorIntereses").dxLookup({
        label: "Origen Interés",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: data_cartera_OrigenInteres
        }),
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Cartera_IntCapPorIntereses = e.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Cartera_IntCapPorIntereses").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(index);
        },
    });


    CargarListaLookupC("", "TxtTransaccion_Cartera_IntManInteres", "", "ID", "Descripcion");
    $("#TxtTransaccion_Cartera_IntManInteres").dxLookup({
        label: "Manejo Interés",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: data_cartera_ManejoInteres
        }),
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Cartera_IntManInteres = e.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Cartera_IntManInteres").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(index);
        },
    });

    $("#TxtTransaccion_Cartera_TotalNeto").dxRadioGroup({
        //tabIndex: 20,
        items: datos_totalneto,
        layout: "horizontal",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_IntSoloNeto = data.value;
        }
    });

    CargarListaLookupC("/api/Transacciones/ObtenerLista?valida_permiso=false", "TxtTransaccion_Cartera_Transaccion", "", "IntIdTransaccion", "StrDescripcion");
    $("#TxtTransaccion_Cartera_Transaccion").dxLookup({
        label: "Transacción",
        disabled: !Datos_Cartera_PermitePago,
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Cartera_Transaccion = e.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Cartera_Transaccion").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(index);
        },
    });

    $("#TxtTransaccion_Cartera_PermitePago").dxCheckBox({
        text: 'Permite Pago',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_PermitePago = data.value;
            $("#TxtTransaccion_Cartera_Transaccion").dxLookup({ disabled: !Datos_Cartera_PermitePago })

        }
    });

    $("#TxtTransaccion_Cartera_CapturaValorT").dxCheckBox({
        text: '**Captura valor Total**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_CapturaValorT = data.value;
        }
    });

    $("#TxtTransaccion_Cartera_TotalManual").dxCheckBox({
        //tabIndex: 1015,
        text: 'Totales manual',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_TotalManual = data.value;
        }
    });

    $("#TxtTransaccion_Cartera_MuestraCantidadK").dxCheckBox({
        text: '**Muestra cantidad K**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_MuestraCantidadK = data.value;
        }
    });

    $("#TxtTransaccion_Cartera_Fletes").dxCheckBox({
        text: '**Fletes**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_Fletes = data.value;
        }
    });

    $("#TxtTransaccion_Cartera_IvaEnFletes").dxCheckBox({
        text: '**Iva en fletes**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_IvaEnFletes = data.value;
        }
    });

    $("#TxtTransaccion_Cartera_FleteXCiudad").dxCheckBox({
        text: '**Flete X ciudad**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_FleteXCiudad = data.value;
        }
    });

    //Happgi plus

    // DespatchDocumentReference
    CargarListaLookupC("/api/DatosFijos/DocRefDianNew/", "TxtTransaccion_Dian_DespatchDocumentReference", "", "Codigo", "Descripcion");
    $("#TxtTransaccion_Dian_DespatchDocumentReference").dxLookup({
        label: "DespatchDocumentReference",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Dian_DespatchDocumentReference = e.value;
        },
    });


    // ReceiptDocumentReference
    CargarListaLookupC("/api/DatosFijos/DocRefDianNew/", "TxtTransaccion_Dian_ReceiptDocumentReference", "", "Codigo", "Descripcion");
    $("#TxtTransaccion_Dian_ReceiptDocumentReference").dxLookup({
        label: "ReceiptDocumentReference",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Dian_ReceiptDocumentReference = e.value;
        },
    });

    // AdditionalDocumentReference
    CargarListaLookupC("/api/DatosFijos/DocRefDianNew/", "TxtTransaccion_Dian_AdditionalDocumentReference", "", "Codigo", "Descripcion");
    $("#TxtTransaccion_Dian_AdditionalDocumentReference").dxLookup({
        label: "AdditionalDocumentReference",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Dian_AdditionalDocumentReference = e.value;
        },
    });

    // FechaAdditionalDocument
    CargarListaLookupC("/api/DatosFijos/DocRefDianFecha/", "TxtTransaccion_Dian_Fecha_AdditionalDocument", "", "Codigo", "Descripcion");
    $("#TxtTransaccion_Dian_Fecha_AdditionalDocument").dxLookup({
        label: "FechaAdditionalDocument",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Dian_FechaAdditionalDocument = e.value;
        },
    });

    CargarListaLookupC("", "txtTransaccion_IntValorPagoPasarela", "", "ID", "Descripcion");
    $("#txtTransaccion_IntValorPagoPasarela").dxLookup({
        label: "**Valor para Pago**",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: datos_IntValorPagoPasarela
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 1015,
        onValueChanged: function (data) {
            Datos_tr_IntValorPagoPasarela = data.value;
        }
    });

    CargarListaLookupC("", "txtTransaccion_IntExtensionDIAN", "", "ID", "Descripcion");
    $("#txtTransaccion_IntExtensionDIAN").dxLookup({
        label: "**Extensión**",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: datos_IntExtensionDIAN
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 1015,
        onValueChanged: function (data) {
            if (data.value == 1) {
                $("#TxtTransaccion_StrCodPrestadorSalud").dxTextBox({ visible: true });
                $("#codprestadorcontainer").show();
            } else {
                $("#TxtTransaccion_StrCodPrestadorSalud").dxTextBox({ visible: false });
                $("#codprestadorcontainer").hide();
            }
            Datos_tr_IntExtensionDIAN = data.value;
        }
    });

    CargarListaLookupC("", "txtTransaccion_IntFormaPagoDian", "", "ID", "Descripcion");
    $("#txtTransaccion_IntFormaPagoDian").dxLookup({
        label: "**Forma Pago DIAN**",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: datos_IntFormaPagoDian
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 1015,
        onValueChanged: function (data) {
            Datos_tr_IntFormaPagoDian = data.value;
        }
    });

    $("#TxtTransaccion_IntAlertaAnexos").dxCheckBox({
        tabIndex: 1015,
        text: '**Alerta de Impresión**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_IntAlertaAnexos = data.value;
        }
    });

    $("#TxtTransaccion_StrCodPrestadorSalud").dxTextBox({
        label: "**Cod Prestador**",
        min: 0,
        onValueChanged: function (data) {
            Datos_Tr_StrCodPrestadorSalud = data.value;
        }
    });

    SrvDatosFijos.AsumeCantidad().then(function (Datos) {
        Lista_Datos_CarteraAsumeCantidad = Datos;
        CargarListaLookupC("", "TxtTransaccion_Cartera_AsumeCantidad", "", "Codigo", "Descripcion");
        $("#TxtTransaccion_Cartera_AsumeCantidad").dxLookup({
            label: "Asume cantidad",
            dataSource: Datos,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            searchEnabled: true,
            onValueChanged: function (data) {
                Datos_CarteraAsumeCantidad = data.value;
            }
        });
        $("#TxtTransaccion_Cartera_AsumeCantidad").dxLookup({ value: Lista_Datos_CarteraAsumeCantidad[SeleccionarItem(Lista_Datos_CarteraAsumeCantidad, 0)].Codigo });
    });

    $("#TxtTransaccion_Cartera_CantidadMinima").dxNumberBox({
        label: "Cantidad mínima",
        min: 0,
        onValueChanged: function (data) {
            Datos_Cartera_CantidadMinima = data.value;
        },
    });

    $("#TxtTransaccion_Cartera_ValidaPrecioMinimo").dxCheckBox({
        text: '**Valida precio mínimo**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_ValidaPrecioMinimo = data.value;
            $("#TxtTransaccion_Cartera_ListaPrecioMinimo").dxLookup({ visible: data.value })
            $("#TxtTransaccion_Cartera_ValidacionPrMin").dxLookup({ visible: data.value })

        }
    });

    CargarListaLookupC("", "TxtTransaccion_Cartera_ListaPrecioMinimo", "", "ID", "Descripcion");
    $("#TxtTransaccion_Cartera_ListaPrecioMinimo").dxLookup({
        label: " ",
        dataSource: listaPreciosTrx,
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Cartera_ListaPrecioMin = e.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Cartera_ListaPrecioMinimo").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(index);
        },
    });

    CargarListaLookupC("", "TxtTransaccion_Cartera_ValidacionPrMin", "", "Codigo", "Descripcion");
    $("#TxtTransaccion_Cartera_ValidacionPrMin").dxLookup({
        label: " ",
        dataSource: ValidaPrMin,
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Cartera_ValidacionPrMin = e.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Cartera_ValidacionPrMin").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(index);
        },
    });

    $("#TxtTransaccion_Cartera_ValidaPrecioMaximo").dxCheckBox({
        text: '**Valida precio máximo**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_ValidaPrecioMaximo = data.value;
            $("#TxtTransaccion_Cartera_ListaPrecioMaximo").dxLookup({ visible: data.value })
        }
    });

    CargarListaLookupC("", "TxtTransaccion_Cartera_ListaPrecioMaximo", "", "ID", "Descripcion");
    $("#TxtTransaccion_Cartera_ListaPrecioMaximo").dxLookup({
        label: " ",
        dataSource: listaPreciosTrx,
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Cartera_ListaPrecioMax = e.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Cartera_ListaPrecioMaximo").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(index);
        },
    });

    $("#TxtTransaccion_Cartera_Importar").dxCheckBox({
        text: '**Importar**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_Importar = data.value;
        }
    });

    $("#TxtTransaccion_Cartera_CostoImportar").dxCheckBox({
        text: '**Costo al Importar**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_CostoImportar = data.value;
        }
    });

    $("#TxtTransaccion_Cartera_ActualizaMoneda").dxCheckBox({
        text: '**Actualiza moneda**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_ActualizaMoneda = data.value;
        }
    });

    $("#TxtTransaccion_Cartera_CargarConF8").dxCheckBox({
        text: '**Cargar con F8**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_CargarConF8 = data.value;
        }
    });

    $("#TxtTransaccion_Cartera_Ajuste").dxCheckBox({
        text: '**Ajuste**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Cartera_Ajuste = data.value;
        }
    });

    CargarListaLookupC("", "TxtTransaccion_Cartera_AjusteValor", "", "Codigo", "Descripcion");
    $("#TxtTransaccion_Cartera_AjusteValor").dxLookup({
        label: " ",
        dataSource: AjusteValor,
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Cartera_AjusteValor = e.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Cartera_AjusteValor").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(index);
        },
    });

    SrvDatosFijos.ConsultarManejaDescuento().then(function (Datos) {
        Lista_Datos_Cartera_Maneja_Descuento = Datos;
        CargarListaLookupC("", "TxtTransaccion_Cartera_Maneja_Descuento", "", "Codigo", "Descripcion");
        $("#TxtTransaccion_Cartera_Maneja_Descuento").dxLookup({
            label: "Maneja Descuento",
            dataSource: Datos,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            searchEnabled: true,
            onValueChanged: function (data) {
                Datos_Cartera_Maneja_Descuento = data.value;
            }
        });
        $("#TxtTransaccion_Cartera_Maneja_Descuento").dxLookup({ value: Lista_Datos_Cartera_Maneja_Descuento[SeleccionarItem(Lista_Datos_Cartera_Maneja_Descuento, 0)].Codigo });
    });

    SrvDatosFijos.ConsultarCapturaPorcentajeDescuento().then(function (Datos) {
        Lista_Datos_Cartera_Captura_Porcentaje_Descuento = Datos;
        CargarListaLookupC("", "TxtTransaccion_Cartera_Captura_Porcentaje_Descuento", "", "Codigo", "Descripcion");
        $("#TxtTransaccion_Cartera_Captura_Porcentaje_Descuento").dxLookup({
            label: "Captura % Descuento",
            dataSource: Datos,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            searchEnabled: true,
            onValueChanged: function (data) {
                Datos_Cartera_Captura_Porcentaje_Descuento = data.value;
            }
        });
        $("#TxtTransaccion_Cartera_Captura_Porcentaje_Descuento").dxLookup({ value: Lista_Datos_Cartera_Captura_Porcentaje_Descuento[SeleccionarItem(Lista_Datos_Cartera_Captura_Porcentaje_Descuento, 0)].Codigo });
    });

    $("#TxtTransaccion_Cartera_Captura_Descuento").dxCheckBox({
        text: 'Captura Descuento',
        onValueChanged: function (data) {
            Datos_Cartera_Captura_Descuento = (data.value) ? 1 : 0;
        },
        //onContentReady: function (e) {
        //    $('#TxtTransaccion_Cartera_Captura_Descuento').keydown(function (data) {
        //        if (data.keyCode == 13 || data.keyCode == 113) {
        //            CambiarTab("Dian");
        //        }
        //    });
        //}
    });

    CargarListaLookupC("", "TxtTransaccion_Cartera_Descuento_Aplicacion", "", "ID", "Descripcion");
    $("#TxtTransaccion_Cartera_Descuento_Aplicacion").dxLookup({
        label: "Aplicación del descuento",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: data_cartera_DescuentoAplicacion
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        onValueChanged: function (data) {
            Datos_Cartera_AplicacionDescuento = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Cartera_Descuento_Aplicacion").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    CargarListaLookupC("", "TxtTransaccion_Cartera_Descuento_Prioridad1", "", "ID", "Descripcion");
    $("#TxtTransaccion_Cartera_Descuento_Prioridad1").dxLookup({
        label: "Prioridad 1",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: data_cartera_DescuentoPrioridad
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        onValueChanged: function (data) {
            Datos_Cartera_DescuentoPrioridad1 = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Cartera_Descuento_Prioridad1").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    CargarListaLookupC("", "TxtTransaccion_Cartera_Descuento_Prioridad2", "", "ID", "Descripcion");
    $("#TxtTransaccion_Cartera_Descuento_Prioridad2").dxLookup({
        label: "Prioridad 2",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: data_cartera_DescuentoPrioridad
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        onValueChanged: function (data) {
            Datos_Cartera_DescuentoPrioridad2 = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Cartera_Descuento_Prioridad2").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    CargarListaLookupC("", "TxtTransaccion_Cartera_Descuento_Prioridad3", "", "ID", "Descripcion");
    $("#TxtTransaccion_Cartera_Descuento_Prioridad3").dxLookup({
        label: "Prioridad 3",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: data_cartera_DescuentoPrioridad
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        onValueChanged: function (data) {
            Datos_Cartera_DescuentoPrioridad3 = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Cartera_Descuento_Prioridad3").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    $("#TxtTransaccion_Cartera_Descuento_ManejaDctoFin").dxCheckBox({
        text: '**Maneja Dcto Fin.**',
        onValueChanged: function (data) {
            Datos_Cartera_ManejaDctoFin = (data.value) ? 1 : 0;
        },
    });

    $("#TxtTransaccion_Cartera_Descuento_DctoFinProducto").dxCheckBox({
        text: '**Dcto Fin. x Producto**',
        onValueChanged: function (data) {
            Datos_Cartera_DctoFinProducto = (data.value) ? 1 : 0;
        },
    });

    $("#TxtTransaccion_Cartera_Descuento_PlazoTerceroDctoFin").dxCheckBox({
        text: '**Plazo Tercero en Dcto Fin.**',
        onValueChanged: function (data) {
            Datos_Cartera_PlazoTerceroDctoFin = (data.value) ? 1 : 0;
        },
    });

    $("#TxtTransaccion_Cartera_Descuento_ValidaDctoMax").dxCheckBox({
        text: 'Valida Descuento Máximo',
        onValueChanged: function (data) {
            Datos_Cartera_ValidaDescuentoMax = (data.value) ? 1 : 0;
        },
    });

    CargarListaLookupC("", "TxtTransaccion_Cartera_DescuentoMax_Prioridad1", "", "ID", "Descripcion");
    $("#TxtTransaccion_Cartera_DescuentoMax_Prioridad1").dxLookup({
        label: "Prioridad 1",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: DescuentoMaxPrioridad
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        onValueChanged: function (data) {
            Datos_Cartera_DescuentosMaxPrioridad1 = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Cartera_DescuentoMax_Prioridad1").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    CargarListaLookupC("", "TxtTransaccion_Cartera_DescuentoMax_Prioridad2", "", "ID", "Descripcion");
    $("#TxtTransaccion_Cartera_DescuentoMax_Prioridad2").dxLookup({
        label: "Prioridad 2",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: DescuentoMaxPrioridad
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        onValueChanged: function (data) {
            Datos_Cartera_DescuentosMaxPrioridad2 = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Cartera_DescuentoMax_Prioridad2").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });


    CargarListaLookupC("", "TxtTransaccion_Cartera_DescuentoMax_Prioridad3", "", "ID", "Descripcion");
    $("#TxtTransaccion_Cartera_DescuentoMax_Prioridad3").dxLookup({
        label: "Prioridad 3",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: DescuentoMaxPrioridad
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        onValueChanged: function (data) {
            Datos_Cartera_DescuentosMaxPrioridad3 = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Cartera_DescuentoMax_Prioridad3").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });


    CargarListaLookupC("", "TxtTransaccion_Cartera_DescuentoMax_Prioridad4", "", "ID", "Descripcion");
    $("#TxtTransaccion_Cartera_DescuentoMax_Prioridad4").dxLookup({
        label: "Prioridad 4",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: DescuentoMaxPrioridad
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        onValueChanged: function (data) {
            Datos_Cartera_DescuentosMaxPrioridad4 = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Cartera_DescuentoMax_Prioridad4").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    CargarListaLookupC("", "TxtTransaccion_Cartera_ControlDias", "", "Codigo", "Descripcion");
    $("#TxtTransaccion_Cartera_ControlDias").dxLookup({
        label: "**Control**",
        dataSource: new DevExpress.data.ArrayStore({
            key: "Codigo",
            data: datos_control_dias
        }),
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_Cartera_ControlDias = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Cartera_ControlDias").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    $("#TxtTransaccion_Cartera_Dias").dxNumberBox({
        label: "**Dias**",
        min: 0,
        onValueChanged: function (data) {
            Datos_Cartera_Dias = data.value;
        }
    });

    $("#TxtTransaccion_Cartera_PorDependencia").dxCheckBox({
        text: '**Por Dependencia**',
        onValueChanged: function (data) {
            Datos_Cartera_PorDependencia = (data.value) ? 1 : 0;
        },
    });

    /*PESTAÑA INVENTARIOS*/
    //Happgi Plus

    SrvDatosFijos.ConsultarTipoMvto().then(function (Datos) {
        Lista_Datos_Tipo_Mvto = Datos;
        CargarListaLookupC("", "txtTransaccion_TipoMvto", "", "Codigo", "Descripcion");
        $("#txtTransaccion_TipoMvto").dxLookup({
            label: "Tipo Mvto",
            TabIndex: 100,
            dataSource: Datos,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 1,
            searchEnabled: true,
            onValueChanged: function (data) {
                Datos_Tipo_Mvto = data.value;
            }
        });
        $("#txtTransaccion_TipoMvto").dxLookup({ value: Lista_Datos_Tipo_Mvto[SeleccionarItem(Lista_Datos_Tipo_Mvto, 1)].Codigo });
    });

    CargarListaLookupC("", "txtTransaccion_Costeo", "", "ID", "Descripcion");
    $("#txtTransaccion_Costeo").dxLookup({
        label: "Costeo",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: datos_tipo_costeo
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 100,
        onValueChanged: function (data) {
            Datos_Costeo = data.value;
        }
    });

    $("#TxtTransaccion_Control_Existencias").dxRadioGroup({
        tabIndex: 1019,
        items: ($rootScope.Edicion > 1) ? datos_control_existencias_erp : datos_control_existencias,
        layout: "vertical",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_Control_Existencias = data.value;
        },
    });


    $("#TxtTransaccion_PermiteAjuste").dxCheckBox({
        tabIndex: 1015,
        text: 'Permite Ajuste',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Permite_Ajuste = data.value;
        }
    });

    $("#TxtTransaccion_Mensaje_Minimo").dxCheckBox({
        tabIndex: 1015,
        text: '**Mensaje Mínimo**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Mensaje_Minimo = data.value;
        }
    });

    $("#TxtTransaccion_Mensaje_Maximo").dxCheckBox({
        tabIndex: 1015,
        text: '**Mensaje Máximo**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Mensaje_Maximo = data.value;
        }
    });

    $("#TxtTransaccion_Maneja_Menudeo").dxCheckBox({
        tabIndex: 1015,
        text: '**Menudeo**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Maneja_Menudeo = data.value;
        }
    });

    $("#TxtTransaccion_Validad_Cantidad").dxCheckBox({
        tabIndex: 1015,
        text: '**Validad Cantidad**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Validad_Cantidad = data.value;
        }
    });

    $("#TxtTransaccion_Unidad_Medida").dxCheckBox({
        tabIndex: 1015,
        text: '**Unidad Medida**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Unidad_Media = data.value;
        }
    });

    $("#TxtTransaccion_CambiaVr_Unitario").dxCheckBox({
        tabIndex: 1015,
        text: '**Cambiar Vr Unitario**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_CambiarVr_Unitario = data.value;
        }
    });

    $("#TxtTransaccion_Regraba_Doc").dxCheckBox({
        tabIndex: 1015,
        text: '**Regraba Doc**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Regraba_Doc = data.value;
        }
    });

    $("#TxtTransaccion_Promocion_Cantidad").dxCheckBox({
        tabIndex: 1015,
        text: '**Oferta x Cantidad**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Promocion_Cantidad = data.value;
        }
    });

    $("#TxtTransaccion_Ensamble").dxCheckBox({
        tabIndex: 1015,
        text: 'Ensamble',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Ensamble = data.value;
        }
    });

    //CargarListaLookup("/api/Transacciones/ObtenerLista?valida_permiso=false", "TxtTransaccion_TransaccionEnsamble", "", "IntIdTransaccion", "StrDescripcion");
    //$("#TxtTransaccion_TransaccionEnsamble").dxLookup({
    //    label: "**Transacción**",
    //    placeholder: '',
    //    dropDownOptions: {
    //        hideOnOutsideClick: true,
    //        showTitle: true,
    //    },
    //    onValueChanged: function (e) {
    //        Datos_Transaccion_Inventario = e.value;
    //    },
    //});

    //Tipo ensamble
    $("#TxtTransaccion_TipoEnsamble").dxNumberBox({
        label: "Tipo",
        tabIndex: 1015,
        showSpinButtons: true,
        onValueChanged: function (data) {
            Datos_TipoEnsamble_Inventario = data.value;
        }
    });

    //$("#TxtTransaccion_IncluyeProductoEnsamble").dxCheckBox({
    //    tabIndex: 1015,
    //    text: '**Incluye Producto**',
    //    onValueChanged: function (data) {
    //        if (data.value == true)
    //            data.value = 1;
    //        else
    //            data.value = 0;

    //        Datos_IncluyeProducto_Ensamble = data.value;
    //    }
    //});

    $("#TxtTransaccion_IntEnsamblexBodega").dxCheckBox({
        tabIndex: 1015,
        text: 'Por Bodega',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_PorBodega_Ensamble = data.value;
        }
    });

    //Costo
    $("#TxtTransaccion_MuestraCosto").dxCheckBox({
        tabIndex: 1015,
        text: 'Muestra Costo',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Muestra_Costo = data.value;
        }
    });

    $("#TxtTransaccion_CapturaCosto").dxCheckBox({
        tabIndex: 1015,
        text: 'Captura Costo',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Captura_Costo = data.value;
        }
    });

    $("#TxtTransaccion_IntImpuestosEnCosto").dxCheckBox({
        tabIndex: 1015,
        text: '**Impuestos en Costo**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Impuestos_En_Costo = data.value;
        }
    });

    $("#TxtTransaccion_IntImpuestosEnCosto1").dxCheckBox({
        tabIndex: 1015,
        text: '**Impuesto 1 en Costo**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Impuestos_En_Costo1 = data.value;
        }
    });

    $("#TxtTransaccion_IntImpuestosEnCosto2").dxCheckBox({
        tabIndex: 1015,
        text: '**Impuesto 2 en Costo**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Impuestos_En_Costo2 = data.value;
        }
    });

    CargarListaLookupC("", "txtTransaccion_Inv_CostoAgregado", "", "ID", "Descripcion");
    $("#txtTransaccion_Inv_CostoAgregado").dxLookup({
        label: "**Costo Agregado**",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: datos_costo_agregado
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 1015,
        onValueChanged: function (data) {
            Datos_Inv_CostoAgregado = data.value;
        }
    });

    CargarListaLookupC("", "txtTransaccion_Inv_CostoAValidar", "", "ID", "Descripcion");
    $("#txtTransaccion_Inv_CostoAValidar").dxLookup({
        label: "**Costo a Validar**",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: datos_costo_a_validar
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 1015,
        onValueChanged: function (data) {
            Datos_Inv_CostoAValidar = data.value;
        }
    });

    $("#TxtTransaccion_TotalCantidadFactor").dxCheckBox({
        tabIndex: 1015,
        text: '**Total Cantidad Factor**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Total_Cantidad_Factor = data.value;
        }
    });

    $("#TxtTransaccion_ValidaCantidadFactor").dxCheckBox({
        tabIndex: 1015,
        text: '**Valida Cantidad Factor**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_Valida_Cantidad_Factor = data.value;
        }
    });

    $("#TxtTransaccion_Valida_Costo").dxRadioGroup({
        tabIndex: 1019,
        items: datos_valida_costo,
        layout: "vertical",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_Valida_Costo = data.value;
        },
    });

    //Inventarios/Factor
    $("#txtTransaccion_IntCalculoFactor").dxCheckBox({
        tabIndex: 1015,
        text: 'Factor x Multiplicación',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_IntCalculoFactor = data.value;
        }
    });

    $("#txtTransaccion_IntManFactor").dxCheckBox({
        tabIndex: 1015,
        text: 'Maneja Factor',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_IntManFactor = data.value;
        }
    });

    $("#txtTransaccion_IntNoCantidadFactor").dxCheckBox({
        tabIndex: 1015,
        text: 'No Cantidad Factor',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_IntNoCantidadFactor = data.value;
        }
    });

    $("#txtTransaccion_IntCantidadxFactor").dxCheckBox({
        tabIndex: 1015,
        text: 'Cantidad x Factor',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_IntCantidadxFactor = data.value;
        }
    });


    $("#txtTransaccion_StrFactorTexto").dxTextBox({
        label: "Texto",
        tabIndex: 1015,
        onValueChanged: function (data) {
            Datos_StrFactorTexto = data.value;
        }
    });

    CargarListaLookupC("", "txtTransaccion_IntAsignaFactor", "", "Codigo", "Descripcion");
    $("#txtTransaccion_IntAsignaFactor").dxLookup({
        label: "Asigna",
        dataSource: new DevExpress.data.ArrayStore({
            key: "Codigo",
            data: datos_asigna_factor
        }),
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        tabIndex: 1015,
        onValueChanged: function (data) {
            Datos_IntAsignaFactor = data.value;
        },
        onClosed: function (e) {
            var index = $("#txtTransaccion_IntAsignaFactor").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });



    /**
     * Pestaña Pedidos
     **/
    // Maneja pedido
    $("#TxtTransaccion_ManejaPedido").dxCheckBox({
        tabIndex: 1040,
        text: 'Maneja Pedido',
        onValueChanged: function (data) {
            Datos_ManejaPedido = (data.value) ? 1 : 0;
            if (data.value) {
                $("#TxtTransaccion_Transaccion").dxLookup({ disabled: false })
            } else {
                $("#TxtTransaccion_Transaccion").dxLookup({ disabled: true })
            }
        },
    });

    // Transacción
    CargarListaLookup("/api/Transacciones/ObtenerLista?valida_permiso=false", "TxtTransaccion_Transaccion", "", "IntIdTransaccion", "StrDescripcion");
    $("#TxtTransaccion_Transaccion").dxLookup({
        label: "Transacción",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Transaccion_Transaccion = e.value;
        },
    });

    CargarListaLookup("", "TxtTransaccion_Pedido", "", "ID", "Descripcion");
    $("#TxtTransaccion_Pedido").dxLookup({
        label: "Pedido",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: datos_pedido
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        onValueChanged: function (data) {
            Datos_Pedido = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_Pedido").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    $("#TxtTransaccion_GestionPedidos").dxCheckBox({
        tabIndex: 1015,
        text: 'Gestión Pedidos',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_GestionPedido = data.value;
        }
    });

    $("#TxtTransaccion_GeneraDocAux").dxCheckBox({
        tabIndex: 1015,
        text: 'Genera Doc Aux',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_GeneraDocAux = data.value;
        }
    });

    $("#TxtTransaccion_BodegaAux").dxCheckBox({
        tabIndex: 1015,
        text: 'Bodega Aux',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_BodegaAux = data.value;
        }
    });

    $("#TxtTransaccion_TerceroAux").dxCheckBox({
        tabIndex: 1015,
        text: 'Tercero Aux',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_TerceroAux = data.value;
        }
    });

    $("#TxtTransaccion_DocAuxCartera").dxCheckBox({
        tabIndex: 1015,
        text: 'Doc Aux Cartera',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_DocAuxCartera = data.value;
        }
    });

    // Documento Auxiliar > Transacción
    CargarListaLookup("/api/Transacciones/ObtenerLista?valida_permiso=false", "TxtTransaccion_TransaccionPedidos", "", "IntIdTransaccion", "StrDescripcion");
    $("#TxtTransaccion_TransaccionPedidos").dxLookup({
        label: "Transacción",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Transaccion_TransaccionPedidos = e.value;
        },
    });

    CargarListaLookup("/api/Monedas/ObtenerLista?valida_permiso=false", "TxtTransaccion_StrMonedaDocAux", "", "StrIdMoneda", "StrDescripcion");
    $("#TxtTransaccion_StrMonedaDocAux").dxLookup({
        label: "**Moneda**",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Transaccion_StrMonedaDocAux = e.value;
        },
    });

    $("#TxtTransaccion_Porcentaje").dxNumberBox({
        label: "Porcentaje",
        min: 0,
        max: 1,
        step: 0.01,
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        tabIndex: 1018,
        onValueChanged: function (data) {
            Datos_porcentaje = data.value;
        }
    });

    CargarListaLookup("", "TxtTransaccion_ManejaPuntos", "", "ID", "Descripcion");
    $("#TxtTransaccion_ManejaPuntos").dxLookup({
        label: "Manejo",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: datos_Pedidos_Maneja_Puntos
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        onValueChanged: function (data) {
            Datos_Pedidos_ManejaPuntos = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_ManejaPuntos").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });


    $("#TxtTransaccion_DatVencePuntos").dxDateBox({
        value: Datos_Pedidos_VencePuntos,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 1019,
        accessKey: "TxtTransaccion_DatVencePuntos",
        label: 'Días Vencimiento',
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                Datos_Pedidos_VencePuntos = null;
            } else {
                Datos_Pedidos_VencePuntos = new Date(data.value).toDateString();
            }
        },
    });

    CargarListaLookupC("", "txtTransaccion_IntAccionGestionPedido", "", "ID", "Descripcion");
    $("#txtTransaccion_IntAccionGestionPedido").dxLookup({
        label: "**Acción**",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: datos_accion_gestion_pedido
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 1015,
        onValueChanged: function (data) {
            Datos_IntAccionGestionPedido = data.value;
        }
    });

    $("#TxtTransaccion_IntProductoProduccion").dxCheckBox({
        tabIndex: 1015,
        text: '**Producción**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_IntProductoProduccion = data.value;
        }
    });

    $("#TxtTransaccion_IntCantidadProduccion").dxRadioGroup({
        tabIndex: 1015,
        items: datos_IntCantidadProduccion,
        layout: "vertical",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_tr_IntCantidadProduccion = data.value;
        },
    });

    $("#TxtTransaccion_IntBtnTerminar").dxCheckBox({
        tabIndex: 1015,
        text: '**Botón Terminar**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;

            Datos_IntBtnTerminar = data.value;
        }
    });

    CargarListaLookupC("", "txtTransaccion_IntCostoXEtapas", "", "ID", "Descripcion");
    $("#txtTransaccion_IntCostoXEtapas").dxLookup({
        label: "**Tipo de Proceso**",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: datos_IntCostoXEtapas
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 1015,
        onValueChanged: function (data) {
            Datos_IntCostoXEtapas = data.value;
        }
    });

    $("#TxtTransaccion_IntVrUnitarioProduccion").dxRadioGroup({
        tabIndex: 1015,
        items: datos_IntVrUnitarioProduccion,
        layout: "vertical",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_tr_IntVrUnitarioProduccion = data.value;
        },
    });

    /**
     * Pestaña DIAN
     **/
    // Resolución
    $("#TxtTransaccion_Dian_NroResolucion").dxTextBox({
        label: "# Resolución",
        tabIndex: 24,
        name: "controlDian_NroResolucion",
        onValueChanged: function (data) {
            Datos_Dian_NroResolucion = data.value;
        }
    });

    $("#TxtTransaccion_Dian_Prefijo").dxTextBox({
        label: "Prefijo",
        tabIndex: 25,
        name: "controlDian_Prefijo",
        onValueChanged: function (data) {
            Datos_Dian_Prefijo = data.value;
        }
    });

    $("#TxtTransaccion_Dian_FechaInicial").dxDateBox({
        label: "Fecha Inicial",
        tabIndex: 26,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            Datos_Dian_FechaInicial = data.value;
        }
    });

    $("#TxtTransaccion_Dian_FechaFinal").dxDateBox({
        label: "Fecha Final",
        tabIndex: 27,
        value: fecha_actual,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            Datos_Dian_FechaFinal = data.value;
        }
    });

    $("#TxtTransaccion_Dian_FechaAprobacion").dxDateBox({
        label: "Fecha Aprobación",
        tabIndex: 28,
        value: fecha_actual,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            Datos_Dian_FechaAprobacion = data.value;
        }
    });

    $("#TxtTransaccion_Dian_Desde").dxNumberBox({
        label: "Desde",
        tabIndex: 29,
        name: "controlDian_Desde",
        onValueChanged: function (data) {
            Datos_Dian_Desde = data.value;
        }
    });

    $("#TxtTransaccion_Dian_Hasta").dxNumberBox({
        label: "Hasta",
        tabIndex: 30,
        name: "controlDian_Hasta",
        onValueChanged: function (data) {
            Datos_Dian_Hasta = data.value;
        }
    });

    $("#TxtTransaccion_Dian_ClaveTecnica").dxTextBox({
        label: "Clave Técnica",
        tabIndex: 31,
        name: "controlDian_ClaveTecnica",
        onValueChanged: function (data) {
            Datos_Dian_ClaveTecnica = data.value;
        }
    });

    $("#TxtTransaccion_Dian_AvisoRango").dxNumberBox({
        label: "Aviso Rango",
        tabIndex: 32,
        name: "controlDian_AvisoRango",
        onValueChanged: function (data) {
            Datos_Dian_AvisoRango = data.value;
        }
    });

    $("#TxtTransaccion_Dian_AvisoDias").dxNumberBox({
        label: "Aviso Días",
        tabIndex: 33,
        name: "controlDian_AvisoDias",
        onValueChanged: function (data) {
            Datos_Dian_AvisoDias = data.value;
        }
    });

    // Ambiente
    CargarListaLookupC("/api/DatosFijos/ConsultarFacturacionElectronicaNew/", "TxtTransaccion_Dian_Ambiente", "", "Codigo", "Descripcion");
    $("#TxtTransaccion_Dian_Ambiente").dxLookup({
        label: "Ambiente",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Dian_Ambiente = e.value;

            if (Datos_Dian_Ambiente == '' || Datos_Dian_Ambiente == null) {
                $('#TxtTransaccion_Dian_Ambiente').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarConsultaDian,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar ambiente de facturación"
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarConsultaDian,
        validationRules: [{
            type: "required",
            message: "Debe seleccionar ambiente de facturación"
        }]
    });

    // OrderReference
    CargarListaLookupC("/api/DatosFijos/DocRefDianNew/", "TxtTransaccion_Dian_OrderReference", "", "Codigo", "Descripcion");
    $("#TxtTransaccion_Dian_OrderReference").dxLookup({
        label: "OrderReference",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Dian_OrderReference = e.value;

            if (Datos_Dian_OrderReference == '' || Datos_Dian_OrderReference == null) {
                $('#TxtTransaccion_Dian_OrderReference').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarConsultaDian,
                    validationRules: [{
                        type: "required",
                        message: "OrderReference es requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarConsultaDian,
        validationRules: [{
            type: "required",
            message: "OrderReference es requerido."
        }]
    });

    // ID SET DIAN
    $("#TxtTransaccion_Dian_IdSetDian").dxTextBox({
        label: "ID SET DIAN",
        tabIndex: 36,
        name: "controlDian_IdSetDian",
        onValueChanged: function (data) {
            Datos_Dian_IdSetDia = data.value;
        }
    });

    // Diseñador Formato Resolución
    $("#TxtTransaccion_Dian_FormatoResolucion").dxTextBox({
        label: "Diseñador Formato Resolución",
        tabIndex: 37,
        name: "controlDian_FormatoResolucion",
        onValueChanged: function (data) {
            Datos_Dian_FormatoResolucion = data.value;
        },
        //onContentReady: function (e) {
        //    $('#TxtTransaccion_Dian_FormatoResolucion').keydown(function (data) {
        //        if (data.keyCode == 13 || data.keyCode == 113) {
        //            CambiarTab("Parametros", $rootScope.Edicion);
        //            $("#TxtTransaccion_Parametros_Referencia1").focus();
        //        }
        //    });
        //}

    });

    CargarListaLookupC("", "TxtTransaccion_Dian_POS_Tipo_Envio", "", "ID", "Descripcion");
    $("#TxtTransaccion_Dian_POS_Tipo_Envio").dxLookup({
        label: "Tipo de Envío",
        //TabIndex: 100,
        dataSource: datos_tipo_envio_DIAN_POS,
        displayExpr: "Descripcion",
        valueExpr: "ID",
        searchEnabled: true,
    });

    //Happgi PLus
    $("#TxtTransaccion_Dian_ControlRangos").dxCheckBox({
        //tabIndex: 1040,
        text: 'Control Rangos',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Dian_ControlRangos = data.value;
        }
    });

    $("#TxtTransaccion_Dian_ManejaAnexos").dxCheckBox({
        // tabIndex: 1040,
        text: 'Maneja Anexos',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Dian_ManejaAnexos = data.value;
        }
    });

    $("#TxtTransaccion_Dian_EnviaEmailDependencia").dxCheckBox({
        //tabIndex: 1040,
        text: 'Envía Email Dependencia ',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Dian_EnviaEmailDependencia = data.value;
        }
    });

    $("#TxtTransaccion_Dian_Mandatario").dxCheckBox({
        // tabIndex: 1040,
        text: 'Mandatario ',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Dian_Mandatario = data.value;
        }
    });

    $("#TxtTransaccion_Dian_AgrupaDetalle").dxCheckBox({
        tabIndex: 1040,
        text: 'Agrupa detalle ',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Dian_AgrupaDetalle = data.value;
        }
    });

    $("#BtnTransaccion_Dian_Consultar").dxButton({
        icon: 'search',
        text: "Consultar Datos",
        type: "normal",
        validationGroup: GrupoValidarConsultaDian,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                ConsultarDatosDian();
            }
        }
    });

    $("#TxtTransaccion_Parametros_Referencia1").dxCheckBox({
        tabIndex: 39,
        text: 'Referencia 1',
        onValueChanged: function (data) {
            Datos_Parametros_TReferencia1 = (data.value) ? 1 : 0;

            if (data.value) {
                $("#TxtTransaccion_Texto1").dxTextBox({ disabled: false });
                $("#TxtTransaccion_Parametros_AlfaRef1").dxCheckBox({ disabled: false });

            } else {
                $("#TxtTransaccion_Texto1").dxTextBox({ disabled: true });
                $("#TxtTransaccion_Parametros_AlfaRef1").dxCheckBox({ disabled: true });
            }
        },
    });

    //// Texto de Referencia1
    $("#TxtTransaccion_Texto1").dxTextBox({
        tabIndex: 40,
        name: "ParametroTexto1",
        onValueChanged: function (data) {
            Datos_Texto1 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_AlfaRef1").dxCheckBox({
        tabIndex: 41,
        text: 'Alfa 1',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_TRef1 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_Referencia2").dxCheckBox({
        //tabIndex: 42,
        text: '**Referencia 2**',
        onValueChanged: function (data) {
            Datos_Parametros_TReferencia2 = (data.value) ? 1 : 0;

            if (data.value) {
                $("#TxtTransaccion_Texto2").dxTextBox({ disabled: false });
                $("#TxtTransaccion_Parametros_AlfaRef2").dxCheckBox({ disabled: false });
            } else {
                $("#TxtTransaccion_Texto2").dxTextBox({ disabled: true });
                $("#TxtTransaccion_Parametros_AlfaRef2").dxCheckBox({ disabled: true });
            }
        },
    });

    //// Texto de Referencia2
    $("#TxtTransaccion_Texto2").dxTextBox({
        //tabIndex: 43,
        name: "ParametroTexto2",
        onValueChanged: function (data) {
            Datos_Texto2 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_AlfaRef2").dxCheckBox({
        tabIndex: 1040,
        text: '**Alfa 2**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_TRef2 = data.value;
        }
    })

    $("#TxtTransaccion_Parametros_Referencia3").dxCheckBox({
        tabIndex: 1040,
        text: '**Referencia 3**',
        onValueChanged: function (data) {
            Datos_Parametros_TReferencia3 = (data.value) ? 1 : 0;

            if (data.value) {
                $("#TxtTransaccion_Texto3").dxTextBox({ disabled: false });
                $("#TxtTransaccion_Parametros_AlfaRef3").dxCheckBox({ disabled: false });
            } else {
                $("#TxtTransaccion_Texto3").dxTextBox({ disabled: true });
                $("#TxtTransaccion_Parametros_AlfaRef3").dxCheckBox({ disabled: true });
            }
        },
    });

    //// Texto de Referencia3
    $("#TxtTransaccion_Texto3").dxTextBox({
        tabIndex: 42,
        name: "ParametroTexto3",
        onValueChanged: function (data) {
            Datos_Texto3 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_AlfaRef3").dxCheckBox({
        tabIndex: 43,
        text: '**Alfa 3**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_TRef3 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_IntReferenciaDatosLote").dxCheckBox({
        tabIndex: 43,
        text: '**Actualiza 1ref Con Datos Lote**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_IntReferenciaDatosLote = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_IntValParametro1").dxCheckBox({
        tabIndex: 43,
        text: '**Valor 1**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_IntValParametro1 = data.value;

            if (data.value) {
                $("#TxtTransaccion_Parametros_StrValParametro1").dxTextBox({ disabled: false });
                $("#TxtTransaccion_Parametros_IntAplicaValParametro1").dxLookup({ disabled: false });
                $("#TxtTransaccion_Parametros_IntPorValParametro1").dxNumberBox({ disabled: false });
                $("#TxtTransaccion_Parametros_IntPorOrigen1").dxCheckBox({ disabled: false });
                $("#TxtTransaccion_Parametros_IntPorMaximo").dxCheckBox({ disabled: false });
                $("#TxtTransaccion_Parametros_IntEditableValor1").dxCheckBox({ disabled: false });
            } else {
                $("#TxtTransaccion_Parametros_StrValParametro1").dxTextBox({ disabled: true });
                $("#TxtTransaccion_Parametros_IntAplicaValParametro1").dxLookup({ disabled: true });
                $("#TxtTransaccion_Parametros_IntPorValParametro1").dxNumberBox({ disabled: true });
                $("#TxtTransaccion_Parametros_IntPorOrigen1").dxCheckBox({ disabled: true });
                $("#TxtTransaccion_Parametros_IntPorMaximo").dxCheckBox({ disabled: true });
                $("#TxtTransaccion_Parametros_IntEditableValor1").dxCheckBox({ disabled: true });
            }
        }
    });

    $("#TxtTransaccion_Parametros_IntValParametro2").dxCheckBox({
        tabIndex: 43,
        text: '**Valor 2**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_IntValParametro2 = data.value;

            if (data.value) {
                $("#TxtTransaccion_Parametros_StrValParametro2").dxTextBox({ disabled: false });
                $("#TxtTransaccion_Parametros_IntAplicaValParametro2").dxLookup({ disabled: false });
                $("#TxtTransaccion_Parametros_IntPorValParametro2").dxNumberBox({ disabled: false });
                $("#TxtTransaccion_Parametros_IntEditableValor2").dxCheckBox({ disabled: false });
            } else {
                $("#TxtTransaccion_Parametros_StrValParametro2").dxTextBox({ disabled: true });
                $("#TxtTransaccion_Parametros_IntAplicaValParametro2").dxLookup({ disabled: true });
                $("#TxtTransaccion_Parametros_IntPorValParametro2").dxNumberBox({ disabled: true });
                $("#TxtTransaccion_Parametros_IntEditableValor2").dxCheckBox({ disabled: true });
            }
        }
    });

    $("#TxtTransaccion_Parametros_IntValParametro3").dxCheckBox({
        tabIndex: 43,
        text: '**Valor 3**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_IntValParametro3 = data.value;

            if (data.value) {
                $("#TxtTransaccion_Parametros_StrValParametro3").dxTextBox({ disabled: false });
                $("#TxtTransaccion_Parametros_IntAplicaValParametro3").dxLookup({ disabled: false });
                $("#TxtTransaccion_Parametros_IntPorValParametro3").dxNumberBox({ disabled: false });
                $("#TxtTransaccion_Parametros_IntEditableValor3").dxCheckBox({ disabled: false });
            } else {
                $("#TxtTransaccion_Parametros_StrValParametro3").dxTextBox({ disabled: true });
                $("#TxtTransaccion_Parametros_IntAplicaValParametro3").dxLookup({ disabled: true });
                $("#TxtTransaccion_Parametros_IntPorValParametro3").dxNumberBox({ disabled: true });
                $("#TxtTransaccion_Parametros_IntEditableValor3").dxCheckBox({ disabled: true });
            }
        }
    });

    $("#TxtTransaccion_Parametros_IntValParametro4").dxCheckBox({
        tabIndex: 43,
        text: '**Valor 4**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_IntValParametro4 = data.value;

            if (data.value) {
                $("#TxtTransaccion_Parametros_StrValParametro4").dxTextBox({ disabled: false });
                $("#TxtTransaccion_Parametros_IntAplicaValParametro4").dxLookup({ disabled: false });
                $("#TxtTransaccion_Parametros_IntPorValParametro4").dxNumberBox({ disabled: false });
                $("#TxtTransaccion_Parametros_IntEditableValor4").dxCheckBox({ disabled: false });
            } else {
                $("#TxtTransaccion_Parametros_StrValParametro4").dxTextBox({ disabled: true });
                $("#TxtTransaccion_Parametros_IntAplicaValParametro4").dxLookup({ disabled: true });
                $("#TxtTransaccion_Parametros_IntPorValParametro4").dxNumberBox({ disabled: true });
                $("#TxtTransaccion_Parametros_IntEditableValor4").dxCheckBox({ disabled: true });
            }
        }
    });

    $("#TxtTransaccion_Parametros_StrValParametro1").dxTextBox({
        label: "**Texto**",
        min: 0,
        onValueChanged: function (data) {
            Datos_Parametros_StrValParametro1 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_StrValParametro2").dxTextBox({
        label: "**Texto**",
        min: 0,
        onValueChanged: function (data) {
            Datos_Parametros_StrValParametro2 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_StrValParametro3").dxTextBox({
        label: "**Texto**",
        min: 0,
        onValueChanged: function (data) {
            Datos_Parametros_StrValParametro3 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_StrValParametro4").dxTextBox({
        label: "**Texto**",
        min: 0,
        onValueChanged: function (data) {
            Datos_Parametros_StrValParametro4 = data.value;
        }
    });

    CargarListaLookupC("", "TxtTransaccion_Parametros_IntAplicaValParametro1", "", "ID", "Descripcion");
    $("#TxtTransaccion_Parametros_IntAplicaValParametro1").dxLookup({
        label: "**Aplica**",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: datos_parametros_IntAplicaValParametro
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 1015,
        onValueChanged: function (data) {
            Datos_parametros_IntAplicaValParametro1 = data.value;
        }
    });

    CargarListaLookupC("", "TxtTransaccion_Parametros_IntAplicaValParametro2", "", "ID", "Descripcion");
    $("#TxtTransaccion_Parametros_IntAplicaValParametro2").dxLookup({
        label: "**Aplica**",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: datos_parametros_IntAplicaValParametro
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 1015,
        onValueChanged: function (data) {
            Datos_parametros_IntAplicaValParametro2 = data.value;
        }
    });

    CargarListaLookupC("", "TxtTransaccion_Parametros_IntAplicaValParametro3", "", "ID", "Descripcion");
    $("#TxtTransaccion_Parametros_IntAplicaValParametro3").dxLookup({
        label: "**Aplica**",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: datos_parametros_IntAplicaValParametro
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 1015,
        onValueChanged: function (data) {
            Datos_parametros_IntAplicaValParametro3 = data.value;
        }
    });

    CargarListaLookupC("", "TxtTransaccion_Parametros_IntAplicaValParametro4", "", "ID", "Descripcion");
    $("#TxtTransaccion_Parametros_IntAplicaValParametro4").dxLookup({
        label: "**Aplica**",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: datos_parametros_IntAplicaValParametro
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 1015,
        onValueChanged: function (data) {
            Datos_parametros_IntAplicaValParametro4 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_IntPorValParametro1").dxNumberBox({
        label: "**% Apli**",
        tabIndex: 16,
        showSpinButtons: true,
        min: 0,
        max: 1,
        step: 0.01,
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        onValueChanged: function (data) {
            Datos_Parametros_IntPorValParametro1 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_IntPorValParametro2").dxNumberBox({
        label: "**% Apli**",
        tabIndex: 16,
        showSpinButtons: true,
        min: 0,
        max: 1,
        step: 0.01,
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        onValueChanged: function (data) {
            Datos_Parametros_IntPorValParametro2 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_IntPorValParametro3").dxNumberBox({
        label: "**% Apli**",
        tabIndex: 16,
        showSpinButtons: true,
        min: 0,
        max: 1,
        step: 0.01,
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        onValueChanged: function (data) {
            Datos_Parametros_IntPorValParametro3 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_IntPorValParametro4").dxNumberBox({
        label: "**% Apli**",
        tabIndex: 16,
        showSpinButtons: true,
        min: 0,
        max: 1,
        step: 0.01,
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        onValueChanged: function (data) {
            Datos_Parametros_IntPorValParametro4 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_IntPorOrigen1").dxCheckBox({
        tabIndex: 43,
        text: '**% Productos**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_IntPorOrigen1 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_IntPorMaximo").dxCheckBox({
        tabIndex: 43,
        text: '**% Máximo**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_IntPorMaximo = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_IntEditableValor1").dxCheckBox({
        tabIndex: 43,
        text: '**Editable**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_IntEditableValor1 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_IntEditableValor2").dxCheckBox({
        tabIndex: 43,
        text: '**Editable**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_IntEditableValor2 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_IntEditableValor3").dxCheckBox({
        tabIndex: 43,
        text: '**Editable**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_IntEditableValor3 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_IntEditableValor4").dxCheckBox({
        tabIndex: 43,
        text: '**Editable**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_IntEditableValor4 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_IntSumValaTotal").dxCheckBox({
        tabIndex: 43,
        text: '**Suma Valores**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_IntSumValaTotal = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_IntAfectaCosto").dxCheckBox({
        tabIndex: 43,
        text: '**Afecta Costo**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_IntAfectaCosto = data.value;
        }
    });

    CargarListaLookupC("", "txtTransaccion_IntMuestraTexto1", "", "ID", "Descripcion");
    $("#txtTransaccion_IntMuestraTexto1").dxLookup({
        label: "**Texto Doc**",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: datos_Parametros_IntMuestraTexto1
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 1015,
        onValueChanged: function (data) {
            Datos_Parametros_IntMuestraTexto1 = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_IntDependenciaTerceroAux").dxCheckBox({
        tabIndex: 43,
        text: '**Dep Tercero Aux**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_IntDependenciaTerceroAux = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_IntSmartPdfAdjunto").dxCheckBox({
        tabIndex: 43,
        text: '**Adjunta el Documento En Formato PDF**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_IntSmartPdfAdjunto = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_ActualizaRef").dxCheckBox({
        tabIndex: 44,
        text: 'Actualiza ref con datos lote ',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_ActualizaRef = data.value;
        }
    });

    $("#TxtTransaccion_Parametros_Fechas").dxCheckBox({
        tabIndex: 45,
        text: 'Fechas',
        onValueChanged: function (data) {
            Datos_Parametros_Fechas = (data.value) ? 1 : 0;

            if (data.value) {
                $("#TxtTransaccion_Fecha1").dxTextBox({ disabled: false });
                $("#TxtTransaccion_Fecha2").dxTextBox({ disabled: false });
                $("#TxtTransaccion_Fecha3").dxTextBox({ disabled: false });
                $("#TxtTransaccion_Fecha4").dxTextBox({ disabled: false });

            } else {
                $("#TxtTransaccion_Fecha1").dxTextBox({ disabled: true });
                $("#TxtTransaccion_Fecha2").dxTextBox({ disabled: true });
                $("#TxtTransaccion_Fecha3").dxTextBox({ disabled: true });
                $("#TxtTransaccion_Fecha4").dxTextBox({ disabled: true });
            }
        },
    });

    $("#TxtTransaccion_Fecha1").dxTextBox({
        label: "Fecha 1",
        tabIndex: 1037,
        name: "Fecha1",
        onValueChanged: function (data) {
            Datos_Fecha1 = data.value;
        }
    });

    $("#TxtTransaccion_Fecha2").dxTextBox({
        label: "Fecha 2",
        tabIndex: 1037,
        name: "Fecha2",
        onValueChanged: function (data) {
            Datos_Fecha2 = data.value;
        }
    });

    $("#TxtTransaccion_Fecha3").dxTextBox({
        label: "Fecha 3",
        tabIndex: 1037,
        name: "Fecha3",
        onValueChanged: function (data) {
            Datos_Fecha3 = data.value;
        }
    });

    $("#TxtTransaccion_Fecha4").dxTextBox({
        label: "Fecha 4",
        tabIndex: 1037,
        name: "Fecha4",
        onValueChanged: function (data) {
            Datos_Fecha4 = data.value;
        }
    });

    $("#TxtTransaccion_TerceroRefCia").dxCheckBox({
        tabIndex: 1040,
        text: 'Tercero RefCia ',
        onValueChanged: function (data) {
            if (data.value == true) {
                data.value = 1;
                $("#TxtTransaccion_TextoNombre").dxTextBox({ disabled: false });
                $("#TxtTransaccion_Parametros_StrTipoTerceroRef").dxLookup({ disabled: false });
            } else {
                data.value = 0;
                $("#TxtTransaccion_TextoNombre").dxTextBox({ disabled: true });
                $("#TxtTransaccion_Parametros_StrTipoTerceroRef").dxLookup({ disabled: true });
            }
            Datos_Parametros_TerceroRefCia = data.value;
        }
    });

    $("#TxtTransaccion_TextoNombre").dxTextBox({
        label: "Texto",
        tabIndex: 1037,
        name: "Texto",
        onValueChanged: function (data) {
            Datos_TextoNombre = data.value;
        }
    });

    CargarListaLookup("/api/TiposTerceros/ConsultarNew?valida_permiso=false", "TxtTransaccion_Parametros_StrTipoTerceroRef", "", "IntIdTipoTercero", "StrDescripcion");
    $("#TxtTransaccion_Parametros_StrTipoTerceroRef").dxLookup({
        label: "**Tipo Tercero**",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        displayExpr: "StrDescripcion",
        valueExpr: "IntIdTipoTercero",
        searchEnabled: true,
        onValueChanged: function (e) {
            Datos_Parametros_StrTipoTerceroRef = e.value;
        },
    });

    CargarListaLookup("/api/CorreosCampania/ObtenerLista?valida_permiso=false", "TxtTransaccion_Parametros_StrCampania", "", "StrIdCampania", "StrDescripcion");
    $("#TxtTransaccion_Parametros_StrCampania").dxLookup({
        label: "**Campaña**",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        displayExpr: "StrDescripcion",
        valueExpr: "StrIdCampania",
        searchEnabled: true,
        onValueChanged: function (e) {
            Datos_Parametros_StrCampania = e.value;
        },
    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: "Tipo Tercero",
        Nombre: 'TipoTercero',
        urlapi: '/api/TiposTerceros/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 9,
        LargoCodigo: 3,
        visible: false,
        LargoTexto: 9,
        EsFiltro: true,
        //Grupo_Validacion: GrupoValidarTransaccionGestion
    }).then(function (Datos) {
        $scope.TxtTransaccion_Parametros_TipoTercero = Datos;
    });

    $("#TxtTransaccion_AdjuntaFormatoPDF").dxCheckBox({
        tabIndex: 1040,
        visible: false,
        text: 'Adjunta el documento en formato PDF ',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Parametros_AdjuntaFormatoPDF = data.value;
        }
    });


    /*PESTAÑA pagos HAPPGI PLUS*/


    $("#TxtTransaccion_Pagos_AplicaA").dxRadioGroup({
        //tabIndex: 1019,
        items: datos_AplicaA,
        layout: "Horizontal",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_Pagos_AplicaA = data.value;
        }

    });

    $("#TxtTransaccion_Pagos_TerceroDetalle").dxCheckBox({
        tabIndex: 1040,
        text: 'Tercero Detalle',
        onValueChanged: function (data) {
            Datos_Pagos_TerceroDetalle = (data.value) ? 1 : 0;
        }
    });

    $("#TxtTransaccion_Pagos_Tercero2Detalle").dxCheckBox({
        tabIndex: 1040,
        text: 'Tercero2 Detalle',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Pagos_Tercero2Detalle = data.value;
        }
    });

    $("#TxtTransaccion_Pagos_Cuenta").dxCheckBox({
        tabIndex: 1040,
        text: 'Cuenta',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Pagos_Cuenta = data.value;
        }
    });

    $("#TxtTransaccion_Pagos_Base").dxCheckBox({
        tabIndex: 1040,
        text: 'Base',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Pagos_Base = data.value;
        }
    });

    $("#TxtTransaccion_Pagos_Beneficiario").dxCheckBox({
        tabIndex: 1040,
        text: 'Beneficiario',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Pagos_Beneficiario = data.value;
        }
    });

    $("#TxtTransaccion_Pagos_Detalle").dxCheckBox({
        tabIndex: 1040,
        text: 'Detalle',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Pagos_Detalle = data.value;
        }
    });

    $("#TxtTransaccion_Pagos_MuestraCxc_CxP").dxCheckBox({
        tabIndex: 1040,
        text: 'MuestraCxC y CxP',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Pagos_MuestraCP = data.value;
        }
    });

    $("#TxtTransaccion_Pagos_Bloqueo_NoTercero").dxCheckBox({
        tabIndex: 1040,
        text: 'Bloquea Pagos No Tercero',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Pagos_IntBloqueaPagoNoTercero = data.value;
        }
    });

    $("#TxtTransaccion_Pagos_IntMonedaPago").dxCheckBox({
        tabIndex: 1040,
        text: '**Maneja Moneda**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Pagos_IntMonedaPago = data.value;
        }
    });

    $("#TxtTransaccion_Pagos_IntManCartera").dxCheckBox({
        tabIndex: 1040,
        text: '**No Muestra Cartera**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Pagos_IntManCartera = data.value;
        }
    });

    $("#TxtTransaccion_Pagos_IntParametro1").dxCheckBox({
        tabIndex: 1040,
        text: '**Parámetro 1**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Transaccion_IntParametro1 = data.value;
        }
    });

    $("#TxtTransaccion_Pagos_IntEdadxFechaPago").dxCheckBox({
        tabIndex: 1040,
        text: '**Edad x Fec de Pago**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Pagos_IntEdadxFechaPago = data.value;
        }
    });

    $("#TxtTransaccion_Pagos_IntGestionPagos").dxCheckBox({
        tabIndex: 1040,
        text: '**Gestión Pagos**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Pagos_IntGestionPagos = data.value;
        }
    });

    $("#TxtTransaccion_Pagos_Comision").dxCheckBox({
        tabIndex: 1040,
        text: 'Comision',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Pagos_Comision = data.value;
        }
    });

    $("#TxtTransaccion_Pagos_BloqueaPagos").dxCheckBox({
        tabIndex: 1040,
        text: 'Bloquea pagos',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Pagos_BloqueaPagos = data.value;
        }
    });

    $("#TxtTransaccion_Pagos_Accion").dxRadioGroup({
        //tabIndex: 1019,
        items: datos_Accion,
        layout: "vertical",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_Pagos_Accion = data.value;
        },
    });

    $("#TxtTransaccion_Pagos_ReversaCartera").dxCheckBox({
        tabIndex: 1040,
        text: 'Reversa cartera',
        onValueChanged: function (data) {
            Datos_Pagos_ReversaCartera = (data.value) ? 1 : 0;
            if (data.value) {
                $("#TxtTransaccion_Pagos_Concepto").dxLookup({ disabled: false });
                $("#TxtTransaccion_Pagos_StrTipoCarteraDiferencia").dxLookup({ disabled: false });
            } else {
                $("#TxtTransaccion_Pagos_Concepto").dxLookup({ disabled: true });
                $("#TxtTransaccion_Pagos_StrTipoCarteraDiferencia").dxLookup({ disabled: true });
            }

        },
    });

    // Concepto
    CargarListaLookup("/api/ConceptosPago/ConsultarNew?valida_permiso=false", "TxtTransaccion_Pagos_Concepto", "", "StrIdConceptoPago", "StrDescripcion");
    $("#TxtTransaccion_Pagos_Concepto").dxLookup({
        label: "Concepto",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Pagos_Concepto = e.value;
        },
    });

    CargarListaLookup("/api/TiposCartera/ObtenerLista?valida_permiso=false", "TxtTransaccion_Pagos_StrTipoCarteraDiferencia", "", "StrIdTipoCartera", "StrDescripcion");
    $("#TxtTransaccion_Pagos_StrTipoCarteraDiferencia").dxLookup({
        label: "**T. Cartera Dife**",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        displayExpr: "StrDescripcion",
        valueExpr: "StrIdTipoCartera",
        searchEnabled: true,
        onValueChanged: function (e) {
            Datos_Pagos_StrTipoCarteraDiferencia = e.value;
        },
    });

    //SrvComboTabla.ObtenerFiltro({
    //    Titulo: "T.Cartera Dife",
    //    Nombre: 'TxtTransaccion_Pagos_TCarteraDife',
    //    urlapi: '/api/ConceptosNom/Consultar?valida_permiso=false',
    //    ValidarVacio: true,
    //    index: 9,
    //    LargoCodigo: 3,
    //    visible: false,
    //    LargoTexto: 9,
    //    EsFiltro: true,
    //    //Grupo_Validacion: GrupoValidarTransaccionGestion
    //}).then(function (Datos) {
    //    $scope.TxtTransaccion_Pagos_TCarteraDife = Datos;
    //});

    CargarListaLookup("/api/Transacciones/ObtenerLista?valida_permiso=false", "TxtTransaccion_Pagos_IntTipoReciboAux", "", "IntIdTransaccion", "StrDescripcion");
    $("#TxtTransaccion_Pagos_IntTipoReciboAux").dxLookup({
        label: "**Posfechados**",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Transaccion_Pagos_IntTipoReciboAux = e.value;
        },
    });

    //Origen concepto pago
    CargarListaLookup("/api/DatosFijos/ConsultarOrConcepto/", "TxtTransaccion_Pagos_OrigenConcepto", "", "Codigo", "Descripcion");
    $("#TxtTransaccion_Pagos_OrigenConcepto").dxLookup({
        label: "Or. Concepto",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_OrConcepto = e.value;
        },
    });

    //SrvDatosFijos.ConsultarOrConcepto().then(function (Datos) {
    //    Lista_Datos_OrConcepto = Datos;
    //    $("#TxtTransaccion_OrConcepto").dxSelectBox({
    //        tabIndex: 1023,
    //        dataSource: Datos,
    //        displayExpr: "Descripcion",
    //        valueExpr: "Codigo",
    //        value: 0,
    //        visible: false,
    //        searchEnabled: true,
    //        onValueChanged: function (data) {
    //            Datos_OrConcepto = data.value;
    //        }
    //    });
    //    $("#TxtTransaccion_OrConcepto").dxSelectBox({ value: Lista_Datos_OrConcepto[SeleccionarItem(Lista_Datos_OrConcepto, 0)].Codigo });
    //});

    SrvDatosFijos.ConsultarDocRefF9().then(function (Datos) {
        Lista_Datos_IntDocRefF9 = Datos;
        CargarListaLookupC("", "TxtTransaccion_DocRefF9", "", "Codigo", "Descripcion");
        $("#TxtTransaccion_DocRefF9").dxLookup({
            label: "**Doc Ref F9**",
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            items: Datos,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            searchEnabled: true,
            onValueChanged: function (data) {
                Datos_DocRefF9 = data.value;
            }
        });
        $("#TxtTransaccion_DocRefF9").dxLookup({ value: Lista_Datos_IntDocRefF9[SeleccionarItem(Lista_Datos_IntDocRefF9, 0)].Codigo });
    });

    $("#TxtTransaccion_Pagos_Abrev").dxCheckBox({
        tabIndex: 1040,
        text: 'Abrev',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Pagos_Abrev = data.value;
        }
    });

    $("#TxtTransaccion_Pagos_FormaPago").dxCheckBox({
        tabIndex: 1040,
        text: '**Forma Pago**',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Pagos_FormaPago = data.value;
        }
    });


    /*PESTAÑA IMPUESTOS*/

    $("#TxtTransaccion_Impto_ReteFteTercero").dxCheckBox({
        tabIndex: 42,
        text: 'Bases ReteFte Por Tercero',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Impto_ReteFteTercero = data.value;
        }
    });

    $("#TxtTransaccion_Impto_ReteIvaTercero").dxCheckBox({
        tabIndex: 43,
        text: 'Bases ReteIVA Por Tercero',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Impto_ReteIvaTercero = data.value;
        }
    });

    $("#TxtTransaccion_Impto_ReteCreeProducto").dxCheckBox({
        tabIndex: 44,
        text: 'Bases AutRetencion Por Producto (AIU)',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Impto_ReteCreeProducto = data.value;
        },
        //onContentReady: function (e) {
        //    $('#TxtTransaccion_Impto_ReteCreeProducto').keydown(function (data) {
        //        if (data.keyCode == 13 || data.keyCode == 113) {
        //            CambiarTab("Defecto");
        //            $("#txt_filtro_TxtTransaccion_CboCptoDocAdicional").focus();
        //        }
        //    });
        //}
    });


    // Defecto
    // Tercero Def
    CargarListaLookup("/api/Terceros/Obtener?valida_permiso=false", "TxtTransaccion_TerceroDef", "", "StrIdTercero", "StrNombre");
    $("#TxtTransaccion_TerceroDef").dxLookup({
        label: "Tercero Def",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        displayExpr: "StrNombre",
        valueExpr: "StrIdTercero",
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Transaccion_TerceroDef = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_TerceroDef").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    // Tercero Aux Def
    CargarListaLookup("/api/Terceros/Obtener?valida_permiso=false", "TxtTransaccion_TerceroAuxDef", "", "StrIdTercero", "StrNombre");
    $("#TxtTransaccion_TerceroAuxDef").dxLookup({
        label: "Tercero Aux Def",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        displayExpr: "StrNombre",
        valueExpr: "StrIdTercero",
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Transaccion_TerceroAuxDef = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_TerceroAuxDef").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    // FP Anticipos
    CargarListaLookup("/api/FormasPago/ConsultarNew?valida_permiso=false", "TxtTransaccion_FP_Anticipos", "", "IntIdFormaPago", "StrDescripcion");
    $("#TxtTransaccion_FP_Anticipos").dxLookup({
        label: "FP Anticipos",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        displayExpr: "StrDescripcion",
        valueExpr: "IntIdFormaPago",
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Transaccion_FP_Anticipos = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_FP_Anticipos").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(index);
        },
    });

    //Clase Def
    CargarListaLookup("/api/Clases/ObtenerLista", "TxtTransaccion_ClaseDef", "", "StrIdClase", "StrDescripcion");
    $("#TxtTransaccion_ClaseDef").dxLookup({
        label: "Clases Def",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        displayExpr: "StrDescripcion",
        valueExpr: "StrIdClase",
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Transaccion_ClaseDef = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_ClaseDef").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    // Bodega Def
    CargarListaLookup("/api/Bodegas/ObtenerLista?valida_permiso=false", "TxtTransaccion_BodegaDef", "", "IntIdBodega", "StrBodega");
    $("#TxtTransaccion_BodegaDef").dxLookup({
        label: "Bodega Def",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        displayExpr: "StrBodega",
        valueExpr: "IntIdBodega",
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Transaccion_BodegaDef = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_BodegaDef").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    // Bodega Aux Def
    CargarListaLookup("/api/Bodegas/ObtenerLista?valida_permiso=false", "TxtTransaccion_BodegaAuxDef", "", "IntIdBodega", "StrBodega");
    $("#TxtTransaccion_BodegaAuxDef").dxLookup({
        label: "Bodega Aux Def",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        displayExpr: "StrBodega",
        valueExpr: "IntIdBodega",
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Transaccion_BodegaAuxDef = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_BodegaAuxDef").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    // Sucursal
    CargarListaLookup("/api/Sucursales/ObtenerLista?valida_permiso=false", "TxtTransaccion_SucursalDef", "", "StrIdSucursal", "StrDescripcion");
    $("#TxtTransaccion_SucursalDef").dxLookup({
        label: "Sucursal",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        displayExpr: "StrDescripcion",
        valueExpr: "StrIdSucursal",
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Transaccion_SucursalDef = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_SucursalDef").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    // Centro de costo
    CargarListaLookup("/api/CentrosCostos/ObtenerLista?valida_permiso=false", "TxtTransaccion_CCostoDef", "", "StrIdCCosto", "StrDescripcion");
    $("#TxtTransaccion_CCostoDef").dxLookup({
        label: "Centro de costo",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        displayExpr: "StrDescripcion",
        valueExpr: "StrIdCCosto",
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Transaccion_CCostoDef = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_CCostoDef").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    // Subcentro de costo
    CargarListaLookup("/api/SubCentrosCostos/ObtenerLista?valida_permiso=false", "TxtTransaccion_SubCCostoDef", "", "StrIdSubCCosto", "StrDescripcion");
    $("#TxtTransaccion_SubCCostoDef").dxLookup({
        label: "Subcentro de costo",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        displayExpr: "StrDescripcion",
        valueExpr: "StrIdSubCCosto",
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Transaccion_SubCCostoDef = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_SubCCostoDef").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    // Transacción
    CargarListaLookup("/api/Transacciones/ObtenerLista?valida_permiso=false", "TxtTransaccion_TransaccionDef", "", "IntIdTransaccion", "StrDescripcion");
    $("#TxtTransaccion_TransaccionDef").dxLookup({
        label: "Transacción",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        displayExpr: "StrDescripcion",
        valueExpr: "IntIdTransaccion",
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Transaccion_TransaccionDef = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_TransaccionDef").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    // Forma de Pago
    CargarListaLookup("/api/FEListasApi/ConsultarListaNew?codigo_lista=2", "TxtTransaccion_FPagoDef", "", "CodigoItem", "DescripcionItem");
    $("#TxtTransaccion_FPagoDef").dxLookup({
        label: "F. Pago Dian",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        displayExpr: "DescripcionItem",
        valueExpr: "CodigoItem",
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Transaccion_FPagoDef = data.value;
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_FPagoDef").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    // Concepto de documento adicional
    CargarListaLookup("/api/ConceptosDocAdicionalDIAN/ConsultarNew", "TxtTransaccion_CboCptoDocAdicional", "", "StrIdCodigo", "StrDescripcion");
    $("#TxtTransaccion_CboCptoDocAdicional").dxLookup({
        label: "Concepto de documento adicional",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        displayExpr: "StrDescripcion",
        valueExpr: "StrIdCodigo",
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Transaccion_CboCptoDocAdicional = data.value;
            //TeclaEnterTransaccionDocAdicional();
        },
        onClosed: function (e) {
            var index = $("#TxtTransaccion_CboCptoDocAdicional").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    });

    CargarListaLookup("/api/TiposCartera/ObtenerLista?valida_permiso=false", "TxtTransaccion_Pagos_StrTipoCarteraDef", "", "StrIdTipoCartera", "StrDescripcion");
    $("#TxtTransaccion_Pagos_StrTipoCarteraDef").dxLookup({
        label: "**Tipo Cartera**",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        displayExpr: "StrDescripcion",
        valueExpr: "StrIdTipoCartera",
        searchEnabled: true,
        onValueChanged: function (e) {
            Datos_Pagos_StrTipoCarteraDef = e.value;
        },
    });

    $("#TxtTransaccion_Movil_StrTextoFormatoMovil").dxTextArea({
        label: "**Texto Impresión**",
        min: 0,
        onValueChanged: function (data) {
            Datos_Transaccion_StrTextoFormatoMovil = data.value;
        }
    });

    $("#TxtTransaccion_IntPosicionTextoFormatoMovil").dxRadioGroup({
        tabIndex: 1015,
        items: datos_IntPosicionTextoFormatoMovil,
        layout: "vertical",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_tr_IntPosicionTextoFormatoMovil = data.value;
        },
    });

    //** CAMPOS FORMATOS **//
    $("#TxtTransaccion_CamposFormatos_StrNombreComercialAdd").dxTextBox({
        label: "Nombre Comercial",
        min: 0,
        onValueChanged: function (data) {
            Datos_Tercero_StrNombreComercialAdd = data.value;
        }
    });

    $("#TxtTransaccion_CamposFormatos_StrDireccionAdd").dxTextBox({
        label: "Dirección",
        min: 0,
        onValueChanged: function (data) {
            Datos_Tercero_StrDireccionAdd = data.value;
        }
    });

    $("#TxtTransaccion_CamposFormatos_StrTelefonoAdd").dxTextBox({
        label: "Teléfono",
        min: 0,
        onValueChanged: function (data) {
            Datos_Tercero_StrTelefonoAdd = data.value;
        }
    });

    $("#TxtTransaccion_CamposFormatos_StrCorreoAdd").dxTextBox({
        label: "Correo electrónico",
        onValueChanged: function (data) {
            Datos_Transaccion_StrCorreoAdd = data.value;
        }
    });

    $("#TxtTransaccion_CamposFormatos_StrCiudadAdd").dxTextBox({
        label: "Ciudad",
        min: 0,
        onValueChanged: function (data) {
            Datos_Tercero_StrCiudadAdd = data.value;
        }
    });

    $("#TxtTransaccion_CamposFormatos_StrDetalleAddFE1").dxTextArea({
        label: "Detalle Adicional 1",
        min: 0,
        onValueChanged: function (data) {
            Datos_Transaccion_StrDetalleAddFE1 = data.value;
        }
    });

    $("#TxtTransaccion_CamposFormatos_StrDetalleAddFE2").dxTextArea({
        label: "Detalle Adicional 2",
        min: 0,
        onValueChanged: function (data) {
            Datos_Transaccion_StrDetalleAddFE2 = data.value;
        }
    });

    $("#TxtTransaccion_CamposFormatos_StrDetalleAddFE3").dxTextArea({
        label: "Detalle Adicional 3",
        min: 0,
        onValueChanged: function (data) {
            Datos_Transaccion_StrDetalleAddFE3 = data.value;
        }
    });

    $("#TxtTransaccion_CamposFormatos_StrDetalleAddFE4").dxTextArea({
        label: "Detalle Adicional 4",
        min: 0,
        onValueChanged: function (data) {
            Datos_Transaccion_StrDetalleAddFE4 = data.value;
        }
    });

    $("#TxtTransaccion_CamposFormatos_StrDetalleAddFE5").dxTextArea({
        label: "Detalle Adicional 5",
        min: 0,
        onValueChanged: function (data) {
            Datos_Transaccion_StrDetalleAddFE5 = data.value;
        }
    });


    //Tecla Enter Transacciones
    $scope.TeclaEnterTransaccionDocAdicionalCtrl = function () {

        if (TeclaEnterTransaccionDocAdicional.addEventListener) {

            setTimeout(function () {
                $("#BtnGuardarTransaccion").focus();
            }, 500);

        }
    }

    /*BOTONES FORMULARIO*/
    $("#BtnGuardarTransaccion").dxButton({
        tabIndex: 46,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: GrupoValidarTransaccionGestion,
        onClick: function (e) {
            $('#TxtTransaccion_Codigo').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTransaccionGestion,
                validationRules: [{
                    type: 'required',
                    message: 'Código requerido.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: "Código no puede ser mayor a 50 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "Código no permite caracteres especiales."
                }]
            });

            $('#TxtTransaccion_Descripcion').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTransaccionGestion,
                validationRules: [{
                    type: "required",
                    message: "Descripción requerida."
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: 'Descripción no puede ser mayor a 50 caracteres.'
                }]
            });

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarTransaccion();
            }
        }
    });

    $("#BtnCancelarTransaccion").dxButton({
        //tabIndex: 1044,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            TransaccionesIrAConsulta();
        }
    });

    function GuardarTransaccion() {

        var cod_empresa = 1;
        var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

        if (datos_usuario != undefined)
            cod_empresa = datos_usuario[0].IntEmpresaAd;

        Lista_Impuestos_Transaccion = [];
        AlmacenImpuestos.load().done(function (result) {
            result.forEach(function callback(item) {
                if (item.IntTerceroReg !== "" && item.IntTerceroReg !== null) {
                    var datos = {
                        "IntEmpresa": (item.IntEmpresa == "") ? cod_empresa : item.IntEmpresa,
                        "IntTransaccion": (item.IntTransaccion == "") ? Datos_Codigo : item.IntTransaccion,
                        "IntTerceroReg": item.IntTerceroReg,
                        "IntTerceroResp05": item.IntTerceroResp05,
                        "IntTerceroResp07": item.IntTerceroResp07,
                        "IntTerceroResp09": item.IntTerceroResp09,
                        "IntTerceroGranC": item.IntTerceroGranC,
                        "IntTerceroAutoR": item.IntTerceroAutoR,
                        "IntIva": item.IntIva,
                        "IntRetIva": item.IntRetIva,
                        "BolRetFuente": item.BolRetFuente,
                        "BolRetCree": item.BolRetCree,
                        "IntRetIvaSubTotal": item.IntRetIvaSubTotal,
                        "IntRetIca": item.IntRetIca,
                        "IntRestaRetFte": item.IntRestaRetFte,
                        "IntRestaRetIva": item.IntRestaRetIva,
                        "IntRestaRetIca": item.IntRestaRetIca,
                        "IntPersonaReg": item.IntPersonaReg
                    }
                    Lista_Impuestos_Transaccion.push(datos);
                }
            });
        });

        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjTransacciones = ({
                //General
                IntEmpresa: cod_empresa,
                IntIdTransaccion: Datos_Codigo,
                StrDescripcion: Datos_Descripcion,
                IntCausacion: Datos_Tipo_Causacion,
                IntPuntoVenta: Datos_PuntoVenta,
                //IntPagoF3: Datos_Validacion_F3,
                IntPrecioUnitario: Datos_Precio_Unitario,
                IntOrigenPrecioUnitario: Datos_Origen_Precio_Unitario,
                IntCuadre: Datos_Transaccion_Cuadre,
                IntFormatoFactura: Datos_Transaccion_Formato,
                IntFormatoPlataformaFE: Datos_Transaccion_IntFormatoPlataformaFE,
                IntOperacionDoc: Datos_Transaccion_OperacionDoc,
                IntTipoDocumentoElectronico: Datos_Transaccion_TipoDocElectronico,
                IntEstado: Datos_Activa,
                IntManConsecutivo: Datos_ControlConsecutivo,
                IntContFecha: Datos_ControlFecha,
                IntBloqueoFecha: Datos_BloqueoFecha,
                //IntControlPeriodo: Datos_NoControlPeriodo,
                IntValidaDocRef: Datos_ValidaDocRef,
                IntOpcionImpresion: Datos_IntOpcionImpresion,
                IntVisible: Datos_Visible,
                //IntControlUVT: Datos_Transaccion_ControlUVT,
                IntControlFechaLote: Datos_IntControlFechaLote,
                IntCreaEncabezadoDoc: Datos_IntControlCreaEncabezadoDoc,
                IntControlCambios: Datos_ControlCambios,
                IntImprimeCant0: Datos_ImprimeCantidad,
                IntEmailAuto: Datos_EmailAutomatico,
                IntImpresionLote: Datos_ImpresionLote,
                IntResumen: Datos_Resumen,
                IntValidaEstado: Datos_ValidaEstado,
                IntPermitePedidoCero: Datos_PermitePedidoCero,
                IntNoPermite0: Datos_NoCeroCcosto,

                //Documentos - Encabezado
                IntManSucursal: Datos_Doc_Sucursal,
                IntManCCosto: Datos_Doc_CCosto,
                IntManSubCCosto: Datos_Doc_SubCCosto,
                IntManClase: Datos_Doc_Clase,
                IntVendedor: Datos_Doc_Vendedor,
                IntVendedorUsuario: Datos_Doc_VendedorUsuario,
                IntVinculado: Datos_Doc_Dependencia,
                IntImagenes: Datos_Doc_Imagenes,
                IntCasos: Datos_Doc_Casos,
                IntEditAlertaCasos: Datos_Doc_AlertaCasos,
                IntDctoRef: Datos_Doc_ManejaDocRef,
                IntManMoneda: Datos_Doc_ManejaMoneda,
                IntParametro1: Datos_Transaccion_IntParametro1,
                IntPagos: Datos_Doc_Pagos,
                IntForPagoDIAN: Datos_Doc_FormaPago,
                IntConceptoDocAdicional: Datos_Doc_CptoAdicional,
                IntBodega: Datos_Doc_Bodega,
                IntBodegaDestino: Datos_Doc_Bodega_Aux,
                IntLocalEnc: Datos_Doc_Inmueble,
                IntTipoEvento: Datos_Doc_Tipo_Evento,
                IntManReferencia: Datos_Doc_Maneja_ref,

                //Documentos - Detalle
                IntSucursalDet: Datos_Det_Sucursal,
                IntCCostoDet: Datos_Det_CCosto,
                IntSubCCostoDet: Datos_Det_SubCCosto,
                IntVendedorDet: Datos_Det_Vendedor,
                IntTerceroDet: Datos_Det_Tercero,
                IntVinculadoDet: Datos_Det_Dependencia,
                IntMuestraExistencias: Datos_Det_Existencias,
                IntCargaDescripcion1: Datos_Det_Descripcion1,
                IntTalla: Datos_Det_Talla,
                IntLote: Datos_Det_Lote,
                IntLotexVencimiento: Datos_Det_LoteVence,
                IntBaseImptoDet: Datos_Det_BaseVisible,
                IntManUbicacion: Datos_Det_Ubicacion,
                IntPeso: Datos_Det_Peso,
                IntFecha1: Datos_Det_Fecha1,
                IntFecha2: Datos_Det_Fecha2,
                IntBodegaDet: Datos_Det_Bodega,
                IntManSerie: Datos_Det_IntManSerie,
                IntIncrementaSerie: Datos_Det_AutoincSerie,
                IntManDocRefD: Datos_Det_ManejaDocRef,
                IntManSerie1: Datos_Det_IntManSerie1,
                IntManSerie2: Datos_Det_IntManSerie2,
                IntManSerie3: Datos_Det_IntManSerie3,
                IntColor: Datos_Det_Color,
                IntGratis: Datos_Det_ProductoGratis,
                IntActivoFijo: Datos_Det_ActivoFijo,
                IntImpPlastico: Datos_Det_ImpPlastico,
                IntCampoProdDet: Datos_IntCampoProdDet,

                //Documentos - Tributarios
                IntIva: Datos_Transaccion_TributariosIva,
                IntFactura: Datos_Transaccion_TributariosFactura,
                IntIvaIncluido: Datos_Doc_IntIvaIncluido,
                IntManImpuesto1: Datos_Doc_IntManImpuesto1,
                IntManImpuesto2: Datos_Doc_IntManImpuesto2,
                IntActualizaIvaIncluido: Datos_Tribu_Actualiza_Iva_Incluido,
                IntBasesTerceroReferencia: Datos_Tribu_BasesTrip,
                IntIvaMonofasico: Datos_Tribu_Iva_Monofasico,

                //Documentos - Otros (Sueltos)
                IntFormatoFecha: Datos_Tribu_FormatoFecha_Corta_Larga,
                IntIngresoTicket: Datos_Doc_IngresoTicket,
                IntBusquedaPosTactil: Datos_Doc_BusPosTactil,
                IntDecimalesDet: Datos_Doc_Decimales_Detalle,
                IntDecimalesCartera: Datos_Doc_Decimales_Cartera,
                IntDecimalesTotales: Datos_Doc_Decimales_Totales,
                IntPlazoDoc: Datos_Doc_Plazo,
                IntUtilidad: Datos_Doc_Margen,
                IntObservacionTercero: Datos_Observacion_Tercero,
                StrObservaciones: Datos_Doc_Observaciones,
                IntActPosVenta: Datos_Doc_ActPosVenta,
                IntManPresupuesto: Datos_Doc_ManejaPresupuesto,
                IntVendedorPorCaja: Datos_Doc_VendedorCaja,

                //Cartera - Cartera
                IntCxC: Datos_Cartera_CuentaCobrar,
                IntCxP: Datos_Cartera_CuentaPagar,
                IntCapCartera: Datos_Cartera_CapturaCartera,
                IntCarteraOtroPeriodo: Datos_Cartera_CapturaCarteraOtroPeriodo,
                IntDefaultCartera: Datos_Cartera_CarteraPredeterm,
                IntManCuotas: Datos_Cartera_IntManCuotas,
                IntIntervaloCuotas: Datos_Cartera_IntIntervaloCuotas,
                IntManInteres: Datos_Cartera_IntManInteres,
                IntSoloNeto: Datos_IntSoloNeto,

                //Cartera - Reglas
                IntCapturaTotal: Datos_Cartera_CapturaValorT,
                IntTotalesManual: Datos_Cartera_TotalManual,
                IntMuestraCantidad: Datos_Cartera_MuestraCantidadK,
                IntFletes: Datos_Cartera_Fletes,
                IntFleteNoBases: Datos_Cartera_IvaEnFletes,
                IntFleteXCiudad: Datos_Cartera_FleteXCiudad,
                IntCantidadUno: Datos_CarteraAsumeCantidad,
                IntCantidadMinima: Datos_Cartera_CantidadMinima,
                IntValidaPrecio1: Datos_Cartera_ValidaPrecioMinimo,
                IntListaPreciosMinimo: Datos_Cartera_ListaPrecioMin,
                IntValidacionPrMin: Datos_Cartera_ValidacionPrMin,
                IntValidaPrecioMaximo: Datos_Cartera_ValidaPrecioMaximo,
                IntListaPreciosMaximo: Datos_Cartera_ListaPrecioMax,
                IntImportar: Datos_Cartera_Importar,
                IntCostoAlImportar: Datos_Cartera_CostoImportar,
                IntMoneda: Datos_Cartera_ActualizaMoneda,
                IntCargarF8: Datos_Cartera_CargarConF8,
                IntAjuste: Datos_Cartera_Ajuste,
                IntAjusteValor: Datos_Cartera_AjusteValor,

                //Cartera - Descuentos
                IntDescuento: Datos_Cartera_Maneja_Descuento,
                IntCapPorDescuento: Datos_Cartera_Captura_Porcentaje_Descuento,
                IntCapPorIntereses: Datos_Cartera_IntCapPorIntereses,
                IntCapturaDescuento: Datos_Cartera_Captura_Descuento,
                IntDescuentoAplicacion: Datos_Cartera_AplicacionDescuento,
                IntDescuentoPrioridad1: Datos_Cartera_DescuentoPrioridad1,
                IntDescuentoPrioridad2: Datos_Cartera_DescuentoPrioridad2,
                IntDescuentoPrioridad3: Datos_Cartera_DescuentoPrioridad3,
                IntDescuentoFin: Datos_Cartera_ManejaDctoFin,
                IntDescuentoFinProd: Datos_Cartera_DctoFinProducto,
                IntPlazoDesFinanciero: Datos_Cartera_PlazoTerceroDctoFin,
                IntValidaPorDescuento: Datos_Cartera_ValidaDescuentoMax,
                IntDescMaxPrioridad1: Datos_Cartera_DescuentosMaxPrioridad1,
                IntDescMaxPrioridad2: Datos_Cartera_DescuentosMaxPrioridad2,
                IntDescMaxPrioridad3: Datos_Cartera_DescuentosMaxPrioridad3,
                IntDescMaxPrioridad4: Datos_Cartera_DescuentosMaxPrioridad4,

                //Cartera - Control Dias
                IntControlDiasCartera: Datos_Cartera_ControlDias,
                IntDiasBloqueoCartera: Datos_Cartera_Dias,
                IntDiasXDependencia: Datos_Cartera_PorDependencia,

                //Cartera - Otros (Sueltos)
                IntPermitePago: Datos_Cartera_PermitePago,
                IntTipoReciboPago: Datos_Cartera_Transaccion,

                //Inventarios
                IntTipoTransaccion: Datos_Tipo_Mvto,
                IntTipoCosteo: Datos_Costeo,
                IntControlExistencias: Datos_Control_Existencias,
                IntPermiteAjuste: Datos_Permite_Ajuste,
                IntMensajeMin: Datos_Mensaje_Minimo,
                IntMensajeMAx: Datos_Mensaje_Maximo,
                IntManMenudeo: Datos_Maneja_Menudeo,
                IntValidaCantidad: Datos_Validad_Cantidad,
                IntUndMedida: Datos_Unidad_Media,
                IntCambiaVrUnitario: Datos_CambiarVr_Unitario,
                IntRegrabaDoc: Datos_Regraba_Doc,
                IntPromocionxCantidad: Datos_Promocion_Cantidad,
                IntManEnsamble: Datos_Ensamble,
                //IntTrEnsamble: Datos_Transaccion_Inventario,
                IntTipoEnsamble: Datos_TipoEnsamble_Inventario,
                //IntIncluyeProductoEnsamble: Datos_IncluyeProducto_Ensamble,
                IntEnsamblexBodega: Datos_PorBodega_Ensamble,
                IntMuestraCosto: Datos_Muestra_Costo,
                IntCapturaCosto: Datos_Captura_Costo,
                IntIvaenCosto: Datos_Impuestos_En_Costo,
                IntImpuesto1Costo: Datos_Impuestos_En_Costo1,
                IntImpuesto2Costo: Datos_Impuestos_En_Costo2,
                IntCostoAgregado: Datos_Inv_CostoAgregado,
                IntCostoAValidar: Datos_Inv_CostoAValidar,
                IntTotalCantidadXFactor: Datos_Total_Cantidad_Factor,
                IntValidaCantidadFactor: Datos_Valida_Cantidad_Factor,
                //IntIvaenCosto: Datos_Impuestos_Costo,
                IntValidaCosto: Datos_Valida_Costo,
                IntManFactor: Datos_IntManFactor,
                IntCalculoFactor: Datos_IntCalculoFactor,
                StrFactorTexto: Datos_StrFactorTexto,
                IntNoCantidadFactor: Datos_IntNoCantidadFactor,
                IntAsignaFactor: Datos_IntAsignaFactor,
                IntCantidadxFactor: Datos_IntCantidadxFactor,

                //Pedidos
                IntPedido: Datos_ManejaPedido,
                IntTransaccionPedido: Datos_Transaccion_Transaccion,
                IntTipoPedido: Datos_Pedido,
                IntGestionPedidos: Datos_GestionPedido,
                IntGenDocumento: Datos_GeneraDocAux,
                IntBodegaAux: Datos_BodegaAux,
                IntDocumentoAuxTerceroAux: Datos_TerceroAux,
                IntGenDocumentoCar: Datos_DocAuxCartera,
                IntTransaccionGenDocumento: Datos_Transaccion_TransaccionPedidos,
                StrMonedaDocAux: Datos_Transaccion_StrMonedaDocAux,
                IntPorcentajeGen: Datos_porcentaje,
                IntManejaPuntos: Datos_Pedidos_ManejaPuntos,
                DatVencePuntos: Datos_Pedidos_VencePuntos,
                IntAccionGestionPedido: Datos_IntAccionGestionPedido,

                //Producción
                IntProductoProduccion: Datos_IntProductoProduccion,
                IntCantidadProduccion: Datos_tr_IntCantidadProduccion,
                IntBtnTerminar: Datos_IntBtnTerminar,
                IntCostoXEtapas: Datos_IntCostoXEtapas,
                IntVrUnitarioProduccion: Datos_tr_IntVrUnitarioProduccion,

                //Dian
                StrNumResolucion: Datos_Dian_NroResolucion,
                StrPrefijo: Datos_Dian_Prefijo,
                DatFechaIniResol: Datos_Dian_FechaInicial,
                DatFechaResol: Datos_Dian_FechaFinal,
                DatFechaAprob: Datos_Dian_FechaAprobacion,
                IntDocI: Datos_Dian_Desde,
                IntDocF: Datos_Dian_Hasta,
                StrClaveTecnicaDIAN: Datos_Dian_ClaveTecnica,
                IntAvisoRango: Datos_Dian_AvisoRango,
                IntAvisoRangoDias: Datos_Dian_AvisoDias,
                IntEstadoFacturaE: Datos_Dian_Ambiente,
                StrIdSetDian: Datos_Dian_IdSetDia,
                StrResolucion: Datos_Dian_FormatoResolucion,
                IntControlRangos: Datos_Dian_ControlRangos,
                IntManejaAnexos: Datos_Dian_ManejaAnexos,
                IntEmailDependencia: Datos_Dian_EnviaEmailDependencia,
                IntMandatario: Datos_Dian_Mandatario,
                IntAgrupaDetalle: Datos_Dian_AgrupaDetalle,
                IntDocRefDian: Datos_Dian_OrderReference,
                InDespatchReference: Datos_Dian_DespatchDocumentReference,
                IntReceiptDocument: Datos_Dian_ReceiptDocumentReference,
                IntAdditionalReference: Datos_Dian_AdditionalDocumentReference,
                IntFechaAdditionalReference: Datos_Dian_FechaAdditionalDocument,
                IntValorPagoPasarela: Datos_tr_IntValorPagoPasarela,
                IntExtensionDIAN: Datos_tr_IntExtensionDIAN,
                IntFormaPagoDian: Datos_tr_IntFormaPagoDian,
                IntAlertaAnexos: Datos_IntAlertaAnexos,
                StrCodPrestadorSalud: Datos_Tr_StrCodPrestadorSalud,
                IntOpcionEnvioDianPos: 2,

                //Parametros
                IntManReferencia1: Datos_Parametros_TReferencia1,
                StrTextoReferencia1: Datos_Texto1,
                IntAlfaRef1: Datos_Parametros_TRef1,
                IntManReferencia2: Datos_Parametros_TReferencia2,
                StrTextoReferencia2: Datos_Texto2,
                IntAlfaRef2: Datos_Parametros_TRef2,
                IntManReferencia3: Datos_Parametros_TReferencia3,
                StrTextoReferencia3: Datos_Texto3,
                IntAlfaRef3: Datos_Parametros_TRef3,
                IntReferenciaDatosLote: Datos_Parametros_IntReferenciaDatosLote,
                IntValParametro1: Datos_Parametros_IntValParametro1,
                IntValParametro2: Datos_Parametros_IntValParametro2,
                IntValParametro3: Datos_Parametros_IntValParametro3,
                IntValParametro4: Datos_Parametros_IntValParametro4,
                StrValParametro1: Datos_Parametros_StrValParametro1,
                StrValParametro2: Datos_Parametros_StrValParametro2,
                StrValParametro3: Datos_Parametros_StrValParametro3,
                StrValParametro4: Datos_Parametros_StrValParametro4,
                IntAplicaValParametro1: Datos_parametros_IntAplicaValParametro1,
                IntAplicaValParametro2: Datos_parametros_IntAplicaValParametro2,
                IntAplicaValParametro3: Datos_parametros_IntAplicaValParametro3,
                IntAplicaValParametro4: Datos_parametros_IntAplicaValParametro4,
                IntPorValParametro1: Datos_Parametros_IntPorValParametro1,
                IntPorValParametro2: Datos_Parametros_IntPorValParametro2,
                IntPorValParametro3: Datos_Parametros_IntPorValParametro3,
                IntPorValParametro4: Datos_Parametros_IntPorValParametro4,
                IntPorOrigen1: Datos_Parametros_IntPorOrigen1,
                IntPorMaximo: Datos_Parametros_IntPorMaximo,
                IntEditableValor1: Datos_Parametros_IntEditableValor1,
                IntEditableValor2: Datos_Parametros_IntEditableValor2,
                IntEditableValor3: Datos_Parametros_IntEditableValor3,
                IntEditableValor4: Datos_Parametros_IntEditableValor4,
                IntSumValaTotal: Datos_Parametros_IntSumValaTotal,
                IntAfectaCosto: Datos_Parametros_IntAfectaCosto,
                //IntReferenciaDatosLote: Datos_Parametros_ActualizaRef,
                IntFechas: Datos_Parametros_Fechas,
                StrFecha1: Datos_Fecha1,
                StrFecha2: Datos_Fecha2,
                StrFecha3: Datos_Fecha3,
                StrFecha4: Datos_Fecha4,
                IntMuestraTexto1: Datos_Parametros_IntMuestraTexto1,
                IntDependenciaTerceroAux: Datos_Parametros_IntDependenciaTerceroAux,
                IntSmartPdfAdjunto: Datos_Parametros_IntSmartPdfAdjunto,
                IntTerceroRfcia: Datos_Parametros_TerceroRefCia,
                StrNombreTerceroRef: Datos_TextoNombre,
                StrTipoTerceroRef: Datos_Parametros_StrTipoTerceroRef,
                StrCampania: Datos_Parametros_StrCampania,
                ////StrTipoTerceroRef: txt_hgi_TipoTercero,
                //IntSmartPdfAdjunto: Datos_Parametros_AdjuntaFormatoPDF,

                //Pagos
                IntTipoPago: Datos_Pagos_AplicaA,
                IntNit: Datos_Pagos_TerceroDetalle,
                IntTercero2Detalle: Datos_Pagos_Tercero2Detalle,
                IntCuenta: Datos_Pagos_Cuenta,
                IntBase: Datos_Pagos_Base,
                IntBeneficiario: Datos_Pagos_Beneficiario,
                IntDetalle: Datos_Pagos_Detalle,
                IntMuestraCxcYCxp: Datos_Pagos_MuestraCP,
                IntBloqueaPagoNoTercero: Datos_Pagos_IntBloqueaPagoNoTercero,
                IntMonedaPago: Datos_Pagos_IntMonedaPago,
                IntManCartera: Datos_Pagos_IntManCartera,
                IntEdadxFechaPago: Datos_Pagos_IntEdadxFechaPago,
                IntGestionPagos: Datos_Pagos_IntGestionPagos,
                //IntParametro1: Datos_Pagos_IntParametro1,
                //IntComision: Datos_Pagos_Comision,
                //IntBloqueaPagoNoTercero: Datos_Pagos_BloqueaPagos,
                //IntMonedaPago: Datos_Pagos_ManejaMoneda,
                //IntManCartera: Datos_Pagos_NoMuestraCarrera,
                IntAccion: Datos_Pagos_Accion,
                IntRevCartera: Datos_Pagos_ReversaCartera,
                StrConceptoPago: Datos_Pagos_Concepto,
                StrTipoCarteraDiferencia: Datos_Pagos_StrTipoCarteraDiferencia,
                //StrTipoCarteraDiferencia: TxtTransaccion_Pagos_TCarteraDife,
                IntTipoReciboAux: Datos_Transaccion_Pagos_IntTipoReciboAux,
                IntOrigenConceptoPago: Number(Datos_OrConcepto),
                IntDocRefF9: Datos_DocRefF9,
                //StrPagoAbr: Datos_Pagos_Abrev,
                IntFormaPagoCap: Datos_Pagos_FormaPago,

                //Impuestos
                IntBaseReteFteXTercero: Datos_Impto_ReteFteTercero,
                IntBaseReteIvaXTercero: Datos_Impto_ReteIvaTercero,
                IntBaseReteCreeAIU: Datos_Impto_ReteCreeProducto,
                TblRetRegimen: Lista_Impuestos_Transaccion,

                //Defecto
                StrTerceroDef: Datos_Transaccion_TerceroDef,
                StrTerceroAuxDef: Datos_Transaccion_TerceroAuxDef,
                StrClaseDef: Datos_Transaccion_ClaseDef,
                StrFPAnticiposDef: Datos_Transaccion_FP_Anticipos,
                StrBodegaDef: Datos_Transaccion_BodegaDef,
                StrBodegaDDef: Datos_Transaccion_BodegaAuxDef,
                StrCCostoDef: Datos_Transaccion_CCostoDef,
                StrSubCCostoDef: Datos_Transaccion_SubCCostoDef,
                StrSucursalesDef: Datos_Transaccion_SucursalDef,
                StrTransaccionDef: Datos_Transaccion_TransaccionDef,
                StrFormaDePagoDef: Datos_Transaccion_FPagoDef,
                StrConceptoDocAdicionalDef: Datos_Transaccion_CboCptoDocAdicional,
                StrTipoCarteraDef: Datos_Pagos_StrTipoCarteraDef,

                //Movil
                StrTextoFormatoMovil: Datos_Transaccion_StrTextoFormatoMovil,
                IntPosicionTextoFormatoMovil: Datos_tr_IntPosicionTextoFormatoMovil,

                //Campos Formatos
                StrNombreComercialAdd: Datos_Tercero_StrNombreComercialAdd,
                StrDireccionAdd: Datos_Tercero_StrDireccionAdd,
                StrTelefonoAdd: Datos_Tercero_StrTelefonoAdd,
                StrCorreoAdd: Datos_Transaccion_StrCorreoAdd,
                StrCiudadAdd: Datos_Tercero_StrCiudadAdd,
                StrDetalleAddFE1: Datos_Transaccion_StrDetalleAddFE1,
                StrDetalleAddFE2: Datos_Transaccion_StrDetalleAddFE2,
                StrDetalleAddFE3: Datos_Transaccion_StrDetalleAddFE3,
                StrDetalleAddFE4: Datos_Transaccion_StrDetalleAddFE4,
                StrDetalleAddFE5: Datos_Transaccion_StrDetalleAddFE5,

            });

            var existe_trx = MaestroExiste(AlmacenTransacciones, "IntIdTransaccion", "StrDescripcion", Datos_Codigo);

            if (!existe_trx) {
                SrvTransacciones.Guardar(ObjTransacciones).then(function (data) {
                    $rootScope.obtenerTransacciones();
                    FocoRegistro(data.IntIdTransaccion);

                    $("#gridTransacciones").dxDataGrid("instance").refresh();
                    $("#gridTransacciones").dxDataGrid("instance").focus();

                    TransaccionesIrAConsulta();
                    limpiarImpuesto();
                    LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                }, function (response) {
                    $('#txtIntIdTransaccion').focus();
                });
            }
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjTransacciones = ({
                //General
                IntEmpresa: cod_empresa,
                IntIdTransaccion: Datos_Codigo,
                StrDescripcion: Datos_Descripcion,
                IntCausacion: Datos_Tipo_Causacion,
                IntPuntoVenta: Datos_PuntoVenta,
                //IntPagoF3: Datos_Validacion_F3,
                IntPrecioUnitario: Datos_Precio_Unitario,
                IntOrigenPrecioUnitario: Datos_Origen_Precio_Unitario,
                IntCuadre: Datos_Transaccion_Cuadre,
                IntFormatoFactura: Datos_Transaccion_Formato,
                IntFormatoPlataformaFE: Datos_Transaccion_IntFormatoPlataformaFE,
                IntOperacionDoc: Datos_Transaccion_OperacionDoc,
                IntTipoDocumentoElectronico: Datos_Transaccion_TipoDocElectronico,
                IntEstado: Datos_Activa,
                IntManConsecutivo: Datos_ControlConsecutivo,
                IntContFecha: Datos_ControlFecha,
                IntBloqueoFecha: Datos_BloqueoFecha,
                //IntControlPeriodo: Datos_NoControlPeriodo,
                IntValidaDocRef: Datos_ValidaDocRef,
                IntControlFechaLote: Datos_IntControlFechaLote,
                IntCreaEncabezadoDoc: Datos_IntControlCreaEncabezadoDoc,
                IntOpcionImpresion: Datos_IntOpcionImpresion,
                IntVisible: Datos_Visible,
                IntImpresionLote: Datos_ImpresionLote,
                //IntControlUVT: Datos_Transaccion_ControlUVT,
                IntControlCambios: Datos_ControlCambios,
                IntImprimeCant0: Datos_ImprimeCantidad,
                IntEmailAuto: Datos_EmailAutomatico,
                IntImpresionLote: Datos_ImpresionLote,
                IntResumen: Datos_Resumen,
                IntValidaEstado: Datos_ValidaEstado,
                IntPermitePedidoCero: Datos_PermitePedidoCero,
                IntNoPermite0: Datos_NoCeroCcosto,

                //Documentos - Encabezado
                IntManSucursal: Datos_Doc_Sucursal,
                IntManCCosto: Datos_Doc_CCosto,
                IntManSubCCosto: Datos_Doc_SubCCosto,
                IntManClase: Datos_Doc_Clase,
                IntVendedor: Datos_Doc_Vendedor,
                IntVendedorUsuario: Datos_Doc_VendedorUsuario,
                IntVinculado: Datos_Doc_Dependencia,
                IntImagenes: Datos_Doc_Imagenes,
                IntCasos: Datos_Doc_Casos,
                IntEditAlertaCasos: Datos_Doc_AlertaCasos,
                IntDctoRef: Datos_Doc_ManejaDocRef,
                IntManMoneda: Datos_Doc_ManejaMoneda,
                IntParametro1: Datos_Transaccion_IntParametro1,
                IntPagos: Datos_Doc_Pagos,
                IntForPagoDIAN: Datos_Doc_FormaPago,
                IntConceptoDocAdicional: Datos_Doc_CptoAdicional,
                IntBodega: Datos_Doc_Bodega,
                IntBodegaDestino: Datos_Doc_Bodega_Aux,
                IntLocalEnc: Datos_Doc_Inmueble,
                IntTipoEvento: Datos_Doc_Tipo_Evento,
                IntManReferencia: Datos_Doc_Maneja_ref,

                //Documentos - Detalle
                IntSucursalDet: Datos_Det_Sucursal,
                IntCCostoDet: Datos_Det_CCosto,
                IntSubCCostoDet: Datos_Det_SubCCosto,
                IntVendedorDet: Datos_Det_Vendedor,
                IntTerceroDet: Datos_Det_Tercero,
                IntVinculadoDet: Datos_Det_Dependencia,
                IntMuestraExistencias: Datos_Det_Existencias,
                IntCargaDescripcion1: Datos_Det_Descripcion1,
                IntTalla: Datos_Det_Talla,
                IntLote: Datos_Det_Lote,
                IntLotexVencimiento: Datos_Det_LoteVence,
                IntBaseImptoDet: Datos_Det_BaseVisible,
                IntManUbicacion: Datos_Det_Ubicacion,
                IntPeso: Datos_Det_Peso,
                IntFecha1: Datos_Det_Fecha1,
                IntFecha2: Datos_Det_Fecha2,
                IntBodegaDet: Datos_Det_Bodega,
                IntManSerie: Datos_Det_IntManSerie,
                IntIncrementaSerie: Datos_Det_AutoincSerie,
                IntManDocRefD: Datos_Det_ManejaDocRef,
                IntManSerie1: Datos_Det_IntManSerie1,
                IntManSerie2: Datos_Det_IntManSerie2,
                IntManSerie3: Datos_Det_IntManSerie3,
                IntColor: Datos_Det_Color,
                IntGratis: Datos_Det_ProductoGratis,
                IntActivoFijo: Datos_Det_ActivoFijo,
                IntImpPlastico: Datos_Det_ImpPlastico,
                IntCampoProdDet: Datos_IntCampoProdDet,

                //Documentos - Tributarios
                IntIva: Datos_Transaccion_TributariosIva,
                IntFactura: Datos_Transaccion_TributariosFactura,
                IntIvaIncluido: Datos_Doc_IntIvaIncluido,
                IntManImpuesto1: Datos_Doc_IntManImpuesto1,
                IntManImpuesto2: Datos_Doc_IntManImpuesto2,
                IntActualizaIvaIncluido: Datos_Tribu_Actualiza_Iva_Incluido,
                IntBasesTerceroReferencia: Datos_Tribu_BasesTrip,
                IntIvaMonofasico: Datos_Tribu_Iva_Monofasico,

                //Documentos - Otros (Sueltos)
                IntFormatoFecha: Datos_Tribu_FormatoFecha_Corta_Larga,
                IntIngresoTicket: Datos_Doc_IngresoTicket,
                IntBusquedaPosTactil: Datos_Doc_BusPosTactil,
                IntDecimalesDet: Datos_Doc_Decimales_Detalle,
                IntDecimalesCartera: Datos_Doc_Decimales_Cartera,
                IntDecimalesTotales: Datos_Doc_Decimales_Totales,
                IntPlazoDoc: Datos_Doc_Plazo,
                IntUtilidad: Datos_Doc_Margen,
                IntObservacionTercero: Datos_Observacion_Tercero,
                StrObservaciones: Datos_Doc_Observaciones,
                IntActPosVenta: Datos_Doc_ActPosVenta,
                IntManPresupuesto: Datos_Doc_ManejaPresupuesto,
                IntVendedorPorCaja: Datos_Doc_VendedorCaja,

                //Cartera - Cartera
                IntCxC: Datos_Cartera_CuentaCobrar,
                IntCxP: Datos_Cartera_CuentaPagar,
                IntCapCartera: Datos_Cartera_CapturaCartera,
                IntCarteraOtroPeriodo: Datos_Cartera_CapturaCarteraOtroPeriodo,
                IntDefaultCartera: Datos_Cartera_CarteraPredeterm,
                IntManCuotas: Datos_Cartera_IntManCuotas,
                IntIntervaloCuotas: Datos_Cartera_IntIntervaloCuotas,
                IntManInteres: Datos_Cartera_IntManInteres,
                IntSoloNeto: Datos_IntSoloNeto,

                //Cartera - Reglas
                IntCapturaTotal: Datos_Cartera_CapturaValorT,
                IntTotalesManual: Datos_Cartera_TotalManual,
                IntMuestraCantidad: Datos_Cartera_MuestraCantidadK,
                IntFletes: Datos_Cartera_Fletes,
                IntFleteNoBases: Datos_Cartera_IvaEnFletes,
                IntFleteXCiudad: Datos_Cartera_FleteXCiudad,
                IntCantidadUno: Datos_CarteraAsumeCantidad,
                IntCantidadMinima: Datos_Cartera_CantidadMinima,
                IntValidaPrecio1: Datos_Cartera_ValidaPrecioMinimo,
                IntListaPreciosMinimo: Datos_Cartera_ListaPrecioMin,
                IntValidacionPrMin: Datos_Cartera_ValidacionPrMin,
                IntValidaPrecioMaximo: Datos_Cartera_ValidaPrecioMaximo,
                IntListaPreciosMaximo: Datos_Cartera_ListaPrecioMax,
                IntImportar: Datos_Cartera_Importar,
                IntCostoAlImportar: Datos_Cartera_CostoImportar,
                IntMoneda: Datos_Cartera_ActualizaMoneda,
                IntCargarF8: Datos_Cartera_CargarConF8,
                IntAjuste: Datos_Cartera_Ajuste,
                IntAjusteValor: Datos_Cartera_AjusteValor,

                //Cartera - Descuentos
                IntDescuento: Datos_Cartera_Maneja_Descuento,
                IntCapPorDescuento: Datos_Cartera_Captura_Porcentaje_Descuento,
                IntCapturaDescuento: Datos_Cartera_Captura_Descuento,
                IntCapPorIntereses: Datos_Cartera_IntCapPorIntereses,
                IntDescuentoAplicacion: Datos_Cartera_AplicacionDescuento,
                IntDescuentoPrioridad1: Datos_Cartera_DescuentoPrioridad1,
                IntDescuentoPrioridad2: Datos_Cartera_DescuentoPrioridad2,
                IntDescuentoPrioridad3: Datos_Cartera_DescuentoPrioridad3,
                IntDescuentoFin: Datos_Cartera_ManejaDctoFin,
                IntDescuentoFinProd: Datos_Cartera_DctoFinProducto,
                IntPlazoDesFinanciero: Datos_Cartera_PlazoTerceroDctoFin,
                IntValidaPorDescuento: Datos_Cartera_ValidaDescuentoMax,
                IntDescMaxPrioridad1: Datos_Cartera_DescuentosMaxPrioridad1,
                IntDescMaxPrioridad2: Datos_Cartera_DescuentosMaxPrioridad2,
                IntDescMaxPrioridad3: Datos_Cartera_DescuentosMaxPrioridad3,
                IntDescMaxPrioridad4: Datos_Cartera_DescuentosMaxPrioridad4,

                //Cartera - Control Dias
                IntControlDiasCartera: Datos_Cartera_ControlDias,
                IntDiasBloqueoCartera: Datos_Cartera_Dias,
                IntDiasXDependencia: Datos_Cartera_PorDependencia,

                //Cartera - Otros (Sueltos)
                IntPermitePago: Datos_Cartera_PermitePago,
                IntTipoReciboPago: Datos_Cartera_Transaccion,

                //Inventarios
                IntTipoTransaccion: Datos_Tipo_Mvto,
                IntTipoCosteo: Datos_Costeo,
                IntControlExistencias: Datos_Control_Existencias,
                IntPermiteAjuste: Datos_Permite_Ajuste,
                IntMensajeMin: Datos_Mensaje_Minimo,
                IntMensajeMAx: Datos_Mensaje_Maximo,
                IntManMenudeo: Datos_Maneja_Menudeo,
                IntValidaCantidad: Datos_Validad_Cantidad,
                IntUndMedida: Datos_Unidad_Media,
                IntCambiaVrUnitario: Datos_CambiarVr_Unitario,
                IntRegrabaDoc: Datos_Regraba_Doc,
                IntPromocionxCantidad: Datos_Promocion_Cantidad,
                IntManEnsamble: Datos_Ensamble,
                //IntTrEnsamble: Datos_Transaccion_Inventario,
                IntTipoEnsamble: Datos_TipoEnsamble_Inventario,
                //IntIncluyeProductoEnsamble: Datos_IncluyeProducto_Ensamble,
                IntEnsamblexBodega: Datos_PorBodega_Ensamble,
                IntMuestraCosto: Datos_Muestra_Costo,
                IntCapturaCosto: Datos_Captura_Costo,
                IntIvaenCosto: Datos_Impuestos_En_Costo,
                IntImpuesto1Costo: Datos_Impuestos_En_Costo1,
                IntImpuesto2Costo: Datos_Impuestos_En_Costo2,
                IntCostoAgregado: Datos_Inv_CostoAgregado,
                IntCostoAValidar: Datos_Inv_CostoAValidar,
                IntTotalCantidadXFactor: Datos_Total_Cantidad_Factor,
                IntValidaCantidadFactor: Datos_Valida_Cantidad_Factor,
                //IntIvaenCosto: Datos_Impuestos_Costo,
                IntValidaCosto: Datos_Valida_Costo,
                IntManFactor: Datos_IntManFactor,
                IntCalculoFactor: Datos_IntCalculoFactor,
                StrFactorTexto: Datos_StrFactorTexto,
                IntNoCantidadFactor: Datos_IntNoCantidadFactor,
                IntAsignaFactor: Datos_IntAsignaFactor,
                IntCantidadxFactor: Datos_IntCantidadxFactor,

                //Pedidos
                IntPedido: Datos_ManejaPedido,
                IntTipoPedido: Datos_Pedido,
                IntTransaccionPedido: Datos_Transaccion_Transaccion,
                IntGestionPedidos: Datos_GestionPedido,
                IntGenDocumento: Datos_GeneraDocAux,
                IntBodegaAux: Datos_BodegaAux,
                IntDocumentoAuxTerceroAux: Datos_TerceroAux,
                IntGenDocumentoCar: Datos_DocAuxCartera,
                IntTransaccionGenDocumento: Datos_Transaccion_TransaccionPedidos,
                StrMonedaDocAux: Datos_Transaccion_StrMonedaDocAux,
                IntPorcentajeGen: Datos_porcentaje,
                IntManejaPuntos: Datos_Pedidos_ManejaPuntos,
                DatVencePuntos: Datos_Pedidos_VencePuntos,
                IntAccionGestionPedido: Datos_IntAccionGestionPedido,

                //Producción
                IntProductoProduccion: Datos_IntProductoProduccion,
                IntCantidadProduccion: Datos_tr_IntCantidadProduccion,
                IntBtnTerminar: Datos_IntBtnTerminar,
                IntCostoXEtapas: Datos_IntCostoXEtapas,
                IntVrUnitarioProduccion: Datos_tr_IntVrUnitarioProduccion,

                //Dian
                StrNumResolucion: Datos_Dian_NroResolucion,
                StrPrefijo: Datos_Dian_Prefijo,
                DatFechaIniResol: Datos_Dian_FechaInicial,
                DatFechaResol: Datos_Dian_FechaFinal,
                DatFechaAprob: Datos_Dian_FechaAprobacion,
                IntDocI: Datos_Dian_Desde,
                IntDocF: Datos_Dian_Hasta,
                StrClaveTecnicaDIAN: Datos_Dian_ClaveTecnica,
                IntAvisoRango: Datos_Dian_AvisoRango,
                IntAvisoRangoDias: Datos_Dian_AvisoDias,
                IntEstadoFacturaE: Datos_Dian_Ambiente,
                StrIdSetDian: Datos_Dian_IdSetDia,
                StrResolucion: Datos_Dian_FormatoResolucion,
                IntControlRangos: Datos_Dian_ControlRangos,
                IntManejaAnexos: Datos_Dian_ManejaAnexos,
                IntEmailDependencia: Datos_Dian_EnviaEmailDependencia,
                IntMandatario: Datos_Dian_Mandatario,
                IntAgrupaDetalle: Datos_Dian_AgrupaDetalle,
                IntDocRefDian: Datos_Dian_OrderReference,
                InDespatchReference: Datos_Dian_DespatchDocumentReference,
                IntReceiptDocument: Datos_Dian_ReceiptDocumentReference,
                IntAdditionalReference: Datos_Dian_AdditionalDocumentReference,
                IntFechaAdditionalReference: Datos_Dian_FechaAdditionalDocument,
                IntValorPagoPasarela: Datos_tr_IntValorPagoPasarela,
                IntExtensionDIAN: Datos_tr_IntExtensionDIAN,
                IntFormaPagoDian: Datos_tr_IntFormaPagoDian,
                IntAlertaAnexos: Datos_IntAlertaAnexos,
                StrCodPrestadorSalud: Datos_Tr_StrCodPrestadorSalud,
                IntOpcionEnvioDianPos: 2,

                //Parametros
                IntManReferencia1: Datos_Parametros_TReferencia1,
                StrTextoReferencia1: Datos_Texto1,
                IntAlfaRef1: Datos_Parametros_TRef1,
                IntManReferencia2: Datos_Parametros_TReferencia2,
                StrTextoReferencia2: Datos_Texto2,
                IntAlfaRef2: Datos_Parametros_TRef2,
                IntManReferencia3: Datos_Parametros_TReferencia3,
                StrTextoReferencia3: Datos_Texto3,
                IntAlfaRef3: Datos_Parametros_TRef3,
                IntReferenciaDatosLote: Datos_Parametros_IntReferenciaDatosLote,
                IntValParametro1: Datos_Parametros_IntValParametro1,
                IntValParametro2: Datos_Parametros_IntValParametro2,
                IntValParametro3: Datos_Parametros_IntValParametro3,
                IntValParametro4: Datos_Parametros_IntValParametro4,
                StrValParametro1: Datos_Parametros_StrValParametro1,
                StrValParametro2: Datos_Parametros_StrValParametro2,
                StrValParametro3: Datos_Parametros_StrValParametro3,
                StrValParametro4: Datos_Parametros_StrValParametro4,
                IntAplicaValParametro1: Datos_parametros_IntAplicaValParametro1,
                IntAplicaValParametro2: Datos_parametros_IntAplicaValParametro2,
                IntAplicaValParametro3: Datos_parametros_IntAplicaValParametro3,
                IntAplicaValParametro4: Datos_parametros_IntAplicaValParametro4,
                IntPorValParametro1: Datos_Parametros_IntPorValParametro1,
                IntPorValParametro2: Datos_Parametros_IntPorValParametro2,
                IntPorValParametro3: Datos_Parametros_IntPorValParametro3,
                IntPorValParametro4: Datos_Parametros_IntPorValParametro4,
                IntPorOrigen1: Datos_Parametros_IntPorOrigen1,
                IntPorMaximo: Datos_Parametros_IntPorMaximo,
                IntEditableValor1: Datos_Parametros_IntEditableValor1,
                IntEditableValor2: Datos_Parametros_IntEditableValor2,
                IntEditableValor3: Datos_Parametros_IntEditableValor3,
                IntEditableValor4: Datos_Parametros_IntEditableValor4,
                IntSumValaTotal: Datos_Parametros_IntSumValaTotal,
                IntAfectaCosto: Datos_Parametros_IntAfectaCosto,
                //IntReferenciaDatosLote: Datos_Parametros_ActualizaRef,
                IntFechas: Datos_Parametros_Fechas,
                StrFecha1: Datos_Fecha1,
                StrFecha2: Datos_Fecha2,
                StrFecha3: Datos_Fecha3,
                StrFecha4: Datos_Fecha4,
                IntMuestraTexto1: Datos_Parametros_IntMuestraTexto1,
                IntDependenciaTerceroAux: Datos_Parametros_IntDependenciaTerceroAux,
                IntSmartPdfAdjunto: Datos_Parametros_IntSmartPdfAdjunto,
                IntTerceroRfcia: Datos_Parametros_TerceroRefCia,
                StrNombreTerceroRef: Datos_TextoNombre,
                StrTipoTerceroRef: Datos_Parametros_StrTipoTerceroRef,
                StrCampania: Datos_Parametros_StrCampania,
                ////StrTipoTerceroRef: txt_hgi_TipoTercero,
                //IntSmartPdfAdjunto: Datos_Parametros_AdjuntaFormatoPDF,

                //pagos
                IntTipoPago: Datos_Pagos_AplicaA,
                IntNit: Datos_Pagos_TerceroDetalle,
                IntTercero2Detalle: Datos_Pagos_Tercero2Detalle,
                IntCuenta: Datos_Pagos_Cuenta,
                IntBase: Datos_Pagos_Base,
                IntBeneficiario: Datos_Pagos_Beneficiario,
                IntDetalle: Datos_Pagos_Detalle,
                IntMuestraCxcYCxp: Datos_Pagos_MuestraCP,
                IntBloqueaPagoNoTercero: Datos_Pagos_IntBloqueaPagoNoTercero,
                IntMonedaPago: Datos_Pagos_IntMonedaPago,
                IntManCartera: Datos_Pagos_IntManCartera,
                IntEdadxFechaPago: Datos_Pagos_IntEdadxFechaPago,
                IntGestionPagos: Datos_Pagos_IntGestionPagos,
                //IntParametro1: Datos_Pagos_IntParametro1,
                //IntComision: Datos_Pagos_Comision,
                //IntBloqueaPagoNoTercero: Datos_Pagos_BloqueaPagos,
                //IntMonedaPago: Datos_Pagos_ManejaMoneda,
                //IntManCartera: Datos_Pagos_NoMuestraCarrera,
                IntAccion: Datos_Pagos_Accion,
                IntRevCartera: Datos_Pagos_ReversaCartera,
                StrConceptoPago: Datos_Pagos_Concepto,
                StrTipoCarteraDiferencia: Datos_Pagos_StrTipoCarteraDiferencia,
                //StrTipoCarteraDiferencia: TxtTransaccion_Pagos_TCarteraDife,
                IntTipoReciboAux: Datos_Transaccion_Pagos_IntTipoReciboAux,
                IntOrigenConceptoPago: Datos_OrConcepto,
                IntDocRefF9: Datos_DocRefF9,
                //StrPagoAbr: Datos_Pagos_Abrev,
                IntFormaPagoCap: Datos_Pagos_FormaPago,

                //Impuestos
                IntBaseReteFteXTercero: Datos_Impto_ReteFteTercero,
                IntBaseReteIvaXTercero: Datos_Impto_ReteIvaTercero,
                IntBaseReteCreeAIU: Datos_Impto_ReteCreeProducto,
                TblRetRegimen: Lista_Impuestos_Transaccion,

                //Defecto
                StrTerceroDef: Datos_Transaccion_TerceroDef,
                StrTerceroAuxDef: Datos_Transaccion_TerceroAuxDef,
                StrClaseDef: Datos_Transaccion_ClaseDef,
                StrFPAnticiposDef: Datos_Transaccion_FP_Anticipos,
                StrBodegaDef: Datos_Transaccion_BodegaDef,
                StrBodegaDDef: Datos_Transaccion_BodegaAuxDef,
                StrCCostoDef: Datos_Transaccion_CCostoDef,
                StrSubCCostoDef: Datos_Transaccion_SubCCostoDef,
                StrSucursalesDef: Datos_Transaccion_SucursalDef,
                StrTransaccionDef: Datos_Transaccion_TransaccionDef,
                StrFormaDePagoDef: Datos_Transaccion_FPagoDef,
                StrConceptoDocAdicionalDef: Datos_Transaccion_CboCptoDocAdicional,
                StrTipoCarteraDef: Datos_Pagos_StrTipoCarteraDef,

                //Movil
                StrTextoFormatoMovil: Datos_Transaccion_StrTextoFormatoMovil,
                IntPosicionTextoFormatoMovil: Datos_tr_IntPosicionTextoFormatoMovil,

                //Campos Formatos
                StrNombreComercialAdd: Datos_Tercero_StrNombreComercialAdd,
                StrDireccionAdd: Datos_Tercero_StrDireccionAdd,
                StrTelefonoAdd: Datos_Tercero_StrTelefonoAdd,
                StrCorreoAdd: Datos_Transaccion_StrCorreoAdd,
                StrCiudadAdd: Datos_Tercero_StrCiudadAdd,
                StrDetalleAddFE1: Datos_Transaccion_StrDetalleAddFE1,
                StrDetalleAddFE2: Datos_Transaccion_StrDetalleAddFE2,
                StrDetalleAddFE3: Datos_Transaccion_StrDetalleAddFE3,
                StrDetalleAddFE4: Datos_Transaccion_StrDetalleAddFE4,
                StrDetalleAddFE5: Datos_Transaccion_StrDetalleAddFE5,
            });

            SrvTransacciones.Editar(ObjTransacciones).then(function (data) {
                $rootScope.obtenerTransacciones();
                FocoRegistro(data.IntIdTransaccion);

                $("#gridTransacciones").dxDataGrid("instance").refresh();
                $("#gridTransacciones").dxDataGrid("instance").focus();

                TransaccionesIrAConsulta();

                limpiarImpuesto();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtIntIdTransaccion').focus();
            });
        }
    }

    function limpiarImpuesto() {
        NuevoImpuesto = {
            "IntEmpresa": "",
            "IntTransaccion": "",
            "IntTerceroReg": "",
            "IntTerceroResp05": "",
            "IntTerceroResp07": "",
            "IntTerceroResp09": "",
            "IntTerceroGranC": "",
            "IntTerceroAutoR": "",
            "IntIva": 0,
            "IntRetIva": 0,
            "BolRetFuente": 0,
            "BolRetCree": 0,
            "IntRetIvaSubTotal": 0,
            "IntRetIca": 0,
            "IntRestaRetFte": 0,
            "IntRestaRetIva": 0,
            "IntRestaRetIca": 0,
            "IntPersonaReg": 0,
            "IdSeguridad": "1"
        }
    }

    $rootScope.nuevaTransaccion = function () {
        limpiarTransaccion();

        $rootScope.Edicion

        AlmacenImpuestos.clear();
        //NuevoImpuesto.IntEmpresa = 1;
        //NuevoImpuesto.IntTransaccion = "001";
        AlmacenImpuestos.push([{ type: "insert", data: NuevoImpuesto }]);

        CambiarTab("General", $rootScope.Edicion);

        Proceso = "Nuevo";
        $('input[accesskey="IntIdTransaccion"]').attr('id', 'txtIntIdTransaccion');
        setTimeout(function () {
            $('#txtIntIdTransaccion').focus();
        }, 500);

    }

    $rootScope.editarTransaccion = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        function ConsultarTransaccionesRestriccion(idTransaccion, IntTipo, solo_ver) {

            var IntTipo = 2;

            $("#gridTransaccionesRestriccion").dxDataGrid({
                dataSource: DevExpress.data.AspNet.createStore({
                    key: 'IdSeguridad',
                    loadUrl: sessionStorage.getItem("RutaServicios") + 'api/TransaccionesRestriccion/ConsultarNew',
                    insertUrl: sessionStorage.getItem("RutaServicios") + 'api/TransaccionesRestriccion/Insertar?param_filtro1=' + idTransaccion + '&param_filtro2=' + IntTipo,
                    updateUrl: sessionStorage.getItem("RutaServicios") + 'api/TransaccionesRestriccion/ActualizarNew',
                    deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/TransaccionesRestriccion/Eliminar',
                    onBeforeSend: function (method, ajaxOptions) {

                        var filtros = [
                            ['StrTransaccion', '=', idTransaccion],
                            'and',
                            ['IntTipo', '=', IntTipo]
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
                                $("#gridTransaccionesRestriccion").dxDataGrid("instance").refresh();
                            }
                        }
                    })
                },
                onInitNewRow: function (e) {
                    e.data.IntTipo = 2;
                },
                columns: [
                    {
                        caption: 'StrTransaccion',
                        dataField: 'StrTransaccion',
                        visible: false
                    },
                    {
                        dataField: 'IntTipo',
                        dataType: 'number',
                        visible: false
                    },
                    {
                        caption: 'Tipo Tercero',
                        dataField: 'StrValor',
                        lookup: {
                            dataSource: {
                                store: DevExpress.data.AspNet.createStore({
                                    key: "IntIdTipoTercero",
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/TiposTerceros/ConsultarNew?valida_permiso=false',
                                    loadParams: { select: "[ 'IntIdTipoTercero','StrDescripcion']" },
                                    onBeforeSend: function (method, ajaxOptions) {
                                        ajaxOptions.data.sort = '[{"selector":"IntIdTipoTercero","desc":false}]';
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                paginate: true,
                                pageSize: 20
                            },
                            valueExpr: 'IntIdTipoTercero',
                            displayExpr: function (item) {
                                return item.IntIdTipoTercero + ' - ' + item.StrDescripcion;
                            },
                            searchExpr: ['IntIdTipoTercero', 'StrDescripcion']
                        },
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Este campo es requerido',
                            },
                        ],
                    },
                    {
                        caption: 'IntValor',
                        dataField: 'IntValor',
                        visible: false
                    },
                    {
                        caption: 'Accion',
                        dataField: 'IntAccion',
                        lookup: {
                            dataSource: accionestrres,
                            valueExpr: "Codigo",
                            displayExpr: "Descripcion"
                        },
                        validationRules: [{
                            type: 'required',
                            message: 'Este campo es requerido',
                        }],
                    },
                    {
                        caption: 'Mensaje',
                        dataField: 'StrMensaje',
                        validationRules: [{
                            type: 'required',
                            message: 'Este campo es requerido',
                        }],
                    },


                ]
            });
        }

        function ConsultarTransaccionesRestriccion2(idTransaccion, IntTipo, solo_ver) {

            var IntTipo = 4;

            $("#gridTransaccionesRestriccion2").dxDataGrid({
                dataSource: DevExpress.data.AspNet.createStore({
                    key: 'IdSeguridad',
                    loadUrl: sessionStorage.getItem("RutaServicios") + 'api/TransaccionesRestriccion/ConsultarNew',
                    insertUrl: sessionStorage.getItem("RutaServicios") + 'api/TransaccionesRestriccion/Insertar?param_filtro1=' + idTransaccion + '&param_filtro2=' + IntTipo,
                    updateUrl: sessionStorage.getItem("RutaServicios") + 'api/TransaccionesRestriccion/ActualizarNew',
                    deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/TransaccionesRestriccion/Eliminar',
                    onBeforeSend: function (method, ajaxOptions) {

                        var filtros = [
                            ['StrTransaccion', '=', idTransaccion],
                            'and',
                            ['IntTipo', '=', IntTipo]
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
                                $("#gridTransaccionesRestriccion2").dxDataGrid("instance").refresh();
                            }
                        }
                    })
                },
                onInitNewRow: function (e) {
                    e.data.IntTipo = 4;
                },
                columns: [
                    {
                        caption: 'StrTransaccion',
                        dataField: 'StrTransaccion',
                        visible: false
                    },
                    {
                        dataField: 'IntTipo',
                        dataType: 'number',
                        visible: false
                    },
                    {
                        caption: 'Estado',
                        dataField: 'StrValor',
                        lookup: {
                            dataSource: estadostrres,
                            valueExpr: "Codigo",
                            displayExpr: "Descripcion"
                        },
                        validationRules: [{
                            type: 'required',
                            message: 'Este campo es requerido',
                        }],
                    },
                    {
                        caption: 'IntValor',
                        dataField: 'IntValor',
                        visible: false
                    },
                    {
                        caption: 'Accion',
                        dataField: 'IntAccion',
                        lookup: {
                            dataSource: accionestrres,
                            valueExpr: "Codigo",
                            displayExpr: "Descripcion"
                        },
                        validationRules: [{
                            type: 'required',
                            message: 'Este campo es requerido',
                        }],
                    },
                    {
                        caption: 'Mensaje',
                        dataField: 'StrMensaje',
                        validationRules: [{
                            type: 'required',
                            message: 'Este campo es requerido',
                        }],
                    },


                ]
            });
        }

        CodigoTransaccionGlobal = data.IntIdTransaccion;

        Proceso = "Editar";
        $("#TxtTransaccion_Codigo").dxTextBox({ disabled: true });
        setTimeout(function () { $('input[name="controlTxtTransaccion_Descripcion"]').focus(); }, 500);

        //Campo reversa cartera de pestaña Pagos
        try {
            $("#TxtTransaccion_Pagos_ReversaCartera").dxCheckBox({ value: data.IntRevCartera, disabled: solo_ver });
            if (solo_ver) {
                $("#TxtTransaccion_Pagos_Concepto").dxLookup({ disabled: true });
                $("#TxtTransaccion_Pagos_StrTipoCarteraDiferencia").dxLookup({ disabled: true });
            } else {
                if (data.IntRevCartera == 1) {
                    $("#TxtTransaccion_Pagos_Concepto").dxLookup({ disabled: false });
                    $("#TxtTransaccion_Pagos_StrTipoCarteraDiferencia").dxLookup({ disabled: false });
                } else {
                    $("#TxtTransaccion_Pagos_Concepto").dxLookup({ disabled: true });
                    $("#TxtTransaccion_Pagos_StrTipoCarteraDiferencia").dxLookup({ disabled: true });
                }
            }
        } catch (e) {

        }

        //**Pestaña General**//
        try { $("#txtTransaccion_Tipo").dxLookup({ value: Lista_Datos_Tipo_Causacion[SeleccionarItem(Lista_Datos_Tipo_Causacion, data.IntCausacion)].Codigo, disabled: solo_ver }); } catch (e) { }
        $("#TxtTransaccion_PuntoVenta").dxCheckBox({ value: data.IntPuntoVenta, disabled: solo_ver });
        //$("#TxtTransaccion_ValidacionF3").dxSelectBox({ value: Lista_Datos_Validacion_F3[SeleccionarItem(Lista_Datos_Validacion_F3, data.IntPagoF3)].Codigo });
        $("#TxtTransaccion_Cuadre").dxLookup({ value: (data.IntCuadre == 0) ? "0" : data.IntCuadre.toString(), disabled: solo_ver });
        $("#TxtTransaccion_OperacionDoc").dxLookup({ value: (data.IntOperacionDoc == 0) ? "0" : data.IntOperacionDoc.toString(), disabled: solo_ver });
        try { $("#TxtTransaccion_Precio_Unitario").dxLookup({ value: Lista_Datos_Tipo_Precio_Unitario[SeleccionarItem(Lista_Datos_Tipo_Precio_Unitario, data.IntPrecioUnitario)].Codigo, disabled: solo_ver }); } catch (e) { }
        $("#TxtTransaccion_Origen_Precio_Unitario").dxLookup({ value: data.IntOrigenPrecioUnitario, disabled: (solo_ver == true ? true : (data.IntPrecioUnitario == 1 || data.IntPrecioUnitario == 3) ? false : true) });
        $("#TxtTransaccion_Formato_centralizado").dxLookup({ value: (data.IntFormatoFactura == 0) ? "0" : data.IntFormatoFactura, disabled: solo_ver });
        $("#TxtTransaccion_Formato_lista").dxLookup({ value: (data.IntFormatoFactura == 0) ? "0" : data.IntFormatoFactura, disabled: solo_ver });
        $("#TxtTransaccion_Formato").dxNumberBox({ value: data.IntFormatoPlataformaFE, disabled: solo_ver });
        $("#TxtTransaccion_Activa").dxCheckBox({ value: data.IntEstado, disabled: solo_ver });
        //$("#TxtTransaccion_ControlUVT").dxLookup({ value: (data.IntControlUVT == 0) ? "0" : data.IntControlUVT.toString(), disabled: solo_ver });
        $("#TxtTransaccion_TipoDocElectronico").dxLookup({ value: (data.IntTipoDocumentoElectronico == 0) ? "0" : data.IntTipoDocumentoElectronico.toString(), disabled: solo_ver });
        $("#TxtTransaccion_ControlConsecutivo").dxCheckBox({ value: data.IntManConsecutivo, disabled: solo_ver });
        $("#TxtTransaccion_ControlFecha").dxCheckBox({ value: data.IntContFecha, disabled: solo_ver });
        $("#TxtTransaccion_BloqueoFecha").dxCheckBox({ value: data.IntBloqueoFecha, disabled: solo_ver });
        $("#TxtTransaccion_ValidaDocRef").dxCheckBox({ value: data.IntValidaDocRef, disabled: solo_ver });
        $("#TxtTransaccion_ControlCambios").dxCheckBox({ value: data.IntControlCambios, disabled: solo_ver });
        $("#TxtTransaccion_IntControlFechaLote").dxCheckBox({ value: data.IntControlFechaLote, disabled: solo_ver });
        $("#TxtTransaccion_Visible").dxCheckBox({ value: data.IntVisible, disabled: solo_ver });
        $("#TxtTransaccion_ImprimeCantidad").dxCheckBox({ value: data.IntImprimeCant0, disabled: solo_ver });
        $("#TxtTransaccion_EmailAutomatico").dxCheckBox({ value: data.IntEmailAuto, disabled: solo_ver });
        $("#TxtTransaccion_ImpresionLote").dxCheckBox({ value: data.IntImpresionLote, disabled: solo_ver });
        $("#TxtTransaccion_Resumen").dxCheckBox({ value: data.IntResumen, disabled: solo_ver });
        $("#TxtTransaccion_ValidaEstado").dxCheckBox({ value: data.IntValidaEstado, disabled: solo_ver });
        $("#TxtTransaccion_PermitePedidoCero").dxCheckBox({ value: data.IntPermitePedidoCero, disabled: solo_ver });
        $("#TxtTransaccion_NoceroCcosto").dxCheckBox({ value: data.IntNoPermite0, disabled: solo_ver });
        $("#TxtTransaccion_IntControlCreaEncabezadoDoc").dxCheckBox({ value: Valores_Defecto.IntTempxUsuario ? data.IntCreaEncabezadoDoc : false, disabled: Valores_Defecto.IntTempxUsuario ? solo_ver : true });
        $("#Transaccion_IntOpcionImpresion").dxRadioGroup({ value: Valores_Defecto.IntTempxUsuario ? data.IntOpcionImpresion : 0, disabled: solo_ver });

        //**Pestaña Documentos**//
        //Documentos - Encabezado
        $("#TxtTransaccion_Sucursal").dxCheckBox({ value: data.IntManSucursal, disabled: solo_ver });
        $("#TxtTransaccion_CCosto").dxCheckBox({ value: data.IntManCCosto, disabled: solo_ver });
        $("#TxtTransaccion_SubCCosto").dxCheckBox({ value: data.IntManSubCCosto, disabled: solo_ver });
        $("#TxtTransaccion_Clase").dxCheckBox({ value: data.IntManClase, disabled: solo_ver });
        $("#TxtTransaccion_Vendedor").dxCheckBox({ value: data.IntVendedor, disabled: solo_ver });
        $("#TxtTransaccion_VendedorUsuario").dxCheckBox({ value: data.IntVendedorUsuario, disabled: solo_ver });
        $("#TxtTransaccion_Dependencia").dxCheckBox({ value: data.IntVinculado, disabled: solo_ver });
        $("#TxtTransaccion_Imagenes").dxCheckBox({ value: data.IntImagenes, disabled: solo_ver });
        $("#TxtTransaccion_Casos").dxCheckBox({ value: data.IntCasos, disabled: solo_ver });
        $("#TxtTransaccion_AlertaCasos").dxCheckBox({ value: data.IntEditAlertaCasos, disabled: solo_ver });
        $("#TxtTransaccion_Doc_ManejaDocRef").dxCheckBox({ value: data.IntDctoRef, disabled: solo_ver });
        $("#TxtTransaccion_Doc_ManejaMoneda").dxCheckBox({ value: data.IntManMoneda, disabled: solo_ver });
        $("#TxtTransaccion_Doc_Parametro1").dxCheckBox({ value: data.IntParametro1, disabled: solo_ver });
        $("#TxtTransaccion_Doc_Pagos").dxCheckBox({ value: data.IntPagos, disabled: solo_ver });
        $("#TxtTransaccion_Doc_Forma_Pago_Documento").dxCheckBox({ value: data.IntForPagoDIAN, disabled: solo_ver });
        $("#TxtTransaccion_Doc_Cpto_Doc_Adicional").dxCheckBox({ value: data.IntConceptoDocAdicional, disabled: solo_ver });
        $("#TxtTransaccion_Doc_Bodega").dxCheckBox({ value: data.IntBodega, disabled: solo_ver });
        $("#TxtTransaccion_Doc_Bodega_Aux").dxCheckBox({ value: data.IntBodegaDestino, disabled: solo_ver });
        $("#TxtTransaccion_Doc_Inmueble").dxCheckBox({ value: data.IntLocalEnc, disabled: solo_ver });
        $("#TxtTransaccion_Doc_Tipo_Evento").dxCheckBox({ value: data.IntTipoEvento, disabled: solo_ver });
        $("#TxtTransaccion_Doc_Maneja_ref").dxCheckBox({ value: data.IntManReferencia, disabled: solo_ver });

        //Documentos - Detalle
        $("#TxtTransaccion_Detalle_Sucursal").dxCheckBox({ value: data.IntSucursalDet, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_CCosto").dxCheckBox({ value: data.IntCCostoDet, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_SubCCosto").dxCheckBox({ value: data.IntSubCCostoDet, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_Vendedor").dxCheckBox({ value: data.IntVendedorDet, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_Tercero").dxCheckBox({ value: data.IntTerceroDet, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_Dependencia").dxCheckBox({ value: data.IntVinculadoDet, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_Existencias").dxCheckBox({ value: data.IntMuestraExistencias, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_Descripcion1").dxCheckBox({ value: data.IntCargaDescripcion1, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_Talla").dxCheckBox({ value: data.IntTalla, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_Lote").dxCheckBox({ value: data.IntLote, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_LoteVence").dxCheckBox({ value: data.IntLotexVencimiento, disabled: (data.IntLote == 1) ? solo_ver : true });
        $("#TxtTransaccion_Detalle_BaseVisible").dxCheckBox({ value: data.IntBaseImptoDet, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_Ubicacion").dxCheckBox({ value: data.IntManUbicacion, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_Peso").dxCheckBox({ value: data.IntPeso, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_Fecha1").dxCheckBox({ value: data.IntFecha1, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_Fecha2").dxCheckBox({ value: data.IntFecha2, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_Bodega").dxCheckBox({ value: data.IntBodegaDet, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_IntManSerie").dxCheckBox({ value: data.IntManSerie, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_AutoincSerie").dxCheckBox({ value: data.IntIncrementaSerie, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_ManejaDocRef").dxCheckBox({ value: data.IntManDocRefD, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_IntManSerie1").dxCheckBox({ value: data.IntManSerie1, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_IntManSerie2").dxCheckBox({ value: data.IntManSerie2, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_IntManSerie3").dxCheckBox({ value: data.IntManSerie3, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_Color").dxCheckBox({ value: data.IntColor, disabled: solo_ver });
        $("#TxtTransaccion_Doc_Producto_Gratis").dxCheckBox({ value: data.IntGratis, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_ActivoFijo").dxCheckBox({ value: data.IntActivoFijo, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_ImpPlastico").dxCheckBox({ value: data.IntImpPlastico, disabled: solo_ver });
        $("#TxtTransaccion_Detalle_IntCampoProdDet").dxLookup({ value: data.IntCampoProdDet, disabled: solo_ver });

        //Documentos - Tibutarios
        $("#TxtTransaccion_Doc_Tributarios_Iva").dxLookup({ value: (data.IntIva == 0) ? "0" : data.IntIva.toString(), disabled: solo_ver });
        $("#TxtTransaccion_Doc_Tributarios_Factura").dxLookup({ value: (data.IntFactura == 0) ? "0" : data.IntFactura.toString(), disabled: solo_ver });
        $("#TxtTransaccion_Doc_IntIvaIncluido").dxCheckBox({ value: data.IntIvaIncluido, disabled: solo_ver });
        $("#TxtTransaccion_Doc_IntManImpuesto1").dxCheckBox({ value: data.IntManImpuesto1, disabled: solo_ver });
        $("#TxtTransaccion_Doc_IntManImpuesto2").dxCheckBox({ value: data.IntManImpuesto2, disabled: solo_ver });
        $("#TxtTransaccion_Tribu_Actualiza_Iva_Incluido").dxCheckBox({ value: data.IntActualizaIvaIncluido, disabled: solo_ver });
        $("#TxtTransaccion_Tribu_BasesTrip").dxCheckBox({ value: data.IntBasesTerceroReferencia, disabled: solo_ver });
        $("#TxtTransaccion_Tribu_Iva_Monofasico").dxCheckBox({ value: data.IntIvaMonofasico, disabled: solo_ver });

        // Documentos - Otros (Sueltos)
        $("#TxtTransaccion_Doc_Decimales_Detalle").dxNumberBox({ value: data.IntDecimalesDet, disabled: solo_ver });
        $("#TxtTransaccion_Doc_Decimales_Cartera").dxNumberBox({ value: data.IntDecimalesCartera, disabled: solo_ver });
        $("#TxtTransaccion_Doc_Decimales_Totales").dxNumberBox({ value: data.IntDecimalesTotales, disabled: solo_ver });
        $("#TxtTransaccion_Doc_Plazo").dxRadioGroup({ items: $rootScope.Edicion > 1 ? datos_plazo2 : datos_plazo, value: data.IntPlazoDoc, disabled: solo_ver });
        $("#TxtTransaccion_Doc_Margen").dxRadioGroup({ value: datos_operaciones[SeleccionarItem(datos_operaciones, data.IntUtilidad)].Codigo, disabled: solo_ver });
        //$("#TxtTransaccion_Doc_Consecutivo").dxRadioGroup({ value: datos_consecutivo[SeleccionarItem(datos_consecutivo, data.IntActualizaConsecutivo)].Codigo });
        $("#TxtTransaccion_Tribu_FormatoFecha_Corta_Larga").dxCheckBox({ value: data.IntFormatoFecha, disabled: solo_ver });
        $("#TxtTransaccion_Doc_IngresoTicket").dxCheckBox({ value: data.IntIngresoTicket, disabled: solo_ver });
        $("#TxtTransaccion_Doc_BusPosTactil").dxCheckBox({ value: data.IntBusquedaPosTactil, disabled: solo_ver });
        $("#TxtTransaccion_Doc_ActPosVenta").dxCheckBox({ value: data.IntActPosVenta, disabled: solo_ver });
        $("#TxtTransaccion_Doc_ManPresupuesto").dxCheckBox({ value: data.IntManPresupuesto, disabled: solo_ver });
        $("#TxtTransaccion_Doc_VendedorCaja").dxCheckBox({ value: data.IntVendedorPorCaja, disabled: solo_ver });
        $("#TxtTransaccion_Observacion_Tercero").dxCheckBox({ value: data.IntObservacionTercero, disabled: solo_ver });
        $("#TxtTransaccion_Doc_Observaciones").dxTextArea({ value: data.StrObservaciones, disabled: solo_ver });

        //**Pestaña Cartera**//
        //Cartera - Cartera
        $("#TxtTransaccion_Cartera_CuentaCobrar").dxCheckBox({ value: data.IntCxC, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_CuentaPagar").dxCheckBox({ value: data.IntCxP, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_CapturaCartera").dxCheckBox({ value: data.IntCapCartera, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_CapturaCarteraOtroPeriodo").dxCheckBox({ value: data.IntCarteraOtroPeriodo, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_CarteraPredeterm").dxCheckBox({ value: data.IntDefaultCartera, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_IntManCuotas").dxCheckBox({ value: data.IntManCuotas, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_IntIntervaloCuotas").dxLookup({ value: data.IntIntervaloCuotas, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_IntCapPorIntereses").dxLookup({ value: data.IntCapPorIntereses, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_IntManInteres").dxLookup({ value: data.IntManInteres, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_TotalNeto").dxRadioGroup({ value: data.IntSoloNeto, disabled: solo_ver });

        //Cartera - Reglas
        $("#TxtTransaccion_Cartera_CapturaValorT").dxCheckBox({ value: data.IntCapturaTotal, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_TotalManual").dxCheckBox({ value: data.IntTotalesManual, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_MuestraCantidadK").dxCheckBox({ value: data.IntMuestraCantidad, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_Fletes").dxCheckBox({ value: data.IntFletes, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_IvaEnFletes").dxCheckBox({ value: data.IntFleteNoBases, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_FleteXCiudad").dxCheckBox({ value: data.IntFleteXCiudad, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_AsumeCantidad").dxLookup({ value: Lista_Datos_CarteraAsumeCantidad[SeleccionarItem(Lista_Datos_CarteraAsumeCantidad, data.IntCantidadUno)].Codigo, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_CantidadMinima").dxNumberBox({ value: data.IntCantidadMinima, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_ValidaPrecioMinimo").dxCheckBox({ value: data.IntValidaPrecio1, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_ListaPrecioMinimo").dxLookup({ value: data.IntListaPreciosMinimo, disabled: solo_ver, visible: (data.IntValidaPrecio1 == 1 ? true : false) });
        $("#TxtTransaccion_Cartera_ValidacionPrMin").dxLookup({ value: data.IntValidacionPrMin, disabled: solo_ver, visible: (data.IntValidaPrecio1 == 1 ? true : false) });
        $("#TxtTransaccion_Cartera_ValidaPrecioMaximo").dxCheckBox({ value: data.IntValidaPrecioMaximo, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_ListaPrecioMaximo").dxLookup({ value: data.IntListaPreciosMaximo, disabled: solo_ver, visible: (data.IntValidaPrecio1 == 1 ? true : false) });
        $("#TxtTransaccion_Cartera_Importar").dxCheckBox({ value: data.IntImportar, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_CostoImportar").dxCheckBox({ value: data.IntCostoAlImportar, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_ActualizaMoneda").dxCheckBox({ value: data.IntMoneda, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_CargarConF8").dxCheckBox({ value: data.IntCargarF8, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_Ajuste").dxCheckBox({ value: data.IntAjuste, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_AjusteValor").dxLookup({ value: data.IntAjusteValor, disabled: solo_ver });

        //Cartera - Descuentos
        $("#TxtTransaccion_Cartera_Maneja_Descuento").dxLookup({ value: Lista_Datos_Cartera_Maneja_Descuento[SeleccionarItem(Lista_Datos_Cartera_Maneja_Descuento, data.IntDescuento)].Codigo, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_Captura_Porcentaje_Descuento").dxLookup({ value: Lista_Datos_Cartera_Captura_Porcentaje_Descuento[SeleccionarItem(Lista_Datos_Cartera_Captura_Porcentaje_Descuento, data.IntCapPorDescuento)].Codigo, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_Captura_Descuento").dxCheckBox({ value: data.IntCapturaDescuento, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_Descuento_Aplicacion").dxLookup({ value: data.IntDescuentoAplicacion, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_Descuento_Prioridad1").dxLookup({ value: data.IntDescuentoPrioridad1, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_Descuento_Prioridad2").dxLookup({ value: data.IntDescuentoPrioridad2, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_Descuento_Prioridad3").dxLookup({ value: data.IntDescuentoPrioridad3, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_Descuento_ManejaDctoFin").dxCheckBox({ value: data.IntDescuentoFin, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_Descuento_DctoFinProducto").dxCheckBox({ value: data.IntDescuentoFinProd, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_Descuento_PlazoTerceroDctoFin").dxCheckBox({ value: data.IntPlazoDesFinanciero, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_Descuento_ValidaDctoMax").dxCheckBox({ value: data.IntValidaPorDescuento, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_DescuentoMax_Prioridad1").dxLookup({ value: data.IntDescMaxPrioridad1, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_DescuentoMax_Prioridad2").dxLookup({ value: data.IntDescMaxPrioridad2, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_DescuentoMax_Prioridad3").dxLookup({ value: data.IntDescMaxPrioridad3, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_DescuentoMax_Prioridad4").dxLookup({ value: data.IntDescMaxPrioridad4, disabled: solo_ver });

        //Cartera - Control Dias
        $("#TxtTransaccion_Cartera_ControlDias").dxLookup({ value: data.IntControlDiasCartera, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_Dias").dxNumberBox({ value: data.IntDiasBloqueoCartera, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_PorDependencia").dxCheckBox({ value: data.IntDiasXDependencia, disabled: solo_ver });

        //Cartera - Otros (Sueltos)
        $("#TxtTransaccion_Cartera_PermitePago").dxCheckBox({ value: data.IntPermitePago, disabled: solo_ver });
        $("#TxtTransaccion_Cartera_Transaccion").dxLookup({ value: data.IntTipoReciboPago, disabled: solo_ver });

        //Prestaña Inventarios
        try {
            $("#txtTransaccion_TipoMvto").dxLookup({ value: Lista_Datos_Tipo_Mvto[SeleccionarItem(Lista_Datos_Tipo_Mvto, data.IntTipoTransaccion)].Codigo, disabled: solo_ver });

        } catch (e) {

        }
        $("#txtTransaccion_Costeo").dxLookup({ value: data.IntTipoCosteo, disabled: solo_ver });
        try {
            if ($rootScope.Edicion > 1) {
                $("#TxtTransaccion_Control_Existencias").dxRadioGroup({ value: datos_control_existencias_erp[SeleccionarItem(datos_control_existencias_erp, data.IntControlExistencias)].Codigo, disabled: solo_ver });
            } else {
                $("#TxtTransaccion_Control_Existencias").dxRadioGroup({ value: datos_control_existencias[SeleccionarItem(datos_control_existencias, data.IntControlExistencias)].Codigo, disabled: solo_ver });
            }
        } catch (e) {

        }
        $("#TxtTransaccion_PermiteAjuste").dxCheckBox({ value: data.IntPermiteAjuste, disabled: solo_ver });
        $("#TxtTransaccion_Mensaje_Minimo").dxCheckBox({ value: data.IntMensajeMin, disabled: solo_ver });
        $("#TxtTransaccion_Mensaje_Maximo").dxCheckBox({ value: data.IntMensajeMAx, disabled: solo_ver });
        $("#TxtTransaccion_Maneja_Menudeo").dxCheckBox({ value: data.IntManMenudeo, disabled: solo_ver });
        $("#TxtTransaccion_Validad_Cantidad").dxCheckBox({ value: data.IntValidaCantidad, disabled: solo_ver });
        $("#TxtTransaccion_Unidad_Medida").dxCheckBox({ value: data.IntUndMedida, disabled: solo_ver });
        $("#TxtTransaccion_CambiaVr_Unitario").dxCheckBox({ value: data.IntCambiaVrUnitario, disabled: solo_ver });
        $("#TxtTransaccion_Regraba_Doc").dxCheckBox({ value: data.IntRegrabaDoc, disabled: solo_ver });
        $("#TxtTransaccion_Promocion_Cantidad").dxCheckBox({ value: data.IntPromocionxCantidad, disabled: solo_ver });
        $("#TxtTransaccion_Ensamble").dxCheckBox({ value: data.IntManEnsamble, disabled: solo_ver });
        //$("#TxtTransaccion_TransaccionEnsamble").dxLookup({ value: data.IntTrEnsamble, disabled: solo_ver });
        $("#TxtTransaccion_TipoEnsamble").dxNumberBox({ value: data.IntTipoEnsamble, disabled: solo_ver });
        //$("#TxtTransaccion_IncluyeProductoEnsamble").dxCheckBox({ value: data.IntIncluyeProductoEnsamble, disabled: solo_ver });
        $("#TxtTransaccion_IntEnsamblexBodega").dxCheckBox({ value: data.IntEnsamblexBodega, disabled: solo_ver });
        $("#TxtTransaccion_MuestraCosto").dxCheckBox({ value: data.IntMuestraCosto, disabled: solo_ver });
        $("#TxtTransaccion_CapturaCosto").dxCheckBox({ value: data.IntCapturaCosto, disabled: solo_ver });
        $("#TxtTransaccion_IntImpuestosEnCosto").dxCheckBox({ value: data.IntIvaenCosto, disabled: solo_ver });
        $("#TxtTransaccion_IntImpuestosEnCosto1").dxCheckBox({ value: data.IntImpuesto1Costo, disabled: solo_ver });
        $("#TxtTransaccion_IntImpuestosEnCosto2").dxCheckBox({ value: data.IntImpuesto2Costo, disabled: solo_ver });
        $("#txtTransaccion_Inv_CostoAgregado").dxLookup({ value: data.IntCostoAgregado, disabled: solo_ver });
        $("#txtTransaccion_Inv_CostoAValidar").dxLookup({ value: data.IntCostoAValidar, disabled: solo_ver });
        $("#TxtTransaccion_TotalCantidadFactor").dxCheckBox({ value: data.IntTotalCantidadXFactor, disabled: solo_ver });
        $("#TxtTransaccion_ValidaCantidadFactor").dxCheckBox({ value: data.IntValidaCantidadFactor, disabled: solo_ver });
        //$("#TxtTransaccion_ImpuestosCosto").dxCheckBox({ value: data.IntIvaenCosto });
        $("#TxtTransaccion_Valida_Costo").dxRadioGroup({ value: datos_valida_costo[SeleccionarItem(datos_valida_costo, data.IntValidaCosto)].Codigo, disabled: solo_ver });
        $("#txtTransaccion_IntCalculoFactor").dxCheckBox({ value: data.IntCalculoFactor, disabled: solo_ver });
        $("#txtTransaccion_IntManFactor").dxCheckBox({ value: data.IntManFactor, disabled: solo_ver });
        $("#txtTransaccion_IntNoCantidadFactor").dxCheckBox({ value: data.IntNoCantidadFactor, disabled: solo_ver });
        $("#txtTransaccion_StrFactorTexto").dxTextBox({ value: data.StrFactorTexto, disabled: solo_ver });
        $("#txtTransaccion_IntAsignaFactor").dxLookup({ value: data.IntAsignaFactor, disabled: solo_ver });
        $("#txtTransaccion_IntCantidadxFactor").dxCheckBox({ value: data.IntCantidadxFactor, disabled: solo_ver });

        //  Pedidos
        $("#TxtTransaccion_ManejaPedido").dxCheckBox({ value: data.IntPedido, disabled: solo_ver });
        $("#TxtTransaccion_Transaccion").dxLookup({ value: data.IntTransaccionPedido, disabled: (data.IntPedido == 1) ? solo_ver : true });
        $("#TxtTransaccion_Pedido").dxLookup({ value: data.IntTipoPedido, disabled: solo_ver });
        $("#TxtTransaccion_GestionPedidos").dxCheckBox({ value: data.IntGestionPedidos, disabled: solo_ver });
        $("#TxtTransaccion_GeneraDocAux").dxCheckBox({ value: data.IntGenDocumento, disabled: solo_ver });
        $("#TxtTransaccion_BodegaAux").dxCheckBox({ value: data.IntBodegaAux, disabled: solo_ver });
        $("#TxtTransaccion_TerceroAux").dxCheckBox({ value: data.IntDocumentoAuxTerceroAux, disabled: solo_ver });
        $("#TxtTransaccion_DocAuxCartera").dxCheckBox({ value: data.IntGenDocumentoCar, disabled: solo_ver });
        $("#TxtTransaccion_TransaccionPedidos").dxLookup({ value: data.IntTransaccionGenDocumento, disabled: solo_ver });
        $("#TxtTransaccion_StrMonedaDocAux").dxLookup({ value: data.StrMonedaDocAux, disabled: solo_ver });
        $("#TxtTransaccion_Porcentaje").dxNumberBox({ value: data.IntPorcentajeGen, disabled: solo_ver });
        $("#TxtTransaccion_ManejaPuntos").dxLookup({ value: data.IntManejaPuntos, disabled: solo_ver });
        $("#TxtTransaccion_DatVencePuntos").dxDateBox({ value: data.DatVencePuntos, disabled: solo_ver });
        $("#txtTransaccion_IntAccionGestionPedido").dxLookup({ value: data.IntAccionGestionPedido, disabled: solo_ver });

        //Producción
        $("#TxtTransaccion_IntProductoProduccion").dxCheckBox({ value: data.IntProductoProduccion, disabled: solo_ver });
        $("#TxtTransaccion_IntCantidadProduccion").dxRadioGroup({ value: datos_IntCantidadProduccion[SeleccionarItem(datos_IntCantidadProduccion, data.IntCantidadProduccion)].Codigo, disabled: solo_ver });
        $("#TxtTransaccion_IntBtnTerminar").dxCheckBox({ value: data.IntBtnTerminar, disabled: solo_ver });
        $("#txtTransaccion_IntCostoXEtapas").dxLookup({ value: data.IntCostoXEtapas, disabled: solo_ver });
        $("#TxtTransaccion_IntVrUnitarioProduccion").dxRadioGroup({ value: datos_IntVrUnitarioProduccion[SeleccionarItem(datos_IntVrUnitarioProduccion, data.IntVrUnitarioProduccion)].Codigo, disabled: solo_ver });

        //Dian
        $("#TxtTransaccion_Dian_ControlRangos").dxCheckBox({ value: data.IntControlRangos, disabled: solo_ver });
        $("#TxtTransaccion_Dian_ManejaAnexos").dxCheckBox({ value: data.IntManejaAnexos, disabled: solo_ver });
        $("#TxtTransaccion_Dian_EnviaEmailDependencia").dxCheckBox({ value: data.IntEmailDependencia, disabled: solo_ver });
        $("#TxtTransaccion_Dian_Mandatario").dxCheckBox({ value: data.IntMandatario, disabled: solo_ver });
        $("#TxtTransaccion_Dian_AgrupaDetalle").dxCheckBox({ value: data.IntAgrupaDetalle, disabled: solo_ver });

        //--Doc Ref XML
        try {
            $("#TxtTransaccion_Dian_DespatchDocumentReference").dxLookup({ value: (data.InDespatchReference == 0) ? "0" : data.InDespatchReference.toString(), disabled: solo_ver });
        } catch (e) {

        }
        try {
            $("#TxtTransaccion_Dian_ReceiptDocumentReference").dxLookup({ value: (data.IntReceiptDocument == 0) ? "0" : data.IntReceiptDocument.toString(), disabled: solo_ver });
        } catch (e) {

        }
        try {
            $("#TxtTransaccion_Dian_AdditionalDocumentReference").dxLookup({ value: (data.IntAdditionalReference == 0) ? "0" : data.IntAdditionalReference.toString(), disabled: solo_ver });
        } catch (e) {

        }
        try {
            $("#TxtTransaccion_Dian_Fecha_AdditionalDocument").dxLookup({ value: (data.IntFechaAdditionalReference == 0) ? "0" : data.IntFechaAdditionalReference.toString(), disabled: solo_ver });
        } catch (e) {

        }
        $("#txtTransaccion_IntValorPagoPasarela").dxLookup({ value: data.IntValorPagoPasarela, disabled: solo_ver });
        $("#txtTransaccion_IntExtensionDIAN").dxLookup({ value: data.IntExtensionDIAN, disabled: solo_ver });
        $("#txtTransaccion_IntFormaPagoDian").dxLookup({ value: data.IntFormaPagoDian, disabled: solo_ver });
        $("#TxtTransaccion_IntAlertaAnexos").dxCheckBox({ value: data.IntAlertaAnexos, disabled: solo_ver });
        $("#TxtTransaccion_StrCodPrestadorSalud").dxTextBox({ value: data.StrCodPrestadorSalud, disabled: solo_ver });

        //Parametros

        //$("#TxtTransaccion_Parametros_Referencia2").dxCheckBox({ value: data.IntManReferencia2 });
        //$("#TxtTransaccion_Texto2").dxTextBox({ value: data.StrTextoReferencia2 });
        //$("#TxtTransaccion_Parametros_AlfaRef2").dxCheckBox({ value: data.IntAlfaRef2 });
        //$("#TxtTransaccion_Parametros_Referencia3").dxCheckBox({ value: data.IntManReferencia3 });
        //$("#TxtTransaccion_Texto3").dxTextBox({ value: data.StrTextoReferencia3 });
        //$("#TxtTransaccion_Parametros_AlfaRef3").dxCheckBox({ value: data.IntAlfaRef3 });
        //$("#TxtTransaccion_Parametros_ActualizaRef").dxCheckBox({ value: data.IntReferenciaDatosLote });
        $("#TxtTransaccion_Parametros_Fechas").dxCheckBox({ value: data.IntFechas, disabled: solo_ver });
        $("#TxtTransaccion_Fecha1").dxTextBox({ value: data.StrFecha1, disabled: (data.IntFechas == 1) ? solo_ver : true });
        $("#TxtTransaccion_Fecha2").dxTextBox({ value: data.StrFecha2, disabled: (data.IntFechas == 1) ? solo_ver : true });
        $("#TxtTransaccion_Fecha3").dxTextBox({ value: data.StrFecha3, disabled: (data.IntFechas == 1) ? solo_ver : true });
        $("#TxtTransaccion_Fecha4").dxTextBox({ value: data.StrFecha4, disabled: (data.IntFechas == 1) ? solo_ver : true });

        //$("#TxtTransaccion_Texto_Doc").dxSelectBox({ value: data.IntMuestraTexto1 });

        ////Set_TipoTercero(data.StrTipoTerceroRef);
        //$("#TxtTransaccion_AdjuntaFormatoPDF").dxCheckBox({ value: data.IntSmartPdfAdjunto });

        //pagos
        try {
            $("#TxtTransaccion_Pagos_AplicaA").dxRadioGroup({ value: datos_AplicaA[SeleccionarItem(datos_AplicaA, data.IntTipoPago)].Codigo, disabled: solo_ver });
        } catch (e) {

        }

        $("#TxtTransaccion_Pagos_TerceroDetalle").dxCheckBox({ value: data.IntNit, disabled: solo_ver });
        $("#TxtTransaccion_Pagos_Tercero2Detalle").dxCheckBox({ value: data.IntTercero2Detalle, disabled: solo_ver });
        $("#TxtTransaccion_Pagos_Cuenta").dxCheckBox({ value: data.IntCuenta, disabled: solo_ver });
        $("#TxtTransaccion_Pagos_Base").dxCheckBox({ value: data.IntBase, disabled: solo_ver });
        $("#TxtTransaccion_Pagos_Beneficiario").dxCheckBox({ value: data.IntBeneficiario, disabled: solo_ver });
        $("#TxtTransaccion_Pagos_Detalle").dxCheckBox({ value: data.IntDetalle, disabled: solo_ver });
        $("#TxtTransaccion_Pagos_MuestraCxc_CxP").dxCheckBox({ value: data.IntMuestraCxcYCxp, disabled: solo_ver });
        $("#TxtTransaccion_Pagos_Bloqueo_NoTercero").dxCheckBox({ value: data.IntBloqueaPagoNoTercero, disabled: solo_ver });
        $("#TxtTransaccion_Pagos_IntMonedaPago").dxCheckBox({ value: data.IntMonedaPago, disabled: solo_ver });
        $("#TxtTransaccion_Pagos_IntManCartera").dxCheckBox({ value: data.IntManCartera, disabled: solo_ver });
        $("#TxtTransaccion_Pagos_IntEdadxFechaPago").dxCheckBox({ value: data.IntEdadxFechaPago, disabled: solo_ver });
        $("#TxtTransaccion_Pagos_IntParametro1").dxCheckBox({ value: data.IntParametro1, disabled: solo_ver });
        $("#TxtTransaccion_Pagos_IntGestionPagos").dxCheckBox({ value: data.IntGestionPagos, disabled: solo_ver });
        //$("#TxtTransaccion_Pagos_Comision").dxCheckBox({ value: data.IntComision });
        //$("#TxtTransaccion_Pagos_BloqueaPagos").dxCheckBox({ value: data.IntBloqueaPagoNoTercero });
        //$("#TxtTransaccion_Pagos_ManejaMoneda").dxCheckBox({ value: data.IntMonedaPago });
        //$("#TxtTransaccion_Pagos_NoMuestraCartera").dxCheckBox({ value: data.IntManCartera });
        $("#TxtTransaccion_Pagos_Accion").dxRadioGroup({ value: data.IntAccion, disabled: solo_ver });
        $("#TxtTransaccion_Pagos_ReversaCartera").dxCheckBox({ value: data.IntRevCartera, disabled: solo_ver });
        $("#TxtTransaccion_Pagos_Concepto").dxLookup({ value: data.StrConceptoPago });
        $("#TxtTransaccion_Pagos_StrTipoCarteraDiferencia").dxLookup({ value: data.StrTipoCarteraDiferencia });
        $("#TxtTransaccion_Pagos_IntTipoReciboAux").dxLookup({ value: data.IntTipoReciboAux, disabled: solo_ver });
        $("#TxtTransaccion_Pagos_OrigenConcepto").dxLookup({ value: data.IntOrigenConceptoPago.toString(), disabled: solo_ver });
        //Set_TxtTransaccion_Pagos_TCarteraDife(data.StrTipoCarteraDiferencia),
        $("#TxtTransaccion_DocRefF9").dxLookup({ value: Lista_Datos_IntDocRefF9[SeleccionarItem(Lista_Datos_IntDocRefF9, data.IntDocRefF9)].Codigo, disabled: solo_ver });
        //$("#TxtTransaccion_Pagos_Abrev").dxCheckBox({ value: data.StrPagoAbr });
        $("#TxtTransaccion_Pagos_FormaPago").dxCheckBox({ value: data.IntFormaPagoCap, disabled: solo_ver });

        // Pestaña Defecto
        //Defecto
        $("#TxtTransaccion_TerceroDef").dxLookup({ value: (data.StrTerceroDef == 0) ? "0" : data.StrTerceroDef, disabled: solo_ver });
        $("#TxtTransaccion_FP_Anticipos").dxLookup({ value: (data.StrFPAnticiposDef == 0) ? 0 : parseInt(data.StrFPAnticiposDef), disabled: solo_ver });
        $("#TxtTransaccion_BodegaDef").dxLookup({ value: (data.StrBodegaDef == 0) ? "0" : data.StrBodegaDef, disabled: solo_ver });
        $("#TxtTransaccion_ClaseDef").dxLookup({ value: (data.StrClaseDef == 0) ? "0" : data.StrClaseDef, disabled: solo_ver });
        $("#TxtTransaccion_BodegaAuxDef").dxLookup({ value: (data.StrBodegaDDef == 0) ? "0" : data.StrBodegaDDef, disabled: solo_ver });
        $("#TxtTransaccion_SucursalDef").dxLookup({ value: (data.StrSucursalesDef == 0) ? "0" : data.StrSucursalesDef, disabled: solo_ver });
        $("#TxtTransaccion_CCostoDef").dxLookup({ value: (data.StrCCostoDef == 0) ? "0" : data.StrCCostoDef, disabled: solo_ver });
        $("#TxtTransaccion_SubCCostoDef").dxLookup({ value: (data.StrSubCCostoDef == 0) ? "0" : data.StrSubCCostoDef, disabled: solo_ver });
        $("#TxtTransaccion_TransaccionDef").dxLookup({ value: (data.StrTransaccionDef == 0) ? "0" : data.StrTransaccionDef, disabled: solo_ver });
        $("#TxtTransaccion_FPagoDef").dxLookup({ value: (data.StrFormaDePagoDef == null) ? 0 : data.StrFormaDePagoDef, disabled: solo_ver });

        //Parametros
        $("#TxtTransaccion_TerceroRefCia").dxCheckBox({ value: data.IntTerceroRfcia, disabled: solo_ver });
        $("#TxtTransaccion_TextoNombre").dxTextBox({ value: data.StrNombreTerceroRef, disabled: (data.IntTerceroRfcia == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_StrTipoTerceroRef").dxLookup({ value: (data.StrTipoTerceroRef == 0) ? "0" : data.StrTipoTerceroRef, disabled: (data.IntTerceroRfcia == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_StrCampania").dxLookup({ value: (data.StrCampania == 0) ? "0" : data.StrCampania, disabled: solo_ver });

        //Defecto
        $("#TxtTransaccion_TerceroAuxDef").dxLookup({ value: (data.StrTerceroAuxDef == 0) ? "0" : data.StrTerceroAuxDef, disabled: solo_ver });

        //Campos Formatos
        $("#TxtTransaccion_CamposFormatos_StrNombreComercialAdd").dxTextBox({ value: data.StrNombreComercialAdd, disabled: solo_ver });
        $("#TxtTransaccion_CamposFormatos_StrDireccionAdd").dxTextBox({ value: data.StrDireccionAdd, disabled: solo_ver });
        $("#TxtTransaccion_CamposFormatos_StrTelefonoAdd").dxTextBox({ value: data.StrTelefonoAdd, disabled: solo_ver });
        $("#TxtTransaccion_CamposFormatos_StrCorreoAdd").dxTextBox({ value: data.StrCorreoAdd, disabled: solo_ver });
        $("#TxtTransaccion_CamposFormatos_StrCiudadAdd").dxTextBox({ value: data.StrCiudadAdd, disabled: solo_ver });
        $("#TxtTransaccion_CamposFormatos_StrDetalleAddFE1").dxTextArea({ value: data.StrDetalleAddFE1, disabled: solo_ver });
        $("#TxtTransaccion_CamposFormatos_StrDetalleAddFE2").dxTextArea({ value: data.StrDetalleAddFE2, disabled: solo_ver });
        $("#TxtTransaccion_CamposFormatos_StrDetalleAddFE3").dxTextArea({ value: data.StrDetalleAddFE3, disabled: solo_ver });
        $("#TxtTransaccion_CamposFormatos_StrDetalleAddFE4").dxTextArea({ value: data.StrDetalleAddFE4, disabled: solo_ver });
        $("#TxtTransaccion_CamposFormatos_StrDetalleAddFE5").dxTextArea({ value: data.StrDetalleAddFE5, disabled: solo_ver });


        $("#TxtTransaccion_Doc_Formato_Factura").dxNumberBox({ value: data.IntFormatoFactura, disabled: solo_ver });

        $("#TxtTransaccion_Codigo").dxTextBox({ value: data.IntIdTransaccion, disabled: true });
        $("#TxtTransaccion_Descripcion").dxTextBox({ value: data.StrDescripcion, disabled: solo_ver });

        //DIAN
        $("#TxtTransaccion_Dian_OrderReference").dxLookup({ value: (data.IntDocRefDian == 0) ? "0" : data.IntDocRefDian.toString(), disabled: solo_ver });
        $("#TxtTransaccion_Dian_NroResolucion").dxTextBox({ value: data.StrNumResolucion, disabled: solo_ver });
        $("#TxtTransaccion_Dian_Prefijo").dxTextBox({ value: data.StrPrefijo, disabled: solo_ver });
        $("#TxtTransaccion_Dian_FechaInicial").dxDateBox({ value: data.DatFechaIniResol, disabled: solo_ver });
        $("#TxtTransaccion_Dian_FechaFinal").dxDateBox({ value: data.DatFechaResol, disabled: solo_ver });
        $("#TxtTransaccion_Dian_FechaAprobacion").dxDateBox({ value: data.DatFechaAprob, disabled: solo_ver });
        $("#TxtTransaccion_Dian_Desde").dxNumberBox({ value: data.IntDocI, disabled: solo_ver });
        $("#TxtTransaccion_Dian_Hasta").dxNumberBox({ value: data.IntDocF, disabled: solo_ver });
        $("#TxtTransaccion_Dian_ClaveTecnica").dxTextBox({ value: data.StrClaveTecnicaDIAN, disabled: solo_ver });
        $("#TxtTransaccion_Dian_AvisoRango").dxNumberBox({ value: data.IntAvisoRango, disabled: solo_ver });
        $("#TxtTransaccion_Dian_AvisoDias").dxNumberBox({ value: data.IntAvisoRangoDias, disabled: solo_ver });
        $("#TxtTransaccion_Dian_Ambiente").dxLookup({ value: (data.IntEstadoFacturaE == 0) ? "0" : data.IntEstadoFacturaE.toString(), disabled: solo_ver });
        $("#TxtTransaccion_Dian_IdSetDian").dxTextBox({ value: data.StrIdSetDian, disabled: solo_ver });
        $("#TxtTransaccion_Dian_FormatoResolucion").dxTextBox({ value: data.StrResolucion, disabled: solo_ver });

        //PARÁMETROS 
        $("#TxtTransaccion_Parametros_Referencia1").dxCheckBox({ value: data.IntManReferencia1, disabled: solo_ver });
        $("#TxtTransaccion_Texto1").dxTextBox({ value: data.StrTextoReferencia1, disabled: (data.IntManReferencia1 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_AlfaRef1").dxCheckBox({ value: data.IntAlfaRef1, disabled: (data.IntManReferencia1 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_Referencia2").dxCheckBox({ value: data.IntManReferencia2, disabled: solo_ver });
        $("#TxtTransaccion_Texto2").dxTextBox({ value: data.StrTextoReferencia2, disabled: (data.IntManReferencia2 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_AlfaRef2").dxCheckBox({ value: data.IntAlfaRef2, disabled: (data.IntManReferencia2 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_Referencia3").dxCheckBox({ value: data.IntManReferencia3, disabled: solo_ver });
        $("#TxtTransaccion_Texto3").dxTextBox({ value: data.StrTextoReferencia3, disabled: (data.IntManReferencia3 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_AlfaRef3").dxCheckBox({ value: data.IntAlfaRef3, disabled: (data.IntManReferencia3 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_IntReferenciaDatosLote").dxCheckBox({ value: data.IntReferenciaDatosLote, disabled: solo_ver });
        $("#TxtTransaccion_Parametros_IntValParametro1").dxCheckBox({ value: data.IntValParametro1, disabled: solo_ver });
        $("#TxtTransaccion_Parametros_IntValParametro2").dxCheckBox({ value: data.IntValParametro2, disabled: solo_ver });
        $("#TxtTransaccion_Parametros_IntValParametro3").dxCheckBox({ value: data.IntValParametro3, disabled: solo_ver });
        $("#TxtTransaccion_Parametros_IntValParametro4").dxCheckBox({ value: data.IntValParametro4, disabled: solo_ver });
        $("#TxtTransaccion_Parametros_StrValParametro1").dxTextBox({ value: data.StrValParametro1, disabled: (data.IntValParametro1 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_StrValParametro2").dxTextBox({ value: data.StrValParametro2, disabled: (data.IntValParametro2 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_StrValParametro3").dxTextBox({ value: data.StrValParametro3, disabled: (data.IntValParametro3 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_StrValParametro4").dxTextBox({ value: data.StrValParametro4, disabled: (data.IntValParametro4 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_IntAplicaValParametro1").dxLookup({ value: data.IntAplicaValParametro1, disabled: (data.IntValParametro1 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_IntAplicaValParametro2").dxLookup({ value: data.IntAplicaValParametro2, disabled: (data.IntValParametro2 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_IntAplicaValParametro3").dxLookup({ value: data.IntAplicaValParametro3, disabled: (data.IntValParametro3 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_IntAplicaValParametro4").dxLookup({ value: data.IntAplicaValParametro4, disabled: (data.IntValParametro4 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_IntPorValParametro1").dxNumberBox({ value: data.IntPorValParametro1, disabled: (data.IntValParametro1 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_IntPorValParametro2").dxNumberBox({ value: data.IntPorValParametro2, disabled: (data.IntValParametro2 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_IntPorValParametro3").dxNumberBox({ value: data.IntPorValParametro3, disabled: (data.IntValParametro3 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_IntPorValParametro4").dxNumberBox({ value: data.IntPorValParametro4, disabled: (data.IntValParametro4 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_IntPorOrigen1").dxCheckBox({ value: data.IntPorOrigen1, disabled: (data.IntValParametro1 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_IntPorMaximo").dxCheckBox({ value: data.IntPorMaximo, disabled: (data.IntValParametro1 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_IntEditableValor1").dxCheckBox({ value: data.IntEditableValor1, disabled: (data.IntValParametro1 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_IntEditableValor2").dxCheckBox({ value: data.IntEditableValor2, disabled: (data.IntValParametro2 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_IntEditableValor3").dxCheckBox({ value: data.IntEditableValor3, disabled: (data.IntValParametro3 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_IntEditableValor4").dxCheckBox({ value: data.IntEditableValor4, disabled: (data.IntValParametro4 == 1) ? solo_ver : true });
        $("#TxtTransaccion_Parametros_IntSumValaTotal").dxCheckBox({ value: data.IntSumValaTotal, disabled: solo_ver });
        $("#TxtTransaccion_Parametros_IntAfectaCosto").dxCheckBox({ value: data.IntAfectaCosto, disabled: solo_ver });
        $("#txtTransaccion_IntMuestraTexto1").dxLookup({ value: data.IntMuestraTexto1, disabled: solo_ver });
        $("#TxtTransaccion_Parametros_IntDependenciaTerceroAux").dxCheckBox({ value: data.IntDependenciaTerceroAux, disabled: solo_ver });
        $("#TxtTransaccion_Parametros_IntSmartPdfAdjunto").dxCheckBox({ value: data.IntSmartPdfAdjunto, disabled: solo_ver });

        //IMPUESTOS
        $("#TxtTransaccion_Impto_ReteFteTercero").dxCheckBox({ value: data.IntBaseReteFteXTercero, disabled: solo_ver });
        $("#TxtTransaccion_Impto_ReteIvaTercero").dxCheckBox({ value: data.IntBaseReteIvaXTercero, disabled: solo_ver });
        $("#TxtTransaccion_Impto_ReteCreeProducto").dxCheckBox({ value: data.IntBaseReteCreeAIU, disabled: solo_ver });

        //Defecto
        $("#TxtTransaccion_CboCptoDocAdicional").dxLookup({ value: (data.StrConceptoDocAdicionalDef == 0) ? "0" : data.StrConceptoDocAdicionalDef, disabled: solo_ver });
        $("#TxtTransaccion_Pagos_StrTipoCarteraDef").dxLookup({ value: (data.StrTipoCarteraDef == 0) ? "0" : data.StrTipoCarteraDef, disabled: solo_ver });

        //Movil
        $("#TxtTransaccion_Movil_StrTextoFormatoMovil").dxTextArea({ value: data.StrTextoFormatoMovil, disabled: solo_ver });
        $("#TxtTransaccion_IntPosicionTextoFormatoMovil").dxRadioGroup({ value: datos_IntPosicionTextoFormatoMovil[SeleccionarItem(datos_IntPosicionTextoFormatoMovil, data.IntPosicionTextoFormatoMovil)].Codigo, disabled: solo_ver });

        $("#TxtTransaccion_Dian_POS_Tipo_Envio").dxLookup({ value: data.IntOpcionEnvioDianPos, disabled: solo_ver });

        //Deshabilitamos el control de cogido

        SrvRetRegimen.ObtenerPorTransaccion(data.IntIdTransaccion).then(function (data_reg) {

            AlmacenImpuestos.clear();
            if (data_reg != "") {
                CargarGridImpuestos(data_reg, solo_ver);

                var Exite_item_blanco = false;
                //Evalua si ya esta el Item en blanco para no agregarlo mas de una vez
                AlmacenImpuestos.load().done(function (result) {
                    result.forEach(function callback(item) {
                        if (item.IntTerceroReg === "" || item.IntTerceroReg === null) {
                            Exite_item_blanco = true;
                        }
                    });
                    if (!Exite_item_blanco) {
                        NuevoImpuesto.IntEmpresa = data.IntEmpresa;
                        NuevoImpuesto.IntTransaccion = data.IntIdTransaccion;
                        NuevoImpuesto.IdSeguridad = "1";//(new Date(Date.now() - tzoffset)).toISOString().slice(0, -1);
                        AlmacenImpuestos.push([{ type: "insert", data: NuevoImpuesto }]);
                    }
                });

            } else {

                var Exite_item_blanco = false;
                //Evalua si ya esta el Item en blanco para no agregarlo mas de una vez
                AlmacenImpuestos.load().done(function (result) {
                    result.forEach(function callback(item) {
                        if (item.IntTerceroReg === "" || item.IntTerceroReg === null) {
                            Exite_item_blanco = true;
                        }
                    });
                    if (!Exite_item_blanco) {
                        NuevoImpuesto.IntEmpresa = data.IntEmpresa;
                        NuevoImpuesto.IntTransaccion = data.IntIdTransaccion;
                        NuevoImpuesto.IdSeguridad = "1",//(new Date(Date.now() - tzoffset)).toISOString().slice(0, -1);
                            AlmacenImpuestos.push([{ type: "insert", data: NuevoImpuesto }]);
                    }
                });
                var Datos = [];
                Datos.push(NuevoImpuesto);
                CargarGridImpuestos(Datos, solo_ver);
            }
        })



        CambiarTab("General", $rootScope.Edicion);
        ConsultarTransaccionesRestriccion(data.IntIdTransaccion, data.IntTipo, solo_ver);
        $("#gridTransaccionesRestriccion").show();

        ConsultarTransaccionesRestriccion2(data.IntIdTransaccion, data.IntTipo, solo_ver);
        $("#gridTransaccionesRestriccion2").show();
    }

    limpiarTransaccion = function () {
        Datos_Pedidos_VencePuntos = new Date().toDateString();

        //**Pestaña General**//
        try { $("#txtTransaccion_Tipo").dxLookup({ value: "1", disabled: false }); } catch (e) { }
        $("#TxtTransaccion_PuntoVenta").dxCheckBox({ value: 0, disabled: false });
        //$("#TxtTransaccion_ValidacionF3").dxSelectBox({ value: "0" });
        $("#TxtTransaccion_Cuadre").dxLookup({ value: "1", disabled: false });
        $("#TxtTransaccion_OperacionDoc").dxLookup({ value: "1", disabled: false });
        $("#TxtTransaccion_Precio_Unitario").dxLookup({ value: 1, disabled: false });
        $("#TxtTransaccion_Origen_Precio_Unitario").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_Formato_centralizado").dxLookup({ value: "", disabled: false });
        $("#TxtTransaccion_Formato_lista").dxLookup({ value: "", disabled: false });
        $("#TxtTransaccion_Formato").dxNumberBox({ value: null, disabled: false });
        $("#TxtTransaccion_Activa").dxCheckBox({ value: 1, disabled: false });
        //$("#TxtTransaccion_ControlUVT").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_TipoDocElectronico").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_ControlConsecutivo").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_ControlFecha").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_BloqueoFecha").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_ValidaDocRef").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_ControlCambios").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_IntControlFechaLote").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Visible").dxCheckBox({ value: 1, disabled: false });
        $("#TxtTransaccion_ImprimeCantidad").dxCheckBox({ value: 1, disabled: false });
        $("#TxtTransaccion_EmailAutomatico").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_ImpresionLote").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Resumen").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_ValidaEstado").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_PermitePedidoCero").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_NoceroCcosto").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_IntControlCreaEncabezadoDoc").dxCheckBox({ value: 0, disabled: Valores_Defecto.IntTempxUsuario ? false : true });
        $("#Transaccion_IntOpcionImpresion").dxRadioGroup({ value: 0, disabled: false });
        //$("#TxtTransaccion_NoControlPeriodo").dxCheckBox({ value: 0 });

        //**Pestaña Documentos**//
        //Documentos - Encabezado
        $("#TxtTransaccion_Sucursal").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_CCosto").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_SubCCosto").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Clase").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Vendedor").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_VendedorUsuario").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Dependencia").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Imagenes").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Casos").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_AlertaCasos").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_ManejaDocRef").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_ManejaMoneda").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_Parametro1").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_Pagos").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_Forma_Pago_Documento").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_Cpto_Doc_Adicional").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_Bodega").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_Bodega_Aux").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_Inmueble").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_Tipo_Evento").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_Maneja_ref").dxCheckBox({ value: 0, disabled: false });

        //Documentos - Detalle
        $("#TxtTransaccion_Detalle_Sucursal").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_CCosto").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_SubCCosto").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_Vendedor").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_Tercero").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_Dependencia").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_Existencias").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_Descripcion1").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_Talla").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_Lote").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_LoteVence").dxCheckBox({ value: 0, disabled: true });
        $("#TxtTransaccion_Detalle_BaseVisible").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_Ubicacion").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_Peso").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_Fecha1").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_Fecha2").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_Bodega").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_IntManSerie").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_AutoincSerie").dxCheckBox({ value: 1, disabled: false });
        $("#TxtTransaccion_Detalle_ManejaDocRef").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_IntManSerie1").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_IntManSerie2").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_IntManSerie3").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_Color").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_Producto_Gratis").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_ActivoFijo").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_ImpPlastico").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Detalle_IntCampoProdDet").dxLookup({ value: 0, disabled: false });

        //Documentos - Tributarios
        $("#TxtTransaccion_Doc_Tributarios_Iva").dxLookup({ value: "1", disabled: false });
        $("#TxtTransaccion_Doc_Tributarios_Factura").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_Doc_IntIvaIncluido").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_IntManImpuesto1").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_IntManImpuesto2").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Tribu_Actualiza_Iva_Incluido").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Tribu_BasesTrip").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Tribu_Iva_Monofasico").dxCheckBox({ value: 0, disabled: false });

        //Documentos - Otros (Sueltos)
        $("#TxtTransaccion_Doc_Decimales_Detalle").dxNumberBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_Decimales_Cartera").dxNumberBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_Decimales_Totales").dxNumberBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_Plazo").dxRadioGroup({ value: $rootScope.Edicion > 1 ? datos_plazo2[0].Codigo : datos_plazo[0].Codigo, disabled: false });
        $("#TxtTransaccion_Doc_Margen").dxRadioGroup({ value: datos_operaciones[2].Codigo, disabled: false });
        //$("#TxtTransaccion_Doc_Consecutivo").dxRadioGroup({ value: datos_consecutivo[0].Codigo });
        $("#TxtTransaccion_Tribu_FormatoFecha_Corta_Larga").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_IngresoTicket").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_BusPosTactil").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_ActPosVenta").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_ManPresupuesto").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_VendedorCaja").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Observacion_Tercero").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Doc_Observaciones").dxTextArea({ value: "", disabled: false });

        //**Pestaña Cartera**//
        //Cartera - Cartera
        $("#TxtTransaccion_Cartera_CuentaCobrar").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_CuentaPagar").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_CapturaCartera").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_CapturaCarteraOtroPeriodo").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_CarteraPredeterm").dxCheckBox({ value: 1, disabled: false });
        $("#TxtTransaccion_Cartera_IntManCuotas").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_IntIntervaloCuotas").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_IntCapPorIntereses").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_IntManInteres").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_TotalNeto").dxRadioGroup({ value: 0, disabled: false });

        //Cartera - Reglas
        $("#TxtTransaccion_Cartera_CapturaValorT").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_TotalManual").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_MuestraCantidadK").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_Fletes").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_IvaEnFletes").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_FleteXCiudad").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_AsumeCantidad").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_Cartera_CantidadMinima").dxNumberBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_ValidaPrecioMinimo").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_ListaPrecioMinimo").dxLookup({ value: 0, disabled: false, visible: false });
        $("#TxtTransaccion_Cartera_ValidacionPrMin").dxLookup({ value: 0, disabled: false, visible: false });
        $("#TxtTransaccion_Cartera_ValidaPrecioMaximo").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_ListaPrecioMaximo").dxLookup({ value: 0, disabled: false, visible: false });
        $("#TxtTransaccion_Cartera_Importar").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_CostoImportar").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_ActualizaMoneda").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_CargarConF8").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_Ajuste").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_AjusteValor").dxLookup({ value: 0, disabled: false });

        //Cartera - Descuentos
        $("#TxtTransaccion_Cartera_Maneja_Descuento").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_Captura_Porcentaje_Descuento").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_Captura_Descuento").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_Descuento_Aplicacion").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_Descuento_Prioridad1").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_Descuento_Prioridad2").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_Descuento_Prioridad3").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_Descuento_ManejaDctoFin").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_Descuento_DctoFinProducto").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_Descuento_PlazoTerceroDctoFin").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_Descuento_ValidaDctoMax").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_DescuentoMax_Prioridad1").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_DescuentoMax_Prioridad2").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_DescuentoMax_Prioridad3").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_DescuentoMax_Prioridad4").dxLookup({ value: 0, disabled: false });

        //Cartera - Control Dias
        $("#TxtTransaccion_Cartera_ControlDias").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_Dias").dxNumberBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_PorDependencia").dxCheckBox({ value: 0, disabled: false });

        //Cartera - Otros (Sueltos)
        $("#TxtTransaccion_Cartera_PermitePago").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Cartera_Transaccion").dxLookup({ value: "0", disabled: false });

        //Inventarios
        $("#txtTransaccion_TipoMvto").dxLookup({ value: "0", disabled: false });
        $("#txtTransaccion_Costeo").dxLookup({ value: 1, disabled: false });
        $("#TxtTransaccion_Control_Existencias").dxRadioGroup({ value: datos_control_existencias[0].Codigo, disabled: false });
        $("#TxtTransaccion_PermiteAjuste").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Mensaje_Minimo").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Mensaje_Maximo").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Maneja_Menudeo").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Validad_Cantidad").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Unidad_Medida").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_CambiaVr_Unitario").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Regraba_Doc").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Promocion_Cantidad").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Ensamble").dxCheckBox({ value: 0, disabled: false });
        //$("#TxtTransaccion_TransaccionEnsamble").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_TipoEnsamble").dxNumberBox({ value: "0", disabled: false });
        //$("#TxtTransaccion_IncluyeProductoEnsamble").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_IntEnsamblexBodega").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_MuestraCosto").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_CapturaCosto").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_IntImpuestosEnCosto").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_IntImpuestosEnCosto1").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_IntImpuestosEnCosto2").dxCheckBox({ value: 0, disabled: false });
        $("#txtTransaccion_Inv_CostoAgregado").dxLookup({ value: "0", disabled: false });
        $("#txtTransaccion_Inv_CostoAValidar").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_TotalCantidadFactor").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_ValidaCantidadFactor").dxCheckBox({ value: 0, disabled: false });
        //$("#TxtTransaccion_ImpuestosCosto").dxCheckBox({ value: 0 });
        $("#TxtTransaccion_Valida_Costo").dxRadioGroup({ value: datos_valida_costo[0].Codigo, disabled: false });
        $("#txtTransaccion_IntCalculoFactor").dxCheckBox({ value: 0, disabled: false });
        $("#txtTransaccion_IntManFactor").dxCheckBox({ value: 0, disabled: false });
        $("#txtTransaccion_IntNoCantidadFactor").dxCheckBox({ value: 0, disabled: false });
        $("#txtTransaccion_StrFactorTexto").dxTextBox({ value: "Factor", disabled: false });
        $("#txtTransaccion_IntAsignaFactor").dxLookup({ value: 0, disabled: false });
        $("#txtTransaccion_IntCantidadxFactor").dxCheckBox({ value: 0, disabled: false });

        //Pedidos
        $("#TxtTransaccion_ManejaPedido").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Transaccion").dxLookup({ value: "0", disabled: true });
        $("#TxtTransaccion_Pedido").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_GestionPedidos").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_GeneraDocAux").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_BodegaAux").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_TerceroAux").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_DocAuxCartera").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_TransaccionPedidos").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_StrMonedaDocAux").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_Porcentaje").dxNumberBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Pagos_Concepto").dxLookup({ value: "0", disabled: true });
        $("#TxtTransaccion_Pagos_StrTipoCarteraDiferencia").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_ManejaPuntos").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_DatVencePuntos").dxDateBox({ value: Datos_Pedidos_VencePuntos, disabled: true });
        $("#txtTransaccion_IntAccionGestionPedido").dxLookup({ value: "0", disabled: false });
        //Set_TxtTransaccion_Pagos_TCarteraDife("0"),

        //Producción
        $("#TxtTransaccion_IntProductoProduccion").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_IntCantidadProduccion").dxRadioGroup({ value: datos_IntCantidadProduccion[0].Codigo, disabled: false });
        $("#TxtTransaccion_IntBtnTerminar").dxCheckBox({ value: 0, disabled: false });
        $("#txtTransaccion_IntCostoXEtapas").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_IntVrUnitarioProduccion").dxRadioGroup({ value: datos_IntVrUnitarioProduccion[0].Codigo, disabled: false });

        //Dian
        $("#TxtTransaccion_Dian_ControlRangos").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Dian_ManejaAnexos").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Dian_EnviaEmailDependencia").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Dian_Mandatario").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Dian_AgrupaDetalle").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Dian_NroResolucion").dxTextBox({ value: "", disabled: false });
        $("#TxtTransaccion_Dian_Prefijo").dxTextBox({ value: "", disabled: false });
        $("#TxtTransaccion_Dian_FechaInicial").dxDateBox({ value: "", disabled: false });
        $("#TxtTransaccion_Dian_FechaFinal").dxDateBox({ value: "", disabled: false });
        $("#TxtTransaccion_Dian_FechaAprobacion").dxDateBox({ value: "", disabled: false });
        $("#TxtTransaccion_Dian_Desde").dxNumberBox({ value: "0", disabled: false });
        $("#TxtTransaccion_Dian_Hasta").dxNumberBox({ value: "0", disabled: false });
        $("#TxtTransaccion_Dian_ClaveTecnica").dxTextBox({ value: "", disabled: false });
        $("#TxtTransaccion_Dian_AvisoRango").dxNumberBox({ value: "0", disabled: false });
        $("#TxtTransaccion_Dian_AvisoDias").dxNumberBox({ value: "0", disabled: false });
        $("#TxtTransaccion_Dian_Ambiente").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_Dian_OrderReference").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_Dian_IdSetDian").dxTextBox({ value: "", disabled: false });
        $("#TxtTransaccion_Dian_FormatoResolucion").dxTextBox({ value: "", disabled: false });


        //--Doc Ref XML
        $("#TxtTransaccion_Dian_DespatchDocumentReference").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_Dian_ReceiptDocumentReference").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_Dian_AdditionalDocumentReference").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_Dian_Fecha_AdditionalDocument").dxLookup({ value: "0", disabled: false });
        $("#txtTransaccion_IntValorPagoPasarela").dxLookup({ value: "0", disabled: false });
        $("#txtTransaccion_IntExtensionDIAN").dxLookup({ value: "0", disabled: false });
        $("#txtTransaccion_IntFormaPagoDian").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_IntAlertaAnexos").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_StrCodPrestadorSalud").dxTextBox({ value: "", disabled: false });

        //$("#TxtTransaccion_Parametros_Referencia2").dxCheckBox({ value: 0 });
        //$("#TxtTransaccion_Texto2").dxTextBox({ value: "" });
        //$("#TxtTransaccion_Parametros_AlfaRef2").dxCheckBox({ value: 0 });
        //$("#TxtTransaccion_Parametros_Referencia3").dxCheckBox({ value: 0 });
        //$("#TxtTransaccion_Texto3").dxTextBox({ value: "" });
        //$("#TxtTransaccion_Parametros_AlfaRef3").dxCheckBox({ value: 0 });

        //$("#TxtTransaccion_Parametros_ActualizaRef").dxCheckBox({ value: 0 });
        $("#TxtTransaccion_Parametros_Fechas").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Fecha1").dxTextBox({ value: "", disabled: true });
        $("#TxtTransaccion_Fecha2").dxTextBox({ value: "", disabled: true });
        $("#TxtTransaccion_Fecha3").dxTextBox({ value: "", disabled: true });
        $("#TxtTransaccion_Fecha4").dxTextBox({ value: "", disabled: true });
        $("#TxtTransaccion_TerceroRefCia").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_TextoNombre").dxTextBox({ value: "", disabled: true });
        $("#TxtTransaccion_Parametros_StrTipoTerceroRef").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_Parametros_StrCampania").dxLookup({ value: "0", disabled: false });
        //$("#TxtTransaccion_Texto_Doc").dxSelectBox({ value: 0 });
        //$("#TxtTransaccion_AdjuntaFormatoPDF").dxCheckBox({ value: 0 });

        //pagos
        $("#TxtTransaccion_Pagos_AplicaA").dxRadioGroup({ value: 0, disabled: false });
        $("#TxtTransaccion_Pagos_TerceroDetalle").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Pagos_Tercero2Detalle").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Pagos_Cuenta").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Pagos_Base").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Pagos_Beneficiario").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Pagos_Detalle").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Pagos_MuestraCxc_CxP").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Pagos_Bloqueo_NoTercero").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Pagos_IntMonedaPago").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Pagos_IntManCartera").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Pagos_IntEdadxFechaPago").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Pagos_IntParametro1").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Pagos_IntGestionPagos").dxCheckBox({ value: 0, disabled: false });
        //$("#TxtTransaccion_Pagos_Comision").dxCheckBox({ value: 0 });
        //$("#TxtTransaccion_Pagos_BloqueaPagos").dxCheckBox({ value: 0 });
        //$("#TxtTransaccion_Pagos_ManejaMoneda").dxCheckBox({ value: 0 });
        //$("#TxtTransaccion_Pagos_NoMuestraCartera").dxCheckBox({ value: 0 });
        $("#TxtTransaccion_Pagos_Accion").dxRadioGroup({ value: 0, disabled: false });
        $("#TxtTransaccion_Pagos_ReversaCartera").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Pagos_IntTipoReciboAux").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_Pagos_OrigenConcepto").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_DocRefF9").dxLookup({ value: "0", disabled: false });
        //$("#TxtTransaccion_Pagos_Abrev").dxCheckBox({ value: 0 });
        $("#TxtTransaccion_Pagos_FormaPago").dxCheckBox({ value: 0, disabled: false });

        //Defecto
        $("#TxtTransaccion_TerceroDef").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_TerceroAuxDef").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_FP_Anticipos").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_BodegaDef").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_ClaseDef").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_BodegaAuxDef").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_SucursalDef").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_CCostoDef").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_SubCCostoDef").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_TransaccionDef").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_FPagoDef").dxLookup({ value: 0, disabled: false });
        $("#TxtTransaccion_CboCptoDocAdicional").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_Pagos_StrTipoCarteraDef").dxLookup({ value: "0", disabled: false });

        //Movil
        $("#TxtTransaccion_Movil_StrTextoFormatoMovil").dxTextArea({ value: "", disabled: false });
        $("#TxtTransaccion_IntPosicionTextoFormatoMovil").dxRadioGroup({ value: datos_IntPosicionTextoFormatoMovil[0].Codigo, disabled: false });

        //Campos Formatos
        $("#TxtTransaccion_CamposFormatos_StrNombreComercialAdd").dxTextBox({ value: "", disabled: false });
        $("#TxtTransaccion_CamposFormatos_StrDireccionAdd").dxTextBox({ value: "", disabled: false });
        $("#TxtTransaccion_CamposFormatos_StrTelefonoAdd").dxTextBox({ value: "", disabled: false });
        $("#TxtTransaccion_CamposFormatos_StrCorreoAdd").dxTextBox({ value: "", disabled: false });
        $("#TxtTransaccion_CamposFormatos_StrCiudadAdd").dxTextBox({ value: "", disabled: false });
        $("#TxtTransaccion_CamposFormatos_StrDetalleAddFE1").dxTextArea({ value: "", disabled: false });
        $("#TxtTransaccion_CamposFormatos_StrDetalleAddFE2").dxTextArea({ value: "", disabled: false });
        $("#TxtTransaccion_CamposFormatos_StrDetalleAddFE3").dxTextArea({ value: "", disabled: false });
        $("#TxtTransaccion_CamposFormatos_StrDetalleAddFE4").dxTextArea({ value: "", disabled: false });
        $("#TxtTransaccion_CamposFormatos_StrDetalleAddFE5").dxTextArea({ value: "", disabled: false });

        CargarGridImpuestos("", false);

        $("#TxtTransaccion_Codigo").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#TxtTransaccion_Descripcion").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#TxtTransaccion_Doc_Formato_Factura").dxNumberBox({ value: "", disabled: false });

        //Parametros
        $("#TxtTransaccion_Parametros_Referencia1").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Texto1").dxTextBox({ value: "", disabled: true });
        $("#TxtTransaccion_Parametros_AlfaRef1").dxCheckBox({ value: 0, disabled: true });
        $("#TxtTransaccion_Parametros_Referencia2").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Texto2").dxTextBox({ value: "", disabled: true });
        $("#TxtTransaccion_Parametros_AlfaRef2").dxCheckBox({ value: 0, disabled: true });
        $("#TxtTransaccion_Parametros_Referencia3").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Texto3").dxTextBox({ value: "", disabled: true });
        $("#TxtTransaccion_Parametros_AlfaRef3").dxCheckBox({ value: 0, disabled: true });
        $("#TxtTransaccion_Parametros_IntReferenciaDatosLote").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Parametros_IntValParametro1").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Parametros_IntValParametro2").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Parametros_IntValParametro3").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Parametros_IntValParametro4").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Parametros_StrValParametro1").dxTextBox({ value: "", disabled: true });
        $("#TxtTransaccion_Parametros_StrValParametro2").dxTextBox({ value: "", disabled: true });
        $("#TxtTransaccion_Parametros_StrValParametro3").dxTextBox({ value: "", disabled: true });
        $("#TxtTransaccion_Parametros_StrValParametro4").dxTextBox({ value: "", disabled: true });
        $("#TxtTransaccion_Parametros_IntAplicaValParametro1").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_Parametros_IntAplicaValParametro2").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_Parametros_IntAplicaValParametro3").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_Parametros_IntAplicaValParametro4").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_Parametros_IntPorValParametro1").dxNumberBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Parametros_IntPorValParametro2").dxNumberBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Parametros_IntPorValParametro3").dxNumberBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Parametros_IntPorValParametro4").dxNumberBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Parametros_IntPorOrigen1").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Parametros_IntPorMaximo").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Parametros_IntEditableValor1").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Parametros_IntEditableValor2").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Parametros_IntEditableValor3").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Parametros_IntEditableValor4").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Parametros_IntSumValaTotal").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Parametros_IntAfectaCosto").dxCheckBox({ value: 0, disabled: false });
        $("#txtTransaccion_IntMuestraTexto1").dxLookup({ value: "0", disabled: false });
        $("#TxtTransaccion_Parametros_IntDependenciaTerceroAux").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Parametros_IntSmartPdfAdjunto").dxCheckBox({ value: 0, disabled: false });


        //IMPUESTOS
        $("#TxtTransaccion_Impto_ReteFteTercero").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Impto_ReteIvaTercero").dxCheckBox({ value: 0, disabled: false });
        $("#TxtTransaccion_Impto_ReteCreeProducto").dxCheckBox({ value: 0, disabled: false });


        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="TxtTransaccion_Codigo"]').focus();
        }, 100);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoTransaccionGlobal != undefined && CodigoTransaccionGlobal != "") {
                AlmacenTransacciones.byKey(CodigoTransaccionGlobal)
                    .done(function (data) {
                        TransaccionesIrAGestion();
                        $rootScope.editarTransaccion(data);
                    })
                    .fail(function (error) {
                        console.log(error);
                    });
            }
        }
    });

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridTransacciones").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    function ConsultarDatosDian() {

        var cod_empresa = 1;
        var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

        if (datos_usuario != undefined)
            cod_empresa = datos_usuario[0].IntEmpresaAd;

        var ObjTransacciones = ({
            //General
            IntEmpresa: cod_empresa,
            IntIdTransaccion: Datos_Codigo,
            IntTipoDocumentoElectronico: Datos_Transaccion_TipoDocElectronico,

            //Dian
            StrNumResolucion: Datos_Dian_NroResolucion,
            StrPrefijo: Datos_Dian_Prefijo,
            DatFechaIniResol: Datos_Dian_FechaInicial,
            DatFechaResol: Datos_Dian_FechaFinal,
            DatFechaAprob: Datos_Dian_FechaAprobacion,
            IntDocI: Datos_Dian_Desde,
            IntDocF: Datos_Dian_Hasta,
            StrClaveTecnicaDIAN: Datos_Dian_ClaveTecnica,
            IntAvisoRango: Datos_Dian_AvisoRango,
            IntAvisoRangoDias: Datos_Dian_AvisoDias,
            IntEstadoFacturaE: Datos_Dian_Ambiente,
            StrIdSetDian: Datos_Dian_IdSetDia,
            StrResolucion: Datos_Dian_FormatoResolucion,
            //Defecto
            StrConceptoDocAdicionalDef: Datos_Transaccion_CboCptoDocAdicional,
        });

        SrvFEResolucion.Consultar(ObjTransacciones).then(function (data) {

            if (data != null) {
                $("#TxtTransaccion_Dian_Prefijo").dxTextBox({ value: data.Prefijo });
                $("#TxtTransaccion_Dian_FechaInicial").dxDateBox({ value: data.FechaVigenciaInicial });
                $("#TxtTransaccion_Dian_FechaFinal").dxDateBox({ value: data.FechaVigenciaFinal });
                $("#TxtTransaccion_Dian_FechaAprobacion").dxDateBox({ value: data.FechaResolucion });
                $("#TxtTransaccion_Dian_Desde").dxNumberBox({ value: data.RangoInicial });
                $("#TxtTransaccion_Dian_Hasta").dxNumberBox({ value: data.RangoFinal });
                $("#TxtTransaccion_Dian_ClaveTecnica").dxTextBox({ value: data.ClaveTecnica });
            }

        }, function (response) {
            //$('#txtIntIdTransaccion').focus();
        });
    }

    function CargarGridImpuestos(data, solo_ver) {

        if (data == undefined || data == "") {
            transaccion_impuestos = impuestos_en_blanco;
        } else {
            transaccion_impuestos = data;
        }

        AlmacenImpuestos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: transaccion_impuestos
        });

        var consecutivo_impuestos = 0;

        var Lista_de_Regimen = [];
        SrvRegimenTrib.Obtener().then(function (data) {
            Lista_de_Regimen = data;
            $("#gridTransaccionesImpuestos").dxDataGrid({
                dataSource: {
                    store: AlmacenImpuestos,
                    reshapeOnPush: true
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                scrolling: {
                    mode: "virtual"
                },
                onContentReady: function (e) {
                    $("input[type=text]").focus(function () {
                        this.select();
                    });
                    //Texto seleccionado al tener Foco
                    $("input[type=number]").focus(function () {
                        this.select();
                    });
                    $('#gridTransaccionesImpuestos tr td').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            var dato = data.target;
                            var control = dato.querySelector('.dx-texteditor-input');
                            if (control != null) {
                                //setTimeout(function () {
                                $('#' + control.id).focus();
                                //}, 500);
                            } else {
                                control = dato.querySelector('input');
                                if (control != null) {
                                    //setTimeout(function () {
                                    $("input[name=" + control.name + "]").parent().focus()
                                    //}, 500);
                                }
                            }
                        }
                    });
                },
                allowColumnResizing: true,
                columns: [
                    //Botón Eliminar
                    {
                        caption: "",
                        width: "auto",
                        cellTemplate: function (container, options) {
                            $("<div style='text-align: center'>")
                                .append(
                                    $('<a style="scale: 1.2; display: inline-block; visibility:' + (solo_ver ? "hidden" : "visibility") + ';" title="Eliminar Producto" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
                                        onClick: function () {
                                            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.Eliminar_Impuesto_Transaccion, options.data.IdSeguridad);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                                )
                                .append($(""))
                                .appendTo(container);
                        }
                    },
                    //Regimen
                    {
                        caption: "Regimen",
                        dataField: "IntTerceroReg",
                        width: "24%",
                        allowFiltering: false,
                        allowSorting: false,
                        cellTemplate: function (container, options) {
                            //Impuestos_Indice++;
                            consecutivo_impuestos = (options.row.rowIndex + 1);
                            var Regimen = "";
                            if (options.data.IntTerceroReg === "" || options.data.IntTerceroReg === null) {
                                Regimen = "";
                            } else {
                                try {
                                    Regimen = Lista_de_Regimen[SeleccionarItem(Lista_de_Regimen, options.data.IntTerceroReg)].Codigo;
                                } catch (e) {
                                }
                            }

                            $('<div id="txtDocumento_Impuestos_regimen_' + consecutivo_impuestos + '"></div>').dxSelectBox({
                                dataSource: Lista_de_Regimen,
                                disabled: solo_ver,
                                value: Regimen,
                                name: "txtDocumento_Impuestos_regimen_" + consecutivo_impuestos,
                                displayExpr: "Descripcion",
                                valueExpr: "Codigo",
                                inputAttr: {
                                    accessKey: "txtDocumento_Impuestos_regimen_" + consecutivo_impuestos,
                                    id: "txtDocumento_Impuestos_regimen_cursor_" + consecutivo_impuestos,
                                },
                                //tabIndex: Impuestos_Indice,
                                onValueChanged: function (data) {
                                    //console.log(data);								
                                    options.data.IntTerceroReg = data.value;
                                    Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
                                    var Id = options.data.IdSeguridad.toString().length;
                                    if (Id < 5) {

                                        var Cantidad_Registros = 0;
                                        AlmacenImpuestos.load().done(function (result) {

                                            if (consecutivo_impuestos == result.length) {
                                                var OtroImpuesto = {
                                                    "IntEmpresa": "",
                                                    "IntTransaccion": "",
                                                    "IntTerceroReg": "",
                                                    "IntTerceroResp05": "",
                                                    "IntTerceroResp07": "",
                                                    "IntTerceroResp09": "",
                                                    "IntTerceroGranC": "",
                                                    "IntTerceroAutoR": "",
                                                    "IntIva": 0,
                                                    "IntRetIva": 0,
                                                    "BolRetFuente": 0,
                                                    "BolRetCree": 0,
                                                    "IntRetIvaSubTotal": 0,
                                                    "IntRetIca": 0,
                                                    "IntRestaRetFte": 0,
                                                    "IntRestaRetIva": 0,
                                                    "IntRestaRetIca": 0,
                                                    "IntPersonaReg": 0,
                                                    "IdSeguridad": Math.floor(Math.random() * 1000)
                                                }
                                                AlmacenImpuestos.push([{ type: "insert", data: OtroImpuesto }]);
                                            }
                                        });
                                    }
                                },
                            }).appendTo(container);

                        }
                    },
                    //Resp07
                    {
                        caption: "Resp07",
                        dataField: "IntTerceroResp07",
                        width: "6%",
                        allowFiltering: false,
                        allowSorting: false,
                        cellTemplate: function (container, options) {
                            //Impuestos_Indice++;

                            $('<div id="txtDocumento_Impuestos_Resp07_' + consecutivo_impuestos + '"></div>').dxCheckBox({
                                value: options.data.IntTerceroResp07,
                                disabled: solo_ver,
                                name: "txtDocumento_Impuestos_Resp07_" + consecutivo_impuestos,
                                inputAttr: {
                                    accessKey: "txtDocumento_Impuestos_Resp07_" + consecutivo_impuestos,
                                    id: "txtDocumento_Impuestos_Resp07_cursor_" + consecutivo_impuestos,
                                },
                                //tabIndex: Impuestos_Indice,
                                onValueChanged: function (data) {
                                    options.data.IntTerceroResp07 = data.value;
                                    Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
                                },
                            }).appendTo(container);
                        }
                    },
                    //Resp09
                    {
                        caption: "Resp09",
                        dataField: "IntTerceroResp09",
                        width: "6%",
                        allowFiltering: false,
                        allowSorting: false,
                        cellTemplate: function (container, options) {
                            //Impuestos_Indice++;

                            $('<div id="txtDocumento_Impuestos_Resp09_' + consecutivo_impuestos + '"></div>').dxCheckBox({
                                value: options.data.IntTerceroResp09,
                                disabled: solo_ver,
                                name: "txtDocumento_Impuestos_Resp09_" + consecutivo_impuestos,
                                inputAttr: {
                                    accessKey: "txtDocumento_Impuestos_Resp09_" + consecutivo_impuestos,
                                    id: "txtDocumento_Impuestos_Resp09_cursor_" + consecutivo_impuestos,
                                },
                                //tabIndex: Impuestos_Indice,
                                onValueChanged: function (data) {
                                    options.data.IntTerceroResp09 = data.value;
                                    Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
                                },
                            }).appendTo(container);
                        }
                    },
                    //GC
                    {
                        caption: "GC",
                        dataField: "IntTerceroGranC",
                        width: "6%",
                        allowFiltering: false,
                        allowSorting: false,
                        cellTemplate: function (container, options) {
                            //Impuestos_Indice++;

                            $('<div id="txtDocumento_Impuestos_TerceroGranC_' + consecutivo_impuestos + '"></div>').dxCheckBox({
                                value: options.data.IntTerceroGranC,
                                disabled: solo_ver,
                                name: "txtDocumento_Impuestos_TerceroGranC_" + consecutivo_impuestos,
                                inputAttr: {
                                    accessKey: "txtDocumento_Impuestos_TerceroGranC_" + consecutivo_impuestos,
                                    id: "txtDocumento_Impuestos_TerceroGranC_cursor_" + consecutivo_impuestos,
                                },
                                //tabIndex: Impuestos_Indice,
                                onValueChanged: function (data) {
                                    options.data.IntTerceroGranC = data.value;
                                    Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
                                },
                            }).appendTo(container);
                        }
                    },
                    //AR
                    {
                        caption: "AR",
                        dataField: "IntTerceroAutoR",
                        width: "6%",
                        allowFiltering: false,
                        allowSorting: false,
                        cellTemplate: function (container, options) {
                            //Impuestos_Indice++;

                            $('<div id="txtDocumento_Impuestos_TerceroAutoR_' + consecutivo_impuestos + '"></div>').dxCheckBox({
                                value: options.data.IntTerceroAutoR,
                                disabled: solo_ver,
                                name: "txtDocumento_Impuestos_TerceroAutoR_" + consecutivo_impuestos,
                                inputAttr: {
                                    accessKey: "txtDocumento_Impuestos_TerceroAutoR_" + consecutivo_impuestos,
                                    id: "txtDocumento_Impuestos_TerceroAutoR_cursor_" + consecutivo_impuestos,
                                },
                                //tabIndex: Impuestos_Indice,
                                onValueChanged: function (data) {
                                    options.data.IntTerceroAutoR = data.value;
                                    Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
                                },
                            }).appendTo(container);
                        }
                    },
                    //IVA
                    {
                        caption: "IVA",
                        dataField: "IntIva",
                        width: "6%",
                        allowFiltering: false,
                        allowSorting: false,
                        cellTemplate: function (container, options) {
                            //Impuestos_Indice++;

                            $('<div id="txtDocumento_Impuestos_Iva_' + consecutivo_impuestos + '"></div>').dxCheckBox({
                                value: options.data.IntIva,
                                disabled: solo_ver,
                                name: "txtDocumento_Impuestos_Iva_" + consecutivo_impuestos,
                                inputAttr: {
                                    accessKey: "txtDocumento_Impuestos_Iva_" + consecutivo_impuestos,
                                    id: "txtDocumento_Impuestos_Iva_cursor_" + consecutivo_impuestos,
                                },
                                //tabIndex: Impuestos_Indice,
                                onValueChanged: function (data) {
                                    options.data.IntIva = data.value;
                                    Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
                                },
                            }).appendTo(container);
                        }
                    },
                    //Ret Iva
                    {
                        caption: "Ret Iva",
                        dataField: "IntRetIva",
                        width: "7%",
                        allowFiltering: false,
                        allowSorting: false,
                        cellTemplate: function (container, options) {
                            //Impuestos_Indice++;
                            $('<div id="txtDocumento_Impuestos_RetIva_' + consecutivo_impuestos + '"></div>').dxNumberBox({
                                value: options.data.IntRetIva,
                                disabled: solo_ver,
                                min: 0,
                                max: 1,
                                step: 0.01,
                                format: {
                                    type: "percent",
                                    precision: ptro_gen_porcentaje_decimales,
                                },
                                name: "txtDocumento_Impuestos_RetIva_" + consecutivo_impuestos,
                                inputAttr: {
                                    accessKey: "txtDocumento_Impuestos_RetIva_" + consecutivo_impuestos,
                                    id: "txtDocumento_Impuestos_RetIva_cursor_" + consecutivo_impuestos,
                                },
                                //tabIndex: Impuestos_Indice,
                                onValueChanged: function (data) {
                                    options.data.IntRetIva = data.value;
                                    Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
                                },
                            }).appendTo(container);
                        }
                    },
                    //Ret Fte
                    {
                        caption: "Ret Fte",
                        dataField: "BolRetFuente",
                        width: "6%",
                        allowFiltering: false,
                        allowSorting: false,
                        cellTemplate: function (container, options) {
                            //Impuestos_Indice++;

                            $('<div id="txtDocumento_Impuestos_RetFuente_' + consecutivo_impuestos + '"></div>').dxCheckBox({
                                value: options.data.BolRetFuente,
                                disabled: solo_ver,
                                name: "txtDocumento_Impuestos_RetFuente_" + consecutivo_impuestos,
                                inputAttr: {
                                    accessKey: "txtDocumento_Impuestos_RetFuente_" + consecutivo_impuestos,
                                    id: "txtDocumento_Impuestos_RetFuente_cursor_" + consecutivo_impuestos,
                                },
                                //tabIndex: Impuestos_Indice,
                                onValueChanged: function (data) {
                                    options.data.BolRetFuente = data.value;
                                    Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
                                },
                            }).appendTo(container);
                        }
                    },
                    //Ret Ica
                    {
                        caption: "Ret Ica",
                        dataField: "IntRetIca",
                        width: "6%",
                        allowFiltering: false,
                        allowSorting: false,
                        cellTemplate: function (container, options) {
                            //Impuestos_Indice++;

                            $('<div id="txtDocumento_Impuestos_RetIca_' + consecutivo_impuestos + '"></div>').dxCheckBox({
                                value: options.data.IntRetIca,
                                disabled: solo_ver,
                                name: "txtDocumento_Impuestos_RetIca_" + consecutivo_impuestos,
                                inputAttr: {
                                    accessKey: "txtDocumento_Impuestos_RetIca_" + consecutivo_impuestos,
                                    id: "txtDocumento_Impuestos_RetIca_cursor_" + consecutivo_impuestos,
                                },
                                //tabIndex: Impuestos_Indice,
                                onValueChanged: function (data) {
                                    options.data.IntRetIca = data.value;
                                    Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
                                },
                            }).appendTo(container);
                        }
                    },
                    //R IVA S
                    {
                        caption: "R IVA S",
                        dataField: "IntRetIvaSubTotal",
                        width: "7%",
                        allowFiltering: false,
                        allowSorting: false,
                        cellTemplate: function (container, options) {
                            //Impuestos_Indice++;
                            $('<div id="txtDocumento_Impuestos_RetIvaSubTotal_' + consecutivo_impuestos + '"></div>').dxNumberBox({
                                value: options.data.IntRetIvaSubTotal,
                                disabled: solo_ver,
                                min: 0,
                                max: 1,
                                step: 0.01,
                                format: {
                                    type: "percent",
                                    precision: ptro_gen_porcentaje_decimales,
                                },
                                name: "txtDocumento_Impuestos_RetIvaSubTotal_" + consecutivo_impuestos,
                                inputAttr: {
                                    accessKey: "txtDocumento_Impuestos_RetIvaSubTotal_" + consecutivo_impuestos,
                                    id: "txtDocumento_Impuestos_RetIvaSubTotal_cursor_" + consecutivo_impuestos,
                                },
                                //tabIndex: Impuestos_Indice,
                                onValueChanged: function (data) {
                                    options.data.IntRetIvaSubTotal = data.value;
                                    Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
                                },
                            }).appendTo(container);
                        }
                    },
                    //RR Fte
                    {
                        caption: "RR Fte",
                        dataField: "IntRestaRetFte",
                        width: "6%",
                        allowFiltering: false,
                        allowSorting: false,
                        cellTemplate: function (container, options) {
                            //Impuestos_Indice++;

                            $('<div id="txtDocumento_Impuestos_RestaRetFte_' + consecutivo_impuestos + '"></div>').dxCheckBox({
                                value: options.data.IntRestaRetFte,
                                disabled: solo_ver,
                                name: "txtDocumento_Impuestos_RestaRetFte_" + consecutivo_impuestos,
                                inputAttr: {
                                    accessKey: "txtDocumento_Impuestos_RestaRetFte_" + consecutivo_impuestos,
                                    id: "txtDocumento_Impuestos_RestaRetFte_cursor_" + consecutivo_impuestos,
                                },
                                //tabIndex: Impuestos_Indice,
                                onValueChanged: function (data) {
                                    options.data.IntRestaRetFte = data.value;
                                    Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
                                },
                            }).appendTo(container);
                        }
                    },
                    //RR IVA
                    {
                        caption: "RR IVA",
                        dataField: "IntRestaRetIva",
                        width: "6%",
                        allowFiltering: false,
                        allowSorting: false,
                        cellTemplate: function (container, options) {
                            //Impuestos_Indice++;

                            $('<div id="txtDocumento_Impuestos_IntRestaRetIva_' + consecutivo_impuestos + '"></div>').dxCheckBox({
                                value: options.data.IntRestaRetIva,
                                disabled: solo_ver,
                                name: "txtDocumento_Impuestos_IntRestaRetIva_" + consecutivo_impuestos,
                                inputAttr: {
                                    accessKey: "txtDocumento_Impuestos_IntRestaRetIva_" + consecutivo_impuestos,
                                    id: "txtDocumento_Impuestos_IntRestaRetIva_cursor_" + consecutivo_impuestos,
                                },
                                //tabIndex: Impuestos_Indice,
                                onValueChanged: function (data) {
                                    options.data.IntRestaRetIva = data.value;
                                    Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
                                },
                            }).appendTo(container);
                        }
                    },
                    //RR Ica
                    {
                        caption: "RR Ica",
                        dataField: "IntRestaRetIca",
                        width: "6%",
                        allowFiltering: false,
                        allowSorting: false,
                        cellTemplate: function (container, options) {
                            //Impuestos_Indice++;

                            $('<div id="txtDocumento_Impuestos_IntRestaRetIca_' + consecutivo_impuestos + '"></div>').dxCheckBox({
                                value: options.data.IntRestaRetIca,
                                disabled: solo_ver,
                                name: "txtDocumento_Impuestos_IntRestaRetIca_" + consecutivo_impuestos,
                                inputAttr: {
                                    accessKey: "txtDocumento_Impuestos_IntRestaRetIca_" + consecutivo_impuestos,
                                    id: "txtDocumento_Impuestos_IntRestaRetIca_cursor_" + consecutivo_impuestos,
                                },
                                //tabIndex: Impuestos_Indice,
                                onValueChanged: function (data) {
                                    options.data.IntRestaRetIca = data.value;
                                    Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
                                },
                            }).appendTo(container);
                        }
                    },
                    //Botón Guardar
                    //{
                    //	width: "8%",
                    //	cellTemplate: function (container, options) {
                    //		//Documento_Indice++;
                    //		$("<div id='txtImpuesto_Item_Boton_" + consecutivo_impuestos + "' style='display:none;'></div>").dxButton({
                    //			icon: "check",
                    //			type: "success",
                    //			name: "txtImpuesto_Item_Boton" + consecutivo_impuestos,
                    //			id: "txtImpuesto_Item_Boton" + consecutivo_impuestos,
                    //			inputAttr: {
                    //				id: "txtImpuesto_Item_Boton" + consecutivo_impuestos,
                    //				style: "width: 100%; text-align:center;",
                    //			},
                    //			accessKey: "No",
                    //			onClick: function (e) {
                    //				//var result = e.validationGroup.validate();
                    //				//if (result.isValid) {
                    //				//	if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                    //				//		//Añadir item a array de impuestos.
                    //				//		$("#txtImpuesto_Item_Boton_" + (options.row.rowIndex + 1)).hide();
                    //				//	} else {
                    //				//		//Actualizar item en array de impuestos.
                    //				//	}
                    //				//}
                    //			},
                    //			//onContentReady: function (e) {

                    //			//	setTimeout(function () {
                    //			//		$("#txtImpuesto_Item_Boton_" + (options.row.rowIndex + 1)).hide();
                    //			//	}
                    //			//	, 200);

                    //			//}
                    //		}).appendTo(container);
                    //	},
                    //}
                ]
            });

        });
    }

    $rootScope.Eliminar_Impuesto_Transaccion = function (IdSeguridad) {

        AlmacenImpuestos.push([{
            type: "remove",
            key: IdSeguridad
        }]);
    }

    //Tecla Enter Tipo Doc Electrónico
    $scope.TeclaEnterTransacciones_TipoDocElectronicoCtrl = function (data) {


        SrvRegistro.Obtener().then(function (data) {

            let registro = data.Datos[0];

            ClienteTramitado = registro.IntClienteTramitado;

            if (Datos_Transaccion_TipoDocElectronico != 0) {
                $("#PnlFormatos").hide();
                $("#TxtTransaccion_Formato_lista").dxLookup({ visible: false });
                if (ClienteTramitado == true) {
                    $("#PnlFormatosTXT").show();
                    $("#TxtTransaccion_Formato_centralizado").dxLookup({ visible: true });
                    $("#PnlIntFormatoPlataformaFE").hide();
                    $("#TxtTransaccion_Formato").dxNumberBox({ visible: false });
                } else {
                    $("#PnlFormatosTXT").hide();
                    $("#TxtTransaccion_Formato_centralizado").dxLookup({ visible: false });
                    $("#PnlIntFormatoPlataformaFE").show();
                    $("#TxtTransaccion_Formato").dxNumberBox({ visible: true });
                }
            } else {
                $("#PnlFormatos").show();
                $("#TxtTransaccion_Formato_lista").dxLookup({ visible: true });
                $("#PnlFormatosTXT").hide();
                $("#TxtTransaccion_Formato_centralizado").dxLookup({ visible: false });
                $("#PnlIntFormatoPlataformaFE").hide();
                $("#TxtTransaccion_Formato").dxNumberBox({ visible: false });
            }
        });
    }
});

//Tecla Enter TipoDocElectronico
function TeclaEnterTransacciones_TipoDocElectronico() {
    //console.log("Prueba Tecla Enter TipoDoc Electronico");
    angular.element('#TransaccionesGestionController').scope().TeclaEnterTransacciones_TipoDocElectronicoCtrl(Datos_Transaccion_TipoDocElectronico);
}

//Tecla Enter Documento Adicional
function TeclaEnterTransaccionDocAdicional() {
    //console.log("Prueba Tecla Enter Documento Adicional");
    angular.element('#TransaccionesGestionController').scope().TeclaEnterTransaccionDocAdicionalCtrl();
}

var datos_operaciones = [
    { Codigo: 1, Descripcion: 'Suma', },
    { Codigo: -1, Descripcion: 'Resta', },
    { Codigo: 0, Descripcion: 'Ninguna', },
];

var datos_plazo2 = [
    { Codigo: 0, Descripcion: 'Del Tercero', },
    { Codigo: 1, Descripcion: 'Del Documento', },
    { Codigo: 2, Descripcion: 'Sin Plazo', },
];

var datos_plazo = [
    { Codigo: 1, Descripcion: 'Del Documento', },
    { Codigo: 2, Descripcion: 'Sin Plazo', },
];

var datos_consecutivo = [
    { Codigo: 0, Descripcion: 'Al Grabar', },
    { Codigo: 1, Descripcion: 'Al Imprimir', },
];

var datos_Accion = [
    { Codigo: 1, Descripcion: 'Disminuye', },
    { Codigo: -1, Descripcion: 'Aumenta', },
    { Codigo: 0, Descripcion: 'Ninguna', },
];


var datos_control_existencias = [
    { Codigo: 0, Descripcion: 'No', },
    { Codigo: 1, Descripcion: 'Alerta', },
    { Codigo: 2, Descripcion: 'Bloqueo', },
];

var datos_control_dias = [
    { Codigo: 0, Descripcion: 'No', },
    { Codigo: 1, Descripcion: 'Alerta', },
    { Codigo: 2, Descripcion: 'Bloqueo', },
];

var datos_control_existencias_erp = [
    { Codigo: 0, Descripcion: 'No', },
    { Codigo: 1, Descripcion: 'Alerta', },
    { Codigo: 2, Descripcion: 'Bloqueo', },
    { Codigo: 3, Descripcion: 'Bloq Saldo - Pedido', },
];

var datos_valida_costo = [
    { Codigo: 0, Descripcion: 'No', },
    { Codigo: 1, Descripcion: 'Alerta', },
    { Codigo: 2, Descripcion: 'Bloqueo', },
]

var datos_IntCantidadProduccion = [
    { Codigo: 0, Descripcion: 'Unidades', },
    { Codigo: 1, Descripcion: 'Sumatoria Cantidad', },
]

var datos_IntVrUnitarioProduccion = [
    { Codigo: 0, Descripcion: 'Costo', },
    { Codigo: 1, Descripcion: 'Captura Vr. Unitario', },
]

var datos_AplicaA = [
    { Codigo: 0, Descripcion: 'Ninguno', },
    { Codigo: 1, Descripcion: 'CxC', },
    { Codigo: 2, Descripcion: 'CxP', },
]


var datos_totalneto = [
    { Codigo: 0, Descripcion: 'Total', },
    { Codigo: 1, Descripcion: 'Neto', },
]

var Lista_Origen_Precio_Unitario = [
    { Codigo: 0, Descripcion: 'Producto', },
    { Codigo: 2, Descripcion: 'Segun Cantidad', },
    { Codigo: 3, Descripcion: 'Lote', },
]

var datos_asigna_factor = [
    { Codigo: 0, Descripcion: 'Ninguno', },
    { Codigo: 2, Descripcion: 'Lote', },
]

var datos_opcionesImpresion = [
    {
        Codigo: 0,
        Descripcion: 'Nueva pestaña',
    },
    {
        Codigo: 1,
        Descripcion: 'Misma pestaña',
    },
    {
        Codigo: 2,
        Descripcion: 'Impresión directa',
    },
]

var data_cartera_cantidadMinima = [
    { ID: 0, Descripcion: "0" },
    { ID: 1, Descripcion: "1" },
    { ID: 2, Descripcion: "2" },
    { ID: 3, Descripcion: "3" },
    { ID: 4, Descripcion: "4" },
    { ID: 5, Descripcion: "5" },
    { ID: 6, Descripcion: "6" },
    { ID: 7, Descripcion: "7" },
    { ID: 8, Descripcion: "8" },
];

var data_cartera_DescuentoAplicacion = [
    { ID: 0, Descripcion: "Prioridad" },
    { ID: 1, Descripcion: "Mayor" },
    { ID: 2, Descripcion: "Suma" },
    { ID: 3, Descripcion: "Compuesto" },
];

var data_cartera_DescuentoPrioridad = [
    { ID: 0, Descripcion: "Ninguno" },
    { ID: 1, Descripcion: "Promocion" },
    { ID: 2, Descripcion: "Tercero" },
    { ID: 3, Descripcion: "Producto" },
    { ID: 4, Descripcion: "Documento" },
    { ID: 5, Descripcion: "Detalle" },
];

var DescuentoMaxPrioridad = [
    { ID: 0, Descripcion: "Ninguno" },
    { ID: 1, Descripcion: "Lote" },
    { ID: 2, Descripcion: "Línea" },
    { ID: 3, Descripcion: "Grupo" },
    { ID: 4, Descripcion: "Producto" },
];

var data_cartera_IntervaloCuotas = [
    { ID: 0, Descripcion: "Semanal" },
    { ID: 1, Descripcion: "Catorcenal" },
    { ID: 2, Descripcion: "Quincenal" },
    { ID: 3, Descripcion: "Mensual" },
    { ID: 4, Descripcion: "Quince Dias" },
];

var data_cartera_OrigenInteres = [
    { ID: 0, Descripcion: "Ninguno" },
    { ID: 1, Descripcion: "Rango" },
    { ID: 2, Descripcion: "Documento" },
];

var data_cartera_ManejoInteres = [
    { ID: 0, Descripcion: "Ninguno" },
    //{ ID: 1, Descripcion: "Producto" },
    { ID: 2, Descripcion: "Documento" },
    { ID: 3, Descripcion: "Cuota Fija" },
    { ID: 4, Descripcion: "Cuota Variable" },
];

var datos_tipo_costeo = [
    { ID: 1, Descripcion: "Valor documento" },
    { ID: 2, Descripcion: "Costo" },
    { ID: 3, Descripcion: "Valor costo" },
];

var datos_costo_agregado = [
    { ID: 0, Descripcion: "No Maneja" },
    { ID: 1, Descripcion: "Promedio Valor" },
    { ID: 2, Descripcion: "Promedio Cantidad" },
];

var datos_costo_a_validar = [
    { ID: 0, Descripcion: "Costo" },
    { ID: 1, Descripcion: "Costo + Rentabilidad" },
];

var datos_accion_gestion_pedido = [
    { ID: 0, Descripcion: "Ninguna" },
    { ID: 1, Descripcion: "Bloqueo" },
];

var datos_pedido = [
    { ID: 0, Descripcion: "No aplica" },
    { ID: 1, Descripcion: "Pedido/O.C" },
    { ID: 2, Descripcion: "Cancelación" },
    { ID: 3, Descripcion: "Descarga" },
];

var datos_Parametros_IntMuestraTexto1 = [
    { ID: 0, Descripcion: "Ninguno" },
    { ID: 1, Descripcion: "Dirección Tercero" },
    { ID: 2, Descripcion: "Ciudad Tercero" },
];

var datos_tipo_envio_DIAN_POS = [
    { ID: 0, Descripcion: "Manual" },
    { ID: 1, Descripcion: "Valida Envío" },
    { ID: 2, Descripcion: "Automatico" },
];

var datos_Pedidos_Maneja_Puntos = [
    { ID: 0, Descripcion: "No Maneja" },
    { ID: 1, Descripcion: "Maneja Puntos" },
    { ID: 2, Descripcion: "Resta Puntos" },
    { ID: 3, Descripcion: "Manual" },
];

var datos_IntCostoXEtapas = [
    { ID: 0, Descripcion: "Ninguno" },
    { ID: 1, Descripcion: "Costo por Etapas" },
    { ID: 2, Descripcion: "Relacionar Documentos" },
];

var datos_IntValorPagoPasarela = [
    { ID: 0, Descripcion: "Total" },
    { ID: 1, Descripcion: "Neto" },
    { ID: 2, Descripcion: "Valor 1" },
    { ID: 3, Descripcion: "Valor 2" },
    { ID: 4, Descripcion: "Valor 3" },
    { ID: 5, Descripcion: "Valor 4" },
];

var datos_IntExtensionDIAN = [
    { ID: 0, Descripcion: "Ninguna" },
    { ID: 1, Descripcion: "Sector Salud" },
    { ID: 2, Descripcion: "Sector Transporte" },
];

var datos_IntFormaPagoDian = [
    { ID: 0, Descripcion: "Por Cartera" },
    { ID: 1, Descripcion: "Por Plazo" },
];

var datos_parametros_IntAplicaValParametro = [
    { ID: 0, Descripcion: "Ninguna" },
    { ID: 1, Descripcion: "Anticipos" },
    { ID: 2, Descripcion: "Cargos" },
    { ID: 3, Descripcion: "Descuentos" },
    { ID: 4, Descripcion: "Copagos" },
    { ID: 5, Descripcion: "Cuota Moderadora" },
    { ID: 6, Descripcion: "Pagos Compartidos en Planes Voluntarios de Salud" },
    { ID: 99, Descripcion: "AIU" },
];

var datos_IntPosicionTextoFormatoMovil = [
    { Codigo: 0, Descripcion: 'Encabezado', },
    { Codigo: 1, Descripcion: 'Pie de página', },
]

const accionestrres = [
    { Codigo: 1, Descripcion: "Alerta" },
    { Codigo: 2, Descripcion: "Bloqueo" }
];

const estadostrres = [
    { Codigo: 0, Descripcion: "Inactivo" },
    { Codigo: 1, Descripcion: "Activo" }
];

var AjusteValor = [
    {
        Codigo: 0,
        Descripcion: 'Ninguno',
    },
    {
        Codigo: 1,
        Descripcion: 'Valor 1',
    },
    {
        Codigo: 2,
        Descripcion: 'Valor 2',
    },
    {
        Codigo: 3,
        Descripcion: 'Valor 3',
    },
    {
        Codigo: 4,
        Descripcion: 'Valor 4',
    },
]

const listaPreciosTrx = [{
    ID: 0,
    Descripcion: 'Ninguno',
}, {
    ID: 1,
    Descripcion: 'Precio 1',
}, {
    ID: 2,
    Descripcion: 'Precio 2',
}, {
    ID: 3,
    Descripcion: 'Precio 3',
}, {
    ID: 4,
    Descripcion: 'Precio 4',
}, {
    ID: 5,
    Descripcion: 'Precio 5',
}, {
    ID: 6,
    Descripcion: 'Precio 6',
}, {
    ID: 7,
    Descripcion: 'Precio 7',
}, {
    ID: 8,
    Descripcion: 'Precio 8',
}];

var ValidaPrMin = [
    {
        Codigo: 0,
        Descripcion: 'Bloqueo',
    },
    {
        Codigo: 1,
        Descripcion: 'Alerta',
    }
]


//Gestionar consulta y edición
function TransaccionesIrAConsulta() {
    $("#PnlGridTransacciones").show();
    $("#PnlGestionTransacciones").hide();
}

function TransaccionesIrAGestion() {
    $("#PnlGridTransacciones").hide();
    $("#PnlGestionTransacciones").show();
}

function CambiarTab(Tab, $rootScope) {
    cerrarModal("panelfondoComboTabla");
    $("#tabs_documento_General").removeClass("active");
    $("#tabs_transaccion_content_General").removeClass("active");

    $("#tabs_documento_Documentos").removeClass("active");
    $("#tabs_transaccion_content_Documentos").removeClass("active");

    $("#tabs_documento_Cartera").removeClass("active");
    $("#tabs_transaccion_content_Cartera").removeClass("active");

    $("#tabs_documento_Dian").removeClass("active");
    $("#tabs_transaccion_content_Dian").removeClass("active");

    $("#tabs_documento_Impuestos").removeClass("active");
    $("#tabs_transaccion_content_Impuestos").removeClass("active");

    $("#tabs_documento_Defecto").removeClass("active");
    $("#tabs_transaccion_content_Defecto").removeClass("active");

    $("#tabs_documento_" + Tab).addClass("active");
    $("#tabs_transaccion_content_" + Tab).addClass("active");
    $("#tabs_documento_" + Tab).click();

    //Tabs de Happi Plus
    $("#tabs_documento_Inventarios").removeClass("active");
    $("#tabs_transaccion_content_Inventarios").removeClass("active");

    $("#tabs_documento_Pedidos").removeClass("active");
    $("#tabs_transaccion_content_Pedidos").removeClass("active");

    $("#tabs_documento_Produccion").removeClass("active");
    $("#tabs_transaccion_content_Produccion").removeClass("active");

    $("#tabs_documento_Parametros").removeClass("active");
    $("#tabs_transaccion_content_Parametros").removeClass("active");

    $("#tabs_documento_Pagos").removeClass("active");
    $("#tabs_transaccion_content_Pagos").removeClass("active");

    $("#tabs_documento_Opciones").removeClass("active");
    $("#tabs_transaccion_content_Opciones").removeClass("active");

    $("#tabs_documento_Movil").removeClass("active");
    $("#tabs_transaccion_content_Movil").removeClass("active");

    $("#tabs_documento_CamposFormatos").removeClass("active");
    $("#tabs_transaccion_content_CamposFormatos").removeClass("active");

    $("#tabs_documento_" + Tab).addClass("active");
    $("#tabs_transaccion_content_" + Tab).addClass("active");
    $("#tabs_documento_" + Tab).click();
}

function Cambio_Impuesto_Por_Actualizar(index, data) {
    //$("#txtImpuesto_Item_Boton_" + index).show();
    //$("#txtImpuesto_Item_Boton_" + index).dxButton({ accessKey: "si" });

    AlmacenImpuestos.push([{
        type: "update",
        key: data.IdSeguridad,
        data: data
    }]);
    $("#gridTransaccionesImpuestos").dxDataGrid("instance").refresh();
}

function SeleccionarItem(miArray, ID) {
    for (var i = 0; i < miArray.length; i += 1) {
        if (ID == miArray[i].Codigo) {
            return i;
        }
    }
}