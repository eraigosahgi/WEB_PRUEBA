//variables globales del documento
var txt_hgi_PuntoDeVenta_Transaccion;
var txt_hgi_PuntoDeVenta_Tercero;
var txt_hgi_PuntoDeVenta_Tercero_RefCia;
var txt_hgi_PuntoDeVenta_Bodega;
var txt_hgi_PuntoDeVenta_Parametro1;
var txt_hgi_PuntoDeVenta_Pedido = '0';
var txt_hgi_PuntoDeVenta_Bodega_D = '0';
var txt_hgi_PuntoDeVenta_Ccosto = '0';
var txt_hgi_PuntoDeVenta_SubCcosto = '0';
var txt_hgi_PuntoDeVenta_CboDocumentoClase = '0';
var txt_hgi_PuntoDeVenta_transaccion_ref = '0';
var txt_hgi_PuntoDeVenta_Moneda = '0';
var txt_hgi_PuntoDeVenta_FormasPagoDIAN;
var txt_hgi_PuntoDeVenta_Sucursal = '0';
var txt_hgi_PuntoDeVenta_NotasDIAN = '0';
var txt_hgi_PuntoDeVenta_CptoDocAdicional = '0';
var txt_hgi_PuntoDeVenta_Transaccion_Pedido;
var codPermiso_PuntoDeVenta = "2640213";

var documento_idControlProducto_PuntoVenta = "";
var documento_detalle_activo_PuntoVenta = {};
var documento_detalle_pendiente_PuntoVenta = [];
var Datos_F4_Producto_PuntoVenta = [];
var PuntoDeVenta_Datos_F4_Lotes = [];
var PuntoDeVenta_Datos_F4_Tallas = [];
var PuntoDeVenta_Datos_F4_Colores = [];
var PuntoDeVenta_Datos_F5_SaldosLotes = [];
var PuntoDeVenta_Datos_F4_Sucursales = [];
var PuntoDeVenta_Datos_F4_Ccosto = [];
var PuntoDeVenta_Datos_F4_SubCcosto = [];
var Datos_F4_FormaPago_PuntoDeVenta = [];
var Datos_F4_Banco_PuntoDeVenta = [];
var consecutivoProducto_PuntoVenta = 0;
var documento_detalle_modificado_PuntoVenta = false;

var Documento_Indice_PuntoVenta = 100;
var Documento_Banco_Pago_Indice_PuntoVenta = 2000;
var documento_productos_PuntoVenta = [];

var Agregar = false;
var Editar = false;
var Eliminar = false;

var AlmacenDocumentos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: documento_productos_PuntoVenta,
});

var DocumentosPagosPos_Storage = [];
var AlmacenDocumentosPagosPos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: DocumentosPagosPos_Storage
});

detalle_cierre_storage = [];
var AlmacenDetalleCierre = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: detalle_cierre_storage,
});

detalle_retiro_storage = [];
var AlmacenDetalleRetiro = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: detalle_retiro_storage,
});

var guardando_detalle_en_proceso_PuntoVenta = false;

//Variables del formulario
var UltimoDocumentoConsultado = "";
var txt_hgi_PuntodeVenta_idSeguridad = "";
var txt_hgi_PuntodeVenta_fecha = new Date().toDateString();
var txt_hgi_PuntodeVenta_DocRef = "0";
var txt_hgi_PuntoDeVenta_Documento = "";
var txt_hgi_PuntodeVenta_Plazo = "0";
var txt_hgi_PuntodeVenta_Descuento = "0";
var txt_hgi_PuntodeVenta_fecha_vence = new Date().toDateString();
var txt_hgi_PuntodeVenta_fecha1 = new Date().toDateString();
var txt_hgi_PuntodeVenta_fecha2 = new Date().toDateString();
var txt_hgi_PuntodeVenta_fecha3 = new Date().toDateString();
var txt_hgi_PuntodeVenta_fecha4 = new Date().toDateString();
var txt_hgi_PuntodeVenta_observaciones = "";
var txt_hgi_PuntodeVenta_puntos = 0;
var txt_hgi_PuntodeVenta_totales_manuales = 0;
var txt_hgi_PuntoDeVenta_Vendedor = "0";
var txt_hgi_PuntoDeVenta_Puntos_Redimir = 0;

var configuracion_transaccion_puntoventa = {
    configuracion_transaccion_puntoventa: 0,
    fecha_inicial_periodo: txt_hgi_PuntodeVenta_fecha,
    existencia: false,
    control_existencias: 0,
    costo: false,
    control_costo: 0,
    //cantidad_minima: 1,
    valida_precio_minimo: false,
    det_mostrar_costo: false,
    det_capturar_costo: false,
    det_valida_cantidad: false,
    det_asume_cantidad: 0, //Campo IntCantidadUno no asume(0)/asume(1)/sugiere(2) cantidad del producto
    det_cantidad_minima: 0, //Campo IntCantidadMinima dice la cantidad minima del producto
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
    encabezado_maneja_VendedorUsuario: false,
    parametro1: false,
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
    temporal_usuario: "",
    crea_encabezado_doc: 0,
    det_ingreso_ticket: false
};

var documento_maneja_consecutivo = false;
var txt_hgi_Documento_Referencia1 = "";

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
        "IntPuntos": 0,
        "StrObservaciones": ""
    }]
};

var guardando_doc_pago_en_proceso = false;
var valor_cambio = 0;
var valor_recibido = 0;
var valor_cupo_dispo = 0;
var TerceroNoBloqueaCupo = 0;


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
        //"IntCantidad": (configuracion_transaccion_puntoventa.det_asume_cantidad == 0) ? 0: configuracion_transaccion_puntoventa.det_cantidad_minima,
        "IntCantidad": 1,
        "IntValorUnitario": 0,
        "IntValorUnitarioSin": 0,
        "IntValorTotal": 0,
        "IntTotal": 0,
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

var ValidarGestionDocumentoDetalle = "ValidarGestionDocumentoDetalle";
var formImprimirDocsLote = "formImprimirDocsLote";

// Definir variables
let Datos_PuntoDeVenta_StrIdCaja,
    Datos_PuntoDeVenta_StrIdUsuario,
    puntoDeVenta_listaCajas,
    Datos_PuntoDeVenta_StrDescripcionCaja;

var lectura = true;
var bancoForPagoDef = 0;
var puntoDeVenta_turnoCaja = 0;
var puntoDeVenta_valorTope = 0;
var caja_permiteCierreSalgo = 0;
var valor_tope_retiro = 0;

var Datos_PuntoDeVenta_Detalle_DocRef = '',
    Datos_PuntoDeVenta_Detalle_Observaciones = '';

var saldo_caja = 0;
var retiro_caja = 0;
var valor_retiro = 0;
var valor_cierre = 0;

//Variables defecto parametros generales
var crea_maestro_doc = false;
var prod_maneja_lote_pv = true;
var prod_maneja_peso_pv = true;
var bandera_vr_unitario_pv = false;

var tipoIdentificacion_defecto = 0;
var tipoPersona_defecto = "1";
var regimenVentas_defecto = 1;
var emailFE_tercero_defecto = '';
var emailFE_tercero_requerido_defecto = false;
var direccion_tercero_defecto = '';
var direccion_tercero_requerido_defecto = false;
var telefono_tercero_defecto = 0;
var telefono_tercero_requerido_defecto = false;
var tipotercero_tercero_defecto = '';
var ciudad_tercero_defecto = '';
var vendedor_tercero_defecto = '';

// Variables modal crear tercereo
var Datos_Tercero_Codigo_PV,
    Datos_Tercero_Dv_PV,
    Datos_Tercero_Nombre_PV,
    Datos_Tercero_PApellido_PV = "",
    Datos_Tercero_SApellido_PV = "",
    Datos_Tercero_PNombre_PV = "",
    Datos_Tercero_SNombre_PV = "",
    Datos_Tercero_NombreCom_PV = "",
    Datos_Tercero_Direccion_PV,
    Datos_Tercero_StrTelefono_PV,
    Datos_Tercero_TipoPersona_PV,
    Datos_Tercero_TipoIden_PV,
    Datos_Tercero_RegimenV_PV,
    Datos_Tercero_TipoTercero_PV,
    Datos_Tercero_Vendedor_PV,
    Datos_Tercero_Ciudad_PV,
    Datos_Tercero_EmailFE_PV;

var GrupoValidarTerceroPV = "GrupoValidarTerceroPV";
var bandera_obtiene_detalle = true;

var ValidarMovimientosPV = "ValidarMovimientosPV";
var GrupoValidarLoginSupervisor = "GrupoValidarLoginSupervisor";

var valor_descuento_max = 0;

var Movimientos_Transaccion,
    Movimientos_Tercero,
    Movimientos_FormaPago,
    Movimientos_Banco,
    Movimientos_Concepto;

var Datos_Supervisor_Pass,
    Datos_Supervisor_User;

var Editar_Encabezado_PuntoDeVenta = false;
var revirtiendo = false;
var Muestra_BtnDian_PuntoDeVenta = false;

// Controlador de gestión de Punto de venta
app.controller('PuntoDeVentaController', function PuntoDeVentaController($scope, $routeParams, $rootScope, $compile, $location, SrvComboTabla, SrvDocumentos, SrvTransacciones, SrvUsuarios, SrvUsuariosPerfil, SrvConceptosNotasDIAN, SrvConceptosDocAdicionalDIAN, SrvDocumentosElectronicos, SrvProductos, SrvTerceros, SrvCajas, SrvParametrosGenerales, SrvFormasPago, SrvMovimientosCaja, SrvOpcionesPorUsuario, SrvDenominaciones, SrvDetalleMovCaja, SrvDetalleMovCaja1, SrvListaGenerica, SrvDocPagos) {

    var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
    if (lista_modulos != undefined || lista_modulos != null) {

        for (var i = 0; i < lista_modulos.length; i++) {
            if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                break;
            }
        }
    }

    txt_hgi_PuntoDeVenta_Transaccion = '';
    txt_hgi_PuntoDeVenta_Documento = null;
    configuracion_transaccion_puntoventa.temporal_usuario = null;
    Editar_Encabezado_PuntoDeVenta = false;
    revirtiendo = false;

    var lista_movimientos_cartera = [];

    var elimino_temporal = false;

    //MODAL LECTURA DE TICKET
    const popup_leer_ticket_puntoVenta = $('#popup_leer_ticket_puntoVenta').dxPopup({
        width: 400,
        height: 100,
        container: '.content-wrapper',
        showTitle: true,
        title: 'Leer Ticket',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: true,
        onShown(e) {

            $('#Producto_ticket_puntoVenta').dxNumberBox({
                value: '',
                label: "EAN",
                inputAttr: {
                    id: "Producto_ticket_puntoVenta_cursor_1",
                },
                onKeyDown(e) {
                    if (e.event.key === 'Enter') {
                        e.event.preventDefault();

                        var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
                        var TipoLectura = datos_usuario[0].IntTipoLecturaTicket;
                        var urlticket = '';

                        if (TipoLectura == 0) {
                            ///Lectura de registros de balanza con cliente de balanza
                            urlticket = '/api/Balanzas/InsertarDetallebalanzas?';
                        } else if (TipoLectura == 1) {
                            ///Lectura de ticket sin cliente de balazas
                            urlticket = 'api/Balanzas/InsertarTicket?';
                        }

                        if (urlticket == 0) {
                            LoadSwalBasic('error', 'Proceso', "Configuració de lectura de balanzas de usuario no detectada", 'btn btn-danger', 'Aceptar');
                            return false;
                        }
                        const params = {
                            codigoEanDoc: $("#Producto_ticket_puntoVenta_cursor_1").val(),
                            bodega: $("#PuntoDeVenta_Bodega").dxLookup('instance').option('value'),
                            transaccion: $("#PuntoDeVenta_Transaccion").dxLookup('instance').option('value'),
                            documento: $('#txtPuntoDeVenta_DocumentoNew').dxNumberBox('instance').option('value'),
                            tercero: $("#PuntoDeVenta_Tercero").dxLookup('instance').option('value'),
                            vinculado: 0,
                            porcDescDoc: 0
                        };

                        const query = $.param(params);

                        $('#wait').show();

                        $.ajax({
                            type: "GET",
                            url: sessionStorage.getItem("RutaServicios") + urlticket + query,
                            headers:
                            {
                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token'),
                                'X-HGI-Contexto': 'pos'
                            },
                            success: function (resultado) {
                                $('#wait').hide();
                                PuntoDeVenta_ConsultarDocumento($('#txtPuntoDeVenta_DocumentoNew').dxNumberBox('instance').option('value'));
                                if (resultado != "OK") {
                                    LoadSwalBasic('error', 'Proceso', resultado, 'btn btn-danger', 'Aceptar');
                                } else {
                                    $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').focus();
                                }

                                popup_leer_ticket_puntoVenta.hide();
                            },
                            error: function (xhr, status, err) {
                                $('#wait').hide();
                                const mensaje = xhr.responseText || err;
                                DevExpress.ui.notify(mensaje, 'error', 9000);
                            }
                        });

                    }
                }
            });

            $("#BtnCancelar_Ticket_puntoVenta").dxButton({
                text: "Cancelar",
                type: "normal",
                onClick: function (e) {
                    popup_leer_ticket_puntoVenta.hide();
                    $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').focus();
                }
            });

            $("#Producto_ticket_puntoVenta_cursor_1").focus();
        }
    }).dxPopup('instance');

    //** MODAL PRODUCTOS F6 **//
    const popup_productosF6_puntoVenta = $('#popup_productosF6_puntoVenta').dxPopup({
        width: "80%",
        height: "auto",
        container: '.content-wrapper',
        showTitle: true,
        title: 'Seleccionar Productos',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: true,
        onShown(e) {
            $rootScope.PuntoDeVenta_ConsultarProductosF6();
        }
    }).dxPopup('instance');
    //** FINALIZA MODAL PRODUCTOS F6 **/

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $("#summary_Terceros_PV").dxValidationSummary({
        validationGroup: GrupoValidarTerceroPV
    });

    $("#summary_Movimientos_PV").dxValidationSummary({
        validationGroup: ValidarMovimientosPV
    });

    $("#GrupoValidarLoginSupervisor").dxValidationSummary({
        validationGroup: GrupoValidarLoginSupervisor
    });

    var Lista_FormasPago = [];
    var Lista_FormasPago_Efectivo = [];
    var Lista_Bancos = [];
    var listaDenominaciones = [];
    var ListaTransacciones = [];

    var registro_anterior = -1;
    var registro_actual = -1;

    //****************************Formas Pago
    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/FormasPago/ConsultarActivas?valida_permiso=false',
        headers:
        {
            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
        },
        success: function (datos) {
            Lista_FormasPago = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/FormasPago/ConsultarActivasEfectivo?valida_permiso=false',
        headers:
        {
            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
        },
        success: function (datos) {
            Lista_FormasPago_Efectivo = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/Bancos/Consultar?valida_permiso=false',
        headers:
        {
            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
        },
        success: function (bancos) {
            Lista_Bancos = bancos;

        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    SrvDenominaciones.ObtenerSinPermiso().then(function (data) {
        listaDenominaciones = data.Datos;
    });

    //Valores defecto parametro generales ****
    detalle_pagoPos_en_blanco.pago.IntForPago = Valores_Defecto.TblFormasDePAgoDef;
    if (Valores_Defecto.TblFormasDePAgoDef) {
        SrvFormasPago.ConsultarPorCodigo(Valores_Defecto.TblFormasDePAgoDef).then(function (data) {
            bancoForPagoDef = data.Datos.StrIdBancoFPago;
        });
    } else {
        bancoForPagoDef = 0;
    }

    crea_maestro_doc = Valores_Defecto.IntCreaMaestroPV;
    tipoIdentificacion_defecto = Valores_Defecto.StrTerTipoIdDef;
    tipoPersona_defecto = (Valores_Defecto.IntTipoPersonaDef).toString();
    emailFE_tercero_defecto = Valores_Defecto.StrTerMailDef;
    emailFE_tercero_requerido_defecto = Valores_Defecto.IntTerMailDef;
    direccion_tercero_defecto = Valores_Defecto.StrTerDireccionDef;
    direccion_tercero_requerido_defecto = Valores_Defecto.IntTerDireccionDef;
    telefono_tercero_defecto = Valores_Defecto.StrTerTelefonoDef;
    telefono_tercero_requerido_defecto = Valores_Defecto.IntTerTelefonoDef;
    regimenVentas_defecto = Valores_Defecto.IntRegimenDef;
    tipotercero_tercero_defecto = Valores_Defecto.TblTiposTerceroDef;
    ciudad_tercero_defecto = Valores_Defecto.TblCiudadesDef;
    vendedor_tercero_defecto = Valores_Defecto.TblVendedoresDef;
    //Termina valores defecto parametros generales ****

    var url_pdf = '';
    var url_xml = '';
    var url_auditoria = '';

    var validar_modalPuntoDeVenta = "validar_modalPuntoDeVenta";
    $("#validar_modalPuntoDeVenta").dxValidationSummary({
        validationGroup: validar_modalPuntoDeVenta
    });

    var ValidarPuntoDeVenta = "ValidarPuntoDeVenta";
    $("#summary_documento").dxValidationSummary({
        validationGroup: ValidarPuntoDeVenta
    });

    var ValidarGestionDocumentoPedido = "ValidarGestionDocumentoPedido";
    $("#summary_documento_Pedido").dxValidationSummary({
        validationGroup: ValidarGestionDocumentoPedido
    });

    $("#summary_documento_detalle").dxValidationSummary({
        validationGroup: ValidarGestionDocumentoDetalle,
    });

    // Obtener datos usuario actual
    const usuario_actual = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    // Obtener usuario actual
    Datos_PuntoDeVenta_StrIdUsuario = usuario_actual[0].StrIdUsuario;

    // Obtener tab index
    let PuntoDeVenta_TabIndex = codPermiso_PuntoDeVenta + '0';
    PuntoDeVenta_TabIndex = parseInt(PuntoDeVenta_TabIndex);

    /**
     * Obtener cajas
     * 
     * Se valida el perfil si es administrador para cargar la lista completa de cajas
     * Sino, solo se cargan las que tenga el usuario asignadas.
     */
    SrvUsuariosPerfil.ObtenerPerfilAdmin(Datos_PuntoDeVenta_StrIdUsuario).then(function (resp) {
        PerfilAdmin = resp;

        // Validar si el usuario es administrador
        if (PerfilAdmin) {

            $("#BtnPuntoDeVenta_EstadoCaja").dxButton({ visible: true });
            $("#BtnPuntoDeVenta_Movimientos").dxButton({ visible: true });
            $("#BtnPuntoDeVenta_RetiroParcial").dxButton({ visible: true });
            $("#BtnPuntoDeVenta_CerrarCaja").dxButton({ visible: true });
            $("#BtnPuntoDeVenta_ConsultaProd").dxButton({ visible: true });

            // Consulta todas las cajas disponibles (Activas y abiertas)
            //puntoDeVenta_listaCajas = CargarListaLookup("/api/Cajas/ConsultarNew?valida_permiso=false", "modalPuntoDeVenta_Caja", "Lista de cajas", "StrIdCaja", "StrDescripcion", PuntoDeVenta_TabIndex);
            $('#modalPuntoDeVenta_Caja').dxLookup({
                label: "Caja",
                dataSource: DevExpress.data.AspNet.createStore({
                    key: 'StrIdCaja',
                    loadUrl: sessionStorage.getItem("RutaServicios") + "/api/Cajas/ConsultarNew?valida_permiso=false&activas=false&estados=false",
                    loadParams: { select: "[ 'StrIdCaja', 'StrDescripcion', 'IntActiva', 'IntEstado']" },
                    onBeforeSend: function (method, ajaxOptions) {
                        ajaxOptions.data.sort = '[{"selector":' + "'StrDescripcion'" + ', "desc":false}]'
                        ajaxOptions.headers = {
                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                        };
                    }
                }),
                onOpened: function (e) {
                    var abriendo = true;

                    if (e.component._customClass == undefined) {
                        $("#" + e.component._popupContentId + " > div.dx-lookup-search-wrapper > div > div > div.dx-texteditor-input-container > input").keyup(function (event) {
                            if (event.char == undefined) {
                                event.char = false;
                            } else {
                                event.char = abriendo;
                            }

                            if (e.component._customClass != undefined) {

                                if (!event.char) {

                                    if (event.key == "Enter") {
                                        $('#modalPuntoDeVenta_Caja').dxLookup("instance").close();
                                        event.char = false;
                                    }
                                }
                            } else {
                                e.component._customClass = "";
                            }
                        });
                    } else {
                        e.component._customClass = undefined;
                    }
                },
                // Add propiedad ID/class solo si la validación dell focus en Config no funcionó
                closeOnOutsideClick: true,
                searchMode: "contains",
                searchExpr: ['StrIdCaja', 'StrDescripcion'],
                //value: (cellInfo.value == undefined) ? valor : cellInfo.value,
                valueExpr: 'StrIdCaja',
                displayExpr: 'StrDescripcion',
                showPopupTitle: false,
                placeholder: "Seleccionar caja",
                useNativeScrolling: true,
                cancelButtonText: "Cancelar",
                showClearButton: true,
                onClosed: function (e) {
                    // Obtener valor seleccionado en la lista
                    let itemSeleccionado = e.component._options._optionManager._options.value;

                    // Validar seleccionaron un item de la lista
                    if (itemSeleccionado) {
                        // Enfocar el siguiente campo
                        envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex);

                        return;
                    }

                    // Enfocar el campo actual
                    envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex - 1);
                },
                fieldTemplate: function (datos) {
                    try {
                        return datos['StrDescripcion'];
                    } catch (e) { }
                },
                dropDownOptions: {
                    title: 'Lista de cajas',
                },
                itemTemplate: function (datos) {
                    try {
                        return datos['StrIdCaja'] + ' - ' + datos['StrDescripcion'];
                    } catch (e) { }
                },
            });

            // Enfocar caja del modal Seleccionar caja
            let index = PuntoDeVenta_TabIndex - 1;
            envia_foco_al_siguiente_campo(index);
        }
        else {
            SrvCajas.ObtenerAsignado(false, false).then(function (data) {
                if (data.length == 1 && data[0].IntActiva == true && data[0].IntEstado == true) {
                    $rootScope.CajaPuntoVenta = data[0].StrIdCaja;
                    Datos_PuntoDeVenta_StrIdCaja = data[0].StrIdCaja;
                    Datos_PuntoDeVenta_StrDescripcionCaja = data[0].StrDescripcion;

                    $('#modal_SeleccionarCaja').hide();
                    $.ajax({
                        url: sessionStorage.getItem("RutaServicios") + 'api/Cajas/SeleccionarCaja?StrIdCaja=' + Datos_PuntoDeVenta_StrIdCaja, type: 'GET',
                        headers:
                        {
                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                        },
                        success: function (datos) {

                            if (datos != "") {
                                if (datos.includes("Desea cerrar la operación de esta caja")) {
                                    LoadSwalConfirm('warning', 'Notificación', datos, 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.SeleccionarCaja, Datos_PuntoDeVenta_StrIdCaja);
                                } else {
                                    LoadSwalBasic('warning', 'Notificación', datos, 'btn btn-warning', 'Aceptar');
                                    // Salir de pantalla completa
                                    salirPantallaCompleta();
                                    $('#TabsMenu .dx-item.dx-tab.dx-tab-selected .dx-icon-close').click();
                                }
                            } else {
                                $rootScope.SeleccionarCaja(Datos_PuntoDeVenta_StrIdCaja);
                            }
                        }
                    });
                } else {
                    PuntoDeVenta_ModalSeleccionarCaja_Caja.focus();
                }
            });

            //Consultar permisos del usuario
            SrvOpcionesPorUsuario.ConsultarPorCodigo('26402133').then(function (resp) {
                permisosUsuario = resp;
                // Validar si se obtuvieron permisos del usuario
                if (permisosUsuario && permisosUsuario.length > 0) {
                    // Validar si el usuario tiene permisos de consulta Estado Caja
                    if (permisosUsuario[0].Activado == true) {
                        $("#BtnPuntoDeVenta_EstadoCaja").dxButton({ visible: true });
                    } else {
                        $("#BtnPuntoDeVenta_EstadoCaja").dxButton({ visible: false });
                    }
                }
            });

            SrvOpcionesPorUsuario.ConsultarPorCodigo('2640216').then(function (resp) {
                permisosUsuario = resp;
                // Validar si se obtuvieron permisos del usuario
                if (permisosUsuario && permisosUsuario.length > 0) {
                    // Validar si el usuario tiene permisos de consulta Recaudos
                    if (permisosUsuario[0].Activado == true) {
                        $("#BtnPuntoDeVenta_ConsultaProd").dxButton({ visible: true });
                    } else {
                        $("#BtnPuntoDeVenta_ConsultaProd").dxButton({ visible: false });
                    }
                }
            });

            SrvOpcionesPorUsuario.ConsultarPorCodigo('26402134').then(function (resp) {
                permisosUsuario = resp;
                // Validar si se obtuvieron permisos del usuario
                if (permisosUsuario && permisosUsuario.length > 0) {
                    // Validar si el usuario tiene permisos de consulta Recaudos
                    if (permisosUsuario[0].Activado == true) {
                        $("#BtnPuntoDeVenta_Movimientos").dxButton({ visible: true });
                    } else {
                        $("#BtnPuntoDeVenta_Movimientos").dxButton({ visible: false });
                    }
                }
            });

            SrvOpcionesPorUsuario.ConsultarPorCodigo('26402135').then(function (resp) {
                permisosUsuario = resp;
                // Validar si se obtuvieron permisos del usuario
                if (permisosUsuario && permisosUsuario.length > 0) {
                    // Validar si el usuario tiene permisos de consulta Retiros
                    if (permisosUsuario[0].Activado == true) {
                        $("#BtnPuntoDeVenta_RetiroParcial").dxButton({ visible: true });
                    } else {
                        $("#BtnPuntoDeVenta_RetiroParcial").dxButton({ visible: false });
                    }
                }
            });

            SrvOpcionesPorUsuario.ConsultarPorCodigo('26402136').then(function (resp) {
                permisosUsuario = resp;
                // Validar si se obtuvieron permisos del usuario
                if (permisosUsuario && permisosUsuario.length > 0) {
                    // Validar si el usuario tiene permisos de consulta Cierre
                    if (permisosUsuario[0].Activado == true) {
                        $("#BtnPuntoDeVenta_CerrarCaja").dxButton({ visible: true });
                    } else {
                        $("#BtnPuntoDeVenta_CerrarCaja").dxButton({ visible: false });
                    }
                }
            });

            // Consultar cajas asignadas al usuario
            // puntoDeVenta_listaCajas = CargarListaLookup("/api/Cajas/ConsultarAsignado?valida_permiso=false", "modalPuntoDeVenta_Caja", "Lista de cajas", "StrIdCaja", "StrDescripcion", PuntoDeVenta_TabIndex);
            $('#modalPuntoDeVenta_Caja').dxLookup({
                label: "Caja",
                tabIndex: PuntoDeVenta_TabIndex + 1,
                dataSource: DevExpress.data.AspNet.createStore({
                    key: 'StrIdCaja',
                    loadUrl: sessionStorage.getItem("RutaServicios") + "/api/Cajas/ConsultarAsignado?valida_permiso=false&activas=false&estados=false",
                    loadParams: { select: "[ 'StrIdCaja', 'StrDescripcion', 'IntActiva', 'IntEstado']" },
                    onBeforeSend: function (method, ajaxOptions) {
                        ajaxOptions.data.sort = '[{"selector":' + "'StrDescripcion'" + ', "desc":false}]'
                        ajaxOptions.headers = {
                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                        };
                    }
                }),
                onOpened: function (e) {
                    var abriendo = true;

                    if (e.component._customClass == undefined) {
                        $("#" + e.component._popupContentId + " > div.dx-lookup-search-wrapper > div > div > div.dx-texteditor-input-container > input").keyup(function (event) {
                            if (event.char == undefined) {
                                event.char = false;
                            } else {
                                event.char = abriendo;
                            }

                            if (e.component._customClass != undefined) {

                                if (!event.char) {

                                    if (event.key == "Enter") {
                                        $('#modalPuntoDeVenta_Caja').dxLookup("instance").close();
                                        event.char = false;
                                    }
                                }
                            } else {
                                e.component._customClass = "";
                            }
                        });
                    } else {
                        e.component._customClass = undefined;
                    }
                },
                // Add propiedad ID/class solo si la validación dell focus en Config no funcionó
                closeOnOutsideClick: true,
                searchMode: "contains",
                searchExpr: ['StrIdCaja', 'StrDescripcion'],
                //value: (cellInfo.value == undefined) ? valor : cellInfo.value,
                valueExpr: 'StrIdCaja',
                displayExpr: 'StrDescripcion',
                showPopupTitle: false,
                placeholder: "Seleccionar caja",
                useNativeScrolling: true,
                cancelButtonText: "Cancelar",
                showClearButton: true,
                onClosed: function (e) {
                    // Obtener valor seleccionado en la lista
                    let itemSeleccionado = e.component._options._optionManager._options.value;

                    // Validar seleccionaron un item de la lista
                    if (itemSeleccionado) {
                        // Enfocar el siguiente campo
                        envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex);

                        return;
                    }

                    // Enfocar el campo actual
                    envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex - 1);
                },
                fieldTemplate: function (datos) {
                    try {
                        return datos['StrDescripcion'];
                    } catch (e) { }
                },
                dropDownOptions: {
                    title: 'Lista de cajas',
                },
                itemTemplate: function (datos) {
                    try {
                        return datos['StrIdCaja'] + ' - ' + datos['StrDescripcion'];
                    } catch (e) { }
                },
            });

            // Deshabilitar campo Usuario
            //$("#modalPuntoDeVenta_Usuario").dxLookup({ disabled: true, readOnly: true, tabIndex: -1 });

            // Actualizar index botón Ingresar
            $("#PuntoDeVenta_ModalSeleccionarCaja_BtnIngresar").dxButton({ tabIndex: 26402132 });
            $("#PuntoDeVenta_Transaccion").dxLookup({ tabIndex: 26402133 });
        }
    });

    /**
     * Popup Seleccionar caja
     */
    // Caja
    const PuntoDeVenta_ModalSeleccionarCaja_Caja = $("#modalPuntoDeVenta_Caja").dxLookup({
        label: "Caja",
        tabIndex: PuntoDeVenta_TabIndex,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener ID caja
            Datos_PuntoDeVenta_StrIdCaja = e.value;
            $rootScope.CajaPuntoVenta = e.value;

            // Obtener index
            var index = $("#modalPuntoDeVenta_Caja").dxLookup("instance").option().tabIndex;

            // Validar si el campo está vacío = no han seleccionado una caja
            if (Datos_PuntoDeVenta_StrIdCaja === null || Datos_PuntoDeVenta_StrIdCaja === '') {
                // Enfocar caja del modal Seleccionar caja
                PuntoDeVenta_ModalSeleccionarCaja_Caja.focus();
            } else {
                // Obtener nombre caja
                Datos_PuntoDeVenta_StrDescripcionCaja = $("#modalPuntoDeVenta_Caja").dxLookup("option", "text");

                SrvCajas.ConsultarSinMovimientos(e.value).then(function (data) {
                    puntoDeVenta_turnoCaja = data.Datos.Intturno;
                    puntoDeVenta_valorTope = data.Datos.IntValorTope;
                    caja_permiteCierreSalgo = data.Datos.IntPermiteCierreSaldo;
                    valor_tope_retiro = data.Datos.IntTopeRetiro;
                    saldo_caja = data.Datos.Efectivo;
                });

                // Enfocar al siguiente campo			
                //envia_foco_al_siguiente_campo(index);
            }
        },
    }).dxValidator({
        validationGroup: validar_modalPuntoDeVenta,
        validationRules: [
            {
                type: 'required',
                message: 'Caja requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Botón Ingresar
    $("#PuntoDeVenta_ModalSeleccionarCaja_BtnIngresar").dxButton({
        text: "Ingresar",
        type: "success",
        tabIndex: PuntoDeVenta_TabIndex + 1,
        validationGroup: validar_modalPuntoDeVenta,
        onClick: function (e) {
            // Validar si todos los campos del formulario están llenos
            var result = e.validationGroup.validate();
            if (result.isValid) {
                $.ajax({
                    url: sessionStorage.getItem("RutaServicios") + 'api/Cajas/SeleccionarCaja?StrIdCaja=' + Datos_PuntoDeVenta_StrIdCaja, type: 'GET',
                    headers:
                    {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    },
                    success: function (datos) {

                        if (datos != "") {
                            if (datos.includes("Desea cerrar la operación de esta caja")) {
                                LoadSwalConfirm('warning', 'Notificación', datos, 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.SeleccionarCaja, Datos_PuntoDeVenta_StrIdCaja);
                            } else {
                                LoadSwalBasic('warning', 'Notificación', datos, 'btn btn-warning', 'Aceptar');
                                // Salir de pantalla completa
                                salirPantallaCompleta();
                                $('#TabsMenu .dx-item.dx-tab.dx-tab-selected .dx-icon-close').click();

                            }
                        } else {
                            $rootScope.SeleccionarCaja(Datos_PuntoDeVenta_StrIdCaja);
                        }
                    }
                });

            }
        },
    });


    $rootScope.SeleccionarCaja = function (caja) {
        $.ajax({
            url: sessionStorage.getItem("RutaServicios") + 'api/Cajas/ActualizarSeleccionDeCaja?StrIdCaja=' + Datos_PuntoDeVenta_StrIdCaja + '&estado=true', type: 'Put',
            headers:
            {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            success: function (datos) {

                // Quitar x (botón Cerrar) de la pestaña Punto de venta
                $("#TabsMenu .dx-tabs-expanded .dx-tab-selected .dx-tab-content i.dx-icon-close").hide();

                // Ingresar a la caja
                PuntoDeVenta_IrGestion();

                // Actualizar caja actual
                $("#PuntoDeVenta_CajaActual").text(Datos_PuntoDeVenta_StrIdCaja + " - " + Datos_PuntoDeVenta_StrDescripcionCaja);

                // Ingresar a pantalla completa
                var elementoHtml = document.documentElement;
                //var elementoHtml = document.getElementById("PuntoDeVenta_FooterDocumento");
                //var elementoHtml = document.getElementById("fullScreen");
                abrirPantallaCompleta(elementoHtml);

                // Mostrar footer documento
                $("#PuntoDeVenta_FooterDocumento").show();

                // Cargar grid
                ConsultarCargaProductos_PuntoVenta("")
                ConsultarDetalleProductos_PuntoVenta("");

                // Enfocar campo Transacciones
                PuntoDeVenta_Transaccion.focus();
            }
        });

        SrvOpcionesPorUsuario.ConsultarPorCodigo('2640213').then(function (resp) {
            imagen_de_carga = true;
            var modal_permisosUsuario = resp;
            // Validar si se obtuvieron permisos del usuario
            if (modal_permisosUsuario && modal_permisosUsuario.length > 0) {
                // Validar si el usuario tiene permisos de consulta saldos inventario
                if (modal_permisosUsuario[0].Editar == true) {
                    Editar_Encabezado_PuntoDeVenta = true;
                } else {
                    Editar_Encabezado_PuntoDeVenta = false;
                }
            } else {
                Editar_Encabezado_PuntoDeVenta = false;
            }
        }).catch(function (data) {
            Editar_Encabezado_PuntoDeVenta = false;
        });

        SrvOpcionesPorUsuario.ConsultarPorCodigo('26402131').then(function (resp) {
            imagen_de_carga = true;
            var modal_permisosUsuario = resp;
            // Validar si se obtuvieron permisos del usuario
            if (modal_permisosUsuario && modal_permisosUsuario.length > 0) {
                // Validar si el usuario tiene permisos de consulta saldos inventario
                if (modal_permisosUsuario[0].Activado == true) {
                    Muestra_BtnDian_PuntoDeVenta = true;
                } else {
                    Muestra_BtnDian_PuntoDeVenta = false;
                }
            } else {
                Muestra_BtnDian_PuntoDeVenta = false;
            }
        }).catch(function (data) {
            Muestra_BtnDian_PuntoDeVenta = false;
        });
    }

    // Abrir punto de venta
    function PuntoDeVenta_IrGestion() {
        // Cerrar modal
        $("#modal_SeleccionarCaja").hide();

        // Abrir Punto de venta
        $("#frmPuntoDeVenta").show();



        /** PESTAÑA GENERAL **/
        // Transacciones
        SrvTransacciones.TransaccionesPos().then(function (data) {
            ListaTransacciones = data;

            PuntoDeVenta_Transaccion = $("#PuntoDeVenta_Transaccion").dxLookup({
                tabIndex: PuntoDeVenta_TabIndex + 2,
                showClearButton: true,
                searchExpr: ["Codigo", "Descripcion"],
                placeholder: "",
                label: 'Transacción',
                useNativeScrolling: true,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                    title: "Transacciones"
                },
                itemTemplate: function (datos) {
                    try {
                        return datos["Codigo"] + ' - ' + datos["Descripcion"];
                    } catch (e) { }
                },
                dataSource: {
                    store: ListaTransacciones,
                },
                valueExpr: 'Codigo',
                displayExpr: function (item) {
                    if (!item) {
                        return '';
                    }

                    return `${item.Codigo} - ${item.Descripcion}`;
                },
                onValueChanged: function (e) {
                    // Obtener valor del campo
                    txt_hgi_PuntoDeVenta_Transaccion = e.value;


                    // Validar si el campo está vacío
                    if (txt_hgi_PuntoDeVenta_Transaccion == undefined || txt_hgi_PuntoDeVenta_Transaccion == '') {

                        // Limpiar documento
                        $("#lblPuntoDeVenta_UltimoDocumento").text('');
                        Set_PuntoDeVenta_Transaccion('');
                        txt_hgi_PuntoDeVenta_Documento = "";
                        $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: '' });
                        PuntoDeVenta_LimpiarDocumento();

                        // Agregar validación
                        $("#PuntoDeVenta_Transaccion").dxLookup({
                            // ...
                            validationMessagePosition: 'right'
                        }).dxValidator({
                            validationGroup: ValidarPuntoDeVenta,
                            validationRules: [{
                                type: "required",
                                message: "Debe seleccionar la transacción"
                            }]
                        });

                        $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: true });

                        // Enfocar Transacciones
                        setTimeout(function () {
                            PuntoDeVenta_Transaccion.focus();
                        }, 200);
                    } else {
                        // Limpiar formulario de gestión
                        //$('#txtPuntoDeVenta_Documento').val("");
                        $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: '' });
                        txt_hgi_PuntoDeVenta_Documento = "";
                        // Cargar configuración de la transacción
                        $scope.PuntoDeVenta_ObtenerConfiguracionTransaccion(txt_hgi_PuntoDeVenta_Transaccion);
                    }
                },
            }).dxLookup('instance');

            if (ListaTransacciones.length == 1) {
                txt_hgi_PuntoDeVenta_Transaccion = ListaTransacciones[0].Codigo;
                $("#PuntoDeVenta_Transaccion").dxLookup({ value: txt_hgi_PuntoDeVenta_Transaccion });
                //$scope.PuntoDeVenta_ObtenerConfiguracionTransaccion(txt_hgi_PuntoDeVenta_Transaccion);
            } else {
                PuntoDeVenta_Transaccion.focus();
            }

            if ($("#PuntoDeVenta_Transaccion").dxLookup("instance").option().value == null || $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().value == '') {
                $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: true });
            }
        });

    }

    // Botón Cancelar
    $("#PuntoDeVenta_ModalSeleccionarCaja_BtnCancelar").dxButton({
        text: "Cancelar",
        //type: "default",
        tabIndex: -1,
        onClick: function (e) {
            // Cerrar pestaña
            $('#TabsMenu .dx-item.dx-tab.dx-tab-selected .dx-icon-close').click();
        },
    });

    // Documento
    const PuntoDeVenta_Documento = $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({
        value: 0,
        //min: configuracion_transaccion_puntoventa.empresa_maneja_temporales ? undefined : 1,
        label: 'Documento',
        inputAttr: {
            'aria-label': 'Documento',
            style: "font-weight: bold; font-size: 14Px;",
        },
        buttons: [{
            name: 'txtPuntoDeVenta_DocumentoNew',
            location: 'after',
            options: {
                icon: 'todo',
                hint: "Consultar",
                width: 32,
                elementAttr: {
                    class: 'txtPuntoDeVenta_DocumentoNew_Class',
                    style: "background-color: #ededed;border-color: #ededed;margin-right: 1px;",
                },
                onClick() {
                    //passwordEditor.option('mode', passwordEditor.option('mode') === 'text' ? 'password' : 'text');

                    // Obtener ID del documento
                    txt_hgi_PuntoDeVenta_Documento = $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox("instance").option().value;

                    // Valiar si el documento está vacío
                    if (!txt_hgi_PuntoDeVenta_Documento) {
                        // Obtener index del campo actual
                        var indexCampo = $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox("instance").option().tabIndex;

                        // Enfocar campo Documento
                        //envia_foco_al_siguiente_campo(indexCampo);
                        PuntoDeVenta_Documento.focus();

                        return;
                    }

                    // Consultar documento
                    PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento);
                },
            },
        },
        {
            name: 'txtPuntoDeVenta_DocumentoNew_pause',
            location: 'after',
            options: {
                visible: false,
                icon: 'fas fa-pause-circle',
                hint: "Documento Pendiente",
                width: 32,
                elementAttr: {
                    class: 'txtPuntoDeVenta_DocumentoNew_Class text-danger',
                    style: "background-color: #ededed;border-color: #ededed;margin-right: 1px;",
                },
                onClick() {
                    SrvDocumentos.PausarDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion).then(function (resp) {
                        if (resp && resp.length > 0) {
                            txt_hgi_PuntoDeVenta_Documento = resp[0].IntDocumentoDisponible
                            PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento);

                            // Enfocar campo según configuraciones
                            if (configuracion_transaccion_puntoventa.crea_encabezado_doc == 1) {
                                setTimeout(function () {
                                    $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').focus();
                                }, 1000);
                            } else {
                                $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox("instance").focus()
                            }


                        } else {
                            LoadSwalConfirm4('warning', 'Notificación', 'No hay temporales disponibles', 'btn btn-warning', 'Aceptar', abrirMisTemporales);
                        }
                    });
                },
            },
        },
        {
            name: 'txtPuntoDeVenta_DocumentoNew_temp',
            location: 'after',
            options: {
                visible: false,
                icon: 'clock',
                hint: "Mis Temporales",
                width: 32,
                elementAttr: {
                    class: 'txtPuntoDeVenta_DocumentoNew_Class',
                    style: "background-color: #ededed;border-color: #ededed;margin-right: 3px;",
                },
                onClick() {
                    popup_misTemporales_puntoVenta.show();
                },
            },
        }],
        format: '#',
        onInput: function (data) {
            // Obtener valor del campo
            txt_hgi_PuntoDeVenta_Documento = data.value;

            // Desactivar botones de acción del documento si el campo está vacío
            if (txt_hgi_PuntodeVenta_idSeguridad != "" && txt_hgi_PuntodeVenta_idSeguridad != undefined) {

                $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({ disabled: true });
                $("#PuntoDeVenta_BtnPago").dxButton({ visible: false, disabled: true });
                $("#PuntoDeVenta_BtnAjuste").dxButton({ disabled: true });
                $("#PuntoDeVenta_GridProductos").dxDataGrid({
                    disabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                });
            }
        },
        onValueChanged: function (data) {
            // Obtener valor del campo
            txt_hgi_PuntoDeVenta_Documento = data.value;

            // Desactivar botones de acción del documento si el campo está vacío
            if (txt_hgi_PuntodeVenta_idSeguridad != "" && txt_hgi_PuntodeVenta_idSeguridad != undefined) {

                $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({ disabled: true });
                $("#PuntoDeVenta_BtnPago").dxButton({ visible: false, disabled: true });
                $("#PuntoDeVenta_BtnAjuste").dxButton({ disabled: true });
                $("#PuntoDeVenta_GridProductos").dxDataGrid({
                    disabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                });
            }
        },
        onKeyDown: function (data) {
            // Obtener evento
            let teclaPresionada = data.event.key;

            // Validar si presionaron la tecla Enter
            if (teclaPresionada == "Enter") {
                // Obtener ID del documento
                //txt_hgi_PuntoDeVenta_Documento = $("#txtPuntoDeVenta_Documento").val();
                txt_hgi_PuntoDeVenta_Documento = data.component._formattedValue;

                // Valiar si el documento está vacío
                if (!txt_hgi_PuntoDeVenta_Documento) {
                    // Obtener index del campo actual
                    var indexCampo = $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox("instance").option().tabIndex;

                    // Enfocar siguiente campo
                    envia_foco_al_siguiente_campo(indexCampo);
                    //PuntoDeVenta_Fecha.focus();

                    return;
                }

                ////Activamos el tab de General
                PuntoDeVenta_ActivarTabGeneral();

                // Consultar documento
                PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento);
            }

            // Al presionar F8 abrir modal Cargar documento
            if (teclaPresionada == "F8") {
                if (txt_hgi_PuntoDeVenta_Transaccion != "" && configuracion_transaccion_puntoventa.encabezado_carga_documento_F8) {
                    // Abrir modal
                    abrirModalNew('PuntoDeVenta_ModalCargarDocumento');

                    ///Actualiza_Maestro_PuntoDeVenta_ModalCargarDocumento_Transaccion(Datos_hgi_Documento_Transaccion);
                    //Set_PuntoDeVenta_ModalCargarDocumento_Transaccion(txt_hgi_PuntoDeVenta_Transaccion);

                    $('#PuntoDeVenta_ModalCargarDocumento_Transaccion').dxLookup({ value: txt_hgi_PuntoDeVenta_Transaccion });
                    imagen_de_carga = false;

                    // Consulta el último documento de la transacción
                    SrvTransacciones.ConsultarDocumentoConsecutivo(txt_hgi_PuntoDeVenta_Transaccion).then(function (ultimo_consecutivo) {
                        $("#PuntoDeVenta_ModalCargarDocumento_Documento").dxNumberBox({ value: ultimo_consecutivo, max: ultimo_consecutivo });
                        txt_hgi_PuntoDeVenta_Documento = ultimo_consecutivo;
                    });

                    // Enfocar campo Transacción del modal Cargar documento
                    var indexTransaccion = $("#PuntoDeVenta_ModalCargarDocumento_Transaccion").dxLookup("instance").option().tabIndex;
                    indexTransaccion = indexTransaccion - 1;
                    envia_foco_al_siguiente_campo(indexTransaccion);
                }
            }
        }
    }).dxNumberBox('instance');


    // Fecha del documento
    const PuntoDeVenta_Fecha = $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({
        //tabIndex: PuntoDeVenta_TabIndex + 5,
        value: txt_hgi_PuntodeVenta_fecha,
        dataType: "date",
        accessKey: "txtDocumento_Fecha",
        displayFormat: "yyyy-MM-dd",
        label: 'Fecha',
        onValueChanged: function (data) {
            if (revirtiendo) return;

            if (!Editar_Encabezado_PuntoDeVenta && data.event) {
                DevExpress.ui.notify("No tienes permiso para editar el encabezado", "warning", 2500);

                revirtiendo = true;
                data.component.option("value", data.previousValue);
                txt_hgi_PuntodeVenta_fecha = data.previousValue;
                revirtiendo = false;

                return;
            } else {
                revirtiendo = false;
                if (data.value == "") {
                    txt_hgi_PuntodeVenta_fecha = "";
                } else {
                    txt_hgi_PuntodeVenta_fecha = new Date(data.value).toDateString();
                    $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ min: txt_hgi_PuntodeVenta_fecha });
                }
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                //TeclaEnterDocumento_PuntoVenta("txtDocumento_Fecha");

                // Obtener index del campo anterior
                var indexCampo = $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox("instance").option().tabIndex;

                // Enfocar siguiente campo
                envia_foco_al_siguiente_campo(indexCampo);
            }
        }
    }).dxDateBox('instance');

    // Terceros
    CargarListaLookup("api/Terceros/Obtener?valida_permiso=false", "PuntoDeVenta_Tercero", "Terceros", "StrIdTercero", "StrNombre", PuntoDeVenta_TabIndex);
    const PuntoDeVenta_Tercero = $("#PuntoDeVenta_Tercero").dxLookup({
        //tabIndex: PuntoDeVenta_TabIndex + 6,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
            titleTemplate: function (container, options) {
                $("<div class='dx-toolbar-items-container' style='display:flex;justify-content: space-between; height: 26px'>")
                    .append(
                        $("<p style='font-size:18px;'>Terceros</p>")
                    )
                    .append(
                        //$("<p>Icono</p>")
                        $("<a style='display: inline-block; text-decoration: none; visibility:visible; margin: 2px 0px 0px 2px;'></a>").dxButton({
                            elementAttr: { title: "Crear Tercero" },
                            icon: "plus",
                            text: "",
                            type: "success",
                            onClick: function () {
                                const valorDigitado = $('.dx-overlay-wrapper .dx-searchbox .dx-texteditor-input').val().trim();

                                $("#PuntoDeVenta_Tercero").dxLookup("instance").close();
                                abrirModalNew("PuntoDeVenta_ModalCrearTerceros");
                                setTimeout(function () {
                                    $("#PuntoDeVenta_CrearTercero_Identificacion").dxTextBox("instance").focus()
                                    $("#PuntoDeVenta_CrearTercero_Identificacion").dxTextBox({ value: valorDigitado })
                                }, 200);
                                LimpiarCamposTercero();
                            }
                        })
                    )
                    .appendTo(container);
            }
        },
        onOpened: function (e) {
            setTimeout(function () {
                const input = $('.dx-overlay-content .dx-texteditor-input');
                input.off('keyup.enterDetector');
                input.on('keyup.enterDetector', function (ev) {

                    if (ev.key === "Enter") {

                        const valorDigitado = $(this).val().trim();

                        if (valorDigitado === "") {
                            $("#PuntoDeVenta_Tercero").dxLookup("instance").close();
                        }

                        const resultados = $('.dx-overlay-content .dx-list-item');
                        const hayCoincidencias = resultados.filter(function () {
                            return $(this).text().toLowerCase().includes(valorDigitado.toLowerCase());
                        }).length > 0;

                        if (!hayCoincidencias && valorDigitado !== "") {
                            $("#PuntoDeVenta_Tercero").dxLookup("instance").close();
                            setTimeout(function () {
                                LoadSwalConfirm('warning', 'Tercero no encontrado', '¿Desea crear el tercero con número: ' + valorDigitado + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CrearTerceroDocPV, valorDigitado);
                            }, 200);
                        }
                    }
                });
            }, 200);

        },
        onClosed: function (e) {
            const input = $('.dx-overlay-content .dx-texteditor-input');
            input.off('keyup.enterDetector');

            if (txt_hgi_PuntoDeVenta_Tercero != undefined && txt_hgi_PuntoDeVenta_Tercero != '' && txt_hgi_PuntoDeVenta_Tercero != null) {
                var indexCampo = $("#PuntoDeVenta_Tercero").dxLookup("instance").option().tabIndex;
                envia_foco_al_siguiente_campo(indexCampo);
            }

        },
        label: 'Tercero',
        onValueChanged: function (e) {
            if (revirtiendo) return;

            if (!Editar_Encabezado_PuntoDeVenta && e.event) {
                DevExpress.ui.notify("No tienes permiso para editar el encabezado", "warning", 2500);

                revirtiendo = true;
                e.component.option("value", e.previousValue);
                txt_hgi_PuntoDeVenta_Tercero = e.previousValue;
                revirtiendo = false;

                return;
            } else {
                revirtiendo = false;

                // Obtener valor del campo
                txt_hgi_PuntoDeVenta_Tercero = e.value;

                // Obtener index del campo
                var indexCampo = $("#PuntoDeVenta_Tercero").dxLookup("instance").option().tabIndex;

                if (txt_hgi_PuntoDeVenta_Tercero == undefined || txt_hgi_PuntoDeVenta_Tercero == '' || txt_hgi_PuntoDeVenta_Tercero == null) {
                    // Agregar validación
                    $("#PuntoDeVenta_Tercero").dxLookup({
                        // ...
                        validationMessagePosition: 'right'
                    }).dxValidator({
                        validationGroup: ValidarPuntoDeVenta,
                        validationRules: [{
                            type: "required",
                            message: "Debe seleccionar el tercero"
                        }]
                    });

                    // Enfocar Tercero
                    envia_foco_al_siguiente_campo(indexCampo - 1);
                }
            }
        },
    });

    $rootScope.CrearTerceroDocPV = function (valorDigitado) {
        abrirModalNew("PuntoDeVenta_ModalCrearTerceros");
        setTimeout(function () {
            $("#PuntoDeVenta_CrearTercero_Identificacion").dxTextBox("instance").focus()
            $("#PuntoDeVenta_CrearTercero_Identificacion").dxTextBox({ value: valorDigitado })
        }, 500);
        LimpiarCamposTercero();
    }


    // Cargar lista Terceros RefCia
    var listaLookupTerceroRefCia = CargarListaLookup("api/Terceros/Obtener?valida_permiso=false", "PuntoDeVenta_Tercero_RefCia", "Terceros", "StrIdTercero", "StrNombre");
    var listaDocumentoTerceroRefCia = $("#PuntoDeVenta_Tercero_RefCia").dxLookup({
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Tercero RefCia',
        onValueChanged: function (e) {
            if (revirtiendo) return;

            if (!Editar_Encabezado_PuntoDeVenta && e.event) {
                DevExpress.ui.notify("No tienes permiso para editar el encabezado", "warning", 2500);

                revirtiendo = true;
                e.component.option("value", e.previousValue);
                txt_hgi_PuntoDeVenta_Tercero_RefCia = e.previousValue;
                revirtiendo = false;

                return;
            } else {
                revirtiendo = false;
                // A function that is executed after slecct is changed.
                txt_hgi_PuntoDeVenta_Tercero_RefCia = e.value;
                var index = $("#PuntoDeVenta_Tercero_RefCia").dxLookup("instance").option().tabIndex;

                if (txt_hgi_PuntoDeVenta_Tercero_RefCia == undefined || txt_hgi_PuntoDeVenta_Tercero_RefCia == '') {
                    // Agregar validación
                    $("#PuntoDeVenta_Tercero_RefCia").dxLookup({
                        // ...
                        validationMessagePosition: 'right'
                    }).dxValidator({
                        validationGroup: ValidarPuntoDeVenta,
                        validationRules: [{
                            type: "required",
                            message: "Debe seleccionar el tercero refcia"
                        }]
                    });
                } else {
                    $scope.TeclaEnterDocumentoTercerosCtrl(txt_hgi_PuntoDeVenta_Tercero_RefCia);
                }

                // Enfocar siguiente campo			
                envia_foco_al_siguiente_campo(index);
            }
        },
    });







    // Vendedores
    CargarListaLookup("api/Vendedores/ObtenerLista?valida_permiso=false", "PuntoDeVenta_Vendedor", "Vendedores", "StrIdVendedor", "StrNombre", PuntoDeVenta_TabIndex);
    const PuntoDeVenta_Vendedor = $("#PuntoDeVenta_Vendedor").dxLookup({
        //tabIndex: PuntoDeVenta_TabIndex + 7,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Vendedor',
        onValueChanged: function (e) {
            if (revirtiendo) return;

            if (!Editar_Encabezado_PuntoDeVenta && e.event) {
                DevExpress.ui.notify("No tienes permiso para editar el encabezado", "warning", 2500);

                revirtiendo = true;
                e.component.option("value", e.previousValue);
                txt_hgi_PuntoDeVenta_Vendedor = e.previousValue;
                revirtiendo = false;

                return;
            } else {
                revirtiendo = false;
                // A function that is executed after slecct is changed.
                txt_hgi_PuntoDeVenta_Vendedor = e.value;
                var index = $("#PuntoDeVenta_Vendedor").dxLookup("instance").option().tabIndex;

                if (txt_hgi_PuntoDeVenta_Vendedor == undefined || txt_hgi_PuntoDeVenta_Vendedor == '') {

                    // Agregar validación
                    $("#PuntoDeVenta_Vendedor").dxLookup({
                        // ...
                        validationMessagePosition: 'right'
                    }).dxValidator({
                        validationGroup: ValidarPuntoDeVenta,
                        validationRules: [{
                            type: "required",
                            message: "Debe seleccionar el vendedor"
                        }]
                    });

                    // Enfocar Vendedor
                    PuntoDeVenta_Vendedor.focus();
                }
            }
        },
    });

    // Bodegas
    CargarListaLookup("api/Bodegas/ObtenerLista?valida_permiso=false", "PuntoDeVenta_Bodega", "Bodegas", "IntIdBodega", "StrBodega", PuntoDeVenta_TabIndex);
    const PuntoDeVenta_Bodega = $("#PuntoDeVenta_Bodega").dxLookup({
        //tabIndex: PuntoDeVenta_TabIndex + 8,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Bodega',
        onValueChanged: function (e) {
            if (revirtiendo) return;

            if (!Editar_Encabezado_PuntoDeVenta && e.event) {
                DevExpress.ui.notify("No tienes permiso para editar el encabezado", "warning", 2500);

                revirtiendo = true;
                e.component.option("value", e.previousValue);
                txt_hgi_PuntoDeVenta_Bodega = e.previousValue;
                revirtiendo = false;

                return;
            } else {
                revirtiendo = false;
                // Obtener valor del campo
                txt_hgi_PuntoDeVenta_Bodega = e.value;

                // Obtener index del campo
                var index = $("#PuntoDeVenta_Bodega").dxLookup("instance").option().tabIndex;

                if (txt_hgi_PuntoDeVenta_Bodega == undefined || txt_hgi_PuntoDeVenta_Bodega == '') {
                    // Agregar validación
                    $("#PuntoDeVenta_Bodega").dxLookup({
                        // ...
                        validationMessagePosition: 'right'
                    }).dxValidator({
                        validationGroup: ValidarPuntoDeVenta,
                        validationRules: [{
                            type: "required",
                            message: "Debe seleccionar la bodega"
                        }]
                    });

                    // Enfocar Bodega
                    PuntoDeVenta_Bodega.focus();
                }
            }
        },
    });

    // Parámetros 1
    CargarListaLookup("api/DocParametro1/ConsultarNew?valida_permiso=false", "PuntoDeVenta_Parametro1", "Parámetros", "StrIdCodigo", "StrDescripcion", PuntoDeVenta_TabIndex);
    const PuntoDeVenta_Parametro1 = $("#PuntoDeVenta_Parametro1").dxLookup({
        //tabIndex: PuntoDeVenta_TabIndex + 9,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Parámetro 1',
        onValueChanged: function (e) {
            if (revirtiendo) return;

            if (!Editar_Encabezado_PuntoDeVenta && e.event) {
                DevExpress.ui.notify("No tienes permiso para editar el encabezado", "warning", 2500);

                revirtiendo = true;
                e.component.option("value", e.previousValue);
                txt_hgi_PuntoDeVenta_Parametro1 = e.previousValue;
                revirtiendo = false;

                return;
            } else {
                revirtiendo = false;
                // A function that is executed after slecct is changed.
                txt_hgi_PuntoDeVenta_Parametro1 = e.value;
                var index = $("#PuntoDeVenta_Parametro1").dxLookup("instance").option().tabIndex;

                if (txt_hgi_PuntoDeVenta_Parametro1 == undefined || txt_hgi_PuntoDeVenta_Parametro1 == '' || txt_hgi_PuntoDeVenta_Parametro1 == null) {
                    // Agregar validación
                    $("#PuntoDeVenta_Parametro1").dxLookup({}).dxValidator({
                        validationGroup: ValidarPuntoDeVenta,
                        validationRules: [{
                            type: "required",
                            message: "Campo requerido."
                        }]
                    });

                    // Enfocar campo actual
                    PuntoDeVenta_Parametro1.focus();
                }
            }
        },
    });

    // Transacciones Referencia
    CargarListaLookupCD("api/Transacciones/ObtenerLista?valida_permiso=false", "PuntoDeVenta_transaccion_ref", "Transacción de referencia", "IntIdTransaccion", "StrDescripcion", PuntoDeVenta_TabIndex);
    var PuntoDeVenta_TransaccionR = $("#PuntoDeVenta_transaccion_ref").dxLookup({
        //tabIndex: 8,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Transacción de referencia',
        onValueChanged: function (e) {
            if (revirtiendo) return;

            if (!Editar_Encabezado_PuntoDeVenta && e.event) {
                DevExpress.ui.notify("No tienes permiso para editar el encabezado", "warning", 2500);

                revirtiendo = true;
                e.component.option("value", e.previousValue);
                txt_hgi_PuntoDeVenta_transaccion_ref = e.previousValue;
                revirtiendo = false;

                return;
            } else {
                revirtiendo = false;
                // A function that is executed after slecct is changed.
                txt_hgi_PuntoDeVenta_transaccion_ref = e.value;
                var index = $("#PuntoDeVenta_transaccion_ref").dxLookup("instance").option().tabIndex;

                if (txt_hgi_PuntoDeVenta_transaccion_ref == undefined || txt_hgi_PuntoDeVenta_transaccion_ref == '') {
                    // Agregar validación
                    $("#PuntoDeVenta_transaccion_ref").dxLookup({
                        // ...
                        validationMessagePosition: 'right'
                    }).dxValidator({
                        validationGroup: ValidarPuntoDeVenta,
                        validationRules: [{
                            type: "required",
                            message: "Debe seleccionar la transacción de referencia"
                        }]
                    });

                    // Enfocar Transacción de Referencia
                    PuntoDeVenta_TransaccionR.focus();
                }
            }
        },
    });


    // Documento Referencia
    $("#PuntoDeVenta_documento_ref").dxNumberBox({
        value: 0,
        //tabIndex: PuntoDeVenta_TabIndex + 9,
        accessKey: "PuntoDeVenta_documento_ref",
        inputAttr: {
            style: "text-align: right;",
        },
        label: 'Documento de referencia',
        onValueChanged: function (data) {
            if (revirtiendo) return;

            if (!Editar_Encabezado_PuntoDeVenta && data.event) {
                DevExpress.ui.notify("No tienes permiso para editar el encabezado", "warning", 2500);

                revirtiendo = true;
                data.component.option("value", data.previousValue);
                txt_hgi_PuntoDeVenta_transaccion_ref = data.previousValue;
                revirtiendo = false;

                return;
            } else {
                revirtiendo = false;
                txt_hgi_PuntodeVenta_DocRef = data.value;
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                setTimeout(function () {
                    let docRef = data.component.option("value");
                    imagen_de_carga = false;
                    if (txt_hgi_PuntoDeVenta_Transaccion) {
                        SrvDocumentos.ValidarDocRefPOS(txt_hgi_PuntoDeVenta_transaccion_ref, docRef, txt_hgi_PuntoDeVenta_Transaccion, configuracion_transaccion_puntoventa.tipo_documento, configuracion_transaccion_puntoventa.transaccion_referencia, txt_hgi_PuntoDeVenta_Tercero).then(function (resp) {
                            imagen_de_carga = true;

                            if (resp == "OK") {
                                TeclaEnterDocumento_PuntoVenta("PuntoDeVenta_documento_ref");
                            } else if (resp == "No existe") {
                                LoadSwalConfirm('warning', 'Notificación', '¿Documento no existe desea crearlo?', 'btn btn-warning', 'Aceptar', 'btn btn-light', 'Cancelar', CrearDocRef);
                            } else {
                                data.event.preventDefault();
                                LoadSwalBasic('warning', 'Notificación', resp, 'btn btn-warning', 'Aceptar');
                                $("#PuntoDeVenta_documento_ref").dxNumberBox("instance").focus()
                            }

                        });
                    } else {
                        DevExpress.ui.notify("Debe seleccionar la transacción para poder ejecutar el proceso", 'error', 3000);
                    }

                }, 10);

            }
        },
        buttons: [{
            name: 'PuntoDeVenta_documento_ref',
            location: 'after',
            options: {
                icon: 'arrowdown',
                width: 32,
                hint: "Descargar detalle documento referencia",
                elementAttr: {
                    style: ($rootScope.Edicion > 1) ? "background-color: #ededed;border-color: #ededed;margin-right: 3px;" : "display: none!important;",
                },
                onClick() {
                    if (txt_hgi_PuntoDeVenta_Transaccion) {
                        if (txt_hgi_PuntodeVenta_DocRef != null && txt_hgi_PuntoDeVenta_transaccion_ref) {
                            imagen_de_carga = false;
                            SrvDocumentos.ValidarDocRefPOS(txt_hgi_PuntoDeVenta_transaccion_ref, txt_hgi_PuntodeVenta_DocRef, txt_hgi_PuntoDeVenta_Transaccion, configuracion_transaccion_puntoventa.tipo_documento, configuracion_transaccion_puntoventa.transaccion_referencia, txt_hgi_PuntoDeVenta_Tercero).then(function (resp) {
                                imagen_de_carga = true;
                                if (resp == "OK") {
                                    var data_nota_credito = { documento_ref: txt_hgi_PuntodeVenta_DocRef, transaccion_ref: txt_hgi_PuntoDeVenta_transaccion_ref }
                                    LoadSwalConfirm('warning', 'Notificación', '¿Desea cargar el detalle del documento ' + txt_hgi_PuntoDeVenta_transaccion_ref + ' - ' + txt_hgi_PuntodeVenta_DocRef + '?', 'btn btn-warning', 'Aceptar', 'btn btn-light', 'Cancelar', CargarDetalleNotaCredito, data_nota_credito);
                                } else if (resp == "No existe") {
                                    LoadSwalConfirm('warning', 'Notificación', '¿Documento no existe desea crearlo?', 'btn btn-warning', 'Aceptar', 'btn btn-light', 'Cancelar', CrearDocRef);
                                } else {
                                    LoadSwalBasic('warning', 'Notificación', resp, 'btn btn-warning', 'Aceptar');
                                    $("#PuntoDeVenta_documento_ref").dxNumberBox("instance").focus();
                                }

                            });
                        } else {
                            DevExpress.ui.notify("Debe seleccionar Transacción y Documento referencia para poder descargar el detalle.", 'error', 3000);
                        }
                    } else {
                        DevExpress.ui.notify("Debe seleccionar la transacción para poder ejecutar el proceso", 'error', 3000);
                    }
                },
            },
        }],
    }).dxValidator({
        validationGroup: ValidarPuntoDeVenta,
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

    function CrearDocRef() {

        var ObjDocumento = ({
            IntDocumento: txt_hgi_PuntodeVenta_DocRef,
            IntTransaccion: txt_hgi_PuntoDeVenta_transaccion_ref,
            StrTercero: txt_hgi_PuntoDeVenta_Tercero,
            StrDVendedor: txt_hgi_PuntoDeVenta_Vendedor,
            IntTranAux: 0,
            IntDocRef: 0,
            DatFecha: txt_hgi_PuntodeVenta_fecha,
            DatVencimiento: txt_hgi_PuntodeVenta_fecha_vence,
            IntBodega: txt_hgi_PuntoDeVenta_Bodega,
            IntCartera: ($("#PuntoDeVenta_Cartera").dxCheckBox("instance").option().value) ? 1 : 0,
            IntTurno: puntoDeVenta_turnoCaja,
            IntCaja: Datos_PuntoDeVenta_StrIdCaja,
        });

        SrvDocumentos.GuardarPOS(ObjDocumento, false).then(function () {
            DevExpress.ui.notify("Documento creado con exito", 'success', 3000);
        });

    }

    function CargarDetalleNotaCredito(data) {

        var ObjDocumento = ({
            IdSeguridad: txt_hgi_PuntodeVenta_idSeguridad,
            IntDocumento: txt_hgi_PuntoDeVenta_Documento,
            IntTransaccion: txt_hgi_PuntoDeVenta_Transaccion,
            StrTercero: txt_hgi_PuntoDeVenta_Tercero,
            StrTerceroAux: txt_hgi_PuntoDeVenta_Tercero_RefCia,
            StrDVendedor: txt_hgi_PuntoDeVenta_Vendedor,
            StrParametroDoc: txt_hgi_PuntoDeVenta_Parametro1,
            IntTranAux: txt_hgi_PuntoDeVenta_transaccion_ref,
            IntDocRef: txt_hgi_PuntodeVenta_DocRef,
            DatFecha: txt_hgi_PuntodeVenta_fecha,
            DatVencimiento: txt_hgi_PuntodeVenta_fecha_vence,
            StrPlazo: txt_hgi_PuntodeVenta_Plazo,
            IntPorDescuento: txt_hgi_PuntodeVenta_Descuento,
            StrMoneda: txt_hgi_PuntoDeVenta_Moneda,
            IntConceptoNotasDian: txt_hgi_PuntoDeVenta_NotasDIAN,
            StrFormaDePagoDian: txt_hgi_PuntoDeVenta_FormasPagoDIAN,
            StrConceptoDocAdicional: txt_hgi_PuntoDeVenta_CptoDocAdicional,
            DatFecha1: txt_hgi_PuntodeVenta_fecha1,
            DatFecha2: txt_hgi_PuntodeVenta_fecha2,
            DatFecha3: txt_hgi_PuntodeVenta_fecha3,
            DatFecha4: txt_hgi_PuntodeVenta_fecha4,
            StrObservaciones: txt_hgi_PuntodeVenta_observaciones,
            StrReferencia1: txt_hgi_Documento_Referencia1,
            IntBodega: txt_hgi_PuntoDeVenta_Bodega,
            IntBodegaDes: txt_hgi_PuntoDeVenta_Bodega_D,
            IntPedido: txt_hgi_PuntoDeVenta_Pedido,
            IntCartera: ($("#PuntoDeVenta_Cartera").dxCheckBox("instance").option().value) ? 1 : 0,
            StrSucursal: txt_hgi_PuntoDeVenta_Sucursal,
            StrCCosto: txt_hgi_PuntoDeVenta_Ccosto,
            StrSubCCosto: txt_hgi_PuntoDeVenta_SubCcosto,
            IntTotalesManual: txt_hgi_PuntodeVenta_totales_manuales,
            StrClase: txt_hgi_PuntoDeVenta_CboDocumentoClase,
            IntTurno: puntoDeVenta_turnoCaja,
            IntCaja: Datos_PuntoDeVenta_StrIdCaja,
            IntPuntos: txt_hgi_PuntodeVenta_puntos
        });

        if (txt_hgi_PuntodeVenta_idSeguridad == "" || txt_hgi_PuntodeVenta_idSeguridad == undefined) {
            $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: true });
            SrvDocumentos.GuardarPOS(ObjDocumento, true).then(function (res_g) {
                $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: res_g.IntDocumento });
                txt_hgi_PuntoDeVenta_Documento = res_g.IntDocumento;
                SrvDocumentos.CargarNotaCreditoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento, txt_hgi_PuntoDeVenta_Tercero, data.transaccion_ref, data.documento_ref, Datos_PuntoDeVenta_StrIdCaja).then(function (resp) {
                    $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: resp.inactivar_btnimprimir });
                    $("#PuntoDeVenta_BtnPago").dxButton({ visible: resp.habilitar_btnpago, disabled: !resp.habilitar_btnpago });

                    if (resp.facturae.IntEstado == 0) {
                        $("#PuntoDeVenta_BtnDian").dxDropDownButton({
                            items: opciones_btndian2,
                            disabled: !resp.habilitar_btndian
                        });
                    } else {
                        $("#PuntoDeVenta_BtnDian").dxDropDownButton({
                            items: opciones_btndian,
                            visible: Muestra_BtnDian_PuntoDeVenta,
                            disabled: false
                        });
                    }
                    try {
                        LlenarEncabezado_Documento_PuntoVenta(resp)
                        ConsultarDetalleProductos_PuntoVenta(resp)
                    } catch (e) { }
                })
            }).catch(function (data) {
                $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: false });
            });
        } else {
            if (txt_hgi_PuntoDeVenta_Documento == "" || txt_hgi_PuntoDeVenta_Documento == undefined) {
                DevExpress.ui.notify("Documento invalido", 'error', 6000);
            } else {
                $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: true });
                SrvDocumentos.EditarPOS(ObjDocumento).then(function () {
                    SrvDocumentos.CargarNotaCreditoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento, txt_hgi_PuntoDeVenta_Tercero, data.transaccion_ref, data.documento_ref, Datos_PuntoDeVenta_StrIdCaja).then(function (resp) {
                        $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: resp.inactivar_btnimprimir });
                        $("#PuntoDeVenta_BtnPago").dxButton({ visible: resp.habilitar_btnpago, disabled: !resp.habilitar_btnpago });

                        if (resp.facturae.IntEstado == 0) {
                            $("#PuntoDeVenta_BtnDian").dxDropDownButton({
                                items: opciones_btndian2,
                                disabled: !resp.habilitar_btndian
                            });
                        } else {
                            $("#PuntoDeVenta_BtnDian").dxDropDownButton({
                                items: opciones_btndian,
                                visible: Muestra_BtnDian_PuntoDeVenta,
                                disabled: false
                            });
                        }

                        try {
                            LlenarEncabezado_Documento_PuntoVenta(resp)
                            ConsultarDetalleProductos_PuntoVenta(resp)
                        } catch (e) { }
                    })
                }).catch(function (data) {
                    $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: false });
                });
            }
        }
    }


    // Cartera
    $("#PuntoDeVenta_Cartera").dxCheckBox({
        value: false,
        //tabIndex: PuntoDeVenta_TabIndex + 11,
        accessKey: "PuntoDeVenta_Cartera",
        text: 'Cartera',
        iconSize: 20,
        onKeyDown: function (data) {
            if (data.key == "Enter") {
                TeclaEnterDocumento_PuntoVenta("PuntoDeVenta_Cartera");
            }
        },
        onValueChanged: function (e) {
            if (revirtiendo) return;

            if (!Editar_Encabezado_PuntoDeVenta && e.event) {
                DevExpress.ui.notify("No tienes permiso para editar el encabezado", "warning", 2500);

                revirtiendo = true;
                e.component.option("value", e.previousValue);
                revirtiendo = false;

                return;
            } else {
                revirtiendo = false;
                PuntoDeVenta_OrdenarIndexCampos();
                $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ visible: e.value })
            }
        }
    });

    // Fecha de vencimiento	
    $("#PuntoDeVenta_Fecha_Vence").dxDateBox({
        //tabIndex: PuntoDeVenta_TabIndex + 12,
        value: txt_hgi_PuntodeVenta_fecha_vence,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        accessKey: "PuntoDeVenta_Fecha_Vence",
        label: 'Fecha de vencimiento',
        onValueChanged: function (data) {
            if (revirtiendo) return;

            if (!Editar_Encabezado_PuntoDeVenta && data.event) {
                DevExpress.ui.notify("No tienes permiso para editar el encabezado", "warning", 2500);

                revirtiendo = true;
                data.component.option("value", data.previousValue);
                txt_hgi_PuntodeVenta_fecha_vence = data.previousValue;
                revirtiendo = false;

                return;
            } else {
                revirtiendo = false;
                if (data.value == "" || data.value == null) {
                    txt_hgi_PuntodeVenta_fecha_vence = null;
                    $("#txtDocumento_Plazo").dxNumberBox({ value: 0 });
                } else {
                    txt_hgi_PuntodeVenta_fecha_vence = new Date(data.value).toDateString();
                    $("#txtDocumento_Plazo").dxNumberBox({ value: dateDiff(txt_hgi_PuntodeVenta_fecha_vence, txt_hgi_PuntodeVenta_fecha) });
                }
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento_PuntoVenta("PuntoDeVenta_Fecha_Vence");
            }
        }
    }).dxValidator({
        validationGroup: ValidarPuntoDeVenta,
    });

    // Descuento
    $("#PuntoDeVenta_Descuento").dxNumberBox({
        value: 0,
        //tabIndex: PuntoDeVenta_TabIndex + 13,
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
        accessKey: "PuntoDeVenta_Descuento",
        onValueChanged: function (data) {
            if (revirtiendo) return;

            if (!Editar_Encabezado_PuntoDeVenta && data.event) {
                DevExpress.ui.notify("No tienes permiso para editar el encabezado", "warning", 2500);

                revirtiendo = true;
                data.component.option("value", data.previousValue);
                txt_hgi_PuntodeVenta_Descuento = data.previousValue;
                revirtiendo = false;

                return;
            } else {
                revirtiendo = false;
                txt_hgi_PuntodeVenta_Descuento = data.value;
            }
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                //TeclaEnterDocumento_PuntoVenta("PuntoDeVenta_Descuento");

                // Obtener index campo
                var indexCampo = $("#PuntoDeVenta_Descuento").dxNumberBox("instance").option().tabIndex;

                // Enfocar siguiente campo
                envia_foco_al_siguiente_campo(indexCampo);
            }
        }
    }).dxValidator({
        validationGroup: ValidarPuntoDeVenta,
        validationRules: [{
            type: "range",
            max: 1,
            min: 0,
            message: "Porcentaje de descuento fuera de rango"
        }]
    });

    /// PESTAÑA UBICACIÓN
    // Notas DIAN
    CargarListaLookup("", "PuntoDeVenta_NotasDIAN", "Notas DIAN", "Codigo", "Descripcion", PuntoDeVenta_TabIndex);
    $("#PuntoDeVenta_NotasDIAN").dxLookup({
        //tabIndex: 19,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Notas DIAN',
        onValueChanged: function (e) {
            if (revirtiendo) return;

            if (!Editar_Encabezado_PuntoDeVenta && e.event) {
                DevExpress.ui.notify("No tienes permiso para editar el encabezado", "warning", 2500);

                revirtiendo = true;
                e.component.option("value", e.previousValue);
                txt_hgi_PuntoDeVenta_NotasDIAN = e.previousValue;
                revirtiendo = false;

                return;
            } else {
                revirtiendo = false;
                // A function that is executed after slecct is changed.
                txt_hgi_PuntoDeVenta_NotasDIAN = e.value;
                var index = $("#PuntoDeVenta_NotasDIAN").dxLookup("instance").option().tabIndex;

                if (txt_hgi_PuntoDeVenta_NotasDIAN == undefined || txt_hgi_PuntoDeVenta_NotasDIAN == '') {
                    $("#PuntoDeVenta_NotasDIAN").dxLookup("instance").focus();
                }
            }
        },
    }).dxValidator({
        validationGroup: ValidarPuntoDeVenta,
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
        if (configuracion_transaccion_puntoventa.notas_dian) {
            var valor_notas_dian = $("#PuntoDeVenta_NotasDIAN").dxLookup("instance").option().value;
            if (valor_notas_dian == '' || valor_notas_dian == null || valor_notas_dian == undefined) {
                return true;
            } else {
                return false;
            }
        } else {
            return false;
        }
    }

    // Formas de pago
    var PuntoDeVenta_FormaPago = CargarListaLookup("api/FEListasApi/ConsultarListaNew?codigo_lista=2", "PuntoDeVenta_FormasPagoDIAN", "Formas de pago DIAN", "CodigoItem", "DescripcionItem", 10);
    PuntoDeVenta_FormaPago = $("#PuntoDeVenta_FormasPagoDIAN").dxLookup({
        //tabIndex: PuntoDeVenta_TabIndex + 14,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Forma de pago',
        onValueChanged: function (e) {
            if (revirtiendo) return;

            if (!Editar_Encabezado_PuntoDeVenta && e.event) {
                DevExpress.ui.notify("No tienes permiso para editar el encabezado", "warning", 2500);

                revirtiendo = true;
                e.component.option("value", e.previousValue);
                txt_hgi_PuntoDeVenta_FormasPagoDIAN = e.previousValue;
                revirtiendo = false;

                return;
            } else {
                revirtiendo = false;
                // Obtener valor campo
                txt_hgi_PuntoDeVenta_FormasPagoDIAN = e.value;

                // Validar si el campo está vacío
                if (txt_hgi_PuntoDeVenta_FormasPagoDIAN === null || txt_hgi_PuntoDeVenta_FormasPagoDIAN === '') {
                    // Agregar validación
                    $("#PuntoDeVenta_FormasPagoDIAN").dxLookup({}).dxValidator({
                        validationGroup: ValidarPuntoDeVenta,
                        validationRules: [{
                            type: "required",
                            message: "Debe seleccionar una forma de pago"
                        }]
                    });

                    // Enfocar Formaas de Pago
                    PuntoDeVenta_FormaPago.focus();
                }
            }
        },
        onClosed: function (e) {
            // Obtener index campo
            var indexCampo = $("#PuntoDeVenta_FormasPagoDIAN").dxLookup("instance").option().tabIndex;

            $scope.TeclaEnterDocumentoFormasPagoDIANCtrl(txt_hgi_PuntoDeVenta_FormasPagoDIAN);

            // Enfocar siguiente campo
            envia_foco_al_siguiente_campo(indexCampo);
        }
    });

    $(' #PuntoDeVenta_BtnNuevoDocumento, #PuntoDeVenta_BtnEliminarDocumento, #PuntoDeVenta_BtnImprimirDocumento, #PuntoDeVenta_BtnGuardarDocumento, #PuntoDeVenta_BtnDian, #PuntoDeVenta_BtnPago, #PuntoDeVenta_BtnAjuste, #PuntoDeVenta_BtnDetalleTotales, #PuntoDeVenta_BtnSalir, #BtnPuntoDeVenta_Movimientos, #BtnPuntoDeVenta_ConsultaProd, #BtnPuntoDeVenta_EstadoCaja, #BtnPuntoDeVenta_RetiroParcial, #BtnPuntoDeVenta_CerrarCaja').on('pointerdown', (ev) => {
        sessionStorage.removeItem("Token_add");
        limpiarFila_PuntoDeVentaCaptura();
    });

    //Detalle documento			
    function ConsultarCargaProductos_PuntoVenta(data) {
        $("#PuntoDeVenta_GridProductos").dxDataGrid({
            dataSource: {
                store: detalle_en_blanco.detalles,
                reshapeOnPush: true
            },
            disabled: !data.habilitar_documento,
            keyExpr: 'IdSeguridad',
            height: 'auto',
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: false,
            headerFilter: {
                visible: false
            },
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
                    prod_maneja_lote_pv = true;
                } else {
                    if (e.prevColumnIndex != e.newColumnIndex) {
                        if (dataField == 'StrProducto') {
                            $rootScope.validaExistencia_PuntoVenta(valor, registro_actual, false);
                        } else if (dataField == 'StrLote' || dataField == 'StrTalla' || dataField == 'StrColor') {
                            $rootScope.validaExistenciaLotes_PuntoVenta(valor, registro_actual, valorlote, valortalla, valorcolor, true);
                        }
                    }
                }
            },
            onContentReady: function (e) {
                limpiarFila_PuntoDeVentaCaptura(data.nuevo_doc)

                $("input[type=text]").focus(function () {
                    this.select();
                });
                //Texto seleccionado al tener Foco
                $("input[type=number]").focus(function () {
                    this.select();
                });
                $('#PuntoDeVenta_GridProductos tr td').keydown(function (data) {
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

                    if (data.key === "Escape") {
                        sessionStorage.removeItem("Token_add");
                        data.preventDefault();

                        //const tdElement = $(this);
                        //const trElement = tdElement.closest("tr");
                        //const rowIndex = trElement.index();

                        //const rowData = $("#PuntoDeVenta_GridProductos").dxDataGrid("instance").getVisibleRows()[rowIndex].data;

                        //if (!rowData.IdSeguridad || rowData.IdSeguridad === "") {
                        limpiarFila_PuntoDeVenta(0);
                        //}
                    }
                    if (data.key == 'F1') {
                        data.preventDefault();
                        popup_leer_ticket_puntoVenta.show();
                    }
                });
            },
            //onCellPrepared: function (e) {
            //    if (e.rowType === "data" && e.column.dataField === "IntValorTotal") {
            //        e.cellElement.addClass("columna-valor-azul");
            //    }
            //},
            allowColumnResizing: false,
            columns: [
                //Consecutivo
                {
                    caption: "ID",
                    width: 60,
                    visible: true,
                    allowFiltering: false,
                    allowSorting: false,
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        if (!options.row.isNewRow) {
                            // Mostrar consecutivo
                            $('<span>0</span>').appendTo(container);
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
                            .append($('<hidden  id="txtIdSeguridad_1">' + options.data.IdSeguridad + '</hidden>'))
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

                        Documento_Indice_PuntoVenta++;
                        $('<div id="txtPuntoDeVenta_Detalle_Producto_1"></div>').dxTextBox({
                            value: options.data.StrProducto,
                            name: "txtPuntoDeVenta_Detalle_Producto_1",
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Producto_cursor_1",
                            },
                            tabIndex: -1235,
                            accessKey: "codigo_producto",
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_cantidad_decimales
                            },
                            onValueChanged: function (data) {
                                if (data.previousValue != "") {
                                    $("#txtPuntoDeVenta_Detalle_Boton_1").dxButton({ disabled: true })
                                }

                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrProducto = $("#txtPuntoDeVenta_Detalle_Producto_cursor_1").val();
                                ValidarCodigo_PuntoVenta(indice, detalle.StrProducto);
                                if ($('#txtPuntoDeVenta_Detalle_Descripcion_1').text() != "") {
                                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                                }
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.StrProducto;
                                var index = options.row.rowIndex + 1;

                                if (valor != '' && (registro_anterior != registro_actual)) {
                                    registro_anterior = index;
                                    registro_actual = index;
                                    $rootScope.validaExistencia_PuntoVenta(valor, index, true);
                                }
                            },
                            //onFocusOut: function (data) {
                            //    if ($('#txtPuntoDeVenta_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == "" || $('#txtPuntoDeVenta_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == undefined) {
                            //        ValidarCodigo_PuntoVenta(options.row.rowIndex + 1, detalle.StrProducto);
                            //    }
                            //},
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {

                                    indice = options.row.rowIndex + 1;
                                    detalle = options.data;
                                    detalle.StrProducto = $("#txtPuntoDeVenta_Detalle_Producto_cursor_1").val();
                                    ValidarCodigo_PuntoVenta(indice, detalle.StrProducto);
                                }

                                //**********************************************************************************************************************

                                if (data.event.key == "F4") {
                                    detalle = options.data;
                                    documento_detalle_activo_PuntoVenta = options.data;
                                    PuntoDeVenta_AbrirModalDocumentoDetalleProductos(options.row.rowIndex + 1, "");
                                }

                                //**********************************************************************************************************************

                                if (data.event.key == "F6" && $rootScope.Edicion > 1) {
                                    data.event.preventDefault();
                                    detalle = options.data;
                                    documento_detalle_activo_PuntoVenta = options.data;
                                    imagen_de_carga = false;
                                    SrvOpcionesPorUsuario.ConsultarPorCodigo('26402132').then(function (resp) {
                                        imagen_de_carga = true;
                                        var modal_permisosUsuario = resp;
                                        // Validar si se obtuvieron permisos del usuario
                                        if (modal_permisosUsuario && modal_permisosUsuario.length > 0) {
                                            // Validar si el usuario tiene permisos de consulta saldos inventario
                                            if (modal_permisosUsuario[0].Activado == true) {
                                                popup_productosF6_puntoVenta.show();
                                            }
                                        }
                                    });
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_Detalle_Producto_1",
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        PuntoDeVenta_AbrirModalDocumentoDetalleProductos(options.row.rowIndex + 1, "Boton");
                                    }
                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_1",
                            validationRules: [
                                {
                                    type: "required",
                                    min: configuracion_transaccion_puntoventa.det_cantidad_minima,
                                    message: "La cantidad minima es " + configuracion_transaccion_puntoventa.det_cantidad_minima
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
                        try {
                            var titulo = "title = '" + options.data.StrDescripcion.toString() + "'";
                        } catch (e) {
                            var titulo = "title = ' '";
                        }
                        $("<span class='ng-pristine ng-untouched ng-valid ng-empty'  id='txtPuntoDeVenta_Detalle_Descripcion_1" + "'" + titulo + "  >" + options.data.StrDescripcion + "</span>").appendTo(container);
                    }
                },
                //Producto Gratis
                {
                    caption: "Gratis",
                    dataField: "IntGratis",
                    width: "7%",
                    visible: configuracion_transaccion_puntoventa.det_mostrar_producto_gratis,
                    allowFiltering: true,
                    allowSorting: false,
                    cssClass: "centrarTextoVerticalmente",
                    disabled: !data.habilitar_documento,
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_puntoventa.det_mostrar_producto_gratis) {
                            Documento_Indice_PuntoVenta++;
                        }
                        $('<div id="txtPuntoDeVenta_Detalle_Producto_Gratis_1"></div>').dxCheckBox({
                            value: options.data.IntGratis,
                            name: "txtPuntoDeVenta_Detalle_Producto_Gratis_cursor_1",
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                style: "text-align:center;",
                                accessKey: "txtPuntoDeVenta_Detalle_Producto_Gratis_1",
                                id: "txtPuntoDeVenta_Detalle_Producto_Gratis_1",
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            onValueChanged: function (data) {
                                detalle = options.data;
                                detalle.IntGratis = data.value;
                                options.value = data.component._parsedValue;
                                Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                            },
                            onContentReady: function (data) {
                                var indice = options.row.rowIndex + 1;
                                setTimeout(function () {
                                    $("input[name='txtPuntoDeVenta_Detalle_Producto_Gratis_cursor_" + indice + "']").parent().keydown(function () {
                                        event.preventDefault();
                                        if (configuracion_transaccion_puntoventa.compra_electronica) {
                                            var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
                                            detalle = options.data;
                                            detalle.IntGratis = data.component._parsedValue;
                                            ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
                                        } else {
                                            if (configuracion_transaccion_puntoventa.det_producto_cubierto) {
                                                setTimeout(function () { $('input[name="txtPuntoDeVenta_Detalle_Producto_Cubierto_cursor_1"]').parent().focus() }, 200);
                                            } else if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote && prod_maneja_lote_pv == true) {
                                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').focus(); }, 200);
                                            } else if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').focus(); }, 200);
                                            } else if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_1').focus(); }, 200);
                                            } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_1').focus(); }, 200);
                                            } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_1').focus(); }, 200);
                                            } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_1').focus(); }, 200);
                                            } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_1').focus(); }, 200);
                                            } else if ((configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor != 1)) {
                                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_1').focus(); }, 200);
                                            } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_1').focus(); }, 200);
                                            } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_1').focus(); }, 200);
                                            } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_1').focus(); }, 200);
                                            } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_1').focus(); }, 200);
                                            } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Sucursales_1').focus(); }, 200);
                                            } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                                                setTimeout(function () { $('txtPuntoDeVenta_Detalle_Ccosto_1').focus(); }, 200);
                                            } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_SubCcosto_1').focus(); }, 200);
                                            } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                                            } else {
                                                $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");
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
                    visible: configuracion_transaccion_puntoventa.det_producto_cubierto,
                    allowFiltering: false,
                    allowSorting: false,
                    cssClass: "centrarTextoVerticalmente",
                    alignment: 'center',
                    disabled: !data.habilitar_documento,
                    cellTemplate: function (container, options) {
                        Documento_Indice_PuntoVenta++;
                        $('<div id="txtPuntoDeVenta_Detalle_Producto_Cubierto_1"></div>').dxCheckBox({
                            value: (options.data.IntBienCubierto == 1) ? true : false,
                            name: "txtPuntoDeVenta_Detalle_Producto_Cubierto_cursor_1",
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                style: "text-align:center;",
                                accessKey: "txtPuntoDeVenta_Detalle_Producto_Cubierto_1",
                                id: "txtPuntoDeVenta_Detalle_Producto_Cubierto_1",
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            onValueChanged: function (data) {
                                detalle = options.data;
                                detalle.IntBienCubierto = (data.value) ? 1 : 0;
                                options.value = data.component._parsedValue;
                                Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                            },
                            onContentReady: function (data) {
                                var indice = options.row.rowIndex + 1;
                                setTimeout(function () {
                                    $("input[name='txtPuntoDeVenta_Detalle_Producto_Cubierto_cursor_1']").parent().keydown(function () {
                                        if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote && prod_maneja_lote_pv == true) {
                                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').focus(); }, 200);
                                        } else if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').focus(); }, 200);
                                        } else if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_1').focus(); }, 200);
                                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_1').focus(); }, 200);
                                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_1').focus(); }, 200);
                                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_1').focus(); }, 200);
                                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_1').focus(); }, 200);
                                        } else if ((configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor != 1)) {
                                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_1').focus(); }, 200);
                                        } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_1').focus(); }, 200);
                                        } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_1').focus(); }, 200);
                                        } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_1').focus(); }, 200);
                                        } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_1').focus(); }, 200);
                                        } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Sucursales_1').focus(); }, 200);
                                        } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                                            setTimeout(function () { $('txtPuntoDeVenta_Detalle_Ccosto_1').focus(); }, 200);
                                        } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_SubCcosto_1').focus(); }, 200);
                                        } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                                        } else {
                                            $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");
                                        }
                                    });
                                }, 1000);
                            }
                        }).appendTo(container);
                    }
                },
                //Lote
                {
                    caption: (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) ? Valores_Defecto.StrNombreLote : "",
                    dataField: "StrLote",
                    width: "15%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) ? true : false,
                    cssClass: 'remover_padding',
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                            Documento_Indice_PuntoVenta++;
                        }
                        $('<div id="txtPuntoDeVenta_Detalle_Lote_1"></div>').dxTextBox({
                            value: options.data.StrLote,
                            name: "txtPuntoDeVenta_Detalle_Lote_1",
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Lote_cursor_1",
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            accessKey: "codigo_lote",
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrLote = data.value;
                                ValidarCodigoLote_PuntoDeVenta(indice);
                                Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                                if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                                    $('#txtPuntoDeVenta_Detalle_Talla_1').dxTextBox({ value: "" });
                                }

                                if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                                    $('#txtPuntoDeVenta_Detalle_Color_1').dxTextBox({ value: "" });
                                }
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
                                    $rootScope.validaExistenciaLotes_PuntoVenta(codigo_producto, index, codigo_lote, codigo_talla, codigo_color, true);
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "F4") {
                                    documento_detalle_activo_PuntoVenta = options.data;
                                    var filtro_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val();
                                    if (filtro_producto != "") {
                                        PuntoDeVenta_AbrirModalDocumentoLotes(options.row.rowIndex + 1, "");
                                        $rootScope.ConsultarLotes_PuntoDeVenta(filtro_producto)
                                    }
                                }

                                if (data.event.key == "F5") {
                                    data.event.preventDefault();

                                    documento_detalle_activo_PuntoVenta = options.data;
                                    var filtro_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val();
                                    if (filtro_producto != "") {
                                        PuntoDeVenta_AbrirModalDocumentoSaldosLotes(options.row.rowIndex + 1, "");
                                        $rootScope.ConsultarSaldosLotes_PuntoDeVenta(filtro_producto)
                                    }
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_Detalle_Lote_1",
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        var filtro_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val();
                                        if (filtro_producto != "") {
                                            PuntoDeVenta_AbrirModalDocumentoLotes(options.row.rowIndex + 1, "Boton");
                                            $rootScope.ConsultarLotes_PuntoDeVenta(filtro_producto);
                                        }
                                    }
                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_1",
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
                    caption: (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) ? Valores_Defecto.StrInvDesTalla : "",
                    dataField: "StrTalla",
                    width: "15%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) ? true : false,
                    cssClass: 'remover_padding',
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                            Documento_Indice_PuntoVenta++;
                        }
                        $('<div id="txtPuntoDeVenta_Detalle_Talla_1"></div>').dxTextBox({
                            value: options.data.StrTalla,
                            name: "txtPuntoDeVenta_Detalle_Talla_1",
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Talla_cursor_1",
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            accessKey: "codigo_talla",
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrTalla = data.value;
                                ValidarCodigoTalla_PuntoDeVenta(indice);
                                Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                                if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                                    $('#txtPuntoDeVenta_Detalle_Color_1').dxTextBox({ value: "" });
                                }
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
                                    $rootScope.validaExistenciaLotes_PuntoVenta(codigo_producto, index, codigo_lote, codigo_talla, codigo_color, true);
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "F4") {
                                    documento_detalle_activo_PuntoVenta = options.data;
                                    var filtro_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val();
                                    var filtro_lote = "*";
                                    if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                                        filtro_lote = $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').val();
                                    }
                                    if (filtro_producto != "") {
                                        PuntoDeVenta_AbrirModalDocumentoTallas(options.row.rowIndex + 1, "");
                                        $rootScope.ConsultarTallas_PuntoDeVenta(filtro_producto, filtro_lote);
                                    }
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_Detalle_Talla_1",
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        var filtro_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val();
                                        var filtro_lote = "*";
                                        if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                                            filtro_lote = $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').val();
                                        }
                                        if (filtro_producto != "") {
                                            PuntoDeVenta_AbrirModalDocumentoTallas(options.row.rowIndex + 1, "Boton");
                                            $rootScope.ConsultarTallas_PuntoDeVenta(filtro_producto, filtro_lote);
                                        }
                                    }
                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_1",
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
                    caption: (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) ? Valores_Defecto.StrInvDesColor : "",
                    dataField: "StrColor",
                    width: "15%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) ? true : false,
                    cssClass: 'remover_padding',
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                            Documento_Indice_PuntoVenta++;
                        }
                        $('<div id="txtPuntoDeVenta_Detalle_Color_1"></div>').dxTextBox({
                            value: options.data.StrColor,
                            name: "txtPuntoDeVenta_Detalle_Color_1",
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Color_cursor_1",
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            accessKey: "codigo_Color",
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrColor = data.value;
                                ValidarCodigoColor_PuntoDeVenta(indice);
                                Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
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
                                    $rootScope.validaExistenciaLotes_PuntoVenta(codigo_producto, index, codigo_lote, codigo_talla, codigo_color, true);
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "F4") {
                                    documento_detalle_activo_PuntoVenta = options.data;
                                    var filtro_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val();
                                    var filtro_lote = "*";
                                    var filtro_talla = "*";
                                    if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                                        filtro_lote = $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').val();
                                    }

                                    if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                                        filtro_talla = $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').val();
                                    }

                                    if (filtro_producto != "") {
                                        PuntoDeVenta_AbrirModalDocumentoColores(options.row.rowIndex + 1, "");
                                        $rootScope.ConsultarColores_PuntoDeVenta(filtro_producto, filtro_lote, filtro_talla);
                                    }
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_Detalle_Color_1",
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        var filtro_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val();
                                        var filtro_lote = "*";
                                        var filtro_talla = "*";

                                        if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                                            filtro_lote = $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').val();
                                        }

                                        if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                                            filtro_talla = $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').val();
                                        }
                                        if (filtro_producto != "") {
                                            PuntoDeVenta_AbrirModalDocumentoColores(options.row.rowIndex + 1, "Boton");
                                            $rootScope.ConsultarColores_PuntoDeVenta(filtro_producto, filtro_lote, filtro_talla);
                                        }
                                    }
                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_1",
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
                    caption: (configuracion_transaccion_puntoventa.det_mostrar_serie) ? ptro_gen_StrDescSerie : "",
                    dataField: "StrSerie",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_serie,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                            Documento_Indice_PuntoVenta++;
                        }
                        $('<div id="txtPuntoDeVenta_Detalle_Serie_1"></div>').dxTextBox({
                            readOnly: !configuracion_transaccion_puntoventa.det_mostrar_serie,
                            value: options.data.StrSerie,
                            name: "txtPuntoDeVenta_Detalle_Serie_1",
                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Serie_cursor_1",
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrSerie = data.value;
                                Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                            },
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_1",
                            validationRules: [
                            ]
                        }).appendTo(container);
                    }
                },
                //Serie1
                {
                    caption: (configuracion_transaccion_puntoventa.det_mostrar_serie1) ? ptro_gen_StrDescSerie1 : "",
                    dataField: "StrSerie1",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_serie1,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                            Documento_Indice_PuntoVenta++;
                        }
                        $('<div id="txtPuntoDeVenta_Detalle_Serie1_1"></div>').dxTextBox({
                            readOnly: !configuracion_transaccion_puntoventa.det_mostrar_serie1,
                            value: options.data.StrSerie1,
                            name: "txtPuntoDeVenta_Detalle_Serie1_1",
                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Serie1_cursor_1",
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrSerie1 = data.value;
                                Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                            },
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_1",
                            validationRules: [
                            ]
                        }).appendTo(container);
                    }
                },
                //Serie2
                {
                    caption: (configuracion_transaccion_puntoventa.det_mostrar_serie2) ? ptro_gen_StrDescSerie2 : "",
                    dataField: "StrSerie2",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_serie2,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                            Documento_Indice_PuntoVenta++;
                        }
                        $('<div id="txtPuntoDeVenta_Detalle_Serie2_1"></div>').dxTextBox({
                            readOnly: !configuracion_transaccion_puntoventa.det_mostrar_serie2,
                            value: options.data.StrSerie2,
                            name: "txtPuntoDeVenta_Detalle_Serie2_1",
                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Serie2_cursor_1",
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrSerie2 = data.value;
                                Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                            },
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_1",
                            validationRules: [
                            ]
                        }).appendTo(container);
                    }
                },
                //Serie3
                {
                    caption: (configuracion_transaccion_puntoventa.det_mostrar_serie3) ? ptro_gen_StrDescSerie3 : "",
                    dataField: "StrSerie3",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_serie3,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                            Documento_Indice_PuntoVenta++;
                        }
                        $('<div id="txtPuntoDeVenta_Detalle_Serie3_1"></div>').dxTextBox({
                            readOnly: !configuracion_transaccion_puntoventa.det_mostrar_serie3,
                            value: options.data.StrSerie3,
                            name: "txtPuntoDeVenta_Detalle_Serie3_1",
                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Serie3_cursor_1",
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrSerie3 = data.value;
                                Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                            },
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_1",
                            validationRules: [
                            ]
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
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica || (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor == 1)) ? true : false,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (!(configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor)) {
                            Documento_Indice_PuntoVenta++;
                        }
                        $('<div id="txtPuntoDeVenta_Detalle_Cantidad_1"></div>').dxNumberBox({
                            value: options.data.IntCantidad,
                            name: "txtPuntoDeVenta_Detalle_Cantidad_1",
                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica || (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor == 1)) ? true : false,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Cantidad_cursor_1",
                                style: "text-align: right;",
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_cantidad_decimales
                            },
                            onValueChanged: function (data) {
                                if (options.value != data.component._parsedValue) {
                                    detalle = options.data;
                                    detalle.IntCantidad = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                                    //$rootScope.validaExistencia_PuntoVenta(detalle.StrProducto, options.row.rowIndex + 1);
                                }
                                $rootScope.validaCantidad_PuntoVenta(detalle.StrProducto, detalle.StrLote, detalle.StrTalla, detalle.StrColor, detalle.IntCantidad, options.row.rowIndex + 1, false)
                            },
                            onFocusOut: function (data) {
                                if (options.value != data.component._parsedValue) {
                                    detalle = options.data;
                                    detalle.IntCantidad = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                                    $rootScope.validaCantidad_PuntoVenta(detalle.StrProducto, detalle.StrLote, detalle.StrTalla, detalle.StrColor, detalle.IntCantidad, options.row.rowIndex + 1, false)
                                }
                            },
                            onFocusIn: function (data) {
                                if (options.data.IdSeguridad == "" && $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val() != "") {
                                    if (configuracion_transaccion_puntoventa.det_asume_cantidad == 1 && prod_maneja_peso_pv == false) {
                                        envia_foco_al_siguiente_campo_new(data.event.target.tabIndex);

                                        if ((!configuracion_transaccion_puntoventa.det_mostrar_factor || configuracion_transaccion_puntoventa.asigna_factor == 2) && (!configuracion_transaccion_puntoventa.det_capturar_valor_unitario) && (!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo) && (!configuracion_transaccion_puntoventa.det_capturar_valordesc) && !configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                                            detalle = options.data;
                                            detalle.IntCantidad = data.component._parsedValue;
                                            Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);

                                            if (!guardando_detalle_en_proceso_PuntoVenta) {
                                                let intervalo = setInterval(function () {
                                                    if (bandera_vr_unitario_pv) {
                                                        clearInterval(intervalo);

                                                        GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
                                                        $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                                    }
                                                }, 10);
                                            }
                                        }
                                    } else if (prod_maneja_peso_pv) {

                                        $.ajax({
                                            url: sessionStorage.getItem("RutaServicios") + 'api/Balanzas/ConsultarPeso', type: 'GET',
                                            headers:
                                            {
                                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                            },
                                            success: function (peso) {
                                                if (peso > 0) {
                                                    $('#txtPuntoDeVenta_Detalle_Cantidad_1').dxNumberBox({ value: peso });
                                                }
                                            }
                                        });

                                    }
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    var cantidad_pv = parseFloat(data.event.target.value.replace(",", "."));
                                    var det_cantidad_minima_pv = parseFloat(configuracion_transaccion_puntoventa.det_cantidad_minima);

                                    if (cantidad_pv >= det_cantidad_minima_pv) {
                                        if ((!configuracion_transaccion_puntoventa.det_mostrar_factor || configuracion_transaccion_puntoventa.asigna_factor == 2) && (!configuracion_transaccion_puntoventa.det_capturar_valor_unitario) && (!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo) && (!configuracion_transaccion_puntoventa.det_capturar_valordesc) && !configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                                            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                                $("#txtPuntoDeVenta_Detalle_Boton_1").dxButton({ disabled: true })
                                                setTimeout(function () {
                                                    $("#txtPuntoDeVenta_Detalle_Boton_1").dxButton({ disabled: false })
                                                    detalle = options.data;
                                                    detalle.IntCantidad = data.component._parsedValue;
                                                    GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);

                                                    $("#txtPuntoDeVenta_Detalle_Boton_1").hide();
                                                }, 300);
                                            } else {
                                                setTimeout(function () {
                                                    var datos = $("#txtPuntoDeVenta_Detalle_Boton_1");
                                                    if (datos[0].accessKey == "si") {
                                                        detalle = options.data;
                                                        detalle.IntCantidad = data.component._parsedValue;
                                                        ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
                                                    }
                                                }, 300);
                                            }
                                        }
                                    }
                                    else {
                                        DevExpress.ui.notify("La cantidad minima es de " + configuracion_transaccion_puntoventa.det_cantidad_minima, 'error', 1000);
                                        data.event.preventDefault();
                                    }
                                }
                            }
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_1",
                            validationRules: [{
                                type: "range",
                                min: configuracion_transaccion_puntoventa.det_cantidad_minima,
                                message: "La cantidad minima es de : " + configuracion_transaccion_puntoventa.det_cantidad_minima
                            }]
                        }).appendTo(container);
                    },
                },
                //Factor
                {
                    caption: configuracion_transaccion_puntoventa.det_str_factor,
                    dataField: "IntFactor",
                    width: "15%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? true : (configuracion_transaccion_puntoventa.asigna_factor == 2) ? true : false,
                    visible: (configuracion_transaccion_puntoventa.det_mostrar_factor) ? true : false,
                    cssClass: 'remover_padding',
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_puntoventa.det_mostrar_factor && configuracion_transaccion_puntoventa.asigna_factor != 2) {
                            Documento_Indice_PuntoVenta++;
                        }
                        $('<div id="txtPuntoDeVenta_Detalle_Factor_1"></div>').dxNumberBox({
                            value: options.data.IntFactor,
                            name: "txtPuntoDeVenta_Detalle_Factor_1",
                            disabled: (!data.habilitar_documento) ? true : (configuracion_transaccion_puntoventa.asigna_factor == 2) ? true : false,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Factor_cursor_1",
                            },
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_cantidad_decimales
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            accessKey: "codigo_factor",
                            onValueChanged: function (data) {
                                if (options.value != data.component._parsedValue) {
                                    detalle = options.data;
                                    detalle.IntFactor = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                                }

                            },
                            onFocusOut: function (data) {
                                if (options.value != data.component._parsedValue) {
                                    detalle = options.data;
                                    detalle.IntFactor = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                                }
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.IntFactor;
                                var index = options.row.rowIndex + 1;
                            },
                            onKeyDown: function (data) {

                                if (data.event.key == "Enter") {
                                    if ((!configuracion_transaccion_puntoventa.det_capturar_valor_unitario) && (!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo) && (!configuracion_transaccion_puntoventa.det_capturar_valordesc) && !configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                                        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                            detalle = options.data;
                                            GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
                                            $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                        } else {
                                            setTimeout(function () {
                                                var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                if (datos[0].accessKey == "si") {
                                                    detalle = options.data;
                                                    ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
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
                    disabled: (!data.habilitar_documento) ? true : (!configuracion_transaccion_puntoventa.compra_electronica) ? false : true,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d
                    },
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                            Documento_Indice_PuntoVenta++;
                        }
                        $('<div id="txtPuntoDeVenta_Detalle_ValorUnitario_1"></div>').dxNumberBox({
                            value: options.data.IntValorUnitario,
                            name: "txtPuntoDeVenta_Detalle_ValorUnitario_1",
                            disabled: (!data.habilitar_documento) ? true : (!configuracion_transaccion_puntoventa.det_capturar_valor_unitario || configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                            buttons: [{
                                name: id = "txtPuntoDeVenta_Detalle_ValorUnitario_Button_1",
                                location: 'after',
                                disabled: (!data.habilitar_documento) ? false : (!configuracion_transaccion_puntoventa.det_capturar_valor_unitario || configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                                options: {
                                    icon: 'find',
                                    //type: 'default',
                                    onClick() {
                                        var deshabilita = (!data.habilitar_documento) ? true : (!configuracion_transaccion_puntoventa.det_capturar_valor_unitario || configuracion_transaccion_puntoventa.compra_electronica) ? true : false;
                                        if (!deshabilita) {
                                            var index = options.row.rowIndex + 1;
                                            MostrarlistadePrecio(index, $('#txtPuntoDeVenta_Detalle_Producto_' + index).dxTextBox('instance').option('value'));
                                        } else { }
                                    },
                                },
                            }],
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_ValorUnitario_cursor_1",
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_valor_decimales_d
                            },
                            onValueChanged: function (data) {
                                if (!configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                                    detalle = options.data;
                                    detalle.IntValorUnitario = data.value;
                                }

                                sendRequest(options, data);
                            },
                            onFocusOut: function (data) {
                                if (options.value != data.component._parsedValue) {
                                    detalle = options.data;
                                    detalle.IntValorUnitario = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    //% descuento
                                    if ((!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo) && (!configuracion_transaccion_puntoventa.det_capturar_valordesc) && !configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                                        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                            detalle = options.data;
                                            detalle.IntValorUnitario = data.component._parsedValue;
                                            GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
                                            $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                        } else {
                                            setTimeout(function () {
                                                var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                if (datos[0].accessKey == "si") {
                                                    detalle = options.data;
                                                    detalle.IntValorUnitario = data.component._parsedValue;
                                                    ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
                                                }
                                            }, 10);
                                        }
                                    }
                                }
                            }
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_1",
                            validationRules:
                                [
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
                            .append($('<hidden id="txtPuntoDeVenta_Detalle_ValorUnitario_Sin_1">' + options.data.IntValorUnitarioSin, + '</hidden>'))
                            .appendTo(container);
                    }
                },
                //Vr Total
                {
                    caption: "Valor",
                    dataField: "IntValorTotal",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    cssClass: "centrarTextoVerticalmente",
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    cellTemplate: function (container, options) {
                        var titulo = "title = '" + FormatoHgi.monto(options.data.IntValorTotal, ptro_gen_valor_decimales_d) + "'";
                        $('<span type="number"  ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty"  id="txtPuntoDeVenta_Detalle_total_1">' + FormatoHgi.monto(options.data.IntValorTotal, ptro_gen_valor_decimales_d) + '</span>').appendTo(container);
                    },
                },
                //PDes
                {
                    caption: "% descuento",
                    dataField: "IntPorDescuento",
                    width: "10%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_pordesc,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        var titulo = "";
                        try {
                            titulo = "title = '" + FormatoHgi.monto(options.data.IntPorDescuento, ptro_gen_porcentaje_decimales) + "'";
                        } catch (e) { }
                        if (configuracion_transaccion_puntoventa.det_mostrar_pordesc && configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                            Documento_Indice_PuntoVenta++;
                        }
                        $('<div id="txtPuntoDeVenta_Detalle_Porcentaje_Des_1"></div>').dxNumberBox({
                            readOnly: !configuracion_transaccion_puntoventa.det_capturar_pordesc,
                            value: options.data.IntPorDescuento,
                            name: "txtPuntoDeVenta_Detalle_Porcentaje_Des_1",
                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_1",
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            min: 0,
                            max: 1,
                            step: 0.01,
                            format: {
                                type: "percent",
                                precision: ptro_gen_porcentaje_decimales
                            },
                            onValueChanged: function (data) {
                                if (configuracion_transaccion_puntoventa.det_valida_descmax) {
                                    if (valor_descuento_max >= data.value) {
                                        detalle = options.data;
                                        detalle.IntPorDescuento = data.component._parsedValue;
                                        options.value = data.component._parsedValue;
                                        Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                                    }
                                    else {
                                        DevExpress.ui.notify("Descuento sobrepasa el descuento máximo.", 'error', 3000);
                                    }
                                } else {
                                    detalle = options.data;
                                    detalle.IntPorDescuento = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                                }
                            },
                            onFocusOut: function (data) {
                                if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                                    detalle.IntValorDescuento = (detalle.IntPorDescuento * detalle.IntValorUnitario) * detalle.IntCantidad;
                                    $("#txtPuntoDeVenta_Detalle_VrDes_1").dxNumberBox({ value: detalle.IntValorDescuento });
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {

                                    let val = $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_1').val().replace('%', '').replace(/\s/g, '').replace(',', '.');

                                    var descuento = parseFloat(val) / 100;

                                    if (configuracion_transaccion_puntoventa.det_valida_descmax) {
                                        if (valor_descuento_max >= descuento) {
                                            //% descuento
                                            if ((!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo) && (!configuracion_transaccion_puntoventa.det_capturar_valordesc)) {
                                                if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                                    setTimeout(function () {
                                                        detalle = options.data;
                                                        detalle.IntPorDescuento = data.component._parsedValue;
                                                        GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
                                                        $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                                    }, 10);

                                                } else {
                                                    setTimeout(function () {
                                                        var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                        if (datos[0].accessKey == "si") {
                                                            detalle = options.data;
                                                            detalle.IntPorDescuento = data.component._parsedValue;
                                                            ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
                                                        }
                                                    }, 10);
                                                }
                                            }
                                        }
                                        else {
                                            DevExpress.ui.notify("Descuento sobrepasa el descuento máximo.", 'error', 3000);
                                            data.event.preventDefault();
                                        }
                                    } else {
                                        if ((!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo) && (!configuracion_transaccion_puntoventa.det_capturar_valordesc)) {
                                            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                                setTimeout(function () {
                                                    detalle = options.data;
                                                    detalle.IntPorDescuento = data.component._parsedValue;
                                                    GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
                                                    $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                                }, 10);

                                            } else {
                                                setTimeout(function () {
                                                    var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                    if (datos[0].accessKey == "si") {
                                                        detalle = options.data;
                                                        detalle.IntPorDescuento = data.component._parsedValue;
                                                        ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
                                                    }
                                                }, 10);
                                            }
                                        }
                                    }
                                }
                            }
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_1",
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
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_valordesc,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_puntoventa.det_mostrar_valordesc && configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                            Documento_Indice_PuntoVenta++;
                        }
                        $('<div id="txtPuntoDeVenta_Detalle_VrDes_1"></div>').dxNumberBox({
                            readOnly: !configuracion_transaccion_puntoventa.det_capturar_valordesc,
                            value: options.data.IntValorDescuento,
                            name: "txtPuntoDeVenta_Detalle_VrDes_1",
                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_VrDes_cursor_1",
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_valor_decimales_d
                            },
                            onValueChanged: function (data) {
                                if (configuracion_transaccion_puntoventa.det_valida_descmax) {
                                    if ((detalle.IntValorUnitario * valor_descuento_max * detalle.IntCantidad) >= data.value) {
                                        detalle = options.data;
                                        detalle.IntValorDescuento = data.component._parsedValue;
                                        options.value = data.component._parsedValue;
                                        Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                                    }
                                    else {
                                        DevExpress.ui.notify("Descuento sobrepasa el descuento máximo.", 'error', 3000);
                                    }
                                } else {
                                    detalle = options.data;
                                    detalle.IntValorDescuento = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                                }
                            },
                            onFocusOut: function (data) {
                                if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                                    detalle.IntPorDescuento = (detalle.IntValorDescuento / detalle.IntValorUnitario) / detalle.IntCantidad;
                                    $("#txtPuntoDeVenta_Detalle_Porcentaje_Des_1").dxNumberBox({ value: detalle.IntPorDescuento });
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {

                                    let val = $('#txtPuntoDeVenta_Detalle_VrDes_cursor_1').val().replace(/\./g, '').replace(',', '.')

                                    var valor_descuento = parseFloat(val);

                                    if (configuracion_transaccion_puntoventa.det_valida_descmax) {
                                        if ((detalle.IntValorUnitario * valor_descuento_max * detalle.IntCantidad) >= valor_descuento) {
                                            if ((!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo)) {
                                                if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                                    setTimeout(function () {
                                                        detalle = options.data;
                                                        detalle.IntValorDescuento = data.component._parsedValue;
                                                        GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
                                                        $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                                    }, 10);
                                                } else {
                                                    setTimeout(function () {
                                                        var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                        if (datos[0].accessKey == "si") {
                                                            detalle = options.data;
                                                            detalle.IntValorDescuento = data.component._parsedValue;
                                                            ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
                                                        }
                                                    }, 10);
                                                }
                                            }
                                        }
                                        else {
                                            DevExpress.ui.notify("Descuento sobrepasa el descuento máximo.", 'error', 3000);
                                            data.event.preventDefault();
                                        }
                                    } else {
                                        if ((!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo)) {
                                            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                                setTimeout(function () {
                                                    detalle = options.data;
                                                    detalle.IntValorDescuento = data.component._parsedValue;
                                                    GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
                                                    $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                                }, 10);
                                            } else {
                                                setTimeout(function () {
                                                    var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
                                                    if (datos[0].accessKey == "si") {
                                                        detalle = options.data;
                                                        detalle.IntValorDescuento = data.component._parsedValue;
                                                        ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
                                                    }
                                                }, 10);
                                            }
                                        }
                                    }
                                }
                            }
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_1",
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
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    cssClass: "centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        var titulo = "title = '" + FormatoHgi.monto(options.data.IntValorIva) + "'";
                        $('<span type="number" ' + titulo + ' class="ng-pristine ng-untouched ng-valid ng-empty" id="txtPuntoDeVenta_Detalle_VrIva_1">' + FormatoHgi.monto(options.data.IntValorIva, ptro_gen_valor_decimales_d) + '</span>').appendTo(container);
                    },
                },
                //Vr Impuesto1
                {
                    caption: "Impuesto1",
                    dataField: "IntVrImpuesto1",
                    width: "10%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_vrimpuesto1,
                    cssClass: "centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        var titulo = "title = '" + FormatoHgi.monto(options.data.IntVrImpuesto1) + "'";
                        $('<span type="number" ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty" id="txtPuntoDeVenta_Detalle_VrImpuesto_1">' + FormatoHgi.monto(options.data.IntVrImpuesto1, ptro_gen_valor_decimales_d) + '</span>').appendTo(container);
                    },
                },
                //Vr Impuesto2
                {
                    caption: "Impuesto2",
                    dataField: "IntVrImpuesto2",
                    width: "10%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_vrimpuesto2,
                    cssClass: "centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        var titulo = "title = '" + FormatoHgi.monto(options.data.IntVrImpuesto2) + "'";
                        $('<span type="number" ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty" id="txtPuntoDeVenta_Detalle_VrImpuesto2_1">' + FormatoHgi.monto(options.data.IntVrImpuesto2, ptro_gen_valor_decimales_d) + '</span>').appendTo(container);
                    },
                },
                //Sucursal
                {
                    caption: "Sucursal",
                    dataField: "StrSucursal",
                    //fixed: true,
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    visible: configuracion_transaccion_puntoventa.det_mostrar_sucursal,
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                            Documento_Indice_PuntoVenta++;
                        }
                        $('<div id="txtPuntoDeVenta_Detalle_Sucursales_1"></div>').dxTextBox({
                            value: options.data.StrSucursal,
                            name: "txtPuntoDeVenta_Detalle_Sucursales_1",
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Sucursales_cursor_1",
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            accessKey: "codigo_sucursal",
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrSucursal = data.value;
                                ValidarCodigoSucursal_PuntoDeVenta(indice);
                                Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                            },
                            onFocusOut: function (data) {
                                if (!$('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val() == "") {
                                    indice = options.row.rowIndex + 1;
                                    ValidarCodigoSucursal_PuntoDeVenta(indice);
                                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "F4") {
                                    documento_detalle_activo_PuntoVenta = options.data;
                                    PuntoDeVenta_AbrirModalDocumentoSucursales(options.row.rowIndex + 1, "");
                                    $rootScope.ConsultarSucursales_PuntoDeVenta();
                                }

                                if (data.event.key == "Enter") {
                                    var Sucursal = $('#txtPuntoDeVenta_Detalle_Sucursales_cursor_1').val();
                                    if (Sucursal == undefined || Sucursal == "") {
                                        data.event.preventDefault();
                                        DevExpress.ui.notify("Debe seleccionar una sucursal.", 'warning', 3000);
                                        $('#txtPuntoDeVenta_Detalle_Sucursales_cursor_1').focus();
                                    }
                                }

                            },
                            buttons: [{
                                name: "BtnDocumento_Detalle_Sucursal_1",
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        PuntoDeVenta_AbrirModalDocumentoSucursales(options.row.rowIndex + 1, "Boton");
                                        $rootScope.ConsultarSucursales_PuntoDeVenta();
                                    }

                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_1",
                            validationRules: [
                                {
                                    type: "required",
                                    message: "Campo Sucursal es requerido"
                                }]
                        }).appendTo(container);
                    }
                },
                //Ccosto
                {
                    caption: "Centro de costo",
                    dataField: "StrCCosto",
                    //fixed: true,
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_ccosto,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                            Documento_Indice_PuntoVenta++;
                        }
                        $('<div id="txtPuntoDeVenta_Detalle_Ccosto_1"></div>').dxTextBox({
                            value: options.data.StrCCosto,
                            name: "txtPuntoDeVenta_Detalle_Ccosto_1",
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Ccosto_cursor_1",
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            accessKey: "codigo_Ccosto",
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrCCosto = data.value;
                                ValidarCodigoCcosto_PuntoDeVenta(indice);
                                Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                            },
                            onFocusOut: function (data) {
                                if (!$('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').val() == "") {
                                    indice = options.row.rowIndex + 1;
                                    ValidarCodigoCcosto_PuntoDeVenta(indice);
                                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "F4") {
                                    documento_detalle_activo_PuntoVenta = options.data;
                                    PuntoDeVenta_AbrirModalDocumentoCcosto(options.row.rowIndex + 1, "");
                                    $rootScope.ConsultarCcosto_PuntoDeVenta();
                                }

                                if (data.event.key == "Enter") {
                                    var Ccosto = $('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').val();
                                    if (Ccosto == undefined || Ccosto == "") {
                                        data.event.preventDefault();
                                        DevExpress.ui.notify("Debe seleccionar un centro de costos.", 'warning', 3000);
                                        $('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').focus();
                                    }
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_Detalle_Ccosto_1",
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        PuntoDeVenta_AbrirModalDocumentoCcosto(options.row.rowIndex + 1, "Boton");
                                        $rootScope.ConsultarCcosto_PuntoDeVenta();
                                    }

                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_1",
                            validationRules: [
                                {
                                    type: "required",
                                    message: "Campo Centro de Costo es requerido."
                                }]
                        }).appendTo(container);
                    }
                },
                //SubCcosto
                {
                    caption: "Subcentro de costo",
                    dataField: "StrSubCCosto",
                    //fixed: true,
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_subccosto,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                            Documento_Indice_PuntoVenta++;
                        }
                        $('<div id="txtPuntoDeVenta_Detalle_SubCcosto_1"></div>').dxTextBox({
                            value: options.data.StrSubCCosto,
                            name: "txtPuntoDeVenta_Detalle_SubCcosto_1",
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_SubCcosto_cursor_1",
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            accessKey: "codigo_SubCcosto",
                            onValueChanged: function (data) {
                                indice = options.row.rowIndex + 1;
                                detalle = options.data;
                                detalle.StrSubCCosto = data.value;
                                ValidarCodigoSubCcosto_PuntoDeVenta(indice);
                                Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                            },
                            onFocusOut: function (data) {
                                if (!$('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').val() == "") {
                                    indice = options.row.rowIndex + 1;
                                    ValidarCodigoSucursal_PuntoDeVenta(indice);
                                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "F4") {
                                    documento_detalle_activo_PuntoVenta = options.data;
                                    PuntoDeVenta_AbrirModalDocumentoSubCcosto(options.row.rowIndex + 1, "");
                                    $rootScope.ConsultarSubCcosto_PuntoDeVenta();

                                }

                                if (data.event.key == "Enter") {
                                    var SubCcosto = $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').val();
                                    if (SubCcosto == undefined || SubCcosto == "") {
                                        data.event.preventDefault();
                                        DevExpress.ui.notify("Debe seleccionar un centro de costos.", 'warning', 3000);
                                        $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').focus();
                                    }
                                }

                                if (data.event.key == "Enter") {
                                    var SubCcosto = $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').val();
                                    if (SubCcosto == undefined || SubCcosto == "") {
                                        data.event.preventDefault();
                                        DevExpress.ui.notify("Debe seleccionar un sub centro de costos.", 'warning', 3000);
                                        $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').focus();
                                    }
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_Detalle_SubCcosto_1",
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        PuntoDeVenta_AbrirModalDocumentoSubCcosto(options.row.rowIndex + 1, "Boton");
                                        $rootScope.ConsultarSubCcosto_PuntoDeVenta();
                                    }

                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_1",
                            validationRules: [
                                {
                                    type: "required",
                                    message: "Campo Subcentro de Costo es requerido."
                                }]
                        }).appendTo(container);
                    }
                },
                //Vr Costo
                {
                    caption: "Costo",
                    dataField: "IntValorCosto",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_costo,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_puntoventa.det_mostrar_costo) {
                            Documento_Indice_PuntoVenta++;
                        }
                        $('<div id="txtPuntoDeVenta_Detalle_VrCosto_1"></div>').dxNumberBox({
                            readOnly: !configuracion_transaccion_puntoventa.det_capturar_costo,
                            value: options.data.IntValorCosto,
                            name: "txtPuntoDeVenta_Detalle_VrCosto_1",
                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_VrCosto_cursor_1",
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Indice_PuntoVenta,
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_valor_decimales_d
                            },
                            onValueChanged: function (data) {
                                if (options.value != data.component._parsedValue) {
                                    detalle = options.data;
                                    detalle.IntValorCosto = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                                }
                            },
                            onFocusOut: function (data) {
                                if (options.value != data.component._parsedValue) {
                                    detalle = options.data;
                                    detalle.IntValorCosto = data.component._parsedValue;
                                    options.value = data.component._parsedValue;
                                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
                                }
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    //Valor Costo es el ultimo campo del grid
                                    if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                        detalle = options.data;
                                        detalle.IntValorCosto = data.component._parsedValue;
                                        GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
                                        $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                    } else {
                                        setTimeout(function () {
                                            var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
                                            if (datos[0].accessKey == "si") {
                                                detalle = options.data;
                                                detalle.IntValorCosto = data.component._parsedValue;
                                                ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
                                            }
                                        }, 10);
                                    }
                                }
                            }
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_1",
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
                    visible: configuracion_transaccion_puntoventa.det_mostrar_impPlastico,
                    cssClass: "centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        var titulo = "title = '" + FormatoHgi.monto(options.data.IntValorImpPlastico, ptro_gen_valor_decimales_d) + "'";
                        $('<span type="number" ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty" id="txtPuntoDeVenta_Detalle_VrImpPlastico_1">' + FormatoHgi.monto(options.data.IntValorImpPlastico, ptro_gen_valor_decimales_d) + '</span>').appendTo(container);
                    },
                },
                // Total
                {
                    caption: "Total",
                    dataField: "IntTotal",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    cssClass: "centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        var titulo = "title = '" + FormatoHgi.monto(options.data.IntTotal, ptro_gen_valor_decimales_d) + "'";
                        $('<span type="number"  ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty"  id="txtPuntoDeVenta_Detalle_totalF_1">' + FormatoHgi.monto(options.data.IntTotal, ptro_gen_valor_decimales_d) + '</span>').appendTo(container);
                    },
                },
                // Total
                {
                    caption: "Info",
                    width: "35",
                    allowFiltering: false,
                    allowSorting: false,
                    visible: configuracion_transaccion_puntoventa.existencia,
                    cellTemplate: function (container, options) {

                    },
                },
                //Botón Guardar
                {
                    width: 35,
                    disabled: !data.habilitar_documento,
                    alignment: 'center',
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        $("<div id='txtPuntoDeVenta_Detalle_Boton_1" + "' style='display:none;'></div>").dxButton({
                            icon: "check",
                            type: "success",
                            name: "txtPuntoDeVenta_Detalle_Boton1",
                            id: "txtPuntoDeVenta_Detalle_Boton1",
                            tabIndex: Documento_Indice_PuntoVenta + 1,
                            disabled: !data.habilitar_documento,
                            validationGroup: "ValidarGestionDocumentoDetalle_1",
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Boton1",
                                style: "width: 100%; text-align:center;",
                            },
                            accessKey: "No",
                            onClick: function (e) {
                                $("#txtPuntoDeVenta_Detalle_Boton_1").hide();
                                var index = options.row.rowIndex + 1;
                                var result = e.validationGroup.validate();
                                if (result.isValid) {
                                    GuardaOActualiza(options);
                                } else {
                                    var permite_guardar = true;
                                    try {
                                        result.brokenRules.forEach(function (v) {
                                            if (configuracion_transaccion_puntoventa.control_existencias == 2 && v.message == "Saldo Inexistente") {
                                                permite_guardar = false;
                                                SrvDocumentos.ValidarCantidad(txt_hgi_PuntoDeVenta_Transaccion, options.data.StrProducto, txt_hgi_PuntoDeVenta_Bodega, options.data.StrLote, options.data.StrTalla, options.data.StrColor, options.data.IntCantidad).then(function (data) {
                                                    if (data.Mensaje != "") {
                                                        DevExpress.ui.notify(data.Mensaje, 'error', 3000);
                                                        setTimeout(function () {
                                                            $("#txtPuntoDeVenta_Detalle_Producto_cursor_1").focus();
                                                            $("#txtPuntoDeVenta_Detalle_Boton_1").show();
                                                        }, 100);
                                                    }
                                                });

                                                throw "Salir del forEach";

                                            }

                                            if ((configuracion_transaccion_puntoventa.control_costo == 2 && v.message == " Precio por Debajo Del costo")) {//Bloqueo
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
                                                            $("#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_1").focus();
                                                            break;
                                                        case " Precio por Debajo Del costo":
                                                            $("#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_1").focus();
                                                            break;
                                                        case "Precio por debajo del Registrado al Producto":
                                                            $("#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_1").focus();
                                                            break;
                                                        case "Saldo Inexistente":
                                                            $("#txtPuntoDeVenta_Detalle_Cantidad_cursor_1").focus();
                                                            break;
                                                        default:
                                                        // code block
                                                    }
                                                }, 300);
                                                throw "Salir del forEach";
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
                                    $("#txtPuntoDeVenta_Detalle_Boton_1").hide();
                                }, 200);
                            }
                        }).appendTo(container);
                    },
                },
                //Botón Cancelar
                {
                    caption: "",
                    width: 35,
                    alignment: 'center',
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        $("<div id='txtPuntoDeVenta_Detalle_BotonCancelar_1" + "' style='display:none;'></div>").dxButton({
                            icon: "close",
                            type: "default",
                            tabIndex: -1,
                            name: "txtPuntoDeVenta_Detalle_BotonCancelar_1",
                            id: "txtPuntoDeVenta_Detalle_BotonCancelar_1",
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_BotonCancelar_1",
                                style: "width: 100%; text-align:center;",
                            },
                            accessKey: "No",
                            onClick: function (e) {
                                sessionStorage.removeItem("Token_add");
                                limpiarFila_PuntoDeVentaCaptura(false);
                            },
                            onContentReady: function (e) {
                                setTimeout(function () {
                                    $("#txtPuntoDeVenta_Detalle_BotonCancelar_1").hide();
                                }, 200);

                            }
                        }).appendTo(container);
                    }
                },
            ],
        });


        if (data && !data.nuevo_doc) {
            setTimeout(function () {
                $('#PuntoDeVenta_GridProductos input[accesskey="codigo_producto"]:last').focus();
            }, 100);
        }
    }

    function ConsultarDetalleProductos_PuntoVenta(data) {
        if (data == undefined || data == "") {
            documento_productos_PuntoVenta = null;
        } else {

            documento_productos_PuntoVenta = data.detalles;

            if (data.detalles.length == 0) {
                $("#PuntoDeVenta_BtnPago").dxButton({ visible: false });
            }
        }

        AlmacenDocumentos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: documento_productos_PuntoVenta
        });

        const puedeExpandir = (row) => {
            return row.Ensamble;
        };

        $("#PuntoDeVenta_GridProductosConsulta").dxDataGrid({
            dataSource: {
                store: AlmacenDocumentos,
                reshapeOnPush: true
            },
            //onCellPrepared: function (e) {
            //    if (e.rowType === "data" && e.column.dataField === "IntValorTotal") {
            //        e.cellElement.addClass("columna-valor-azul");
            //    }
            //},
            keyExpr: 'IdSeguridad',
            height: 'auto',
            rowAlternationEnabled: true,
            showColumnHeaders: false,
            headerFilter: {
                visible: false
            },
            filterRow: {
                visible: false
            },
            searchPanel: {
                visible: false
            },
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: false,
            noDataText: "Sin productos para mostrar",
            paging: {
                pageSize: 1000
            },
            allowColumnResizing: false,
            onContentReady: function (e) {
                var data = e.component.getDataSource().items();
                if (data.length === 0) {
                    $("#PuntoDeVenta_GridProductosConsulta .dx-datagrid-rowsview").hide();
                } else {
                    $("#PuntoDeVenta_GridProductosConsulta .dx-datagrid-rowsview").show();
                }
            },
            onRowExpanding: function (e) {
                const grid = e.component;
                const rowIndex = grid.getRowIndexByKey(e.key);
                const row = grid.getVisibleRows()[rowIndex];
                const data = row && row.data;

                if (!data) return;

                const esEnsamble = !!data.Ensamble
                if (!esEnsamble) e.cancel = true;
            },
            onCellPrepared: function (e) {
                if (e.rowType === "data" && e.column && e.column.command === "expand") {
                    if (!puedeExpandir(e.data)) {
                        e.cellElement.empty().addClass("no-expand"); // oculta el ícono
                    }
                }
            },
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
                            consecutivoProducto_PuntoVenta = (options.row.loadIndex + 1);

                            // Mostrar consecutivo
                            $('<span>' + (consecutivoProducto_PuntoVenta) + '</span>').appendTo(container);
                        }
                    },
                    allowEditing: false,
                },
                //Código Producto
                {
                    caption: "Producto",
                    dataField: "StrProducto",
                    width: "15%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    alignment: 'right',
                },
                //Nombre Producto
                {
                    caption: "Descripción",
                    dataField: "StrDescripcion",
                    width: "35%",
                    visible: true,
                    allowFiltering: false,
                    allowSorting: false,
                },
                //Producto Gratis
                {
                    caption: "Gratis",
                    dataField: "IntGratis",
                    width: "7%",
                    visible: configuracion_transaccion_puntoventa.det_mostrar_producto_gratis,
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    alignment: 'center',
                },
                //Producto Cubiertos (Dias sin Iva)
                {
                    caption: "Cubierto",
                    dataField: "IntBienCubierto",
                    width: "6%",
                    visible: configuracion_transaccion_puntoventa.det_producto_cubierto,
                    allowFiltering: false,
                    allowSorting: false,
                    alignment: 'center',
                    disabled: !data.habilitar_documento,
                },
                //Lote
                {
                    caption: (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) ? Valores_Defecto.StrNombreLote : "",
                    dataField: "StrLote",
                    width: "15%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) ? true : false,
                    alignment: 'right',
                },
                //Talla
                {
                    caption: (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) ? Valores_Defecto.StrInvDesTalla : "",
                    dataField: "StrTalla",
                    width: "15%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) ? true : false,
                    alignment: 'right',
                },
                //Color
                {
                    caption: (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) ? Valores_Defecto.StrInvDesColor : "",
                    dataField: "StrColor",
                    width: "15%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) ? true : false,
                    alignment: 'right',
                },
                //Maneja Serie
                {
                    caption: (configuracion_transaccion_puntoventa.det_mostrar_serie) ? ptro_gen_StrDescSerie : "",
                    dataField: "StrSerie",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_serie,
                    alignment: 'right',
                },
                //Serie1
                {
                    caption: (configuracion_transaccion_puntoventa.det_mostrar_serie1) ? ptro_gen_StrDescSerie1 : "",
                    dataField: "StrSerie1",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_serie1,
                    alignment: 'right',
                },
                //Serie2
                {
                    caption: (configuracion_transaccion_puntoventa.det_mostrar_serie2) ? ptro_gen_StrDescSerie2 : "",
                    dataField: "StrSerie2",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_serie2,
                    alignment: 'right',
                },
                //Serie3
                {
                    caption: (configuracion_transaccion_puntoventa.det_mostrar_serie3) ? ptro_gen_StrDescSerie3 : "",
                    dataField: "StrSerie3",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_serie3,
                    alignment: 'right',
                },
                //Cantidad
                {
                    caption: "Cantidad",
                    dataField: "IntCantidad",
                    width: "9%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica || (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor == 1)) ? true : false,
                    alignment: 'right',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_cantidad_decimales
                    },
                },
                //Factor
                {
                    caption: configuracion_transaccion_puntoventa.det_str_factor,
                    dataField: "IntFactor",
                    width: "15%",
                    allowFiltering: true,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? true : (configuracion_transaccion_puntoventa.asigna_factor == 2) ? true : false,
                    visible: (configuracion_transaccion_puntoventa.det_mostrar_factor) ? true : false,
                    alignment: 'right',
                },
                //Vr Unitario
                {
                    caption: "Valor unitario",
                    dataField: "IntValorUnitario",
                    width: "15%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? true : (!configuracion_transaccion_puntoventa.compra_electronica) ? false : true,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d
                    },
                },
                //Vr Total
                {
                    caption: "Valor",
                    dataField: "IntValorTotal",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    //cellClass: "columna-valor-azul",
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d
                    },
                },
                //PDes
                {
                    caption: "% descuento",
                    dataField: "IntPorDescuento",
                    width: "10%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_pordesc,
                    format: {
                        type: "percent",
                        precision: ptro_gen_porcentaje_decimales
                    },
                },
                //Vr Des
                {
                    caption: "Valor descuento",
                    dataField: "IntValorDescuento",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_valordesc,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d
                    },
                },
                //Vr Iva
                {
                    caption: "IVA",
                    dataField: "IntValorIva",
                    width: "10%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d
                    },
                },
                //Vr Impuesto1
                {
                    caption: "Impuesto1",
                    dataField: "IntVrImpuesto1",
                    width: "10%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_vrimpuesto1,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d
                    },
                },
                //Vr Impuesto2
                {
                    caption: "Impuesto2",
                    dataField: "IntVrImpuesto2",
                    width: "10%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_vrimpuesto2,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d
                    },
                },
                //Sucursal
                {
                    caption: "Sucursal",
                    dataField: "StrSucursal",
                    //fixed: true,
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_sucursal,
                    alignment: 'right',
                },
                //Ccosto
                {
                    caption: "Centro de costo",
                    dataField: "StrCCosto",
                    //fixed: true,
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_ccosto,
                    alignment: 'right',
                },
                //SubCcosto
                {
                    caption: "Subcentro de costo",
                    dataField: "StrSubCCosto",
                    //fixed: true,
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_subccosto,
                    alignment: 'right',
                },
                //Vr Costo
                {
                    caption: "Costo",
                    dataField: "IntValorCosto",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_costo,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d
                    },
                },
                //Vr Imp. Plastico
                {
                    caption: "Imp. Plástico",
                    dataField: "IntValorImpPlastico",
                    width: "10%",
                    allowFiltering: false,
                    allowSorting: false,
                    disabled: !data.habilitar_documento,
                    visible: configuracion_transaccion_puntoventa.det_mostrar_impPlastico,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d
                    },
                },
                // Total
                {
                    caption: "Total",
                    dataField: "IntTotal",
                    width: "12%",
                    allowFiltering: false,
                    allowSorting: false,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d
                    },
                },
                //Botón Info
                {
                    width: 35,
                    disabled: !data.habilitar_documento,
                    visible: configuracion_transaccion_puntoventa.existencia,
                    alignment: 'center',
                    cellTemplate: function (container, options) {


                        Info = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "" && data.habilitar_documento) ? "visibility" : "hidden";
                        $("<div style='scale: 1.2;'>")
                            .append($('<a style="visibility:' + Info + '; text-decoration: none;" title="Ver Existencias del Producto" class="dx-link dx-link-info dx-icon-info"></a>;').dxButton({
                                onClick: function () {

                                    $("#PuntoDeVenta_Modal_Existencias_Descripcion_Producto").text(options.data.StrDescripcion);
                                    $("#PuntoDeVenta_Modal_Existencias_Producto").text("");
                                    $("#PuntoDeVenta_Modal_Existencias_Lote").text("");

                                    SrvProductos.ConsultarExistencia(options.data.StrProducto, options.data.IntTransaccion, $("#PuntoDeVenta_Bodega").dxLookup("instance").option().value).then(function (data) {
                                        var existencia = (data.inventario == undefined) ? '' : data.inventario;
                                        $("#PuntoDeVenta_Modal_Existencias_Producto").text("Existencia Producto : " + existencia);
                                    });


                                    if (configuracion_transaccion_puntoventa.det_mostrar_lote || configuracion_transaccion_puntoventa.det_mostrar_talla || configuracion_transaccion_puntoventa.det_mostrar_color) {

                                        SrvProductos.ConsultarExistenciaxlotes(options.data.StrProducto, options.data.IntTransaccion, $("#PuntoDeVenta_Bodega").dxLookup("instance").option().value, options.data.StrLote, options.data.StrTalla, options.data.StrColor).then(function (data) {
                                            var existencia = (data.inventario == undefined) ? '' : data.inventario;
                                            var lote = "";
                                            if (configuracion_transaccion_puntoventa.det_mostrar_lote) {
                                                lote = "Lote : " + options.data.StrLote + " ";
                                            }

                                            var talla = "";
                                            if (configuracion_transaccion_puntoventa.det_mostrar_talla) {
                                                talla = "Talla : " + options.data.StrTalla + " ";
                                            }

                                            var color = "";
                                            if (configuracion_transaccion_puntoventa.det_mostrar_color) {
                                                color = "Color : " + options.data.StrColor + " ";
                                            }

                                            $("#PuntoDeVenta_Modal_Existencias_Lote")
                                                .text(lote + talla + color);

                                            $("#PuntoDeVenta_Modal_Existencias_Lote_Detalle")
                                                .text("Existencia :" + existencia);
                                        });
                                    }
                                    abrirModalNew("PuntoDeVenta_modal_detalle_Informacion_Existencias");
                                    document.querySelector('#PuntoDeVenta_modal_detalle_Informacion_Existencias .modal-dialog').style.marginRight = '0px';

                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                            ).appendTo(container);
                    }
                },
                //Botón Editar
                {
                    width: 35,
                    disabled: !data.habilitar_documento,
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        Editar = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "" && data.habilitar_documento) ? "visibility" : "hidden";

                        if (options.data.IdProductoPpal == null) {
                            $("<div style='scale: 1.2;'>")
                                .append($('<a style="visibility:' + Editar + '; text-decoration: none;" title="Editar Producto" class="dx-link dx-link-edit dx-icon-edit"></a>;').dxButton({
                                    onClick: function () {
                                        if ($rootScope.Edicion > 1) {
                                            imagen_de_carga = false;
                                            sessionStorage.removeItem("Token_add");
                                            SrvOpcionesPorUsuario.ConsultarPorCodigo('26402130').then(function (resp) {
                                                imagen_de_carga = true;
                                                var modal_permisosUsuario = resp;
                                                // Validar si se obtuvieron permisos del usuario
                                                if (modal_permisosUsuario && modal_permisosUsuario.length > 0) {
                                                    // Validar si el usuario tiene permisos de consulta Estado Caja
                                                    if (modal_permisosUsuario[0].Editar == true) {
                                                        EditarDetalle(options.data);

                                                    } else {
                                                        AbrirModalSupervisor(options.data, true)
                                                    }
                                                }
                                            });
                                        } else {
                                            EditarDetalle(options.data);
                                        }
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                                ).appendTo(container);
                        }
                    }
                },
                //Botón Eliminar
                {
                    caption: "",
                    width: 35,
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        Eliminar = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "" && data.habilitar_documento) ? "visibility" : "hidden";
                        if (options.data.IdProductoPpal == null) {
                            $("<div style='scale: 1.2;'>")
                                .append($('<a  style="visibility:' + Eliminar + '; text-decoration: none;" title="Eliminar Producto" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
                                    onClick: function () {
                                        if ($rootScope.Edicion > 1) {
                                            imagen_de_carga = false;
                                            sessionStorage.removeItem("Token_add");
                                            SrvOpcionesPorUsuario.ConsultarPorCodigo('26402130').then(function (resp) {
                                                imagen_de_carga = true;
                                                var modal_permisosUsuario = resp;
                                                // Validar si se obtuvieron permisos del usuario
                                                if (modal_permisosUsuario && modal_permisosUsuario.length > 0) {
                                                    // Validar si el usuario tiene permisos de consulta Estado Caja
                                                    if (modal_permisosUsuario[0].Eliminar == true) {
                                                        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDetalle, options.data.IdSeguridad);
                                                    } else {
                                                        AbrirModalSupervisor(options.data, false)
                                                    }
                                                }
                                            });
                                        } else {
                                            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDetalle, options.data.IdSeguridad);
                                        }
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                                ).appendTo(container);
                        }
                    }
                },
            ],
            //Totales
            summary: {
                totalItems: [
                    {
                        column: "IntCantidad",
                        summaryType: "sum",
                        displayFormat: "{0}",
                        customizeText: function (data) {
                            return FormatoHgi.monto(data.value, ptro_gen_valor_decimales_d);
                        }
                    },
                    {
                        column: "IntValorTotal",
                        summaryType: "sum",
                        displayFormat: "{0}",
                        customizeText: function (data) {
                            return FormatoHgi.monto(data.value, ptro_gen_valor_decimales_d);
                        }
                    },
                    {
                        column: "IntValorIva",
                        summaryType: "sum",
                        displayFormat: "{0}",
                        customizeText: function (data) {
                            return FormatoHgi.monto(data.value, ptro_gen_valor_decimales_d);
                        }
                    },
                    {
                        column: "IntVrImpuesto1",
                        summaryType: "sum",
                        displayFormat: "{0}",
                        customizeText: function (data) {
                            return FormatoHgi.monto(data.value, ptro_gen_valor_decimales_d);
                        }
                    },
                    {
                        name: "diferencia",
                        column: "IntTotal",
                        summaryType: "sum",
                        displayFormat: "$ {0}",
                        cssClass: "DifenciaPagoDocumentos",
                        customizeText: function (data) {
                            var montoTexto = FormatoHgi.monto(data.value, ptro_gen_valor_decimales_d);

                            // Reemplazar puntos de miles y convertir coma decimal a punto
                            var montoLimpio = montoTexto.replace(/\./g, '').replace(',', '.');

                            // Convertir a número
                            var total_IntTotal = parseFloat(montoLimpio);
                            $("#PuntoDeVenta_Total").dxNumberBox({ value: total_IntTotal });

                            return FormatoHgi.monto(data.value, ptro_gen_valor_decimales_d);
                        }
                    },
                ]
            }
            , masterDetail: {
                enabled: true,
                template(container, options) {
                    const det = options.data;
                    if (!puedeExpandir(options.data)) return; // sin contenido = no detalle




                    $.ajax({
                        url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosDetalle/ConsultarDetalleEnsamble?codigo_transaccion=' + det.IntTransaccion + '&codigo_documento=' + det.IntDocumento + '&codigo_producto=' + det.IdSeguridad, type: 'GET',
                        headers:
                        {
                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                        },
                        success: function (datos) {

                            if (datos.length > 0) {
                                $('<div>')
                                    .addClass('master-detail-caption')
                                    .text(' Detalle del Producto Ensamblado: ' + det.StrDescripcion)
                                    .appendTo(container);

                                $('<div>').dxDataGrid({
                                    columnAutoWidth: true,
                                    rowAlternationEnabled: true,
                                    showRowLines: true,
                                    showColumnLines: true,
                                    showBorders: true,
                                    focusedRowEnabled: false,
                                    noDataText: "Sin productos para mostrar",
                                    width: '100%',
                                    showBorders: true,
                                    showColumnHeaders: true,
                                    columns: [
                                        //Consecutivo
                                        {
                                            caption: "ID",
                                            allowFiltering: false,
                                            allowSorting: false,
                                            alignment: 'center',
                                            cellTemplate: function (container, options) {
                                                if (!options.row.isNewRow) {
                                                    // Obtener consecutivo
                                                    consecutivoProducto_PuntoVenta = (options.row.loadIndex + 1);

                                                    // Mostrar consecutivo
                                                    $('<span>' + (consecutivoProducto_PuntoVenta) + '</span>').appendTo(container);
                                                }
                                            },
                                            allowEditing: false,
                                        },
                                        //Código Producto
                                        {
                                            caption: "Producto",
                                            dataField: "StrProducto",
                                            allowFiltering: true,
                                            allowSorting: false,
                                            alignment: 'right',
                                        },
                                        //Nombre Producto
                                        {
                                            caption: "Descripción",
                                            dataField: "StrDescripcion",
                                            allowFiltering: false,
                                            allowSorting: false,
                                        },
                                        //Producto Gratis
                                        {
                                            caption: "Gratis",
                                            dataField: "IntGratis",
                                            visible: configuracion_transaccion_puntoventa.det_mostrar_producto_gratis,
                                            allowFiltering: true,
                                            allowSorting: false,
                                            disabled: !data.habilitar_documento,
                                            alignment: 'center',
                                        },
                                        //Producto Cubiertos (Dias sin Iva)
                                        {
                                            caption: "Cubierto",
                                            dataField: "IntBienCubierto",
                                            visible: configuracion_transaccion_puntoventa.det_producto_cubierto,
                                            allowFiltering: false,
                                            allowSorting: false,
                                            alignment: 'center',
                                            disabled: !data.habilitar_documento,
                                        },
                                        //Lote
                                        {
                                            caption: (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) ? Valores_Defecto.StrNombreLote : "",
                                            dataField: "StrLote",
                                            allowFiltering: true,
                                            allowSorting: false,
                                            disabled: !data.habilitar_documento,
                                            visible: (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) ? true : false,
                                            alignment: 'right',
                                        },
                                        //Talla
                                        {
                                            caption: (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) ? Valores_Defecto.StrInvDesTalla : "",
                                            dataField: "StrTalla",
                                            allowFiltering: true,
                                            allowSorting: false,
                                            disabled: !data.habilitar_documento,
                                            visible: (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) ? true : false,
                                            alignment: 'right',
                                        },
                                        //Color
                                        {
                                            caption: (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) ? Valores_Defecto.StrInvDesColor : "",
                                            dataField: "StrColor",
                                            allowFiltering: true,
                                            allowSorting: false,
                                            disabled: !data.habilitar_documento,
                                            visible: (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) ? true : false,
                                            alignment: 'right',
                                        },
                                        //Maneja Serie
                                        {
                                            caption: (configuracion_transaccion_puntoventa.det_mostrar_serie) ? ptro_gen_StrDescSerie : "",
                                            dataField: "StrSerie",
                                            allowFiltering: false,
                                            allowSorting: false,
                                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                                            visible: configuracion_transaccion_puntoventa.det_mostrar_serie,
                                            alignment: 'right',
                                        },
                                        //Serie1
                                        {
                                            caption: (configuracion_transaccion_puntoventa.det_mostrar_serie1) ? ptro_gen_StrDescSerie1 : "",
                                            dataField: "StrSerie1",
                                            allowFiltering: false,
                                            allowSorting: false,
                                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                                            visible: configuracion_transaccion_puntoventa.det_mostrar_serie1,
                                            alignment: 'right',
                                        },
                                        //Serie2
                                        {
                                            caption: (configuracion_transaccion_puntoventa.det_mostrar_serie2) ? ptro_gen_StrDescSerie2 : "",
                                            dataField: "StrSerie2",
                                            allowFiltering: false,
                                            allowSorting: false,
                                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                                            visible: configuracion_transaccion_puntoventa.det_mostrar_serie2,
                                            alignment: 'right',
                                        },
                                        //Serie3
                                        {
                                            caption: (configuracion_transaccion_puntoventa.det_mostrar_serie3) ? ptro_gen_StrDescSerie3 : "",
                                            dataField: "StrSerie3",
                                            allowFiltering: false,
                                            allowSorting: false,
                                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                                            visible: configuracion_transaccion_puntoventa.det_mostrar_serie3,
                                            alignment: 'right',
                                        },
                                        //Cantidad
                                        {
                                            caption: "Cantidad",
                                            dataField: "IntCantidad",
                                            allowFiltering: true,
                                            allowSorting: false,
                                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica || (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor == 1)) ? true : false,
                                            alignment: 'right',
                                            format: {
                                                type: "fixedPoint",
                                                precision: ptro_gen_cantidad_decimales
                                            },
                                        },
                                        //Factor
                                        {
                                            caption: configuracion_transaccion_puntoventa.det_str_factor,
                                            dataField: "IntFactor",
                                            allowFiltering: true,
                                            allowSorting: false,
                                            disabled: (!data.habilitar_documento) ? true : (configuracion_transaccion_puntoventa.asigna_factor == 2) ? true : false,
                                            visible: (configuracion_transaccion_puntoventa.det_mostrar_factor) ? true : false,
                                            alignment: 'right',
                                        },
                                        //Vr Unitario
                                        {
                                            caption: "Valor unitario",
                                            dataField: "IntValorUnitario",
                                            allowFiltering: false,
                                            allowSorting: false,
                                            disabled: (!data.habilitar_documento) ? true : (!configuracion_transaccion_puntoventa.compra_electronica) ? false : true,
                                            format: {
                                                type: "fixedPoint",
                                                precision: ptro_gen_valor_decimales_d
                                            },
                                        },
                                        //Vr Total
                                        {
                                            caption: "Valor",
                                            dataField: "IntValorTotal",
                                            allowFiltering: false,
                                            allowSorting: false,
                                            //cellClass: "columna-valor-azul",
                                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                                            format: {
                                                type: "fixedPoint",
                                                precision: ptro_gen_valor_decimales_d
                                            },
                                        },
                                        //PDes
                                        {
                                            caption: "% descuento",
                                            dataField: "IntPorDescuento",
                                            allowFiltering: false,
                                            allowSorting: false,
                                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                                            visible: configuracion_transaccion_puntoventa.det_mostrar_pordesc,
                                            format: {
                                                type: "percent",
                                                precision: ptro_gen_porcentaje_decimales
                                            },
                                        },
                                        //Vr Des
                                        {
                                            caption: "Valor descuento",
                                            dataField: "IntValorDescuento",
                                            allowFiltering: false,
                                            allowSorting: false,
                                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                                            visible: configuracion_transaccion_puntoventa.det_mostrar_valordesc,
                                            format: {
                                                type: "fixedPoint",
                                                precision: ptro_gen_valor_decimales_d
                                            },
                                        },
                                        //Vr Iva
                                        {
                                            caption: "IVA",
                                            dataField: "IntValorIva",
                                            allowFiltering: false,
                                            allowSorting: false,
                                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                                            format: {
                                                type: "fixedPoint",
                                                precision: ptro_gen_valor_decimales_d
                                            },
                                        },
                                        //Vr Impuesto1
                                        {
                                            caption: "Impuesto1",
                                            dataField: "IntVrImpuesto1",
                                            allowFiltering: false,
                                            allowSorting: false,
                                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                                            visible: configuracion_transaccion_puntoventa.det_mostrar_vrimpuesto1,
                                            format: {
                                                type: "fixedPoint",
                                                precision: ptro_gen_valor_decimales_d
                                            },
                                        },
                                        //Vr Impuesto2
                                        {
                                            caption: "Impuesto2",
                                            dataField: "IntVrImpuesto2",
                                            allowFiltering: false,
                                            allowSorting: false,
                                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                                            visible: configuracion_transaccion_puntoventa.det_mostrar_vrimpuesto2,
                                            format: {
                                                type: "fixedPoint",
                                                precision: ptro_gen_valor_decimales_d
                                            },
                                        },
                                        //Sucursal
                                        {
                                            caption: "Sucursal",
                                            dataField: "StrSucursal",
                                            //fixed: true,                                        
                                            allowFiltering: false,
                                            allowSorting: false,
                                            disabled: !data.habilitar_documento,
                                            visible: configuracion_transaccion_puntoventa.det_mostrar_sucursal,
                                            alignment: 'right',
                                        },
                                        //Ccosto
                                        {
                                            caption: "Centro de costo",
                                            dataField: "StrCCosto",
                                            //fixed: true,                                        
                                            allowFiltering: false,
                                            allowSorting: false,
                                            disabled: !data.habilitar_documento,
                                            visible: configuracion_transaccion_puntoventa.det_mostrar_ccosto,
                                            alignment: 'right',
                                        },
                                        //SubCcosto
                                        {
                                            caption: "Subcentro de costo",
                                            dataField: "StrSubCCosto",
                                            //fixed: true,                                        
                                            allowFiltering: false,
                                            allowSorting: false,
                                            disabled: !data.habilitar_documento,
                                            visible: configuracion_transaccion_puntoventa.det_mostrar_subccosto,
                                            alignment: 'right',
                                        },
                                        //Vr Costo
                                        {
                                            caption: "Costo",
                                            dataField: "IntValorCosto",
                                            allowFiltering: false,
                                            allowSorting: false,
                                            disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
                                            visible: configuracion_transaccion_puntoventa.det_mostrar_costo,
                                            format: {
                                                type: "fixedPoint",
                                                precision: ptro_gen_valor_decimales_d
                                            },
                                        },
                                        //Vr Imp. Plastico
                                        {
                                            caption: "Imp. Plástico",
                                            dataField: "IntValorImpPlastico",
                                            allowFiltering: false,
                                            allowSorting: false,
                                            disabled: !data.habilitar_documento,
                                            visible: configuracion_transaccion_puntoventa.det_mostrar_impPlastico,
                                            format: {
                                                type: "fixedPoint",
                                                precision: ptro_gen_valor_decimales_d
                                            },
                                        },
                                        // Total
                                        {
                                            caption: "Total",
                                            dataField: "IntTotal",
                                            allowFiltering: false,
                                            allowSorting: false,
                                            format: {
                                                type: "fixedPoint",
                                                precision: ptro_gen_valor_decimales_d
                                            },
                                        },
                                        ////Botón Info
                                        //{
                                        //    width: 35,
                                        //    disabled: !data.habilitar_documento,
                                        //    visible: configuracion_transaccion_puntoventa.existencia,
                                        //    alignment: 'center',
                                        //    cellTemplate: function (container, options) {


                                        //        Info = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "" && data.habilitar_documento) ? "visibility" : "hidden";
                                        //        $("<div style='scale: 1.2;'>")
                                        //            .append($('<a style="visibility:' + Info + '; text-decoration: none;" title="Ver Existencias del Producto" class="dx-link dx-link-info dx-icon-info"></a>;').dxButton({
                                        //                onClick: function () {

                                        //                    $("#PuntoDeVenta_Modal_Existencias_Descripcion_Producto").text(options.data.StrDescripcion);
                                        //                    $("#PuntoDeVenta_Modal_Existencias_Producto").text("");
                                        //                    $("#PuntoDeVenta_Modal_Existencias_Lote").text("");

                                        //                    SrvProductos.ConsultarExistencia(options.data.StrProducto, options.data.IntTransaccion, $("#PuntoDeVenta_Bodega").dxLookup("instance").option().value).then(function (data) {
                                        //                        var existencia = (data.inventario == undefined) ? '' : data.inventario;
                                        //                        $("#PuntoDeVenta_Modal_Existencias_Producto").text("Existencia Producto : " + existencia);
                                        //                    });


                                        //                    if (configuracion_transaccion_puntoventa.det_mostrar_lote || configuracion_transaccion_puntoventa.det_mostrar_talla || configuracion_transaccion_puntoventa.det_mostrar_color) {

                                        //                        SrvProductos.ConsultarExistenciaxlotes(options.data.StrProducto, options.data.IntTransaccion, $("#PuntoDeVenta_Bodega").dxLookup("instance").option().value, options.data.StrLote, options.data.StrTalla, options.data.StrColor).then(function (data) {
                                        //                            var existencia = (data.inventario == undefined) ? '' : data.inventario;
                                        //                            var lote = "";
                                        //                            if (configuracion_transaccion_puntoventa.det_mostrar_lote) {
                                        //                                lote = "Lote : " + options.data.StrLote + " ";
                                        //                            }

                                        //                            var talla = "";
                                        //                            if (configuracion_transaccion_puntoventa.det_mostrar_talla) {
                                        //                                talla = "Talla : " + options.data.StrTalla + " ";
                                        //                            }

                                        //                            var color = "";
                                        //                            if (configuracion_transaccion_puntoventa.det_mostrar_color) {
                                        //                                color = "Color : " + options.data.StrColor + " ";
                                        //                            }

                                        //                            $("#PuntoDeVenta_Modal_Existencias_Lote")
                                        //                                .text(lote + talla + color);

                                        //                            $("#PuntoDeVenta_Modal_Existencias_Lote_Detalle")
                                        //                                .text("Existencia :" + existencia);
                                        //                        });
                                        //                    }
                                        //                    abrirModalNew("PuntoDeVenta_modal_detalle_Informacion_Existencias");
                                        //                    document.querySelector('#PuntoDeVenta_modal_detalle_Informacion_Existencias .modal-dialog').style.marginRight = '0px';

                                        //                }
                                        //            }).removeClass("dx-button dx-button-normal dx-widget")
                                        //            ).appendTo(container);
                                        //    }
                                        //},

                                    ],
                                    dataSource: new DevExpress.data.DataSource({
                                        store: new DevExpress.data.ArrayStore({
                                            key: 'IdSeguridad',
                                            data: datos,
                                        }),
                                    }),
                                }).appendTo(container);

                            } else {
                                $('<div>')
                                    .addClass('master-detail-caption')
                                    .text(' Producto ensamblado sin detalles ')
                                    .appendTo(container);
                            }
                        }
                    });


                },
            },
        });

        setTimeout(function () {
            var grid = $("#PuntoDeVenta_GridProductosConsulta").dxDataGrid("instance");
            var rowCount = grid.totalCount();

            if (rowCount > 0) {
                grid.getScrollable().scrollToElement(
                    grid.getRowElement(rowCount - 1)
                );
            }
        }, 100);
    }

    //Accion true - Editar, false - Elminar
    function AbrirModalSupervisor(data, accion) {
        abrirModalNew('modal_supervisor')

        LimpiarCamposSupervisor();

        $("#Btn_Supervisor_Aceptar").dxButton({
            icon: "check",
            text: "Ingresar",
            type: "success",
            tabIndex: 26885503,
            validationGroup: GrupoValidarLoginSupervisor,
            onClick: function (e) {
                // Usuario supervisor
                $("#PuntoDeventa_Supervisor_User").dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarLoginSupervisor,
                    validationRules: [{
                        type: "required",
                        message: "Usuario supervisor requerido."
                    }]
                });
                // Pass supervisor
                $('#PuntoDeventa_Supervisor_Pass').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarLoginSupervisor,
                    validationRules: [{
                        type: "required",
                        message: "Contraseña requerida."
                    }]
                });

                var result = e.validationGroup.validate();
                if (result.isValid) {

                    if (Datos_Supervisor_User.toLowerCase().trim() != Datos_PuntoDeVenta_StrIdUsuario.toLowerCase().trim()) {
                        imagen_de_carga = false;
                        SrvUsuarios.CambioSupervisor(Datos_Supervisor_User, Datos_Supervisor_Pass).then(function (res) {
                            sessionStorage.setItem("Token_add", res.JwtToken);
                            imagen_de_carga = false;
                            SrvOpcionesPorUsuario.ConsultarPorCodigo('26402130').then(function (resp) {
                                imagen_de_carga = true;
                                var modal_permisosUsuario = resp;
                                // Validar si se obtuvieron permisos del usuario
                                if (modal_permisosUsuario && modal_permisosUsuario.length > 0) {
                                    if (accion) {
                                        // Validar si el nuevo usuario tiene permisos de edicion
                                        if (modal_permisosUsuario[0].Editar == true) {
                                            cerrarModal("modal_supervisor")
                                            EditarDetalle(data);
                                        } else {
                                            cerrarModal("modal_supervisor")
                                            limpiarFila_PuntoDeVentaCaptura();
                                            LoadSwalBasic('warning', 'Notificacion', "El usuario no tiene permisos para esta ejecución.", 'btn btn-warning', 'Aceptar');
                                        }
                                    } else {
                                        // Validar si el nuevo usuario tiene permisos de eliminar
                                        if (modal_permisosUsuario[0].Eliminar == true) {
                                            cerrarModal("modal_supervisor")
                                            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDetalle, data.IdSeguridad, CancelarEliminar);
                                        } else {
                                            cerrarModal("modal_supervisor")
                                            limpiarFila_PuntoDeVentaCaptura();
                                            LoadSwalBasic('warning', 'Notificacion', "El usuario no tiene permisos para esta ejecución.", 'btn btn-warning', 'Aceptar');
                                        }
                                    }
                                }
                            });
                        })
                    } else {
                        LimpiarCamposSupervisor();
                        LoadSwalBasic('warning', 'Notificacion', "Usuario actual sin permisos, favor ingresar un usuario con permisos", 'btn btn-warning', 'Aceptar');

                    }
                }
            }
        })
    }

    function CancelarEliminar() {
        sessionStorage.removeItem("Token_add");
    }

    function limpiarFila_PuntoDeVenta(rowIndex) {
        var gridDetalle = $("#PuntoDeVenta_GridProductos").dxDataGrid("instance");
        var fila = gridDetalle.getVisibleRows()[rowIndex].data;
        // Lista de campos a limpiar
        fila.StrProducto = "";
        fila.StrDescripcion = "";
        fila.IntGratis = 0;
        fila.IntBienCubierto = 0;
        fila.IntCantidad = 1;
        fila.IntValorUnitario = 0;
        fila.IntValorUnitarioSin = 0;
        fila.IntValorTotal = 0;
        fila.IntPorDescuento = 0;
        fila.IntValorDescuento = 0;
        fila.IntValorIva = 0;
        fila.IntVrImpuesto1 = 0;
        fila.IntVrImpuesto2 = 0;
        fila.StrLote = "";
        fila.StrTalla = "";
        fila.StrColor = "";
        fila.StrTalla = "";
        fila.StrSerie = "";
        fila.StrSerie1 = "";
        fila.StrSerie2 = "";
        fila.StrSerie3 = "";
        fila.StrSucursal = "";
        fila.StrCCosto = "";
        fila.StrSubCCosto = "";
        fila.CantidadMaxima = 0;
        fila.IdSeguridad = "";

        gridDetalle.refresh();

        setTimeout(function () {
            $('input[accesskey="codigo_producto"]:last').focus();
        }, 500);
    }

    function limpiarFila_PuntoDeVentaCaptura(nuevo_doc) {

        if (nuevo_doc == undefined) {
            nuevo_doc = false;
        }
        //Foco en el producto
        if (!nuevo_doc) {
            $("#txtPuntoDeVenta_Detalle_Producto_cursor_1").focus()
        }

        //Limpiar Campos
        $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val('');
        $("#txtPuntoDeVenta_Detalle_Producto_1").dxTextBox({ value: "", readOnly: false }).dxValidator({ validationRules: [] });
        $("#txtPuntoDeVenta_Detalle_Descripcion_1").text("");
        $("#txtPuntoDeVenta_Detalle_Producto_Gratis_1").dxCheckBox({ value: 0 });
        $("#txtPuntoDeVenta_Detalle_Producto_Cubierto_1").dxCheckBox({ value: 0 });
        $("#txtPuntoDeVenta_Detalle_ValorUnitario_1").dxNumberBox({ value: 0 });
        $("#txtPuntoDeVenta_Detalle_ValorUnitario_Sin_1").dxNumberBox({ value: 0 });
        $("#txtPuntoDeVenta_Detalle_total_1").text(FormatoHgi.monto(0, ptro_gen_valor_decimales_d));
        $("#txtPuntoDeVenta_Detalle_totalF_1").text(FormatoHgi.monto(0, ptro_gen_valor_decimales_d));
        $("#txtPuntoDeVenta_Detalle_Porcentaje_Des_1").dxNumberBox({ value: 0 });
        $("#txtPuntoDeVenta_Detalle_VrDes_1").dxNumberBox({ value: 0 });
        $("#txtPuntoDeVenta_Detalle_VrIva_1").text(FormatoHgi.monto(0, ptro_gen_valor_decimales_d));
        $("#txtPuntoDeVenta_Detalle_VrImpuesto_1").text(FormatoHgi.monto(0, ptro_gen_valor_decimales_d));
        $("#txtPuntoDeVenta_Detalle_VrImpuesto2_1").text(FormatoHgi.monto(0, ptro_gen_valor_decimales_d));
        $("#txtPuntoDeVenta_Detalle_VrImpPlastico_1").text(FormatoHgi.monto(0, ptro_gen_valor_decimales_d));
        $("#txtPuntoDeVenta_Detalle_Lote_1").dxTextBox({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtPuntoDeVenta_Detalle_Talla_1").dxTextBox({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtPuntoDeVenta_Detalle_Color_1").dxTextBox({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtPuntoDeVenta_Detalle_Factor_1").dxNumberBox({ value: 0 });
        $("#txtPuntoDeVenta_Detalle_Serie_1").dxTextBox({ value: "" });
        $("#txtPuntoDeVenta_Detalle_Serie1_1").dxTextBox({ value: "" });
        $("#txtPuntoDeVenta_Detalle_Serie2_1").dxTextBox({ value: "" });
        $("#txtPuntoDeVenta_Detalle_Serie3_1").dxTextBox({ value: "" });
        $("#txtPuntoDeVenta_Detalle_Sucursales_1").dxTextBox({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtPuntoDeVenta_Detalle_Ccosto_1").dxTextBox({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtPuntoDeVenta_Detalle_SubCcosto_1").dxTextBox({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtPuntoDeVenta_Detalle_VrCosto_1").dxNumberBox({ value: 0 });

        detalle.IdSeguridad = "";
        detalle.StrProducto = "";
        detalle.StrDescripcion = "";
        detalle.IntGratis = 0;
        detalle.IntBienCubierto = 0;
        detalle.IntCantidad = 1;
        detalle.IntValorUnitario = 0;
        detalle.IntValorTotal = 0;
        detalle.IntTotal = 0;
        detalle.IntPorDescuento = 0;
        detalle.IntValorDescuento = 0;
        detalle.IntValorIva = 0;
        detalle.IntVrImpuesto1 = 0;
        detalle.IntVrImpuesto2 = 0;
        detalle.IntValorImpPlastico = 0;
        detalle.StrLote = "";
        detalle.StrTalla = "";
        detalle.StrColor = "";
        detalle.IntFactor = 0;
        detalle.StrSerie = "";
        detalle.StrSerie1 = "";
        detalle.StrSerie2 = "";
        detalle.StrSerie3 = "";
        detalle.StrSucursal = "0";
        detalle.StrCCosto = "0";
        detalle.StrSubCCosto = "0";
        detalle.IntValorCosto = 0;

        valor_descuento_max = 0;

        //Se posiciona aca para cuando se dispare el onchange de cantidad ya el producto se encuentre limpio y no haga consultas innecesarias
        $("#txtPuntoDeVenta_Detalle_Cantidad_1").dxNumberBox({ value: 1 }).dxValidator({ validationRules: [] });


        //Ocultar Botón
        setTimeout(function () {
            $("#txtPuntoDeVenta_Detalle_Boton_1").hide();
            $("#txtPuntoDeVenta_Detalle_BotonCancelar_1").hide();
        }, 200);
    }


    function IrAlSiguienteRegistro_PuntoVenta(index) {
        var producto_gratis = (configuracion_transaccion_puntoventa.det_mostrar_producto_gratis) ? false : true;
        //var bien_cubierto = (configuracion_transaccion_puntoventa.det_producto_cubierto) ? false : true;
        var muestra_lote = (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote && prod_maneja_lote_pv == true) ? false : true;
        var muestra_talla = (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) ? false : true;
        var muestra_color = (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) ? false : true;
        var muestra_serie = (configuracion_transaccion_puntoventa.det_mostrar_serie) ? false : true;
        var muestra_serie1 = (configuracion_transaccion_puntoventa.det_mostrar_serie1) ? false : true;
        var muestra_serie2 = (configuracion_transaccion_puntoventa.det_mostrar_serie2) ? false : true;
        var muestra_serie3 = (configuracion_transaccion_puntoventa.det_mostrar_serie3) ? false : true;
        var cantidad = ((configuracion_transaccion_puntoventa.det_asume_cantidad == 1 && prod_maneja_peso_pv == true) || configuracion_transaccion_puntoventa.det_asume_cantidad != 1) ? false : true;
        var muestra_factor = (configuracion_transaccion_puntoventa.det_mostrar_factor && configuracion_transaccion_puntoventa.asigna_factor == 2) ? false : true;
        var valor_unitario = (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) ? false : true;
        var descuento = (configuracion_transaccion_puntoventa.det_capturar_pordesc) ? false : true;
        var valor_descuento = (configuracion_transaccion_puntoventa.det_capturar_valordesc) ? false : true;
        var muestra_sucursal = (configuracion_transaccion_puntoventa.det_mostrar_sucursal) ? false : true;
        var muestra_ccosto = (configuracion_transaccion_puntoventa.det_mostrar_ccosto) ? false : true;
        var muestra_subccosto = (configuracion_transaccion_puntoventa.det_mostrar_subccosto) ? false : true;
        var muestra_costo = (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) ? false : true;


        if (producto_gratis && muestra_lote && muestra_talla && muestra_color && muestra_serie && muestra_serie1 && muestra_serie2 && muestra_serie3 && cantidad && muestra_factor && valor_unitario && descuento && valor_descuento && muestra_sucursal && muestra_ccosto && muestra_subccosto && muestra_costo) {
            $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val('');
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
                title: 'Lista de Precios de ' + producto + ' - ' + $('#txtPuntoDeVenta_Detalle_Descripcion_' + index).text(),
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
            $('#txtPuntoDeVenta_Detalle_ValorUnitario_' + index).dxNumberBox({ value: precio });
            $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_' + index).focus();

            popup.hide();
        });
    }

    function GuardaOActualiza(options) {
        //Crear Nuevo Detalle
        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
            detalle = {
                "IntTransaccion": txt_hgi_PuntoDeVenta_Transaccion,
                "IntDocumento": txt_hgi_PuntoDeVenta_Documento,
                "StrProducto": detalle.StrProducto,
                "StrDescripcion": detalle.StrDescripcion,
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
                "StrSerie": detalle.StrSerie,
                "StrSerie1": detalle.StrSerie1,
                "StrSerie2": detalle.StrSerie2,
                "StrSerie3": detalle.StrSerie3,
            }

            angular.element('#PuntoDeVentaController').scope().GuardarDetalleDocumentoCtrl(detalle);

        } else {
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
                }
                angular.element('#PuntoDeVentaController').scope().GuardarDetalleDocumentoCtrl(detalle, options.row.rowIndex + 1);

            }
        }

    }

    //Eliminar Detalle
    function EliminarDetalle(IdSeguridad) {
        MuestraIndicadorEnTotal();
        imagen_de_carga = false;
        SrvDocumentos.EliminarDetallePOS(IdSeguridad).then(function (data) {
            imagen_de_carga = true;
            AlmacenDocumentos.push([{
                type: "remove",
                key: IdSeguridad
            }]);

            try {
                ConsultarDetalleProductos_PuntoVenta(data);
            } catch (e) { }

            try {
                LlenarEncabezado_Documento_PuntoVenta(data);
            } catch (e) {

            }

            sessionStorage.removeItem("Token_add");
            OcultaIndicadorEnTotal();
        }).catch(function (data) {
            OcultaIndicadorEnTotal();
        });
    }

    //Editar Detalle 
    function EditarDetalle(datos) {
        $("#txtPuntoDeVenta_Detalle_Boton_1").dxButton({ disabled: false });

        if (configuracion_transaccion_puntoventa.det_valida_descmax) {
            imagen_de_carga = false;
            SrvProductos.ValidaDescuentoMaximo(1, datos.IntPorDescuento, txt_hgi_PuntoDeVenta_Tercero, datos.StrProducto, datos.StrLote, txt_hgi_PuntoDeVenta_Transaccion).then(function (resp_max) {
                valor_descuento_max = resp_max.descuento_maximo

                $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val(datos.StrProducto);
                $("#txtPuntoDeVenta_Detalle_Producto_1").dxTextBox({ readOnly: true });
                $("#txtPuntoDeVenta_Detalle_Producto_1").dxTextBox("instance").focus();

                $("#txtPuntoDeVenta_Detalle_Descripcion_1").text(datos.StrDescripcion);
                $("#txtPuntoDeVenta_Detalle_Producto_Gratis_1").dxCheckBox({ value: datos.IntGratis });
                $("#txtPuntoDeVenta_Detalle_Producto_Cubierto_1").dxCheckBox({ value: datos.IntBienCubierto });
                $("#txtPuntoDeVenta_Detalle_Cantidad_1").dxNumberBox({ value: datos.IntCantidad });
                $("#txtPuntoDeVenta_Detalle_ValorUnitario_1").dxNumberBox({ value: datos.IntValorUnitario });
                $("#txtPuntoDeVenta_Detalle_total_1").text(FormatoHgi.monto(datos.IntValorTotal, ptro_gen_valor_decimales_d));
                $("#txtPuntoDeVenta_Detalle_totalF_1").text(FormatoHgi.monto(datos.IntTotal, ptro_gen_valor_decimales_d));
                $("#txtPuntoDeVenta_Detalle_Porcentaje_Des_1").dxNumberBox({ value: datos.IntPorDescuento });
                $("#txtPuntoDeVenta_Detalle_VrDes_1").dxNumberBox({ value: datos.IntValorDescuento });
                $("#txtPuntoDeVenta_Detalle_VrIva_1").text(FormatoHgi.monto(datos.IntValorIva, ptro_gen_valor_decimales_d));
                $("#txtPuntoDeVenta_Detalle_VrImpuesto_1").text(FormatoHgi.monto(datos.IntVrImpuesto1, ptro_gen_valor_decimales_d));
                $("#txtPuntoDeVenta_Detalle_VrImpuesto2_1").text(FormatoHgi.monto(datos.IntVrImpuesto2, ptro_gen_valor_decimales_d));
                $("#txtPuntoDeVenta_Detalle_VrImpPlastico_1").text(FormatoHgi.monto(datos.IntValorImpPlastico, ptro_gen_valor_decimales_d));
                $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').val(datos.StrLote);
                $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').val(datos.StrTalla);
                $('#txtPuntoDeVenta_Detalle_Color_cursor_1').val(datos.StrColor);
                //$("#txtPuntoDeVenta_Detalle_Lote_1").dxTextBox({ value: datos.StrLote });
                //$("#txtPuntoDeVenta_Detalle_Talla_1").dxTextBox({ value: datos.StrTalla });
                //$("#txtPuntoDeVenta_Detalle_Color_1").dxTextBox({ value: datos.StrColor });
                $("#txtPuntoDeVenta_Detalle_Factor_1").dxNumberBox({ value: datos.IntFactor });
                $("#txtPuntoDeVenta_Detalle_Serie_1").dxTextBox({ value: datos.StrSerie });
                $("#txtPuntoDeVenta_Detalle_Serie1_1").dxTextBox({ value: datos.StrSerie1 });
                $("#txtPuntoDeVenta_Detalle_Serie2_1").dxTextBox({ value: datos.StrSerie2 });
                $("#txtPuntoDeVenta_Detalle_Serie3_1").dxTextBox({ value: datos.StrSerie3 });
                $("#txtPuntoDeVenta_Detalle_Sucursales_1").dxTextBox({ value: datos.StrSucursal });
                $("#txtPuntoDeVenta_Detalle_Ccosto_1").dxTextBox({ value: datos.StrCCosto });
                $("#txtPuntoDeVenta_Detalle_SubCcosto_1").dxTextBox({ value: datos.StrSubCCosto });

                $("#txtPuntoDeVenta_Detalle_Boton_1").show();
                $("#txtPuntoDeVenta_Detalle_BotonCancelar_1").show();

                detalle.IntTransaccion = datos.IntTransaccion;
                detalle.IntDocumento = datos.IntDocumento;
                detalle.IdSeguridad = datos.IdSeguridad;
                detalle.StrProducto = datos.StrProducto;
                detalle.StrDescripcion = datos.StrDescripcion;
                detalle.IntGratis = datos.IntGratis;
                detalle.IntBienCubierto = datos.IntBienCubierto;
                detalle.IntCantidad = datos.IntCantidad;
                detalle.IntValorUnitario = datos.IntValorUnitario;
                detalle.IntValorTotal = datos.IntValorTotal;
                detalle.IntTotal = datos.IntTotal;
                detalle.IntPorDescuento = datos.IntPorDescuento;
                detalle.IntValorDescuento = datos.IntValorDescuento;
                detalle.IntValorIva = datos.IntValorIva;
                detalle.IntVrImpuesto1 = datos.IntVrImpuesto1;
                detalle.IntVrImpuesto2 = datos.IntVrImpuesto2;
                detalle.IntValorImpPlastico = datos.IntValorImpPlastico;
                detalle.StrLote = datos.StrLote;
                detalle.StrTalla = datos.StrTalla;
                detalle.StrColor = datos.StrColor;
                detalle.IntFactor = datos.IntFactor;
                detalle.StrSerie = datos.StrSerie;
                detalle.StrSerie1 = datos.StrSerie1;
                detalle.StrSerie2 = datos.StrSerie2;
                detalle.StrSerie3 = datos.StrSerie3;
                detalle.StrSucursal = datos.StrSucursal;
                detalle.StrCCosto = datos.StrCCosto;
                detalle.StrSubCCosto = datos.StrSubCCosto;
            });

        } else {
            $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val(datos.StrProducto);
            $("#txtPuntoDeVenta_Detalle_Producto_1").dxTextBox({ readOnly: true });
            $("#txtPuntoDeVenta_Detalle_Producto_1").dxTextBox("instance").focus();

            $("#txtPuntoDeVenta_Detalle_Descripcion_1").text(datos.StrDescripcion);
            $("#txtPuntoDeVenta_Detalle_Producto_Gratis_1").dxCheckBox({ value: datos.IntGratis });
            $("#txtPuntoDeVenta_Detalle_Producto_Cubierto_1").dxCheckBox({ value: datos.IntBienCubierto });
            $("#txtPuntoDeVenta_Detalle_Cantidad_1").dxNumberBox({ value: datos.IntCantidad });
            $("#txtPuntoDeVenta_Detalle_ValorUnitario_1").dxNumberBox({ value: datos.IntValorUnitario });
            $("#txtPuntoDeVenta_Detalle_total_1").text(FormatoHgi.monto(datos.IntTotal, ptro_gen_valor_decimales_d));
            $("#txtPuntoDeVenta_Detalle_totalF_1").text(FormatoHgi.monto(datos.IntValorTotal, ptro_gen_valor_decimales_d));
            $("#txtPuntoDeVenta_Detalle_Porcentaje_Des_1").dxNumberBox({ value: datos.IntPorDescuento });
            $("#txtPuntoDeVenta_Detalle_VrDes_1").dxNumberBox({ value: datos.IntValorDescuento });
            $("#txtPuntoDeVenta_Detalle_VrIva_1").text(FormatoHgi.monto(datos.IntValorIva, ptro_gen_valor_decimales_d));
            $("#txtPuntoDeVenta_Detalle_VrImpuesto_1").text(FormatoHgi.monto(datos.IntVrImpuesto1, ptro_gen_valor_decimales_d));
            $("#txtPuntoDeVenta_Detalle_VrImpuesto2_1").text(FormatoHgi.monto(datos.IntVrImpuesto2, ptro_gen_valor_decimales_d));
            $("#txtPuntoDeVenta_Detalle_VrImpPlastico_1").text(FormatoHgi.monto(datos.IntValorImpPlastico, ptro_gen_valor_decimales_d));
            $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').val(datos.StrLote);
            $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').val(datos.StrTalla);
            $('#txtPuntoDeVenta_Detalle_Color_cursor_1').val(datos.StrColor);
            //$("#txtPuntoDeVenta_Detalle_Lote_1").dxTextBox({ value: datos.StrLote });
            //$("#txtPuntoDeVenta_Detalle_Talla_1").dxTextBox({ value: datos.StrTalla });
            //$("#txtPuntoDeVenta_Detalle_Color_1").dxTextBox({ value: datos.StrColor });
            $("#txtPuntoDeVenta_Detalle_Factor_1").dxNumberBox({ value: datos.IntFactor });
            $("#txtPuntoDeVenta_Detalle_Serie_1").dxTextBox({ value: datos.StrSerie });
            $("#txtPuntoDeVenta_Detalle_Serie1_1").dxTextBox({ value: datos.StrSerie1 });
            $("#txtPuntoDeVenta_Detalle_Serie2_1").dxTextBox({ value: datos.StrSerie2 });
            $("#txtPuntoDeVenta_Detalle_Serie3_1").dxTextBox({ value: datos.StrSerie3 });
            $("#txtPuntoDeVenta_Detalle_Sucursales_1").dxTextBox({ value: datos.StrSucursal });
            $("#txtPuntoDeVenta_Detalle_Ccosto_1").dxTextBox({ value: datos.StrCCosto });
            $("#txtPuntoDeVenta_Detalle_SubCcosto_1").dxTextBox({ value: datos.StrSubCCosto });

            $("#txtPuntoDeVenta_Detalle_Boton_1").show();
            $("#txtPuntoDeVenta_Detalle_BotonCancelar_1").show();

            detalle.IntTransaccion = datos.IntTransaccion;
            detalle.IntDocumento = datos.IntDocumento;
            detalle.IdSeguridad = datos.IdSeguridad;
            detalle.StrProducto = datos.StrProducto;
            detalle.StrDescripcion = datos.StrDescripcion;
            detalle.IntGratis = datos.IntGratis;
            detalle.IntBienCubierto = datos.IntBienCubierto;
            detalle.IntCantidad = datos.IntCantidad;
            detalle.IntValorUnitario = datos.IntValorUnitario;
            detalle.IntValorTotal = datos.IntValorTotal;
            detalle.IntTotal = datos.IntTotal;
            detalle.IntPorDescuento = datos.IntPorDescuento;
            detalle.IntValorDescuento = datos.IntValorDescuento;
            detalle.IntValorIva = datos.IntValorIva;
            detalle.IntVrImpuesto1 = datos.IntVrImpuesto1;
            detalle.IntVrImpuesto2 = datos.IntVrImpuesto2;
            detalle.IntValorImpPlastico = datos.IntValorImpPlastico;
            detalle.StrLote = datos.StrLote;
            detalle.StrTalla = datos.StrTalla;
            detalle.StrColor = datos.StrColor;
            detalle.IntFactor = datos.IntFactor;
            detalle.StrSerie = datos.StrSerie;
            detalle.StrSerie1 = datos.StrSerie1;
            detalle.StrSerie2 = datos.StrSerie2;
            detalle.StrSerie3 = datos.StrSerie3;
            detalle.StrSucursal = datos.StrSucursal;
            detalle.StrCCosto = datos.StrCCosto;
            detalle.StrSubCCosto = datos.StrSubCCosto;
        }
    }

    /// TOTALES
    //Campos de totales y observaciones
    $("#PuntoDeVenta_Observaciones").dxTextArea({
        label: "Observaciones",
        value: "",
        onValueChanged: function (data) {
            txt_hgi_PuntodeVenta_observaciones = data.value;
        }
    }).dxTextArea("instance");

    $("#PuntoDeVenta_Puntos").dxNumberBox({
        disabled: true,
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
            txt_hgi_PuntodeVenta_puntos = data.value;
        },
    });

    $("#PuntoDeVenta_Totales_Manuales").dxRadioGroup({
        items: datos_totales_manuales,
        layout: "horizontal",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        disabled: !configuracion_transaccion_puntoventa.encabezado_totales_manuales,
        value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, txt_hgi_PuntodeVenta_totales_manuales)].Codigo,
        onValueChanged: function (data) {
            txt_hgi_PuntodeVenta_totales_manuales = data.value;
        },
    });

    $("#PuntoDeVenta_Valor").dxNumberBox({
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

    $("#PuntoDeVenta_totales_Descuento").dxNumberBox({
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

    $("#PuntoDeVenta_SubTotal").dxNumberBox({
        label: "Subtotal",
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

    $("#PuntoDeVenta_Iva").dxNumberBox({
        label: "IVA",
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

    $("#PuntoDeVenta_ImpCon").dxNumberBox({
        label: "Impuesto consumo",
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

    $("#PuntoDeVenta_Total").dxNumberBox({
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "width: 100%; text-align: right; font-weight: bold; padding: 3px 5px;",
        },
        buttons: [{
            name: "loader",
            location: "after",
            options: {
                stylingMode: "text",
                template: () =>
                    $("<div>").dxLoadIndicator({
                        width: 22,
                        height: 22
                    }),
                visible: false
            }
        }]
    });

    //Botón guardar
    $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({
        icon: "save",
        text: "Guardar",
        type: "success",
        validationGroup: ValidarPuntoDeVenta,
        onClick: function (e) {
            sessionStorage.removeItem("Token_add");
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarEncabezado_PuntoVenta();
                //Se debe Validar si se va a colocar dentro del tecla enter del tercero
                $rootScope.PuntoDeVenta_ConsultarProductos();
                $rootScope.ConsultarLotes_PuntoDeVenta("");
                $rootScope.ConsultarTallas_PuntoDeVenta("", "");
                $rootScope.ConsultarColores_PuntoDeVenta("", "", "");
            } else {
                abrirModalNew("modal_Documento_validacion");
            }
        },
    });

    $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({
        icon: "close",
        text: "Eliminar",
        type: "danger",
        visible: false,
        validationGroup: ValidarPuntoDeVenta,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDocumento, txt_hgi_PuntodeVenta_idSeguridad);
            } else {
                abrirModalNew("modal_Documento_validacion");
            }
        }
    });

    //Eliminar Documento
    function EliminarDocumento(IdSeguridad) {
        SrvDocumentos.EliminarPOS(IdSeguridad).then(function (data) {
            try {
                if (data != "" && data != undefined) {
                    LoadSwalBasic('error', 'Proceso', data, 'btn btn-danger', 'Aceptar');
                }

                $scope.PuntoDeVenta_ObtenerConfiguracionTransaccion(txt_hgi_PuntoDeVenta_Transaccion);

            } catch (e) {
            }

        });
    }

    function EliminarDocumentoTemporal(IdSeguridad) {
        SrvDocumentos.EliminarPOS(IdSeguridad).then(function (data) {
            try {
                if (data != "" && data != undefined) {
                    LoadSwalBasic('error', 'Proceso', data, 'btn btn-danger', 'Aceptar');
                }

                elimino_temporal = true;

                $("#PuntoDeVenta_MisTemporales").dxDataGrid('instance').refresh();
                $scope.PuntoDeVenta_ObtenerConfiguracionTransaccion(txt_hgi_PuntoDeVenta_Transaccion)

                setTimeout(function () {
                    var gridInstance = $("#PuntoDeVenta_MisTemporales").dxDataGrid("instance");
                    var data = gridInstance.getDataSource().items();

                    if (data.length == 0) {
                        popup_misTemporales_puntoVenta.hide();
                    }
                }, 1000);




            } catch (e) {
            }

        });
    }

    $("#PuntoDeVenta_BtnDetalleTotales").dxButton({
        icon: "fa fa-eye",
        text: "Totales",
        onClick: function (e) {
            abrirModalNew("PuntoDeVenta_modal_detalle_totales_documento");
            document.querySelector('#PuntoDeVenta_modal_detalle_totales_documento .modal-dialog').style.marginRight = '0px';
        }
    });


    $("#Btn_Detalle_Totales_Cerrar").dxButton({
        icon: "close",
        text: "Cerrar",
        type: "danger",
        onClick: function (e) {
            cerrarModal('PuntoDeVenta_modal_detalle_totales_documento');
        },
    });


    $("#Btn_Detalle_Información_Existencias_Cerrar").dxButton({
        icon: "close",
        text: "Cerrar",
        type: "danger",
        onClick: function (e) {
            cerrarModal('PuntoDeVenta_modal_detalle_Informacion_Existencias');
        },
    });


    // Botón Cerrar
    $("#PuntoDeVenta_BtnSalir").dxButton({
        icon: "fas fa-sign-out-alt",
        text: "Salir",
        type: "default",
        onClick: function (e) {
            sessionStorage.removeItem("Token_add");

            // Salir de pantalla completa
            salirPantallaCompleta();

            if ((txt_hgi_PuntoDeVenta_Documento == null || txt_hgi_PuntoDeVenta_Documento == undefined || txt_hgi_PuntoDeVenta_Documento == '') || (txt_hgi_PuntoDeVenta_Transaccion == null || txt_hgi_PuntoDeVenta_Transaccion == undefined || txt_hgi_PuntoDeVenta_Transaccion == '')) {
                $('#TabsMenu .dx-item.dx-tab.dx-tab-selected .dx-icon-close').click();
            } else {
                SrvDocumentos.ObtenerDocTempSinDetallePOS(Datos_PuntoDeVenta_StrIdCaja, txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento).then(function (res) {
                    $('#TabsMenu .dx-item.dx-tab.dx-tab-selected .dx-icon-close').click();
                });
            }


            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + 'api/Cajas/ActualizarSeleccionDeCaja?StrIdCaja=' + Datos_PuntoDeVenta_StrIdCaja + '&estado=false', type: 'Put',
                headers:
                {
                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                },
                success: function (datos) {

                }
            });


        }
    });

    // Botón Abrir pantalla completa
    $("#PuntoDeVenta_BtnEntrarFullPantalla").dxButton({
        icon: "fullscreen",
        //text: "Abrir pantalla completa",
        visible: false,
        //type: "default",
        onClick: function (e) {
            // Ocultar botón Abrir pantalla completa
            $("#PuntoDeVenta_BtnEntrarFullPantalla").dxButton({ visible: false });

            // Ingresar a pantalla completa
            var elementoHtml = document.documentElement;
            //var elementoHtml = document.getElementById("PuntoDeVenta_FooterDocumento");
            //var elementoHtml = document.getElementById("fullScreen");
            abrirPantallaCompleta(elementoHtml);
        }
    });

    // Botón Salir pantalla completa
    $("#PuntoDeVenta_BtnSalirFullPantalla").dxButton({
        icon: "fullscreen",
        //text: "Salir de pantalla completa",
        visible: true,
        hit: 'Presione este botón o la tecla Esc para salir de la pantalla completa',
        //type: "default",
        onClick: function (e) {
            // Ocultar botón Salir pantalla completa
            $("#PuntoDeVenta_BtnSalirFullPantalla").dxButton({ visible: false });

            // Salir de pantalla completa
            salirPantallaCompleta();
        }
    });

    // Botón Nuevo documento
    $("#PuntoDeVenta_BtnNuevoDocumento").dxButton({
        icon: "add",
        text: "Nuevo",
        //type: "default",
        onClick: function (e) {
            sessionStorage.removeItem("Token_add");
            if (txt_hgi_PuntoDeVenta_Transaccion != null && txt_hgi_PuntoDeVenta_Transaccion != '') {
                $scope.PuntoDeVenta_ObtenerConfiguracionTransaccion(txt_hgi_PuntoDeVenta_Transaccion);
            } else {
                PuntoDeVenta_LimpiarDocumento();
                var indexTransacciones = $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().tabIndex;
                envia_foco_al_siguiente_campo(indexTransacciones - 1);
            }
        }
    });

    // Botón Imprimir documento
    $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({
        icon: "print",
        text: "Imprimir",
        visible: false,
        onClick: function (e) {
            Documento_impreso_pv = true;
            //Actualizar Documento antes de enviar a la DIAN
            try {
                SrvDocumentos.RecalcularValoresPOS(txt_hgi_PuntodeVenta_idSeguridad).then(function (data) {
                    if (configuracion_transaccion_puntoventa.tipo_documento > 0) {

                        if (url_pdf != "" && url_pdf != undefined && url_pdf != null) {
                            $.ajax({
                                url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosElectronicos/ObtenerURLArchivo', type: 'POST',
                                data: {
                                    id_transaccion: txt_hgi_PuntoDeVenta_Transaccion,
                                    doc_idSeguridad: txt_hgi_PuntodeVenta_idSeguridad,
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
                            SrvDocumentosElectronicos.ObtenerDocumento(txt_hgi_PuntodeVenta_idSeguridad, txt_hgi_PuntoDeVenta_Transaccion).then(function (data) {

                                //PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntodeVenta_idSeguridad);
                                if (data.Ruta_Plataforma != "No se encontró una configuración para el ambiente y la versión solicitados.") {
                                    window.open(data.Ruta_Plataforma + "/Views/ReportDesigner/ReportViewer.aspx?Documento=" + data.Documento + "&Configuracion=" + data.Configuracion);
                                } else {
                                    LoadSwalBasic('error', 'Proceso', "Debe configurar un ambiente en la transacción", 'btn btn-danger', 'Aceptar');
                                }
                            });

                        }
                        //$('<form method="post" action="http://habilitacion.mifacturaenlinea.com.co/Views/ReportDesigner/ReportViewer.aspx" target="TheWindow"> <input type="hidden" name="Documento" value="' + data + '"></form>').appendTo('body').submit().remove();			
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
                                    id_seguridad: txt_hgi_PuntodeVenta_idSeguridad,
                                    tipo_documento: configuracion_transaccion_puntoventa.tipo_transaccion,
                                    codigo_transaccion: txt_hgi_PuntoDeVenta_Transaccion,
                                    numero_documento: txt_hgi_PuntoDeVenta_Documento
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

    //// Botón Abrir cajón
    //$("#PuntoDeVenta_BtnAbrirCajon").dxButton({
    //    icon: "print",
    //    text: "Abrir cajón",
    //    visible: true,
    //    onClick: function (e) {
    //        //Documento_impreso_pv = true;
    //        //Actualizar Documento antes de enviar a la DIAN
    //        //try {
    //        //    SrvDocumentos.RecalcularValoresPOS(txt_hgi_PuntodeVenta_idSeguridad).then(function (data) {
    //        //        if (configuracion_transaccion_puntoventa.tipo_documento > 0) {

    //        //            if (url_pdf != "" && url_pdf != undefined && url_pdf != null) {
    //        //                $.ajax({
    //        //                    url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosElectronicos/ObtenerURLArchivo', type: 'POST',
    //        //                    data: {
    //        //                        id_transaccion: txt_hgi_PuntoDeVenta_Transaccion,
    //        //                        doc_idSeguridad: txt_hgi_PuntodeVenta_idSeguridad,
    //        //                        url_archivo: url_pdf,
    //        //                        tipo: 0
    //        //                    },
    //        //                    headers:
    //		//					{
    //		//					    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
    //		//					},
    //        //                    success: function (datos) {
    //        //                        //Abrimos url del archivo
    //        //                        window.open(datos);
    //        //                    }
    //        //                });
    //        //            } else {
    //        //                SrvDocumentosElectronicos.ObtenerDocumento(txt_hgi_PuntodeVenta_idSeguridad, txt_hgi_PuntoDeVenta_Transaccion).then(function (data) {

    //        //                    //PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntodeVenta_idSeguridad);
    //        //                    if (data.Ruta_Plataforma != "No se encontró una configuración para el ambiente y la versión solicitados.") {
    //        //                        window.open(data.Ruta_Plataforma + "/Views/ReportDesigner/ReportViewer.aspx?Documento=" + data.Documento + "&Configuracion=" + data.Configuracion);
    //        //                    } else {
    //        //                        LoadSwalBasic('error', 'Proceso', "Debe configurar un ambiente en la transacción", 'btn btn-danger', 'Aceptar');
    //        //                    }
    //        //                });

    //        //            }
    //        //            //$('<form method="post" action="http://habilitacion.mifacturaenlinea.com.co/Views/ReportDesigner/ReportViewer.aspx" target="TheWindow"> <input type="hidden" name="Documento" value="' + data + '"></form>').appendTo('body').submit().remove();
    //        //        }
    //        //        else {

    //        //            $.ajax({
    //        //                url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
    //        //                headers:
    //		//				{
    //		//				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
    //		//				},
    //        //                success: function (datos) {

    //        //                    OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
    //        //                        auth: JSON.stringify(datos),
    //        //                        id_seguridad: txt_hgi_PuntodeVenta_idSeguridad,
    //        //                        tipo_documento: configuracion_transaccion_puntoventa.tipo_transaccion,
    //        //                        codigo_transaccion: txt_hgi_PuntoDeVenta_Transaccion,
    //        //                        numero_documento: txt_hgi_PuntoDeVenta_Documento
    //        //                    });

    //        //                }
    //        //            });
    //        //        }
    //        //    });
    //        //} catch (e) {
    //        //    console.log(" Error en proceso RecalcularValores : ", e);
    //        //}
    //    }
    //});

    /**
    * Estado caja
    */
    $(".EstadoMovimientosCaja_Base_puntoVenta").dxNumberBox({
        label: "Base Inicial",
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "padding: 0; text-align:right; font-size: 28px;",
        },
    });

    $(".EstadoMovimientosCaja_EfectivoCaja_puntoVenta").dxNumberBox({
        label: "Efectivo en Caja",
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "padding: 0; text-align:right; font-size: 28px;",
        },
    });

    $(".EstadoMovimientosCaja_Ventas_puntoVenta").dxNumberBox({
        visible: false,
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "padding: 0; text-align:right; font-size: 28px;",
        },
    });

    $(".EstadoMovimientosCaja_Recaudos_puntoVenta").dxNumberBox({
        visible: false,
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "padding: 0; text-align:right; font-size: 28px;",
        },
    });

    $(".EstadoMovimientosCaja_Retiros_puntoVenta").dxNumberBox({
        visible: false,
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "padding: 0; text-align:right; font-size: 28px;",
        },
    });

    $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox({
        visible: false,
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "padding: 0; text-align:right; font-size: 28px;",
        },
    });

    // Botón Estado caja
    $("#BtnPuntoDeVenta_EstadoCaja").dxButton({
        icon: "fas fa-file-invoice-dollar",
        text: "Detalle caja",
        visible: false,
        onClick: function (e) {
            popup_estadocaja.show();
            // Mostrar Estado caja
            $(".estado_caja_container_puntoVenta").show();
            Maestro_MovimientosCaja_ObtenerEstadoCaja(Datos_PuntoDeVenta_StrIdCaja);
        }
    });

    // Botón Consulta Producto
    $("#BtnPuntoDeVenta_ConsultaProd").dxButton({
        icon: "search",
        text: "Consulta Producto",
        visible: false,
        onClick: function (e) {
            popup_consulta_prod.show();
        }
    });

    // Botón Movimientos
    $("#BtnPuntoDeVenta_Movimientos").dxButton({
        icon: "sorted",
        text: "Movimientos",
        visible: false,
        onClick: function (e) {
            var movimientosSeleccionados = new Set();
            popup_movimientos.show();
            limpiarmodalMovimientos();

            // Transacción
            CargarListaLookupCD("/api/Transacciones/ObtenerLista?tipo=2", "Movimientos_Transaccion_puntoVenta", "Transacciones", "IntIdTransaccion", "StrDescripcion", 40000);
            $("#Movimientos_Transaccion_puntoVenta").dxLookup({
                label: "Transacción",
                placeholder: "",
                tabIndex: 40000,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                onValueChanged: function (e) {
                    Movimientos_Transaccion = e.value;

                    if ((Movimientos_Tercero != null && Movimientos_Tercero != "") && (Movimientos_Transaccion != null && Movimientos_Transaccion != "")) {
                        SrvDocPagos.ObtenerCarteraTercero(Movimientos_Transaccion, 0, Movimientos_Tercero, false).then(function (data) {
                            $("#gridMovimientosCartera_puntoVenta").dxDataGrid({ dataSource: data });
                            lista_movimientos_cartera = [];
                        });
                    } else {
                        $("#gridMovimientosCartera_puntoVenta").dxDataGrid({ dataSource: [] });
                        lista_movimientos_cartera = [];
                    }

                    // Validar campo vacío
                    $("#Movimientos_Transaccion_puntoVenta").dxLookup({}).dxValidator({
                        validationGroup: ValidarMovimientosPV,
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Transacción es requerido'
                            }
                        ]
                    });
                },
            }).dxValidator({
                validationGroup: ValidarMovimientosPV,
            });

            // Tercero
            CargarListaLookup("/api/Terceros/Obtener?valida_permiso=false", "Movimientos_Tercero_puntoVenta", "Tercero", "StrIdTercero", "StrNombre", 40001);
            $("#Movimientos_Tercero_puntoVenta").dxLookup({
                label: "Tercero",
                placeholder: "",
                tabIndex: 40001,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                onValueChanged: function (e) {
                    Movimientos_Tercero = e.value;

                    if ((Movimientos_Tercero != null && Movimientos_Tercero != "") && (Movimientos_Transaccion != null && Movimientos_Transaccion != "")) {
                        SrvDocPagos.ObtenerCarteraTercero(Movimientos_Transaccion, 0, Movimientos_Tercero, false).then(function (data) {
                            $("#gridMovimientosCartera_puntoVenta").dxDataGrid({ dataSource: data });
                            lista_movimientos_cartera = [];
                        });
                    } else {
                        $("#gridMovimientosCartera_puntoVenta").dxDataGrid({ dataSource: [] });
                        lista_movimientos_cartera = [];
                    }

                    // Validar campo vacío
                    $("#Movimientos_Tercero_puntoVenta").dxLookup({}).dxValidator({
                        validationGroup: ValidarMovimientosPV,
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Tercero es requerido'
                            }
                        ]
                    });
                },
            }).dxValidator({
                validationGroup: ValidarMovimientosPV,
            });

            // Forma de pago
            CargarListaLookup("/api/FormasPago/ConsultarNew?valida_permiso=false", "Movimientos_FormaPago_puntoVenta", "Formas de Pago", "IntIdFormaPago", "StrDescripcion", 40002);
            $("#Movimientos_FormaPago_puntoVenta").dxLookup({
                label: "Forma Pago",
                placeholder: "",
                value: Number(Valores_Defecto.TblFormasDePAgoDef),
                tabIndex: 40002,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                onValueChanged: function (e) {
                    Movimientos_FormaPago = e.value;

                    $("#Movimientos_Banco_puntoVenta").dxLookup({ value: $rootScope.BuscarBancoDefecto(e.value) });

                    //Validar campo vacío
                    $("#Movimientos_FormaPago_puntoVenta").dxLookup({}).dxValidator({
                        validationGroup: ValidarMovimientosPV,
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Forma de Pago es requerido'
                            }
                        ]
                    });
                },
            }).dxValidator({
                validationGroup: ValidarMovimientosPV,
            });

            // Banco
            CargarListaLookup("/api/Bancos/ConsultarNew?valida_permiso=false", "Movimientos_Banco_puntoVenta", "Bancos", "StrIdBanco", "StrDescripcion", 40003);
            $("#Movimientos_Banco_puntoVenta").dxLookup({
                label: "Banco",
                placeholder: "",
                value: bancoForPagoDef,
                tabIndex: 40003,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                onValueChanged: function (e) {
                    Movimientos_Banco = e.value;

                    // Validar campo vacío
                    $("#Movimientos_Banco_puntoVenta").dxLookup({}).dxValidator({
                        validationGroup: ValidarMovimientosPV,
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Banco es requerido'
                            }
                        ]
                    });
                },
            }).dxValidator({
                validationGroup: ValidarMovimientosPV,
            });

            // Concepto
            CargarListaLookup("/api/ConceptosPago/ConsultarNew?valida_permiso=false", "Movimientos_Concepto_puntoVenta", "Conceptos de Pago", "StrIdConceptoPago", "StrDescripcion", 40004);
            $("#Movimientos_Concepto_puntoVenta").dxLookup({
                label: "Concepto",
                placeholder: "",
                tabIndex: 40004,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                onValueChanged: function (e) {
                    Movimientos_Concepto = e.value;

                    // Validar campo vacío
                    $("#Movimientos_Concepto_puntoVenta").dxLookup({}).dxValidator({
                        validationGroup: ValidarMovimientosPV,
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Concepto es requerido'
                            }
                        ]
                    });
                },
            }).dxValidator({
                validationGroup: ValidarMovimientosPV,
            });

            $("#gridMovimientosCartera_puntoVenta").dxDataGrid({
                height: 164,
                dataSource: new DevExpress.data.DataSource({
                    store: new DevExpress.data.ArrayStore({
                        data: [],
                        key: 'Guid'
                    })
                }),
                keyExpr: 'Guid',
                paging: {
                    enabled: false
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                editing: {
                    mode: 'cell',
                    allowUpdating: true,
                    allowAdding: false,
                    allowDeleting: false
                },
                onEditorPreparing: function (e) {
                    if (e.parentType === "dataRow" && e.dataField === "Aplicar") {

                        const guid = e.row.data.Guid;

                        const estaSeleccionada = movimientosSeleccionados.has(guid);

                        if (!estaSeleccionada) {
                            DevExpress.ui.notify("Para modificar el valor debes marcar el movimiento en la columna «Seleccionar».", "warning", 3000);

                            e.editorOptions.readOnly = true;
                        }
                    }
                },
                columns: [
                    {
                        caption: "Seleccionar",
                        width: 'auto',
                        alignment: 'center',
                        cellTemplate: function (container, options) {
                            const gridInstance = $("#gridMovimientosCartera_puntoVenta").dxDataGrid("instance");
                            const guid = options.data.Guid;
                            const estaSeleccionado = movimientosSeleccionados.has(guid);

                            $('<div id="chkCarteraPV_' + options.rowIndex + '"></div>').dxCheckBox({
                                name: "chkCarteraPV_" + options.rowIndex,
                                value: estaSeleccionado,
                                onValueChanged: function (e) {
                                    if (e.value) {
                                        movimientosSeleccionados.add(guid);
                                        options.data.Aplicar = options.data.Valor;
                                        gridInstance.cellValue(options.rowIndex, "Aplicar", options.data.Valor);
                                    } else {
                                        movimientosSeleccionados.delete(guid);
                                        options.data.Aplicar = 0;
                                        gridInstance.cellValue(options.rowIndex, "Aplicar", 0);
                                    }

                                    lista_movimientos_cartera = [];
                                }
                            }).appendTo(container);
                        },
                    },
                    {
                        dataField: "Tr",
                        caption: "Transacción",
                        allowEditing: false
                    },
                    {
                        caption: "Des",
                        dataField: "Des",
                        allowEditing: false
                    },
                    {
                        caption: "Doc",
                        dataField: "Doc",
                        allowEditing: false
                    },
                    {
                        caption: "Edad",
                        dataField: "Edad",
                        allowEditing: false
                    },
                    {
                        caption: "Valor Cartera",
                        dataField: "Valor",
                        format: 'currency',
                        allowEditing: false,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales,
                        },
                        editorOptions: {
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_valor_decimales,
                            }
                        },
                    },
                    {
                        caption: "Valor Aplicar",
                        dataField: "Aplicar",
                        format: 'currency',
                        allowEditing: true,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales,
                        },
                        editorOptions: {
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_valor_decimales,
                            },
                        },
                        validationRules: [
                            {
                                type: 'custom',
                                reevaluate: true,
                                validationCallback: function (e) {
                                    const aplicar = e.value || 0;
                                    const valor = e.data.Valor || 0;
                                    var max = 0;
                                    var min = 0;

                                    if (valor > 0) {
                                        max = valor;
                                    } else {
                                        min = valor;
                                    }

                                    if (valor > 0) {
                                        if (aplicar > max || aplicar < 0) {
                                            return false;
                                        }
                                    } else {
                                        if (min > aplicar || aplicar > 0) {
                                            return false;
                                        }
                                    }

                                    return true;
                                },
                                message: 'Valor a aplicar no puede superar el valor en cartera.'
                            }
                        ]
                    }
                ],
            });

            $("#BtnCargarCateraMovimientos_puntoVenta").dxButton({
                text: "Actualizar Cartera",
                type: "default",
                visible: true,
                onClick: function (e) {
                    if ((Movimientos_Tercero != null && Movimientos_Tercero != "") && (Movimientos_Transaccion != null && Movimientos_Transaccion != "")) {
                        SrvDocPagos.ObtenerCarteraTercero(Movimientos_Transaccion, 0, Movimientos_Tercero, false).then(function (data) {
                            $("#gridMovimientosCartera_puntoVenta").dxDataGrid({ dataSource: data });
                        });
                    }
                }
            });

            $("#BtnConfirmarMovimientos_puntoVenta").dxButton({
                icon: "check",
                text: "Aceptar",
                type: "success",
                visible: true,
                validationGroup: ValidarMovimientosPV,
                onClick: async function (e) {

                    // Transacción
                    $("#Movimientos_Transaccion_puntoVenta").dxLookup({}).dxValidator({
                        validationGroup: ValidarMovimientosPV,
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Transacción es requerido'
                            }]
                    });

                    // Tercero
                    $("#Movimientos_Tercero_puntoVenta").dxLookup({}).dxValidator({
                        validationGroup: ValidarMovimientosPV,
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Tercero es requerido'
                            }
                        ]
                    });

                    // Forma de pago
                    $("#Movimientos_FormaPago_puntoVenta").dxLookup({}).dxValidator({
                        validationGroup: ValidarMovimientosPV,
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Forma de Pago es requerido'
                            }
                        ]
                    });

                    // Banco
                    $("#Movimientos_Banco_puntoVenta").dxLookup({}).dxValidator({
                        validationGroup: ValidarMovimientosPV,
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Banco es requerido'
                            }
                        ]
                    });

                    // Concepto
                    $("#Movimientos_Concepto_puntoVenta").dxLookup({}).dxValidator({
                        validationGroup: ValidarMovimientosPV,
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Concepto es requerido'
                            }
                        ]
                    });

                    var result = e.validationGroup.validate();
                    if (result.isValid) {

                        await $("#gridMovimientosCartera_puntoVenta").dxDataGrid("instance").saveEditData();

                        validarSeleccion_Cartera();

                        var ObjDocPago = ({
                            Transaccion_Pago: Movimientos_Transaccion,
                            Tercero: Movimientos_Tercero,
                            Forma_Pago: Movimientos_FormaPago,
                            Banco: Movimientos_Banco,
                            Concepto: Movimientos_Concepto,
                            Caja: Datos_PuntoDeVenta_StrIdCaja,
                            Pagos: lista_movimientos_cartera
                        });
                        if (lista_movimientos_cartera.length != 0) {
                            SrvDocPagos.InsertarPagoCompleto(ObjDocPago).then(function (resp) {
                                DevExpress.ui.notify("Proceso realizado con éxito", "success", 3000);
                                $("#BtnCargarCateraMovimientos_puntoVenta").trigger("dxclick");
                            })
                        } else {
                            DevExpress.ui.notify("Debe seleccioner por lo menos un item con valor a aplicar diferente de cero.", "warning", 3000);
                        }
                    }
                }
            });

            $("#BtnCancelarMovimientos_puntoVenta").dxButton({
                icon: "close",
                text: "Cancelar",
                type: "danger",
                onClick: function (e) {
                    limpiarmodalMovimientos();
                    popup_movimientos.hide();
                },
            });
        }
    });

    function validarSeleccion_Cartera() {
        var gridInstance = $("#gridMovimientosCartera_puntoVenta").dxDataGrid("instance");
        var data = gridInstance.getDataSource().items();
        lista_movimientos_cartera = [];

        for (var i = 0; i < data.length; i++) {
            var valor = $("#chkCarteraPV_" + i).dxCheckBox("instance").option().value;

            if (valor) {
                var detalle_pago_descarga = {
                    "IntTransaccion": data[i].Tr,
                    "IntDocumento": data[i].Doc,
                    "IntPago": data[i].Aplicar,
                    "IntCuota": data[i].Cuota,
                    "StrGrupo": data[i].Grupo,
                    "IntDocRef": data[i].DocRef,
                    "StrTipoCartera": data[i].Tc
                }
                if (data[i].Aplicar != 0) {
                    lista_movimientos_cartera.push(detalle_pago_descarga);
                }
            }
        }
    }

    // Botón Retiro parcial
    $("#BtnPuntoDeVenta_RetiroParcial").dxButton({
        icon: "print",
        text: "Retiro parcial",
        visible: false,
        type: "default",
        onClick: function (e) {
            imagen_de_carga = false;
            SrvCajas.ConsultarPorId(Datos_PuntoDeVenta_StrIdCaja).then(function (resp) {

                imagen_de_carga = true;

                saldo_caja = resp.Datos.Efectivo;
                retiro_caja = resp.Datos.RetirosEfectivo;

                if (saldo_caja == 0) {
                    LoadSwalBasic('warning', 'Notificación', 'No hay saldos para realizar retiros', 'btn btn-warning', 'Aceptar');
                } else {
                    popup_retirocaja.show();

                    $(".EstadoMovimientosCaja_Base_puntoVenta").dxNumberBox({ value: resp.Datos.IntBase });
                    $(".EstadoMovimientosCaja_EfectivoCaja_puntoVenta").dxNumberBox({ value: resp.Datos.Efectivo });
                    $(".EstadoMovimientosCaja_Ventas_puntoVenta").dxNumberBox({ value: resp.Datos.IntVentas });
                    $(".EstadoMovimientosCaja_Recaudos_puntoVenta").dxNumberBox({ value: resp.Datos.IntRecaudos });
                    $(".EstadoMovimientosCaja_Retiros_puntoVenta").dxNumberBox({ value: resp.Datos.RetirosEfectivo });
                    $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox({ value: resp.Datos.Efectivo });

                    if (PerfilAdmin) {
                        popup_retirocaja.option('toolbarItems[0].visible', true);
                    } else {
                        SrvOpcionesPorUsuario.ConsultarPorCodigo('26402133').then(function (resp) {

                            var modal_permisosUsuario = resp;

                            // Validar si se obtuvieron permisos del usuario
                            if (modal_permisosUsuario && modal_permisosUsuario.length > 0) {
                                // Validar si el usuario tiene permisos de consulta Estado Caja
                                if (modal_permisosUsuario[0].Activado == true) {
                                    popup_retirocaja.option('toolbarItems[0].visible', true);
                                }
                            }
                        });
                    }

                    $(".AbrirCaja_StrIdCaja_puntoVenta").dxLookup({
                        label: "Caja",
                        disabled: true,
                        dropDownOptions: {
                            hideOnOutsideClick: true,
                            showTitle: true,
                        },
                        value: Datos_PuntoDeVenta_StrIdCaja,
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdCaja',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Cajas/ConsultarNew?valida_permiso=false`,

                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdCaja',
                        displayExpr: 'StrDescripcion',
                    });

                    $(".AbrirCaja_StrIdUsuario_puntoVenta").dxLookup({
                        label: "Usuario",
                        disabled: true,
                        dropDownOptions: {
                            hideOnOutsideClick: true,
                            showTitle: true,
                        },
                        value: Datos_PuntoDeVenta_StrIdUsuario,
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdUsuario',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Usuarios/ConsultarNew?valida_permiso=false`,

                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdUsuario',
                        displayExpr: 'StrNombre',
                    });

                    $('.AbrirCaja_DocRef_puntoVenta').dxTextBox({
                        label: "Documento Ref",
                        tabIndex: 402125,
                        onValueChanged: function (data) {
                            Datos_PuntoDeVenta_Detalle_DocRef = data.value;
                        },
                    });

                    $('.AbrirCaja_Observaciones_puntoVenta').dxTextArea({
                        label: "Observaciones",
                        tabIndex: 402126,
                        height: 70,
                        onValueChanged: function (data) {
                            Datos_PuntoDeVenta_Detalle_Observaciones = data.value;
                        },
                    });

                    $("#BtnConfirmarRetiroCajaMov_puntoVenta").dxButton({
                        icon: "check",
                        text: "Retiro Parcial",
                        type: "success",
                        visible: true,
                        onClick: function (e) {
                            var convertir = FormatoHgi.monto(valor_tope_retiro, ptro_gen_valor_decimales);
                            var retiro = $(".EstadoMovimientosCaja_Retiros_puntoVenta").dxNumberBox("instance").option().value;
                            if (valor_tope_retiro != 0 && retiro > valor_tope_retiro) {
                                LoadSwalBasic('error', 'Notificación', 'El valor que desea retirar supera el tope establecido para esta caja. <br /> <br /> Tope de retiro: ' + convertir + ' $', 'btn btn-danger', 'Aceptar');
                            } else {
                                $("#gridDetalleRetiroParcial_puntoVenta").dxDataGrid("instance").saveEditData();
                            }
                        }
                    });

                    $("#BtnCancelarRetiroCajaMov_puntoVenta").dxButton({
                        icon: "close",
                        text: "Cancelar",
                        type: "danger",
                        onClick: function (e) {
                            popup_retirocaja.hide();
                            limpiarmodalretiro();
                        },
                    });

                    ConsultarDetalleRetiro(1, 1);
                }
            });
        }
    });

    //Botón Cerrar caja
    $("#BtnPuntoDeVenta_CerrarCaja").dxButton({
        icon: "fas fa-lock",
        text: "Cierre de caja",
        type: "danger",
        visible: false,
        onClick: function (e) {
            imagen_de_carga = false;
            SrvCajas.ConsultarPorId(Datos_PuntoDeVenta_StrIdCaja).then(function (resp) {

                imagen_de_carga = true;

                saldo_caja = resp.Datos.Efectivo;
                retiro_caja = resp.Datos.RetirosEfectivo;

                popup_cerrarcaja.show();

                $(".EstadoMovimientosCaja_Base_puntoVenta").dxNumberBox({ value: resp.Datos.IntBase });
                $(".EstadoMovimientosCaja_EfectivoCaja_puntoVenta").dxNumberBox({ value: resp.Datos.Efectivo });
                $(".EstadoMovimientosCaja_Ventas_puntoVenta").dxNumberBox({ value: resp.Datos.IntVentas });
                $(".EstadoMovimientosCaja_Recaudos_puntoVenta").dxNumberBox({ value: resp.Datos.IntRecaudos });
                $(".EstadoMovimientosCaja_Retiros_puntoVenta").dxNumberBox({ value: resp.Datos.RetirosEfectivo });
                $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox({ value: resp.Datos.Efectivo });

                var retiros = Number(resp.Datos.EgresosTotal) - Number(retiro_caja);
                var efectivo_EnCaja = Number(resp.Datos.EfectivoCierre) + Number(resp.Datos.IntBase);

                if (retiro_caja == 0) {
                    retiros = 0;
                }

                const total_FPago =
                    Number(efectivo_EnCaja) +
                    Number(resp.Datos.TranferenciaCierre) +
                    Number(resp.Datos.TarjetaCierre) +
                    Number(resp.Datos.ValeCierre) +
                    Number(resp.Datos.ChequeCierre) +
                    Number(resp.Datos.ConsignacionCierre) +
                    Number(resp.Datos.DomiciliosCierre) +
                    Number(resp.Datos.BonoCierre) +
                    Number(resp.Datos.VentaCreditoCierre) -
                    Number(resp.Datos.DevolucionesCierre) +
                    Number(resp.Datos.OtrosCierre);


                if (retiros < 0) {
                    retiros = retiros * -1;
                }

                //Movimientos
                $(".cerrarcaja-info__Ventas").text('$ ' + FormatoHgi.monto(resp.Datos.VentasCierre, ptro_gen_valor_decimales))
                $(".cerrarcaja-info__NC").text('$ ' + FormatoHgi.monto(resp.Datos.NotasCredito, ptro_gen_valor_decimales))
                $(".cerrarcaja-info__ND").text('$ ' + FormatoHgi.monto(resp.Datos.NotasDebito, ptro_gen_valor_decimales))

                //Formas de pago(Grupos)
                $(".cerrarcaja-info__Efectivo").text('$ ' + FormatoHgi.monto(efectivo_EnCaja, ptro_gen_valor_decimales))
                $(".cerrarcaja-info__Transferencia").text('$ ' + FormatoHgi.monto(resp.Datos.TranferenciaCierre, ptro_gen_valor_decimales))
                $(".cerrarcaja-info__Tarjeta").text('$ ' + FormatoHgi.monto(resp.Datos.TarjetaCierre, ptro_gen_valor_decimales))
                $(".cerrarcaja-info__Vale").text('$ ' + FormatoHgi.monto(resp.Datos.ValeCierre, ptro_gen_valor_decimales))
                $(".cerrarcaja-info__Cheque").text('$ ' + FormatoHgi.monto(resp.Datos.ChequeCierre, ptro_gen_valor_decimales))
                $(".cerrarcaja-info__Consignacion").text('$ ' + FormatoHgi.monto(resp.Datos.ConsignacionCierre, ptro_gen_valor_decimales))
                $(".cerrarcaja-info__Domicilios").text('$ ' + FormatoHgi.monto(resp.Datos.DomiciliosCierre, ptro_gen_valor_decimales))
                $(".cerrarcaja-info__Bono").text('$ ' + FormatoHgi.monto(resp.Datos.BonoCierre, ptro_gen_valor_decimales))
                $(".cerrarcaja-info__VentaCredito").text('$ ' + FormatoHgi.monto(resp.Datos.VentaCreditoCierre, ptro_gen_valor_decimales))
                $(".cerrarcaja-info__Devoluciones").text('$ -' + FormatoHgi.monto(resp.Datos.DevolucionesCierre, ptro_gen_valor_decimales))
                $(".cerrarcaja-info__Otros").text('$ ' + FormatoHgi.monto(resp.Datos.OtrosCierre, ptro_gen_valor_decimales))
                $(".cerrarcaja-info__TotalFpago").text('$ ' + FormatoHgi.monto(total_FPago, ptro_gen_valor_decimales))

                ActualizarFormasPago(resp);

                //Movimientos de pago
                $(".cerrarcaja-info__Recaudos").text('$ ' + FormatoHgi.monto(resp.Datos.IntRecaudos, ptro_gen_valor_decimales))
                $(".cerrarcaja-info__Egresos").text('$ ' + FormatoHgi.monto(resp.Datos.EgresosTotal, ptro_gen_valor_decimales))
                $(".cerrarcaja-info__Retiros").text('$ ' + FormatoHgi.monto(retiros, ptro_gen_valor_decimales))
                $(".cerrarcaja-info__TotalCaja").text('$ ' + FormatoHgi.monto(resp.Datos.EfectivoSaldo, ptro_gen_valor_decimales))

                if (PerfilAdmin) {
                    $(".columna_izquierda").removeClass("col-12").addClass("col-8");
                    $(".columna_derecha").removeClass("d-none").addClass("col-4");
                } else {
                    SrvOpcionesPorUsuario.ConsultarPorCodigo('264021361').then(function (resp) {

                        var modal_permisosUsuario = resp;

                        //Validar si se obtuvieron permisos del usuario
                        if (modal_permisosUsuario.length > 0) {
                            // Validar si el usuario tiene permiso de consulta en estado de caja
                            if (modal_permisosUsuario[0].Activado == true) {
                                // Ajustar posición contenedores
                                $(".columna_izquierda").removeClass("col-12").addClass("col-8");
                                $(".columna_derecha").removeClass("d-none").addClass("col-4");
                            }
                        }
                    });
                }

                $(".AbrirCaja_StrIdCaja_puntoVenta").dxLookup({
                    label: "Caja",
                    disabled: true,
                    dropDownOptions: {
                        hideOnOutsideClick: true,
                        showTitle: true,
                    },
                    value: Datos_PuntoDeVenta_StrIdCaja,
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'StrIdCaja',
                        loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Cajas/ConsultarNew?valida_permiso=false`,

                        onBeforeSend(method, ajaxOptions) {
                            ajaxOptions.headers = {
                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                            };
                        },
                    }),
                    valueExpr: 'StrIdCaja',
                    displayExpr: 'StrDescripcion',
                });

                $(".AbrirCaja_StrIdUsuario_puntoVenta").dxLookup({
                    label: "Usuario",
                    disabled: true,
                    dropDownOptions: {
                        hideOnOutsideClick: true,
                        showTitle: true,
                    },
                    value: Datos_PuntoDeVenta_StrIdUsuario,
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'StrIdUsuario',
                        loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Usuarios/ConsultarNew?valida_permiso=false`,

                        onBeforeSend(method, ajaxOptions) {
                            ajaxOptions.headers = {
                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                            };
                        },
                    }),
                    valueExpr: 'StrIdUsuario',
                    displayExpr: 'StrNombre',
                });

                $('.AbrirCaja_DocRef_puntoVenta').dxTextBox({
                    label: "Documento Ref",
                    tabIndex: 402125,
                    onValueChanged: function (data) {
                        Datos_PuntoDeVenta_Detalle_DocRef = data.value;
                    },
                });

                $('.AbrirCaja_Observaciones_puntoVenta').dxTextArea({
                    label: "Observaciones",
                    tabIndex: 402126,
                    height: 70,
                    onValueChanged: function (data) {
                        Datos_PuntoDeVenta_Detalle_Observaciones = data.value;
                    },
                });

                $("#BtnConfirmarCerrarCajaMov_puntoVenta").dxButton({
                    icon: "check",
                    text: "Cerrar Caja",
                    type: "success",
                    visible: true,
                    onClick: function (e) {
                        SrvDocumentos.ObtenerDocPendientesPOS(Datos_PuntoDeVenta_StrIdCaja).then(function (res) {
                            if (res.length == 0) {
                                if (caja_permiteCierreSalgo) {
                                    $("#gridDetalleCierre_puntoVenta").dxDataGrid("instance").saveEditData();
                                } else {
                                    var saldo_final = $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox("instance").option().value
                                    if (saldo_final == 0) {
                                        $("#gridDetalleCierre_puntoVenta").dxDataGrid("instance").saveEditData();
                                    } else {
                                        LoadSwalBasic('error', 'Notificación', 'La caja no esta cuadrada', 'btn btn-danger', 'Aceptar');
                                    }
                                }
                            } else {
                                var documentosPendientesInfo = res.map(function (doc) {
                                    return '<strong>Transacción: </strong>' + doc.IntTransaccion + '&nbsp;&nbsp;&nbsp;--&nbsp;&nbsp;&nbsp;' + '<strong>Documento: </strong>' + doc.IntDocumento + '&nbsp;&nbsp;&nbsp;--&nbsp;&nbsp;&nbsp;' + '<strong>Usuario: </strong>' + doc.StrUsuarioGra;
                                }).join('<hr style="margin-top: 3px !important; margin-bottom: 3px !important; width:60% !important">');
                                LoadSwalConfirm4('warning', 'Notificación', 'Los siguientes documentos temporales se encuentran pendientes por gestionar. Favor revisar y finalizar estos documentos para poder realizar el cierre de esta caja.<br><br>' + documentosPendientesInfo, 'btn btn-warning', 'Aceptar', abrirMisTemporales);
                            }
                        });
                    }
                });

                $("#BtnCancelarCerrarCajaMov_puntoVenta").dxButton({
                    icon: "close",
                    text: "Cancelar",
                    type: "danger",
                    onClick: function (e) {
                        popup_cerrarcaja.hide();
                        limpiarmodalcierre();
                    },
                });

                ConsultarDetalleCierre(0, 2);
            });



        },
    });

    // Imprimir en lote: Inhabilitado temporalmente porque no se ha terminado la funcionalidad
    //// Imprimir documentos en lote
    //$("#BtnImprimirDocumentoLote").dxButton({
    //	icon: "print",
    //	text: "Imprimir en lote",
    //	visible: false,
    //	onClick: function (e) {

    //		if (txt_hgi_PuntoDeVenta_Transaccion != "") {
    //			abrirModal('modal_Impresion_Lote');

    //			// Cargar impresión en lote por defecto con el último documento
    //			var id_Documento = $('#txtPuntoDeVenta_Documento').val();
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
                                codigo_transaccion: txt_hgi_PuntoDeVenta_Transaccion,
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

    $("#PuntoDeVenta_BtnDian").dxDropDownButton({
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

    // Botón Pago
    $("#PuntoDeVenta_BtnPago").dxButton({
        disabled: true,
        accessKey: '+',
        text: "Pago",
        icon: "money",
        visible: false,
        onClick: function (e) {
            if ($("#PuntoDeVenta_Total").dxNumberBox("instance").option().value != 0) {
                if (puntoDeVenta_valorTope != 0) {
                    if (saldo_caja > puntoDeVenta_valorTope) {
                        LoadSwalConfirm2('warning', 'Notificación', 'Esta sobrepasando el tope de la caja', 'btn btn-warning', 'Aceptar', CickBtnPago);
                    } else {
                        CickBtnPago();
                    }
                } else {
                    CickBtnPago();
                }
            } else {
                LoadSwalBasic('warning', 'Notificación', "El total del documento no puede ser cero (0).", 'btn btn-warning', 'Aceptar');
            }
        }
    });

    function CickBtnPago() {
        if (!$("#PuntoDeVenta_Total").dxNumberBox('instance').option('buttons')[0].options.visible) {
            // Validar si el documento está vacío
            if (txt_hgi_PuntoDeVenta_Documento == "" || txt_hgi_PuntoDeVenta_Documento == null) {
                DevExpress.ui.notify("El documento no puede estar vacío.", 'error', 3000);
                return;
            }

            // Abrir modal Documentos pago
            abrirModalNew('PuntoDeVenta_ModalPagoDocumento');
            ConsultarGridCapturaPagosPOS();
            ConsultarPagosDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento);

            imagen_de_carga = false;
            SrvDocumentos.ObtenerPorDocumentoPagoPos(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento).then(function (data) {
                ConsultarDocumentosPagoPos(data);
                imagen_de_carga = true;
            });
        } else {
            DevExpress.ui.notify("Espere un momento: el sistema aún está registrando el último producto. Vuelva a intentar el pago cuando el proceso haya finalizado", 'error', 3000);
            return;
        }
    }

    $("#PuntoDeVenta_BtnAjuste").dxButton({
        text: "AJUSTE",
        icon: "fieldchooser",
        visible: false,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                LoadSwalConfirm('error', 'Proceso', '¿Desea Realizar el Ajuste de Inventario ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', AjusteDocumento, txt_hgi_PuntodeVenta_idSeguridad);
            } else {
                abrirModalNew("modal_Documento_validacion");
            }
        }
    });

    //Ajuste Inventario Documento
    function AjusteDocumento(IdSeguridad) {
        SrvDocumentos.AjusteDocumentoPOS(IdSeguridad).then(function (data) {
            DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
            //$("#txtPuntoDeVenta_Documento").val(data.IntDocumento);
            $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.IntDocumento });

            txt_hgi_PuntoDeVenta_Documento = data.IntDocumento;
            txt_hgi_PuntodeVenta_idSeguridad = data.IdSeguridad;
            ConsultarDetalleProductos_PuntoVenta(data);
        });
    }

    //
    $scope.ConsultarDocumentoPVCtrl = function () {
        PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento);
    }

    // Consultar Documento
    PuntoDeVenta_ConsultarDocumento = function (Codigo, Imprime, Finalizacion) {

        if (Imprime == undefined) {
            Imprime = false
        }

        if (Finalizacion == undefined) {
            Finalizacion = false
        }


        // Habilitar botones de acción para el documento
        $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: false });
        $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: false });
        $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ disabled: false });
        $("#PuntoDeVenta_BtnDian").dxDropDownButton({ disabled: false });
        $("#PuntoDeVenta_BtnPago").dxButton({ visible: true, disabled: false });
        $("#PuntoDeVenta_BtnAjuste").dxButton({ disabled: false });

        // Limpiar campos documento
        PuntoDeVenta_LimpiarDocumento();

        //txt_hgi_PuntoDeVenta_Documento = $('#txtPuntoDeVenta_Documento').val();

        // Validar si la transacción está vacía
        if (txt_hgi_PuntoDeVenta_Transaccion == undefined || txt_hgi_PuntoDeVenta_Transaccion == "") {
            DevExpress.ui.notify("Debe seleccionar la transacción.", 'error', 3000);

            return false;
        }

        if (txt_hgi_PuntoDeVenta_Documento == undefined || txt_hgi_PuntoDeVenta_Documento == "") {
            //DevExpress.ui.notify("Debe ingresar el numero del documento", 'error', 3000);

            return false;
        }

        if (txt_hgi_PuntoDeVenta_Documento < 0 && configuracion_transaccion_puntoventa.empresa_maneja_temporales == true) {
            const nb = $('#txtPuntoDeVenta_DocumentoNew').dxNumberBox('instance');
            const buttons = nb.option('buttons').map(b => {
                if (b.name === 'txtPuntoDeVenta_DocumentoNew_pause' || b.name === 'txtPuntoDeVenta_DocumentoNew_temp') {
                    b.options = b.options || {};
                    b.options.visible = true;
                }
                return b;
            });
            nb.option('buttons', buttons);
            nb.repaint();

        }

        SrvDocumentos.ObtenerPorDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento, Datos_PuntoDeVenta_StrIdCaja).then(function (data) {
            $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: data.inactivar_btnimprimir });
            $("#PuntoDeVenta_BtnPago").dxButton({ visible: data.habilitar_btnpago, disabled: !data.habilitar_btnpago });

            //Se debe Validar si se va a colocar dentro del tecla enter del tercero
            txt_hgi_PuntoDeVenta_Tercero = data.StrTercero;
            txt_hgi_PuntoDeVenta_Tercero_RefCia = data.StrTerceroAux;
            txt_hgi_PuntoDeVenta_Vendedor = data.StrDVendedor;
            txt_hgi_PuntoDeVenta_Parametro1 = data.StrParametroDoc;
            txt_hgi_PuntoDeVenta_Bodega = data.IntBodega;
            txt_hgi_PuntoDeVenta_Bodega_D = data.IntBodegaDes;
            txt_hgi_PuntodeVenta_idSeguridad = data.IdSeguridad;
            $rootScope.PuntoDeVenta_ConsultarProductos();
            $rootScope.ConsultarLotes_PuntoDeVenta("");
            $rootScope.ConsultarTallas_PuntoDeVenta("", "");
            $rootScope.ConsultarColores_PuntoDeVenta("", "", "");
            $rootScope.ConsultarSucursales_PuntoDeVenta();
            $rootScope.ConsultarCcosto_PuntoDeVenta();
            $rootScope.ConsultarSubCcosto_PuntoDeVenta();
            $rootScope.ConsultarFormaPagos_PuntoDeVenta();
            $rootScope.ConsultarBancos_PuntoDeVenta();

            if (Finalizacion) {
                data.nuevo_doc = false
            }

            if (data.facturae.IntEstado == 0) {
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({
                    items: opciones_btndian2,
                    disabled: !data.habilitar_btndian
                });
            } else {
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({
                    items: opciones_btndian,
                    visible: Muestra_BtnDian_PuntoDeVenta,
                    disabled: false
                });
            }

            $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ visible: data.habilitar_btneliminar });

            //$("#txtPuntoDeVenta_Documento").val(data.IntDocumento);
            $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.IntDocumento });
            try {
                LlenarEncabezado_Documento_PuntoVenta(data);
            } catch (e) { }

            try {
                if (!data.consecutivo_manual) {
                    setTimeout(function () {
                        ConsultarDetalleProductos_PuntoVenta(data);
                        ConsultarCargaProductos_PuntoVenta(data);
                    }, 100);
                }
				else {
                    setTimeout(() => {
                        $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox("instance").focus();
                    }, 200);

				}
            } catch (e) { }



            //Si se consulta documento para imprimir
            if (Imprime) {
                $("#PuntoDeVenta_BtnImprimirDocumento").click();
                //setTimeout(function () {
                //    if (configuracion_transaccion_puntoventa.crea_encabezado_doc) {
                //        $scope.PuntoDeVenta_ObtenerConfiguracionTransaccion(txt_hgi_PuntoDeVenta_Transaccion);
                //    }
                //}, 1000);
            }

            // Enfocar fila vacía de la grid de productos
            if (configuracion_transaccion_puntoventa.det_ingreso_ticket) {
                if (data.detalles.length == 0) {
                    popup_leer_ticket_puntoVenta.show();
                } else {
                    $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').focus();
                }
            } else {
                $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').focus();
            }

        }).catch(function (data) {
            SrvTransacciones.ConsultarConfiguracion(txt_hgi_PuntoDeVenta_Transaccion).then(function (datos) {

                if (datos.mensaje_control_rangos != "" && datos.mensaje_control_rangos != undefined) {
                    LoadSwalBasic('error', 'Notificación', datos.mensaje_control_rangos, 'btn btn-danger', 'Aceptar');
                }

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
                $('#txt_filtro_PuntoDeVenta_Tercero').focus();

                $("#lblPuntoDeVenta_UltimoDocumento").text(datos.ultimo_consecutivo);
                //Se valida si manesa control de consecutivo
                documento_maneja_consecutivo = datos.maneja_consecutivo;

                configuracion_transaccion_puntoventa = datos;

                PuntoDeVenta_LimpiarDocumento();

                //Envia los datos de configuración al metodo que configura el documento según la trnasacción
                ConfiguraDocumentoTransaccion_PuntoVenta(datos);

                ConsultarDetalleProductos_PuntoVenta("");
                ConsultarCargaProductos_PuntoVenta("");

                //Configura los indices de los campos
                PuntoDeVenta_OrdenarIndexCampos();


                var indexdocnew = $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox("instance").option().tabIndex;

                envia_foco_al_siguiente_campo(indexdocnew);
                setTimeout(function () { envia_foco_al_siguiente_campo(indexdocnew); }, 1000);
            });

            if (typeof data === "string" && data.toLowerCase().includes("consecutivo")) {
                $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox("instance").focus();
            }
        });
    }

    function focusFecha_PuntoVenta() {
        $('#PuntoDeVenta_txtDocumento_Fecha').focus();
    }

    function llenarSoloTotales_PuntoVenta(data) {

        $("#PuntoDeVenta_Observaciones").dxTextArea({ value: data.StrObservaciones });

        $("#PuntoDeVenta_Puntos").dxNumberBox({
            value: data.IntPuntos,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_cantidad_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align:right;",
            },
        });

        $("#PuntoDeVenta_Totales_Manuales").dxRadioGroup({ value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, data.IntTotalesManual)].Codigo });

        $("#PuntoDeVenta_Valor").dxNumberBox(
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

        $("#PuntoDeVenta_totales_Descuento").dxNumberBox({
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

        $("#PuntoDeVenta_SubTotal").dxNumberBox({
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

        $("#PuntoDeVenta_Iva").dxNumberBox({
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

        $("#PuntoDeVenta_ImpCon").dxNumberBox({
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

        $("#PuntoDeVenta_Total").dxNumberBox({
            readOnly: true,
            value: data.IntTotal,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align: right; font-weight: bold;",
            },
        });

        OcultaIndicadorEnTotal();
    }

    //LLenar Encabezado = Cargar documento
    function LlenarEncabezado_Documento_PuntoVenta(data) {

        try {
            if (data.mensaje_contable != "" && data.mensaje_contable != undefined) {
                LoadSwalBasic('error', 'Proceso', data.mensaje_contable, 'btn btn-danger', 'Aceptar');
            }
        } catch (e) {
            //Se coloca esta validación ya que no siempre llega esta propiedad
        }

        $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ visible: data.Permiso.Imprimir, disabled: data.inactivar_btnimprimir });

        $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ visible: data.habilitar_btneliminar });

        //// Validar estado opción Impresión en Lote para de-habilitar botón en consecuencia
        //$("#BtnImprimirDocumentoLote").dxButton({
        //	visible: configuracion_transaccion_puntoventa.permite_impresion_lote
        //});

        url_pdf = data.facturae.StrRutaPDF;
        url_xml = data.facturae.StrRutaXML;
        //url_auditoria = data.facturae.StrUrlAuditoria;

        if (configuracion_transaccion_puntoventa.tipo_documento != 0) {

            if (data.facturae.IntEstado == 0) {
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({
                    items: opciones_btndian2,
                    visible: Muestra_BtnDian_PuntoDeVenta,
                    disabled: !data.habilitar_btndian
                });
            } else {
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({
                    items: opciones_btndian,
                    visible: Muestra_BtnDian_PuntoDeVenta,
                    disabled: false
                });
            }
        }

        if (configuracion_transaccion_puntoventa.permite_ajuste == true) {
            $("#PuntoDeVenta_BtnAjuste").dxButton({
                visible: true,
                disabled: !data.habilitar_documento
            });
        }

        txt_hgi_PuntodeVenta_idSeguridad = data.IdSeguridad;
        $('#PuntoDeVenta_Tercero').dxLookup({ disabled: true });
        Set_PuntoDeVenta_Tercero(data.StrTercero);

        $("#PuntoDeVenta_documento_ref").dxNumberBox({ value: data.IntDocRef });
        if (configuracion_transaccion_puntoventa.documento_referencia) {
            $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: !data.habilitar_documento });
        }

        $("#PuntoDeVenta_Tercero_RefCia").dxLookup({ value: data.StrTerceroAux });

        $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({
            type: "date",
            displayFormat: "yyyy-MM-dd",
            value: new Date(data.DatFecha).toDateString(),
            disabled: !data.habilitar_documento
        });

        Set_PuntoDeVenta_transaccion_ref(data.IntTranAux);

        $("#PuntoDeVenta_Fecha_Vence").dxDateBox({
            type: "date",
            displayFormat: "yyyy-MM-dd",
            value: data.DatVencimiento,
            disabled: !data.habilitar_documento
        });

        $("#txtDocumento_Plazo").dxNumberBox({ value: (data.StrPlazo == null) ? "0" : data.StrPlazo, disabled: !data.habilitar_documento });

        $("#PuntoDeVenta_Descuento").dxNumberBox({ value: data.IntPorDescuento, disabled: !data.habilitar_documento });

        $("#lbl_documento_estado_Dian").text(data.facturae.descripcion_estado);

        if (data.StrMoneda != "") {
            Set_Documento_Moneda_PuntoVenta(data.StrMoneda);
        }

        if (data.IntConceptoNotasDian > 0) {
            Set_Documento_NotasDIAN_PuntoVenta(data.IntConceptoNotasDian);
            setTimeout(function () {
                Set_Documento_NotasDIAN_PuntoVenta(data.IntConceptoNotasDian);
            }, 1000);
        }

        $("#txtDocumento_Referencia1").dxTextBox({
            value: (data.StrReferencia1 == null || data.StrReferencia1 == "") ? "" : data.StrReferencia1,
        });

        $("#PuntoDeVenta_Cartera").dxCheckBox({ value: data.IntCartera });

        if (data.StrFormaDePagoDian > 0) {
            Set_PuntoDeVenta_FormasPagoDIAN(data.StrFormaDePagoDian);
        }

        try {
            Set_Documento_CboDocumentoClase_PuntoVenta(data.StrClase);
        } catch (e) { }

        try {
            Set_Documento_Cpto_Doc_Adicional_PuntoVenta(data.StrConceptoDocAdicional);
        } catch (e) { }

        try {
            Set_PuntoDeVenta_Bodega(data.IntBodega);
        } catch (e) { }

        try {
            Set_PuntoDeVenta_Bodega_D(data.IntBodegaDes);
        } catch (e) { }

        try {
            Set_Documento_Sucursal_PuntoVenta(data.StrSucursal);
        } catch (e) { }

        try {
            Set_Documento_Ccosto_PuntoVenta(data.StrCCosto);
        } catch (e) { }

        try {
            Set_Documento_SubCcosto_PuntoVenta(data.StrSubCCosto);
        } catch (e) { }

        try {
            Set_PuntoDeVenta_Vendedor(data.StrDVendedor);
        } catch (e) { }

        try {
            Set_PuntoDeVenta_Parametro1Doc(data.StrParametroDoc);
        } catch (e) { }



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
        $("#PuntoDeVenta_Observaciones").dxTextArea({ value: data.StrObservaciones });

        $("#PuntoDeVenta_Puntos").dxNumberBox({
            value: data.IntPuntos,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_cantidad_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align:right;",
            },
        });

        $("#PuntoDeVenta_Totales_Manuales").dxRadioGroup({ value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, data.IntTotalesManual)].Codigo });

        $("#PuntoDeVenta_Valor").dxNumberBox(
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

        $("#PuntoDeVenta_totales_Descuento").dxNumberBox(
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

        $("#PuntoDeVenta_SubTotal").dxNumberBox(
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

        $("#PuntoDeVenta_Iva").dxNumberBox(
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

        $("#PuntoDeVenta_ImpCon").dxNumberBox(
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

        $("#PuntoDeVenta_Total").dxNumberBox({
            readOnly: true,
            value: data.IntTotal,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align: right; font-weight: bold;",
            },
        });

        //**********************Totales
        $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({
            disabled: !data.habilitar_documento
        });

        $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({
            disabled: !data.habilitar_documento
        });

        if (configuracion_transaccion_puntoventa.tipo_documento > 0) {

            $("#PuntoDeVenta_BtnDian").dxButton({
                disabled: !data.habilitar_btndian
                //disabled: false
            });
        }

        //$("#PuntoDeVenta_BtnPago").dxButton({
        //    disabled: !data.habilitar_btnpago
        //});


        // Para que cargue el valor del campo al cargar el documento
        // Clase
        configuracion_transaccion_puntoventa.StrClase = data.StrClase;
        // Cartera
        configuracion_transaccion_puntoventa.IntCartera = data.IntCartera;
        // Observaciones
        configuracion_transaccion_puntoventa.observaciones = data.StrObservaciones;
        // Transacción auxiliar
        configuracion_transaccion_puntoventa.IntTranAux = data.IntTranAux;
        // Forma de pago
        configuracion_transaccion_puntoventa.StrFormaDePagoDian = data.StrFormaDePagoDian;
        // Concepto documento adicional
        configuracion_transaccion_puntoventa.StrConceptoDocAdicional = data.StrConceptoDocAdicional;

        // Configura campos encabezado según configuración de la transacción
        ConfiguraDocumentoTransaccion_PuntoVenta(configuracion_transaccion_puntoventa);

        //Bloquear todos los combo tabla si el documento esta deshabilitado
        if (!data.habilitar_documento) {
            // Bloquear campos pestaña General
            $('#PuntoDeVenta_Tercero').dxLookup({ disabled: true });
            $('#PuntoDeVenta_Tercero_RefCia').dxLookup({ disabled: true });
            $("#PuntoDeVenta_Vendedor").dxLookup({ disabled: true });
            $("#PuntoDeVenta_Bodega").dxLookup({ disabled: true });
            $("#PuntoDeVenta_Bodega_D").dxLookup({ disabled: true });
            $("#PuntoDeVenta_Cartera").dxCheckBox({ disabled: true, tabIndex: -1 });
            $("#PuntoDeVenta_Parametro1").dxLookup({ disabled: true });
            $("#Documento_Pedido").dxLookup({ disabled: true });
            $("#PuntoDeVenta_transaccion_ref").dxLookup({ disabled: true });
            $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true });
            $("#Documento_CboDocumentoClase").dxLookup({ disabled: true });
            $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({ disabled: true });
            $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ disabled: true });
            $("#txtDocumento_Plazo").dxNumberBox({ disabled: true });
            $("#PuntoDeVenta_Descuento").dxNumberBox({ disabled: true });
            $("#PuntoDeVenta_FormasPagoDIAN").dxLookup({ disabled: true });
            $("#PuntoDeVenta_NotasDIAN").dxLookup({ disabled: true });

        } else {
            // Desbloquear campos pestaña General
            $('#PuntoDeVenta_Tercero_RefCia').dxLookup({ disabled: false });
            $("#PuntoDeVenta_Vendedor").dxLookup({ disabled: false });
            $("#PuntoDeVenta_Bodega").dxLookup({ disabled: false });
            $("#PuntoDeVenta_Bodega_D").dxLookup({ disabled: false });
            $("#Documento_Pedido").dxLookup({ disabled: false });
            $("#PuntoDeVenta_transaccion_ref").dxLookup({ disabled: false });
            $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: false });
            $("#Documento_CboDocumentoClase").dxLookup({ disabled: false });
            $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({ disabled: false });
            $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ disabled: false });
            $("#txtDocumento_Plazo").dxNumberBox({ disabled: false });
            $("#PuntoDeVenta_Descuento").dxNumberBox({ disabled: false });
            $("#PuntoDeVenta_FormasPagoDIAN").dxLookup({ disabled: false });
            $("#PuntoDeVenta_NotasDIAN").dxLookup({ disabled: false });

            if (configuracion_transaccion_puntoventa.transaccion_referencia) {
                if (configuracion_transaccion_puntoventa.tipo_documento == 0 || configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11 || configuracion_transaccion_puntoventa.tipo_documento == 12) {
                    Desbloquear_PuntoDeVenta_transaccion_ref();
                } else {
                    Bloquear_PuntoDeVenta_transaccion_ref();
                }
            } else {
                if (configuracion_transaccion_puntoventa.tipo_documento == 0 || configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11 || configuracion_transaccion_puntoventa.tipo_documento == 12) {
                    $("#PuntoDeVenta_transaccion_ref").dxLookup({ disabled: true, visible: true });
                } else {
                    Bloquear_PuntoDeVenta_transaccion_ref();
                }
            }

            if (configuracion_transaccion_puntoventa.documento_referencia) {
                if (configuracion_transaccion_puntoventa.tipo_documento == 0 || configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11 || configuracion_transaccion_puntoventa.tipo_documento == 12) {
                    $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: false, visible: true });
                } else {
                    $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true, visible: false });
                }
            } else {
                if (configuracion_transaccion_puntoventa.tipo_documento == 0 || configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11 || configuracion_transaccion_puntoventa.tipo_documento == 12) {
                    $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true, visible: true });
                } else {
                    $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true, visible: false });
                }
            }

            if (configuracion_transaccion_puntoventa.notas_dian) {
                Desbloquear_Documento_NotasDIAN_PuntoVenta();
            }

            if (configuracion_transaccion_puntoventa.concepto_adicional) {
                Desbloquear_Documento_Cpto_Doc_Adicional_PuntoVenta();
            }

            if (configuracion_transaccion_puntoventa.encabezado_maneja_Vendedor && configuracion_transaccion_puntoventa.encabezado_maneja_VendedorUsuario == false) {
                Desbloquear_PuntoDeVenta_Vendedor();
            }

            if (configuracion_transaccion_puntoventa.encabezado_maneja_bodega) {
                Desbloquear_PuntoDeVenta_Bodega();
            }

            if (configuracion_transaccion_puntoventa.parametro1) {
                Desbloquear_PuntoDeVenta_Parametro1Doc();
            }

            if (configuracion_transaccion_puntoventa.encabezado_maneja_bodega_d) {
                Desbloquear_PuntoDeVenta_Bodega_D();
            }

            if (configuracion_transaccion_puntoventa.encabezado_maneja_pedido) {
                Desbloquear_Documento_Pedido_PuntoVenta();
            }

            if (configuracion_transaccion_puntoventa.formas_pago) {
                Desbloquear_PuntoDeVenta_FormasPagoDIAN();
            }
        }

        // Mostrar botón Descargar pedido
        try {
            if (configuracion_transaccion_puntoventa.encabezado_maneja_pedido) {
                if (data.IntPedido != "") {
                    Set_Documento_Pedido_PuntoVenta(data.IntPedido);
                    txt_hgi_PuntoDeVenta_Pedido = data.IntPedido.toString();

                    setTimeout(function () {
                        //$('#Documento_Pedido > div.dx-lookup-field-wrapper > div.dx-lookup-field').text(data.IntPedido.toString());
                        mostrar_btn_cargar_pedido();
                    }, 1000);

                    setTimeout(function () {
                        //	$('#Documento_Pedido > div.dx-lookup-field-wrapper > div.dx-lookup-field').text(data.IntPedido.toString());
                        mostrar_btn_cargar_pedido();
                    }, 2000);
                }
            }
        } catch (e) { }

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

                    //LoadSwalConfirm('warning', 'Cargar Pedido', '¿Desea cargar el pedido ' + txt_hgi_PuntoDeVenta_Pedido + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarPedido);

                    // Mostrar modal Cargar pedido
                    swal.fire({
                        type: 'warning',
                        title: 'Cargar Pedido',
                        html: '¿Desea cargar el pedido ' + txt_hgi_PuntoDeVenta_Pedido + '?',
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
    }

    //Cargar Detalle del Pedido
    $rootScope.CargarPedido = function () {
        var transaccion_pedido = configuracion_transaccion_puntoventa.encabezado_pedido_transaccion;
        var txt_hgi_PuntoDeVenta_Documento = $('#txtPuntoDeVenta_Documento').val();
        SrvDocumentos.CargarPedidoPOS(transaccion_pedido, txt_hgi_PuntoDeVenta_Pedido, txt_hgi_PuntoDeVenta_Bodega, "119", txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento, txt_hgi_PuntoDeVenta_Tercero).then(function (data) {
            //Guardamos el documento para recalcularlo
            GuardarEncabezado_PuntoVenta();
        });
    }

    //Cargar Encabezado del Pedido
    $rootScope.CargarEncabezadoPedido = function () {
        var transaccion_pedido = txt_hgi_PuntoDeVenta_Transaccion_Pedido;
        var documento_pedido = $('#Documento_Inicial_Pedido').dxNumberBox("instance").option().value;
        var txt_hgi_PuntoDeVenta_Documento = $('#txtPuntoDeVenta_Documento').val();
        if (txt_hgi_PuntoDeVenta_Documento == undefined || txt_hgi_PuntoDeVenta_Documento == "") {
            txt_hgi_PuntoDeVenta_Documento = 0;
        }
        SrvDocumentos.CargarEncabezadoPedidoPOS(transaccion_pedido, documento_pedido, txt_hgi_PuntoDeVenta_Bodega, "119", txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento, "0").then(function (data) {
            try {
                if (data.mensaje_contable != "" && data.mensaje_contable != undefined) {
                    LoadSwalBasic('error', 'Proceso', data.mensaje_contable, 'btn btn-danger', 'Aceptar');
                } else {
                    DevExpress.ui.notify("Pedido cargado con exito", 'success', 3000);
                }
            } catch (e) {
                //Se coloca esta validación ya que no siempre llega esta propiedad
            }

            //$("#txtPuntoDeVenta_Documento").val(data.IntDocumento);
            $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.IntDocumento });

            txt_hgi_PuntoDeVenta_Documento = data.IntDocumento;
            PuntoDeVenta_ConsultarDocumento(data.IntDocumento);
            //GuardarEncabezado_PuntoVenta();
        });
    }

    //Cargar Encabezado del Pedido
    $rootScope.PuntoDeVenta_CargarDocumentoF8 = function () {
        var PuntoDeVenta_ModalCargarDocumento_Documento = $('#PuntoDeVenta_ModalCargarDocumento_Documento').dxNumberBox("instance").option().value;
        var transaccion_carga = $('#PuntoDeVenta_ModalCargarDocumento_Transaccion').dxLookup("instance").option().value;
        SrvDocumentos.CargarDocumentoF8POS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento + 1, transaccion_carga, PuntoDeVenta_ModalCargarDocumento_Documento).then(function (data) {
            try {
                if (data.mensaje_contable != "" && data.mensaje_contable != undefined) {
                    LoadSwalBasic('error', 'Proceso', data.mensaje_contable, 'btn btn-danger', 'Aceptar');
                } else {
                    DevExpress.ui.notify("Documento cargado con exito", 'success', 3000);
                }
            } catch (e) {
                //Se coloca esta validación ya que no siempre llega esta propiedad
            }

            //$("#txtPuntoDeVenta_Documento").val(data.IntDocumento);
            $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.IntDocumento });

            txt_hgi_PuntoDeVenta_Documento = data.IntDocumento;
            PuntoDeVenta_ConsultarDocumento(data.IntDocumento);
            //GuardarEncabezado_PuntoVenta();
        });
    }

    // Función para limpiar campos formulario 
    PuntoDeVenta_LimpiarDocumento = function () {
        //// Mostrar pestaña Ubicación
        //$("#tabs_documento_Ubicacion").show();

        //// Cambiar a la pestaña General
        PuntoDeVenta_ActivarTabGeneral();

        // Ocultar botones
        $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: false });
        //$("#BtnImprimirDocumentoLote").dxButton({ visible: false }); // Imprimir en lote: Inhabilitado temporalmente porque no se ha terminado la funcionalidad
        $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ visible: false });
        $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ visible: false });
        $("#PuntoDeVenta_BtnDian").dxDropDownButton({ visible: false });
        $("#PuntoDeVenta_BtnPago").dxButton({ visible: false, disabled: true });
        $("#PuntoDeVenta_BtnAjuste").dxButton({ visible: false });

        // Cambiar nombre label parámetro1
        $("#PuntoDeVenta_Parametro1").dxLookup({ visivle: true, label: 'Parámetro 1' });

        // 
        $("#Documento_Descargar_Pedido").dxButton({
            icon: "download",
            type: "success",
            visible: false,
            onClick: function (e) {
                LoadSwalConfirm('warning', 'Cargar Pedido', '¿Desea cargar el pedido ' + txt_hgi_PuntoDeVenta_Pedido + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarPedido);
            }
        });

        const nb = $('#txtPuntoDeVenta_DocumentoNew').dxNumberBox('instance');
        const buttons = nb.option('buttons').map(b => {
            if (b.name === 'txtPuntoDeVenta_DocumentoNew_pause' || b.name === 'txtPuntoDeVenta_DocumentoNew_temp') {
                b.options = b.options || {};
                b.options.visible = false;
            }
            return b;
        });
        nb.option('buttons', buttons);
        nb.repaint();

        /**
         * Resetear valores campos formulario
         */
        txt_hgi_PuntodeVenta_idSeguridad = "";

        // Resetar valores variables
        txt_hgi_PuntodeVenta_fecha = new Date().toDateString();
        txt_hgi_PuntodeVenta_fecha_vence = new Date().toDateString();
        txt_hgi_PuntodeVenta_fecha1 = new Date().toDateString();
        txt_hgi_PuntodeVenta_fecha2 = new Date().toDateString();
        txt_hgi_PuntodeVenta_fecha3 = new Date().toDateString();
        txt_hgi_PuntodeVenta_fecha4 = new Date().toDateString();

        // Pestaña General
        Set_PuntoDeVenta_Tercero(configuracion_transaccion_puntoventa.defecto_tercero);
        $("#PuntoDeVenta_Tercero_RefCia").dxLookup({ value: configuracion_transaccion_puntoventa.defecto_terceroAux });
        Set_PuntoDeVenta_Vendedor("0");
        Set_PuntoDeVenta_Parametro1Doc("0");
        Set_PuntoDeVenta_Bodega(configuracion_transaccion_puntoventa.defecto_bodega);
        Set_PuntoDeVenta_Bodega_D(configuracion_transaccion_puntoventa.defecto_bodega_d);
        Set_Documento_CboDocumentoClase_PuntoVenta(configuracion_transaccion_puntoventa.defecto_Clase);
        $("#PuntoDeVenta_Cartera").dxCheckBox({ value: 0 });
        Set_Documento_Pedido_PuntoVenta("");
        $("#PuntoDeVenta_documento_ref").dxNumberBox({ value: 0 });
        txt_hgi_PuntodeVenta_DocRef = "0";
        Set_PuntoDeVenta_FormasPagoDIAN(configuracion_transaccion_puntoventa.defecto_forma_de_pago);
        Set_PuntoDeVenta_transaccion_ref(configuracion_transaccion_puntoventa.defecto_transaccion);
        $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({ value: new Date().toDateString() });
        $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ value: new Date().toDateString() });
        $("#txtDocumento_Plazo").dxNumberBox({ value: "0" });
        $("#PuntoDeVenta_Descuento").dxNumberBox({ value: 0 });

        //Pestaña Ubicación
        Set_Documento_NotasDIAN_PuntoVenta("");

        /**
         * Desbloquear campos para su edición
         */
        // Pestaña General
        Desbloquear_PuntoDeVenta_Tercero();
        Desbloquear_PuntoDeVenta_Vendedor();
        Desbloquear_PuntoDeVenta_Bodega();
        Desbloquear_PuntoDeVenta_Bodega_D();
        Desbloquear_Documento_CboDocumentoClase_PuntoVenta();
        mostrar_cartera_PuntoVenta(false);
        Desbloquear_Documento_Pedido_PuntoVenta();
        if (configuracion_transaccion_puntoventa.documento_referencia) {
            if (configuracion_transaccion_puntoventa.tipo_documento == 0 || configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11 || configuracion_transaccion_puntoventa.tipo_documento == 12) {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: false, visible: true });
            } else {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true, visible: false });
            }
        } else {
            if (configuracion_transaccion_puntoventa.tipo_documento == 0 || configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11 || configuracion_transaccion_puntoventa.tipo_documento == 12) {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true, visible: true });
            } else {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true, visible: false });
            }
        };
        Desbloquear_PuntoDeVenta_FormasPagoDIAN();
        if (configuracion_transaccion_puntoventa.transaccion_referencia) {
            if (configuracion_transaccion_puntoventa.tipo_documento == 0 || configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11 || configuracion_transaccion_puntoventa.tipo_documento == 12) {
                Desbloquear_PuntoDeVenta_transaccion_ref();
            } else {
                Bloquear_PuntoDeVenta_transaccion_ref();
            }
        } else {
            if (configuracion_transaccion_puntoventa.tipo_documento == 0 || configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11 || configuracion_transaccion_puntoventa.tipo_documento == 12) {
                $("#PuntoDeVenta_transaccion_ref").dxLookup({ disabled: true, visible: true });
            } else {
                Bloquear_PuntoDeVenta_transaccion_ref();
            }
        };
        mostrar_documento_fecha_PuntoVenta(false);
        mostrar_documento_fecha_vence_PuntoVenta(false);
        $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ disabled: false });
        mostrar_documento_plazo_PuntoVenta(false);
        mostrar_documento_descuento_PuntoVenta(false);
        // Pestaña Ubicación
        Desbloquear_Documento_Sucursal_PuntoVenta();
        Desbloquear_Documento_Ccosto_PuntoVenta();
        Desbloquear_Documento_SubCcosto_PuntoVenta();
        Desbloquear_Documento_Moneda_PuntoVenta();
        Desbloquear_Documento_NotasDIAN_PuntoVenta();
        mostrar_documento_referencia1_PuntoVenta(false);
        Desbloquear_Documento_Cpto_Doc_Adicional_PuntoVenta();
        mostrar_documento_fecha1_PuntoVenta(false);
        mostrar_documento_fecha2_PuntoVenta(false);
        mostrar_documento_fecha3_PuntoVenta(false);
        mostrar_documento_fecha4_PuntoVenta(false);

        //Detalle documento
        ConsultarCargaProductos_PuntoVenta("");
        ConsultarDetalleProductos_PuntoVenta("");

        //**********************Totales
        $("#PuntoDeVenta_Observaciones").dxTextArea({ value: "" });

        $("#PuntoDeVenta_Puntos").dxNumberBox({
            value: 0,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_cantidad_decimales
            },
            inputAttr: {
                style: "width: 100%; text-align:right;",
            },
        });

        $("#PuntoDeVenta_Totales_Manuales").dxRadioGroup({ value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, 0)].Codigo });

        $("#PuntoDeVenta_Valor").dxNumberBox(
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

        $("#PuntoDeVenta_totales_Descuento").dxNumberBox(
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

        $("#PuntoDeVenta_SubTotal").dxNumberBox(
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

        $("#PuntoDeVenta_Iva").dxNumberBox(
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

        $("#PuntoDeVenta_ImpCon").dxNumberBox(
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

        $("#PuntoDeVenta_Total").dxNumberBox(
            {
                readOnly: true,
                value: 0,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "width: 100%; text-align: right; font-weight: bold;",
                },
            });
        //**********************Totales

        // Habilitar grid de productos
        $("#PuntoDeVenta_GridProductos").dxDataGrid({
            disabled: false,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
        });
    }

    //Guarda Encabezado del documento
    GuardarEncabezado_PuntoVenta = function () {

        var ObjDocumento = ({
            IdSeguridad: txt_hgi_PuntodeVenta_idSeguridad,
            IntDocumento: txt_hgi_PuntoDeVenta_Documento,
            IntTransaccion: txt_hgi_PuntoDeVenta_Transaccion,
            StrTercero: txt_hgi_PuntoDeVenta_Tercero,
            StrTerceroAux: txt_hgi_PuntoDeVenta_Tercero_RefCia,
            StrDVendedor: txt_hgi_PuntoDeVenta_Vendedor,
            StrParametroDoc: txt_hgi_PuntoDeVenta_Parametro1,
            IntTranAux: txt_hgi_PuntoDeVenta_transaccion_ref,
            IntDocRef: txt_hgi_PuntodeVenta_DocRef,
            DatFecha: txt_hgi_PuntodeVenta_fecha,
            DatVencimiento: txt_hgi_PuntodeVenta_fecha_vence,
            StrPlazo: txt_hgi_PuntodeVenta_Plazo,
            IntPorDescuento: txt_hgi_PuntodeVenta_Descuento,
            StrMoneda: txt_hgi_PuntoDeVenta_Moneda,
            IntConceptoNotasDian: txt_hgi_PuntoDeVenta_NotasDIAN,
            StrFormaDePagoDian: txt_hgi_PuntoDeVenta_FormasPagoDIAN,
            StrConceptoDocAdicional: txt_hgi_PuntoDeVenta_CptoDocAdicional,
            DatFecha1: txt_hgi_PuntodeVenta_fecha1,
            DatFecha2: txt_hgi_PuntodeVenta_fecha2,
            DatFecha3: txt_hgi_PuntodeVenta_fecha3,
            DatFecha4: txt_hgi_PuntodeVenta_fecha4,
            StrObservaciones: txt_hgi_PuntodeVenta_observaciones,
            StrReferencia1: txt_hgi_Documento_Referencia1,
            IntBodega: txt_hgi_PuntoDeVenta_Bodega,
            IntBodegaDes: txt_hgi_PuntoDeVenta_Bodega_D,
            IntPedido: txt_hgi_PuntoDeVenta_Pedido,
            IntCartera: ($("#PuntoDeVenta_Cartera").dxCheckBox("instance").option().value) ? 1 : 0,
            StrSucursal: txt_hgi_PuntoDeVenta_Sucursal,
            StrCCosto: txt_hgi_PuntoDeVenta_Ccosto,
            StrSubCCosto: txt_hgi_PuntoDeVenta_SubCcosto,
            IntTotalesManual: txt_hgi_PuntodeVenta_totales_manuales,
            StrClase: txt_hgi_PuntoDeVenta_CboDocumentoClase,
            IntTurno: puntoDeVenta_turnoCaja,
            IntCaja: Datos_PuntoDeVenta_StrIdCaja,
            IntPuntos: txt_hgi_PuntodeVenta_puntos
        });

        if (txt_hgi_PuntodeVenta_idSeguridad == "" || txt_hgi_PuntodeVenta_idSeguridad == undefined) {
            $("#wait2").show();
            $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: true });
            SrvDocumentos.GuardarPOS(ObjDocumento, true).then(function (data) {
                DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
                //$("#txtPuntoDeVenta_Documento").val(data.IntDocumento);
                $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.IntDocumento });
                txt_hgi_PuntoDeVenta_Documento = data.IntDocumento;
                txt_hgi_PuntodeVenta_idSeguridad = data.IdSeguridad;
                txt_hgi_PuntodeVenta_observaciones = data.StrObservaciones;
                $("#PuntoDeVenta_Observaciones").dxTextArea({
                    value: data.StrObservaciones,
                });
                ConsultarCargaProductos_PuntoVenta(data);
                ConsultarDetalleProductos_PuntoVenta(data);
                LlenarEncabezado_Documento_PuntoVenta(data);
                setTimeout(function () {
                    $('input[accesskey="codigo_producto"]:last').focus();
                    $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: false });
                    $("#wait2").hide();
                }, 500);
            }).catch(function (data) {
                $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: false });
                $("#wait2").hide();
            });
        } else {
            if (txt_hgi_PuntoDeVenta_Documento == "" || txt_hgi_PuntoDeVenta_Documento == undefined) {
                DevExpress.ui.notify("Documento invalido", 'error', 6000);
            } else {
                $("#wait2").show();
                $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: true });
                SrvDocumentos.EditarPOS(ObjDocumento).then(function (data) {
                    DevExpress.ui.notify("Documento actualizado con exito", 'success', 3000);
                    //$("#txtPuntoDeVenta_Documento").val(data.IntDocumento);
                    $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.IntDocumento });
                    txt_hgi_PuntodeVenta_idSeguridad = data.IdSeguridad;
                    ConsultarCargaProductos_PuntoVenta(data);
                    ConsultarDetalleProductos_PuntoVenta(data);
                    LlenarEncabezado_Documento_PuntoVenta(data);
                    setTimeout(function () {
                        $('input[accesskey="codigo_producto"]:last').focus();
                        $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: false });
                        $("#wait2").hide();
                    }, 500);
                }).catch(function (data) {
                    $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: false });
                    $("#wait2").hide();
                });
            }
        }
    }

    //Guardar Detalle del documento
    $scope.GuardarDetalleDocumentoCtrl = function (detalle, index) {
        $("#txtPuntoDeVenta_Detalle_Boton_1").hide();
        //Validar Maximos y Minimos
        if (detalle.IntCantidad < configuracion_transaccion_puntoventa.det_cantidad_minima) {
            DevExpress.ui.notify("La cantidad minima es de " + configuracion_transaccion_puntoventa.det_cantidad_minima, 'error', 3000);
            return false;
        }

        if (detalle.IntPorDescuento < 0 || detalle.IntPorDescuento > 1) {
            DevExpress.ui.notify("Porcentaje de descuento errado", 'error', 3000);
            return false;
        }

        if (detalle.StrProducto == "" || detalle.StrProducto == undefined) {
            DevExpress.ui.notify("Debe seleccionar el producto", 'error', 3000);
            return false;
        }

        if (configuracion_transaccion_puntoventa.det_mostrar_valordesc && configuracion_transaccion_puntoventa.det_valida_descmax) {
            let val_pordes = $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_1').val().replace('%', '').replace(/\s/g, '').replace(',', '.');
            let val_des = $('#txtPuntoDeVenta_Detalle_VrDes_cursor_1').val().replace(/\./g, '').replace(',', '.')

            var por_descuento = parseFloat(val_pordes) / 100;
            var valor_descuento = parseFloat(val_des);

            if ((valor_descuento_max < por_descuento) || ((valor_descuento_max * detalle.IntValorUnitario * detalle.IntCantidad) < valor_descuento)) {
                DevExpress.ui.notify("Descuento sobrepasa el descuento máximo.", 'error', 3000);
                return false;
            }
        }

        if (detalle.IdSeguridad == undefined || detalle.IdSeguridad == "") {
            //validación existencias
            if ((configuracion_transaccion_puntoventa.control_existencias == 1 || configuracion_transaccion_puntoventa.control_existencias == 2) && configuracion_transaccion_puntoventa.det_valida_cantidad) {
                const detalle_enviar = { ...detalle };
                limpiarFila_PuntoDeVentaCaptura();
                imagen_de_carga = false;
                SrvDocumentos.ValidarCantidad(txt_hgi_PuntoDeVenta_Transaccion, detalle_enviar.StrProducto, txt_hgi_PuntoDeVenta_Bodega, detalle_enviar.StrLote, detalle_enviar.StrLote, detalle_enviar.StrColor, detalle_enviar.IntCantidad).then(function (data) {
                    $rootScope.ActualizarCantidadMaxima_PuntoVenta(1, data.Saldo, data.Mensaje, true);

                    if (data.Saldo <= 0 && configuracion_transaccion_puntoventa.control_existencias == 2) {
                        //$("#txtPuntoDeVenta_Detalle_Cantidad_1").dxNumberBox({ value: 1 }).dxValidator({ validationRules: [] });
                        limpiarFila_PuntoDeVentaCaptura();
                        return false;
                    }

                    imagen_de_carga = false;
                    guardando_detalle_en_proceso_PuntoVenta = true;
                    bandera_vr_unitario_pv = false;

                    //Muestra el indicador de carga para que se pueda mirar que aun esta procesando algun detalle
                    MuestraIndicadorEnTotal();
                    SrvDocumentos.GuardarDetallePOS(detalle_enviar, bandera_obtiene_detalle, false).then(function (data) {
                        guardando_detalle_en_proceso_PuntoVenta = false;
                        bandera_vr_unitario_pv = false;

                        if (puntoDeVenta_valorTope != 0) {
                            if (saldo_caja > puntoDeVenta_valorTope) {
                                LoadSwalConfirm2('warning', 'Notificación', 'Esta sobrepasando el tope de la caja', 'btn btn-warning', 'Aceptar', focusProducto);
                            }
                        }

                        if (data.mensaje_contable != "") {
                            DevExpress.ui.notify(data.mensaje_contable, 'warning', 3000);
                        }

                        ConsultarDetalleProductos_PuntoVenta(data);
                        //665347
                        imagen_de_carga = false;
                        //LlenarEncabezado_Documento_PuntoVenta(data);
                        SrvDocumentos.TotalizarDocumentoPOS(txt_hgi_PuntodeVenta_idSeguridad, false).then(function (data) {
                            llenarSoloTotales_PuntoVenta(data);
                        });

                    }, function (response) {
                        OcultaIndicadorEnTotal();
                        bandera_vr_unitario_pv = false;
                        guardando_detalle_en_proceso_PuntoVenta = false;
                    });
                });

            } else {
                guardando_detalle_en_proceso_PuntoVenta = true;
                bandera_vr_unitario_pv = false;

                imagen_de_carga = false;
                const detalle_enviar = { ...detalle };
                limpiarFila_PuntoDeVentaCaptura();
                //Muestra el indicador de carga para que se pueda mirar que aun esta procesando algun detalle
                MuestraIndicadorEnTotal();
                SrvDocumentos.GuardarDetallePOS(detalle_enviar, bandera_obtiene_detalle, false).then(function (data) {
                    guardando_detalle_en_proceso_PuntoVenta = false;
                    bandera_vr_unitario_pv = false;

                    if (puntoDeVenta_valorTope != 0) {
                        if (saldo_caja > puntoDeVenta_valorTope) {
                            LoadSwalConfirm2('warning', 'Notificación', 'Esta sobrepasando el tope de la caja', 'btn btn-warning', 'Aceptar', focusProducto);
                        }
                    }

                    if (data.mensaje_contable != "") {
                        DevExpress.ui.notify(data.mensaje_contable, 'warning', 3000);
                    }

                    ConsultarDetalleProductos_PuntoVenta(data);
                    //665347
                    imagen_de_carga = false;
                    //LlenarEncabezado_Documento_PuntoVenta(data);
                    SrvDocumentos.TotalizarDocumentoPOS(txt_hgi_PuntodeVenta_idSeguridad, false).then(function (data) {
                        llenarSoloTotales_PuntoVenta(data);
                    });

                }, function (response) {
                    OcultaIndicadorEnTotal();
                    bandera_vr_unitario_pv = false;
                    guardando_detalle_en_proceso_PuntoVenta = false;
                });
            }

        } else {

            if ((configuracion_transaccion_puntoventa.control_existencias == 1 || configuracion_transaccion_puntoventa.control_existencias == 2) && configuracion_transaccion_puntoventa.det_valida_cantidad) {
                SrvDocumentos.ValidarCantidad(txt_hgi_PuntoDeVenta_Transaccion, detalle.StrProducto, txt_hgi_PuntoDeVenta_Bodega, detalle.StrLote, detalle.StrLote, detalle.StrColor, detalle.IntCantidad).then(function (data) {
                    $rootScope.ActualizarCantidadMaxima_PuntoVenta(1, data.Saldo, data.Mensaje, true);

                    if (data.Saldo <= 0 && configuracion_transaccion_puntoventa.control_existencias == 2) {
                        return false;
                    }

                    guardando_detalle_en_proceso_PuntoVenta = true;

                    imagen_de_carga = false;
                    const detalle_editar = { ...detalle };
                    limpiarFila_PuntoDeVentaCaptura();
                    MuestraIndicadorEnTotal();


                    SrvDocumentos.EditarDetallePOS(detalle_editar).then(function (data) {
                        guardando_detalle_en_proceso_PuntoVenta = false;

                        if (puntoDeVenta_valorTope != 0) {
                            if (saldo_caja > puntoDeVenta_valorTope) {
                                LoadSwalConfirm2('warning', 'Notificación', 'Esta sobrepasando el tope de la caja', 'btn btn-warning', 'Aceptar', focusProducto);
                            }
                        }

                        var lista_detalles_actualizados = data.detalles;

                        //665347
                        //LlenarEncabezado_Documento_PuntoVenta(data)
                        llenarSoloTotales_PuntoVenta(data);

                        documento_detalle_modificado_PuntoVenta = true;
                        documento_detalle_pendiente_PuntoVenta = data.detalles;
                        //ActualizarGridDocumento_PuntoVenta(index);
                        ConsultarDetalleProductos_PuntoVenta(data);

                    }, function (response) {
                        OcultaIndicadorEnTotal();
                        guardando_detalle_en_proceso_PuntoVenta = false;
                    });

                });
            } else {
                guardando_detalle_en_proceso_PuntoVenta = true;

                imagen_de_carga = false;
                const detalle_editar = { ...detalle };
                limpiarFila_PuntoDeVentaCaptura();
                MuestraIndicadorEnTotal();
                SrvDocumentos.EditarDetallePOS(detalle_editar).then(function (data) {
                    guardando_detalle_en_proceso_PuntoVenta = false;

                    if (puntoDeVenta_valorTope != 0) {
                        if (saldo_caja > puntoDeVenta_valorTope) {
                            LoadSwalConfirm2('warning', 'Notificación', 'Esta sobrepasando el tope de la caja', 'btn btn-warning', 'Aceptar', focusProducto);
                        }
                    }

                    var lista_detalles_actualizados = data.detalles;

                    //665347
                    //LlenarEncabezado_Documento_PuntoVenta(data)
                    llenarSoloTotales_PuntoVenta(data);

                    documento_detalle_modificado_PuntoVenta = true;
                    documento_detalle_pendiente_PuntoVenta = data.detalles;
                    //ActualizarGridDocumento_PuntoVenta(index);
                    ConsultarDetalleProductos_PuntoVenta(data);

                }, function (response) {
                    OcultaIndicadorEnTotal();
                    guardando_detalle_en_proceso_PuntoVenta = false;
                });
            }
        }



        $("#PuntoDeVenta_BtnPago").dxButton({
            visible: true,
            disabled: false
        });
    }


    function MuestraIndicadorEnTotal() {
        //Oculta el indicador de carga para que se pueda mirar que aun esta procesando algun detalle
        $("#PuntoDeVenta_Total").dxNumberBox('instance').option('buttons')[0].options.visible = true;
        $("#PuntoDeVenta_Total").dxNumberBox('instance').repaint();
    }

    function OcultaIndicadorEnTotal() {
        //Oculta el indicador de carga para que se pueda mirar que aun esta procesando algun detalle
        $("#PuntoDeVenta_Total").dxNumberBox('instance').option('buttons')[0].options.visible = false;
        $("#PuntoDeVenta_Total").dxNumberBox('instance').repaint();
        sessionStorage.removeItem("Token_add");
    }

    function MuestraIndicadorEnRecibido() {
        //Oculta el indicador de carga para que se pueda mirar que aun esta procesando algun detalle
        $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox('instance').option('buttons')[0].options.visible = true;
        $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox('instance').repaint();

        $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox('instance').option('buttons')[0].options.visible = true;
        $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox('instance').repaint();

        $("#PuntoDeVenta_ModalPagoDocumento_BtnAceptar").dxButton({ disabled: true })
    }

    function OcultaIndicadorEnRecibido() {
        //Oculta el indicador de carga para que se pueda mirar que aun esta procesando algun detalle
        $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox('instance').option('buttons')[0].options.visible = false;
        $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox('instance').repaint();

        $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox('instance').option('buttons')[0].options.visible = false;
        $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox('instance').repaint();

        $("#PuntoDeVenta_ModalPagoDocumento_BtnAceptar").dxButton({ disabled: false })

    }

    function focusProducto() {
        $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').focus();
    }


    //Enviar documento a la Plataforma de FE
    EnviarDian = function () {

        if (txt_hgi_PuntodeVenta_idSeguridad != "" || txt_hgi_PuntodeVenta_idSeguridad != undefined) {

            var datos = txt_hgi_PuntodeVenta_idSeguridad;
            var list_doc_idSeguridad = [];
            list_doc_idSeguridad.push(datos);

            //Actualizar Documento antes de enviar a la DIAN
            try {
                SrvDocumentos.RecalcularValoresPOS(txt_hgi_PuntodeVenta_idSeguridad).then(function (data) {
                    SrvDocumentosElectronicos.Enviar_List_FE_Pos(list_doc_idSeguridad, txt_hgi_PuntoDeVenta_Transaccion).then(function (data) {
                        if (data[0].Enviado == true) {
                            // Obtener ruta archivo PDF
                            let rutaArchivoPDF = data[0].StrRutaPDF;

                            DevExpress.ui.notify("El documento se sincronizó correctamente a la DIAN", 'success', 3000);
                            sessionStorage.setItem("DocEdit", txt_hgi_PuntodeVenta_idSeguridad);
                            $rootScope.EditarDocumento_PuntoVenta();

                            if (rutaArchivoPDF != "") {

                                // Abrir archivo PDF en una nueva pestaña
                                if (configuracion_transaccion_puntoventa.IntOpcionImpresion == 0) {
                                    window.open(rutaArchivoPDF, '_blank');

                                    return;
                                }

                                // Abrir archivo PDF en un modal dentro de la misma pestaña
                                if (configuracion_transaccion_puntoventa.IntOpcionImpresion == 1) {
                                    $("body").append("<a href='" + rutaArchivoPDF + "' class='pdfFactura'></a>");

                                    $('.pdfFactura').modaal({
                                        type: 'iframe',
                                    });

                                    $('.pdfFactura').click();

                                    $("a.pdfFactura").remove();

                                    $("button#modaal-close").click(function (e) {
                                        $("a.pdfFactura").remove();

                                        configuracion_transaccion_puntoventa.temporal_usuario = $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox("instance").option().value;

                                        if (configuracion_transaccion_puntoventa.temporal_usuario != "" && configuracion_transaccion_puntoventa.empresa_maneja_temporales == true) {
                                            if (configuracion_transaccion_puntoventa.crea_encabezado_doc == 1) {
                                                focusProducto();
                                            } else {
                                                PuntoDeVenta_Documento.focus();
                                            }
                                        } else {
                                            PuntoDeVenta_Documento.focus();
                                        }
                                    });

                                    return;
                                }
                            }

                        } else {
                            DevExpress.ui.notify(data[0].Strmensaje, 'error', 6000);
                        }
                    });
                });
            } catch (e) {
                console.log(" Error en proceso RecalcularValores : ", e);
            }


        } else {
            DevExpress.ui.notify("Documento invalido", 'error', 3000);
        }
    }

    //Actualizar Grid
    function ActualizarGridDocumento_PuntoVenta(index) {
        var fLen = documento_detalle_pendiente_PuntoVenta.length;
        for (i = 0; i < fLen; i++) {
            if (documento_detalle_pendiente_PuntoVenta[i].IdSeguridad == detalle.IdSeguridad) {

                $("#txtPuntoDeVenta_Detalle_Producto_" + index).dxTextBox({ value: documento_detalle_pendiente_PuntoVenta[i].StrProducto });
                $("#txtPuntoDeVenta_Detalle_Producto_Gratis_" + index).dxCheckBox({ value: documento_detalle_pendiente_PuntoVenta[i].IntGratis });
                $("#txtPuntoDeVenta_Detalle_Producto_Cubierto_" + index).dxCheckBox({ value: documento_detalle_pendiente_PuntoVenta[i].IntBienCubierto });
                $("#txtPuntoDeVenta_Detalle_Cantidad_" + index).dxNumberBox({ value: documento_detalle_pendiente_PuntoVenta[i].IntCantidad });
                $("#txtPuntoDeVenta_Detalle_ValorUnitario_" + index).dxNumberBox({ value: documento_detalle_pendiente_PuntoVenta[i].IntValorUnitario });
                $("#txtPuntoDeVenta_Detalle_ValorUnitario_Sin_" + index).dxNumberBox({ value: documento_detalle_pendiente_PuntoVenta[i].IntValorUnitarioSin });
                $("#txtPuntoDeVenta_Detalle_total_" + index).text(FormatoHgi.monto(documento_detalle_pendiente_PuntoVenta[i].IntValorTotal, ptro_gen_valor_decimales));
                $("#txtPuntoDeVenta_Detalle_totalF_" + index).text(FormatoHgi.monto(documento_detalle_pendiente_PuntoVenta[i].IntTotal, ptro_gen_valor_decimales));
                $("#txtPuntoDeVenta_Detalle_Porcentaje_Des_" + index).dxNumberBox({ value: documento_detalle_pendiente_PuntoVenta[i].IntPorDescuento });
                $("#txtPuntoDeVenta_Detalle_VrDes_" + index).dxNumberBox({ value: documento_detalle_pendiente_PuntoVenta[i].IntValorDescuento });
                $("#txtPuntoDeVenta_Detalle_VrIva_" + index).text(FormatoHgi.monto(documento_detalle_pendiente_PuntoVenta[i].IntValorIva, ptro_gen_valor_decimales));
                $("#txtPuntoDeVenta_Detalle_VrImpuesto_" + index).text(FormatoHgi.monto(documento_detalle_pendiente_PuntoVenta[i].IntVrImpuesto1, ptro_gen_valor_decimales));
                $("#txtPuntoDeVenta_Detalle_VrImpuesto2_" + index).text(FormatoHgi.monto(documento_detalle_pendiente_PuntoVenta[i].IntVrImpuesto2, ptro_gen_valor_decimales));
                $("#txtPuntoDeVenta_Detalle_VrImpPlastico_" + index).text(FormatoHgi.monto(documento_detalle_pendiente_PuntoVenta[i].IntValorImpPlastico, ptro_gen_valor_decimales));
                $("#txtPuntoDeVenta_Detalle_Lote_" + index).dxTextBox({ value: documento_detalle_pendiente_PuntoVenta[i].StrLote });
                $("#txtPuntoDeVenta_Detalle_Talla_" + index).dxTextBox({ value: documento_detalle_pendiente_PuntoVenta[i].StrTalla });
                $("#txtPuntoDeVenta_Detalle_Color_" + index).dxTextBox({ value: documento_detalle_pendiente_PuntoVenta[i].StrColor });
                $("#txtPuntoDeVenta_Detalle_Factor_" + index).dxNumberBox({ value: documento_detalle_pendiente_PuntoVenta[i].IntFactor });
                $("#txtPuntoDeVenta_Detalle_Serie_" + index).dxTextBox({ value: documento_detalle_pendiente_PuntoVenta[i].StrSerie });
                $("#txtPuntoDeVenta_Detalle_Serie1_" + index).dxTextBox({ value: documento_detalle_pendiente_PuntoVenta[i].StrSerie1 });
                $("#txtPuntoDeVenta_Detalle_Serie2_" + index).dxTextBox({ value: documento_detalle_pendiente_PuntoVenta[i].StrSerie2 });
                $("#txtPuntoDeVenta_Detalle_Serie3_" + index).dxTextBox({ value: documento_detalle_pendiente_PuntoVenta[i].StrSerie3 });


                Detalle_Documento_actualizado_PuntoVenta(index);
                break;
            }
        }
    }

    //Configura el documento habilitando y deshabilitando campos según la transacción
    function ConfiguraDocumentoTransaccion_PuntoVenta(datos) {
        /*
         * Pestaña GENERAL
         */
        // Sección Control
        // Si bloquea fecha, solo permitirá hacer documentos con la fecha actual
        if (datos.bloquea_fecha) {
            datos.fecha_inicial_periodo = txt_hgi_PuntodeVenta_fecha;
            datos.fecha_final_periodo = txt_hgi_PuntodeVenta_fecha;
        }

        // Si controla fecha, solo permitirá hacer documentos con una fecha superior a la fecha del último documento
        if (datos.controla_fecha) {
            datos.fecha_inicial_periodo = datos.fecha_ultimo_documento;
        }

        // Si ambas opciones (Control fecha y Bloqueo Fecha) están activas, solo dejará generar documentos con la fecha actual
        if (datos.bloquea_fecha && datos.controla_fecha) {
            datos.fecha_inicial_periodo = txt_hgi_PuntodeVenta_fecha;
            datos.fecha_final_periodo = txt_hgi_PuntodeVenta_fecha;
        }

        // Fecha documento
        $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({
            // Si ninguna de las dos opciones (Control fecha y Bloqueo Fecha) están activas, permitirá generar documentos en el periodo actual
            min: datos.fecha_inicial_periodo,
            max: datos.fecha_final_periodo,
        }).dxValidator({
            validationGroup: ValidarPuntoDeVenta,
        });

        // Tercero
        if (datos.codigo_tercero) {
            Desbloquear_PuntoDeVenta_Tercero();
        } else {
            Bloquear_PuntoDeVenta_Tercero();
        }

        // Vendedor
        if (configuracion_transaccion_puntoventa.encabezado_maneja_Vendedor && configuracion_transaccion_puntoventa.encabezado_maneja_VendedorUsuario == false) {
            Desbloquear_PuntoDeVenta_Vendedor();
        } else {
            Bloquear_PuntoDeVenta_Vendedor();
            Set_PuntoDeVenta_Vendedor("0");
        }

        // Bodega
        if (configuracion_transaccion_puntoventa.encabezado_maneja_bodega) {
            Desbloquear_PuntoDeVenta_Bodega();
        } else {
            Bloquear_PuntoDeVenta_Bodega();
            Set_PuntoDeVenta_Bodega(datos.defecto_bodega);
        }

        // Parametro 1 documento 
        if (configuracion_transaccion_puntoventa.parametro1) {
            Desbloquear_PuntoDeVenta_Parametro1Doc();
        } else {
            Bloquear_PuntoDeVenta_Parametro1Doc();
            Set_PuntoDeVenta_Parametro1Doc("0");
        }

        // BodegaD
        if (configuracion_transaccion_puntoventa.encabezado_maneja_bodega_d) {
            Desbloquear_PuntoDeVenta_Bodega_D();
        } else {
            Bloquear_PuntoDeVenta_Bodega_D();
            Set_PuntoDeVenta_Bodega_D(datos.defecto_bodega_d);
        }



        $("#PuntoDeVenta_Observaciones").dxTextArea(
            {
                value: datos.observaciones
            });

        //Puntos
        if (datos.transaccion_maneja_puntos != 0) {
            if (datos.transaccion_maneja_puntos == 1 || datos.transaccion_maneja_puntos == 2) {
                $("#PuntoDeVenta_Puntos").dxNumberBox({ visible: true, disabled: true });
            } else {
                $("#PuntoDeVenta_Puntos").dxNumberBox({ visible: true, disabled: false });
            }
        } else {
            $("#PuntoDeVenta_Puntos").dxNumberBox({ visible: false });
        }


        $("#PuntoDeVenta_Totales_Manuales").dxRadioGroup(
            {
                disabled: !datos.encabezado_totales_manuales
            });

        if (configuracion_transaccion_puntoventa.documento_referencia) {
            if (configuracion_transaccion_puntoventa.tipo_documento == 0 || configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11 || configuracion_transaccion_puntoventa.tipo_documento == 12) {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: false, visible: true });
            } else {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true, visible: false });
            }
        } else {
            if (configuracion_transaccion_puntoventa.tipo_documento == 0 || configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11 || configuracion_transaccion_puntoventa.tipo_documento == 12) {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true, visible: true });
            } else {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true, visible: false });
            }
        }



        if (configuracion_transaccion_puntoventa.encabezado_maneja_terceroRfcia) {
            $("#PuntoDeVenta_Tercero_RefCia").dxLookup({ disabled: false, visible: true, label: configuracion_transaccion_puntoventa.encabezado_nombre_terceroRfcia });
        } else {
            $("#PuntoDeVenta_Tercero_RefCia").dxLookup({ value: "0", disabled: true, visible: false });
        }



        // Mostrar/ocultar Clase en encabezado documento según configuración de la transacción
        if (datos.encabezado_maneja_clase) {
            if (!datos.StrClase) {
                Set_Documento_CboDocumentoClase_PuntoVenta(datos.defecto_Clase);
            } else {
                Set_Documento_CboDocumentoClase_PuntoVenta(datos.StrClase);
            }

            // Mostrar campo
            Desbloquear_Documento_CboDocumentoClase_PuntoVenta();
        } else {
            Bloquear_Documento_CboDocumentoClase_PuntoVenta();
            Set_Documento_CboDocumentoClase_PuntoVenta("0");
        }

        // Transacción auxiliar
        if (configuracion_transaccion_puntoventa.transaccion_referencia) {
            if (configuracion_transaccion_puntoventa.tipo_documento == 0 || configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11 || configuracion_transaccion_puntoventa.tipo_documento == 12) {
                Desbloquear_PuntoDeVenta_transaccion_ref();
                if (!datos.IntTranAux) {
                    Set_PuntoDeVenta_transaccion_ref(datos.defecto_transaccion);
                } else {
                    Set_PuntoDeVenta_transaccion_ref(datos.IntTranAux);
                }
            } else {
                Bloquear_PuntoDeVenta_transaccion_ref();
                Set_PuntoDeVenta_transaccion_ref(datos.defecto_transaccion);
            }
        } else {
            if (configuracion_transaccion_puntoventa.tipo_documento == 0 || configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11 || configuracion_transaccion_puntoventa.tipo_documento == 12) {
                $("#PuntoDeVenta_transaccion_ref").dxLookup({ disabled: true, visible: true });
                if (!datos.IntTranAux) {
                    Set_PuntoDeVenta_transaccion_ref(datos.defecto_transaccion);
                } else {
                    Set_PuntoDeVenta_transaccion_ref(datos.IntTranAux);
                }
            } else {
                Bloquear_PuntoDeVenta_transaccion_ref();
                Set_PuntoDeVenta_transaccion_ref(datos.defecto_transaccion);
            }
        }

        // Validar si captura cartera está activa para que cargue marcada de forma predeterminada
        if (datos.encabezado_cartera_predeterminada) {
            $("#PuntoDeVenta_Cartera").dxCheckBox({ value: datos.encabezado_cartera_predeterminada });
        } else {
            $("#PuntoDeVenta_Cartera").dxCheckBox({ value: datos.IntCartera ? datos.IntCartera : false });
        }
        //mostrar_cartera_PuntoVenta(!datos.encabezado_captura_cartera);
        $("#PuntoDeVenta_Cartera").dxCheckBox({ disabled: !datos.encabezado_captura_cartera });

        mostrar_documento_fecha_PuntoVenta(!datos.fecha_doc);

        $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ min: txt_hgi_PuntodeVenta_fecha });

        mostrar_documento_fecha_vence_PuntoVenta($("#PuntoDeVenta_Cartera").dxCheckBox("instance").option().value);

        mostrar_documento_plazo_PuntoVenta(!datos.plazo_doc);

        mostrar_documento_descuento_PuntoVenta(!datos.descuento);

        //Notas DIAN
        if (datos.notas_dian) {
            Desbloquear_Documento_NotasDIAN_PuntoVenta();
            // Habilita pestaña
            $("#tabs_PuntoDeVenta_Ubicacion").show();
            SrvConceptosNotasDIAN.ObtenerSinPermiso(datos.tipo_documento).then(function (data) {
                Actualiza_Maestro_Documento_NotasDIAN_PuntoVenta(data);
            });
        } else {
            $("#tabs_PuntoDeVenta_Ubicacion").hide();
            Bloquear_Documento_NotasDIAN_PuntoVenta();
        }

        $("#PuntoDeVenta_NotasDIAN").dxLookup({}).dxValidator({
            validationGroup: ValidarPuntoDeVenta,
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

        //Formas de Pago
        if (datos.formas_pago) {
            if (!datos.StrFormaDePagoDian) {
                Set_PuntoDeVenta_FormasPagoDIAN(datos.defecto_forma_de_pago);
            } else {
                Set_PuntoDeVenta_FormasPagoDIAN(datos.StrFormaDePagoDian);
            }

            Desbloquear_PuntoDeVenta_FormasPagoDIAN();

        } else {
            Bloquear_PuntoDeVenta_FormasPagoDIAN();
            Set_PuntoDeVenta_FormasPagoDIAN(datos.defecto_forma_de_pago);
        }

        if (configuracion_transaccion_puntoventa.encabezado_maneja_pedido) {
            Desbloquear_Documento_Pedido_PuntoVenta()
        } else {
            Bloquear_Documento_Pedido_PuntoVenta();
            Set_Documento_Pedido_PuntoVenta("0");
        }

        // Cambiar nombre label parámetro1
        $("#PuntoDeVenta_Parametro1").dxLookup({
            label: datos.StrDocParametro1,
            visible: datos.parametro1,
        });

        if (datos.encabezado_referencia1_alfa == false) {

            $("#txtDocumento_Referencia1").dxTextBox({}).dxValidator({
                validationGroup: ValidarPuntoDeVenta,
                validationRules: [{
                    type: "pattern",
                    pattern: "^[0-9]+$",
                    message: "El campo " + datos.encabezado_referencia1_texto + " no debe contener letras ni caracteres especiales."
                }]
            });
        }

        if (datos.permite_ajuste == true) {
            $("#PuntoDeVenta_BtnAjuste").dxButton({ disabled: false, visible: true });
        }
    }

    //Función para validar cual es el siguiente campo
    function TeclaEnterDocumento_PuntoVenta(campo) {
        var intervalo_cambio = 100;
        switch (campo) {
            case "PuntoDeVenta_documento_ref":
                if (configuracion_transaccion_puntoventa.notas_dian) {
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }
                break;

            case "txt_filtro_PuntoDeVenta_NotasDIAN":
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;
            default:
        }
    }

    //Tecla Enter Transacciones = Carga transacción
    $scope.TeclaEnterDocumentoTransaccionesCtrl = function (codigo_transaccion, documento) {

        if (Tecla_Enter_Transaccion) {

            //Validamos que la transacción no este vacia para ir a buscar la configuración
            if (codigo_transaccion != undefined && codigo_transaccion != "") {
                //$('#txtPuntoDeVenta_Documento').val("");
                $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: '' });
                txt_hgi_PuntoDeVenta_Documento = "";
                SrvTransacciones.ConsultarConfiguracion(codigo_transaccion).then(function (datos) {

                    if (datos.mensaje_control_rangos != "" && datos.mensaje_control_rangos != undefined) {
                        LoadSwalBasic('error', 'Notificación', datos.mensaje_control_rangos, 'btn btn-danger', 'Aceptar');
                    }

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
                    $('#txt_filtro_PuntoDeVenta_Tercero').focus();

                    $("#lblPuntoDeVenta_UltimoDocumento").text(datos.ultimo_consecutivo);
                    //Se valida si manesa control de consecutivo
                    documento_maneja_consecutivo = datos.maneja_consecutivo;

                    configuracion_transaccion_puntoventa = datos;

                    PuntoDeVenta_LimpiarDocumento();

                    //Envia los datos de configuración al metodo que configura el documento según la trnasacción
                    ConfiguraDocumentoTransaccion_PuntoVenta(datos);

                    ConsultarCargaProductos_PuntoVenta("");
                    ConsultarDetalleProductos_PuntoVenta("");

                    //Configura los indices de los campos
                    PuntoDeVenta_OrdenarIndexCampos();

                    // Enfocar campo lista Terceros
                    //$('#txt_filtro_PuntoDeVenta_Tercero').focus();
                    //setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Tercero').focus(); }, 1000);
                    var indexTransacciones = $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().tabIndex;

                    envia_foco_al_siguiente_campo(indexTransacciones);
                    setTimeout(function () { envia_foco_al_siguiente_campo(indexTransacciones); }, 1000);

                });
            }

        } else {
            //Se coloca nuevamente esta variable en true para que se pueda consultar la transacción
            Tecla_Enter_Transaccion = true;
        }
    }

    $scope.PuntoDeVenta_ObtenerConfiguracionTransaccion = function (codigo_transaccion) {
        // Consumir servicio para obtener la configuración de la transacción
        SrvTransacciones.ConsultarConfiguracion(codigo_transaccion, Datos_PuntoDeVenta_StrIdUsuario).then(function (datos) {

            if (datos.mensaje_control_rangos != "" && datos.mensaje_control_rangos != undefined) {
                LoadSwalBasic('error', 'Notificación', datos.mensaje_control_rangos, 'btn btn-danger', 'Aceptar');
            }

            $("#PuntoDeVenta_Transaccion").dxLookup({ value: codigo_transaccion });

            $("#lblPuntoDeVenta_UltimoDocumento").text(datos.ultimo_consecutivo);

            //Se valida si manesa control de consecutivo
            documento_maneja_consecutivo = datos.maneja_consecutivo;

            configuracion_transaccion_puntoventa = datos;

            PuntoDeVenta_LimpiarDocumento();

            //Envia los datos de configuración al metodo que configura el documento según la trnasacción
            ConfiguraDocumentoTransaccion_PuntoVenta(datos);

            ConsultarDetalleProductos_PuntoVenta("");
            ConsultarCargaProductos_PuntoVenta("")

            //Configura los indices de los campos
            PuntoDeVenta_OrdenarIndexCampos();

            if (configuracion_transaccion_puntoventa.temporal_usuario != "" && (Number(configuracion_transaccion_puntoventa.temporal_usuario) < 0) && configuracion_transaccion_puntoventa.empresa_maneja_temporales == true) {
                $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: Number(configuracion_transaccion_puntoventa.temporal_usuario) });
                const nb = $('#txtPuntoDeVenta_DocumentoNew').dxNumberBox('instance');
                const buttons = nb.option('buttons').map(b => {
                    if (b.name === 'txtPuntoDeVenta_DocumentoNew_pause' || b.name === 'txtPuntoDeVenta_DocumentoNew_temp') {
                        b.options = b.options || {};
                        b.options.visible = true;
                    }
                    return b;
                });
                nb.option('buttons', buttons);
                nb.repaint();

            } else if (configuracion_transaccion_puntoventa.temporal_usuario == "" && configuracion_transaccion_puntoventa.empresa_maneja_temporales == true) {
                LoadSwalConfirm2('warning', 'Notificación', 'El usuario no tiene un documento temporal asignado.', 'btn btn-warning', 'Aceptar', cerrarTabPuntoVenta);
            } else if (configuracion_transaccion_puntoventa.temporal_usuario >= 0 && configuracion_transaccion_puntoventa.empresa_maneja_temporales == true) {
                LoadSwalConfirm2('warning', 'Notificación', 'El documento temporal asignado a su usuario debe ser un valor negativo.', 'btn btn-warning', 'Aceptar', cerrarTabPuntoVenta);
            } else {
                $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: '' });
            }

            PuntoDeVenta_Documento.focus();
        });
    }

    function ConsultarDocumento_MisTemporales(codigo_transaccion, doc_temporal) {

        $("#PuntoDeVenta_Transaccion").dxLookup({ value: codigo_transaccion });

        setTimeout(function () {
            $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: doc_temporal });
            PuntoDeVenta_ConsultarDocumento(doc_temporal);
        }, 500);
    }

    // Función para actualizar índice campos gestión documento
    function PuntoDeVenta_OrdenarIndexCampos() {
        var intervalo_cambio = 100;

        // Valor inicial index
        var index = PuntoDeVenta_TabIndex + 3;

        var manejaCartera = $("#PuntoDeVenta_Cartera").dxCheckBox("instance").option().value;

        // Transacciones
        Actualiza_TabIndex_PuntoDeVenta_Transaccion(index);
        index += 1;

        // Documento
        $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ tabIndex: index });
        index += 1;

        // Fecha documento
        if (configuracion_transaccion_puntoventa.fecha_doc) {
            $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({ tabIndex: index });
            index += 1;
        }

        // Tercero
        Actualiza_TabIndex_PuntoDeVenta_Tercero(index);
        index += 1;

        //Tercero RefCia
        if (configuracion_transaccion_puntoventa.encabezado_maneja_terceroRfcia) {
            $("#PuntoDeVenta_Tercero_RefCia").dxLookup({ tabIndex: index });
            index += 1;
        } else {
            $("#PuntoDeVenta_Tercero_RefCia").dxLookup({ tabIndex: -1 });
        }

        // Vendedor
        if (configuracion_transaccion_puntoventa.encabezado_maneja_Vendedor && configuracion_transaccion_puntoventa.encabezado_maneja_VendedorUsuario == false) {
            Actualiza_TabIndex_PuntoDeVenta_Vendedor(index);
            index += 1;
        } else {
            Actualiza_TabIndex_PuntoDeVenta_Vendedor(-1);
        }

        // Bodega
        if (configuracion_transaccion_puntoventa.encabezado_maneja_bodega) {
            Actualiza_TabIndex_PuntoDeVenta_Bodega(index);
            index += 1;
        } else {
            Actualiza_TabIndex_PuntoDeVenta_Bodega(-1);
        }

        //// BodegaD
        //if (configuracion_transaccion_puntoventa.encabezado_maneja_bodega_d) {
        //    Actualiza_TabIndex_PuntoDeVenta_Bodega_D(index);
        //    index += 1;
        //}

        // Parámetro 1 POS
        if (configuracion_transaccion_puntoventa.parametro1) {
            $("#PuntoDeVenta_Parametro1").dxLookup({ tabIndex: index });
            index += 1;
        } else {
            $("#PuntoDeVenta_Parametro1").dxLookup({ tabIndex: -1 });
        }

        // Cartera
        if (configuracion_transaccion_puntoventa.encabezado_captura_cartera) {
            $("#PuntoDeVenta_Cartera").dxCheckBox({ tabIndex: index });
            index += 1;

            if (manejaCartera) {
                $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ tabIndex: index });
                index += 1;
            } else {
                $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ tabIndex: -1 });
            }
        } else {
            if (manejaCartera) {
                $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ tabIndex: index });
                index += 1;
            }
        }

        //Descuento
        if (configuracion_transaccion_puntoventa.descuento) {
            $("#PuntoDeVenta_Descuento").dxNumberBox({ tabIndex: index });
            index += 1;
        } else {
            $("#PuntoDeVenta_Descuento").dxNumberBox({ tabIndex: -1 });
        }

        // Forma de pago
        if (configuracion_transaccion_puntoventa.formas_pago) {
            Actualiza_TabIndex_PuntoDeVenta_FormasPagoDIAN(index);
            index += 1;
        } else {
            Actualiza_TabIndex_PuntoDeVenta_FormasPagoDIAN(-1);
        }

        if (configuracion_transaccion_puntoventa.codigo_transaccion_aux) {
            // Transacción aúxiliar
            if (configuracion_transaccion_puntoventa.transaccion_referencia) {
                $("#PuntoDeVenta_transaccion_ref").dxLookup({ tabIndex: index });
                index += 1;
            } else {
                $("#PuntoDeVenta_transaccion_ref").dxLookup({ tabIndex: -1 });
            }

            //Documento referencia
            if (configuracion_transaccion_puntoventa.documento_referencia) {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ tabIndex: index });
                index += 1;
            } else {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ tabIndex: -1 });
            }

            //Notas Dian
            if (configuracion_transaccion_puntoventa.notas_dian) {
                $("#PuntoDeVenta_NotasDIAN").dxLookup({ tabIndex: index });
                index += 1;
            } else {
                $("#PuntoDeVenta_NotasDIAN").dxLookup({ tabIndex: -1 });

            }
        } else {
            $("#PuntoDeVenta_transaccion_ref").dxLookup({ tabIndex: -1 });
            $("#PuntoDeVenta_documento_ref").dxNumberBox({ tabIndex: -1 });
            $("#PuntoDeVenta_NotasDIAN").dxLookup({ tabIndex: -1 });
        }


        // Botón Guardar
        $("#PuntoDeVenta_BtnGuardarDocumento").attr("tabindex", index);
    }

    function ActivarF8Pedido_PuntoVenta() {

        //$("#txt_filtro_Documento_Pedido").off("keydown");
        $("#Documento_Pedido").keydown(function (data) {
            console.log("F8 Pedido ..");
            if (data.key == 'F8') {
                LoadSwalConfirm('warning', 'Cargar Pedido', '¿Desea cargar el pedido ' + txt_hgi_PuntoDeVenta_Pedido + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarPedido);
            }
        });
    }

    $scope.PuntoDeVenta_AsignarUltimoDocumento = function () {
        // Asignar valor al campo documento
        //$("#txtPuntoDeVenta_Documento").val(configuracion_transaccion_puntoventa.ultimo_consecutivo);
        $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: configuracion_transaccion_puntoventa.ultimo_consecutivo, max: configuracion_transaccion_puntoventa.ultimo_consecutivo });

        // Enfocar campo Documento
        //$("#txtPuntoDeVenta_Documento").focus();
        PuntoDeVenta_Documento.focus();
    }

    //Tecla Enter Terceros
    $scope.TeclaEnterDocumentoTercerosCtrl = function (data) {

        /// Vendedor Usuario en Transacciones y Vendedor en el formulario Usuarios
        var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
        if (txt_hgi_PuntoDeVenta_Transaccion != "") {

            SrvTransacciones.ConsultarPorCodigo(txt_hgi_PuntoDeVenta_Transaccion).then(function (datoss) {

                if (datoss.Datos.IntVendedorUsuario == "1") {
                    SrvUsuarios.ObtenerPorCodigoPermiso(datos_usuario[0].StrIdUsuario, false).then(function (datos) {
                        txt_hgi_PuntoDeVenta_Vendedor = datos.Datos.StrVendedor;
                        Set_PuntoDeVenta_Vendedor(datos.Datos.StrVendedor);
                        Bloquear_PuntoDeVenta_Vendedor();
                        Documento();
                    });
                } else if (data = "0" && txt_hgi_PuntoDeVenta_Documento == "" || txt_hgi_PuntoDeVenta_Documento == undefined || configuracion_transaccion_puntoventa.encabezado_maneja_Vendedor == true) {
                    SrvTerceros.ObtenerIdentificacion(txt_hgi_PuntoDeVenta_Tercero).then(function (datosv) {
                        txt_hgi_PuntoDeVenta_Vendedor = datosv[0].StrVendedor;
                        Set_PuntoDeVenta_Vendedor(datosv[0].StrVendedor);
                        Documento();

                    });
                }

                function Documento() {
                    if (!txt_hgi_PuntoDeVenta_Documento == "") {
                        SrvDocumentos.ObtenerPorDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento, Datos_PuntoDeVenta_StrIdCaja).then(function (datos) {
                            txt_hgi_PuntoDeVenta_Vendedor = datos.StrDVendedor;
                            Set_PuntoDeVenta_Vendedor(datos.StrDVendedor);
                        });
                    }
                }
            });


            TeclaEnterDocumento_PuntoVenta("txt_filtro_PuntoDeVenta_Tercero");
        }

    }

    $scope.TeclaEnterDocumentoVendedorCtrl = function (data) {
        TeclaEnterDocumento_PuntoVenta("txt_filtro_PuntoDeVenta_Vendedor");
    }

    $scope.TeclaEnterDocumentoBodegaCtrl = function (data) {
        TeclaEnterDocumento_PuntoVenta("txt_filtro_PuntoDeVenta_Bodega");
    }

    $scope.TeclaEnterDocumentoPedidoCtrl = function (data) {
        TeclaEnterDocumento_PuntoVenta("txt_filtro_Documento_Pedido");
    }

    //Tecla Enter Transacción aux
    $scope.TeclaEnterDocumentoTransaccionAuxCtrl = function (data) {
        TeclaEnterDocumento_PuntoVenta("txt_filtro_PuntoDeVenta_transaccion_ref");
    }

    $scope.TeclaEnterDocumentoMonedaCtrl = function (data) {
        TeclaEnterDocumento_PuntoVenta("txt_filtro_Documento_Moneda");
    }

    $scope.TeclaEnterDocumentoNotasDIANCtrl = function (data) {
        TeclaEnterDocumento_PuntoVenta("txt_filtro_PuntoDeVenta_NotasDIAN");
    }

    $scope.TeclaEnterDocumentoFormasPagoDIANCtrl = function (data) {
        TeclaEnterDocumento_PuntoVenta("txt_filtro_PuntoDeVenta_FormasPagoDIAN");
    }

    //Tecla enter en  Documento Cpto Doc Adicional
    $scope.TeclaEnterDocumento_Cpto_Doc_AdicionalCtrl = function (data) {
        TeclaEnterDocumento_PuntoVenta("txt_filtro_Documento_Cpto_Doc_Adicional");
    }

    //TeclaEnterDocumentoSucursal
    $scope.TeclaEnterDocumentoSucursalCtrl = function (data) {
        TeclaEnterDocumento_PuntoVenta("txt_filtro_Documento_Sucursal");
    }

    $scope.TeclaEnterCboDocumentoClaseCtrl = function (data) {
        TeclaEnterDocumento_PuntoVenta("txt_filtro_Documento_CboDocumentoClase");
    }


    $scope.TeclaEnterDocumentoCcostolCtrl = function (data) {
        TeclaEnterDocumento_PuntoVenta("txt_filtro_Documento_Ccosto");
    }

    $scope.TeclaEnterDocumentoSubCcostolCtrl = function (data) {
        TeclaEnterDocumento_PuntoVenta("txt_filtro_Documento_SubCcosto");
    }

    //Activa el tab de ubicación
    function ActivarTabUbicacion_PuntoVenta(tab) {
        $("#tabs_PuntoDeVenta_General").removeClass("active");
        $("#tabs_PuntoDeVenta_content_General").removeClass("active");
        $("#tabs_PuntoDeVenta_Ubicacion").addClass("active");
        $("#tabs_PuntoDeVenta_content_Ubicacion").addClass("active");
        $('#tabs_PuntoDeVenta_Ubicacion').click();
    }

    //Activa el Tab General
    function PuntoDeVenta_ActivarTabGeneral(tab) {
        $("#tabs_PuntoDeVenta_Ubicacion").removeClass("active");
        $("#tabs_PuntoDeVenta_content_Ubicacion").removeClass("active");
        $("#tabs_PuntoDeVenta_General").addClass("active");
        $("#tabs_PuntoDeVenta_content_General").addClass("active");
        $('#tabs_PuntoDeVenta_General').click();
    }

    var Tecla_Enter_Transaccion = true;

    $rootScope.EditarDocumento_PuntoVenta = function () {

        DocumentosIrAGestion();

        var id_doc_edit = sessionStorage.getItem("DocEdit");

        if (id_doc_edit != undefined && id_doc_edit != '') {
            SrvDocumentos.ObtenerPorIdSeguridadPOS(id_doc_edit).then(function (doc) {

                CargarConfiguracionTransaccion_PuntoVenta(doc).then(function (documento) {
                    //Edición del formulario desde la lista de documentos
                    if (documento != "" && documento != undefined) {
                        txt_hgi_PuntodeVenta_idSeguridad = documento.IdSeguridad;
                        txt_hgi_PuntoDeVenta_Documento = documento.IntDocumento;
                        //Se debe Validar si se va a colocar dentro del tecla enter del tercero
                        txt_hgi_PuntoDeVenta_Tercero = documento.StrTercero;
                        txt_hgi_PuntoDeVenta_Tercero_RefCia = documento.StrTerceroAux;
                        txt_hgi_PuntoDeVenta_Vendedor = documento.StrDVendedor;
                        txt_hgi_PuntoDeVenta_Parametro1 = documento.StrParametroDoc;
                        txt_hgi_PuntoDeVenta_Bodega = documento.IntBodega;
                        txt_hgi_PuntoDeVenta_Bodega_D = documento.IntBodegaDes;

                        $rootScope.PuntoDeVenta_ConsultarProductos();
                        $rootScope.ConsultarLotes_PuntoDeVenta("");
                        $rootScope.ConsultarTallas_PuntoDeVenta("", "");
                        $rootScope.ConsultarColores_PuntoDeVenta("", "", "");

                        $("#txtPuntoDeVenta_Documento").val(documento.IntDocumento);
                        $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: documento.IntDocumento });
                        try {
                            ConsultarDetalleProductos_PuntoVenta(documento);
                            ConsultarCargaProductos_PuntoVenta(documento);
                        } catch (e) { }
                        try {
                            LlenarEncabezado_Documento_PuntoVenta(documento);
                        } catch (e) { }
                    }
                    //Configura los indices de los campos
                    PuntoDeVenta_OrdenarIndexCampos();
                }, function (reason) {
                    console.log(reason); // Error!
                    Tecla_Enter_Transaccion = true;
                });
            });
        }

    };

    function CargarConfiguracionTransaccion_PuntoVenta(documento) {
        return new Promise(function (resolve, reject) {
            //SrvDocumentos.ObtenerPorIdSeguridadPOS($routeParams.IdSeguridad).then(function (documento) {
            Tecla_Enter_Transaccion = false;
            Set_PuntoDeVenta_Transaccion(documento.IntTransaccion);
            txt_hgi_PuntoDeVenta_Transaccion = documento.IntTransaccion;
            var indexTransacciones = $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().tabIndex;

            //Validamos que la transacción no este vacia para ir a buscar la configuración
            if (txt_hgi_PuntoDeVenta_Transaccion != undefined && txt_hgi_PuntoDeVenta_Transaccion != "") {
                $('#txtPuntoDeVenta_Documento').val("");
                $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: '' });
                txt_hgi_PuntoDeVenta_Documento = "";
                SrvTransacciones.ConsultarConfiguracion(txt_hgi_PuntoDeVenta_Transaccion).then(function (datos) {
                    //Coloco el tab de General activo--se debe validar ya que aun tiene un pequeño detalle
                    $("#tabs_documento_Ubicacion").removeClass("active");
                    $("#tabs_documento_content_Ubicacion").removeClass("active");

                    $("#tabs_documento_General").addClass("active");
                    $("#tabs_documento_content_General").addClass("active");
                    $('#tabs_documento_General').click();

                    //$('#txt_filtro_PuntoDeVenta_Tercero').focus();
                    envia_foco_al_siguiente_campo(indexTransacciones);

                    $("#lblPuntoDeVenta_UltimoDocumento").text(datos.ultimo_consecutivo);
                    //Se valida si manesa control de consecutivo
                    documento_maneja_consecutivo = datos.maneja_consecutivo;

                    configuracion_transaccion_puntoventa = datos;

                    PuntoDeVenta_LimpiarDocumento();

                    //Envia los datos de configuración al metodo que configura el documento según la trnasacción
                    ConfiguraDocumentoTransaccion_PuntoVenta(datos);

                    ConsultarDetalleProductos_PuntoVenta("");
                    ConsultarCargaProductos_PuntoVenta("");

                    resolve(documento);
                });
            }

            envia_foco_al_siguiente_campo(indexTransacciones);

        });
    }

    $rootScope.ActualizarCantidadMaxima_PuntoVenta = function (index, cantidad, mensaje, alerta) {
        if (configuracion_transaccion_puntoventa.control_existencias > 0 && configuracion_transaccion_puntoventa.det_valida_cantidad) { //Bloquea y Alerta
            if (cantidad != undefined) {
                $('#txtPuntoDeVenta_Detalle_Cantidad_' + index).dxNumberBox().dxValidator({
                    validationGroup: "ValidarGestionDocumentoDetalle_" + index,
                    validationRules: [{
                        type: "numeric",
                        message: "El campo debe ser numerico"
                    }, {
                        type: "range",
                        min: (configuracion_transaccion_puntoventa.det_cantidad_minima <= 0) ? 1 : configuracion_transaccion_puntoventa.det_cantidad_minima,
                        message: "La cantidad minima es " + (configuracion_transaccion_puntoventa.det_cantidad_minima <= 0) ? 1 : configuracion_transaccion_puntoventa.det_cantidad_minima
                    }]
                });

                if (mensaje != "") {
                    if (configuracion_transaccion_puntoventa.control_existencias == 1) {//Alerta
                        if ($("#txtPuntoDeVenta_Detalle_Cantidad_" + index).dxNumberBox("instance").option().value > cantidad && alerta) {
                            DevExpress.ui.notify(mensaje, 'warning', 3000);
                        }
                    }
                    if (configuracion_transaccion_puntoventa.control_existencias == 2) {//Bloqueo

                        $('#txtPuntoDeVenta_Detalle_Cantidad_' + index).dxNumberBox().dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + index,
                            validationRules: [{
                                type: "numeric",
                                message: "El campo debe ser numerico"
                            }, {
                                type: "range",
                                min: (configuracion_transaccion_puntoventa.det_cantidad_minima <= 0) ? 1 : configuracion_transaccion_puntoventa.det_cantidad_minima,
                                message: "La cantidad minima es " + (configuracion_transaccion_puntoventa.det_cantidad_minima <= 0) ? 1 : configuracion_transaccion_puntoventa.det_cantidad_minima
                            },
                            {
                                type: "range",
                                max: cantidad,
                                message: "Saldo Inexistente"
                            }
                            ]
                        });

                        if ($("#txtPuntoDeVenta_Detalle_Cantidad_" + index).dxNumberBox("instance").option().value > cantidad && alerta) {
                            DevExpress.ui.notify(mensaje, 'error', 3000);
                        }
                    }

                    if (configuracion_transaccion_puntoventa.control_existencias == 3) {//Bloqueo Saldo - Pedidos
                        if ($("#txtPuntoDeVenta_Detalle_Cantidad_" + index).dxNumberBox("instance").option().value > cantidad && alerta) {
                            DevExpress.ui.notify(mensaje, 'error', 3000);
                        }
                    }
                }
            }
        }
    }

    $rootScope.validaCantidad_PuntoVenta = function (Producto, Lote, Talla, Color, Cantidad, index, focus) {

        if (Producto != "") {
            imagen_de_carga = false;
            SrvProductos.ObtenerValorUnitario(txt_hgi_PuntoDeVenta_Bodega, txt_hgi_PuntoDeVenta_Tercero, "0", Producto, "0", "0", "0", Cantidad, txt_hgi_PuntodeVenta_fecha, txt_hgi_PuntoDeVenta_Transaccion).then(function (resp) {
                $("#txtPuntoDeVenta_Detalle_ValorUnitario_1").dxNumberBox({ value: resp });
                detalle.IntValorUnitario = resp;
                documento_detalle_activo.StrProducto = Producto;

                bandera_vr_unitario_pv = true;

                $("#txtPuntoDeVenta_Detalle_Boton_1").dxButton({ disabled: false })

            });
        }

        if (configuracion_transaccion_puntoventa.det_valida_cantidad) {
            if (Producto != "") {
                imagen_de_carga = false;
                SrvDocumentos.ValidarCantidad(txt_hgi_PuntoDeVenta_Transaccion, Producto, txt_hgi_PuntoDeVenta_Bodega, Lote, Talla, Color, Cantidad).then(function (data) {
                    if (!focus) {
                        $rootScope.ActualizarCantidadMaxima_PuntoVenta(index, data.Saldo, data.Mensaje, true);
                    }
                });
            }
        }
    }

    $rootScope.validaExistencia_PuntoVenta = function (Producto, index, focus) {
        if (configuracion_transaccion_puntoventa.existencia || configuracion_transaccion_puntoventa.det_valida_cantidad) {
            if (Producto != "") {
                imagen_de_carga = false;
                SrvProductos.ConsultarExistencia(Producto, txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Bodega).then(function (data) {
                    var existencia = (data.inventario == undefined) ? '' : data.inventario;

                    if (!focus && data.maneja_kardex) {
                        $rootScope.ActualizarCantidadMaxima_PuntoVenta(index, data.inventario, "", false);
                    }
                });

            }
        }


        if ($("#txtPuntoDeVenta_Detalle_Producto_cursor_1").val() != "") {
            if (configuracion_transaccion_puntoventa.det_capturar_costo || configuracion_transaccion_puntoventa.det_mostrar_costo || configuracion_transaccion_puntoventa.det_costo_precio_unitario) {
                if (Producto != "") {
                    if (configuracion_transaccion_puntoventa.costeo_registro) {
                        imagen_de_carga = false;
                        SrvProductos.ConsultarCosto(Producto, txt_hgi_PuntoDeVenta_Bodega).then(function (costo) {
                            try {
                                //var cantidad_productos = $('#txtPuntoDeVenta_Detalle_Cantidad_1').dxNumberBox("instance").option().value;

                                if (detalle_documento_actual.IdSeguridad == "" || detalle_documento_actual.IdSeguridad == undefined) {
                                    if ($("#txtPuntoDeVenta_Detalle_Producto_cursor_1").val() != "") {
                                        $('#txtPuntoDeVenta_Detalle_VrCosto_1').dxNumberBox({ value: costo });
                                    }
                                }
                            } catch (e) {
                                console.log("sendRequest: ", e);
                            }
                        });
                    } else {
                        $('#txtPuntoDeVenta_Detalle_VrCosto_1').dxNumberBox({ value: 0 });
                    }
                }
            }
        }
    }

    $rootScope.validaExistenciaLotes_PuntoVenta = function (Producto, index, lote, talla, color, focus) {
        if (configuracion_transaccion_puntoventa.existencia || configuracion_transaccion_puntoventa.det_valida_cantidad) {
            if (Producto != "") {
                imagen_de_carga = false;
                SrvProductos.ConsultarExistenciaxlotes(Producto, txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Bodega, lote, talla, color).then(function (data) {
                    var existencia = (data.inventario == undefined) ? '' : data.inventario;

                    if (!focus && data.maneja_kardex) {
                        $rootScope.ActualizarCantidadMaxima_PuntoVenta(index, data.inventario, "", false);
                    }
                });

            }
        }

        if ($("#txtPuntoDeVenta_Detalle_Producto_cursor_1").val() != "") {
            if (configuracion_transaccion_puntoventa.det_capturar_costo || configuracion_transaccion_puntoventa.det_mostrar_costo || configuracion_transaccion_puntoventa.det_costo_precio_unitario) {
                if (Producto != "") {
                    if (configuracion_transaccion_puntoventa.costeo_registro) {
                        imagen_de_carga = false;
                        SrvProductos.ConsultarCosto(Producto, txt_hgi_PuntoDeVenta_Bodega, lote).then(function (costo) {
                            try {
                                //var cantidad_productos = $('#txtPuntoDeVenta_Detalle_Cantidad_1').dxNumberBox("instance").option().value;

                                if (detalle_documento_actual.IdSeguridad == "" || detalle_documento_actual.IdSeguridad == undefined) {
                                    if ($("#txtPuntoDeVenta_Detalle_Producto_cursor_1").val() != "") {
                                        $('#txtPuntoDeVenta_Detalle_VrCosto_1').dxNumberBox({ value: costo });
                                    }
                                }
                            } catch (e) {
                                console.log("sendRequest: ", e);
                            }
                        });
                    } else {
                        $('#txtPuntoDeVenta_Detalle_VrCosto_1').dxNumberBox({ value: 0 });
                    }
                }
            }
        }
    }

    var sendRequest = function (options, n) {
        //var d = $.Deferred();

        try {
            if (configuracion_transaccion_puntoventa.control_costo > 0 || valida_precio_minimo == true) {
                var fecha_doc = $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox("instance").option().value;
                imagen_de_carga = false;
                SrvDocumentos.ValidaVlrUnitario(txt_hgi_PuntoDeVenta_Transaccion, options.data.StrProducto, '0', txt_hgi_PuntoDeVenta_Tercero, fecha_doc, n.value).then(function (data) {
                    if (data.Resultado > 0) {

                        var index = options.rowIndex + 1;
                        $('#txtPuntoDeVenta_Detalle_ValorUnitario_' + index).dxNumberBox().dxValidator({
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
                        $('#txtPuntoDeVenta_Detalle_ValorUnitario_' + index).dxNumberBox().dxValidator({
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

    $rootScope.validaCosto_PuntoVenta = function (Producto, Precio, index) {
        if (configuracion_transaccion_puntoventa.control_costo > 0 || configuracion_transaccion_puntoventa.preciominimo > 0) {
            if (Producto != "") {

                //transaccion, producto, bodega, tercero, fecha, valor_unitario
                var fecha_doc = $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox("instance").option().value;
                SrvDocumentos.ValidaVlrUnitario(txt_hgi_PuntoDeVenta_Transaccion, Producto, '0', txt_hgi_PuntoDeVenta_Tercero, fecha_doc, Precio).then(function (data) {
                    return false;
                });
            }
        }
    }

    $rootScope.ActualizarPrecioMinimo_PuntoVenta = function (index) {
        if (configuracion_transaccion_puntoventa.control_costo > 0 || configuracion_transaccion_puntoventa.valida_precio_minimo > 0) {
            $('#txtPuntoDeVenta_Detalle_ValorUnitario_' + index).dxNumberBox().dxValidator({
                validationGroup: "ValidarGestionDocumentoDetalle_" + index,
            }).dxValidator({
                validationGroup: "ValidarGestionDocumentoDetalle_1",
            }).dxValidator({
                validationGroup: "ValidarGestionDocumentoDetalle_1",
                validationRules: [{
                    type: "numeric",
                    message: "El campo debe ser numerico"
                }, {
                    type: "range",
                    min: configuracion_transaccion_puntoventa.det_cantidad_minima,
                    message: "El valor minimo debe ser cero "
                }]
            }).appendTo(container);
        }
    }

    $scope.TeclaEnterDocumentoTransaccionesPedidosCtrl = function (codigo_transaccion) {

        if ((codigo_transaccion != "" && codigo_transaccion != undefined) && configuracion_transaccion_puntoventa.encabezado_maneja_pedido) {
            imagen_de_carga = false;
            SrvTransacciones.ConsultarDocumentoConsecutivo(codigo_transaccion).then(function (ultimo_consecutivo) {
                $("#Documento_Inicial_Pedido").dxNumberBox({
                    value: ultimo_consecutivo
                });
            });
        }
    }

    $scope.TeclaEnterDocumentoTransaccionesCargaCtrl = function (codigo_transaccion) {
        if ((codigo_transaccion != "" && codigo_transaccion != undefined) && configuracion_transaccion_puntoventa.encabezado_maneja_pedido) {
            imagen_de_carga = false;
            SrvTransacciones.ConsultarDocumentoConsecutivo(codigo_transaccion).then(function (ultimo_consecutivo) {
                $("#PuntoDeVenta_ModalCargarDocumento_Documento").dxNumberBox({ value: ultimo_consecutivo });
            });
        }
    }

    // Obtener tab index para el modal de Cargar documento
    let PuntoDeVenta_modalCargarDocumento_Index = codPermiso_PuntoDeVenta + "01";
    PuntoDeVenta_modalCargarDocumento_Index = parseInt(PuntoDeVenta_modalCargarDocumento_Index);

    // Cargar lista de transacciones
    CargarListaLookupCD("/api/Transacciones/ObtenerLista?transaccion_tipo_pos=true", "PuntoDeVenta_ModalCargarDocumento_Transaccion", "Transacción", "IntIdTransaccion", "StrDescripcion", PuntoDeVenta_modalCargarDocumento_Index);
    $("#PuntoDeVenta_ModalCargarDocumento_Transaccion").dxLookup({
        tabIndex: PuntoDeVenta_modalCargarDocumento_Index,
        label: "Transacción",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
    });

    // Mostrar campo Documento
    $("#PuntoDeVenta_ModalCargarDocumento_Documento").dxNumberBox({
        label: "Documento",
        value: 0,
        tabIndex: PuntoDeVenta_modalCargarDocumento_Index + 1,
        inputAttr: {
            style: "text-align: right;",
        }
    }).dxValidator({
        validationGroup: ValidarGestionDocumentoPedido,
        validationRules: [{
            type: "required",
            message: "Documento requerido"
        }, {
            type: "range",
            min: 0,
            message: "Documento no válido"
        }]
    });

    // Botón para cerrar modal Cargar documento
    $("#PuntoDeVenta_ModalCargarDocumento_BtnAceptar").dxButton({
        text: "Aceptar",
        type: "success",
        tabIndex: PuntoDeVenta_modalCargarDocumento_Index + 2,
        validationGroup: ValidarGestionDocumentoPedido,
        onClick: function (e) {
            // Proceso Cargar documento F8
            try {
                if (configuracion_transaccion_puntoventa.encabezado_carga_documento_F8) {
                    var documento = $('#PuntoDeVenta_ModalCargarDocumento_Documento').dxNumberBox("instance").option().value;
                    LoadSwalConfirm('warning', 'Cargar Documento', '¿Desea cargar el documento ' + documento + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.PuntoDeVenta_CargarDocumentoF8);
                    cerrarModal('PuntoDeVenta_ModalCargarDocumento');
                }
            } catch (e) { }
        },
    });

    // Botón para cerrar modal Cargar documento
    $("#PuntoDeVenta_ModalCargarDocumento_BtnCancelar").dxButton({
        text: "Cancelar",
        type: "danger",
        tabIndex: PuntoDeVenta_modalCargarDocumento_Index + 3,
        validationGroup: ValidarGestionDocumentoPedido,
        onClick: function (e) {
            // Cerrar modal Cargar documento
            cerrarModal('PuntoDeVenta_ModalCargarDocumento');

            // Enfocar campo Documento
            PuntoDeVenta_Documento.focus();
        },
    });

    //*** CAMPOS PARA CREAR TERCERO PUNTO DE VENTA ***//
    $scope.PuntoDeVenta_TeclaEnterTerceroTipoPersonaCtrl = function (Datos_Tercero_TipoPersona_PV) {

        $("#PuntoDeVenta_CrearTercero_PrimerNombre").dxValidator({
            validationGroup: GrupoValidarTerceroPV,
            validationRules: [{
                type: 'custom', validationCallback: function (options) {
                    var nombre = $('input:text[name=PuntoDeVenta_CrearTercero_PrimerNombre]').val();
                    if ((Datos_Tercero_TipoPersona_PV == '1') && (nombre == '')) {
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
    $("#PuntoDeVenta_CrearTercero_Identificacion").dxTextBox({
        label: "Identificación",
        tabIndex: 4021301,
        name: "PuntoDeVenta_CrearTercero_Identificacion",
        onValueChanged: function (data) {
            Datos_Tercero_Codigo_PV = data.value;

            // Validar campo
            $('#PuntoDeVenta_CrearTercero_Identificacion').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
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
            if (Datos_Tercero_Codigo_PV != "" && Datos_Tercero_Codigo_PV != undefined) {
                CalcularDV();
                $("#BtnTercero_ConsultaDatosDian_PuntoDeVenta").dxButton({ visible: true, disabled: false })
            }

        },
        onFocusOut: function (data) {
            MaestroExiste(AlmacenTerceros, "StrIdTercero", "StrNombre", data.component._changedValue);
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroPV,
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
    $("#PuntoDeVenta_CrearTercero_DV").dxTextBox({
        label: "Dígito de Verificación",
        //tabIndex: 1,
        disabled: true,
        name: "PuntoDeVenta_CrearTercero_DV",
        onValueChanged: function (data) {
            Datos_Tercero_Dv_PV = data.value;
        }
    });

    // Nombre
    $("#PuntoDeVenta_CrearTercero_Nombre").dxTextBox({
        label: "Nombre",
        //tabIndex: 2,
        disabled: true,
        name: "PuntoDeVenta_CrearTercero_Nombre",
        onValueChanged: function (data) {
            Datos_Tercero_Nombre_PV = data.value;
        }
    });

    // Tipo de identificación
    CargarListaLookup("/api/DatosFijos/TipoIdentificacionNew/", "PuntoDeVenta_CrearTercero_TipoIden", "", "Codigo", "Descripcion", 4021302);
    $("#PuntoDeVenta_CrearTercero_TipoIden").dxLookup({
        label: "Tipo de Identificación",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_TipoIden_PV = e.value;

            $('#PuntoDeVenta_CrearTercero_TipoIden').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: "required",
                    message: "Campo Tipo de Identificación requerido."
                }]
            });
        },
    }).dxValidator({
        validationGroup: GrupoValidarTerceroPV,
        validationRules: [{
            type: "required",
            message: "Campo Tipo de Identificación requerido."
        }]
    });

    // Primer apellido
    $("#PuntoDeVenta_CrearTercero_PrimerApellido").dxTextBox({
        label: "Primer Apellido/Razón Social",
        tabIndex: 4021303,
        name: "PuntoDeVenta_CrearTercero_PrimerApellido",
        onValueChanged: function (data) {
            Datos_Tercero_PApellido_PV = data.value;
            Concatenar();

            // Validar campo
            $('#PuntoDeVenta_CrearTercero_PrimerApellido').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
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
        validationGroup: GrupoValidarTerceroPV,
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
    $("#PuntoDeVenta_CrearTercero_SegundoApellido").dxTextBox({
        label: "Segundo Apellido",
        tabIndex: 4021304,
        name: "PuntoDeVenta_CrearTercero_SegundoApellido",
        onValueChanged: function (data) {
            Datos_Tercero_SApellido_PV = data.value;
            Concatenar();
            // Validar campo
            $('#PuntoDeVenta_CrearTercero_SegundoApellido').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: "stringLength",
                    max: 50,
                    min: 0,
                    message: "El segundo apellido no puede ser mayor a los 50 caracteres"
                }]
            });
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroPV,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El segundo apellido no puede ser mayor a los 50 caracteres"
        }]
    });

    // Primer nombre
    $("#PuntoDeVenta_CrearTercero_PrimerNombre").dxTextBox({
        label: "Primer Nombre",
        tabIndex: 4021305,
        name: "PuntoDeVenta_CrearTercero_PrimerNombre",
        onValueChanged: function (data) {
            Datos_Tercero_PNombre_PV = data.value;
            Concatenar();

            // Validar campo
            $('#PuntoDeVenta_CrearTercero_PrimerNombre').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: 'custom', validationCallback: function (options) {
                        var nombre = $('input:text[name=PuntoDeVenta_CrearTercero_PrimerNombre]').val();
                        if ((Datos_Tercero_TipoPersona_PV == '1') && (nombre == '')) {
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
        validationGroup: GrupoValidarTerceroPV,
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
    $("#PuntoDeVenta_CrearTercero_SegundoNombre").dxTextBox({
        label: "Segundo Nombre",
        tabIndex: 4021306,
        name: "PuntoDeVenta_CrearTercero_SegundoNombre",
        onValueChanged: function (data) {
            Datos_Tercero_SNombre_PV = data.value;
            Concatenar();

            // Validar campo
            $('#PuntoDeVenta_CrearTercero_SegundoNombre').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: "stringLength",
                    max: 50,
                    min: 0,
                    message: "El segundo nombre no puede ser mayor a los 50 caracteres"
                }]
            });
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroPV,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El segundo nombre no puede ser mayor a los 50 caracteres"
        }]
    });

    // Correo Facturación Electrónica
    $("#PuntoDeVenta_CrearTercero_EmailFE").dxTextBox({
        label: "Email Fac. E",
        tabIndex: 4021307,
        name: "PuntoDeVenta_CrearTercero_EmailFE",
        //value: emailFE_tercero_defecto,
        onValueChanged: function (data) {
            Datos_Tercero_EmailFE_PV = data.value;
            // Validar campo
            $('#PuntoDeVenta_CrearTercero_EmailFE').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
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
        validationGroup: GrupoValidarTerceroPV,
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

    $("#PuntoDeVenta_CrearTercero_DatosExtras").dxAccordion({
        items: [
            {
                title: "Datos opcionales",
                template: function (itemData, itemIndex, itemElement) {
                    itemElement.append(`
                    <div class="row mt-2">
                        <div class="col-6">
                            <div class="dx-field">
                                <div class="editor_personalizado" id="PuntoDeVenta_CrearTercero_TipoPersona"></div>
                            </div>
                        </div>

                        <div class="col-6">
                            <div class="dx-field">
                                <div class="editor_personalizado" id="PuntoDeVenta_CrearTercero_RegimenV"></div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-6">
                            <div class="dx-field">
                                <div class="editor_personalizado" id="PuntoDeVenta_CrearTercero_NombreComercial"></div>
                            </div>
                        </div>

                        <div class="col-6">
                            <div class="dx-field">
                                <div class="editor_personalizado" id="PuntoDeVenta_CrearTercero_Telefono"></div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-6">
                            <div class="dx-field">
                                <div class="editor_personalizado" id="PuntoDeVenta_CrearTercero_Direccion"></div>
                            </div>
                        </div>

                        <div class="col-6">
                            <div class="dx-field">
                                <div class="editor_personalizado" id="PuntoDeVenta_CrearTercero_Ciudad"></div>
                            </div>
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-6">
                            <div class="dx-field">
                                <div class="editor_personalizado" id="PuntoDeVenta_CrearTercero_TipoTercero"></div>
                            </div>
                        </div>

                        <div class="col-6">
                            <div class="dx-field">
                                <div class="editor_personalizado" id="PuntoDeVenta_CrearTercero_Vendedor"></div>
                            </div>
                        </div>
                    </div>
                `);

                    // ---- Tipo de Persona
                    CargarListaLookup("/api/DatosFijos/TipoPersonaNew/", "PuntoDeVenta_CrearTercero_TipoPersona", "", "Codigo", "Descripcion", 4021309);
                    $("#PuntoDeVenta_CrearTercero_TipoPersona").dxLookup({
                        label: "Tipo Persona",
                        placeholder: '',
                        dropDownOptions: {
                            hideOnOutsideClick: true,
                            showTitle: true,
                        },
                        onValueChanged: function (e) {
                            Datos_Tercero_TipoPersona_PV = e.value;

                            PuntoDeVenta_TeclaEnterTerceroTipoPersona();

                            $('#PuntoDeVenta_CrearTercero_TipoPersona').dxLookup({}).dxValidator({
                                validationGroup: GrupoValidarTerceroPV,
                                validationRules: [{
                                    type: "required",
                                    message: "Campo Tipo Persona requerido."
                                }]
                            });
                        },
                    }).dxValidator({
                        validationGroup: GrupoValidarTerceroPV,
                        validationRules: [{
                            type: "required",
                            message: "Campo Tipo Persona requerido."
                        }]
                    });

                    // ---- Régimen de Ventas
                    CargarListaLookup("/api/RegimenVentas/ConsultarNew?valida_permiso=false", "PuntoDeVenta_CrearTercero_RegimenV", "", "IntIdRegimen", "StrDescripcion", 4021310);
                    $("#PuntoDeVenta_CrearTercero_RegimenV").dxLookup({
                        label: "Régimen V.",
                        placeholder: '',
                        dropDownOptions: {
                            hideOnOutsideClick: true,
                            showTitle: true,
                        },
                        onValueChanged: function (e) {
                            Datos_Tercero_RegimenV_PV = e.value;

                            $('#PuntoDeVenta_CrearTercero_RegimenV').dxLookup({}).dxValidator({
                                validationGroup: GrupoValidarTerceroPV,
                                validationRules: [{
                                    type: "required",
                                    message: "Campo Régimen Venta requerido."
                                }]
                            });
                        },
                    }).dxValidator({
                        validationGroup: GrupoValidarTerceroPV,
                        validationRules: [{
                            type: "required",
                            message: "Campo Régimen Venta requerido."
                        }]
                    });

                    // ---- Nombre comercial
                    $("#PuntoDeVenta_CrearTercero_NombreComercial").dxTextBox({
                        label: "Nombre Comercial",
                        tabIndex: 4021311,
                        name: "PuntoDeVenta_CrearTercero_NombreComercial",
                        onValueChanged: function (data) {
                            Datos_Tercero_NombreCom_PV = data.value;

                            $('#PuntoDeVenta_CrearTercero_NombreComercial').dxTextBox({}).dxValidator({
                                validationGroup: GrupoValidarTerceroPV,
                                validationRules: [{
                                    type: "stringLength",
                                    max: 150,
                                    min: 0,
                                    message: "El nombre comercial no puede ser mayor a los 150 caracteres"
                                }]
                            });
                        }
                    }).dxValidator({
                        validationGroup: GrupoValidarTerceroPV,
                        validationRules: [{
                            type: "stringLength",
                            max: 150,
                            min: 0,
                            message: "El nombre comercial no puede ser mayor a los 150 caracteres"
                        }]
                    });

                    // ---- Teléfono
                    $("#PuntoDeVenta_CrearTercero_Telefono").dxTextBox({
                        label: "Teléfono",
                        tabIndex: 4021312,
                        name: "PuntoDeVenta_CrearTercero_Telefono",
                        onValueChanged: function (data) {
                            Datos_Tercero_StrTelefono_PV = data.value;

                            $('#PuntoDeVenta_CrearTercero_Telefono').dxTextBox({}).dxValidator({
                                validationGroup: GrupoValidarTerceroPV,
                                validationRules: [{
                                    type: "stringLength",
                                    max: 80,
                                    message: "El teléfono no puede ser mayor a los 80 caracteres."
                                }]
                            });
                        }
                    }).dxValidator({
                        validationGroup: GrupoValidarTerceroPV,
                        validationRules: [{
                            type: "stringLength",
                            max: 80,
                            message: "El teléfono no puede ser mayor a los 80 caracteres."
                        }]
                    });

                    // ---- Dirección
                    $("#PuntoDeVenta_CrearTercero_Direccion").dxTextBox({
                        label: "Dirección",
                        tabIndex: 4021313,
                        name: "PuntoDeVenta_CrearTercero_Direccion",
                        onValueChanged: function (data) {
                            Datos_Tercero_Direccion_PV = data.value;

                            $('#PuntoDeVenta_CrearTercero_Direccion').dxTextBox({}).dxValidator({
                                validationGroup: GrupoValidarTerceroPV,
                                validationRules: [{
                                    type: "stringLength",
                                    max: 80,
                                    message: "La dirección no puede ser mayor a los 80 caracteres."
                                }]
                            });
                        }
                    }).dxValidator({
                        validationGroup: GrupoValidarTerceroPV,
                        validationRules: [{
                            type: "stringLength",
                            max: 80,
                            message: "La dirección no puede ser mayor a los 80 caracteres."
                        }]
                    });

                    // ---- Ciudad
                    CargarListaLookup("/api/Ciudades/ConsultarNew?valida_permiso=false", "PuntoDeVenta_CrearTercero_Ciudad", "", "StrIdCiudad", "StrDescripcion", 4021314);
                    $("#PuntoDeVenta_CrearTercero_Ciudad").dxLookup({
                        label: "Ciudad",
                        placeholder: '',
                        dropDownOptions: {
                            hideOnOutsideClick: true,
                            showTitle: true,
                        },
                        onValueChanged: function (e) {
                            Datos_Tercero_Ciudad_PV = e.value;
                        },
                    });

                    // ---- Tipo Tercero
                    CargarListaLookup("/api/TiposTerceros/ConsultarNew?valida_permiso=false", "PuntoDeVenta_CrearTercero_TipoTercero", "", "IntIdTipoTercero", "StrDescripcion", 4021315);
                    $("#PuntoDeVenta_CrearTercero_TipoTercero").dxLookup({
                        label: "Tipo Tercero",
                        placeholder: '',
                        dropDownOptions: {
                            hideOnOutsideClick: true,
                            showTitle: true,
                        },
                        onValueChanged: function (e) {
                            Datos_Tercero_TipoTercero_PV = e.value;
                        },
                    });

                    // ---- Vendedor
                    CargarListaLookup("/api/Vendedores/ObtenerListaActivos", "PuntoDeVenta_CrearTercero_Vendedor", "", "StrIdVendedor", "StrNombre", 4021316);
                    $("#PuntoDeVenta_CrearTercero_Vendedor").dxLookup({
                        label: "Vendedor",
                        placeholder: '',
                        dropDownOptions: {
                            hideOnOutsideClick: true,
                            showTitle: true,
                        },
                        onValueChanged: function (e) {
                            Datos_Tercero_Vendedor_PV = e.value;
                        },
                        onClosed: function (e) {
                            envia_foco_al_siguiente_campo(4021307);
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
    $("#PuntoDeVenta_ModalCrearTerceros_BtnAceptar").dxButton({
        tabIndex: 4021308,
        text: "Guardar",
        type: "success",
        validationGroup: GrupoValidarTerceroPV,
        onClick: function (e) {

            // Identificación
            $('#PuntoDeVenta_CrearTercero_Identificacion').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: "required",
                    message: "La Identificación es requerida."
                }]
            });

            // Tipo de identificación
            $('#PuntoDeVenta_CrearTercero_TipoIden').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: "required",
                    message: "Campo Tipo de Identificación requerido."
                }]
            });

            // Primer apellido
            $("#PuntoDeVenta_CrearTercero_PrimerApellido").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: "required",
                    message: "El primer apellido/Razón Social es requerido."
                },
                {
                    type: "stringLength",
                    max: 150,
                    min: 0,
                    message: "El primer apellido/Razón Social no puede ser mayor a los 150 caracteres"

                }]
            });

            // Segundo apellido
            $("#PuntoDeVenta_CrearTercero_SegundoApellido").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: "stringLength",
                    max: 50,
                    min: 0,
                    message: "El segundo apellido no puede ser mayor a los 50 caracteres"
                }]
            });

            // Primer nombre
            $('#PuntoDeVenta_CrearTercero_PrimerNombre').dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: 'custom', validationCallback: function (options) {
                        var nombre = $('input:text[name=PuntoDeVenta_CrearTercero_PrimerNombre]').val();
                        if ((Datos_Tercero_TipoPersona_PV == '1') && (nombre == '')) {
                            options.rule.message = "Campo Primer Nombre requerido.";
                            return false;
                        } else {
                            return true;
                        }
                    }
                }]
            });

            // Segundo nombre
            $("#PuntoDeVenta_CrearTercero_SegundoNombre").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: "stringLength",
                    max: 50,
                    min: 0,
                    message: "El segundo nombre no puede ser mayor a los 50 caracteres"
                }]
            });

            // Correo Facturación Electrónica
            $("#PuntoDeVenta_CrearTercero_EmailFE").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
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
            $("#PuntoDeVenta_CrearTercero_TipoPersona").dxLookup({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: "required",
                    message: "Campo Tipo Persona requerido."
                }]
            });

            // Nombre comercial
            $("#PuntoDeVenta_CrearTercero_NombreComercial").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: "stringLength",
                    max: 150,
                    min: 0,
                    message: "El nombre comercial no puede ser mayor a los 150 caracteres"
                }]
            });

            // Teléfono
            $("#PuntoDeVenta_CrearTercero_Telefono").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: "stringLength",
                    max: 80,
                    message: "El teléfono no puede ser mayor a los 80 caracteres."
                }]
            });

            // Dirección
            $("#PuntoDeVenta_CrearTercero_Direccion").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: "stringLength",
                    max: 80,
                    message: "La dirección no puede ser mayor a los 80 caracteres."
                }]
            });
            // Régimen de Ventas
            $('#PuntoDeVenta_CrearTercero_RegimenV').dxLookup({}).dxValidator({
                validationGroup: GrupoValidarTerceroPV,
                validationRules: [{
                    type: "required",
                    message: "Campo Régimen Venta requerido."
                }]
            });

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarTercero();
            }
        },
    });

    // Botón para cerrar modal crear terceros
    $("#PuntoDeVenta_ModalCrearTerceros_BtnCancelar").dxButton({
        text: "Cancelar",
        type: "danger",
        onClick: function (e) {
            // Cerrar modal Cargar documento
            cerrarModal('PuntoDeVenta_ModalCrearTerceros');
            LimpiarCamposTercero();
        },
    });

    $("#BtnTercero_ConsultaDatosDian_PuntoDeVenta").dxButton({
        icon: "search",
        text: "Consulta Dian",
        type: "normal",
        onClick: function (e) {

            const idValidator = $("#PuntoDeVenta_CrearTercero_Identificacion").dxValidator("instance");
            const tipoIdValidator = $("#PuntoDeVenta_CrearTercero_TipoIden").dxValidator("instance");

            const idResult = idValidator.validate();
            const tipoIdResult = tipoIdValidator.validate();

            if (idResult.isValid && tipoIdResult.isValid) {
                SrvTerceros.ObtenerDatosDian(Datos_Tercero_Codigo_PV, Datos_Tercero_TipoIden_PV).then(function (response) {
                    descomponerNombre(response.RazonSocial)
                    $("#PuntoDeVenta_CrearTercero_EmailFE").dxTextBox({ value: response.EmailAdmin });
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

            $("#PuntoDeVenta_CrearTercero_PrimerApellido").dxTextBox({ value: primerApellido });
            $("#PuntoDeVenta_CrearTercero_SegundoApellido").dxTextBox({ value: segundoApellido });
            $("#PuntoDeVenta_CrearTercero_PrimerNombre").dxTextBox({ value: primerNombre });
            $("#PuntoDeVenta_CrearTercero_SegundoNombre").dxTextBox({ value: segundoNombre });
        } else {
            $("#PuntoDeVenta_CrearTercero_PrimerApellido").dxTextBox({ value: razonSocial });
            $("#PuntoDeVenta_CrearTercero_SegundoApellido").dxTextBox({ value: "" });
            $("#PuntoDeVenta_CrearTercero_PrimerNombre").dxTextBox({ value: "" });
            $("#PuntoDeVenta_CrearTercero_SegundoNombre").dxTextBox({ value: "" });
        }
    }

    var LimpiarCamposTercero = function () {
        $("#PuntoDeVenta_CrearTercero_Identificacion").dxTextBox({ value: '' }).dxValidator({ validationRules: [] });
        $("#PuntoDeVenta_CrearTercero_DV").dxTextBox({ value: '' });
        $("#PuntoDeVenta_CrearTercero_Nombre").dxTextBox({ value: '' });
        $("#PuntoDeVenta_CrearTercero_PrimerApellido").dxTextBox({ value: '' }).dxValidator({ validationRules: [] });
        $("#PuntoDeVenta_CrearTercero_SegundoApellido").dxTextBox({ value: '' }).dxValidator({ validationRules: [] });
        $("#PuntoDeVenta_CrearTercero_PrimerNombre").dxTextBox({ value: '' }).dxValidator({ validationRules: [] });
        $("#PuntoDeVenta_CrearTercero_SegundoNombre").dxTextBox({ value: '' }).dxValidator({ validationRules: [] });
        $("#PuntoDeVenta_CrearTercero_NombreComercial").dxTextBox({ value: '' }).dxValidator({ validationRules: [] });
        $("#PuntoDeVenta_CrearTercero_Telefono").dxTextBox({ value: telefono_tercero_defecto }).dxValidator({ validationRules: [] });
        $("#PuntoDeVenta_CrearTercero_Direccion").dxTextBox({ value: direccion_tercero_defecto }).dxValidator({ validationRules: [] });
        $("#PuntoDeVenta_CrearTercero_EmailFE").dxTextBox({ value: emailFE_tercero_defecto }).dxValidator({ validationRules: [] });
        $("#PuntoDeVenta_CrearTercero_TipoPersona").dxLookup({ value: tipoPersona_defecto }).dxValidator({ validationRules: [] });
        $("#PuntoDeVenta_CrearTercero_TipoIden").dxLookup({ value: tipoIdentificacion_defecto }).dxValidator({ validationRules: [] });
        $("#PuntoDeVenta_CrearTercero_RegimenV").dxLookup({ value: regimenVentas_defecto }).dxValidator({ validationRules: [] });
        $("#PuntoDeVenta_CrearTercero_TipoTercero").dxLookup({ value: tipotercero_tercero_defecto }).dxValidator({ validationRules: [] });
        $("#PuntoDeVenta_CrearTercero_Ciudad").dxLookup({ value: ciudad_tercero_defecto }).dxValidator({ validationRules: [] });
        $("#PuntoDeVenta_CrearTercero_Vendedor").dxLookup({ value: vendedor_tercero_defecto }).dxValidator({ validationRules: [] });

        $("#BtnTercero_ConsultaDatosDian_PuntoDeVenta").dxButton({ visible: true, disabled: true })

        $("#PuntoDeVenta_CrearTercero_DatosExtras").dxAccordion("instance").collapseItem(0);
    }

    //** Campo modal supervisor **/
    $("#PuntoDeventa_Supervisor_User").dxTextBox({
        label: "Supervisor",
        tabIndex: 26885501,
        onValueChanged: function (data) {
            Datos_Supervisor_User = data.value;
            // Validar campo
            $("#PuntoDeventa_Supervisor_User").dxValidator({
                validationGroup: GrupoValidarLoginSupervisor,
                validationRules: [{
                    type: "required",
                    message: "Usuario supervisor requerido."
                }]
            });
        }
    }).dxValidator({
        validationGroup: GrupoValidarLoginSupervisor,
        validationRules: [{
            type: "required",
            message: "Usuario supervisor requerido."
        }]
    });

    $("#PuntoDeventa_Supervisor_Pass").dxTextBox({
        label: "Contraseña",
        tabIndex: 26885502,
        mode: 'password',
        onValueChanged: function (data) {
            Datos_Supervisor_Pass = data.value;
            // Validar campo
            $("#PuntoDeventa_Supervisor_Pass").dxValidator({
                validationGroup: GrupoValidarLoginSupervisor,
                validationRules: [{
                    type: "required",
                    message: "Contraseña requerida."
                }]
            });
        }
    }).dxValidator({
        validationGroup: GrupoValidarLoginSupervisor,
        validationRules: [{
            type: "required",
            message: "Contraseña requerida."
        }]
    });

    $("#Btn_Supervisor_Cancelar").dxButton({
        icon: "close",
        text: "Cancelar",
        type: "normal",
        tabIndex: 26885504,
        onClick: function (e) {
            LimpiarCamposSupervisor();
            cerrarModal("modal_supervisor")
        }
    })

    $("#Btn_Supervisor_Aceptar").dxButton({
        icon: "check",
        text: "Ingresar",
        type: "success",
        tabIndex: 26885503,
        validationGroup: GrupoValidarLoginSupervisor,
    })

    var LimpiarCamposSupervisor = function () {
        $("#PuntoDeventa_Supervisor_User").dxTextBox({ value: '' }).dxValidator({ validationRules: [] });
        $("#PuntoDeventa_Supervisor_Pass").dxTextBox({ value: '' }).dxValidator({ validationRules: [] });
        $("#PuntoDeventa_Supervisor_User").dxTextBox("instance").focus();

        Datos_Supervisor_User = '';
        Datos_Supervisor_Pass = '';
    }

    function Concatenar() {
        var nombre_tercero = Datos_Tercero_PApellido_PV + " " + Datos_Tercero_SApellido_PV + " " + Datos_Tercero_PNombre_PV + " " + Datos_Tercero_SNombre_PV;
        $("#PuntoDeVenta_CrearTercero_Nombre").dxTextBox({
            value: nombre_tercero
        });
    }

    function CalcularDV() {
        SrvTerceros.ObtenerDv(Datos_Tercero_Codigo_PV).then(function (response) {
            $("#PuntoDeVenta_CrearTercero_DV").dxTextBox({
                value: response.dv
            });
        });
    }

    function GuardarTercero() {
        // Validar tipo de identificación sea NI si tipo de persona es jurídica
        if (Datos_Tercero_TipoPersona_PV == "2" && Datos_Tercero_TipoIden_PV != "NI") {
            // Mostrar alerta
            LoadSwalBasic('error', 'Notificación', 'Las personas jurídicas no deben de tener como tipo de documento una cédula.', 'btn btn-danger', 'Aceptar');

            return;
        }

        var ObjTercero = ({

            StrIdTercero: Datos_Tercero_Codigo_PV,
            IntDv: Datos_Tercero_Dv_PV,
            StrNombre: Datos_Tercero_Nombre_PV,
            StrApellido1: Datos_Tercero_PApellido_PV,
            StrApellido2: Datos_Tercero_SApellido_PV,
            StrNombre1: Datos_Tercero_PNombre_PV,
            StrNombre2: Datos_Tercero_SNombre_PV,
            StrNombreComercial: Datos_Tercero_NombreCom_PV,
            StrDireccion: Datos_Tercero_Direccion_PV,
            StrTelefono: Datos_Tercero_StrTelefono_PV,
            IntTipoPersona: Datos_Tercero_TipoPersona_PV,
            StrTipoId: Datos_Tercero_TipoIden_PV,
            IntRegimen: Datos_Tercero_RegimenV_PV,
            StrMailFE: Datos_Tercero_EmailFE_PV,
            IntTipoTercero: Datos_Tercero_TipoTercero_PV,
            StrCiudad: Datos_Tercero_Ciudad_PV,
            StrSector: Valores_Defecto.TblSectoresDef,
            StrSucursal: Valores_Defecto.TblSucursalesDef,
            StrBarrio: Valores_Defecto.TblBarriosDef,
            StrVendedor: Datos_Tercero_Vendedor_PV,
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

        SrvTerceros.Guardar(ObjTercero).then(function (data) {
            cerrarModal('PuntoDeVenta_ModalCrearTerceros');
            $('#PuntoDeVenta_Tercero').dxLookup({ value: Datos_Tercero_Codigo_PV });
        });
    }

    //Grid Pagos del documento
    function limpiarFila_PuntoDeVentaCapturaPago(Guardando, tecla) {
        if (Guardando == undefined || Guardando == null) {
            Guardando = false;
        }

        const grid = $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance");
        const rows = grid.getVisibleRows();

        // Si no hay registros visibles en la grid
        if (rows.length === 0 && Guardando === false) {
            $('#txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1').val(Valores_Defecto.TblFormasDePAgoDef);
            $("#txtPuntoDeVentaPagoPos_Detalle_Banco_cursor_1").val(bancoForPagoDef)
            $("#txtPuntoDeVentaPagoPos_Detalle_DocRef_cursor_1").val("0")

            $("#txtPuntoDeVentaPagoPos_Detalle_Valor_cursor_1").focus();
        } else {
            $('#txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1').val('');
            $("#txtPuntoDeVentaPagoPos_Detalle_Banco_cursor_1").val("");
            $("#txtPuntoDeVentaPagoPos_Detalle_DocRef_cursor_1").val("");

            if (tecla) {
                $("#PuntoDeVenta_ModalPagoDocumento_BtnAceptar").focus();
            } else {
                $("#txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1").focus();
            }
        }

        $("#txtPuntoDeVentaPagoPos_Detalle_Obser_cursor_1").val("");
        $("#txtPuntoDeVentaPagoPos_Detalle_Valor_cursor_1").val(FormatoHgi.monto(0, ptro_gen_valor_decimales));
        $("#txtPuntoDeVentaPagoPos_Detalle_Boton_1").hide();
        $("#txtPuntoDeVentaPagoPos_Detalle_BotonCancelar_1").hide();

        detalle_pago = detalle_pagoPos_en_blanco.pago;
    }

    //Cargar Grid Captura Pagos
    function ConsultarGridCapturaPagosPOS() {
        $("#PuntoDeVenta_GridCapturaPagos").dxDataGrid({
            dataSource: {
                store: detalle_pagoPos_en_blanco.pago,
                reshapeOnPush: true
            },
            height: 'auto',
            focusedRowEnabled: false,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            onContentReady: function (e) {
                $('#txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1').focus();

                $('#PuntoDeVenta_GridCapturaPagos tr td').keydown(function (data) {
                    if (data.key === "Escape" || data.key == 'F1') {
                        data.preventDefault();
                        limpiarFila_PuntoDeVentaCapturaPago();
                    }
                });
            },
            allowColumnResizing: false,
            columns: [
                //Consecutivo
                {
                    caption: "ID",
                    width: "30px",
                    visible: true,
                    allowFiltering: false,
                    allowSorting: false,
                    alignment: 'center',
                    allowEditing: false,
                    cssClass: "centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        $('<div style="padding-top: 9px;">')
                            .append($('<label class="ng-pristine ng-untouched ng-valid ng-empty">0</label>'))
                            .appendTo(container);
                    }
                },
                //Id de Seguridad
                {
                    caption: "",
                    dataField: "IdSeguridad",
                    visible: false,
                    allowColumnResizing: false,
                },
                //Forma de Pago 
                {
                    caption: "Forma de Pago",
                    dataField: "IntForPago",
                    allowFiltering: false,
                    allowSorting: false,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Documento_Banco_Pago_Indice_PuntoVenta++;

                        $('<div style="border: none;" id="txtPuntoDeVentaPagoPos_Detalle_FPago_1"></div>').dxTextBox({
                            value: options.data.IntForPago,
                            name: "txtPuntoDeVentaPagoPos_Detalle_FPago_1",
                            inputAttr: {
                                id: "txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1",
                            },
                            tabIndex: Documento_Banco_Pago_Indice_PuntoVenta,
                            accessKey: "codigo_FormaPago",
                            onValueChanged: function (data) {
                                //detalle_pago = options.data;
                                ValidarFormaPago_PuntoDeVenta();
                                PuntoDeVenta_pago_pendiente_Por_Actualizar();
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    data.event.preventDefault();
                                    ValidarFormaPago_PuntoDeVenta();
                                }

                                if (data.event.key == "F4") {
                                    data.event.preventDefault();
                                    PuntoDeVenta_AbrirModalDocumentoFormaPagos(options.row.rowIndex + 1, "");
                                    $rootScope.ConsultarFormaPagos_PuntoDeVenta();

                                }
                            },
                            buttons: [{
                                name: "BtnDetalle_PuntoDeVentaPagoPos_FPago_1",
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        PuntoDeVenta_AbrirModalDocumentoFormaPagos(options.row.rowIndex + 1, "Boton");
                                        $rootScope.ConsultarFormaPagos_PuntoDeVenta();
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
                    allowFiltering: false,
                    allowSorting: false,
                    visible: configuracion_transaccion_puntoventa.banco_en_pos,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        if (configuracion_transaccion_puntoventa.banco_en_pos) {
                            Documento_Banco_Pago_Indice_PuntoVenta++;
                        }

                        $('<div style="border: none;" id="txtPuntoDeVentaPagoPos_Detalle_Banco_1"></div>').dxTextBox({
                            value: options.data.StrBanco,
                            name: "txtPuntoDeVentaPagoPos_Detalle_Banco_1",
                            inputAttr: {
                                id: "txtPuntoDeVentaPagoPos_Detalle_Banco_cursor_1",
                            },
                            tabIndex: Documento_Banco_Pago_Indice_PuntoVenta,
                            accessKey: "codigo_Banco",
                            onValueChanged: function (data) {
                                //detalle_pago = options.data;
                                ValidarBanco_PuntoDeVenta();
                                PuntoDeVenta_pago_pendiente_Por_Actualizar();
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    ValidarBanco_PuntoDeVenta();
                                }

                                if (data.event.key == "F4") {
                                    data.event.preventDefault();
                                    PuntoDeVenta_AbrirModalDocumentoBancos(options.row.rowIndex + 1, "");
                                    $rootScope.ConsultarBancos_PuntoDeVenta();
                                }
                            },
                            buttons: [{
                                name: "BtnDetalle_PuntoDeVentaPagoPos_Banco_1",
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        PuntoDeVenta_AbrirModalDocumentoBancos(options.row.rowIndex + 1, "Boton");
                                        $rootScope.ConsultarBancos_PuntoDeVenta();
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
                    allowFiltering: false,
                    allowSorting: false,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Documento_Banco_Pago_Indice_PuntoVenta++;
                        $('<div style="border: none;" id="txtPuntoDeVentaPagoPos_Detalle_DocRef_1"></div>').dxTextBox({
                            value: options.data.StrDocref,
                            name: "txtPuntoDeVentaPagoPos_Detalle_DocRef_1",
                            inputAttr: {
                                id: "txtPuntoDeVentaPagoPos_Detalle_DocRef_cursor_1",
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Banco_Pago_Indice_PuntoVenta,
                            accessKey: "codigo_DocRef",
                            onValueChanged: function (data) {
                                //detalle_pago = options.data;
                                detalle_pago.StrDocref = data.value;
                                PuntoDeVenta_pago_pendiente_Por_Actualizar();
                            },
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoBancoPagos_1",
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Documento referencia no puede tener más de 50 caracteres."
                                }]
                        }).appendTo(container);
                    }
                },
                //Observaciones
                {
                    caption: "Observaciones",
                    dataField: "StrObservaciones",
                    allowFiltering: false,
                    allowSorting: false,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Documento_Banco_Pago_Indice_PuntoVenta++;

                        $('<div style="border: none;" id="txtPuntoDeVentaPagoPos_Detalle_Obser_1"></div>').dxTextBox({
                            value: options.data.StrObservaciones,
                            name: "txtPuntoDeVentaPagoPos_Detalle_Obser_1",
                            inputAttr: {
                                id: "txtPuntoDeVentaPagoPos_Detalle_Obser_cursor_1",
                                style: "width: 100%;",
                            },

                            tabIndex: Documento_Banco_Pago_Indice_PuntoVenta,
                            onValueChanged: function (data) {
                                //detalle_pago = options.data;
                                detalle_pago.StrObservaciones = data.value;
                                PuntoDeVenta_pago_pendiente_Por_Actualizar();
                            },
                        }).appendTo(container);
                    }
                },
                //Valor
                {
                    caption: "Valor",
                    dataField: "IntValor",
                    allowFiltering: false,
                    allowSorting: false,
                    cssClass: "remover_padding centrarTextoVerticalmente",
                    cellTemplate: function (container, options) {
                        Documento_Banco_Pago_Indice_PuntoVenta++;
                        $('<div style="border: none;" id="txtPuntoDeVentaPagoPos_Detalle_Valor_1"></div>').dxNumberBox({
                            value: options.data.IntValor,
                            name: "txtPuntoDeVentaPagoPos_Detalle_Valor_1",
                            inputAttr: {
                                id: "txtPuntoDeVentaPagoPos_Detalle_Valor_cursor_1",
                                style: "width: 100%; text-align:right;",
                            },
                            tabIndex: Documento_Banco_Pago_Indice_PuntoVenta,
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_valor_decimales
                            },
                            onValueChanged: function (data) {
                                //detalle_pago = options.data;
                                detalle_pago.IntValor = data.value;
                                PuntoDeVenta_pago_pendiente_Por_Actualizar();
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "Enter") {
                                    setTimeout(function () {
                                        $("#txtPuntoDeVentaPagoPos_Detalle_Boton_1").trigger("dxclick");
                                        $("#txtPuntoDeVentaPagoPos_Detalle_Boton_1").hide();
                                    }, 100);
                                }

                                if (data.event.key == "F8") {
                                    setTimeout(function () {
                                        var cambio = $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox("instance").option().value;
                                        if (cambio < 0) {
                                            $("#txtPuntoDeVentaPagoPos_Detalle_Valor_cursor_1").val(FormatoHgi.monto((cambio * -1), ptro_gen_valor_decimales));
                                            setTimeout(function () {

                                                const $btnFin = $("#txtPuntoDeVentaPagoPos_Detalle_Boton_1");
                                                $btnFin.data("fromF8", true);
                                                $btnFin.triggerHandler("dxclick");
                                                $btnFin.hide();

                                            }, 100);
                                        } else {
                                            //Se comenta esta linea para que cuando el pago este completo no haga nada el F8
                                            //$("#txtPuntoDeVentaPagoPos_Detalle_Valor_cursor_1").val(FormatoHgi.monto(0, ptro_gen_valor_decimales));
                                            setTimeout(function () {

                                                const $btnFin = $("#txtPuntoDeVentaPagoPos_Detalle_Boton_1");
                                                $btnFin.data("fromF8", true);
                                                $btnFin.triggerHandler("dxclick");
                                                $btnFin.hide();

                                            }, 100);
                                        }
                                    }, 100);

                                }
                            }
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoBancoPagos_1",
                            validationRules: [{
                                type: "numeric",
                                message: "El campo debe ser numerico"
                            }]
                        }).appendTo(container);
                    },


                },
                //Botón Guardar
                {
                    width: '35px',
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        $("<div id='txtPuntoDeVentaPagoPos_Detalle_Boton_1" + "' style='display:none;'></div>").dxButton({
                            icon: "check",
                            type: "success",
                            tabIndex: Documento_Banco_Pago_Indice_PuntoVenta + 1,
                            name: "txtPuntoDeVentaPagoPos_Detalle_Boton_1",
                            id: "txtPuntoDeVentaPagoPos_Detalle_Boton_1",
                            validationGroup: "ValidarGestionDocumentoBancoPagos_1",
                            inputAttr: {
                                id: "txtPuntoDeVentaPagoPos_Detalle_Boton_1",
                                style: "width: 100%; text-align:center;",
                            },
                            accessKey: "No",
                            onClick: function (e) {
                                var result = e.validationGroup.validate();

                                const $btnFin = $("#txtPuntoDeVentaPagoPos_Detalle_Boton_1");
                                const fromF8 = $btnFin.data("fromF8") === true;
                                $btnFin.removeData("fromF8");

                                if (result.isValid) {

                                    if ($("#txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1").val() == "" || $("#txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1").val() == undefined) {
                                        DevExpress.ui.notify("Debe indicar la Forma de Pago", 'error', 6000);
                                        $("#txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1").focus();
                                    } else {
                                        var valor = parseFloat($('#txtPuntoDeVentaPagoPos_Detalle_Valor_cursor_1').val().replace(/\./g, '').replace(',', '.'))
                                        var forma_pago = $('#txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1').val()
                                        ValidarValorCredito(valor, forma_pago).then(function (r) {
                                            if (r) {
                                                ActualizarDocumentoBancoPago_PuntoDeVenta(detalle_pago, fromF8);
                                            } else {
                                                DevExpress.ui.notify("El valor supera el cupo disponible", 'error', 6000);
                                                $("#txtPuntoDeVentaPagoPos_Detalle_Valor_cursor_1").val(FormatoHgi.monto(0, ptro_gen_valor_decimales));

                                                $("#txtPuntoDeVentaPagoPos_Detalle_Valor_cursor_1").focus();
                                            }
                                        }).catch(() => {
                                            DevExpress.ui.notify('Error al validar el cupo.', 'error', 6000);
                                        });
                                    }

                                } else {
                                    DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
                                }
                            },
                            onContentReady: function (e) {
                                setTimeout(function () {
                                    $("#txtPuntoDeVentaPagoPos_Detalle_Boton_1").hide();
                                }, 100);

                            }
                        }).appendTo(container);
                    }
                },
                //Botón Cancelar
                {
                    caption: "",
                    width: "35px",
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        $("<div id='txtPuntoDeVentaPagoPos_Detalle_BotonCancelar_1" + "' style='display:none;'></div>").dxButton({
                            icon: "close",
                            type: "default",
                            tabIndex: -1,
                            name: "txtPuntoDeVentaPagoPos_Detalle_BotonCancelar_1",
                            id: "txtPuntoDeVentaPagoPos_Detalle_BotonCancelar_1",
                            inputAttr: {
                                id: "txtPuntoDeVentaPagoPos_Detalle_BotonCancelar_1",
                                style: "width: 100%; text-align:center;",
                            },
                            accessKey: "No",
                            onClick: function (e) {
                                const grid = $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance");
                                grid.refresh();
                                limpiarFila_PuntoDeVentaCapturaPago();
                            },
                            onContentReady: function (e) {
                                setTimeout(function () {
                                    $("#txtPuntoDeVentaPagoPos_Detalle_BotonCancelar_1").hide();
                                }, 200);

                            }
                        }).appendTo(container);
                    }
                },
            ],
        });
    }

    function ValidarValorCredito(valor, forma_pago) {
        var existe = false;
        var Grupo = 0;

        Lista_FormasPago.forEach(function (d) {
            if (d.Codigo == forma_pago) {
                existe = true;
                Grupo = d.Grupo;
            }
        });

        if (existe == true && Grupo == 5) {
            if (TerceroNoBloqueaCupo) {
                $('#PuntoDeVenta_Cartera').dxCheckBox({ value: 1 });
                return Promise.resolve(true);
            } else {
                if (valor > valor_cupo_dispo) {
                    return Promise.resolve(false);
                } else {
                    $('#PuntoDeVenta_Cartera').dxCheckBox({ value: 1 });
                    return Promise.resolve(true);
                }
            }
        } else if (existe == true && Grupo == 10) {
            imagen_de_carga = false;
            return SrvFormasPago.ConsultarPorCodigoActivasTercero(forma_pago, txt_hgi_PuntoDeVenta_Tercero_RefCia).then(function (resp) {
                valor_cupo_dispo = resp.cupo_dispo;
                TerceroNoBloqueaCupo = resp.NoBloqueaxCupo;
                imagen_de_carga = true;

                if (TerceroNoBloqueaCupo) {
                    return true;
                } else {
                    if (valor > valor_cupo_dispo) {
                        return false;
                    } else {
                        return true;
                    }
                }
            }).catch(function (resp) {
                DevExpress.ui.notify("Forma de pago no existe o no se encuentra disponible.", 'error', 9000);

                $('#txtPuntoDeVentaPagoPos_Detalle_FPago_1').dxTextBox({ value: null });
                $('#txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1').val("");

                setTimeout(function () {
                    $('#txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1').focus()
                }, 200);

                return false;
            });
        } else {
            return Promise.resolve(true);
        }
    }

    // Consulta y muestra grid con lista de pagos por documento
    function ConsultarPagosDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento, tecla) {
        if (tecla == undefined || tecla == null) {
            tecla = false;
        }

        $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Documentos/ConsultarPorDocumentoPagoPosNew?codigo_transaccion=' + txt_hgi_PuntoDeVenta_Transaccion + '&codigo_documento=' + txt_hgi_PuntoDeVenta_Documento + '&valida_permiso=false', onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.data.sort = '[{"selector":' + "'IdRegistro'" + ', "desc":false}]'
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                },
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            }),
            height: 'auto',
            rowAlternationEnabled: true,
            showColumnHeaders: false,
            headerFilter: {
                visible: false
            },
            filterRow: {
                visible: false
            },
            searchPanel: {
                visible: false
            },
            loadPanel: {
                enabled: false
            },
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: false,
            noDataText: "Sin productos para mostrar",
            paging: {
                pageSize: 1000
            },
            allowColumnResizing: false,
            keyExpr: 'IdSeguridad',
            key: ["IdSeguridad"],
            height: "auto",
            onContentReady: function (e) {
                limpiarFila_PuntoDeVentaCapturaPago(false, tecla);
                var data = e.component.getDataSource().items();
                if (data.length === 0) {
                    $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").hide();
                } else {
                    $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").show();

                    setTimeout(function () {
                        var grid = e.component
                        grid.getScrollable().scrollToElement(grid.getRowElement(data.length - 1));
                    }, 100);
                }
            },
            columns: [
                // ID de seguridad
                {
                    caption: "ID de seguridad",
                    dataField: "IdSeguridad",
                    visible: false,
                    allowEditing: false,
                    allowFiltering: false,
                    allowSorting: false,
                },
                // Consecutivo
                {
                    caption: 'ID',
                    width: 30,
                    visible: true,
                    allowEditing: false,
                    allowFiltering: false,
                    allowSorting: false,
                    alignment: 'center',
                    disabled: true,
                    cellTemplate: function (container, options) {
                        consecutivoPagoPos = (options.row.rowIndex + 1);
                        $('<div style="text-align: center;">').append($('<span>' + consecutivoPagoPos + '</span>')).appendTo(container);
                    },
                },
                // Forma de pago
                {
                    dataField: 'IntForPago',
                    caption: 'Forma de pago',
                    allowEditing: lectura,
                    setCellValue(rowData, value, currentRowData) {
                        rowData.IntForPago = value;
                        rowData.StrBanco = $rootScope.BuscarBancoDefecto(value);
                        if (currentRowData.StrDocref == null || currentRowData.StrDocref == '') {
                            rowData.StrDocref = 0;
                        }
                    },
                    disabled: false,
                    lookup: {
                        dataSource: Lista_FormasPago,
                        valueExpr: 'Codigo',
                        displayExpr: 'Descripcion',
                    },
                },
                // Banco
                {
                    dataField: 'StrBanco',
                    caption: 'Banco',
                    allowEditing: lectura,
                    disabled: false,
                    visible: configuracion_transaccion_puntoventa.banco_en_pos,
                    lookup: {
                        dataSource: Lista_Bancos,
                        valueExpr: 'Codigo',
                        displayExpr: 'Descripcion',
                    },
                },
                // Documento de referencia
                {
                    dataField: 'StrDocref',
                    caption: 'Documento de referencia',
                    dataType: 'number',
                    allowEditing: lectura,
                },
                // Observaciones
                {
                    dataField: 'StrObservaciones',
                    caption: 'Observaciones',
                    dataType: 'string',
                    allowEditing: lectura,
                },
                // Valor
                {
                    caption: 'Valor',
                    dataField: 'IntValor',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales,
                    },
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales,
                        }
                    },
                },
                {
                    width: 35,
                    caption: "",
                    allowEditing: false,
                    allowSelection: false,
                    showInColumnChooser: false,
                    allowExporting: false,
                    cellTemplate: function (container, options) {

                        $("<div style='text-align: center;'>")
                            .append(
                                $("<a style='scale: 1.2; display: inline-block; text-decoration: none;' class='dx-link dx-link-edit dx-icon-edit'></a>").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {
                                        EditarPago_PuntoDeVenta(options.data)
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append($(""))
                            .appendTo(container);

                    }
                },
                {
                    width: 35,
                    caption: "",
                    allowEditing: false,
                    allowSelection: false,
                    showInColumnChooser: false,
                    allowExporting: false,
                    cellTemplate: function (container, options) {
                        var grid = $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance");
                        var rowKey = options.key;
                        $("<div style='text-align: center;'>")
                            .append(
                                $("<a style='scale: 1.2; display: inline-block; text-decoration: none;' class='dx-link dx-link-delete dx-icon-trash'></a>").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        SrvDocumentos.EliminarPagoPosPOS(rowKey).then(function (data) {
                                            grid.refresh();
                                            ConsultarDocumentosPagoPos(data);
                                        });

                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append($(""))
                            .appendTo(container);

                    }
                },
            ]
        }).dxDataGrid('instance');
    }

    function EditarPago_PuntoDeVenta(datos) {
        detalle_pago = datos;

        //$('#txtPuntoDeVentaPagoPos_Detalle_FPago_1').dxTextBox({ value: datos.IntForPago });
        //$('#txtPuntoDeVentaPagoPos_Detalle_Banco_1').dxTextBox({ value: datos.StrBanco });
        $('#txtPuntoDeVentaPagoPos_Detalle_DocRef_1').dxTextBox({ value: datos.StrDocref });
        $('#txtPuntoDeVentaPagoPos_Detalle_Obser_1').dxTextBox({ value: datos.StrObservaciones });
        $('#txtPuntoDeVentaPagoPos_Detalle_Valor_1').dxNumberBox({ value: datos.IntValor });

        $('#txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1').val(datos.IntForPago);
        $("#txtPuntoDeVentaPagoPos_Detalle_Banco_cursor_1").val(datos.StrBanco);
        $("#txtPuntoDeVentaPagoPos_Detalle_DocRef_cursor_1").val(datos.StrDocref);
        $("#txtPuntoDeVentaPagoPos_Detalle_Obser_cursor_1").val(datos.StrObservaciones);
        $("#txtPuntoDeVentaPagoPos_Detalle_Valor_cursor_1").val(FormatoHgi.monto(datos.IntValor, ptro_gen_valor_decimales));

        $("#txtPuntoDeVentaPagoPos_Detalle_Boton_1").show();
        $("#txtPuntoDeVentaPagoPos_Detalle_BotonCancelar_1").show();

        $("#txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1").focus();
    }

    $rootScope.BuscarBancoDefecto = function (codigo) {
        var existe = false;
        var Banco = '0';
        Lista_FormasPago.forEach(function (d) {
            if (d.Codigo == codigo) {
                existe = true;
                Banco = d.Banco;
            }
        });
        if (existe == true) {
            return Banco;
        } else {
            return 0;
        }
    }

    // Función para mostrar y cargar datos al grid de pagos
    function ConsultarDocumentosPagoPos(data) {

        valor_cambio = $('#PuntoDeVenta_Total').dxNumberBox("instance").option().value * -1;

        if (data == undefined || data == "") {
            DocumentosPagosPos_Storage = detalle_pagoPos_en_blanco.pago;
        } else {
            data.habilitar_documento = true;
            DocumentosPagosPos_Storage = data.pago;
            if (!(data.Cambio == 0 && data.Pagado == 0)) {
                valor_cambio = data.Cambio;
            }
        }

        // Recibido
        $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox({
            readOnly: true,
            //text: "Recibido",
            value: data.Pagado,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "text-align: right; font-weight: bold; color: #5cb85c; font-size: 1.2rem;",
            },
            buttons: [{
                name: "loader",
                location: "after",
                options: {
                    stylingMode: "text",
                    template: () =>
                        $("<div>").dxLoadIndicator({
                            width: 22,
                            height: 22
                        }),
                    visible: false
                }
            }]
        });

        valor_recibido = $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox("instance").option().value;

        // Cambio
        $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox({
            readOnly: true,
            //text: "Cambio",
            value: valor_cambio,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "text-align: right; font-weight: bold; color: #d9534f; font-size: 1.2rem;",
            },
            buttons: [{
                name: "loader",
                location: "after",
                options: {
                    stylingMode: "text",
                    template: () =>
                        $("<div>").dxLoadIndicator({
                            width: 22,
                            height: 22
                        }),
                    visible: false
                }
            }]
        });

        // Total
        $("#PuntoDeVenta_ModalPagoDocumento_PagoTotal").dxNumberBox({
            readOnly: true,
            //text: "Total Documento",
            value: $('#PuntoDeVenta_Total').dxNumberBox("instance").option().value,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "text-align: right; font-weight: bold; font-size: 1.3em;",
            },
        });

        $("#PuntoDeVenta_ModalPagoDocumento_BtnAceptar").dxButton({ disabled: false })

        function PagoIncompleto(aceptar) {
            if (aceptar) {
                const grid = $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance");
                const rows = grid.getVisibleRows();

                // Si no hay registros visibles en la grid
                if (rows.length === 0) {
                    setTimeout(() => {
                        $("#txtPuntoDeVentaPagoPos_Detalle_Valor_cursor_1").focus();
                    }, 500);

                } else {
                    setTimeout(() => {
                        $("#txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1").focus();
                    }, 500);
                }
            } else {
                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').focus(); }, 100);
            }
        }

        function AceptarPago(impresiones) {
            valor_cambio = $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox("instance").option().value;
            // Validar si la factura fue pagada totalmente
            if (valor_cambio < 0) {
                if (configuracion_transaccion_puntoventa.transaccion_maneja_puntos != 0) {
                    ConsultarPuntosPuntoVenta()
                }
                LoadSwalConfirm3('warning', 'Notificación', 'El documento no ha sido cancelado en su totalidad', 'btn btn-warning', 'Aceptar', PagoIncompleto, true);
            } else {
                var ObjActualizarCaja = ({
                    StrIdCaja: Datos_PuntoDeVenta_StrIdCaja,
                    IntVentas: $("#PuntoDeVenta_ModalPagoDocumento_PagoTotal").dxNumberBox("instance").option().value,
                    IntDocumento: txt_hgi_PuntoDeVenta_Documento,
                    IntTransaccion: txt_hgi_PuntoDeVenta_Transaccion,
                    IntPago: $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox("instance").option().value,
                    IntCambio: $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox("instance").option().value,
                });

                SrvMovimientosCaja.EditarVenta(false, ObjActualizarCaja).then(function (data) {

                    $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").cancelEditData();
                    // Cerrar ventana de Pagos
                    cerrarModalPagos();

                    saldo_caja = data.Datos.IntSaldo;

                    if (configuracion_transaccion_puntoventa.tipo_documento != 0) {
                        if (data.documento.Enviado == true) {
                            // Obtener ruta archivo PDF
                            let rutaArchivoPDF = data.documento.StrRutaPDF;

                            DevExpress.ui.notify("El documento se sincronizó correctamente a la DIAN", 'success', 3000);
                            //PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento);

                            if (configuracion_transaccion_puntoventa.crea_encabezado_doc) {
                                $scope.PuntoDeVenta_ObtenerConfiguracionTransaccion(txt_hgi_PuntoDeVenta_Transaccion);
                                PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento, false, true);
                            } else {
                                $scope.PuntoDeVenta_ObtenerConfiguracionTransaccion(txt_hgi_PuntoDeVenta_Transaccion);
                            }

                            if (rutaArchivoPDF != "") {

                                // Abrir archivo PDF en una nueva pestaña
                                if (configuracion_transaccion_puntoventa.IntOpcionImpresion == 0) {
                                    window.open(rutaArchivoPDF, '_blank');

                                    return;
                                }

                                // Abrir archivo PDF en un modal dentro de la misma pestaña
                                if (configuracion_transaccion_puntoventa.IntOpcionImpresion == 1) {
                                    // Agregar enlace archivo pdf
                                    $("body").append("<a href='" + rutaArchivoPDF + "' class='pdfFactura'></a>");

                                    // Preparar modal
                                    $('.pdfFactura').modaal({
                                        type: 'iframe',
                                    });

                                    // Abrir modal con PDF en la misma pestaña
                                    $('.pdfFactura').click();

                                    // Eliminar enlace vista PDF factura
                                    $("a.pdfFactura").remove();

                                    // Al cerrar modal, borrar enlace PDF y enfocar campo según configuración
                                    $("button#modaal-close").click(function (e) {
                                        // Borrar enlace PDF factura
                                        $("a.pdfFactura").remove();

                                        // Enfocar campo según configuraciones
                                        if (configuracion_transaccion_puntoventa.crea_encabezado_doc == 1) {
                                            // Enfocar fila vacía de la grid de productos
                                            focusProducto();
                                        } else {
                                            // Enfocar documento
                                            PuntoDeVenta_Documento.focus();
                                        }

                                    });

                                    return;
                                }

                            }
                        } else {
                            DevExpress.ui.notify(data.documento.Strmensaje, 'error', 6000);

                            if (configuracion_transaccion_puntoventa.crea_encabezado_doc) {
                                $scope.PuntoDeVenta_ObtenerConfiguracionTransaccion(txt_hgi_PuntoDeVenta_Transaccion);
                                PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento, false, true);
                            } else {
                                $scope.PuntoDeVenta_ObtenerConfiguracionTransaccion(txt_hgi_PuntoDeVenta_Transaccion);
                            }

                        }
                    } else {
                        if (configuracion_transaccion_puntoventa.crea_encabezado_doc) {
                            $scope.PuntoDeVenta_ObtenerConfiguracionTransaccion(txt_hgi_PuntoDeVenta_Transaccion);
                            PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento, false, true);
                        } else {
                            $scope.PuntoDeVenta_ObtenerConfiguracionTransaccion(txt_hgi_PuntoDeVenta_Transaccion);
                        }

                        $.ajax({
                            url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
                            headers:
                            {
                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                            },
                            success: function (datos) {

                                OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
                                    auth: JSON.stringify(datos),
                                    id_seguridad: data.documento.IdSeguridad,
                                    tipo_documento: configuracion_transaccion_puntoventa.tipo_transaccion,
                                    codigo_transaccion: txt_hgi_PuntoDeVenta_Transaccion,
                                    numero_documento: data.documento.IntDocumento
                                });


                            }
                        });
                    }
                });
            }
        }

        // Descarga archivo PDF
        function descargarPDF(url) {
            // Obtener nombre archivo desde URL
            var filename = url.substring(url.lastIndexOf('/') + 1);

            fetch(url).then(function (t) {
                return t.blob().then((b) => {

                    // Crear enlace PDF
                    var a = document.createElement("a");
                    a.href = URL.createObjectURL(b);
                    //a.setAttribute("download", filename);
                    a.download = "happgi-recibo-caja-" + filename || "happgi-recibo-caja.pdf";
                    a.click();

                    // Eliminar enlace pdf
                    document.body.removeChild(a);
                });
            });
        }

        function NoEnvia(IntDocumento) {
            txt_hgi_PuntoDeVenta_Documento = IntDocumento;
            PuntoDeVenta_ConsultarDocumento(IntDocumento, true);
        }

        //Botón Redimir
        $("#PuntoDeVenta_ModalPagoDocumento_BtnRedimir").dxButton({
            icon: "redo",
            text: "Redimir Puntos",
            type: "default",
            visible: (configuracion_transaccion_puntoventa.transaccion_maneja_puntos != 0) ? true : false,
            onClick: function (e) {
                cerrarModalPagos();
                PuntoDeVenta_ConsultarDispoRedimir();
            },
        });

        //Botón Anticipos
        $("#PuntoDeVenta_ModalPagoDocumento_BtnAnticipos").dxButton({
            icon: "money",
            text: "Anticipos",
            type: "normal",
            onClick: function (e) {
                cerrarModalPagos();
                PuntoDeVenta_ConsultarAnticipos();
            },
        });

        //Botón Aceptar
        $("#PuntoDeVenta_ModalPagoDocumento_BtnAceptar").dxButton({
            tabIndex: 26070701,
            icon: "check",
            text: "Finalizar",
            type: "success",
            onClick: function (e) {
                AceptarPago(1);
            }
        });

        //Botón Cancelar
        $("#PuntoDeVenta_ModalPagoDocumento_BtnCancelar").dxButton({
            tabIndex: 26070702,
            icon: "close",
            text: "Cancelar",
            type: "danger",
            onClick: function (e) {

                if (configuracion_transaccion_puntoventa.transaccion_maneja_puntos != 0) {
                    ConsultarPuntosPuntoVenta()
                }

                valor_cambio = $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox("instance").option().value;
                // Validar si la factura fue pagada totalmente
                if (valor_cambio < 0) {
                    LoadSwalConfirm3('warning', 'Notificación', 'El documento no ha sido cancelado en su totalidad', 'btn btn-warning', 'Aceptar', PagoIncompleto, false);
                    $("#PuntoDeVenta_BtnDian").dxDropDownButton({ disabled: true });
                    // Cerrar ventana de Pagos
                    cerrarModalPagos();
                    return;
                }

                $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").cancelEditData();
                // Cerrar ventana de Pagos
                cerrarModalPagos();


            },
        });
    }
    //****

    function cerrarModalPagos() {
        cerrarModal('PuntoDeVenta_ModalPagoDocumento');

        try {
            $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox({ value: 0 });
            $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox({ value: 0 });
            $("#PuntoDeVenta_ModalPagoDocumento_PagoTotal").dxNumberBox({ value: 0 });
            $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid({ dataSource: [] })
        } catch (e) {

        }
    }

    function ConsultarPuntosPuntoVenta() {
        SrvDocumentos.ObtenerPuntosDocPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento).then(function (resp) {
            $("#PuntoDeVenta_Puntos").dxNumberBox({ value: resp })
        })
    }

    function PuntoDeVenta_ConsultarDispoRedimir() {
        abrirModalNew("PuntoDeVenta_modal_redimir_puntos");

        //Puntos Disponibles a redimir
        $("#interno_redimir_disponible_puntoventa").dxNumberBox(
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

        SrvTerceros.ObtenerDatosPuntos(txt_hgi_PuntoDeVenta_Tercero, true, false).then(function (response) {
            $("#interno_redimir_disponible_puntoventa").dxNumberBox({ value: response });
        });


        //Puntos a redimir
        $("#interno_redimir_puntos_puntoventa").dxNumberBox(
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
                    txt_hgi_PuntoDeVenta_Puntos_Redimir = e.value;
                }
            });

        //Botón Aceptar Redimir
        $("#Btn_Redimir_Aceptar_puntoventa").dxButton({
            icon: "check",
            text: "Aceptar",
            type: "success",
            onClick: function (e) {
                var data = {
                    IntTransaccion: txt_hgi_PuntoDeVenta_Transaccion,
                    IntDocumento: txt_hgi_PuntoDeVenta_Documento,
                    IntPuntos: txt_hgi_PuntoDeVenta_Puntos_Redimir
                }
                SrvDocumentos.InsertarPagoPuntosPOS(data).then(function (data) {
                    ConsultarGridCapturaPagosPOS();
                    ConsultarPagosDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento);
                    ConsultarDocumentosPagoPos(data);
                    cerrarModal('PuntoDeVenta_modal_redimir_puntos');
                    abrirModalNew("PuntoDeVenta_ModalPagoDocumento");

                }).catch(function (error) {
                    cerrarModal('PuntoDeVenta_modal_redimir_puntos');
                    abrirModalNew("PuntoDeVenta_ModalPagoDocumento");
                })
            },
        });

        //Botón Cancelar Redimir
        $("#Btn_Redimir_Cancelar_puntoventa").dxButton({
            icon: "close",
            text: "Cancelar",
            type: "danger",
            onClick: function (e) {
                cerrarModal('PuntoDeVenta_modal_redimir_puntos');
                abrirModalNew("PuntoDeVenta_ModalPagoDocumento");
            },
        });
    }

    //Grid Anticipos
    var lista_anticipo_descarga = [];

    function PuntoDeVenta_ConsultarAnticipos() {
        abrirModalNew("PuntoDeVenta_modal_anticipos");
        var anticiposSeleccionados = new Set();
        SrvDocumentos.ObtenerAnticiposPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Tercero).then(function (datos) {
            $('#PuntoDeVenta_GridAnticipos').dxDataGrid({
                dataSource: new DevExpress.data.DataSource({
                    store: new DevExpress.data.ArrayStore({
                        data: datos,
                        key: 'Guid'
                    })
                }),
                keyExpr: 'Guid',
                showBorders: true,
                showRowLines: true,
                focusedRowEnabled: false,
                rowAlternationEnabled: true,
                paging: {
                    pageSize: 1000,
                },
                pager: {
                    visible: false,
                },
                filterRow: {
                    visible: false,
                },
                editing: {
                    mode: 'cell',
                    allowUpdating: true,
                    allowAdding: false,
                    allowDeleting: false
                },
                onEditorPreparing: function (e) {
                    if (e.parentType === "dataRow" && e.dataField === "Aplicar") {

                        const guid = e.row.data.Guid;

                        const estaSeleccionada = anticiposSeleccionados.has(guid);

                        if (!estaSeleccionada) {
                            DevExpress.ui.notify("Para modificar el valor debes marcar el anticipo en la columna «Seleccionar».", "warning", 3000);

                            e.editorOptions.readOnly = true;
                        }
                    }
                },
                columns: [
                    {
                        caption: "Seleccionar",
                        width: 'auto',
                        alignment: 'center',
                        cellTemplate: function (container, options) {
                            const gridInstance = $("#PuntoDeVenta_GridAnticipos").dxDataGrid("instance");
                            const guid = options.data.Guid;
                            const estaSeleccionado = anticiposSeleccionados.has(guid);

                            $('<div id="chkAnticipo_' + options.rowIndex + '"></div>').dxCheckBox({
                                name: "chkAnticipo_" + options.rowIndex,
                                value: estaSeleccionado,
                                onValueChanged: function (e) {
                                    if (e.value) {
                                        anticiposSeleccionados.add(guid);
                                        options.data.Aplicar = options.data.Valor * -1;
                                        gridInstance.cellValue(options.rowIndex, "Aplicar", options.data.Valor * -1);
                                    } else {
                                        anticiposSeleccionados.delete(guid);
                                        options.data.Aplicar = 0;
                                        gridInstance.cellValue(options.rowIndex, "Aplicar", 0);
                                    }
                                    validarSeleccion_Anticipo();
                                }
                            }).appendTo(container);
                        }
                    },
                    {
                        dataField: 'Tr',
                        caption: 'Transacción',
                        allowEditing: false
                    },
                    {
                        dataField: 'Des',
                        caption: 'Descripcion',
                        allowEditing: false
                    },
                    {
                        dataField: 'Doc',
                        caption: 'Documento',
                        allowEditing: false
                    },
                    {
                        dataField: 'Valor',
                        caption: 'Valor',
                        format: 'currency',
                        allowEditing: false,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales,
                        },
                        editorOptions: {
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_valor_decimales,
                            }
                        },
                    },
                    {
                        dataField: 'Aplicar',
                        caption: 'Aplicar',
                        format: 'currency',
                        allowEditing: true,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales,
                        },
                        editorOptions: {
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_valor_decimales,
                            }
                        },
                        validationRules: [
                            {
                                type: 'custom',
                                reevaluate: true,
                                validationCallback: function (e) {
                                    const aplicar = e.value || 0;
                                    const valor = e.data.Valor || 0;
                                    const max = valor * -1;

                                    if (aplicar < 0) {
                                        return false;
                                    }

                                    if (aplicar > max) {
                                        return false;
                                    }

                                    return true;
                                },
                                message: 'La aplicación del anticipo no puede ser menor a cero o mayor al valor.'
                            }
                        ]
                    }],
                summary: {
                    recalculateWhileEditing: true,
                    totalItems: [
                        {
                            column: 'Valor',
                            summaryType: 'sum',
                            displayFormat: "{0}",
                            customizeText: function (data) {
                                return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
                            }
                        },
                        {
                            name: 'customAplicar',
                            showInColumn: 'Aplicar',
                            summaryType: 'custom',
                            displayFormat: "{0}",
                            customizeText: function (data) {
                                return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
                            }
                        }
                    ],
                    calculateCustomSummary(options) {
                        if (options.name === 'customAplicar') {
                            if (options.summaryProcess === 'start') {
                                options.totalValue = 0;
                            }
                            if (options.summaryProcess === 'calculate') {
                                if (anticiposSeleccionados.has(options.value.Guid)) {
                                    options.totalValue += options.value.Aplicar || 0;
                                }
                            }
                        }
                    },
                },

            });

            //Botón Aceptar Anticipo
            $("#PuntoDeVenta_BtnAceptar_Anticipo").dxButton({
                icon: "check",
                text: "Aceptar",
                type: "success",
                onClick: function (e) {
                    var gridInstance = $('#PuntoDeVenta_GridAnticipos').dxDataGrid('instance');
                    const datosSeleccionados = lista_anticipo_descarga;

                    var data_pago = [];

                    for (var a = 0; a < datosSeleccionados.length; a++) {
                        if (datosSeleccionados[a].Aplicar > 0) {
                            var pago = {
                                IntTransaccion: txt_hgi_PuntoDeVenta_Transaccion,
                                IntDocumento: txt_hgi_PuntoDeVenta_Documento,
                                StrDocref: datosSeleccionados[a].Doc,
                                StrTransref: datosSeleccionados[a].Tr,
                                IntValor: datosSeleccionados[a].Aplicar,
                            }
                            data_pago.push(pago);
                        }
                    }

                    if (data_pago.length > 0) {
                        SrvDocumentos.InsertarAnticiposPOS(data_pago).then(function (data) {
                            lista_anticipo_descarga = [];
                            ConsultarGridCapturaPagosPOS();
                            ConsultarPagosDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento);
                            ConsultarDocumentosPagoPos(data);
                            cerrarModal('PuntoDeVenta_modal_anticipos');
                            abrirModalNew("PuntoDeVenta_ModalPagoDocumento");

                        }).catch(function (error) {
                            lista_anticipo_descarga = [];
                            cerrarModal('PuntoDeVenta_modal_anticipos');
                            abrirModalNew("PuntoDeVenta_ModalPagoDocumento");
                        })
                    } else {
                        lista_anticipo_descarga = [];
                        cerrarModal('PuntoDeVenta_modal_anticipos');
                        abrirModalNew("PuntoDeVenta_ModalPagoDocumento");
                    }
                },
            });

            //Botón Cancelar Anticipo
            $("#PuntoDeVenta_BtnCancelar_Anticipo").dxButton({
                icon: "close",
                text: "Cancelar",
                type: "danger",
                onClick: function (e) {
                    lista_anticipo_descarga = [];
                    cerrarModal('PuntoDeVenta_modal_anticipos');
                    abrirModalNew("PuntoDeVenta_ModalPagoDocumento");
                },
            });
        });
    }

    function validarSeleccion_Anticipo() {
        var gridInstance = $("#PuntoDeVenta_GridAnticipos").dxDataGrid("instance");
        var data = gridInstance.getDataSource().items();
        lista_anticipo_descarga = [];

        for (var i = 0; i < data.length; i++) {

            var valor = $("#chkAnticipo_" + i).dxCheckBox("instance").option().value;

            if (valor) {
                lista_anticipo_descarga.push(data[i]);
            }
        }
    }

    function PuntoDeVenta_pago_pendiente_Por_Actualizar() {
        $("#txtPuntoDeVentaPagoPos_Detalle_Boton_1").show();
        $("#txtPuntoDeVentaPagoPos_Detalle_Boton_1").dxButton({ accessKey: "si" });
    }

    function ActualizarDocumentoBancoPago_PuntoDeVenta(detalle_pago, tecla) {
        var grid = $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance");
        var rowCount = grid.totalCount();

        detalle_pago = {
            "IdSeguridad": detalle_pago.IdSeguridad,
            "IntTransaccion": txt_hgi_PuntoDeVenta_Transaccion,
            "IntDocumento": txt_hgi_PuntoDeVenta_Documento,
            "IdRegistro": rowCount + 1,
            "IntForPago": $("#txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1").val(),
            "StrDocRef": (detalle_pago.StrDocref == undefined || detalle_pago.StrDocref == "") ? "0" : detalle_pago.StrDocref,
            "StrBanco": $("#txtPuntoDeVentaPagoPos_Detalle_Banco_cursor_1").val(),
            "IntValor": parseFloat($('#txtPuntoDeVentaPagoPos_Detalle_Valor_cursor_1').val().replace(/\./g, '').replace(',', '.')),
            "StrObservaciones": ($("#txtPuntoDeVentaPagoPos_Detalle_Obser_cursor_1").val() == undefined || $("#txtPuntoDeVentaPagoPos_Detalle_Obser_cursor_1").val() == "") ? "" : $("#txtPuntoDeVentaPagoPos_Detalle_Obser_cursor_1").val(),
            "StrTransref": "0",
        }

        $rootScope.GuardarPagoPuntoDeVentaCtrl(detalle_pago, tecla);
    }

    $rootScope.GuardarPagoPuntoDeVentaCtrl = function (detalle, tecla) {
        $("#txtPuntoDeVentaPagoPos_Detalle_Boton_1").hide();
        limpiarFila_PuntoDeVentaCapturaPago(true, tecla);
        imagen_de_carga = false;
        MuestraIndicadorEnRecibido();

        if (detalle.IdSeguridad == undefined || detalle.IdSeguridad == "") {
            SrvDocumentos.GuardarPagoPOS(detalle).then(function (data) {
                imagen_de_carga = true;
                ConsultarDocumentosPagoPos(data);
                ConsultarPagosDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento, tecla);
                if (tecla) {
                    $("#PuntoDeVenta_ModalPagoDocumento_BtnAceptar").focus();
                }
            }).catch(function () {
                OcultaIndicadorEnRecibido()
            });
        } else {
            SrvDocumentos.EditarPagoPOS(detalle).then(function (data) {
                imagen_de_carga = true;
                ConsultarDocumentosPagoPos(data);
                ConsultarPagosDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento, tecla);
            }).catch(function () {
                OcultaIndicadorEnRecibido()
            });
        }
    }

    //** MODAL MOVIMIENTOS (RECAUDOS/EGRESOS) **//
    $('#popup_movimientos_puntoVenta').dxScrollView({
        width: '100%',
        height: '100%',
        showScrollbar: 'onScroll',
        direction: 'vertical',
    });

    const popup_movimientos = $('#popup_movimientos_puntoVenta').dxPopup({
        width: 830,
        height: 450,
        container: '.content-wrapper',
        showTitle: true,
        title: 'Movimientos Financieros',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: false,
        toolbarItems: [
            {
                widget: "dxButton",
                toolbar: "top",
                location: "after",
                options: {
                    icon: "money",
                    elementAttr: { class: "btniconpagos" },
                    hint: "Movimientos Pagos",
                    onClick: function () {
                        popup_movimientos.hide();
                        popup_pagos_completo.show();
                        $rootScope.LimpiarDocumentoPago();
                        $("#BtnGrabarDocumentosPago").dxButton({ disabled: false });
                    }
                }
            }
        ]
    }).dxPopup('instance');
    //** FINALIZA MODAL MOVIMIENTOS **//

    //** MODAL MOVIMIENTOS PAGOS **//
    var pagosScope = $scope.$new(true);

    const popup_pagos_completo = $('#popup_pagos_completo').dxPopup({
        width: 950,
        height: '80vh',
        maxHeight: '90vh',
        position: { of: window, my: 'center', at: 'center', collision: 'fit' },
        resizeEnabled: true,
        container: '.content-wrapper',
        showTitle: true,
        title: 'Pagos',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: false,
        deferRendering: false,
        toolbarItems: [
            {
                widget: "dxButton",
                toolbar: "top",
                location: "after",
                options: {
                    icon: "undo",
                    elementAttr: { class: "btniconpagos" },
                    hint: "Regresar",
                    onClick: function () {
                        popup_pagos_completo.hide();
                        popup_movimientos.show();
                        limpiarmodalMovimientos();
                    }
                }
            },
            {
                widget: "dxButton",
                toolbar: "top",
                location: "after",
                options: {
                    icon: "close",
                    elementAttr: { class: "btniconpagos" },
                    hint: "Cerrar",
                    onClick: function () {
                        popup_pagos_completo.hide();
                    }
                }
            }
        ],
        contentTemplate: function (contentElement) {

            const sv = $(contentElement).dxScrollView({
                direction: 'vertical',
                showScrollbar: 'onScroll',
                bounceEnabled: false,
                useNative: false,
                height: '100%'
            }).dxScrollView('instance');

            const tpl = angular.element(
                "<div style='min-height:100%; padding:10px'>" +
                "<div " +
                "ng-include=\"'/Views/Pages/Administrativo/Movimientos/DocumentosPago.html'\"></div>" +
                "</div>"
            );

            angular.element(sv.content()).append(tpl);
            $compile(tpl)(pagosScope);
        },

        onHidden: function () {
            pagosScope.$destroy();
            pagosScope = $scope.$new(true);
        }
    }).dxPopup('instance');
    //** FINALIZA MODAL MOVIMIENTOS **//

    //** MODAL CONSULTA PRODUCTOS **//
    var consultaprodScope = $scope.$new(true);
    consultaprodScope.esDesdeModal = true;

    const popup_consulta_prod = $('#popup_consulta_prod').dxPopup({
        width: '70%',
        height: 560,
        position: { of: window, my: 'center', at: 'center', collision: 'fit' },
        resizeEnabled: true,
        container: '.content-wrapper',
        showTitle: true,
        title: 'Consulta Productos',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: true,
        deferRendering: false,
        contentTemplate: function (contentElement) {

            const sv = $(contentElement).dxScrollView({
                direction: 'vertical',
                showScrollbar: 'onScroll',
                bounceEnabled: false,
                useNative: false,
                height: '100%'
            }).dxScrollView('instance');

            const tpl = angular.element(
                "<div style='min-height:100%; padding:10px'>" +
                "<div " +
                "ng-include=\"'/Views/Pages/Pos/Movimiento/Movimientos/ConsultaProductos.html'\"></div>" +
                "</div>"
            );

            angular.element(sv.content()).append(tpl);
            $compile(tpl)(pagosScope);
        },
        onHidden: function () {
            pagosScope.$destroy();
            pagosScope = $scope.$new(true);
        },
        onShown: function (e) {
            $rootScope.LimpiarConsultaProducto();

            $(document).on('keydown.popup_consulta_prod', (ev) => {
                if (ev.key === 'Escape' && popup_consulta_prod.option('visible')) {
                    popup_consulta_prod.hide();

                    if (txt_hgi_PuntoDeVenta_Transaccion == null || txt_hgi_PuntoDeVenta_Transaccion == '') {
                        PuntoDeVenta_Transaccion.focus();
                    } else if (txt_hgi_PuntoDeVenta_Documento == null || txt_hgi_PuntoDeVenta_Documento == '') {
                        PuntoDeVenta_Documento.focus();
                    } else {
                        limpiarFila_PuntoDeVentaCaptura();
                    }
                }
            });
        }
    }).dxPopup('instance');
    //** FINALIZA MODAL CONSULTA PRODUCTOS **//

    //** MODAL MIS TEMPORALES **//
    const popup_misTemporales_puntoVenta = $('#popup_misTemporales_puntoVenta').dxPopup({
        width: 800,
        height: 260,
        container: '.content-wrapper',
        showTitle: true,
        title: 'Mis Temporales',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: true,
        onHidden(e) {
            if ($("#popup_cerrarcaja_puntoVenta").is(":visible")) {
                console.log("si hace foco")
                $("#BtnConfirmarCerrarCajaMov_puntoVenta").focus()
            } else {
                PuntoDeVenta_Documento.focus();
            }
        },
        onShown(e) {
            elimino_temporal = false
            $("#PuntoDeVenta_MisTemporales").dxDataGrid({
                height: 183,
                dataSource: DevExpress.data.AspNet.createStore({
                    key: 'IdSeguridad',
                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/GestionTemporales/ConsultarNew',
                    loadParams: { select: "[ 'IdSeguridad', 'IntTransaccion', 'IntDocumento', 'StrTercero', 'DatFecha', 'IntValor', 'StrUsuarioGra', 'IntCaja']" },
                    onBeforeSend: function (method, ajaxOptions) {

                        var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

                        const filtros = [
                            ["IntDocumento", "<", 0],
                            "and",
                            ["StrUsuarioGra", "=", Datos_PuntoDeVenta_StrIdUsuario],
                            "and",
                            ["IntAno", "=", datos_usuario[0].IntAnoAd],
                            "and",
                            ["IntPeriodo", "=", datos_usuario[0].IntPeriodoAd],
                            "and",
                            ["IntCaja", "=", Datos_PuntoDeVenta_StrIdCaja]
                        ];


                        if (ajaxOptions.data.filter != '' && ajaxOptions.data.filter != undefined) {
                            filtros.push("and");
                            filtros.push(JSON.parse(ajaxOptions.data.filter));
                            ajaxOptions.data.filter = JSON.stringify(filtros);
                        } else {
                            ajaxOptions.data.filter = JSON.stringify(filtros);
                        }

                        if (ajaxOptions.data.sort == '[{"selector":"IdSeguridad","desc":false}]') {
                            ajaxOptions.data.sort = "[{ 'selector': 'DatFecha', 'desc': true }]";
                        };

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
                    pageSize: 50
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
                columns: [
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
                        caption: "Acciones",
                        width: "60px",
                        alignment: "center",
                        cellTemplate: function (container, options) {
                            $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                                .append(
                                    $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Consultar' class='dx-link dx-link-search dx-icon-search'></a>&nbsp;&nbsp; ").dxButton({
                                        onClick: function () {
                                            txt_hgi_PuntoDeVenta_Transaccion = options.data.IntTransaccion;
                                            txt_hgi_PuntoDeVenta_Documento = options.data.IntDocumento;

                                            popup_misTemporales_puntoVenta.hide();
                                            popup_cerrarcaja.hide();

                                            ConsultarDocumento_MisTemporales(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento)

                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                                )
                                .append(
                                    $("<a style='scale: 1.2; text-decoration: none; display:inline-block' title='Eliminar' class='dx-link dx-link-trash dx-icon-trash'></a>&nbsp;&nbsp; ").dxButton({
                                        onClick: function () {
                                            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el documento temporal?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDocumentoTemporal, options.data.IdSeguridad);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                                ).append($(""))
                                .appendTo(container);
                        }
                    },

                ],
            });

        }
    }).dxPopup('instance');
    //** FINALIZA MODAL MIS TEMPORALES **/

    //** MODAL ESTADO CAJA **//
    $('#popup_estadocaja_puntoVenta').dxScrollView({
        width: '100%',
        height: '100%',
        showScrollbar: 'onScroll',
        direction: 'vertical',
    });

    const popup_estadocaja = $('#popup_estadocaja_puntoVenta').dxPopup({
        width: 800,
        height: 395,
        container: '.content-wrapper',
        showTitle: true,
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: true,
        toolbarItems: [
            {
                location: "before",
                template: function () {

                    const now = new Date();

                    const year = now.getFullYear();
                    const month = String(now.getMonth() + 1).padStart(2, '0');
                    const day = String(now.getDate()).padStart(2, '0');

                    return $(`<div class="row">
                                <div class="col-4">
                                    <span class="EstadoMovimientosCaja_Caja_puntoVenta"><b>Caja:</b> ${Datos_PuntoDeVenta_StrIdCaja}  - ${Datos_PuntoDeVenta_StrDescripcionCaja}</span>
                                </div>

                                <div class="col-4 text-center">
                                    <span class="EstadoMovimientosCaja_Usuario_puntoVenta"><b>Usuario:</b> ${Datos_PuntoDeVenta_StrIdUsuario}</span>
                                </div>

                                <div class="col-4 d-flex justify-content-end">
                                    <span class="EstadoMovimientosCaja_Fecha_puntoVenta"><b>Fecha:</b> ${year}-${month}-${day}</span>
                                </div>
                            </div>`);
                }
            }
        ],
        onShown: function () {
            if ($rootScope.Edicion > 1) {
                $('.cuadro_estado_caja.no_happgi').css('display', 'block')
            } else {
                $('.cuadro_estado_caja.no_happgi').css('display', 'none')
            }
        }
    }).dxPopup('instance');
    //** FINALIZA MODAL ESTADO CAJA **//

    //** MODAL CERRAR CAJA **//
    $('#popup_cerrarcaja_puntoVenta').dxScrollView({
        width: '100%',
        height: '100%',
        showScrollbar: 'onScroll',
        direction: 'vertical',
    });

    const popup_cerrarcaja = $('#popup_cerrarcaja_puntoVenta').dxPopup({
        width: 950,
        height: 380,
        container: '.content-wrapper',
        showTitle: true,
        title: 'Cierre caja',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: false,
        onShown: function () {
            $('#cerrarcaja-info__desplegable-movimientos-cuerpo').removeClass('show');
            $('#cerrarcaja-info__desplegable-movimientos .cerrarcaja-info__encabezado').attr('aria-expanded', 'false');
            $('#cerrarcaja-info__desplegable-formas-pago-cuerpo').removeClass('show');
            $('#cerrarcaja-info__desplegable-formas-pago .cerrarcaja-info__encabezado').attr('aria-expanded', 'false');
            $('#cerrarcaja-info__desplegable-pagos-cuerpo').removeClass('show');
            $('#cerrarcaja-info__desplegable-pagos .cerrarcaja-info__encabezado').attr('aria-expanded', 'false');

        },
        toolbarItems: [
            {
                location: "after",
                template: function () {

                    const now = new Date();

                    const year = now.getFullYear();
                    const month = String(now.getMonth() + 1).padStart(2, '0');
                    const day = String(now.getDate()).padStart(2, '0');

                    return $(`<div class="row" style="width: 450px;" >
                                <div class="col-6">
                                    <span class="EstadoMovimientosCaja_Caja_puntoVenta"><b>Caja:</b> ${Datos_PuntoDeVenta_StrIdCaja}  - ${Datos_PuntoDeVenta_StrDescripcionCaja}</span>
                                </div>

                                <div class="col-6 d-flex justify-content-end">
                                    <span class="EstadoMovimientosCaja_Fecha_puntoVenta"><b>Fecha:</b> ${year}-${month}-${day}</span>
                                </div>
                            </div>`);
                }

                //Esto era el boton de estado de caja
                //widget: "dxButton",
                //toolbar: "top",
                //location: "after",
                //visible: false,
                //options: {
                //	icon: "fas fa-file-invoice-dollar",
                //	elementAttr: { class: "btniconpagos" },
                //	hint: "Detalle Caja",
                //	onClick: function () {
                //		popup_estadocaja.show();
                //		// Mostrar Estado caja
                //		$(".estado_caja_container_puntoVenta").show();
                //		Maestro_MovimientosCaja_ObtenerEstadoCaja(Datos_PuntoDeVenta_StrIdCaja);
                //	}
                //}
            }
        ]
    }).dxPopup('instance');
    //** FINALIZA MODAL CERRAR CAJA **//

    //** MODAL RETIRO PARCIAL CAJA **//
    $('#popup_retirocaja_puntoVenta').dxScrollView({
        width: '100%',
        height: '100%',
        showScrollbar: 'onScroll',
        direction: 'vertical',
    });

    const popup_retirocaja = $('#popup_retirocaja_puntoVenta').dxPopup({
        width: 700,
        height: 335,
        container: '.content-wrapper',
        showTitle: true,
        title: 'Retiro Parcial',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: false,
        toolbarItems: [
            {
                //widget: "dxButton",
                //toolbar: "top",
                //location: "after",
                //visible: false,
                //options: {
                //	icon: "fas fa-file-invoice-dollar",
                //	elementAttr: { class: "btniconpagos" },
                //	hint: "Estado Caja",
                //	onClick: function () {
                //		popup_estadocaja.show();
                //		// Mostrar Estado caja
                //		$(".estado_caja_container_puntoVenta").show();
                //		Maestro_MovimientosCaja_ObtenerEstadoCaja(Datos_PuntoDeVenta_StrIdCaja);
                //	}
                //}
            }
        ]
    }).dxPopup('instance');
    //** FINALIZA MODAL RETIRO PARCIAL CAJA **//


    //** GRID DETALLE CIERRE **//
    var actualizarValoresCerrar = function () {
        var total = saldo_caja;
        var retiro = retiro_caja;
        var grid = $("#gridDetalleCierre_puntoVenta").dxDataGrid("instance");
        var rows = grid.getVisibleRows();
        var valores_validos = retiro_caja;
        var total_valido = saldo_caja;

        rows.forEach(function (valor, indice, array) {
            total -= (valor.data.IntCant * valor.data.IntValorUni);
            retiro += (valor.data.IntCant * valor.data.IntValorUni);
        });
        if (total < 0) {
            rows.forEach(function (valor, indice, array) {
                if (valor.data.IntCant * valor.data.IntValorUni <= $(".EstadoMovimientosCaja_Base_puntoVenta").dxNumberBox("instance").option().value && valor.data.IntCant * valor.data.IntValorUni <= total_valido) {
                    //if (total_valido > 0) {
                    total_valido -= (valor.data.IntCant * valor.data.IntValorUni);
                    valores_validos += (valor.data.IntCant * valor.data.IntValorUni);
                    //}
                }
            });

            $(".EstadoMovimientosCaja_Retiros_puntoVenta").dxNumberBox({
                readOnly: true,
                value: valores_validos,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "padding: 0; text-align:right; font-size: 16px;",
                },
            });

            $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox({
                readOnly: true,
                value: total_valido,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "padding: 0; font-size: 1.15rem; font-weight: 700; text-align: right;",
                },
            });
        } else {
            $(".EstadoMovimientosCaja_Retiros_puntoVenta").dxNumberBox({
                readOnly: true,
                value: retiro,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "padding: 0; text-align:right; font-size: 16px;",
                },
            });

            $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox({
                readOnly: true,
                value: total,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "padding: 0; font-size: 1.15rem; font-weight: 700; text-align: right;",
                },
            });

        };
    }

    function ConsultarDetalleCierre(estado_caja, tipo_mov) {

        var bool_estado_caja;

        if (estado_caja == 1) {
            bool_estado_caja = true;
        } else {
            bool_estado_caja = false;
        }

        $(".AbrirCaja_DocRef_puntoVenta").dxTextBox({ value: '' });
        $(".AbrirCaja_Observaciones_puntoVenta").dxTextArea({ value: '' });
        AlmacenDetalleCierre.clear();

        $("#gridDetalleCierre_puntoVenta").dxDataGrid({
            dataSource: {
                store: AlmacenDetalleCierre,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            sorting: {
                mode: 'multiple',
            },
            keyboardNavigation: {
                enterKeyAction: 'startEdit',
                enterKeyDirection: 'row',
                editOnKeyPress: true,
            },
            toolbar: {
                items: [
                ]
            },
            highlightChanges: false,
            editing: {
                mode: "batch",
                highlightChanges: false,
                startEditAction: 'click',
                allowUpdating: true,
                allowAdding: true,
                //allowDeleting: true,
                useIcons: true,
                newRowPosition: 'last',
                highlightChanges: false,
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
            focusedRowEnabled: false,
            key: ["IdSeguridad"],
            filterRow: {
                visible: true,
                //applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            onCellClick: function (e) {
                actualizarValoresCerrar();
            },
            onFocusedCellChanged: function (e) {
                actualizarValoresCerrar();
            },
            onFocusedCellChanging: function (e) {
                var total = saldo_caja;
                var retiro = retiro_caja;
                var rowIndex = e.newRowIndex;
                var grid = $("#gridDetalleCierre_puntoVenta").dxDataGrid("instance");
                var datosRow = grid.getVisibleRows()[rowIndex];

                if (e.newColumnIndex == 3 && e.prevColumnIndex == 3) {
                    if (e.event.key === "Enter") {

                        var columnaFormaPago = grid.columnOption("IntFormaPago");
                        var celdaFormaPago = datosRow.data[columnaFormaPago.dataField];
                        var tieneFormaPago = celdaFormaPago !== null && celdaFormaPago !== "" && celdaFormaPago !== undefined

                        var columnaCantidad = grid.columnOption("IntCant");
                        var celdaCantidad = datosRow.data[columnaCantidad.dataField];
                        var tieneCantidad = celdaCantidad !== null && celdaCantidad !== "" && celdaCantidad !== undefined;

                        var columnaValorUni = grid.columnOption("IntValorUni");
                        var celdaValorUni = datosRow.data[columnaValorUni.dataField];
                        var tieneValorUni = celdaValorUni !== null && celdaValorUni !== "" && celdaValorUni !== undefined;

                        e.rows.forEach(function (valor, indice, array) {
                            total -= (valor.data.IntCant * valor.data.IntValorUni);
                            retiro += (valor.data.IntCant * valor.data.IntValorUni);
                        });
                        if (total < 0) {
                            LoadSwalBasic('error', 'Notificación', 'La suma de las salidas sobrepasa el total', 'btn btn-danger', 'Aceptar');
                        } else {
                            $(".EstadoMovimientosCaja_Retiros_puntoVenta").dxNumberBox({
                                readOnly: true,
                                value: retiro,
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_valor_decimales
                                },
                                inputAttr: {
                                    style: "padding: 0; text-align:right; font-size: 16px;",
                                },
                            });

                            $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox({
                                readOnly: true,
                                value: total,
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_valor_decimales
                                },
                                inputAttr: {
                                    style: "padding: 0; font-size: 1.15rem; font-weight: 700; text-align: right;",
                                },
                            });


                            if (tieneFormaPago && tieneCantidad && tieneValorUni) {
                                $("#gridDetalleCierre_puntoVenta").dxDataGrid("instance").addRow();
                            }
                        }
                    }
                }
            },
            onInitNewRow: function (e) {
                e.data = {
                    IntCant: 0,
                    IntValorUni: 0
                }
            },
            onSaving: function (e) {

                var lista_rows = e.changes;
                var lista_registro = [];
                valor_cierre = 0;

                lista_rows.forEach(function (e) {
                    valor_cierre += e.data.IntCant * e.data.IntValorUni;
                    if (e.data.IntFormaPago != null || e.data.IntDenominacion != null || e.data.IntCant != 0 || e.data.IntValorUni != 0) {
                        lista_registro.push(e.data);
                    }
                })

                var ObjMovimientoCaja = ({
                    StrIdCaja: Datos_PuntoDeVenta_StrIdCaja,
                    DatFechaC: new Date().toDateString(),
                    StrIdUsuarioC: Datos_PuntoDeVenta_StrIdUsuario,
                    IntBase: $(".EstadoMovimientosCaja_Base_puntoVenta").dxNumberBox("instance").option().value,
                    IntVentas: $(".EstadoMovimientosCaja_Ventas_puntoVenta").dxNumberBox("instance").option().value,
                    IntRecaudos: $(".EstadoMovimientosCaja_Recaudos_puntoVenta").dxNumberBox("instance").option().value,
                    IntRetiros: $(".EstadoMovimientosCaja_Retiros_puntoVenta").dxNumberBox("instance").option().value,
                    IntSaldo: $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox("instance").option().value,
                    IntEstado: estado_caja
                });

                var ObjEstadoCaja = ({
                    IntEstado: bool_estado_caja,
                    StrIdCaja: Datos_PuntoDeVenta_StrIdCaja,
                    DatFechaC: new Date().toDateString(),
                    StrIdUsuarioC: Datos_PuntoDeVenta_StrIdUsuario,
                    IntBase: $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox("instance").option().value,
                    IntVentas: 0,
                    IntRecaudos: $(".EstadoMovimientosCaja_Recaudos_puntoVenta").dxNumberBox("instance").option().value,
                    IntRetiros: 0,
                    IntSaldo: $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox("instance").option().value,
                });

                SrvMovimientosCaja.Editar(false, ObjMovimientoCaja).then(function (data) {

                    var ObjDetalleMovCaja = ({
                        IntIdRegCaja: data.Datos.IntIdRegistroCaja,
                        StrIdUsuario: Datos_PuntoDeVenta_StrIdUsuario,
                        DatFecha: new Date().toDateString(),
                        IntDocumento: Datos_PuntoDeVenta_Detalle_DocRef,
                        IntTipo: tipo_mov,
                        IntValor: valor_cierre,
                        StrObs: Datos_PuntoDeVenta_Detalle_Observaciones,
                        IntTurno: 0,
                    });

                    SrvCajas.EditarEstadoC(false, ObjEstadoCaja).then(function (data) {

                        SrvDetalleMovCaja.Guardar(ObjDetalleMovCaja).then(function (data) {
                            var i = 0;

                            var todoVacio = lista_rows.every(function (row) {
                                return row.data.IntCant == 0 && row.data.IntValorUni == 0 && row.data.IntFormaPago == null && row.data.IntDenominacion == null;
                            });

                            if (todoVacio) {
                                //Cierro la vista modal
                                popup_cerrarcaja.hide();
                                limpiarmodalcierre();
                                LoadSwalConfirm4('success', 'Notificación', 'Caja cerrada exitosamente', 'btn btn-success', 'Aceptar', $rootScope.alertaNoDetalle);
                            } else {
                                lista_rows.forEach(function (e) {

                                    if (e.data.IntFormaPago != null || e.data.IntDenominacion != null || e.data.IntCant != 0 || e.data.IntValorUni != 0) {

                                        if (e.data.IntFormaPago == null) {
                                            e.data.IntFormaPago = 0
                                        }

                                        if (e.data.IntDenominacion == null) {
                                            e.data.IntDenominacion = ''
                                        }

                                        if (e.data.IntCant == null) {
                                            e.data.IntCant = 0
                                        }

                                        if (e.data.IntValorUni == null) {
                                            e.data.IntValorUni = 0
                                        }

                                        var ObjDetalleMovCaja1 = ({
                                            IdDetReg: data.Datos.IdDetReg,
                                            IntFormaPago: e.data.IntFormaPago,
                                            IntDenominacion: e.data.IntDenominacion,
                                            IntCant: e.data.IntCant,
                                            IntValorUni: e.data.IntValorUni,
                                            IntValor: e.data.IntCant * e.data.IntValorUni,
                                            IntTurno: 0,
                                        });

                                        SrvDetalleMovCaja1.Guardar(ObjDetalleMovCaja1).then(function (data) {
                                            i++;
                                            if (i == lista_registro.length) {
                                                //Cierro la vista modal
                                                popup_cerrarcaja.hide();
                                                limpiarmodalcierre();
                                                LoadSwalConfirm5('success', 'Notificación', 'Caja cerrada exitosamente', 'btn btn-success', 'Aceptar', imprimirMovimiento, "2640213", data.Datos.IdDetReg);
                                            }
                                        });
                                    }

                                });
                            }
                        });

                    });
                });
            },
            columns: [
                {
                    caption: 'Forma de Pago',
                    dataField: 'IntFormaPago',
                    lookup: {
                        dataSource: Lista_FormasPago_Efectivo,
                        valueExpr: 'Codigo',
                        displayExpr: 'Descripcion',
                    },
                },
                {
                    caption: 'Denominación',
                    dataField: 'IntDenominacion',
                    setCellValue(rowData, value, currentRowData) {
                        rowData.IntDenominacion = value;
                        rowData.IntValorUni = BuscarValorDenominacion(value);
                        if (currentRowData.IntFormaPago == null || currentRowData.IntFormaPago == '' || currentRowData.IntFormaPago == undefined) {
                            rowData.IntFormaPago = '0';
                        }
                    },
                    lookup: {
                        dataSource: listaDenominaciones,
                        valueExpr: 'StrIdDenominacion',
                        displayExpr: 'StrDescripcion',
                    },
                },
                {
                    caption: 'Cantidad',
                    dataField: 'IntCant',
                    dataType: 'number',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_cantidad_decimales,
                    },
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_cantidad_decimales,
                        },
                    },
                    setCellValue(rowData, value, currentRowData) {
                        rowData.IntCant = value;
                        if (currentRowData.IntFormaPago == null || currentRowData.IntFormaPago == '' || currentRowData.IntFormaPago == undefined) {
                            rowData.IntFormaPago = '0';
                        }
                    },
                },
                {
                    caption: 'Valor Unitario',
                    dataField: 'IntValorUni',
                    dataType: 'number',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales,
                    },
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales,
                        }
                    },
                    setCellValue(rowData, value, currentRowData) {
                        rowData.IntValorUni = value;
                        if (currentRowData.IntFormaPago == null || currentRowData.IntFormaPago == '' || currentRowData.IntFormaPago == undefined) {
                            rowData.IntFormaPago = '0';
                        }
                    },
                },
                {
                    caption: 'Total',
                    dataField: 'IntValor',
                    dataType: 'number',
                    calculateCellValue: function (rowData) {
                        if (rowData.IntCant != null && rowData.IntValorUni != null) {
                            return rowData.IntCant * rowData.IntValorUni
                        }
                    },
                    allowEditing: false,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales,
                    },
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales,
                        },
                    },
                },
                {
                    caption: "Gestión",
                    allowEditing: false,
                    allowSelection: false,
                    showInColumnChooser: false,
                    allowExporting: false,
                    width: 40,
                    cellTemplate: function (container, options) {
                        $("<div style='text-align: center;'>")
                            .append(
                                $("<a style='display: inline-block; text-decoration: none;' class='dx-link dx-link-delete dx-icon-trash'></a>").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        //Eliminar
                                        var grid = $("#gridDetalleCierre_puntoVenta").dxDataGrid("instance");
                                        var rowIndex = options.rowIndex;
                                        var rowKey = options.key;

                                        if (rowIndex !== undefined && rowKey !== undefined) {
                                            try {
                                                grid.deleteRow(rowIndex);
                                                actualizarValoresCerrar();
                                            } catch (e) {
                                            }
                                        }

                                        if (grid.getVisibleRows().length == 0) {
                                            grid.addRow();
                                        }
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append($(""))
                            .appendTo(container);
                    }
                },
            ]
        });

        setTimeout(function () {
            $("#gridDetalleCierre_puntoVenta").dxDataGrid("instance").addRow();
        }, 700);
    }
    //** FINALIZA GRID DETALLE CIERRE **//


    //** GRID DETALLE RETIRO **//
    var actualizarValoresRetiro = function () {
        var total = saldo_caja;
        var retiro = retiro_caja;
        var grid = $("#gridDetalleRetiroParcial_puntoVenta").dxDataGrid("instance");
        var rows = grid.getVisibleRows();
        var valores_validos = retiro_caja;
        var total_valido = saldo_caja;

        rows.forEach(function (valor, indice, array) {
            total -= (valor.data.IntCant * valor.data.IntValorUni);
            retiro += (valor.data.IntCant * valor.data.IntValorUni);
        });

        if (total < 0) {
            $("#BtnConfirmarRetiroCajaMov_puntoVenta").dxButton({ disabled: true });
            //LoadSwalBasic('error', 'Notificación', 'La suma de las salidas sobrepasa el total', 'btn btn-danger', 'Aceptar');
        } else {
            $("#BtnConfirmarRetiroCajaMov_puntoVenta").dxButton({ disabled: false });

            $(".EstadoMovimientosCaja_Retiros_puntoVenta").dxNumberBox({
                readOnly: true,
                value: retiro,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "padding: 0; text-align:right; font-size: 16px;",
                },
            });

            $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox({
                readOnly: true,
                value: total,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "padding: 0; font-size: 1.15rem; font-weight: 700; text-align: right;",
                },
            });

        }
    }

    function ConsultarDetalleRetiro(estado_caja, tipo_mov) {

        var bool_estado_caja;

        if (estado_caja == 1) {
            bool_estado_caja = true;
        } else {
            bool_estado_caja = false;
        }

        $(".AbrirCaja_DocRef_puntoVenta").dxTextBox({ value: '' });
        $(".AbrirCaja_Observaciones_puntoVenta").dxTextArea({ value: '' });
        AlmacenDetalleCierre.clear();

        $("#gridDetalleRetiroParcial_puntoVenta").dxDataGrid({
            dataSource: {
                store: AlmacenDetalleCierre,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },

            sorting: {
                mode: 'multiple',
            },
            keyboardNavigation: {
                enterKeyAction: 'startEdit',
                enterKeyDirection: 'row',
                editOnKeyPress: true,
            },
            toolbar: {
                items: [

                ]
            },
            highlightChanges: false,
            editing: {
                mode: "batch",
                highlightChanges: false,
                startEditAction: 'click',
                allowUpdating: true,
                allowAdding: true,
                //allowDeleting: true,
                useIcons: true,
                newRowPosition: 'last',
                highlightChanges: false,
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
            focusedRowEnabled: false,
            key: ["IdSeguridad"],
            filterRow: {
                visible: true,
                //applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            onCellClick: function (e) {
                actualizarValoresRetiro();
            },
            onFocusedCellChanged: function (e) {
                actualizarValoresRetiro();
            },
            onFocusedCellChanging: function (e) {
                var rowIndex = e.newRowIndex;
                var grid = $("#gridDetalleRetiroParcial_puntoVenta").dxDataGrid("instance");
                var datosRow = grid.getVisibleRows()[rowIndex];

                if (e.newColumnIndex == 3 && e.prevColumnIndex == 3) {
                    if (e.event.key === "Enter") {
                        var columnaFormaPago = grid.columnOption("IntFormaPago");
                        var celdaFormaPago = datosRow.data[columnaFormaPago.dataField];
                        var tieneFormaPago = celdaFormaPago !== null && celdaFormaPago !== "" && celdaFormaPago !== undefined

                        var columnaCantidad = grid.columnOption("IntCant");
                        var celdaCantidad = datosRow.data[columnaCantidad.dataField];
                        var tieneCantidad = celdaCantidad !== null && celdaCantidad !== "" && celdaCantidad !== undefined;

                        var columnaValorUni = grid.columnOption("IntValorUni");
                        var celdaValorUni = datosRow.data[columnaValorUni.dataField];
                        var tieneValorUni = celdaValorUni !== null && celdaValorUni !== "" && celdaValorUni !== undefined;

                        var total = saldo_caja;
                        var retiro = retiro_caja;
                        e.rows.forEach(function (valor, indice, array) {
                            total -= (valor.data.IntCant * valor.data.IntValorUni);
                            retiro += (valor.data.IntCant * valor.data.IntValorUni);
                        });

                        if (total < 0) {
                            $("#BtnConfirmarRetiroCajaMov_puntoVenta").dxButton({ disabled: true });
                            LoadSwalBasic('error', 'Notificación', 'La suma de las salidas sobrepasa el total', 'btn btn-danger', 'Aceptar');
                        } else {
                            $("#BtnConfirmarRetiroCajaMov_puntoVenta").dxButton({ disabled: false });

                            $(".EstadoMovimientosCaja_Retiros_puntoVenta").dxNumberBox({
                                readOnly: true,
                                value: retiro,
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_valor_decimales
                                },
                                inputAttr: {
                                    style: "padding: 0; text-align:right; font-size: 16px;",
                                },
                            });

                            $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox({
                                readOnly: true,
                                value: total,
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_valor_decimales
                                },
                                inputAttr: {
                                    style: "padding: 0; font-size: 1.15rem; font-weight: 700; text-align: right;",
                                },
                            });


                            if (tieneFormaPago && tieneCantidad && tieneValorUni) {
                                $("#gridDetalleRetiroParcial_puntoVenta").dxDataGrid("instance").addRow();
                            }

                        }
                    }
                }
            },
            onInitNewRow: function (e) {
                e.data = {
                    IntCant: 0,
                    IntValorUni: 0
                }
            },
            onSaving: function (e) {

                var lista_rows = e.changes;
                var lista_registro = [];
                valor_retiro = 0;

                lista_rows.forEach(function (e) {
                    valor_retiro += e.data.IntCant * e.data.IntValorUni;
                    if (e.data.IntFormaPago != null || e.data.IntDenominacion != null || e.data.IntCant != 0 || e.data.IntValorUni != 0) {
                        lista_registro.push(e.data);
                    }
                })

                //saldo_caja = $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox("instance").option().value;
                saldo_caja = $(".EstadoMovimientosCaja_EfectivoCaja_puntoVenta").dxNumberBox("instance").option().value;

                if (valor_retiro == 0 || isNaN(valor_retiro)) {
                    LoadSwalBasic('warning', 'Notificación', 'No hay detalle del retiro', 'btn btn-warning', 'Aceptar');
                } else {
                    var ObjMovimientoCaja = ({
                        StrIdCaja: Datos_PuntoDeVenta_StrIdCaja,
                        IntBase: $(".EstadoMovimientosCaja_Base_puntoVenta").dxNumberBox("instance").option().value,
                        IntVentas: $(".EstadoMovimientosCaja_Ventas_puntoVenta").dxNumberBox("instance").option().value,
                        IntRecaudos: $(".EstadoMovimientosCaja_Recaudos_puntoVenta").dxNumberBox("instance").option().value,
                        IntRetiros: $(".EstadoMovimientosCaja_Retiros_puntoVenta").dxNumberBox("instance").option().value,
                        IntSaldo: $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox("instance").option().value,
                    });

                    var ObjEstadoCaja = ({
                        StrIdCaja: Datos_PuntoDeVenta_StrIdCaja,
                        IntBase: $(".EstadoMovimientosCaja_Base_puntoVenta").dxNumberBox("instance").option().value,
                        IntVentas: $(".EstadoMovimientosCaja_Ventas_puntoVenta").dxNumberBox("instance").option().value,
                        IntRecaudos: $(".EstadoMovimientosCaja_Recaudos_puntoVenta").dxNumberBox("instance").option().value,
                        IntRetiros: $(".EstadoMovimientosCaja_Retiros_puntoVenta").dxNumberBox("instance").option().value,
                        IntSaldo: $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox("instance").option().value,
                    });

                    SrvMovimientosCaja.EditarRetiro(false, ObjMovimientoCaja).then(function (data) {

                        var ObjDetalleMovCaja = ({
                            IntIdRegCaja: data.Datos.IntIdRegistroCaja,
                            StrIdUsuario: Datos_PuntoDeVenta_StrIdUsuario,
                            DatFecha: new Date().toDateString(),
                            IntDocumento: Datos_PuntoDeVenta_Detalle_DocRef,
                            IntTipo: tipo_mov,
                            IntValor: valor_retiro,
                            StrObs: Datos_PuntoDeVenta_Detalle_Observaciones,
                            IntTurno: 0,
                        });

                        SrvCajas.EditarEstadoR(false, ObjEstadoCaja).then(function (data) {
                            $("#BtnAbrirCajaMov").dxButton({ disabled: false });
                            $("#BtnRetiroParcialMov").dxButton({ disabled: true });
                            $("#BtnCerrarCajaMov").dxButton({ disabled: true });

                            SrvDetalleMovCaja.Guardar(ObjDetalleMovCaja).then(function (data) {
                                var i = 0;

                                var todoVacio = lista_rows.every(function (row) {
                                    return row.data.IntCant == 0 && row.data.IntValorUni == 0 && row.data.IntFormaPago == null && row.data.IntDenominacion == null;
                                });

                                if (todoVacio) {
                                    //Cierro la vista modal
                                    popup_retirocaja.hide();
                                    limpiarmodalretiro();

                                    LoadSwalConfirm2('success', 'Notificación', 'Retiro parcial exitoso', 'btn btn-success', 'Aceptar', alertaNoDetalle);
                                    function alertaNoDetalle() {
                                        LoadSwalBasic('warning', 'Notificación', 'El documento no tiene datos.', 'btn btn-warning', 'Aceptar');
                                    }
                                } else {
                                    lista_rows.forEach(function (e) {

                                        //Cierro la vista modal
                                        popup_retirocaja.hide();
                                        limpiarmodalretiro();
                                        LoadSwalBasic('success', 'Notificación', 'Retiro parcial exitoso', 'btn btn-success', 'Aceptar');
                                        //DevExpress.ui.notify("Caja abierta exitosamente", 'success', 3000);

                                        if (e.data.IntFormaPago != null || e.data.IntDenominacion != null || e.data.IntCant != 0 || e.data.IntValorUni != 0) {

                                            if (e.data.IntFormaPago == null) {
                                                e.data.IntFormaPago = 0
                                            }

                                            if (e.data.IntDenominacion == null) {
                                                e.data.IntDenominacion = ''
                                            }

                                            if (e.data.IntCant == null) {
                                                e.data.IntCant = 0
                                            }

                                            if (e.data.IntValorUni == null) {
                                                e.data.IntValorUni = 0
                                            }

                                            var ObjDetalleMovCaja1 = ({
                                                IdDetReg: data.Datos.IdDetReg,
                                                IntFormaPago: e.data.IntFormaPago,
                                                IntDenominacion: e.data.IntDenominacion,
                                                IntCant: e.data.IntCant,
                                                IntValorUni: e.data.IntValorUni,
                                                IntValor: e.data.IntCant * e.data.IntValorUni,
                                                IntTurno: 0,
                                            });

                                            SrvDetalleMovCaja1.Guardar(ObjDetalleMovCaja1).then(function (data) {
                                                i++;
                                                if (i == lista_registro.length) {
                                                    //Cierro la vista modal
                                                    popup_retirocaja.hide();
                                                    limpiarmodalretiro();

                                                    LoadSwalConfirm3('success', 'Notificación', 'Retiro parcial exitoso', 'btn btn-success', 'Aceptar', imprimirMovimientoRetiro_PuntoVenta, "2640213", data.Datos.IdDetReg);
                                                }
                                            });
                                        }

                                    });
                                }
                            });

                        });
                    });
                }
            },
            columns: [
                {
                    caption: 'Forma de Pago',
                    dataField: 'IntFormaPago',
                    lookup: {
                        dataSource: Lista_FormasPago_Efectivo,
                        valueExpr: 'Codigo',
                        displayExpr: 'Descripcion',
                    },
                },
                {
                    caption: 'Denominación',
                    dataField: 'IntDenominacion',
                    setCellValue(rowData, value, currentRowData) {
                        rowData.IntDenominacion = value;
                        rowData.IntValorUni = BuscarValorDenominacion(value);
                        if (currentRowData.IntFormaPago == null || currentRowData.IntFormaPago == '' || currentRowData.IntFormaPago == undefined) {
                            rowData.IntFormaPago = '0';
                        }
                    },
                    lookup: {
                        dataSource: listaDenominaciones,
                        valueExpr: 'StrIdDenominacion',
                        displayExpr: 'StrDescripcion',
                    },
                },
                {
                    caption: 'Cantidad',
                    dataField: 'IntCant',
                    dataType: 'number',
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
                    setCellValue(rowData, value, currentRowData) {
                        rowData.IntCant = value;
                        if (currentRowData.IntFormaPago == null || currentRowData.IntFormaPago == '' || currentRowData.IntFormaPago == undefined) {
                            rowData.IntFormaPago = '0';
                        }
                    },
                },
                {
                    caption: 'Valor Unitario',
                    dataField: 'IntValorUni',
                    dataType: 'number',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales,
                    },
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales,
                        }
                    },
                    setCellValue(rowData, value, currentRowData) {
                        rowData.IntValorUni = value;
                        if (currentRowData.IntFormaPago == null || currentRowData.IntFormaPago == '' || currentRowData.IntFormaPago == undefined) {
                            rowData.IntFormaPago = '0';
                        }
                    },
                },
                {
                    caption: 'Total',
                    dataField: 'IntValor',
                    dataType: 'number',
                    calculateCellValue: function (rowData) {
                        if (rowData.IntCant != null && rowData.IntValorUni != null) {

                            return rowData.IntCant * rowData.IntValorUni;
                        }
                    },
                    allowEditing: false,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales,
                    },
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales,
                        },
                    },
                },
                {
                    caption: "Gestión",
                    allowEditing: false,
                    allowSelection: false,
                    showInColumnChooser: false,
                    allowExporting: false,
                    cellTemplate: function (container, options) {
                        $("<div style='text-align: center;'>")
                            .append(
                                $("<a style='display: inline-block; text-decoration: none;' class='dx-link dx-link-delete dx-icon-trash'></a>").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        //Eliminar
                                        var grid = $("#gridDetalleRetiroParcial_puntoVenta").dxDataGrid("instance");
                                        var rowIndex = options.rowIndex;
                                        var rowKey = options.key;

                                        if (rowIndex !== undefined && rowKey !== undefined) {
                                            try {
                                                grid.deleteRow(rowIndex);
                                                actualizarValoresRetiro();
                                            } catch (e) {
                                            }
                                        }

                                        if (grid.getVisibleRows().length == 0) {
                                            grid.addRow();
                                        }
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append($(""))
                            .appendTo(container);
                    }
                },
            ]
        });

        setTimeout(function () {
            $("#gridDetalleRetiroParcial_puntoVenta").dxDataGrid("instance").addRow();
        }, 700);
    }
    //** FINALIZA GRID DETALLE RETIRO **//

    function imprimirMovimiento(InformePadre, Texto1) {
        var reporte = {
            InformePadre: InformePadre,
            Texto1: Texto1,
        }

        $.ajax({
            url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
            headers:
            {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            success: function (datos) {
                OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/Informes.aspx", {
                    auth: JSON.stringify(datos),
                    grupo_reporte: JSON.stringify(reporte)
                });
            }
        });
        cerrarTabPuntoVenta();
    }

    function imprimirMovimientoRetiro_PuntoVenta(InformePadre, Texto1) {
        var reporte = {
            InformePadre: InformePadre,
            Texto1: Texto1,
        }

        $.ajax({
            url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
            headers:
            {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            success: function (datos) {
                OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/Informes.aspx", {
                    auth: JSON.stringify(datos),
                    grupo_reporte: JSON.stringify(reporte)
                });
            }
        });
    }

    function limpiarmodalcierre() {
        $(".AbrirCaja_DocRef_puntoVenta").dxTextBox({ value: '' });
        $(".AbrirCaja_Observaciones_puntoVenta").dxTextArea({ value: '' });
        AlmacenDetalleCierre.clear();
        $("#gridDetalleCierre_puntoVenta").dxDataGrid("instance").cancelEditData();
        //ConsultarMovimientoCaja();
    }

    function limpiarmodalretiro() {
        $(".AbrirCaja_DocRef_puntoVenta").dxTextBox({ value: '' });
        $(".AbrirCaja_Observaciones_puntoVenta").dxTextArea({ value: '' });
        AlmacenDetalleRetiro.clear();
        $("#gridDetalleRetiroParcial_puntoVenta").dxDataGrid("instance").cancelEditData();
        //ConsultarMovimientoCaja();
    }

    function limpiarmodalMovimientos() {
        $("#Movimientos_Transaccion_puntoVenta").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#Movimientos_Tercero_puntoVenta").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#Movimientos_FormaPago_puntoVenta").dxLookup({ value: Number(Valores_Defecto.TblFormasDePAgoDef) }).dxValidator({ validationRules: [] });
        $("#Movimientos_Banco_puntoVenta").dxLookup({ value: bancoForPagoDef }).dxValidator({ validationRules: [] });
        $("#Movimientos_Concepto_puntoVenta").dxLookup({ value: "0" }).dxValidator({ validationRules: [] });

        $("#gridMovimientosCartera_puntoVenta").dxDataGrid({ dataSource: [] });

        Movimientos_FormaPago = Valores_Defecto.TblFormasDePAgoDef;
        Movimientos_Banco = bancoForPagoDef;
        Movimientos_Concepto = "0";

        lista_movimientos_cartera = [];
    }

    function BuscarValorDenominacion(codigo) {
        var existe = false;
        var valor = 0;
        listaDenominaciones.forEach(function (d) {
            if (d.StrIdDenominacion == codigo) {
                existe = true;
                valor = d.IntValor;
            }
        });
        if (existe == true) {
            return valor;
        } else {
            return 0;
        }
    }

    function cerrarTabPuntoVenta() {
        $('#TabsMenu .dx-item.dx-tab.dx-tab-selected .dx-icon-close').click();
        salirPantallaCompleta();
    }

    $rootScope.alertaNoDetalle = function () {
        LoadSwalConfirm4('warning', 'Notificación', 'El documento no tiene datos.', 'btn btn-warning', 'Aceptar', cerrarTabPuntoVenta);
    }

    function abrirMisTemporales() {
        popup_misTemporales_puntoVenta.show()
    }

    // Consultar el estado de la caja por ID
    function Maestro_MovimientosCaja_ObtenerEstadoCaja(idCaja) {
        //Esto es para que no muestre el gif animado
        imagen_de_carga = false;
        SrvCajas.ConsultarPorId(idCaja).then(function (resp) {
            Maestro_MovimientosCaja_ActualizarEstadoCaja(resp);
            imagen_de_carga = true;
        });
    }

    // Actualizar estado caja
    function Maestro_MovimientosCaja_ActualizarEstadoCaja(caja) {

        try {
            document.getElementById("border_tab_color")
                .style.setProperty("border-top-color", "#4DB6AC", "important");

            document.documentElement
                .style.setProperty("--tab-selected-bg", "#4DB6AC");
        } catch (e) {

        }

        let estadoCaja;

        // Validar si se enviaron datos
        if (caja) {
            // Obtener estado caja
            estadoCaja = caja.Datos;
        } else {
            // Crear objeto con datos vacío
            estadoCaja = {
                IntBase: 0,
                IntVentas: 0,
                IntRecaudos: 0,
                IntRetiros: 0,
                IntSaldo: 0,
                Efectivo: "0",
                Cheque: 0,
                Transferencia: 0,
                Tarjeta: 0,
                VentaCredito: 0,
                Bono: 0,
                Vale: 0,
                Otros: 0,
                Consignacion: 0,
                Domicilios: 0,
                ListaVentas: [],
                ListaDevoluciones: [],
                ListaRecaudos: [],
                ListaEgresos: []
            };
        }

        function getEstadoCajaItemsByEdicionPV(edicion) {
            const e = Number(edicion || 0);
            return e > 1 ? EstadoCaja_items_all : EstadoCaja_items_all.filter(i => i.key === "ventas");
        }

        // 1) Inicializa con la edición actual
        let EstadoCaja_items_tabs = getEstadoCajaItemsByEdicionPV($rootScope.Edicion);

        const EstadoCaja_MultiV = $("#EstadoCaja_MultiV").dxMultiView({
            deferRendering: false,
            animationEnabled: false,
            selectedIndex: 0,
            items: EstadoCaja_items_tabs.map(t => ({ key: t.key })),
            itemTemplate: function (itemData, itemIndex, itemElement) {
                const key = EstadoCaja_items_tabs[itemIndex].key;
                const $host = $(`
                  <div style="margin-bottom: 15px;">
                    <div class="Grid${key}_GrupoPuntoVenta" style="height: 150px;"></div>
                  </div>
                `);
                itemElement.append($host);
            },
            onSelectionChanged(e) {
                try {
                    var index_view = e.component.option('selectedIndex')
                    EstadoCaja_Tabs.option("selectedIndex", index_view);
                } catch (e) {

                }
            },
        }).dxMultiView("instance");

        const EstadoCaja_Tabs = $("#EstadoCaja_Tabs").dxTabs({
            dataSource: EstadoCaja_items_tabs,
            selectedIndex: 0,
            onSelectionChanged(e) {
                EstadoCaja_MultiV.option("selectedIndex", e.component.option("selectedIndex"));
                const key = EstadoCaja_items_tabs[e.component.option("selectedIndex")].key;
            }
        }).dxTabs("instance");

        try {
            EstadoCaja_Tabs.option("selectedIndex", 0);
            EstadoCaja_MultiV.option("selectedIndex", 0);
        } catch (e) {

        }

        //Grid Ventas
        $('.Gridventas_GrupoPuntoVenta').dxDataGrid({
            dataSource: [],
            paging: {
                pageSize: 1000000
            },
            columns: ['Transaccion', 'Documento', 'Tercero', {
                dataField: 'Valor',
                caption: 'Valor',
                format: { type: 'fixedPoint', precision: ptro_gen_valor_decimales },
                alignment: "right"
            }],
            showBorders: true,
            rowAlternationEnabled: true
        });

        //Grid Devoluciones
        $('.Griddevs_GrupoPuntoVenta').dxDataGrid({
            dataSource: [],
            paging: {
                pageSize: 1000000
            },
            columns: ['Transaccion', 'Documento', 'Tercero', {
                dataField: 'Valor',
                caption: 'Valor',
                format: { type: 'fixedPoint', precision: ptro_gen_valor_decimales },
                alignment: "right"
            }],
            showBorders: true,
            rowAlternationEnabled: true
        });

        //Grid Recaudos
        $('.Gridrec_GrupoPuntoVenta').dxDataGrid({
            dataSource: [],
            paging: {
                pageSize: 1000000
            },
            columns: ['TipoRecibo', 'Recibo', 'Tercero', {
                dataField: 'Valor',
                caption: 'Valor',
                format: { type: 'fixedPoint', precision: ptro_gen_valor_decimales },
                alignment: "right"
            }],
            showBorders: true,
            rowAlternationEnabled: true
        });

        // Grid Egresos
        $('.Gridegre_GrupoPuntoVenta').dxDataGrid({
            dataSource: [],
            paging: {
                pageSize: 1000000
            },
            columns: ['TipoRecibo', 'Recibo', 'Tercero', {
                dataField: 'Valor',
                caption: 'Valor',
                format: { type: 'fixedPoint', precision: ptro_gen_valor_decimales },
                alignment: "right"
            }, 'TipoMovimiento'],
            showBorders: true,
            rowAlternationEnabled: true
        });


        $(document).off("click", "button.cuadro_estado_caja").on("click", "button.cuadro_estado_caja", function () {
            const medio = $(this).data("medio");
            const color = $(this).css("background-color");
            document.getElementById("border_tab_color")
                .style.setProperty("border-top-color", color, "important");

            document.documentElement
                .style.setProperty("--tab-selected-bg", color);

            try {
                EstadoCaja_Tabs.option("selectedIndex", 0);
                EstadoCaja_MultiV.option("selectedIndex", 0);
            } catch (e) { }

            ConsultarMovimientosPorGrupo(medio);
        });

        //Nuevo estado de caja
        $(".EstadoMovimientosCaja_Base_puntoVenta").dxNumberBox({ value: estadoCaja.IntBase });
        $(".EstadoMovimientosCaja_EfectivoCaja_puntoVenta").dxNumberBox({ value: estadoCaja.Efectivo });
        $(".total_efectivo").text(FormatoHgi.monto(estadoCaja.Efectivo, ptro_gen_valor_decimales))
        $(".total_cheque").text(FormatoHgi.monto(estadoCaja.Cheque, ptro_gen_valor_decimales))
        $(".total_transferencia").text(FormatoHgi.monto(estadoCaja.Transferencia, ptro_gen_valor_decimales))
        $(".total_tarjeta").text(FormatoHgi.monto(estadoCaja.Tarjeta, ptro_gen_valor_decimales))
        $(".total_ventacredito").text(FormatoHgi.monto(estadoCaja.VentaCredito, ptro_gen_valor_decimales))
        $(".total_otros").text(FormatoHgi.monto(estadoCaja.Otros, ptro_gen_valor_decimales))
        $(".total_vale").text(FormatoHgi.monto(estadoCaja.Vale, ptro_gen_valor_decimales))
        $(".total_consignacion").text(FormatoHgi.monto(estadoCaja.Consignacion, ptro_gen_valor_decimales))
        $(".total_domicilios").text(FormatoHgi.monto(estadoCaja.Domicilios, ptro_gen_valor_decimales))
        $(".total_devoluciones").text(FormatoHgi.monto(estadoCaja.Devoluciones, ptro_gen_valor_decimales))
        $(".total_bono").text(FormatoHgi.monto(estadoCaja.Bono, ptro_gen_valor_decimales))

        var gridventa = $('.Gridventas_GrupoPuntoVenta').dxDataGrid("instance")
        gridventa.option("dataSource", estadoCaja.ListaVentas);
        gridventa.refresh();

        if ($rootScope.Edicion > 1) {
            var griddevol = $('.Griddevs_GrupoPuntoVenta').dxDataGrid("instance")
            griddevol.option("dataSource", estadoCaja.ListaDevoluciones);
            griddevol.refresh();

            var gridrec = $('.Gridrec_GrupoPuntoVenta').dxDataGrid("instance")
            gridrec.option("dataSource", estadoCaja.ListaRecaudos);
            gridrec.refresh();

            var gridegre = $('.Gridegre_GrupoPuntoVenta').dxDataGrid("instance")
            gridegre.option("dataSource", estadoCaja.ListaEgresos);
            gridegre.refresh();
        }
    }

    $("#PuntoDeVentaController").on("keydown", function (e) {
        if (e.which === 114) {
            e.preventDefault();

            if ($("#PuntoDeVenta_Total").dxNumberBox("instance").option().value != 0) {
                if (puntoDeVenta_valorTope != 0) {
                    if (saldo_caja > puntoDeVenta_valorTope) {
                        LoadSwalConfirm2('warning', 'Notificación', 'Esta sobrepasando el tope de la caja', 'btn btn-warning', 'Aceptar', F3abrirmodalPagoPuntoVenta);
                    } else {
                        F3abrirmodalPagoPuntoVenta();
                    }
                } else {
                    F3abrirmodalPagoPuntoVenta();
                }
            } else {
                LoadSwalBasic('warning', 'Notificación', "El total del documento no puede ser cero (0).", 'btn btn-warning', 'Aceptar');
            }
        }

        if (e.which === 27) {
            e.preventDefault();
            if ($("#modal_supervisor").is(":visible")) {
                cerrarModal("modal_supervisor")
                limpiarFila_PuntoDeVentaCaptura()
            }
        }
    });

    function ConsultarMovimientosPorGrupo(medio) {
        SrvCajas.MovimientosporGrupo(Datos_PuntoDeVenta_StrIdCaja, medio).then(function (resp) {

            var estadoCaja = resp.Datos;

            var gridventa = $('.Gridventas_GrupoPuntoVenta').dxDataGrid("instance")
            gridventa.option("dataSource", estadoCaja.ListaVentas);
            gridventa.refresh();

            if ($rootScope.Edicion > 1) {
                var griddevol = $('.Griddevs_GrupoPuntoVenta').dxDataGrid("instance")
                griddevol.option("dataSource", estadoCaja.ListaDevoluciones);
                griddevol.refresh();

                var gridrec = $('.Gridrec_GrupoPuntoVenta').dxDataGrid("instance")
                gridrec.option("dataSource", estadoCaja.ListaRecaudos);
                gridrec.refresh();

                var gridegre = $('.Gridegre_GrupoPuntoVenta').dxDataGrid("instance")
                gridegre.option("dataSource", estadoCaja.ListaEgresos);
                gridegre.refresh();
            }
        });
    }

    function F3abrirmodalPagoPuntoVenta() {

        if (!$("#PuntoDeVenta_Total").dxNumberBox('instance').option('buttons')[0].options.visible) {
            // Validar si el documento está vacío
            if (txt_hgi_PuntoDeVenta_Documento == "" || txt_hgi_PuntoDeVenta_Documento == null) {
                DevExpress.ui.notify("El documento no puede estar vacío.", 'error', 3000);
                return;
            }

            if ($("#PuntoDeVenta_ModalPagoDocumento").is(":visible")) {
                $("#PuntoDeVenta_ModalPagoDocumento_BtnAceptar").focus()
            } else if ($("#modal_supervisor").is(":visible")) {
            } else if ($("#PuntoDeVenta_BtnPago").is(":visible")) {

                sessionStorage.removeItem("Token_add");
                limpiarFila_PuntoDeVentaCaptura();

                abrirModalNew('PuntoDeVenta_ModalPagoDocumento');
                ConsultarGridCapturaPagosPOS();
                ConsultarPagosDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento);

                imagen_de_carga = false;
                SrvDocumentos.ObtenerPorDocumentoPagoPos(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento).then(function (data) {
                    ConsultarDocumentosPagoPos(data);
                    imagen_de_carga = true;
                });

            }
        } else {
            //Si el proceso aun no ha terminado, entonces espera medio segundo e intenta nuevamente
            setTimeout(function () { F3abrirmodalPagoPuntoVenta() }, 500);
        }

    }

});

//Controlador de Productos
var foco_campo_actual_ = 1;
app.controller('PuntoDeVenta_F4ProductosController', function PuntoDeVenta_F4ProductosController($scope, $rootScope, $location, SrvUnidades, SrvProductos, SrvConceptosNotasDIAN, SrvLotes) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $rootScope.PuntoDeVenta_ConsultarProductos = function () {
        SrvProductos.ObtenerPorLista(txt_hgi_PuntoDeVenta_Tercero, txt_hgi_PuntoDeVenta_Bodega, txt_hgi_PuntoDeVenta_Transaccion).then(function (data) {
            Datos_F4_Producto_PuntoVenta = data;

            $("#gridF4Productos_puntoDeVenta").dxDataGrid({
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
                onContentReady: function (e) {
                    //Se coloca el foco en el filtro ya que se pierde cuando se hace una busqueda
                    if (foco_campo_actual_ == 'descripcion') {
                        $('#txtFiltroDescripcionPuntoVenta_').focus();
                    } else {
                        $('#txtFiltroCodigoPuntoVenta_').focus();
                    }
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        Obtener_F4_Producto_PuntoVenta(CodigoProductoGlobal);
                        cerrarModal('PuntoDeVenta_modalF4Productos');
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Productos_puntoDeVenta").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_Producto_PuntoVenta(e.key);
                    cerrarModal('PuntoDeVenta_modalF4Productos');
                },
                columns: [
                    {
                        caption: "Codigo",
                        dataField: "Codigo"
                    }, {
                        caption: "Descripcion",
                        dataField: "Descripcion"
                    }]
            });


        });
    }

    $rootScope.PuntoDeVenta_ConsultarProductosF6 = function () {
        imagen_de_carga = false;
        SrvProductos.ConsultaProductosConCampos(txt_hgi_PuntoDeVenta_Bodega).then(function (resp) {
            imagen_de_carga = true;
            $("#gridF6Productos_puntoDeVenta").dxDataGrid({
                dataSource: resp.data,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                loadPanel: false,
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
                        //Envio el foco al filtro de busqueda
                        $('#txtFiltroCodigoPuntoVenta_F6Producto').val("");
                        var txtconId = $('#txtFiltroCodigoPuntoVenta_F6Producto');
                        if (txtconId.length == 0) {
                            $('#gridF6Productos_puntoDeVenta :input:first').attr('id', 'txtFiltroCodigoPuntoVenta_F6Producto');
                        }

                        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
                        $('#gridF6Productos_puntoDeVenta :input:eq(1)').focus();
                        $('#gridF6Productos_puntoDeVenta :input:first').attr('id', 'txtFiltroCodigoPuntoVentaF6_');
                        $('#gridF6Productos_puntoDeVenta :input:first').attr('tabindex', '1000000');
                        $('#gridF6Productos_puntoDeVenta :input:eq(1)').attr('tabindex', '1000001');
                        $('#gridF6Productos_puntoDeVenta :input:eq(1)').attr('id', 'txtFiltroDescripcionPuntoVentaF6_');
                        $('#txtFiltroCodigoPuntoVentaF6_').attr('title', 'Para buscar por la descripción presione la tecla enter o la tecla Tab');
                        $('#txtFiltroCodigoPuntoVentaF6_').keydown(function (event) {
                            if (event.keyCode == 39) {
                                $('#txtFiltroDescripcionPuntoVentaF6_').focus();
                            }
                            if (event.keyCode == 40) {
                                $('#gridF6Productos_puntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF6Productos_puntoDeVenta tr:eq(2)').focus();
                            }
                        });
                        $('#txtFiltroDescripcionPuntoVentaF6_').keydown(function (event) {
                            if (event.keyCode == 37) {
                                $('#txtFiltroCodigoPuntoVentaF6_').focus();
                            } if (event.keyCode == 40) {
                                $('#gridF6Productos_puntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF6Productos_puntoDeVenta tr:eq(2)').focus();
                            }
                        });
                        $('#txtFiltroCodigoPuntoVentaF6_').focus(function () {
                            $('#gridF6Productos_puntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                            foco_campo_actual_ = 'codigo';
                        });
                        $('#txtFiltroDescripcionPuntoVentaF6_').focus(function () {
                            $('#gridF6Productos_puntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                            foco_campo_actual_ = 'descripcion';
                        });

                        $('#gridF6Productos_puntoDeVenta').dxDataGrid("instance").pageIndex(0);
                        $('#gridF6Productos_puntoDeVenta').dxDataGrid("instance").option("focusedRowIndex", -1);
                        $('#gridF6Productos_puntoDeVenta').dxDataGrid("instance").clearFilter();
                    }, 200);
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        Obtener_F4_Producto_PuntoVenta(CodigoProductoGlobal);
                        $("#popup_productosF6_puntoVenta").dxPopup("instance").hide();
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.data.Producto;
                    } catch (e) {
                    }
                },
                onRowDblClick: function (e) {
                    Obtener_F4_Producto_PuntoVenta(e.data.Producto);
                    $("#popup_productosF6_puntoVenta").dxPopup("instance").hide();
                },
                columns: [
                    {
                        caption: "Producto",
                        dataField: "Producto"
                    },
                    {
                        caption: "Descripción",
                        dataField: "Descripcion"
                    },
                    {
                        caption: "Código Alterno",
                        dataField: "CodigoAlt",
                        visible: resp.Param_CodigoAlterno
                    },
                    {
                        caption: "Bodega",
                        dataField: "Bodega"
                    },
                    {
                        caption: "Cantidad",
                        dataField: "Cantidad",
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_cantidad_decimales
                        },
                        inputAttr: {
                            style: "text-align:right;",
                        },
                    },
                    {
                        caption: "Precio 1",
                        dataField: "Precio1",
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                        inputAttr: {
                            style: "text-align:right;",
                        },
                    },
                    {
                        caption: "Precio 2",
                        dataField: "Precio2",
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                        inputAttr: {
                            style: "text-align:right;",
                        },
                    },
                    {
                        caption: "Precio 3",
                        dataField: "Precio3",
                        visible: resp.Param_TodasLasLista,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                        inputAttr: {
                            style: "text-align:right;",
                        },
                    },
                    {
                        caption: "Precio 4",
                        dataField: "Precio4",
                        visible: resp.Param_TodasLasLista,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                        inputAttr: {
                            style: "text-align:right;",
                        },
                    },
                    {
                        caption: "Precio 5",
                        dataField: "Precio5",
                        visible: resp.Param_TodasLasLista,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                        inputAttr: {
                            style: "text-align:right;",
                        },
                    },
                    {
                        caption: "Precio 6",
                        dataField: "Precio6",
                        visible: resp.Param_TodasLasLista,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                        inputAttr: {
                            style: "text-align:right;",
                        },
                    },
                    {
                        caption: "Precio 7",
                        dataField: "Precio7",
                        visible: resp.Param_TodasLasLista,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                        inputAttr: {
                            style: "text-align:right;",
                        },
                    },
                    {
                        caption: "Precio 8",
                        dataField: "Precio8",
                        visible: resp.Param_TodasLasLista,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                        inputAttr: {
                            style: "text-align:right;",
                        },
                    },
                    {
                        caption: resp.Campo1Nombre,
                        dataField: "Campo1"
                    },
                    {
                        caption: resp.Campo2Nombre,
                        dataField: "Campo2"
                    }]
            });
        });
    }

    //Proceso que gestiona el producto seleccionado
    Obtener_F4_Producto_PuntoVenta = function (Codigo) {
        var item = { codigo_producto: Codigo }
        return seleccionarProducto_PuntoVenta(item);
    };

    var cant_busquedas = 0;
    function seleccionarProducto_PuntoVenta(Codigo) {
        fLen_prod = Datos_F4_Producto_PuntoVenta.length;
        var ProductoExiste = false;
        bandera_obtiene_detalle = true;
        for (p = 0; p < fLen_prod; p++) {
            if (Datos_F4_Producto_PuntoVenta[p].Codigo == Codigo.codigo_producto || Datos_F4_Producto_PuntoVenta[p].EAN == Codigo.codigo_producto) {

                Codigo.codigo_producto = Datos_F4_Producto_PuntoVenta[p].Codigo;

                if (Datos_F4_Producto_PuntoVenta[p].ManejaLote == 1) {
                    prod_maneja_lote_pv = true;
                } else {
                    prod_maneja_lote_pv = false;
                }

                if (Datos_F4_Producto_PuntoVenta[p].CapturaCantidad == 1) {
                    prod_maneja_peso_pv = true;
                } else {
                    prod_maneja_peso_pv = false;
                }

                $rootScope.validaExistencia_PuntoVenta(Codigo.codigo_producto, documento_idControlProducto_PuntoVenta, false);
                if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                    $rootScope.ConsultarLotes_PuntoDeVenta(Codigo.codigo_producto);
                }


                if (configuracion_transaccion_puntoventa.det_mostrar_producto_gratis) {
                    setTimeout(function () { $('input[name="txtPuntoDeVenta_Detalle_Producto_Gratis_cursor_1"]').parent().focus() }, 200);
                } else if (configuracion_transaccion_puntoventa.det_producto_cubierto) {
                    setTimeout(function () { $('input[name="txtPuntoDeVenta_Detalle_Producto_Cubierto_cursor_1"]').parent().focus() }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote && prod_maneja_lote_pv == true) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_1').focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_1').focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_1').focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_1').focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_1').focus(); }, 200);
                } else if ((configuracion_transaccion_puntoventa.det_asume_cantidad == 1 && prod_maneja_peso_pv == true) || configuracion_transaccion_puntoventa.det_asume_cantidad != 1) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_1').focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_1').focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_1').focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_1').focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_1').focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Sucursales_cursor_1').focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                } else {
                    bandera_obtiene_detalle = false;
                    detalle.StrProducto = Codigo.codigo_producto;
                    $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");

                }

                if (bandera_obtiene_detalle && !$("#txtPuntoDeVenta_Detalle_Producto_1 input").prop("readonly")) {

                    $("#txtPuntoDeVenta_Detalle_Producto_1").dxTextBox({ value: Datos_F4_Producto_PuntoVenta[p].Codigo });
                    $('#txtPuntoDeVenta_Detalle_Descripcion_1').text(Datos_F4_Producto_PuntoVenta[p].Descripcion.toString());

                    detalle.StrProducto = Codigo.codigo_producto;
                    detalle.StrDescripcion = Datos_F4_Producto_PuntoVenta[p].Descripcion.toString();

                    if (configuracion_transaccion_puntoventa.det_asume_cantidad == 1 && Datos_F4_Producto_PuntoVenta[p].CapturaCantidad == 1) {
                        $("#txtPuntoDeVenta_Detalle_Cantidad_1").dxNumberBox({ value: 0 });
                    } else {
                        if (configuracion_transaccion_puntoventa.det_asume_cantidad == 0) {
                            $("#txtPuntoDeVenta_Detalle_Cantidad_1").dxNumberBox({ value: 0 });
                        } else {
                            $("#txtPuntoDeVenta_Detalle_Cantidad_1").dxNumberBox({ value: 1 });
                        }
                    }

                    $("#txtPuntoDeVenta_Detalle_ValorUnitario_Sin_1").dxNumberBox({ value: Datos_F4_Producto_PuntoVenta[p].PreciosinIva });

                    if ($rootScope.Edicion <= 1) {

                        $("#txtPuntoDeVenta_Detalle_Boton_1").dxButton({ disabled: false })

                        if (Codigo.Precio != undefined && configuracion_transaccion_puntoventa.det_origen_valor_unitario == 3) {
                            $("#txtPuntoDeVenta_Detalle_ValorUnitario_1").dxNumberBox({ value: Codigo.Precio });
                        } else {
                            $("#txtPuntoDeVenta_Detalle_ValorUnitario_1").dxNumberBox({ value: Datos_F4_Producto_PuntoVenta[p].Precio });
                        }

                        documento_detalle_activo_PuntoVenta.StrProducto = Codigo.codigo_producto;

                        if (txt_hgi_PuntodeVenta_Descuento > 0) {
                            $("#txtPuntoDeVenta_Detalle_Porcentaje_Des_1").dxNumberBox({ value: txt_hgi_PuntodeVenta_Descuento });
                            detalle.IntPorDescuento = txt_hgi_PuntodeVenta_Descuento;
                        }
                    } else {
                        imagen_de_carga = false;

                        if (configuracion_transaccion_puntoventa.det_precio_unitario != 0) {

                            SrvProductos.ObtenerValorUnitario(txt_hgi_PuntoDeVenta_Bodega, txt_hgi_PuntoDeVenta_Tercero, "0", Codigo.codigo_producto, "0", "0", "0", configuracion_transaccion_puntoventa.det_cantidad_minima, txt_hgi_PuntodeVenta_fecha, txt_hgi_PuntoDeVenta_Transaccion).then(function (resp) {
                                $("#txtPuntoDeVenta_Detalle_ValorUnitario_1").dxNumberBox({ value: resp });
                                detalle.IntValorUnitario = resp;
                                documento_detalle_activo.StrProducto = Codigo.codigo_producto;

                                bandera_vr_unitario_pv = true;

                                $("#txtPuntoDeVenta_Detalle_Boton_1").dxButton({ disabled: false })

                            });
                        }
                        else {
                            detalle.IntValorUnitario = 0;
                            documento_detalle_activo.StrProducto = Codigo.codigo_producto;

                            bandera_vr_unitario_pv = true;
                            $("#txtPuntoDeVenta_Detalle_Boton_1").dxButton({ disabled: false })
                        }

                        if (configuracion_transaccion_puntoventa.det_mostrar_valordesc) {
                            imagen_de_carga = false;
                            SrvProductos.ObtenerPorcentajeDescuento(txt_hgi_PuntoDeVenta_Tercero, "0", Codigo.codigo_producto, txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntodeVenta_Descuento, 0, txt_hgi_PuntoDeVenta_Bodega).then(function (resp) {
                                if (configuracion_transaccion_puntoventa.det_valida_descmax) {
                                    imagen_de_carga = false;
                                    SrvProductos.ValidaDescuentoMaximo(1, resp, txt_hgi_PuntoDeVenta_Tercero, Codigo.codigo_producto, "0", txt_hgi_PuntoDeVenta_Transaccion).then(function (resp_max) {
                                        valor_descuento_max = resp_max.descuento_maximo
                                        if (resp_max.es_valido) {
                                            $("#txtPuntoDeVenta_Detalle_Porcentaje_Des_1").dxNumberBox({ value: resp });
                                            detalle.IntPorDescuento = resp;
                                        } else {
                                            $("#txtPuntoDeVenta_Detalle_Porcentaje_Des_1").dxNumberBox({ value: 0 });
                                            detalle.IntPorDescuento = 0;
                                        }
                                    });

                                } else {
                                    $("#txtPuntoDeVenta_Detalle_Porcentaje_Des_1").dxNumberBox({ value: resp });
                                    detalle.IntPorDescuento = resp;
                                }
                            });
                        }

                    }

                    if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                        if (configuracion_transaccion_puntoventa.maneja_incremento_serie) {
                            var filas = $("#PuntoDeVenta_GridProductosConsulta").dxDataGrid("instance").getDataSource().items().length;
                            $("#txtPuntoDeVenta_Detalle_Serie_1").dxTextBox({ value: (filas + 1) });
                        } else {
                            $("#txtPuntoDeVenta_Detalle_Serie_1").dxTextBox({ value: 0 });
                        }
                    }

                    $("#txtPuntoDeVenta_Detalle_Serie1_1").dxTextBox({ value: 0 });
                    $("#txtPuntoDeVenta_Detalle_Serie2_1").dxTextBox({ value: 0 });
                    $("#txtPuntoDeVenta_Detalle_Serie3_1").dxTextBox({ value: 0 });

                    $("#txtPuntoDeVenta_Detalle_Sucursales_1").val(txt_hgi_PuntoDeVenta_Sucursal);
                    detalle.StrSucursal = txt_hgi_PuntoDeVenta_Sucursal;

                    $("txtPuntoDeVenta_Detalle_Ccosto_1").val(txt_hgi_PuntoDeVenta_Ccosto);
                    detalle.StrCCosto = txt_hgi_PuntoDeVenta_Ccosto;

                    $("#txtPuntoDeVenta_Detalle_SubCcosto_1").val(txt_hgi_PuntoDeVenta_SubCcosto);
                    detalle.StrSubCCosto = txt_hgi_PuntoDeVenta_SubCcosto;

                    if (configuracion_transaccion_puntoventa.maneja_lote_vencimiento && configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote && Valores_Defecto.IntFechaLote) {
                        SrvLotes.ObtenerLoteVencimiento(Codigo.codigo_producto, txt_hgi_PuntoDeVenta_Bodega, 0).then(function (item) {
                            if (item) {
                                $("#txtPuntoDeVenta_Detalle_Lote_1").dxTextBox({ value: item });
                            } else {

                                if (configuracion_transaccion_puntoventa.control_existencias > 0 && configuracion_transaccion_puntoventa.det_valida_cantidad) {
                                    //setTimeout(function () {
                                    DevExpress.ui.notify("El lote próximo a vencer no tiene existencias", 'warning', 3000);
                                    //    }, 3000);
                                } else {
                                    //DevExpress.ui.notify("El lote próximo a vencer no tiene existencias", 'warning', 3000);
                                    $("#txtPuntoDeVenta_Detalle_Lote_1").dxTextBox({ value: "0" });
                                }
                            }

                            if (Codigo.Talla != undefined) {
                                $("#txtPuntoDeVenta_Detalle_Talla_1").dxTextBox({ value: Codigo.Talla });
                            }

                            if (Codigo.Color != undefined) {
                                $("#txtPuntoDeVenta_Detalle_Color_1").dxTextBox({ value: Codigo.Color });
                            }

                            if (Codigo.Factor != undefined && configuracion_transaccion_puntoventa.asigna_factor == 2) {
                                $("#txtPuntoDeVenta_Detalle_Factor_1").dxNumberBox({ value: Codigo.Factor });
                            }
                        });
                    } else {
                        if (Codigo.Lote != undefined) {
                            $("#txtPuntoDeVenta_Detalle_Lote_1").dxTextBox({ value: Codigo.Lote });
                        } else {
                            $("#txtPuntoDeVenta_Detalle_Lote_1").dxTextBox({ value: "0" });
                        }

                        if (Codigo.Talla != undefined) {
                            $("#txtPuntoDeVenta_Detalle_Talla_1").dxTextBox({ value: Codigo.Talla });
                        } else {
                            $("#txtPuntoDeVenta_Detalle_Talla_1").dxTextBox({ value: "0" });
                        }

                        if (Codigo.Color != undefined) {
                            $("#txtPuntoDeVenta_Detalle_Color_1").dxTextBox({ value: Codigo.Color });
                        } else {
                            $("#txtPuntoDeVenta_Detalle_Color_1").dxTextBox({ value: "0" });
                        }

                        if (Codigo.Factor != undefined && configuracion_transaccion_puntoventa.asigna_factor == 2) {
                            $("#txtPuntoDeVenta_Detalle_Factor_1").dxNumberBox({ value: Codigo.Factor });
                        } else {
                            $("#txtPuntoDeVenta_Detalle_Factor_1").dxNumberBox({ value: 1 });
                        }
                    }
                }

                ProductoExiste = true;
                break;
            }
        }

        if (ProductoExiste == false) {
            //Si el codigo de producto, no existe, entonces se busca en todos los codigos relacionados(EAN,Equivalente)
            SrvProductos.ConsultarProductoItem(Codigo.codigo_producto, txt_hgi_PuntoDeVenta_Tercero).then(function (item) {
                if (item == "" || item.codigo_producto == "" || item.codigo_producto == null) {
                    $('#txtPuntoDeVenta_Detalle_Descripcion_1').text("");
                    $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').focus();
                    $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val("")

                    $("#txtPuntoDeVenta_Detalle_Boton_1").hide();
                    $("#txtPuntoDeVenta_Detalle_Boton_1").dxButton({ accessKey: "no" });

                    DevExpress.ui.notify("Producto No Existe.", 'error', 3000);

                    return false;
                } else {
                    cant_busquedas += 1;
                    //Se hace esta validación, ya que si el producto se modifica mientras la vista de documentos
                    //ya esta cargada, entonces no se podria ubicar el producto en la lista local del F4
                    if (cant_busquedas < 2) {
                        Obtener_F4_Producto_PuntoVenta(item.codigo_producto)
                        //seleccionarProducto_PuntoVenta(item.codigo_producto);
                    }
                }
            });
        } else {
            //$('#txtPuntoDeVenta_Detalle_Producto_cursor_1').attr('placeholder', '');
            cant_busquedas = 0;
        }
        return ProductoExiste;
    }

});

app.controller('PuntoDeVenta_F4LotesController', function PuntoDeVenta_F4LotesController($scope, $rootScope, $location, SrvProductos, SrvLotes) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $rootScope.ConsultarLotes_PuntoDeVenta = function (producto) {
        imagen_de_carga = false;
        SrvLotes.ObtenerPorProductoDoc(producto).then(function (data) {
            imagen_de_carga = true;
            PuntoDeVenta_Datos_F4_Lotes = data;

            $("#gridF4Lotes_PuntoDeVenta").dxDataGrid({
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
                onContentReady: function (e) {

                    $('#gridF4Lotes_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoLotePV_');
                    $('#gridF4Lotes_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroFechaLotePV_');
                    $('#txtFiltroCodigoLotePV_').focus();

                    $('#gridF4Lotes_PuntoDeVenta :input:first').attr('tabindex', '1000000');
                    $('#gridF4Lotes_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');

                    $('#txtFiltroCodigoLotePV_').keydown(function (event) {
                        if (event.keyCode == 39) {
                            $('#txtFiltroFechaLotePV_').focus();
                        }
                        if (event.keyCode == 40) {
                            $('#gridF4Lotes_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4Lotes_PuntoDeVenta tr:eq(2)').focus();
                        }
                    });
                    $('#txtFiltroFechaLotePV_').keydown(function (event) {
                        if (event.keyCode == 37) {
                            $('#txtFiltroCodigoLotePV_').focus();
                        } if (event.keyCode == 40) {
                            $('#gridF4Lotes_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4Lotes_PuntoDeVenta tr:eq(2)').focus();
                        }
                    });

                    $('#txtFiltroCodigoLotePV_').focus(function () {
                        $('#gridF4Lotes_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                        foco_campo_actual_ = 'codigo';
                    });
                    $('#txtFiltroFechaLotePV_').focus(function () {
                        $('#gridF4Lotes_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                        foco_campo_actual_ = 'descripcion';
                    });

                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        PuntoDeVenta_Obtener_F4_Lote(CodigoProductoGlobal);
                        cerrarModal('PuntoDeVenta_modal_F4_Lotes');

                        if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_1').focus(); }, 200);
                        } else if ((configuracion_transaccion_puntoventa.det_asume_cantidad == 1 && prod_maneja_peso_pv == true) || configuracion_transaccion_puntoventa.det_asume_cantidad != 1) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Sucursales_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                        } else {
                            $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");
                        }
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Lotes_PuntoDeVenta").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    PuntoDeVenta_Obtener_F4_Lote(e.key);
                    cerrarModal('PuntoDeVenta_modal_F4_Lotes');

                    if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_1').focus(); }, 200);
                    } else if ((configuracion_transaccion_puntoventa.det_asume_cantidad == 1 && prod_maneja_peso_pv == true) || configuracion_transaccion_puntoventa.det_asume_cantidad != 1) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Sucursales_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                    } else {
                        $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");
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

    //Proceso que gestiona el producto seleccionado
    PuntoDeVenta_Obtener_F4_Lote = function (Codigo) {
        return PuntoDeVenta_seleccionarLote(Codigo);
    };

    var cant_busquedas_lote_pv = 0;
    function PuntoDeVenta_seleccionarLote(Codigo) {

        fLen_lotes = PuntoDeVenta_Datos_F4_Lotes.length;

        var LoteExiste = false;
        for (l = 0; l < fLen_lotes; l++) {
            if (PuntoDeVenta_Datos_F4_Lotes[l].IdSeguridad == Codigo || PuntoDeVenta_Datos_F4_Lotes[l].StrLote == Codigo) {
                $("#txtPuntoDeVenta_Detalle_Lote_1").dxTextBox({ value: PuntoDeVenta_Datos_F4_Lotes[l].StrLote });

                var codigo_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val();
                var codigo_lote = $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').val();
                var codigo_talla = "0";
                var codigo_color = "0";

                LoteExiste = true;
                $rootScope.validaExistenciaLotes_PuntoVenta(codigo_producto, documento_idControlProducto_PuntoVenta, codigo_lote, codigo_talla, codigo_color, false);

                if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                    $rootScope.ConsultarTallas_PuntoDeVenta(codigo_producto, codigo_lote);
                }

                if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                    $rootScope.ConsultarColores_PuntoDeVenta(codigo_producto, codigo_lote, "*");
                }

                imagen_de_carga = false;
                SrvProductos.ObtenerValorUnitario(txt_hgi_PuntoDeVenta_Bodega, txt_hgi_PuntoDeVenta_Tercero, "0", codigo_producto, codigo_lote, codigo_talla, codigo_color, configuracion_transaccion_puntoventa.det_cantidad_minima, txt_hgi_PuntodeVenta_fecha, txt_hgi_PuntoDeVenta_Transaccion).then(function (resp) {
                    $("#txtPuntoDeVenta_Detalle_ValorUnitario_1").dxNumberBox({ value: resp });
                    detalle.IntValorUnitario = resp;
                    imagen_de_carga = true;
                });

                if (configuracion_transaccion_puntoventa.det_mostrar_valordesc) {
                    imagen_de_carga = false;
                    SrvProductos.ObtenerPorcentajeDescuento(txt_hgi_PuntoDeVenta_Tercero, "0", codigo_producto, txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntodeVenta_Descuento, 0, txt_hgi_PuntoDeVenta_Bodega).then(function (resp) {
                        if (configuracion_transaccion_puntoventa.det_valida_descmax) {
                            imagen_de_carga = false;
                            SrvProductos.ValidaDescuentoMaximo(1, resp, txt_hgi_PuntoDeVenta_Tercero, codigo_producto, codigo_lote, txt_hgi_PuntoDeVenta_Transaccion).then(function (resp_max) {
                                valor_descuento_max = resp_max.descuento_maximo

                                if (resp_max.es_valido) {
                                    $("#txtPuntoDeVenta_Detalle_Porcentaje_Des_1").dxNumberBox({ value: resp });
                                    detalle.IntPorDescuento = resp;
                                } else {
                                    $("#txtPuntoDeVenta_Detalle_Porcentaje_Des_1").dxNumberBox({ value: 0 });
                                    detalle.IntPorDescuento = 0;
                                }
                            });

                        } else {
                            $("#txtPuntoDeVenta_Detalle_Porcentaje_Des_1").dxNumberBox({ value: resp });
                            detalle.IntPorDescuento = resp;
                        }
                    });
                }

                break;
            }
        }

        if (LoteExiste == false) {

            var codigo_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val();
            var codigo_talla = "0";
            var codigo_color = "0";

            if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                codigo_talla = $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').val();
            }

            if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                codigo_color = $('#txtPuntoDeVenta_Detalle_Color_cursor_1').val()
            }

            imagen_de_carga = false;
            SrvLotes.ObtenerExistencia(codigo_producto, Codigo).then(function (resp) {
                if (resp == "no existe" || resp == "no asociado") {
                    //$('#txtPuntoDeVenta_Detalle_Lote_cursor_1').focus();

                    if (cant_busquedas_lote_pv == 0) {
                        LoadSwalConfirm('warning', 'Notificacion', 'Lote no existe, ¿Desea crearlo?', 'btn btn-warning', 'Aceptar', 'btn btn-light', 'Cancelar', AbrirModalLotepuntoVenta, Codigo, CancelarAlertaLotePuntoVenta);
                        cant_busquedas_lote_pv++
                    }
                    $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').val("")
                    imagen_de_carga = true;
                    return false;
                }

                //if (resp == "no asociado") {
                //    $('#txtPuntoDeVenta_Detalle_Lote_cursor_' +documento_idControlProducto_PuntoVenta).focus();
                //    DevExpress.ui.notify("Lote no asociado a este producto.", 'error', 3000);
                //    $('#txtPuntoDeVenta_Detalle_Lote_cursor_' +documento_idControlProducto_PuntoVenta).val("")
                //    imagen_de_carga = true;
                //    return false;
                //}

                if (resp == "asociado") {
                    imagen_de_carga = false;
                    SrvProductos.ObtenerValorUnitario(txt_hgi_PuntoDeVenta_Bodega, txt_hgi_PuntoDeVenta_Tercero, "0", codigo_producto, Codigo, "0", "0", configuracion_transaccion_puntoventa.det_cantidad_minima, txt_hgi_PuntodeVenta_fecha, txt_hgi_PuntoDeVenta_Transaccion).then(function (resp) {
                        $("#txtPuntoDeVenta_Detalle_ValorUnitario_1").dxNumberBox({ value: resp });
                        detalle.IntValorUnitario = resp;
                        imagen_de_carga = true;
                    });

                    if (configuracion_transaccion_puntoventa.det_mostrar_valordesc) {
                        imagen_de_carga = false;
                        SrvProductos.ObtenerPorcentajeDescuento(txt_hgi_PuntoDeVenta_Tercero, "0", codigo_producto, txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntodeVenta_Descuento, 0, txt_hgi_PuntoDeVenta_Bodega).then(function (resp) {
                            if (configuracion_transaccion_puntoventa.det_valida_descmax) {
                                imagen_de_carga = false;
                                SrvProductos.ValidaDescuentoMaximo(1, resp, txt_hgi_PuntoDeVenta_Tercero, codigo_producto, Codigo, txt_hgi_PuntoDeVenta_Transaccion).then(function (resp_max) {
                                    valor_descuento_max = resp_max.descuento_maximo

                                    if (resp_max.es_valido) {
                                        $("#txtPuntoDeVenta_Detalle_Porcentaje_Des_1").dxNumberBox({ value: resp });
                                        detalle.IntPorDescuento = resp;
                                    } else {
                                        $("#txtPuntoDeVenta_Detalle_Porcentaje_Des_1").dxNumberBox({ value: 0 });
                                        detalle.IntPorDescuento = 0;
                                    }
                                });

                            } else {
                                $("#txtPuntoDeVenta_Detalle_Porcentaje_Des_1").dxNumberBox({ value: resp });
                                detalle.IntPorDescuento = resp;
                            }
                        });
                    }
                }
            });
        }

        return true;
    }

    function CancelarAlertaLotePuntoVenta() {
        cant_busquedas_lote_pv = 0;
        $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').focus();

    }

    function AbrirModalLotepuntoVenta(codigo_lote) {
        //cant_busquedas_lote_pv = 0;
        var codigo_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val()
        var fechafab_nuevoLote = new Date();
        var fechavence_nuevoLote = new Date();

        popup_crearlote_puntoVenta.show();

        $("#Producto_NuevoLotepuntoVenta").dxTextBox({
            label: "Producto",
            readOnly: true,
            value: codigo_producto
        });

        $("#Lote_NuevoLotepuntoVenta").dxTextBox({
            label: "Lote",
            readOnly: true,
            value: codigo_lote
        });

        $("#FechaFab_NuevoLotepuntoVenta").dxDateBox({
            label: "Fecha de fabricación",
            value: fechafab_nuevoLote,
            onValueChanged: function (e) {
                fechafab_nuevoLote = e.value
            }
        });

        $("#FechaVence_NuevoLotepuntoVenta").dxDateBox({
            label: "Fecha de vencimiento",
            value: fechavence_nuevoLote,
            onValueChanged: function (e) {
                fechavence_nuevoLote = e.value
            }
        });

        $("#BtnAceptar_NuevoLotepuntoVenta").dxButton({
            text: "Aceptar",
            type: "success",
            onClick: function (e) {

                $("#txtPuntoDeVenta_Detalle_Lote_1").dxTextBox({ value: "" });

                var ObjNewLote_puntoVenta = ({
                    StrProducto: codigo_producto,
                    StrLote: codigo_lote,
                    DatProduccion: fechafab_nuevoLote,
                    DatVencimiento: fechavence_nuevoLote,
                    IntEstado: 1,
                    IntPeso: 1,
                });

                SrvLotes.Guardar(ObjNewLote_puntoVenta).then(function (res) {
                    cant_busquedas_lote_pv = 0;
                    popup_crearlote_puntoVenta.hide();
                    $("#txtPuntoDeVenta_Detalle_Lote_1").dxTextBox({ value: res.StrLote });
                    DevExpress.ui.notify("Lote creado exitosamente", 'success', 3000);

                    if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_1').focus(); }, 200);
                    } else if ((configuracion_transaccion_puntoventa.det_asume_cantidad == 1 && prod_maneja_peso_pv == true) || configuracion_transaccion_puntoventa.det_asume_cantidad != 1) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Sucursales_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                    } else {
                        $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");
                    }
                });
            }
        });

        $("#BtnCancelar_NuevoLotepuntoVenta").dxButton({
            text: "Cancelar",
            type: "normal",
            onClick: function (e) {
                cant_busquedas_lote_pv = 0;
                popup_crearlote_puntoVenta.hide();
                $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').focus();
            }
        });

        return true;
    }

    $('#popup_crearlote_puntoVenta').dxScrollView({
        width: '100%',
        height: '100%',
        showScrollbar: 'onScroll',
        direction: 'vertical',
    });

    const popup_crearlote_puntoVenta = $('#popup_crearlote_puntoVenta').dxPopup({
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

app.controller('PuntoDeVenta_F4TallasController', function PuntoDeVenta_F4TallasController($scope, $rootScope, $location, SrvLotes) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $rootScope.ConsultarTallas_PuntoDeVenta = function (producto, lote) {
        imagen_de_carga = false;
        SrvLotes.ObtenerPorProductoLote(producto, lote).then(function (data) {
            imagen_de_carga = true;
            PuntoDeVenta_Datos_F4_Tallas = data;

            $("#gridF4Tallas_PuntoDeVenta").dxDataGrid({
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
                onContentReady: function (e) {
                    $('#gridF4Tallas_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoTallaPV_');
                    $('#gridF4Tallas_PuntoDeVenta :input:first').attr('tabindex', '1000000');
                    $('#gridF4Tallas_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');
                    $('#gridF4Tallas_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroDescrTallaPV_');

                    $('#txtFiltroCodigoTallaPV_').focus();

                    $('#txtFiltroCodigoTallaPV_').keydown(function (event) {
                        if (event.keyCode == 39) {
                            $('#txtFiltroDescrTallaPV_').focus();
                        }
                        if (event.keyCode == 40) {
                            $('#gridF4Tallas_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4Tallas_PuntoDeVenta tr:eq(2)').focus();
                        }
                    });
                    $('#txtFiltroDescrTallaPV_').keydown(function (event) {
                        if (event.keyCode == 37) {
                            $('#txtFiltroCodigoTallaPV_').focus();
                        } if (event.keyCode == 40) {
                            $('#gridF4Tallas_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4Tallas_PuntoDeVenta tr:eq(2)').focus();
                        }
                    });

                    $('#txtFiltroCodigoTallaPV_').focus(function () {
                        $('#gridF4Tallas_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                        foco_campo_actual_ = 'codigo';
                    });
                    $('#txtFiltroDescrTallaPV_').focus(function () {
                        $('#gridF4Tallas_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                        foco_campo_actual_ = 'descripcion';
                    });
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        PuntoDeVenta_Obtener_F4_Talla(CodigoProductoGlobal);
                        cerrarModal('PuntoDeVenta_modal_F4_Tallas');

                        if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_1').focus(); }, 200);
                        } else if ((configuracion_transaccion_puntoventa.det_asume_cantidad == 1 && prod_maneja_peso_pv == true) || configuracion_transaccion_puntoventa.det_asume_cantidad != 1) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Sucursales_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                        } else {
                            $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");
                        }
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Tallas_PuntoDeVenta").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    PuntoDeVenta_Obtener_F4_Talla(e.key);
                    cerrarModal('PuntoDeVenta_modal_F4_Tallas');

                    if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_1').focus(); }, 200);
                    } else if ((configuracion_transaccion_puntoventa.det_asume_cantidad == 1 && prod_maneja_peso_pv == true) || configuracion_transaccion_puntoventa.det_asume_cantidad != 1) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Sucursales_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                    } else {
                        $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");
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
                    },

                ]
            });


        });
    }

    //Proceso que gestiona el producto seleccionado
    PuntoDeVenta_Obtener_F4_Talla = function (Codigo) {
        return PuntoDeVenta_seleccionarTalla(Codigo);
    };

    var cant_busquedas_talla = 0;
    function PuntoDeVenta_seleccionarTalla(Codigo) {

        fLen_tallas = PuntoDeVenta_Datos_F4_Tallas.length;
        var TallaExiste = false;
        for (t = 0; t < fLen_tallas; t++) {
            if (PuntoDeVenta_Datos_F4_Tallas[t].IdSeguridad == Codigo || PuntoDeVenta_Datos_F4_Tallas[t].StrIdTalla == Codigo) {
                $("#txtPuntoDeVenta_Detalle_Talla_1").dxTextBox({ value: PuntoDeVenta_Datos_F4_Tallas[t].StrIdTalla });

                var codigo_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val();
                var codigo_lote = "0";
                var codigo_talla = $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').val();
                var codigo_color = "0";

                if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                    codigo_lote = $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').val()
                }

                TallaExiste = true;
                $rootScope.validaExistenciaLotes_PuntoVenta(codigo_producto, documento_idControlProducto_PuntoVenta, codigo_lote, codigo_talla, codigo_color, false);

                if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                    if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                        $rootScope.ConsultarColores_PuntoDeVenta(codigo_producto, codigo_lote, codigo_talla);
                    } else {
                        $rootScope.ConsultarColores_PuntoDeVenta(codigo_producto, "*", codigo_talla);
                    }
                }

                if (configuracion_transaccion_puntoventa.det_origen_valor_unitario == 3) {
                    imagen_de_carga = false;
                    SrvProductos.ObtenerValorUnitario(txt_hgi_PuntoDeVenta_Bodega, txt_hgi_PuntoDeVenta_Tercero, "0", codigo_producto, codigo_lote, Codigo, codigo_color, configuracion_transaccion_puntoventa.det_cantidad_minima, txt_hgi_PuntodeVenta_fecha, txt_hgi_PuntoDeVenta_Transaccion).then(function (resp) {
                        $("#txtPuntoDeVenta_Detalle_ValorUnitario_1").dxNumberBox({ value: resp });
                        detalle.IntValorUnitario = resp;
                        imagen_de_carga = true;
                    });
                }

                break;
            }
        }

        if (TallaExiste == false && $("#txtPuntoDeVenta_Detalle_Talla_1").dxTextBox("instance").option().value != "") {

            var codigo_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val()
            var codigo_lote = "0";
            var codigo_color = "0";

            if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                codigo_lote = $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').val()
            }

            if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                codigo_color = $('#txtPuntoDeVenta_Detalle_Color_cursor_1').val()
            }

            imagen_de_carga = false;
            SrvLotes.ObtenerExistenciaTalla(codigo_producto, codigo_lote, Codigo).then(function (resp) {
                if (resp == "no existe" || resp == "no asociado") {
                    $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').focus();
                    DevExpress.ui.notify("Talla no existe.", 'error', 3000);
                    $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').val("")
                    imagen_de_carga = true;
                    return false;
                }

                //if (resp == "no asociado") {
                //    $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').focus();
                //    DevExpress.ui.notify("Talla no asociada.", 'error', 3000);
                //    $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').val("")
                //    imagen_de_carga = true;
                //    return false;
                //}

                if (resp == "asociado" && (configuracion_transaccion_puntoventa.det_origen_valor_unitario == 3)) {
                    imagen_de_carga = false;
                    SrvProductos.ObtenerValorUnitario(txt_hgi_PuntoDeVenta_Bodega, txt_hgi_PuntoDeVenta_Tercero, "0", codigo_producto, codigo_lote, Codigo, codigo_color, configuracion_transaccion_puntoventa.det_cantidad_minima, txt_hgi_PuntodeVenta_fecha, txt_hgi_PuntoDeVenta_Transaccion).then(function (resp) {
                        $("#txtPuntoDeVenta_Detalle_ValorUnitario_1").dxNumberBox({ value: resp });
                        detalle.IntValorUnitario = resp;
                        imagen_de_carga = true;
                    });
                }
            });
        }

        return true;
    }

});

app.controller('PuntoDeVenta_F4ColoresController', function PuntoDeVenta_F4ColoresController($scope, $rootScope, $location, SrvLotes, SrvColores) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $rootScope.ConsultarColores_PuntoDeVenta = function (producto, lote, talla) {

        imagen_de_carga = false;
        SrvLotes.ObtenerPorProductoLoteTalla(producto, lote, talla).then(function (data) {
            imagen_de_carga = true;
            PuntoDeVenta_Datos_F4_Colores = data.Datos;

            $("#gridF4Colores_PuntoDeVenta").dxDataGrid({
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
                onContentReady: function (e) {

                    $('#gridF4Colores_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoColorPV_');
                    $('#gridF4Colores_PuntoDeVenta :input:first').attr('tabindex', '1000000');
                    $('#gridF4Colores_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');
                    $('#gridF4Colores_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroDescrColorPV_');

                    $('#txtFiltroCodigoColorPV_').focus();

                    $('#txtFiltroCodigoColorPV_').keydown(function (event) {
                        if (event.keyCode == 39) {
                            $('#txtFiltroDescrColorPV_').focus();
                        }
                        if (event.keyCode == 40) {
                            $('#gridF4Colores_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4Colores_PuntoDeVenta tr:eq(2)').focus();
                        }
                    });
                    $('#txtFiltroDescrColorPV_').keydown(function (event) {
                        if (event.keyCode == 37) {
                            $('#txtFiltroCodigoColorPV_').focus();
                        } if (event.keyCode == 40) {
                            $('#gridF4Colores_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4Colores_PuntoDeVenta tr:eq(2)').focus();
                        }
                    });

                    $('#txtFiltroCodigoColorPV_').focus(function () {
                        $('#gridF4Colores_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                        foco_campo_actual_ = 'codigo';
                    });
                    $('#txtFiltroDescrColorPV_').focus(function () {
                        $('#gridF4Colores_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                        foco_campo_actual_ = 'descripcion';
                    });
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        PuntoDeVenta_Obtener_F4_Color(CodigoProductoGlobal);
                        cerrarModal('PuntoDeVenta_modal_F4_Colores');


                        if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_1').focus(); }, 200);
                        } else if ((configuracion_transaccion_puntoventa.det_asume_cantidad == 1 && prod_maneja_peso_pv == true) || configuracion_transaccion_puntoventa.det_asume_cantidad != 1) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Sucursales_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                        } else {
                            $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");
                        }
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Colores_PuntoDeVenta").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    PuntoDeVenta_Obtener_F4_Color(e.key);
                    cerrarModal('PuntoDeVenta_modal_F4_Colores');

                    if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_1').focus(); }, 200);
                    } else if ((configuracion_transaccion_puntoventa.det_asume_cantidad == 1 && prod_maneja_peso_pv == true) || configuracion_transaccion_puntoventa.det_asume_cantidad != 1) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Sucursales_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                    } else {
                        $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");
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

    //Proceso que gestiona el producto seleccionado
    PuntoDeVenta_Obtener_F4_Color = function (Codigo) {
        return PuntoDeVenta_seleccionarColor(Codigo);
    };

    var cant_busquedas_color = 0;
    function PuntoDeVenta_seleccionarColor(Codigo) {

        fLen_colores = PuntoDeVenta_Datos_F4_Colores.length;
        var ColorExiste = false;
        for (c = 0; c < fLen_colores; c++) {
            if (PuntoDeVenta_Datos_F4_Colores[c].IdSeguridad == Codigo || PuntoDeVenta_Datos_F4_Colores[c].StrIdColor == Codigo) {
                $("#txtPuntoDeVenta_Detalle_Color_1").dxTextBox({ value: PuntoDeVenta_Datos_F4_Colores[c].StrIdColor });

                var codigo_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val();
                var codigo_lote = "0";
                var codigo_talla = "0";
                var codigo_color = $('#txtPuntoDeVenta_Detalle_Color_cursor_1').val();

                if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                    codigo_lote = $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').val();
                }

                if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                    codigo_talla = $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').val();
                }

                ColorExiste = true;
                $rootScope.validaExistenciaLotes_PuntoVenta(codigo_producto, documento_idControlProducto_PuntoVenta, codigo_lote, codigo_talla, codigo_color, false);

                if (configuracion_transaccion_puntoventa.det_origen_valor_unitario == 3) {
                    imagen_de_carga = false;
                    SrvProductos.ObtenerValorUnitario(txt_hgi_PuntoDeVenta_Bodega, txt_hgi_PuntoDeVenta_Tercero, "0", codigo_producto, codigo_lote, codigo_talla, Codigo, configuracion_transaccion_puntoventa.det_cantidad_minima, txt_hgi_PuntodeVenta_fecha, txt_hgi_PuntoDeVenta_Transaccion).then(function (resp) {
                        $("#txtPuntoDeVenta_Detalle_ValorUnitario_1").dxNumberBox({ value: resp });
                        detalle.IntValorUnitario = resp;
                        imagen_de_carga = true;
                    });
                }
                break;
            }
        }

        if (ColorExiste == false && $("#txtPuntoDeVenta_Detalle_Color_1").dxTextBox("instance").option().value != "") {

            var codigo_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val()
            var codigo_lote = "0";
            var codigo_talla = "0";

            if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                codigo_lote = $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').val()
            }

            if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                codigo_talla = $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').val()
            }

            imagen_de_carga = false;
            SrvLotes.ObtenerExistenciaColor(codigo_producto, codigo_lote, codigo_talla, Codigo).then(function (resp) {
                if (resp == "no existe" || resp == "no asociado") {
                    $('#txtPuntoDeVenta_Detalle_Color_cursor_1').focus();
                    DevExpress.ui.notify("Color no existe.", 'error', 3000);
                    $('#txtPuntoDeVenta_Detalle_Color_cursor_1').val("")
                    imagen_de_carga = true;
                    return false;
                }

                //if (resp == "no asociado") {
                //    $('#txtPuntoDeVenta_Detalle_Color_cursor_1').focus();
                //    DevExpress.ui.notify("Color no asociado.", 'error', 3000);
                //    $('#txtPuntoDeVenta_Detalle_Color_cursor_1').val("")
                //    imagen_de_carga = true;
                //    return false;
                //}

                if (resp == "asociado" && (configuracion_transaccion_puntoventa.det_origen_valor_unitario == 3)) {
                    imagen_de_carga = false;
                    SrvProductos.ObtenerValorUnitario(txt_hgi_PuntoDeVenta_Bodega, txt_hgi_PuntoDeVenta_Tercero, "0", codigo_producto, codigo_lote, codigo_talla, Codigo, configuracion_transaccion_puntoventa.det_cantidad_minima, txt_hgi_PuntodeVenta_fecha, txt_hgi_PuntoDeVenta_Transaccion).then(function (resp) {
                        $("#txtPuntoDeVenta_Detalle_ValorUnitario_1").dxNumberBox({ value: resp });
                        detalle.IntValorUnitario = resp;
                        imagen_de_carga = true;
                    });
                }
            });
        }

        return true;
    }

});

app.controller('F5SaldosLotesPuntoDeVentaController', function F5SaldosLotesPuntoDeVentaController($scope, $rootScope, $location, SrvProductos, SrvLotes) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $rootScope.ConsultarSaldosLotes_PuntoDeVenta = function (producto) {
        imagen_de_carga = false;
        SrvLotes.ObtenerSaldosLotes(producto, txt_hgi_PuntoDeVenta_Bodega).then(function (data) {
            imagen_de_carga = true;
            PuntoDeVenta_Datos_F5_SaldosLotes = data;

            $("#gridF5SaldosLotes_PuntoDeVenta").dxDataGrid({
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
                        $('#gridF5SaldosLotes_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoSaldosLotePV_');
                        $('#gridF5SaldosLotes_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroFechaSaldosLotePV_');
                        $('#txtFiltroCodigoLote_').focus();

                        $('#gridF5SaldosLotes_PuntoDeVenta :input:first').attr('tabindex', '1000000');
                        $('#gridF5SaldosLotes_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');


                        $('#txtFiltroCodigoSaldosLotePV_').keydown(function (event) {
                            if (event.keyCode == 39) {
                                $('#txtFiltroFechaSaldosLotePV_').focus();
                            }
                            if (event.keyCode == 40) {
                                $('#gridF5SaldosLotes_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF5SaldosLotes_PuntoDeVenta tr:eq(2)').focus();
                            }
                        });
                        $('#txtFiltroFechaSaldosLotePV_').keydown(function (event) {
                            if (event.keyCode == 37) {
                                $('#txtFiltroCodigoSaldosLotePV_').focus();
                            } if (event.keyCode == 40) {
                                $('#gridF5SaldosLotes_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                                $('#gridF5SaldosLotes_PuntoDeVenta tr:eq(2)').focus();
                            }
                        });
                    }, 500);
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        PuntoDeVenta_Obtener_F5_SaldosLote(CodigoProductoGlobal);
                        cerrarModal('modal_F5_SaldosLotesPuntoDeVenta');

                        if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_1').focus(); }, 200);
                        } else if ((configuracion_transaccion_puntoventa.det_asume_cantidad == 1 && prod_maneja_peso_pv == true) || configuracion_transaccion_puntoventa.det_asume_cantidad != 1) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Sucursales_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                        } else {
                            $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");
                        }
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF5SaldosLotes_PuntoDeVenta").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    PuntoDeVenta_Obtener_F5_SaldosLote(e.key);
                    cerrarModal('modal_F5_SaldosLotesPuntoDeVenta');

                    if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_1').focus(); }, 200);
                    } else if ((configuracion_transaccion_puntoventa.det_asume_cantidad == 1 && prod_maneja_peso_pv == true) || configuracion_transaccion_puntoventa.det_asume_cantidad != 1) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Sucursales_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                    } else {
                        $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");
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
    PuntoDeVenta_Obtener_F5_SaldosLote = function (Codigo) {
        return PuntoDeVenta_seleccionarLote(Codigo);
    };
    var cant_busquedas_lote_pv = 0;
    function PuntoDeVenta_seleccionarLote(Codigo) {

        fLen_saldoslote = PuntoDeVenta_Datos_F5_SaldosLotes.length;
        var LoteExiste = false;
        for (n = 0; n < fLen_saldoslote; n++) {
            if (PuntoDeVenta_Datos_F5_SaldosLotes[n].IdSeguridad == Codigo || PuntoDeVenta_Datos_F5_SaldosLotes[n].StrLote == Codigo) {
                $("#txtPuntoDeVenta_Detalle_Lote_1").dxTextBox({ value: PuntoDeVenta_Datos_F5_SaldosLotes[n].StrLote });

                var codigo_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val()
                var codigo_lote = $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').val()
                var codigo_talla = "0";
                var codigo_color = "0";

                LoteExiste = true;
                $rootScope.validaExistenciaLotes_PuntoVenta(codigo_producto, documento_idControlProducto_PuntoVenta, codigo_lote, codigo_talla, codigo_color, false);

                if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                    $rootScope.ConsultarTallas_PuntoDeVenta(codigo_producto, codigo_lote);
                }

                if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                    $rootScope.ConsultarColores_PuntoDeVenta(codigo_producto, codigo_lote, "*");
                }

                break;
            }
        }

        if (LoteExiste == false) {

            var codigo_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_1').val()
            var codigo_talla = "0";
            var codigo_color = "0";

            if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                codigo_talla = $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').val();
            }

            if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                codigo_color = $('#txtPuntoDeVenta_Detalle_Color_cursor_1').val()
            }

            imagen_de_carga = false;
            SrvLotes.ObtenerExistencia(codigo_producto, Codigo).then(function (resp) {
                if (resp == "no existe" || resp == "no asociado") {
                    //$('#txtPuntoDeVenta_Detalle_Lote_cursor_1').focus();

                    if (cant_busquedas_lote_pv == 0) {
                        LoadSwalConfirm('warning', 'Notificacion', 'Lote no existe, ¿Desea crearlo?', 'btn btn-warning', 'Aceptar', 'btn btn-light', 'Cancelar', AbrirModalLotepuntoVenta, Codigo, CancelarAlertaLotePuntoVenta);
                        cant_busquedas_lote_pv++
                    }
                    $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').val("")
                    imagen_de_carga = true;
                    return false;
                }

                if (resp == "asociado" && (configuracion_transaccion_puntoventa.det_origen_valor_unitario == 3)) {
                    imagen_de_carga = false;
                    SrvLotes.PrecioLoteProducto(codigo_producto, Codigo, codigo_talla, codigo_color).then(function (resp) {
                        $("#txtPuntoDeVenta_Detalle_ValorUnitario_1").dxNumberBox({ value: resp });
                        imagen_de_carga = true;
                    })
                }
            });
        }

        return true;
    }

});

app.controller('PuntoDeVenta_F4SucursalesController', function PuntoDeVenta_F4SucursalesController($scope, $rootScope, $location, SrvSucursales) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $rootScope.ConsultarSucursales_PuntoDeVenta = function () {
        imagen_de_carga = false;
        SrvSucursales.ObtenerSinPermiso().then(function (data) {
            imagen_de_carga = true;
            PuntoDeVenta_Datos_F4_Sucursales = data;

            $("#gridF4Sucursales_PuntoDeVenta").dxDataGrid({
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
                onContentReady: function (e) {
                    $('#gridF4Sucursales_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoSucursalPV_');
                    $('#gridF4Sucursales_PuntoDeVenta :input:first').attr('tabindex', '1000000');
                    $('#gridF4Sucursales_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');
                    $('#gridF4Sucursales_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroDescrSucursalPV_');

                    $('#txtFiltroCodigoSucursalPV_').focus();

                    $('#txtFiltroCodigoSucursalPV_').keydown(function (event) {
                        if (event.keyCode == 39) {
                            $('#txtFiltroDescrSucursalPV_').focus();
                        }
                        if (event.keyCode == 40) {
                            $('#gridF4Sucursales_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4Sucursales_PuntoDeVenta tr:eq(2)').focus();
                        }
                    });
                    $('#txtFiltroDescrSucursalPV_').keydown(function (event) {
                        if (event.keyCode == 37) {
                            $('#txtFiltroCodigoSucursalPV_').focus();
                        } if (event.keyCode == 40) {
                            $('#gridF4Sucursales_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4Sucursales_PuntoDeVenta tr:eq(2)').focus();
                        }
                    });

                    $('#txtFiltroCodigoSucursalPV_').focus(function () {
                        $('#gridF4Sucursales_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                        foco_campo_actual_ = 'codigo';
                    });
                    $('#txtFiltroDescrSucursalPV_').focus(function () {
                        $('#gridF4Sucursales_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                        foco_campo_actual_ = 'descripcion';
                    });
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        PuntoDeVenta_Obtener_F4_Sucursales(CodigoProductoGlobal);
                        cerrarModal('PuntoDeVenta_modal_F4_Sucursales');

                        if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                        } else {
                            $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");
                        }
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Sucursales_PuntoDeVenta").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    PuntoDeVenta_Obtener_F4_Sucursales(e.key);
                    cerrarModal('PuntoDeVenta_modal_F4_Sucursales');

                    if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                    } else {
                        $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");
                    }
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

                ]
            });


        });
    }

    PuntoDeVenta_Obtener_F4_Sucursales = function (Codigo) {
        return PuntoDeVenta_seleccionarSucursales(Codigo);
    };

    var cant_busquedas_talla = 0;
    function PuntoDeVenta_seleccionarSucursales(Codigo) {

        fLen_sucursales = PuntoDeVenta_Datos_F4_Sucursales.length;
        var SucursalExiste = false;
        for (s = 0; s < fLen_sucursales; s++) {
            if (PuntoDeVenta_Datos_F4_Sucursales[s].IdSeguridad == Codigo || PuntoDeVenta_Datos_F4_Sucursales[s].Codigo == Codigo) {
                $("#txtPuntoDeVenta_Detalle_Sucursales_1").dxTextBox({ value: PuntoDeVenta_Datos_F4_Sucursales[s].Codigo });
                SucursalExiste = true;
                break;
            }
        }

        if (SucursalExiste == false) {
            $('#txtPuntoDeVenta_Detalle_Sucursales_cursor_1').focus();
            DevExpress.ui.notify("Sucursal no existe o no tiene permisos.", 'error', 3000);
            $('#txtPuntoDeVenta_Detalle_Sucursales_cursor_1').val("")
        }

        return true;
    }

});

app.controller('PuntoDeVenta_F4CcostoController', function PuntoDeVenta_F4CcostoController($scope, $rootScope, $location, SrvCentrosCostos) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $rootScope.ConsultarCcosto_PuntoDeVenta = function () {
        imagen_de_carga = false;
        SrvCentrosCostos.ObtenerSinPermiso().then(function (data) {
            imagen_de_carga = true;
            PuntoDeVenta_Datos_F4_Ccosto = data;

            $("#gridF4Ccosto_PuntoDeVenta").dxDataGrid({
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
                onContentReady: function (e) {
                    $('#gridF4Ccosto_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoCcostoPV_');
                    $('#gridF4Ccosto_PuntoDeVenta :input:first').attr('tabindex', '1000000');
                    $('#gridF4Ccosto_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');
                    $('#gridF4Ccosto_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroDescrCcostoPV_');

                    $('#txtFiltroCodigoCcostoPV_').focus();

                    $('#txtFiltroCodigoCcostoPV_').keydown(function (event) {
                        if (event.keyCode == 39) {
                            $('#txtFiltroDescrCcostoPV_').focus();
                        }
                        if (event.keyCode == 40) {
                            $('#gridF4Ccosto_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4Ccosto_PuntoDeVenta tr:eq(2)').focus();
                        }
                    });
                    $('#txtFiltroDescrCcostoPV_').keydown(function (event) {
                        if (event.keyCode == 37) {
                            $('#txtFiltroCodigoCcostoPV_').focus();
                        } if (event.keyCode == 40) {
                            $('#gridF4Ccosto_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4Ccosto_PuntoDeVenta tr:eq(2)').focus();
                        }
                    });

                    $('#txtFiltroCodigoCcostoPV_').focus(function () {
                        $('#gridF4Ccosto_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                        foco_campo_actual_ = 'codigo';
                    });
                    $('#txtFiltroDescrCcostoPV_').focus(function () {
                        $('#gridF4Ccosto_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                        foco_campo_actual_ = 'descripcion';
                    });
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        PuntoDeVenta_Obtener_F4_Ccosto(CodigoProductoGlobal);
                        cerrarModal('PuntoDeVenta_modal_F4_Ccosto');

                        if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                        } else {
                            $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");
                        }
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Ccosto_PuntoDeVenta").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    PuntoDeVenta_Obtener_F4_Ccosto(e.key);
                    cerrarModal('PuntoDeVenta_modal_F4_Ccosto');

                    if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                    } else {
                        $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");
                    }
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

                ]
            });


        });
    }

    PuntoDeVenta_Obtener_F4_Ccosto = function (Codigo) {
        return PuntoDeVenta_seleccionarCcosto(Codigo);
    };

    var cant_busquedas_talla = 0;
    function PuntoDeVenta_seleccionarCcosto(Codigo) {

        fLen_Ccosto = PuntoDeVenta_Datos_F4_Ccosto.length;
        var CcostoExiste = false;
        for (cc = 0; cc < fLen_Ccosto; cc++) {
            if (PuntoDeVenta_Datos_F4_Ccosto[cc].IdSeguridad == Codigo || PuntoDeVenta_Datos_F4_Ccosto[cc].Codigo == Codigo) {
                $("#txtPuntoDeVenta_Detalle_Ccosto_1").dxTextBox({ value: PuntoDeVenta_Datos_F4_Ccosto[cc].Codigo });
                CcostoExiste = true;
                break;
            }
        }

        if (CcostoExiste == false) {
            $('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').focus();
            DevExpress.ui.notify("Centro de Costo no existe o no tiene permisos.", 'error', 3000);
            $('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').val("")
        }

        return true;
    }

});

app.controller('PuntoDeVenta_F4SubCcostoController', function PuntoDeVenta_F4SubCcostoController($scope, $rootScope, $location, SrvSubCentrosCostos) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $rootScope.ConsultarSubCcosto_PuntoDeVenta = function () {
        imagen_de_carga = false;
        SrvSubCentrosCostos.ObtenerSinPermiso().then(function (data) {
            imagen_de_carga = true;
            PuntoDeVenta_Datos_F4_SubCcosto = data;

            $("#gridF4SubCcosto_PuntoDeVenta").dxDataGrid({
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
                onContentReady: function (e) {
                    $('#gridF4SubCcosto_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoSubCcostoPV_');
                    $('#gridF4SubCcosto_PuntoDeVenta :input:first').attr('tabindex', '1000000');
                    $('#gridF4SubCcosto_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');
                    $('#gridF4SubCcosto_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroDescrSubCcostoPV_');

                    $('#txtFiltroCodigoSubCcostoPV_').focus();

                    $('#txtFiltroCodigoSubCcostoPV_').keydown(function (event) {
                        if (event.keyCode == 39) {
                            $('#txtFiltroDescrSubCcostoPV_').focus();
                        }
                        if (event.keyCode == 40) {
                            $('#gridF4SubCcosto_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4SubCcosto_PuntoDeVenta tr:eq(2)').focus();
                        }
                    });
                    $('#txtFiltroDescrSubCcostoPV_').keydown(function (event) {
                        if (event.keyCode == 37) {
                            $('#txtFiltroCodigoSubCcostoPV_').focus();
                        } if (event.keyCode == 40) {
                            $('#gridF4SubCcosto_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4SubCcosto_PuntoDeVenta tr:eq(2)').focus();
                        }
                    });

                    $('#txtFiltroCodigoSubCcostoPV_').focus(function () {
                        $('#gridF4SubCcosto_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                        foco_campo_actual_ = 'codigo';
                    });
                    $('#txtFiltroDescrSubCcostoPV_').focus(function () {
                        $('#gridF4SubCcosto_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                        foco_campo_actual_ = 'descripcion';
                    });
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        PuntoDeVenta_Obtener_F4_SubCcosto(CodigoProductoGlobal);
                        cerrarModal('PuntoDeVenta_modal_F4_SubCcosto');

                        if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                        } else {
                            $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");
                        }
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4SubCcosto_PuntoDeVenta").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    PuntoDeVenta_Obtener_F4_SubCcosto(e.key);
                    cerrarModal('PuntoDeVenta_modal_F4_SubCcosto');

                    if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_1').focus(); }, 200);
                    } else {
                        $("#txtPuntoDeVenta_Detalle_Boton_1").trigger("dxclick");
                    }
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

                ]
            });

        });
    }

    PuntoDeVenta_Obtener_F4_SubCcosto = function (Codigo) {
        return PuntoDeVenta_seleccionarSubCcosto(Codigo);
    };

    var cant_busquedas_talla = 0;
    function PuntoDeVenta_seleccionarSubCcosto(Codigo) {

        fLen_SubCcosto = PuntoDeVenta_Datos_F4_SubCcosto.length;
        var SubCcostoExiste = false;
        for (sc = 0; sc < fLen_SubCcosto; sc++) {
            if (PuntoDeVenta_Datos_F4_SubCcosto[sc].IdSeguridad == Codigo || PuntoDeVenta_Datos_F4_SubCcosto[sc].Codigo == Codigo) {
                $("#txtPuntoDeVenta_Detalle_SubCcosto_1").dxTextBox({ value: PuntoDeVenta_Datos_F4_SubCcosto[sc].Codigo });
                SubCcostoExiste = true;
                break;
            }
        }

        if (SubCcostoExiste == false) {
            $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').focus();
            DevExpress.ui.notify("Centro de Costo no existe o no tiene permisos.", 'error', 3000);
            $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').val("")
        }

        return true;
    }

});

app.controller('PuntoDeVenta_F4FormaPagosController', function PuntoDeVenta_F4FormaPagosController($scope, $rootScope, $location, SrvFormasPago) {
    $rootScope.ConsultarFormaPagos_PuntoDeVenta = function () {
        imagen_de_carga = false;
        SrvFormasPago.ObtenerActivasTercero(txt_hgi_PuntoDeVenta_Tercero).then(function (data) {

            try {
                TerceroNoBloqueaCupo = data[0].NoBloqueaxCupo;
                valor_cupo_dispo = data[0].cupo_dispo;
            } catch (e) {

            }

            imagen_de_carga = true;
            Datos_F4_FormaPago_PuntoDeVenta = data;

            $("#gridF4FormaPagos_PuntoDeVenta").dxDataGrid({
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
                onContentReady: function (e) {
                    $('#gridF4FormaPagos_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoFormaPagosPV_');
                    $('#gridF4FormaPagos_PuntoDeVenta :input:first').attr('tabindex', '1000000');
                    $('#gridF4FormaPagos_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');
                    $('#gridF4FormaPagos_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroDescrFormaPagosPV_');

                    $('#txtFiltroCodigoFormaPagosPV_').focus();

                    $('#txtFiltroCodigoFormaPagosPV_').keydown(function (event) {
                        if (event.keyCode == 39) {
                            $('#txtFiltroDescrFormaPagosPV_').focus();
                        }
                        if (event.keyCode == 40) {
                            $('#gridF4FormaPagos_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4FormaPagos_PuntoDeVenta tr:eq(2)').focus();
                        }
                    });
                    $('#txtFiltroDescrFormaPagosPV_').keydown(function (event) {
                        if (event.keyCode == 37) {
                            $('#txtFiltroCodigoFormaPagosPV_').focus();
                        } if (event.keyCode == 40) {
                            $('#gridF4FormaPagos_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4FormaPagos_PuntoDeVenta tr:eq(2)').focus();
                        }
                    });

                    $('#txtFiltroCodigoFormaPagosPV_').focus(function () {
                        $('#gridF4FormaPagos_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                        foco_campo_actual_ = 'codigo';
                    });
                    $('#txtFiltroDescrFormaPagosPV_').focus(function () {
                        $('#gridF4FormaPagos_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                        foco_campo_actual_ = 'descripcion';
                    });
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        PuntoDeVenta_Obtener_F4_FormaPago(CodigoFormaPagoGlobal);
                        cerrarModal('modal_F4_FormaPago_PuntoDeVenta');
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoFormaPagoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4FormaPagos_PuntoDeVenta").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    PuntoDeVenta_Obtener_F4_FormaPago(e.key);
                    cerrarModal('modal_F4_FormaPago_PuntoDeVenta');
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

    PuntoDeVenta_Obtener_F4_FormaPago = function (Codigo) {
        return PuntoDeVenta_seleccionarFormaPago(Codigo);
    };

    var cant_busquedas = 0;
    function PuntoDeVenta_seleccionarFormaPago(Codigo) {
        fLen_fp = Datos_F4_FormaPago_PuntoDeVenta.length;
        var FormaPagoExiste = false;

        for (f = 0; f < fLen_fp; f++) {
            if (Datos_F4_FormaPago_PuntoDeVenta[f].Codigo == Codigo) {
                $('#txtPuntoDeVentaPagoPos_Detalle_FPago_1').dxTextBox({ value: Codigo });
                $('#txtPuntoDeVentaPagoPos_Detalle_Banco_cursor_1').val($rootScope.BuscarBancoDefecto(Codigo));
                detalle_pago.IntForPago = Codigo
                //FormaPagoExiste = true;

                if (configuracion_transaccion_puntoventa.banco_en_pos) {
                    $('#txtPuntoDeVentaPagoPos_Detalle_Banco_cursor_1').focus();
                } else {
                    $('#txtPuntoDeVentaPagoPos_Detalle_DocRef_cursor_1').focus();
                }

            }
        }

        if (FormaPagoExiste == false) {
            imagen_de_carga = false;
            SrvFormasPago.ConsultarPorCodigoActivasTercero(Codigo, txt_hgi_PuntoDeVenta_Tercero).then(function (resp) {
                valor_cupo_dispo = resp.cupo_dispo;
                TerceroNoBloqueaCupo = resp.NoBloqueaxCupo;
                imagen_de_carga = true;
                cant_busquedas += 1;
                if (cant_busquedas < 2) {
                    PuntoDeVenta_seleccionarFormaPago(Codigo);
                }

            }).catch(function (resp) {
                DevExpress.ui.notify("Forma de pago no existe o no se encuentra disponible.", 'error', 9000);

                $('#txtPuntoDeVentaPagoPos_Detalle_FPago_1').dxTextBox({ value: null });
                $('#txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1').val("");

                setTimeout(function () {
                    $('#txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1').focus()
                }, 200);

                return false;
            });
        } else {
            cant_busquedas = 0;
        }

        return true;
    }

});

app.controller('PuntoDeVenta_F4BancosController', function PuntoDeVenta_F4BancosController($scope, $rootScope, $location, SrvBancos) {
    $rootScope.ConsultarBancos_PuntoDeVenta = function () {
        imagen_de_carga = false;
        SrvBancos.ObtenerSinPermiso().then(function (data) {
            imagen_de_carga = true;
            Datos_F4_Banco_PuntoDeVenta = data;

            $("#gridF4Bancos_PuntoDeVenta").dxDataGrid({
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
                onContentReady: function (e) {
                    $('#gridF4Bancos_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoBancosPV_');
                    $('#gridF4Bancos_PuntoDeVenta :input:first').attr('tabindex', '1000000');
                    $('#gridF4Bancos_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');
                    $('#gridF4Bancos_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroDescrBancosPV_');

                    $('#txtFiltroCodigoBancosPV_').focus();

                    $('#txtFiltroCodigoBancosPV_').keydown(function (event) {
                        if (event.keyCode == 39) {
                            $('#txtFiltroDescrBancosPV_').focus();
                        }
                        if (event.keyCode == 40) {
                            $('#gridF4Bancos_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4Bancos_PuntoDeVenta tr:eq(2)').focus();
                        }
                    });
                    $('#txtFiltroDescrBancosPV_').keydown(function (event) {
                        if (event.keyCode == 37) {
                            $('#txtFiltroCodigoBancosPV_').focus();
                        } if (event.keyCode == 40) {
                            $('#gridF4Bancos_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4Bancos_PuntoDeVenta tr:eq(2)').focus();
                        }
                    });

                    $('#txtFiltroCodigoBancosPV_').focus(function () {
                        $('#gridF4Bancos_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                        foco_campo_actual_ = 'codigo';
                    });
                    $('#txtFiltroDescrBancosPV_').focus(function () {
                        $('#gridF4Bancos_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
                        foco_campo_actual_ = 'descripcion';
                    });
                },
                onKeyDown: function (data) {
                    if (data.event.originalEvent.key == 'Enter') {
                        PuntoDeVenta_Obtener_F4_Banco(CodigoBancoGlobal);
                        cerrarModal('modal_F4_Banco_PuntoDeVenta');
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoBancoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridF4Bancos_PuntoDeVenta").dxDataGrid("instance").refresh();
                    }
                },
                onRowDblClick: function (e) {
                    PuntoDeVenta_Obtener_F4_Banco(e.key);
                    cerrarModal('modal_F4_Banco_PuntoDeVenta');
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

    PuntoDeVenta_Obtener_F4_Banco = function (Codigo) {
        return PuntoDeVenta_seleccionarBanco(Codigo);
    };

    var cant_busquedas = 0;
    function PuntoDeVenta_seleccionarBanco(Codigo) {
        fLen_banco = Datos_F4_Banco_PuntoDeVenta.length;
        var BancoExiste = false;

        for (b = 0; b < fLen_banco; b++) {
            if (Datos_F4_Banco_PuntoDeVenta[b].Codigo == Codigo) {
                $('#txtPuntoDeVentaPagoPos_Detalle_Banco_1').dxTextBox({ value: Codigo });
                detalle_pago.StrBanco = Codigo;
                BancoExiste = true;
                setTimeout(function () {
                    $('#txtPuntoDeVentaPagoPos_Detalle_DocRef_cursor_1').focus();
                }, 200);
            }
        }

        if (BancoExiste == false) {
            imagen_de_carga = false;
            SrvBancos.ConsultarPorCodigo(Codigo).then(function (resp) {
                imagen_de_carga = true;
                cant_busquedas += 1;
                if (cant_busquedas < 2) {
                    PuntoDeVenta_seleccionarBanco(Codigo);
                }

            }).catch(function (resp) {
                $('#txtPuntoDeVentaPagoPos_Detalle_Banco_1').dxTextBox({ value: null });
                $('#txtPuntoDeVentaPagoPos_Detalle_Banco_cursor_1').val("")
                setTimeout(function () {
                    $('#txtPuntoDeVentaPagoPos_Detalle_Banco_cursor_1').focus()
                }, 200);

                return false;
            });
        } else {
            cant_busquedas = 0;
        }

        return true;
    }

});

$(window).focus(function (e) {
    try {
        var selectedTab = $('#TabsMenu').dxTabPanel('instance').option('selectedItem').Permiso;

        if (Documento_impreso_pv && selectedTab == "2640213") {
            $("#wait2").show();
            setTimeout(function () {
                angular.element('#PuntoDeVentaController').scope().ConsultarDocumentoPVCtrl();
                Documento_impreso_pv = false;
                $("#wait2").hide();
            }, 100);

        }
    } catch (e) {
        $("#wait2").hide();
    }
});


//Tecla Enter Transacciones
function TeclaEnterDocumentoTransacciones() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoTransaccionesCtrl(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento);
}

function TeclaEnterDocumentoTransaccionesPedidos() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoTransaccionesPedidosCtrl(txt_hgi_PuntoDeVenta_Transaccion_Pedido);
}

function TeclaEnterDocumentoTransaccionesCarga() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoTransaccionesCargaCtrl(txt_hgi_PuntoDeVenta_Transaccion);
}

//Tecla Enter Bodega
function TeclaEnterDocumentoVendedor() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoVendedorCtrl(txt_hgi_PuntoDeVenta_Vendedor);
}

//Tecla Enter Bodega
function TeclaEnterDocumentoBodega() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoBodegaCtrl(txt_hgi_PuntoDeVenta_Bodega);
}

//Tecla Enter Bodega_D
function TeclaEnterDocumentoBodega_D() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoBodega_DCtrl(txt_hgi_PuntoDeVenta_Bodega_D);
}

//Tecla Enter Transacciones
function TeclaEnterDocumentoPedido() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoPedidoCtrl(txt_hgi_PuntoDeVenta_Pedido);
}

//Tecla Enter Transaccion Aux
function TeclaEnterDocumentoTransaccionAux() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoTransaccionAuxCtrl(txt_hgi_PuntoDeVenta_transaccion_ref);
}

function TeclaEnterDocumentoMoneda() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoMonedaCtrl(txt_hgi_PuntoDeVenta_Moneda);
}

//TeclaEnterDocumentoSucursal
function TeclaEnterDocumentoSucursal() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoSucursalCtrl(txt_hgi_PuntoDeVenta_Sucursal);
}

function TeclaEnterCboDocumentoClase() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterCboDocumentoClaseCtrl(txt_hgi_PuntoDeVenta_CboDocumentoClase);
}

function TeclaEnterDocumentoCcosto() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoCcostoCtrl(txt_hgi_PuntoDeVenta_Ccosto);
}

function TeclaEnterDocumentoSubCcosto() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoSubCcostoCtrl(txt_hgi_PuntoDeVenta_SubCcosto);
}

function TeclaEnterDocumentoNotasDIAN() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoNotasDIANCtrl(txt_hgi_PuntoDeVenta_NotasDIAN);
}

function TeclaEnterDocumentoFormasPagoDIAN() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoFormasPagoDIANCtrl(txt_hgi_PuntoDeVenta_FormasPagoDIAN);
}

function TeclaEnterDocumento_Cpto_Doc_Adicional() {
    angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumento_Cpto_Doc_AdicionalCtrl(txt_filtro_Documento_Cpto_Doc_Adicional);
}

//Carga nuevo Producto
function CrearNuevoDetalle_PuntoVenta(data) {
    if (data != "") {
        data.forEach(function (d) {
            d.StrProducto = "";
            d.StrDescripcion = "";
            d.IntGratis = 0;
            d.IntBienCubierto = 0;
            //d.IntCantidad = (configuracion_transaccion_puntoventa.det_asume_cantidad == 0) ? 0 : (configuracion_transaccion_puntoventa.det_cantidad_minima == 0) ? 1 : configuracion_transaccion_puntoventa.det_cantidad_minima;
            d.IntCantidad = 1;
            d.IntValorUnitario = 0;
            d.IntValorUnitarioSin = 0;
            d.IntValorTotal = 0;
            d.IntTotal = 0;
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
            //d.IntValorCosto = 0;

            Documentos = d;
            AlmacenDocumentos.push([{ type: "insert", data: Documentos }]);
        });
    }
}

//GuardarDocumentoDetalle_PuntoVenta
function GuardarDocumentoDetalle_PuntoVenta(detalle, id) {
    $("#txtPuntoDeVenta_Detalle_Boton_" + id).trigger("dxclick");
    $("#txtPuntoDeVenta_Detalle_Boton_1").hide();
}

//Actualizar Detalle fuera del controlador
function ActualizarDocumentoDetalle_PuntoVenta(detalle, id) {
    $("#txtPuntoDeVenta_Detalle_Boton_" + id).trigger("dxclick");
    $("#txtPuntoDeVenta_Detalle_Boton_1").hide();
}

function PuntoDeVenta_AbrirModalDocumentoDetalleProductos(control, tipo) {
    //Asignamos el nombre del control que esta solicitando la busqueda del producto
    documento_idControlProducto_PuntoVenta = control;

    if (event.keyCode == "115" || tipo == "Boton") {

        //Obtener_F4_Producto_PuntoVenta(0);
        abrirModalNew("PuntoDeVenta_modalF4Productos");
        //Envio el foco al filtro de busqueda
        $('#txtFiltroCodigoPuntoVenta_F4Producto').val("");
        var txtconId = $('#txtFiltroCodigoPuntoVenta_F4Producto');
        if (txtconId.length == 0) {
            $('#gridF4Productos_puntoDeVenta :input:first').attr('id', 'txtFiltroCodigoPuntoVenta_F4Producto');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4Productos_puntoDeVenta :input:eq(1)').focus();
        $('#gridF4Productos_puntoDeVenta :input:first').attr('id', 'txtFiltroCodigoPuntoVenta_');
        $('#gridF4Productos_puntoDeVenta :input:first').attr('tabindex', '1000000');
        $('#gridF4Productos_puntoDeVenta :input:eq(1)').attr('tabindex', '1000001');
        $('#gridF4Productos_puntoDeVenta :input:eq(1)').attr('id', 'txtFiltroDescripcionPuntoVenta_');
        $('#txtFiltroCodigoPuntoVenta_').attr('title', 'Para buscar por la descripción presione la tecla enter o la tecla Tab');
        $('#txtFiltroCodigoPuntoVenta_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescripcionPuntoVenta_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Productos_puntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Productos_puntoDeVenta tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescripcionPuntoVenta_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoPuntoVenta_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4Productos_puntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Productos_puntoDeVenta tr:eq(2)').focus();
            }
        });
        $('#txtFiltroCodigoPuntoVenta_').focus(function () {
            $('#gridF4Productos_puntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescripcionPuntoVenta_').focus(function () {
            $('#gridF4Productos_puntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4Productos_puntoDeVenta').dxDataGrid("instance").clearFilter();
    }


}

function PuntoDeVenta_AbrirModalDocumentoLotes(control, tipo) {
    //Asignamos el nombre del control que esta solicitando la busqueda del producto
    documento_idControlProducto_PuntoVenta = control;

    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModalNew("PuntoDeVenta_modal_F4_Lotes");
        //Envio el foco al filtro de busqueda
        $('#txtFiltroCodigoPuntoDeVenta_F4Lote').val("");

        var txtconId = $('#txtFiltroCodigoPuntoDeVenta_F4Lote');
        if (txtconId.length == 0) {
            $('#gridF4Lotes_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoPuntoDeVenta_F4Lote');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        //$('#gridF4Lotes_PuntoDeVenta :input:eq(1)').focus();
        $('#gridF4Lotes_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoLotePV_');
        $('#gridF4Lotes_PuntoDeVenta :input:first').attr('tabindex', '1000000');
        $('#gridF4Lotes_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');
        $('#gridF4Lotes_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroFechaLotePV_');


        $('#txtFiltroCodigoLotePV_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroFechaLotePV_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Lotes_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Lotes_PuntoDeVenta tr:eq(2)').focus();
            }
        });
        $('#txtFiltroFechaLotePV_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoLotePV_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4Lotes_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Lotes_PuntoDeVenta tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoLotePV_').focus(function () {
            $('#gridF4Lotes_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroFechaLotePV_').focus(function () {
            $('#gridF4Lotes_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4Lotes_PuntoDeVenta').dxDataGrid("instance").clearFilter();


    }
}

function PuntoDeVenta_AbrirModalDocumentoTallas(control, tipo) {
    //Asignamos el nombre del control que esta solicitando la busqueda del producto
    documento_idControlProducto_PuntoVenta = control;

    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModalNew("PuntoDeVenta_modal_F4_Tallas");
        //Envio el foco al filtro de busqueda
        $('#txtFiltroCodigoPuntoDeVenta_F4Talla').val("");

        var txtconId = $('#txtFiltroCodigoPuntoDeVenta_F4Talla');
        if (txtconId.length == 0) {
            $('#gridF4Tallas_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoPuntoDeVenta_F4Talla');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4Tallas_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoTallaPV_');
        $('#gridF4Tallas_PuntoDeVenta :input:first').attr('tabindex', '1000000');
        $('#gridF4Tallas_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');
        $('#gridF4Tallas_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroDescrTallaPV_');


        $('#txtFiltroCodigoTallaPV_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrTallaPV_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Tallas_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Tallas_PuntoDeVenta tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrTallaPV_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoTallaPV_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4Tallas_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Tallas_PuntoDeVenta tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoTallaPV_').focus(function () {
            $('#gridF4Tallas_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrTallaPV_').focus(function () {
            $('#gridF4Tallas_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4Tallas_PuntoDeVenta').dxDataGrid("instance").clearFilter();


    }
}

function PuntoDeVenta_AbrirModalDocumentoColores(control, tipo) {
    //Asignamos el nombre del control que esta solicitando la busqueda del producto
    documento_idControlProducto_PuntoVenta = control;

    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModalNew("PuntoDeVenta_modal_F4_Colores");
        //Envio el foco al filtro de busqueda
        $('#txtFiltroCodigoPuntoDeVenta_F4Color').val("");

        var txtconId = $('#txtFiltroCodigoPuntoDeVenta_F4Color');
        if (txtconId.length == 0) {
            $('#gridF4Colores_PuntoDeVenta:input:first').attr('id', 'txtFiltroCodigoPuntoDeVenta_F4Color');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4Colores_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoColorPV_');
        $('#gridF4Colores_PuntoDeVenta :input:first').attr('tabindex', '1000000');
        $('#gridF4Colores_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');
        $('#gridF4Colores_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroDescrColorPV_');


        $('#txtFiltroCodigoColorPV_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrColorPV_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Colores_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Colores_PuntoDeVenta tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrColorPV_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoColorPV_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4Colores_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Colores_PuntoDeVenta tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoColorPV_').focus(function () {
            $('#gridF4Colores_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrColorPV_').focus(function () {
            $('#gridF4Colores_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4Colores_PuntoDeVenta').dxDataGrid("instance").clearFilter();


    }
}

function PuntoDeVenta_AbrirModalDocumentoSaldosLotes(control, tipo) {
    //Asignamos el nombre del control que esta solicitando la busqueda del producto
    documento_idControlProducto_PuntoVenta = control;

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    if (event.keyCode == "116" || tipo == "Boton") {

        abrirModalNew("modal_F5_SaldosLotesPuntoDeVenta");

        $("#gridF5SaldosLotes_PuntoDeVenta").dxDataGrid({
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

        var txtconId = $('#txtFiltroCodigo_F5SaldosLotePV');
        if (txtconId.length == 0) {
            $('#gridF5SaldosLotes_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigo_F5SaldosLotePV');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF5SaldosLotes_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoSaldosLotePV_');
        $('#gridF5SaldosLotes_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroFechaSaldosLotePV_');
        $('#txtFiltroCodigoSaldosLotePV_').focus();

        $('#gridF5SaldosLotes_PuntoDeVenta :input:first').attr('tabindex', '1000000');
        $('#gridF5SaldosLotes_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');


        $('#txtFiltroCodigoSaldosLotePV_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroFechaSaldosLotePV_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF5SaldosLotes_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF5SaldosLotes_PuntoDeVenta tr:eq(2)').focus();
            }
        });
        $('#txtFiltroFechaSaldosLotePV_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoSaldosLotePV_').focus();
            } if (event.keyCode == 40) {
                $('#gridF5SaldosLotes_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF5SaldosLotes_PuntoDeVenta tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoSaldosLotePV_').focus(function () {
            $('#gridF5SaldosLotes_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroFechaSaldosLotePV_').focus(function () {
            $('#gridF5SaldosLotes_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF5SaldosLotes_PuntoDeVenta').dxDataGrid("instance").clearFilter();

    }
}

function PuntoDeVenta_AbrirModalDocumentoSucursales(control, tipo) {

    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModalNew("PuntoDeVenta_modal_F4_Sucursales");

        $("#gridF4Sucursales_PuntoDeVenta").dxDataGrid({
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

            ]
        });

        //Envio el foco al filtro de busqueda
        $('#txtFiltroCodigoPuntoDeVenta_F4Sucursales').val("");

        var txtconId = $('#txtFiltroCodigoPuntoDeVenta_F4Sucursales');
        if (txtconId.length == 0) {
            $('#gridF4Sucursales_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoPuntoDeVenta_F4Sucursales');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4Sucursales_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoSucursalPV_');
        $('#gridF4Sucursales_PuntoDeVenta :input:first').attr('tabindex', '1000000');
        $('#gridF4Sucursales_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');
        $('#gridF4Sucursales_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroDescrSucursalPV_');


        $('#txtFiltroCodigoSucursalPV_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrSucursalPV_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Sucursales_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Sucursales_PuntoDeVenta tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrSucursalPV_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoSucursalPV_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4Sucursales_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Sucursales_PuntoDeVenta tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoSucursalPV_').focus(function () {
            $('#gridF4Sucursales_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrSucursalPV_').focus(function () {
            $('#gridF4Sucursales_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4Sucursales_PuntoDeVenta').dxDataGrid("instance").clearFilter();


    }
}

function PuntoDeVenta_AbrirModalDocumentoCcosto(control, tipo) {

    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModalNew("PuntoDeVenta_modal_F4_Ccosto");

        $("#gridF4Ccosto_PuntoDeVenta").dxDataGrid({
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
            ]
        });

        //Envio el foco al filtro de busqueda
        $('#txtFiltroCodigoPuntoDeVenta_F4Ccosto').val("");

        var txtconId = $('#txtFiltroCodigoPuntoDeVenta_F4Ccosto');
        if (txtconId.length == 0) {
            $('#gridF4Ccosto_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoPuntoDeVenta_F4Ccosto');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4Ccosto_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoCcostoPV_');
        $('#gridF4Ccosto_PuntoDeVenta :input:first').attr('tabindex', '1000000');
        $('#gridF4Ccosto_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');
        $('#gridF4Ccosto_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroDescrCcostoPV_');


        $('#txtFiltroCodigoCcostoPV_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrCcostoPV_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Ccosto_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Ccosto_PuntoDeVenta tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrCcostoPV_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoCcostoPV_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4Ccosto_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Ccosto_PuntoDeVenta tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoCcostoPV_').focus(function () {
            $('#gridF4Ccosto_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrCcostoPV_').focus(function () {
            $('#gridF4Ccosto_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4Ccosto_PuntoDeVenta').dxDataGrid("instance").clearFilter();


    }
}

function PuntoDeVenta_AbrirModalDocumentoSubCcosto(control, tipo) {

    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModalNew("PuntoDeVenta_modal_F4_SubCcosto");

        $("#gridF4SubCcosto_PuntoDeVenta").dxDataGrid({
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
            ]
        });

        //Envio el foco al filtro de busqueda
        $('#txtFiltroCodigoPuntoDeVenta_F4SubCcosto').val("");

        var txtconId = $('#txtFiltroCodigoPuntoDeVenta_F4SubCcosto');
        if (txtconId.length == 0) {
            $('#gridF4SubCcosto_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoPuntoDeVenta_F4SubCcosto');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4SubCcosto_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoSubCcostoPV_');
        $('#gridF4SubCcosto_PuntoDeVenta :input:first').attr('tabindex', '1000000');
        $('#gridF4SubCcosto_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');
        $('#gridF4SubCcosto_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroDescrSubCcostoPV_');


        $('#txtFiltroCodigoSubCcostoPV_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrSubCcostoPV_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4SubCcosto_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4SubCcosto_PuntoDeVenta tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrSubCcostoPV_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoSubCcostoPV_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4SubCcosto_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4SubCcosto_PuntoDeVenta tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoSubCcostoPV_').focus(function () {
            $('#gridF4SubCcosto_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrSubCcostoPV_').focus(function () {
            $('#gridF4SubCcosto_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4SubCcosto_PuntoDeVenta').dxDataGrid("instance").clearFilter();


    }
}

function PuntoDeVenta_AbrirModalDocumentoFormaPagos(control, tipo) {

    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModalNew2("modal_F4_FormaPago_PuntoDeVenta");

        $("#gridF4Bancos_PuntoDeVenta").dxDataGrid({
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

        $("#gridF4FormaPagos_PuntoDeVenta").dxDataGrid({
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

        //Envio el foco al filtro de busqueda
        $('#txtFiltroCodigoPuntoDeVenta_F4FormaPagos').val("");

        var txtconId = $('#txtFiltroCodigoPuntoDeVenta_F4FormaPagos');
        if (txtconId.length == 0) {
            $('#gridF4FormaPagos_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoPuntoDeVenta_F4FormaPagos');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4FormaPagos_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoFormaPagosPV_');
        $('#gridF4FormaPagos_PuntoDeVenta :input:first').attr('tabindex', '1000000');
        $('#gridF4FormaPagos_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');
        $('#gridF4FormaPagos_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroDescrFormaPagosPV_');


        $('#txtFiltroCodigoFormaPagosPV_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrFormaPagosPV_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4FormaPagos_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4FormaPagos_PuntoDeVenta tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrFormaPagosPV_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoFormaPagosPV_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4FormaPagos_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4FormaPagos_PuntoDeVenta tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoFormaPagosPV_').focus(function () {
            $('#gridF4FormaPagos_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrFormaPagosPV_').focus(function () {
            $('#gridF4FormaPagos_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4FormaPagos_PuntoDeVenta').dxDataGrid("instance").clearFilter();


    }
}

function PuntoDeVenta_AbrirModalDocumentoBancos(control, tipo) {

    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModalNew2("modal_F4_Banco_PuntoDeVenta");

        //Envio el foco al filtro de busqueda
        $('#txtFiltroCodigoPuntoDeVenta_F4Bancos').val("");

        var txtconId = $('#txtFiltroCodigoPuntoDeVenta_F4Bancos');
        if (txtconId.length == 0) {
            $('#gridF4Bancos_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoPuntoDeVenta_F4Bancos');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4Bancos_PuntoDeVenta :input:first').attr('id', 'txtFiltroCodigoBancosPV_');
        $('#gridF4Bancos_PuntoDeVenta :input:first').attr('tabindex', '1000000');
        $('#gridF4Bancos_PuntoDeVenta :input:eq(1)').attr('tabindex', '1000001');
        $('#gridF4Bancos_PuntoDeVenta :input:eq(1)').attr('id', 'txtFiltroDescrBancosPV_');


        $('#txtFiltroCodigoBancosPV_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescrBancosPV_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4Bancos_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Bancos_PuntoDeVenta tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescrBancosPV_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigoBancosPV_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4Bancos_PuntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4Bancos_PuntoDeVenta tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigoBancosPV_').focus(function () {
            $('#gridF4Bancos_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescrBancosPV_').focus(function () {
            $('#gridF4Bancos_PuntoDeVenta').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4Bancos_PuntoDeVenta').dxDataGrid("instance").clearFilter();


    }
}
//************Validaciones
//Tecla Enter Producto
function ValidarCodigo_PuntoVenta(indice, Producto) {
    documento_idControlProducto_PuntoVenta = indice;
    if (Producto != undefined && Producto != "" && Producto != null) {
        return Obtener_F4_Producto_PuntoVenta(Producto);
    }
}

function ValidarCodigoLote_PuntoDeVenta(indice) {
    documento_idControlProducto_PuntoVenta = indice;
    var Lote = $('#txtPuntoDeVenta_Detalle_Lote_cursor_1').val();
    if (Lote != undefined && Lote != "") {
        return PuntoDeVenta_Obtener_F4_Lote(Lote);
    }
}

function ValidarCodigoTalla_PuntoDeVenta(indice) {
    documento_idControlProducto_PuntoVenta = indice;
    var Talla = $('#txtPuntoDeVenta_Detalle_Talla_cursor_1').val();
    if (Talla != undefined && Talla != "") {
        PuntoDeVenta_Obtener_F4_Talla(Talla);
    }
}

function ValidarCodigoColor_PuntoDeVenta(indice) {
    documento_idControlProducto_PuntoVenta = indice;
    var Color = $('#txtPuntoDeVenta_Detalle_Color_cursor_1').val();
    if (Color != undefined && Color != "") {
        PuntoDeVenta_Obtener_F4_Color(Color);
    }
}

function ValidarCodigoSucursal_PuntoDeVenta(indice) {
    var Sucursal = $('#txtPuntoDeVenta_Detalle_Sucursales_cursor_1').val();
    if (Sucursal != undefined && Sucursal != "") {
        PuntoDeVenta_Obtener_F4_Sucursales(Sucursal);
    }
}

function ValidarCodigoCcosto_PuntoDeVenta(indice) {
    var Ccosto = $('#txtPuntoDeVenta_Detalle_Ccosto_cursor_1').val();
    if (Ccosto != undefined && Ccosto != "") {
        PuntoDeVenta_Obtener_F4_Ccosto(Ccosto);
    }
}

function ValidarCodigoSubCcosto_PuntoDeVenta(indice) {
    var SubCcosto = $('#txtPuntoDeVenta_Detalle_SubCcosto_cursor_1').val();
    if (SubCcosto != undefined && SubCcosto != "") {
        PuntoDeVenta_Obtener_F4_SubCcosto(SubCcosto);
    }
}

function ValidarFormaPago_PuntoDeVenta() {
    index_pago = indice
    var FormaPago = $('#txtPuntoDeVentaPagoPos_Detalle_FPago_cursor_1').val();
    if (FormaPago != undefined && FormaPago != "") {
        PuntoDeVenta_Obtener_F4_FormaPago(FormaPago)
    }
}

function ValidarBanco_PuntoDeVenta() {
    index_pago = indice
    var Banco = $('#txtPuntoDeVentaPagoPos_Detalle_Banco_cursor_1').val();
    if (Banco != undefined && Banco != "") {
        PuntoDeVenta_Obtener_F4_Banco(Banco)
    }
}

function PuntoDeVenta_TeclaEnterTerceroTipoPersona() {
    angular.element('#PuntoDeVentaController').scope().PuntoDeVenta_TeclaEnterTerceroTipoPersonaCtrl(Datos_Tercero_TipoPersona_PV);
}

function Detalle_Pendiente_Por_Actualizar_PuntoVenta(index) {
    $("#txtPuntoDeVenta_Detalle_Boton_" + index).show();
    $("#txtPuntoDeVenta_Detalle_Boton_" + index).dxButton({ accessKey: "si" });
    //$("#txtPuntoDeVenta_Detalle_Boton_" + index).dxButton({ visible: true });
}

function Detalle_Documento_actualizado_PuntoVenta(index) {
    $("#txtPuntoDeVenta_Detalle_Boton_" + index).hide();
    $("#txtPuntoDeVenta_Detalle_Boton_" + index).dxButton({ accessKey: "no" });
    //$("#txtPuntoDeVenta_Detalle_Boton_" + index).dxButton({ visible: false });
}

var datos_totales_manuales = [
    { Codigo: 0, Descripcion: 'A', },
    { Codigo: 1, Descripcion: 'M', },
    { Codigo: 2, Descripcion: 'NB', },
];

const EstadoCaja_items_all = [
    { key: "ventas", text: "Ventas", icon: "cart" },
    { key: "devs", text: "Devoluciones", icon: "repeat" },
    { key: "rec", text: "Recaudos", icon: "money" },
    { key: "egre", text: "Egresos", icon: "undo" }
];

/**
 * Funciones para configurar listas en la vista Punto de Venta
 */
// GENERAL
// Lista Transacciones
function Set_PuntoDeVenta_Transaccion(IntTransaccion) {
    $('#PuntoDeVenta_Transaccion').dxLookup({ value: IntTransaccion });
}
function Actualiza_TabIndex_PuntoDeVenta_Transaccion(index) {
    $("#PuntoDeVenta_Transaccion").dxLookup({ tabIndex: index });
}

// Lista Terceros
function Desbloquear_PuntoDeVenta_Tercero() {
    $('#PuntoDeVenta_Tercero').dxLookup({ disabled: false, visible: true });
}
function Bloquear_PuntoDeVenta_Tercero() {
    $('#PuntoDeVenta_Tercero').dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_PuntoDeVenta_Tercero(index) {
    $("#PuntoDeVenta_Tercero").dxLookup({ tabIndex: index });
}
function Set_PuntoDeVenta_Tercero(Tercero) {
    $('#PuntoDeVenta_Tercero').dxLookup({ value: Tercero });
}

// Lista Vendedores
function Desbloquear_PuntoDeVenta_Vendedor() {
    $("#PuntoDeVenta_Vendedor").dxLookup({ disabled: false, visible: true });
}
function Bloquear_PuntoDeVenta_Vendedor() {
    $("#PuntoDeVenta_Vendedor").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_PuntoDeVenta_Vendedor(index) {
    $("#PuntoDeVenta_Vendedor").dxLookup({ tabIndex: index });
}
function Set_PuntoDeVenta_Vendedor(Vendedor) {
    $("#PuntoDeVenta_Vendedor").dxLookup({ value: Vendedor });
}

// Lista Bodegas
function Desbloquear_PuntoDeVenta_Bodega() {
    $("#PuntoDeVenta_Bodega").dxLookup({ disabled: false, visible: true });
}
function Bloquear_PuntoDeVenta_Bodega() {
    $("#PuntoDeVenta_Bodega").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_PuntoDeVenta_Bodega(index) {
    $("#PuntoDeVenta_Bodega").dxLookup({ tabIndex: index });
}
function Set_PuntoDeVenta_Bodega(Bodega) {
    $("#PuntoDeVenta_Bodega").dxLookup({ value: Bodega });
}

//Lista Parametro 1 Doc
function Desbloquear_PuntoDeVenta_Parametro1Doc() {
    $("#PuntoDeVenta_Parametro1").dxLookup({ disabled: false, visible: true });
}
function Bloquear_PuntoDeVenta_Parametro1Doc() {
    $("#PuntoDeVenta_Parametro1").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_PuntoDeVenta_Parametro1Doc(index) {
    $("#PuntoDeVenta_Parametro1").dxLookup({ tabIndex: index });
}
function Set_PuntoDeVenta_Parametro1Doc(Parametro) {
    $("#PuntoDeVenta_Parametro1").dxLookup({ value: Parametro });
}


// Lista BodegasD
function Desbloquear_PuntoDeVenta_Bodega_D() {
    $("#PuntoDeVenta_Bodega_D").dxLookup({ disabled: false, visible: true });
}
function Bloquear_PuntoDeVenta_Bodega_D() {
    $("#PuntoDeVenta_Bodega_D").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_PuntoDeVenta_Bodega_D(index) {
    $("#PuntoDeVenta_Bodega_D").dxLookup({ tabIndex: index });
}
function Set_PuntoDeVenta_Bodega_D(BodegaD) {
    $("#PuntoDeVenta_Bodega_D").dxLookup({ value: BodegaD });
}

// Documento de referencia
function mostrar_documento_referencia_PuntoVenta(habilitar_doc_referencia) {
    $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: habilitar_doc_referencia, visible: !habilitar_doc_referencia });
}

// Fecha de vencimiento
function mostrar_documento_fecha_vence_PuntoVenta(mostrar_fecha_vence) {
    $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ visible: mostrar_fecha_vence });
}

// Lista Transacciones Referencia
function Desbloquear_PuntoDeVenta_transaccion_ref() {
    $("#PuntoDeVenta_transaccion_ref").dxLookup({ disabled: false, visible: true });
}
function Bloquear_PuntoDeVenta_transaccion_ref() {
    $("#PuntoDeVenta_transaccion_ref").dxLookup({ disabled: true, visible: false });
}

function Actualiza_TabIndex_PuntoDeVenta_transaccion_ref(index) {
    $("#PuntoDeVenta_transaccion_ref").dxLookup({ tabIndex: index });
}
function Set_PuntoDeVenta_transaccion_ref(transaccion_ref) {
    $("#PuntoDeVenta_transaccion_ref").dxLookup({ value: transaccion_ref });
}

// Descuento
function mostrar_documento_descuento_PuntoVenta(mostrar_descuento) {
    $("#PuntoDeVenta_Descuento").dxNumberBox({ disabled: mostrar_descuento, visible: !mostrar_descuento });
}

// Lista Clases
function Desbloquear_Documento_CboDocumentoClase_PuntoVenta() {
    $("#Documento_CboDocumentoClase").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_CboDocumentoClase_PuntoVenta() {
    $("#Documento_CboDocumentoClase").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_CboDocumentoClase_PuntoVenta(index) {
    $("#Documento_CboDocumentoClase").dxLookup({ tabIndex: index });
}
function Set_Documento_CboDocumentoClase_PuntoVenta(clase) {
    $("#Documento_CboDocumentoClase").dxLookup({ value: clase });
}

// Fecha
function mostrar_documento_fecha_PuntoVenta(habilitar_fecha_doc) {
    $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({ disabled: habilitar_fecha_doc, visible: !habilitar_fecha_doc, });
}

// Lista Formas de pago
function Desbloquear_PuntoDeVenta_FormasPagoDIAN() {
    $("#PuntoDeVenta_FormasPagoDIAN").dxLookup({ disabled: false, visible: true });
}
function Bloquear_PuntoDeVenta_FormasPagoDIAN() {
    $("#PuntoDeVenta_FormasPagoDIAN").dxLookup({ disabled: true, visible: false }).dxValidator({ validationRules: [] });
}
function Actualiza_TabIndex_PuntoDeVenta_FormasPagoDIAN(index) {
    $("#PuntoDeVenta_FormasPagoDIAN").dxLookup({ tabIndex: index });
}
function Set_PuntoDeVenta_FormasPagoDIAN(FormaPagoDIAN) {
    $("#PuntoDeVenta_FormasPagoDIAN").dxLookup({ value: FormaPagoDIAN });
}

// Plazo
function mostrar_documento_plazo_PuntoVenta(mostrar_plazo) {
    $("#txtDocumento_Plazo").dxNumberBox({ disabled: mostrar_plazo, visible: !mostrar_plazo });
}

// Cartera
function mostrar_cartera_PuntoVenta(deshabilitar) {
    //$("#PuntoDeVenta_Cartera").dxCheckBox({ disabled: mostrar_cartera, visible: !mostrar_cartera });
    $("#PuntoDeVenta_Cartera").dxCheckBox({ disabled: deshabilitar, tabIndex: -1 });
}

// UBICACIÓN
// Lista Sucursales
function Desbloquear_Documento_Sucursal_PuntoVenta() {
    $("#Documento_Sucursal").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_Sucursal_PuntoVenta() {
    $("#Documento_Sucursal").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_Sucursal_PuntoVenta(index) {
    $("#Documento_Sucursal").dxLookup({ tabIndex: index });
}
function Set_Documento_Sucursal_PuntoVenta(Sucursal) {
    $("#Documento_Sucursal").dxLookup({ value: Sucursal });
}

// Lista Centros de Costo
function Desbloquear_Documento_Ccosto_PuntoVenta() {
    $("#Documento_Ccosto").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_Ccosto_PuntoVenta() {
    $("#Documento_Ccosto").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_Ccosto_PuntoVenta(index) {
    $("#Documento_Ccosto").dxLookup({ tabIndex: index });
}
function Set_Documento_Ccosto_PuntoVenta(Ccosto) {
    $("#Documento_Ccosto").dxLookup({ value: Ccosto });
}

// Lista Subcentros de Costo
function Desbloquear_Documento_SubCcosto_PuntoVenta() {
    $("#Documento_SubCcosto").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_SubCcosto_PuntoVenta() {
    $("#Documento_SubCcosto").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_SubCcosto_PuntoVenta(index) {
    $("#Documento_SubCcosto").dxLookup({ tabIndex: index });
}
function Set_Documento_SubCcosto_PuntoVenta(SubCcosto) {
    $("#Documento_SubCcosto").dxLookup({ value: SubCcosto });
}

// Lista Monedas
function Desbloquear_Documento_Moneda_PuntoVenta() {
    $("#Documento_Moneda").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_Moneda_PuntoVenta() {
    $("#Documento_Moneda").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_Moneda_PuntoVenta(index) {
    $("#Documento_Moneda").dxLookup({ tabIndex: index });
}
function Set_Documento_Moneda_PuntoVenta(Moneda) {
    $("#Documento_Moneda").dxLookup({ value: Moneda });
}

// Lista Notas DIAN
function Desbloquear_Documento_NotasDIAN_PuntoVenta() {
    $("#PuntoDeVenta_NotasDIAN").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_NotasDIAN_PuntoVenta() {
    $("#PuntoDeVenta_NotasDIAN").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_NotasDIAN_PuntoVenta(index) {
    $("#PuntoDeVenta_NotasDIAN").dxLookup({ tabIndex: index });
}
function Set_Documento_NotasDIAN_PuntoVenta(NotasDIAN) {
    $("#PuntoDeVenta_NotasDIAN").dxLookup({ value: NotasDIAN.toString() });
}
function Actualiza_Maestro_Documento_NotasDIAN_PuntoVenta(listaNotasDIAN) {
    $("#PuntoDeVenta_NotasDIAN").dxLookup({ dataSource: listaNotasDIAN });
}

// Referencia 1
function mostrar_documento_referencia1_PuntoVenta(mostrar_referencia_1) {
    $("#txtDocumento_Referencia1").dxTextBox({ disabled: mostrar_referencia_1, visible: !mostrar_referencia_1 });
}

// Lista Pedidos
function Desbloquear_Documento_Pedido_PuntoVenta() {
    $("#Documento_Pedido").dxLookup({ disabled: false, visible: true });
    //$("#Documento_Pedido").dxLookup({ disabled: false });
}
function Bloquear_Documento_Pedido_PuntoVenta() {
    $("#Documento_Pedido").dxLookup({ disabled: true, visible: false });
    //$("#Documento_Pedido").dxLookup({ disabled: true });
}
function Actualiza_TabIndex_Documento_Pedido_PuntoVenta(index) {
    $("#Documento_Pedido").dxLookup({ tabIndex: index });
}
function Set_Documento_Pedido_PuntoVenta(Pedido) {
    $("#Documento_Pedido").dxLookup({ value: Pedido });
}
function Actualiza_Maestro_Documento_Pedido_PuntoVenta(listaPedidos) {
    $("#Documento_Pedido").dxLookup({ dataSource: listaPedidos });
}

// Lista Conceptos documento adicional
function Desbloquear_Documento_Cpto_Doc_Adicional_PuntoVenta() {
    $("#Documento_Cpto_Doc_Adicional").dxLookup({ disabled: false, visible: true });
}
function Bloquear_Documento_Cpto_Doc_Adicional_PuntoVenta() {
    $("#Documento_Cpto_Doc_Adicional").dxLookup({ disabled: true, visible: false });
}
function Actualiza_TabIndex_Documento_Cpto_Doc_Adicional_PuntoVenta(index) {
    $("#Documento_Cpto_Doc_Adicional").dxLookup({ tabIndex: index });
}
function Set_Documento_Cpto_Doc_Adicional_PuntoVenta(ConceptoDocAdicional) {
    $("#Documento_Cpto_Doc_Adicional").dxLookup({ value: ConceptoDocAdicional });
}
//function Actualiza_Maestro_Documento_Cpto_Doc_Adicional(listaConceptos) {
//    $("#Documento_Cpto_Doc_Adicional").dxLookup({ dataSource: listaConceptos });
//}

// Fecha 1
function mostrar_documento_fecha1_PuntoVenta(mostrar_fecha1) {
    $("#txtDocumento_Fecha1").dxDateBox({ disabled: mostrar_fecha1, visible: !mostrar_fecha1 });
}

// Fecha 2
function mostrar_documento_fecha2_PuntoVenta(mostrar_fecha2) {
    $("#txtDocumento_Fecha2").dxDateBox({ disabled: mostrar_fecha2, visible: !mostrar_fecha2 });
}

// Fecha 3
function mostrar_documento_fecha3_PuntoVenta(mostrar_fecha3) {
    $("#txtDocumento_Fecha3").dxDateBox({ disabled: mostrar_fecha3, visible: !mostrar_fecha3 });
}

// Fecha 4
function mostrar_documento_fecha4_PuntoVenta(mostrar_fecha4) {
    $("#txtDocumento_Fecha4").dxDateBox({ disabled: mostrar_fecha4, visible: !mostrar_fecha4 });
}

/**
 * Modal Cargar Pedidos
 */
// Transacción pedido
function Set_Documento_Transaccion_Pedido_PuntoVenta(transaccion) {
    $("#Documento_Transaccion_Pedido").dxLookup({ value: transaccion });
}

function PuntoDeVenta_IrElegirCaja() {
    // Cerrar modal
    $("#modal_SeleccionarCaja").show();

    // Abrir Punto de venta
    $("#frmPuntoDeVenta").hide();
}

/**
 * FullScreen
 */

function ajustarAlturaGridPorModoPantalla() {
    const alturaPantalla = screen.height;
    const alturaVentana = window.innerHeight;
    const diferencia = Math.abs(alturaPantalla - alturaVentana);

    const estaEnPantallaCompleta = (
        !!document.fullscreenElement || diferencia <= 5
    );

    const porcentajeVH = estaEnPantallaCompleta ? 80 : 40;
    const alturaCalculada = window.innerHeight * (porcentajeVH / 100);

    $('#PuntoDeVenta_GridProductosConsulta .dx-datagrid-rowsview').css('max-height', `${alturaCalculada}px`);
}

function abrirPantallaCompleta(elementoHtml) {
    $('#hgiBadgePDV').show();
    // Ocultar topbar
    $("#divpanelmaster").hide();

    // Ocultar menú de navegación
    $(".navbar.navbar-expand-md.navbar-light").hide();

    // Mostrar botón Abrir pantalla completa
    $("#PuntoDeVenta_BtnEntrarFullPantalla").dxButton({ visible: false });

    // Ocultar botón Salir pantalla completa
    $("#PuntoDeVenta_BtnSalirFullPantalla").dxButton({ visible: true });

    // Abrir pantalla completa
    if (elementoHtml.requestFullscreen) {
        elementoHtml.requestFullscreen();
    } else if (elementoHtml.webkitRequestFullscreen) { /* Safari */
        elementoHtml.webkitRequestFullscreen();
    } else if (elementoHtml.msRequestFullscreen) { /* IE11 */
        elementoHtml.msRequestFullscreen();
    }

    ajustarAlturaGridPorModoPantalla();
}

function salirPantallaCompleta() {
    $('#hgiBadgePDV').hide();
    // Mostrar topbar
    $("#divpanelmaster").show();

    // Mostrar menú de navegación
    $(".navbar.navbar-expand-md.navbar-light").show();

    // Mostrar botón Abrir pantalla completa
    $("#PuntoDeVenta_BtnEntrarFullPantalla").dxButton({ visible: true });

    // Ocultar botón Salir pantalla completa
    $("#PuntoDeVenta_BtnSalirFullPantalla").dxButton({ visible: false });

    // Cerrar pantalla completa
    try {
        if (document.exitFullscreen) {
            if (document.fullscreen) {
                document.exitFullscreen();
            }
        } else if (document.webkitExitFullscreen) { /* Safari */
            document.webkitExitFullscreen();
        } else if (document.msExitFullscreen) { /* IE11 */
            document.msExitFullscreen();
        }
    } catch (e) { }

    ajustarAlturaGridPorModoPantalla();
}

document.addEventListener('keyup', e => {
    const teclaPresionada = e.key;

    if (teclaPresionada === 'F11') {
        toggleFullScreenMode();
    }
}, false);

function toggleFullScreenMode() {

    if (document.fullscreenElement == null) {

        if (document.querySelector('[ng-controller="PuntoDeVentaController"]')) {

            $("#divpanelmaster").show();
            $(".navbar.navbar-expand-md.navbar-light").show();
            $("#PuntoDeVenta_BtnEntrarFullPantalla").dxButton({ visible: true });
            $("#PuntoDeVenta_BtnSalirFullPantalla").dxButton({ visible: false });
        }
    } else {
        return;
    }

    ajustarAlturaGridPorModoPantalla();

}

document.addEventListener("fullscreenchange", toggleFullScreenMode, false);
document.addEventListener("webkitfullscreenchange", toggleFullScreenMode, false);
document.addEventListener("mozfullscreenchange", toggleFullScreenMode, false);

function ActualizarFormasPago(resp) {
    var efectivo_EnCaja = Number(resp.Datos.EfectivoCierre) + Number(resp.Datos.IntBase);
    const formasPago = [
        { clase: ".cerrarcaja-info__Efectivo", valor: efectivo_EnCaja },
        { clase: ".cerrarcaja-info__Transferencia", valor: resp.Datos.TranferenciaCierre },
        { clase: ".cerrarcaja-info__Tarjeta", valor: resp.Datos.TarjetaCierre },
        { clase: ".cerrarcaja-info__Vale", valor: resp.Datos.ValeCierre },
        { clase: ".cerrarcaja-info__Cheque", valor: resp.Datos.ChequeCierre },
        { clase: ".cerrarcaja-info__Consignacion", valor: resp.Datos.ConsignacionCierre },
        { clase: ".cerrarcaja-info__Domicilios", valor: resp.Datos.DomiciliosCierre },
        { clase: ".cerrarcaja-info__Bono", valor: resp.Datos.BonoCierre },
        { clase: ".cerrarcaja-info__VentaCredito", valor: resp.Datos.VentaCreditoCierre },
        { clase: ".cerrarcaja-info__Devoluciones", valor: resp.Datos.DevolucionesCierre },
        { clase: ".cerrarcaja-info__Otros", valor: resp.Datos.OtrosCierre }
    ];

    // Recorre todas las formas de pago
    formasPago.forEach(fp => {
        const elemento = $(fp.clase);
        const fila = elemento.closest(".cerrarcaja-info__fila");

        // Asigna el valor formateado
        elemento.text('$ ' + FormatoHgi.monto(fp.valor, ptro_gen_valor_decimales));

        // Muestra u oculta según el valor
        if (Number(fp.valor) === 0) {
            fila.hide(); // Oculta la fila completa
        } else {
            fila.show(); // La muestra si tiene valor
        }
    });
}

window.addEventListener('resize', () => {
    ajustarAlturaGridPorModoPantalla();
});
