//variables globales del documento
var txt_hgi_PuntoDeVenta_Transaccion;
var txt_hgi_PuntoDeVenta_Tercero;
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
var txt_hgi_Documento_idSeguridad = "";
var txt_hgi_Documento_fecha = new Date().toDateString();
var txt_hgi_DocRef = "0";
var txt_hgi_PuntoDeVenta_Documento = "";
var txt_hgi_Documento_Plazo = "0";
var txt_hgi_Documento_Descuento = "0";
var txt_hgi_Documento_fecha_vence = new Date().toDateString();
var txt_hgi_Documento_fecha1 = new Date().toDateString();
var txt_hgi_Documento_fecha2 = new Date().toDateString();
var txt_hgi_Documento_fecha3 = new Date().toDateString();
var txt_hgi_Documento_fecha4 = new Date().toDateString();
var txt_hgi_documento_observaciones = "";
var txt_hgi_documento_totales_manuales = 0;
var txt_hgi_PuntoDeVenta_Vendedor = "0";

var configuracion_transaccion_puntoventa = {
    configuracion_transaccion_puntoventa: 0,
    fecha_inicial_periodo: txt_hgi_Documento_fecha,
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
    crea_encabezado_doc: 0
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
    }]
};

var guardando_doc_pago_en_proceso = false;
var valor_cambio = 0;
var valor_recibido = 0;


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
        "IntCantidad": 0,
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
var tipoIdentificacion_defecto = 0;
var tipoPersona_defecto = "1";
var regimenVentas_defecto = 1;
var emailFE_tercero_defecto = '';
var emailFE_tercero_requerido_defecto = false;
var direccion_tercero_defecto = '';
var direccion_tercero_requerido_defecto = false;
var telefono_tercero_defecto = 0;
var telefono_tercero_requerido_defecto = false;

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
    Datos_Tercero_EmailFE_PV;

var GrupoValidarTerceroPV = "GrupoValidarTerceroPV";

// Controlador de gestión de Punto de venta
app.controller('PuntoDeVentaController', function PuntoDeVentaController($scope, $routeParams, $rootScope, $location, SrvComboTabla, SrvDocumentos, SrvTransacciones, SrvUsuarios, SrvUsuariosPerfil, SrvConceptosNotasDIAN, SrvConceptosDocAdicionalDIAN, SrvDocumentosElectronicos, SrvProductos, SrvTerceros, SrvCajas, SrvParametrosGenerales, SrvFormasPago, SrvMovimientosCaja, SrvOpcionesPorUsuario, SrvDenominaciones, SrvDetalleMovCaja, SrvDetalleMovCaja1, SrvListaGenerica) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $("#summary_Terceros_PV").dxValidationSummary({
        validationGroup: GrupoValidarTerceroPV
    });

    var Lista_FormasPago = [];
    var Lista_Bancos = [];
    var listaDenominaciones = [];
    var ListaTransacciones = [];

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
    tipoIdentificacion_defecto = Valores_Defecto.StrTipoId;
    emailFE_tercero_defecto = Valores_Defecto.StrTerMailDef;
    emailFE_tercero_requerido_defecto = Valores_Defecto.IntTerMailDef;
    direccion_tercero_defecto = Valores_Defecto.StrTerDireccionDef;
    direccion_tercero_requerido_defecto = Valores_Defecto.IntTerDireccionDef;
    telefono_tercero_defecto = Valores_Defecto.StrTerTelefonoDef;
    telefono_tercero_requerido_defecto = Valores_Defecto.IntTerTelefonoDef;
    //Termina valores defecto parametros generales ****

    //SrvParametrosGenerales.Obtener().then(function (resp) {
    //    detalle_pagoPos_en_blanco.pago.IntForPago = resp.Datos.TblFormasDePAgoDef;
    //    crea_maestro_doc = resp.Datos.IntCreaMaestroPV;
    //    tipoIdentificacion_defecto = resp.Datos.StrTipoId;
    //    if (resp.Datos.TblFormasDePAgoDef) {
    //        SrvFormasPago.ConsultarPorCodigo(resp.Datos.TblFormasDePAgoDef).then(function (data) {
    //            bancoForPagoDef = data.Datos.StrIdBancoFPago;
    //        });
    //    } else {
    //        bancoForPagoDef = 0;
    //    }
    //});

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
            // Consulta todas las cajas disponibles (Activas y abiertas)
            //puntoDeVenta_listaCajas = CargarListaLookup("/api/Cajas/ConsultarNew?valida_permiso=false", "modalPuntoDeVenta_Caja", "Lista de cajas", "StrIdCaja", "StrDescripcion", PuntoDeVenta_TabIndex);
            $('#modalPuntoDeVenta_Caja').dxLookup({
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
                    Datos_PuntoDeVenta_StrIdCaja = data[0].StrIdCaja;
                    $('#modal_SeleccionarCaja').hide();
                    // Ingresar a la caja
                    PuntoDeVenta_IrGestion();

                    // Enfocar campo Transacciones
                    PuntoDeVenta_Transaccion.focus();
                } else {
                    PuntoDeVenta_ModalSeleccionarCaja_Caja.focus();
                }
            });

            //Consultar permisos del usuario
            SrvOpcionesPorUsuario.ConsultarPorCodigo('2640212').then(function (resp) {
                permisosUsuario = resp;
                // Validar si se obtuvieron permisos del usuario
                if (permisosUsuario) {
                    // Validar si el usuario tiene permisos de Gestión sobre Movimientos de Caja
                    if (permisosUsuario[0].Gestion == true) {
                        $("#BtnPuntoDeVenta_EstadoCaja").dxButton({ visible: true });
                    } else {
                        $("#BtnPuntoDeVenta_EstadoCaja").dxButton({ visible: false });
                    }
                }
            });

            // Consultar cajas asignadas al usuario
            // puntoDeVenta_listaCajas = CargarListaLookup("/api/Cajas/ConsultarAsignado?valida_permiso=false", "modalPuntoDeVenta_Caja", "Lista de cajas", "StrIdCaja", "StrDescripcion", PuntoDeVenta_TabIndex);
            $('#modalPuntoDeVenta_Caja').dxLookup({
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
        tabIndex: PuntoDeVenta_TabIndex,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener ID caja
            Datos_PuntoDeVenta_StrIdCaja = e.value;

            // Obtener index
            var index = $("#modalPuntoDeVenta_Caja").dxLookup("instance").option().tabIndex;

            // Validar si el campo está vacío = no han seleccionado una caja
            if (Datos_PuntoDeVenta_StrIdCaja === null || Datos_PuntoDeVenta_StrIdCaja === '') {
                // Enfocar caja del modal Seleccionar caja
                PuntoDeVenta_ModalSeleccionarCaja_Caja.focus();
            } else {
                // Obtener nombre caja
                Datos_PuntoDeVenta_StrDescripcionCaja = e.element.context.innerText;

                SrvCajas.ConsultarPorId(e.value).then(function (data) {
                    puntoDeVenta_turnoCaja = data.Datos.Intturno;
                    puntoDeVenta_valorTope = data.Datos.IntValorTope;
                    caja_permiteCierreSalgo = data.Datos.IntPermiteCierreSaldo;
                    valor_tope_retiro = data.Datos.IntTopeRetiro;
                    saldo_caja = data.Datos.IntSaldo;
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

    // Usuario
    //CargarListaLookup("/api/Usuarios/ConsultarNew?valida_permiso=false", "modalPuntoDeVenta_Usuario", "Usuarios", "StrIdUsuario", "StrNombre", PuntoDeVenta_TabIndex);
    //const PuntoDeVenta_ModalSeleccionarCaja_Usuario = $("#modalPuntoDeVenta_Usuario").dxLookup({
    //    //disabled: true,
    //    //readOnly: true,
    //    tabIndex: PuntoDeVenta_TabIndex + 1,
    //    value: Datos_PuntoDeVenta_StrIdUsuario,
    //    dropDownOptions: {
    //        hideOnOutsideClick: true,
    //        showTitle: true,
    //    },
    //    onValueChanged: function (e) {
    //        // Obtener valor del campo
    //        Datos_PuntoDeVenta_StrIdUsuario = e.value;

    //        // Obtener index del campo
    //        var index = $("#modalPuntoDeVenta_Usuario").dxLookup("instance").option().tabIndex;

    //        // Validar campo vacío
    //        if (Datos_PuntoDeVenta_StrIdUsuario == '' || Datos_PuntoDeVenta_StrIdUsuario == null) {
    //            // Enfocar Usuario                
    //            setTimeout(function () {
    //                PuntoDeVenta_ModalSeleccionarCaja_Usuario.focus();
    //            }, 1000);
    //        } else {
    //            // Enfocar siguiente campo			
    //            envia_foco_al_siguiente_campo(index);
    //        }
    //    },
    //}).dxValidator({
    //    validationGroup: validar_modalPuntoDeVenta,
    //    validationRules: [
    //        {
    //            type: 'required',
    //            message: 'Usuario requerido(a)'
    //        },
    //    ]
    //}).dxLookup('instance');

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
                ConsultarDetalleProductos_PuntoVenta("");

                // Enfocar campo Transacciones
                PuntoDeVenta_Transaccion.focus();
            }
        },
    });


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
                displayExpr: 'Descripcion',
                onValueChanged: function (e) {
                    // Obtener valor del campo
                    txt_hgi_PuntoDeVenta_Transaccion = e.value;

                    // Obtener index del campo
                    var indexCampo = $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().tabIndex;

                    // Validar si el campo está vacío
                    if (txt_hgi_PuntoDeVenta_Transaccion == undefined || txt_hgi_PuntoDeVenta_Transaccion == '') {
                        // Limpiar documento
                        $("#lblPuntoDeVenta_UltimoDocumento").text('');
                        Set_PuntoDeVenta_Transaccion('');
                        txt_hgi_PuntoDeVenta_Documento = "";
                        //$("#txtPuntoDeVenta_Documento").val('');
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

                        // Enfocar Transacciones
                        setTimeout(function () {
                            PuntoDeVenta_Transaccion.focus();
                        }, 1000);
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
        //tabIndex: PuntoDeVenta_TabIndex + 4,
        label: 'Documento',
        //step: 1,
        //showSpinButtons: true,
        //showClearButton: true,
        inputAttr: {
            'aria-label': 'Documento',
            style: "font-weight: bold; font-size: 14Px;",
        },
        buttons: [{
            name: 'txtPuntoDeVenta_DocumentoNew',
            location: 'after',
            options: {
                //text: 'Enter',
                icon: 'todo',
                //stylingMode: 'text',
                width: 32,
                elementAttr: {
                    class: 'txtPuntoDeVenta_DocumentoNew_Class',
                    style: "background-color: #ededed;border-color: #ededed;margin-right: 3px;",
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
        }],
        format: '#',
        onInput: function (data) {
            // Obtener valor del campo
            txt_hgi_PuntoDeVenta_Documento = data.value;

            // Desactivar botones de acción del documento si el campo está vacío
            if (txt_hgi_Documento_idSeguridad != "" && txt_hgi_Documento_idSeguridad != undefined) {
                console.log("bloquea 1")

                $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({ disabled: true });
                $("#PuntoDeVenta_BtnPago").dxButton({ visible: false, disabled: true });
                $("#PuntoDeVenta_BtnAjuste").dxButton({ disabled: true });
                $("#PuntoDeVenta_GridProductos").dxDataGrid({ disabled: true });
            }
        },
        onValueChanged: function (data) {
            // Obtener valor del campo
            txt_hgi_PuntoDeVenta_Documento = data.value;

            // Desactivar botones de acción del documento si el campo está vacío
            if (txt_hgi_Documento_idSeguridad != "" && txt_hgi_Documento_idSeguridad != undefined) {

                console.log("bloquea 2")

                $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ disabled: true });
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({ disabled: true });
                $("#PuntoDeVenta_BtnPago").dxButton({ visible: false, disabled: true });
                $("#PuntoDeVenta_BtnAjuste").dxButton({ disabled: true });
                $("#PuntoDeVenta_GridProductos").dxDataGrid({ disabled: true });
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

                //// Habilitar botones de acción para el documento
                //$("#PuntoDeVenta_BtnGuardarDocumento").dxButton({ disabled: false });
                //$("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: false });
                //$("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ disabled: false });
                //$("#PuntoDeVenta_BtnDian").dxDropDownButton({ disabled: false });
                //$("#PuntoDeVenta_BtnPago").dxButton({ visible: true, disabled: false });
                //$("#PuntoDeVenta_BtnAjuste").dxButton({ disabled: false });

                ////Activamos el tab de General
                PuntoDeVenta_ActivarTabGeneral();

                // Consultar documento
                PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento);
            }

            // Abrir modal Cargar pedido
            if (teclaPresionada == "F9") {
                if (txt_hgi_PuntoDeVenta_Transaccion != "" && configuracion_transaccion_puntoventa.encabezado_maneja_pedido) {
                    abrirModal('modal_Documento_Pedidos');

                    // Limpiar campos modal
                    Set_Documento_Transaccion_Pedido_PuntoVenta("");
                    $("#Documento_Inicial_Pedido").dxNumberBox({ value: 0 });

                    // Cargar valores campo
                    Set_Documento_Transaccion_Pedido_PuntoVenta(configuracion_transaccion_puntoventa.encabezado_pedido_transaccion);

                    imagen_de_carga = false;
                    SrvTransacciones.ConsultarDocumentoConsecutivo(configuracion_transaccion_puntoventa.encabezado_pedido_transaccion).then(function (ultimo_consecutivo) {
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

            // Al presionar F8 abrir modal Cargar documento
            if (teclaPresionada == "F8") {
                if (txt_hgi_PuntoDeVenta_Transaccion != "" && configuracion_transaccion_puntoventa.encabezado_carga_documento_F8) {
                    // Abrir modal
                    abrirModal('PuntoDeVenta_ModalCargarDocumento');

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
        value: txt_hgi_Documento_fecha,
        dataType: "date",
        accessKey: "txtDocumento_Fecha",
        displayFormat: "yyyy-MM-dd",
        label: 'Fecha',
        onValueChanged: function (data) {
            if (data.value == "") {
                txt_hgi_Documento_fecha = "";
            } else {
                txt_hgi_Documento_fecha = new Date(data.value).toDateString();
                $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ min: txt_hgi_Documento_fecha });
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
                if (crea_maestro_doc) {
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
                                $("#PuntoDeVenta_Tercero").dxLookup("instance").close();
                                abrirModal("PuntoDeVenta_ModalCrearTerceros");
                                setTimeout(function () {
                                    $("#PuntoDeVenta_CrearTercero_Identificacion").dxTextBox("instance").focus()
                                }, 200);
                                LimpiarCamposTercero();
                            }
                        })
                    )
                    .appendTo(container);
                } else {
                    $("<div class='dx-toolbar-items-container' style='display:flex;justify-content: space-between; height: 26px'>")
                    .append(
                        $("<p style='font-size:18px;'>Terceros</p>")
                    )
                    .append(
                        //$("<p>Icono</p>")
                        $("<a style='display: inline-block; text-decoration: none; visibility:hidden; margin: 2px 0px 0px 2px;'></a>").dxButton({
                            elementAttr: { title: "Crear Tercero" },
                            icon: "plus",
                            text: "",
                            type: "success",
                            onClick: function () {
                                $("#PuntoDeVenta_Tercero").dxLookup("instance").close();
                                abrirModal("PuntoDeVenta_ModalCrearTerceros");
                                setTimeout(function () {
                                    $("#PuntoDeVenta_CrearTercero_Identificacion").dxTextBox("instance").focus()
                                }, 200);
                                LimpiarCamposTercero();
                            }
                        })
                    )
                    .appendTo(container);
                }

            }
        },
        label: 'Tercero',
        onValueChanged: function (e) {
            // Obtener valor del campo
            txt_hgi_PuntoDeVenta_Tercero = e.value;

            // Obtener index del campo
            var indexCampo = $("#PuntoDeVenta_Tercero").dxLookup("instance").option().tabIndex;

            if (txt_hgi_PuntoDeVenta_Tercero == undefined || txt_hgi_PuntoDeVenta_Tercero == '') {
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
            } else {
                $scope.TeclaEnterDocumentoTercerosCtrl(txt_hgi_PuntoDeVenta_Tercero);

                // Enfocar siguiente campo			
                envia_foco_al_siguiente_campo(indexCampo);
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
            } else {
                $scope.TeclaEnterDocumentoVendedorCtrl(txt_hgi_PuntoDeVenta_Vendedor);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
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
            } else {
                $scope.TeclaEnterDocumentoBodegaCtrl(txt_hgi_PuntoDeVenta_Bodega);

                // Enfocar siguiente campo			
                envia_foco_al_siguiente_campo(index);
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
            } else {
                //$scope.TeclaEnterDocumentoBodegaCtrl(txt_hgi_PuntoDeVenta_Parametro1);
                // Enfocar siguiente campo			
                envia_foco_al_siguiente_campo(index);
            }
        },
    });

    // BodegasD
    /* CargarListaLookup("api/Bodegas/ObtenerLista?valida_permiso=false", "PuntoDeVenta_Bodega_D", "Bodegas D", "IntIdBodega", "StrBodega", PuntoDeVenta_TabIndex);
    const PuntoDeVenta_BodegaD = $("#PuntoDeVenta_Bodega_D").dxLookup({
        tabIndex: PuntoDeVenta_TabIndex + 10,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Bodega D',
        onValueChanged: function (e) {
            // Obtener valor del campo
            txt_hgi_PuntoDeVenta_Bodega_D = e.value;

            // Obtener index del campo
            var index = $("#PuntoDeVenta_Bodega_D").dxLookup("instance").option().tabIndex;

            if (txt_hgi_PuntoDeVenta_Bodega_D == undefined || txt_hgi_PuntoDeVenta_Bodega_D == '') {
                // Agregar validación
                $("#PuntoDeVenta_Bodega_D").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarPuntoDeVenta,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la Bodega D"
                    }]
                });

                // Enfocar Bodega_D
                PuntoDeVenta_BodegaD.focus();
            } else {
                //$scope.TeclaEnterDocumentoBodega_DCtrl(txt_hgi_PuntoDeVenta_Bodega_D); // No existe la función
                //$scope.TeclaEnterDocumentoBodegaCtrl(txt_hgi_PuntoDeVenta_Bodega_D);

                // Enfocar siguiente campo			
                envia_foco_al_siguiente_campo(index);
            }
        },
    });
    */

    // Pedidos
    /* var listaLookupPedido = CargarListaLookup("", "Documento_Pedido", "Pedidos", "Codigo", "Descripcion", 1);
    var listaDocumentoPedido = $("#Documento_Pedido").dxLookup({
        tabIndex: 7,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Pedidos',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.

            txt_hgi_PuntoDeVenta_Pedido = e.value;
            var index = $("#Documento_Pedido").dxLookup("instance").option().tabIndex;

            if (txt_hgi_PuntoDeVenta_Pedido == undefined || txt_hgi_PuntoDeVenta_Pedido == '') {
                // Enfocar Pedido
                listaLookupPedido.focus();
            } else {
                $scope.TeclaEnterDocumentoPedidoCtrl(txt_hgi_PuntoDeVenta_Pedido);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    });
    */

    // Transacciones Referencia
    CargarListaLookup("api/Transacciones/ObtenerLista?valida_permiso=false", "PuntoDeVenta_transaccion_ref", "Transacción de referencia", "IntIdTransaccion", "StrDescripcion", PuntoDeVenta_TabIndex);
    var PuntoDeVenta_TransaccionR = $("#PuntoDeVenta_transaccion_ref").dxLookup({
        //tabIndex: 8,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Transacción de referencia',
        onValueChanged: function (e) {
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
                listaDocumentoTransaccionR.focus();
            } else {
                $scope.TeclaEnterDocumentoTransaccionAuxCtrl(txt_hgi_PuntoDeVenta_transaccion_ref);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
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
            txt_hgi_DocRef = data.value;
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento_PuntoVenta("PuntoDeVenta_documento_ref");
            }
        }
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
            PuntoDeVenta_OrdenarIndexCampos();
            $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ visible: e.value })
        }
    });

    // Clase
    /* var listaLookupClase = CargarListaLookup("api/Clases/ObtenerLista?valida_permiso=false", "Documento_CboDocumentoClase", "Clases", "StrIdClase", "StrDescripcion", 10);
    var listaDocumentoClase = $("#Documento_CboDocumentoClase").dxLookup({
        tabIndex: 10,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Clase',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_PuntoDeVenta_CboDocumentoClase = e.value;
            var index = $("#Documento_CboDocumentoClase").dxLookup("instance").option().tabIndex;

            if (txt_hgi_PuntoDeVenta_CboDocumentoClase == undefined || txt_hgi_PuntoDeVenta_CboDocumentoClase == '') {
                // Agregar validación
                $("#Documento_CboDocumentoClase").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarPuntoDeVenta,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la clase"
                    }]
                });

                // Enfocar clase
                listaDocumentoClase.focus();
            } else {
                $scope.TeclaEnterCboDocumentoClaseCtrl(txt_hgi_PuntoDeVenta_CboDocumentoClase);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    });
    */

    // Fecha de vencimiento	
    $("#PuntoDeVenta_Fecha_Vence").dxDateBox({
        //tabIndex: PuntoDeVenta_TabIndex + 12,
        value: txt_hgi_Documento_fecha_vence,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        accessKey: "PuntoDeVenta_Fecha_Vence",
        label: 'Fecha de vencimiento',
        onValueChanged: function (data) {
            if (data.value == "" || data.value == null) {
                txt_hgi_Documento_fecha_vence = null;
                $("#txtDocumento_Plazo").dxNumberBox({ value: 0 });
            } else {
                txt_hgi_Documento_fecha_vence = new Date(data.value).toDateString();
                $("#txtDocumento_Plazo").dxNumberBox({ value: dateDiff(txt_hgi_Documento_fecha_vence, txt_hgi_Documento_fecha) });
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

    //Plazo
    /* $("#txtDocumento_Plazo").dxNumberBox({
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
                $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ value: new Date(fecha).toDateString() });
            }

        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterDocumento_PuntoVenta("txtDocumento_Plazo");
            }
        }
    });
    */

    // Descuento
    $("#PuntoDeVenta_Descuento").dxNumberBox({
        value: 0,
        //tabIndex: PuntoDeVenta_TabIndex + 13,
        label: 'Descuento',
        inputAttr: {
            style: "text-align: right;",
        },
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        accessKey: "PuntoDeVenta_Descuento",
        onValueChanged: function (data) {
            txt_hgi_Documento_Descuento = data.value;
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
    // Sucursal
    /* var listaLookupSucursal = CargarListaLookup("api/Sucursales/ObtenerLista?valida_permiso=false", "Documento_Sucursal", "Sucursales", "StrIdSucursal", "StrDescripcion", 8);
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
            txt_hgi_PuntoDeVenta_Sucursal = e.value;
            var index = $("#Documento_Sucursal").dxLookup("instance").option().tabIndex;

            if (txt_hgi_PuntoDeVenta_Sucursal == undefined || txt_hgi_PuntoDeVenta_Sucursal == '') {
                // Agregar validación
                $("#Documento_Sucursal").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarPuntoDeVenta,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la sucursal"
                    }]
                });

                // Enfocar Sucursal
                listaLookupSucursal.focus();
            } else {
                $scope.TeclaEnterDocumentoSucursalCtrl(txt_hgi_PuntoDeVenta_Sucursal);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    });
    */

    // Centros de Costo
    /* var listaLookupCcosto = CargarListaLookup("api/CentrosCostos/ObtenerLista?valida_permiso=false", "Documento_Ccosto", "Centros de costo", "StrIdCCosto", "StrDescripcion", 8);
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
            txt_hgi_PuntoDeVenta_Ccosto = e.value;
            var index = $("#Documento_Ccosto").dxLookup("instance").option().tabIndex;

            if (txt_hgi_PuntoDeVenta_Ccosto == undefined || txt_hgi_PuntoDeVenta_Ccosto == '') {
                // Agregar validación
                $("#Documento_Ccosto").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarPuntoDeVenta,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar el centro de costo"
                    }]
                });

                // Enfocar Centro de costo
                listaLookupCcosto.focus();
            } else {
                //$scope.TeclaEnterDocumentoCcostoCtrl(txt_hgi_PuntoDeVenta_Ccosto);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    });
    */

    // Subcentros de Costo
    /* var listaLookupSubCcosto = CargarListaLookup("api/SubCentrosCostos/ObtenerLista?valida_permiso=false", "Documento_SubCcosto", "Subcentros de costo", "StrIdSubCCosto", "StrDescripcion", 8);
    var listaDocumentoSubCcosto = $("#Documento_SubCcosto").dxLookup({
        tabIndex: 17,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        label: 'Subcentro de costo',
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_PuntoDeVenta_SubCcosto = e.value;
            var index = $("#Documento_SubCcosto").dxLookup("instance").option().tabIndex;

            if (txt_hgi_PuntoDeVenta_SubCcosto == undefined || txt_hgi_PuntoDeVenta_SubCcosto == '') {
                // Agregar validación
                $("#Documento_SubCcosto").dxLookup({
                    // ...
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarPuntoDeVenta,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar el subcentro de costo"
                    }]
                });

                // Enfocar Subcentro de Costo
                listaLookupSubCcosto.focus();
            } else {
                //$scope.TeclaEnterDocumentoSubCcostoCtrl(txt_hgi_PuntoDeVenta_SubCcosto);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    });
    */

    // Monedas
    /* var listaLookupMoneda = CargarListaLookup("api/Monedas/ObtenerLista?valida_permiso=false", "Documento_Moneda", "Monedas", "StrIdMoneda", "StrDescripcion", 8);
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
            txt_hgi_PuntoDeVenta_Moneda = e.value;
            var index = $("#Documento_Moneda").dxLookup("instance").option().tabIndex;

            if (txt_hgi_PuntoDeVenta_Moneda == undefined || txt_hgi_PuntoDeVenta_Moneda == '') {
                listaLookupMoneda.focus();
            } else {
                $scope.TeclaEnterDocumentoMonedaCtrl(txt_hgi_PuntoDeVenta_Moneda);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    }).dxValidator({
        validationGroup: ValidarPuntoDeVenta,
        validationRules: [{
            type: "required",
            message: "Debe seleccionar la moneda"
        }]
    });
    */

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
            // A function that is executed after slecct is changed.
            txt_hgi_PuntoDeVenta_NotasDIAN = e.value;
            var index = $("#PuntoDeVenta_NotasDIAN").dxLookup("instance").option().tabIndex;

            if (txt_hgi_PuntoDeVenta_NotasDIAN == undefined || txt_hgi_PuntoDeVenta_NotasDIAN == '') {
                $("#PuntoDeVenta_NotasDIAN").dxLookup("instance").focus();
            } else {
                $scope.TeclaEnterDocumentoNotasDIANCtrl(txt_hgi_PuntoDeVenta_NotasDIAN);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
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

    // Documento Referencia1
    /* $("#txtDocumento_Referencia1").dxTextBox({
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
                TeclaEnterDocumento_PuntoVenta("txtDocumento_Referencia1");
            }
        }
    });
    */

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
            // Obtener valor campo
            txt_hgi_PuntoDeVenta_FormasPagoDIAN = e.value;

            // Obtener index campo
            var indexCampo = $("#PuntoDeVenta_FormasPagoDIAN").dxLookup("instance").option().tabIndex;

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
            } else {
                //$scope.TeclaEnterDocumentoFormasPagoDIANCtrl(txt_hgi_PuntoDeVenta_FormasPagoDIAN);

                // Enfocar siguiente campo
                envia_foco_al_siguiente_campo(indexCampo);
            }
        },
    });

    // Conceptos documento adicional
    /* //var listaLookupCptoDocAdicional = CargarListaLookup("api/ConceptosDocAdicionalDIAN/Consultar", "Documento_Cpto_Doc_Adicional", "Conceptos documento adicional", "Codigo", "Descripcion", 11);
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
            txt_hgi_PuntoDeVenta_CptoDocAdicional = e.value;
            var index = $("#Documento_Cpto_Doc_Adicional").dxLookup("instance").option().tabIndex;

            if (txt_hgi_PuntoDeVenta_CptoDocAdicional == undefined || txt_hgi_PuntoDeVenta_CptoDocAdicional == '') {
                listaLookupCptoDocAdicional.focus();
            } else {
                $scope.TeclaEnterDocumento_Cpto_Doc_AdicionalCtrl(txt_hgi_PuntoDeVenta_CptoDocAdicional);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    });
    */

    /*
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
                TeclaEnterDocumento_PuntoVenta("txtDocumento_Fecha1");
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
                TeclaEnterDocumento_PuntoVenta("txtDocumento_Fecha2");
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
                TeclaEnterDocumento_PuntoVenta("txtDocumento_Fecha3");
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
                TeclaEnterDocumento_PuntoVenta("txtDocumento_Fecha4");
            }
        }
    });
    */

    //Detalle documento			
    //Consultar Detalle de productos
    //ConsultarDetalleProductos_PuntoVenta("");
    function ConsultarDetalleProductos_PuntoVenta(data) {
        if (data == undefined || data == "") {
            // Agregar fila vacía al grid
            documento_productos_PuntoVenta = detalle_en_blanco.detalles;
        } else {
            if (data.detalles.length == 0) {
                // Agregar fila vacía al grid
                documento_productos_PuntoVenta = detalle_en_blanco.detalles;
                $("#PuntoDeVenta_BtnPago").dxButton({ visible: false });
            } else {
                documento_productos_PuntoVenta = data.detalles;
            }
        }

        AlmacenDocumentos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: documento_productos_PuntoVenta
        });

        consecutivoProducto_PuntoVenta = 0;
        $("#PuntoDeVenta_GridProductos").dxDataGrid({
            dataSource: {
                store: AlmacenDocumentos,
                reshapeOnPush: true
            },
            height: 'auto',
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
            onFocusedCellChanging: function (e) {
                try {
                    detalle_documento_actual = e.rows[e.newRowIndex].data;
                } catch (e) {
                    console.log("Error: ", e);
                }
                var registro_anterior = e.prevRowIndex + 1;
                var registro_actual = e.newRowIndex + 1;
                if (registro_anterior != registro_actual) {
                    var valor = e.rows[e.newRowIndex].data.StrProducto;
                    $rootScope.validaExistencia_PuntoVenta(valor, registro_actual);
                    if (registro_anterior > 0) {
                        try {
                            var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + registro_anterior);
                            if (datos[0].accessKey == "si") {
                                ActualizarDocumentoDetalle_PuntoVenta(e.rows[e.prevRowIndex].data, registro_anterior);
                            }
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
			                consecutivoProducto_PuntoVenta = (options.row.loadIndex + 1);

			                // Mostrar consecutivo
			                $('<span>' + (consecutivoProducto_PuntoVenta) + '</span>').appendTo(container);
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
						    .append($('<hidden  id="txtIdSeguridad_' + consecutivoProducto_PuntoVenta + '">' + options.data.IdSeguridad + '</hidden>'))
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
			            $('<div id="txtPuntoDeVenta_Detalle_Producto_' + consecutivoProducto_PuntoVenta + '"></div>').dxTextBox({
			                value: options.data.StrProducto,
			                name: "txtPuntoDeVenta_Detalle_Producto_" + consecutivoProducto_PuntoVenta,
			                disabled: !data.habilitar_documento,
			                inputAttr: {
			                    id: "txtPuntoDeVenta_Detalle_Producto_cursor_" + consecutivoProducto_PuntoVenta,
			                },
			                tabIndex: Documento_Indice_PuntoVenta,
			                accessKey: "codigo_producto",
			                format: {
			                    type: "fixedPoint",
			                    precision: ptro_gen_cantidad_decimales
			                },
			                onValueChanged: function (data) {
			                    indice = options.row.rowIndex + 1;
			                    detalle = options.data;
			                    detalle.StrProducto = data.value;
			                    ValidarCodigo_PuntoVenta(indice);
			                    if ($('#txtPuntoDeVenta_Detalle_Descripcion_' + indice).text() != "") {
			                        //ActualizarDocumentoDetalle_PuntoVenta(detalle);
			                        if (!guardando_detalle_en_proceso_PuntoVenta) {
			                            Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
			                            IrAlSiguienteRegistro_PuntoVenta(options.row.rowIndex + 1);
			                        }
			                    }
			                },
			                onFocusIn: function (data) {
			                    var valor = options.data.StrProducto;
			                    var index = options.row.rowIndex + 1;
			                    //JAFM$rootScope.validaExistencia(valor, index);
			                },
			                onFocusOut: function (data) {
			                    if ($('#txtPuntoDeVenta_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == "" || $('#txtPuntoDeVenta_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text() == undefined) {
			                        ValidarCodigo_PuntoVenta(options.row.rowIndex + 1);
			                    }
			                },
			                //valueChangeEvent: 'keydown',
			                onKeyDown: function (data) {
			                    //*******************************************************************1***************************************************
			                    if (data.event.key == "Enter") {


			                        var valorProducto_pv = data.event.target.value;

			                        if (valorProducto_pv && valorProducto_pv.trim() !== "") {
			                            IrAlSiguienteRegistro_PuntoVenta(options.row.rowIndex + 1);
			                        } else {

			                            data.event.preventDefault();

			                            $('#txtPuntoDeVenta_Detalle_Descripcion_' + (options.row.rowIndex + 1)).text("");
			                            $('#txtPuntoDeVenta_Detalle_ValorUnitario_' + (options.row.rowIndex + 1)).dxNumberBox("instance").option("value", 0);
			                            if (configuracion_transaccion_puntoventa.det_mostrar_pordesc) {
			                                $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_' + (options.row.rowIndex + 1)).dxNumberBox("instance").option("value", 0);
			                            }
			                            if (configuracion_transaccion_puntoventa.det_mostrar_valordesc) {
			                                $('#txtPuntoDeVenta_Detalle_VrDes_' + (options.row.rowIndex + 1)).dxNumberBox("instance").option("value", 0);
			                            }
			                            $('#txtPuntoDeVenta_Detalle_total_' + (options.row.rowIndex + 1)).text(FormatoHgi.monto(0, ptro_gen_valor_decimales_d));
			                            $('#txtPuntoDeVenta_Detalle_VrIva_' + (options.row.rowIndex + 1)).text(FormatoHgi.monto(0, ptro_gen_valor_decimales_d));
			                            $('#txtPuntoDeVenta_Detalle_VrImpuesto_' + (options.row.rowIndex + 1)).text(FormatoHgi.monto(0, ptro_gen_valor_decimales_d));
			                            $('#txtPuntoDeVenta_Detalle_VrImpuesto2_' + (options.row.rowIndex + 1)).text(FormatoHgi.monto(0, ptro_gen_valor_decimales_d));
			                            if (configuracion_transaccion_puntoventa.det_mostrar_costo) {
			                                $('#txtPuntoDeVenta_Detalle_VrCosto_' + (options.row.rowIndex + 1)).dxNumberBox("instance").option("value", "");
			                            }
			                            $('#txtPuntoDeVenta_Detalle_VrImpPlastico_' + (options.row.rowIndex + 1)).text(FormatoHgi.monto(0, ptro_gen_valor_decimales_d));
			                            $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();

			                        }

			                    }

			                    //**********************************************************************************************************************

			                    if (data.event.key == "F4") {
			                        documento_detalle_activo_PuntoVenta = options.data;
			                        PuntoDeVenta_AbrirModalDocumentoDetalleProductos(options.row.rowIndex + 1, "");
			                    }
			                },
			                buttons: [{
			                    name: "BtnDocumento_Detalle_Producto_" + consecutivoProducto_PuntoVenta,
			                    location: "after",
			                    options: {
			                        icon: "search",
			                        onClick: function () {
			                            PuntoDeVenta_AbrirModalDocumentoDetalleProductos(options.row.rowIndex + 1, "Boton");
			                        }
			                    }
			                }]
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto_PuntoVenta,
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
			            var titulo = "title = '" + options.data.StrDescripcion.toString() + "'";
			            $("<span class='ng-pristine ng-untouched ng-valid ng-empty'  id='txtPuntoDeVenta_Detalle_Descripcion_" + consecutivoProducto_PuntoVenta + "'" + titulo + "  >" + options.data.StrDescripcion + "</span>").appendTo(container);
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
			            Documento_Indice_PuntoVenta++;
			            $('<div id="txtPuntoDeVenta_Detalle_Producto_Gratis_' + consecutivoProducto_PuntoVenta + '"></div>').dxCheckBox({
			                value: options.data.IntGratis,
			                name: "txtPuntoDeVenta_Detalle_Producto_Gratis_cursor_" + consecutivoProducto_PuntoVenta,
			                disabled: !data.habilitar_documento,
			                inputAttr: {
			                    style: "text-align:center;",
			                    accessKey: "txtPuntoDeVenta_Detalle_Producto_Gratis_" + consecutivoProducto_PuntoVenta,
			                    id: "txtPuntoDeVenta_Detalle_Producto_Gratis_" + consecutivoProducto_PuntoVenta,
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
			                            if (configuracion_transaccion_puntoventa.compra_electronica) {
			                                //Valor Costo es el ultimo campo del grid
			                                var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
			                                detalle = options.data;
			                                detalle.IntGratis = data.component._parsedValue;
			                                ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
			                            } else {
			                                if (configuracion_transaccion_puntoventa.det_producto_cubierto) {
			                                    setTimeout(function () { $('input[name="txtPuntoDeVenta_Detalle_Producto_Cubierto_cursor_' + indice + '"]').parent().focus() }, 200);
			                                } else if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote && Datos_F4_Producto_PuntoVenta[i].ManejaLote == 1) {
			                                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Lote_cursor_' + indice).focus(); }, 200);
			                                } else if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
			                                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Talla_cursor_' + indice).focus(); }, 200);
			                                } else if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
			                                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_' + indice).focus(); }, 200);
			                                } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
			                                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_' + indice).focus(); }, 200);
			                                } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
			                                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_' + indice).focus(); }, 200);
			                                } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
			                                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_' + indice).focus(); }, 200);
			                                } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
			                                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_' + indice).focus(); }, 200);
			                                } else if (configuracion_transaccion_puntoventa.det_asume_cantidad != 1 && (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor != 1)) {
			                                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_' + indice).focus(); }, 200);
			                                } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
			                                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_' + indice).focus(); }, 200);
			                                } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
			                                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_' + indice).focus(); }, 200);
			                                } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
			                                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_' + indice).focus(); }, 200);
			                                } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
			                                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_' + indice).focus(); }, 200);
			                                } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
			                                    setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + indice).focus(); }, 200);
			                                } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
			                                    setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + indice).focus(); }, 200);
			                                } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
			                                    setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + indice).focus(); }, 200);
			                                } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
			                                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_' + indice).focus(); }, 200);
			                                } else {
			                                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Boton_' + indice).focus(); }, 200);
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
			            $('<div id="txtPuntoDeVenta_Detalle_Producto_Cubierto_' + consecutivoProducto_PuntoVenta + '"></div>').dxCheckBox({
			                value: (options.data.IntBienCubierto == 1) ? true : false,
			                name: "txtPuntoDeVenta_Detalle_Producto_Cubierto_cursor_" + consecutivoProducto_PuntoVenta,
			                disabled: !data.habilitar_documento,
			                inputAttr: {
			                    style: "text-align:center;",
			                    accessKey: "txtPuntoDeVenta_Detalle_Producto_Cubierto_" + consecutivoProducto_PuntoVenta,
			                    id: "txtPuntoDeVenta_Detalle_Producto_Cubierto_" + consecutivoProducto_PuntoVenta,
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
			                        $("input[name='txtPuntoDeVenta_Detalle_Producto_Cubierto_cursor_" + indice + "']").parent().keydown(function () {
			                            if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote && Datos_F4_Producto_PuntoVenta[i].ManejaLote == 1) {
			                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Lote_cursor_' + indice).focus(); }, 200);
			                            } else if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
			                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Talla_cursor_' + indice).focus(); }, 200);
			                            } else if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
			                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_' + indice).focus(); }, 200);
			                            } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
			                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_' + indice).focus(); }, 200);
			                            } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
			                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_' + indice).focus(); }, 200);
			                            } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
			                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_' + indice).focus(); }, 200);
			                            } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
			                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_' + indice).focus(); }, 200);
			                            } else if (configuracion_transaccion_puntoventa.det_asume_cantidad != 1 && (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor != 1)) {
			                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_' + indice).focus(); }, 200);
			                            } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
			                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_' + indice).focus(); }, 200);
			                            } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
			                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_' + indice).focus(); }, 200);
			                            } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
			                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_' + indice).focus(); }, 200);
			                            } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
			                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_' + indice).focus(); }, 200);
			                            } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
			                                setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + indice).focus(); }, 200);
			                            } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
			                                setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + indice).focus(); }, 200);
			                            } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
			                                setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + indice).focus(); }, 200);
			                            } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
			                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_' + indice).focus(); }, 200);
			                            } else {
			                                setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Boton_' + indice).focus(); }, 200);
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
                        $('<div id="txtPuntoDeVenta_Detalle_Lote_' + consecutivoProducto_PuntoVenta + '"></div>').dxTextBox({
                            value: options.data.StrLote,
                            name: "txtPuntoDeVenta_Detalle_Lote_" + consecutivoProducto_PuntoVenta,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Lote_cursor_" + consecutivoProducto_PuntoVenta,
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
                                    $('#txtPuntoDeVenta_Detalle_Talla_' + indice).dxTextBox({ value: "" });
                                }

                                if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                                    $('#txtPuntoDeVenta_Detalle_Color_' + indice).dxTextBox({ value: "" });
                                }
                            },
                            onFocusOut: function (data) {
                                ValidarCodigoLote_PuntoDeVenta(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.StrLote;
                                var index = options.row.rowIndex + 1;
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "F4") {
                                    documento_detalle_activo_PuntoVenta = options.data;
                                    var filtro_producto = $('#txtPuntoDeVenta_Detalle_Producto_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value')
                                    if (filtro_producto != "") {
                                        PuntoDeVenta_AbrirModalDocumentoLotes(options.row.rowIndex + 1, "");
                                        $rootScope.ConsultarLotes_PuntoDeVenta(filtro_producto)
                                    }
                                }

                                if (data.event.key == "Enter") {
                                    if ((!configuracion_transaccion_puntoventa.det_mostrar_talla || Valores_Defecto.IntInvTalla == 0) && (!configuracion_transaccion_puntoventa.det_mostrar_color || Valores_Defecto.IntInvColor == 0) && (!configuracion_transaccion_puntoventa.det_mostrar_serie) && (!configuracion_transaccion_puntoventa.det_mostrar_serie1) && (!configuracion_transaccion_puntoventa.det_mostrar_serie2) && (!configuracion_transaccion_puntoventa.det_mostrar_serie3) && (!configuracion_transaccion_puntoventa.compra_electronica || configuracion_transaccion_puntoventa.det_asume_cantidad == 1 || (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor == 1)) && (!configuracion_transaccion_puntoventa.det_mostrar_factor || configuracion_transaccion_puntoventa.asigna_factor == 2) && (!configuracion_transaccion_puntoventa.det_capturar_valor_unitario) && (!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo) && (!configuracion_transaccion_puntoventa.det_capturar_valordesc) && !configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                                        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                            detalle = options.data;
                                            //detalle.IntCantidad = data.component._parsedValue;
                                            GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
                                            $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                        } else {
                                            var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
                                            if (datos[0].accessKey == "si") {
                                                detalle = options.data;
                                                //detalle.IntCantidad = data.component._parsedValue;
                                                ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
                                            }
                                        }
                                    }
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_Detalle_Lote_" + consecutivoProducto_PuntoVenta,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        var filtro_producto = $('#txtPuntoDeVenta_Detalle_Producto_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value')
                                        if (filtro_producto != "") {
                                            PuntoDeVenta_AbrirModalDocumentoLotes(options.row.rowIndex + 1, "Boton");
                                            $rootScope.ConsultarLotes_PuntoDeVenta(filtro_producto);
                                        }
                                    }
                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto_PuntoVenta,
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
                        $('<div id="txtPuntoDeVenta_Detalle_Talla_' + consecutivoProducto_PuntoVenta + '"></div>').dxTextBox({
                            value: options.data.StrTalla,
                            name: "txtPuntoDeVenta_Detalle_Talla_" + consecutivoProducto_PuntoVenta,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Talla_cursor_" + consecutivoProducto_PuntoVenta,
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
                                    $('#txtPuntoDeVenta_Detalle_Color_' + indice).dxTextBox({ value: "" });
                                }
                            },
                            onFocusOut: function (data) {
                                ValidarCodigoTalla_PuntoDeVenta(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.StrTalla;
                                var index = options.row.rowIndex + 1;
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "F4") {
                                    documento_detalle_activo_PuntoVenta = options.data;
                                    var filtro_producto = $('#txtPuntoDeVenta_Detalle_Producto_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value')
                                    var filtro_lote = "*";
                                    if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                                        filtro_lote = $('#txtPuntoDeVenta_Detalle_Lote_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value');
                                    }
                                    if (filtro_producto != "") {
                                        PuntoDeVenta_AbrirModalDocumentoTallas(options.row.rowIndex + 1, "");
                                        $rootScope.ConsultarTallas_PuntoDeVenta(filtro_producto, filtro_lote);
                                    }
                                }

                                if (data.event.key == "Enter") {
                                    if ((!configuracion_transaccion_puntoventa.det_mostrar_color || Valores_Defecto.IntInvColor == 0) && (!configuracion_transaccion_puntoventa.det_mostrar_serie) && (!configuracion_transaccion_puntoventa.det_mostrar_serie1) && (!configuracion_transaccion_puntoventa.det_mostrar_serie2) && (!configuracion_transaccion_puntoventa.det_mostrar_serie3) && (!configuracion_transaccion_puntoventa.compra_electronica || configuracion_transaccion_puntoventa.det_asume_cantidad == 1 || (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor == 1)) && (!configuracion_transaccion_puntoventa.det_mostrar_factor || configuracion_transaccion_puntoventa.asigna_factor == 2) && (!configuracion_transaccion_puntoventa.det_capturar_valor_unitario) && (!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo) && (!configuracion_transaccion_puntoventa.det_capturar_valordesc) && !configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                                        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                            detalle = options.data;
                                            GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
                                            $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                        } else {
                                            var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
                                            if (datos[0].accessKey == "si") {
                                                detalle = options.data;
                                                ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
                                            }
                                        }
                                    }
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_Detalle_Talla_" + consecutivoProducto_PuntoVenta,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        var filtro_producto = $('#txtPuntoDeVenta_Detalle_Producto_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value');
                                        var filtro_lote = "*";
                                        if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                                            filtro_lote = $('#txtPuntoDeVenta_Detalle_Lote_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value');
                                        }
                                        if (filtro_producto != "") {
                                            PuntoDeVenta_AbrirModalDocumentoTallas(options.row.rowIndex + 1, "Boton");
                                            $rootScope.ConsultarTallas_PuntoDeVenta(filtro_producto, filtro_lote);
                                        }
                                    }
                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto_PuntoVenta,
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
                        $('<div id="txtPuntoDeVenta_Detalle_Color_' + consecutivoProducto_PuntoVenta + '"></div>').dxTextBox({
                            value: options.data.StrColor,
                            name: "txtPuntoDeVenta_Detalle_Color_" + consecutivoProducto_PuntoVenta,
                            disabled: !data.habilitar_documento,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Color_cursor_" + consecutivoProducto_PuntoVenta,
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
                            onFocusOut: function (data) {
                                ValidarCodigoColor_PuntoDeVenta(options.row.rowIndex + 1);
                            },
                            onFocusIn: function (data) {
                                var valor = options.data.StrColor;
                                var index = options.row.rowIndex + 1;
                            },
                            onKeyDown: function (data) {
                                if (data.event.key == "F4") {
                                    documento_detalle_activo_PuntoVenta = options.data;
                                    var filtro_producto = $('#txtPuntoDeVenta_Detalle_Producto_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value')
                                    var filtro_lote = "*";
                                    var filtro_talla = "*";
                                    if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                                        filtro_lote = $('#txtPuntoDeVenta_Detalle_Lote_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value');
                                    }

                                    if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                                        filtro_talla = $('#txtPuntoDeVenta_Detalle_Talla_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value');
                                    }

                                    if (filtro_producto != "") {
                                        PuntoDeVenta_AbrirModalDocumentoColores(options.row.rowIndex + 1, "");
                                        $rootScope.ConsultarColores_PuntoDeVenta(filtro_producto, filtro_lote, filtro_talla);
                                    }
                                }

                                if (data.event.key == "Enter") {
                                    if ((!configuracion_transaccion_puntoventa.det_mostrar_serie) && (!configuracion_transaccion_puntoventa.det_mostrar_serie1) && (!configuracion_transaccion_puntoventa.det_mostrar_serie2) && (!configuracion_transaccion_puntoventa.det_mostrar_serie3) && (!configuracion_transaccion_puntoventa.compra_electronica || configuracion_transaccion_puntoventa.det_asume_cantidad == 1 || (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor == 1)) && (!configuracion_transaccion_puntoventa.det_mostrar_factor || configuracion_transaccion_puntoventa.asigna_factor == 2) && (!configuracion_transaccion_puntoventa.det_capturar_valor_unitario) && (!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo) && (!configuracion_transaccion_puntoventa.det_capturar_valordesc) && !configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                                        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
                                            detalle = options.data;
                                            GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
                                            $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
                                        } else {
                                            var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
                                            if (datos[0].accessKey == "si") {
                                                detalle = options.data;
                                                ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
                                            }
                                        }
                                    }
                                }
                            },
                            buttons: [{
                                name: "BtnDocumento_Detalle_Color_" + consecutivoProducto_PuntoVenta,
                                location: "after",
                                options: {
                                    icon: "search",
                                    onClick: function () {
                                        var filtro_producto = $('#txtPuntoDeVenta_Detalle_Producto_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value');
                                        var filtro_lote = "*";
                                        var filtro_talla = "*";

                                        if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                                            filtro_lote = $('#txtPuntoDeVenta_Detalle_Lote_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value');
                                        }

                                        if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                                            filtro_talla = $('#txtPuntoDeVenta_Detalle_Talla_' + (options.row.rowIndex + 1)).dxTextBox('instance').option('value');
                                        }
                                        if (filtro_producto != "") {
                                            PuntoDeVenta_AbrirModalDocumentoColores(options.row.rowIndex + 1, "Boton");
                                            $rootScope.ConsultarColores_PuntoDeVenta(filtro_producto, filtro_lote, filtro_talla);
                                        }
                                    }
                                }
                            }]
                        }).dxValidator({
                            validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto_PuntoVenta,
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
			            $('<div id="txtPuntoDeVenta_Detalle_Serie_' + consecutivoProducto_PuntoVenta + '"></div>').dxTextBox({
			                readOnly: !configuracion_transaccion_puntoventa.det_mostrar_serie,
			                value: options.data.StrSerie,
			                name: "txtPuntoDeVenta_Detalle_Serie_" + consecutivoProducto_PuntoVenta,
			                disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
			                inputAttr: {
			                    id: "txtPuntoDeVenta_Detalle_Serie_cursor_" + consecutivoProducto_PuntoVenta,
			                    style: "width: 100%; text-align:right;",
			                },
			                tabIndex: Documento_Indice_PuntoVenta,
			                onValueChanged: function (data) {
			                    indice = options.row.rowIndex + 1;
			                    detalle = options.data;
			                    detalle.StrSerie = data.value;
			                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
			                },
			                onKeyDown: function (data) {
			                    if (data.event.key == "Enter") {
			                        if ((!configuracion_transaccion_puntoventa.det_mostrar_serie1) && (!configuracion_transaccion_puntoventa.det_mostrar_serie2) && (!configuracion_transaccion_puntoventa.det_mostrar_serie3) && (!configuracion_transaccion_puntoventa.compra_electronica || configuracion_transaccion_puntoventa.det_asume_cantidad == 1 || (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor == 1)) && (!configuracion_transaccion_puntoventa.det_mostrar_factor || configuracion_transaccion_puntoventa.asigna_factor == 2) && (!configuracion_transaccion_puntoventa.det_capturar_valor_unitario) && (!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo) && (!configuracion_transaccion_puntoventa.det_capturar_valordesc) && !configuracion_transaccion_puntoventa.det_capturar_pordesc) {
			                            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                                detalle = options.data;
			                                detalle.StrSerie = data.component._parsedValue;
			                                GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
			                                $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                            } else {
			                                var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
			                                if (datos[0].accessKey == "si") {
			                                    detalle = options.data;
			                                    detalle.StrSerie = data.component._parsedValue;
			                                    ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
			                                }
			                            }
			                        }
			                    }
			                }
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto_PuntoVenta,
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
			            $('<div id="txtPuntoDeVenta_Detalle_Serie1_' + consecutivoProducto_PuntoVenta + '"></div>').dxTextBox({
			                readOnly: !configuracion_transaccion_puntoventa.det_mostrar_serie1,
			                value: options.data.StrSerie1,
			                name: "txtPuntoDeVenta_Detalle_Serie1_" + consecutivoProducto_PuntoVenta,
			                disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
			                inputAttr: {
			                    id: "txtPuntoDeVenta_Detalle_Serie1_cursor_" + consecutivoProducto_PuntoVenta,
			                    style: "width: 100%; text-align:right;",
			                },
			                tabIndex: Documento_Indice_PuntoVenta,
			                onValueChanged: function (data) {
			                    indice = options.row.rowIndex + 1;
			                    detalle = options.data;
			                    detalle.StrSerie1 = data.value;
			                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
			                },
			                onKeyDown: function (data) {
			                    if (data.event.key == "Enter") {
			                        if ((!configuracion_transaccion_puntoventa.det_mostrar_serie2) && (!configuracion_transaccion_puntoventa.det_mostrar_serie3) && (!configuracion_transaccion_puntoventa.compra_electronica || configuracion_transaccion_puntoventa.det_asume_cantidad == 1 || (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor == 1)) && (!configuracion_transaccion_puntoventa.det_mostrar_factor || configuracion_transaccion_puntoventa.asigna_factor == 2) && (!configuracion_transaccion_puntoventa.det_capturar_valor_unitario) && (!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo) && (!configuracion_transaccion_puntoventa.det_capturar_valordesc) && !configuracion_transaccion_puntoventa.det_capturar_pordesc) {
			                            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                                detalle = options.data;
			                                detalle.StrSerie1 = data.component._parsedValue;
			                                GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
			                                $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                            } else {
			                                var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
			                                if (datos[0].accessKey == "si") {
			                                    detalle = options.data;
			                                    detalle.StrSerie1 = data.component._parsedValue;
			                                    ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
			                                }
			                            }
			                        }
			                    }
			                }
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto_PuntoVenta,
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
			            $('<div id="txtPuntoDeVenta_Detalle_Serie2_' + consecutivoProducto_PuntoVenta + '"></div>').dxTextBox({
			                readOnly: !configuracion_transaccion_puntoventa.det_mostrar_serie2,
			                value: options.data.StrSerie2,
			                name: "txtPuntoDeVenta_Detalle_Serie2_" + consecutivoProducto_PuntoVenta,
			                disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
			                inputAttr: {
			                    id: "txtPuntoDeVenta_Detalle_Serie2_cursor_" + consecutivoProducto_PuntoVenta,
			                    style: "width: 100%; text-align:right;",
			                },
			                tabIndex: Documento_Indice_PuntoVenta,
			                onValueChanged: function (data) {
			                    indice = options.row.rowIndex + 1;
			                    detalle = options.data;
			                    detalle.StrSerie2 = data.value;
			                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
			                },
			                onKeyDown: function (data) {
			                    if (data.event.key == "Enter") {
			                        if ((!configuracion_transaccion_puntoventa.det_mostrar_serie3) && (!configuracion_transaccion_puntoventa.compra_electronica || configuracion_transaccion_puntoventa.det_asume_cantidad == 1 || (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor == 1)) && (!configuracion_transaccion_puntoventa.det_mostrar_factor || configuracion_transaccion_puntoventa.asigna_factor == 2) && (!configuracion_transaccion_puntoventa.det_capturar_valor_unitario) && (!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo) && (!configuracion_transaccion_puntoventa.det_capturar_valordesc) && !configuracion_transaccion_puntoventa.det_capturar_pordesc) {
			                            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                                detalle = options.data;
			                                detalle.StrSerie2 = data.component._parsedValue;
			                                GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
			                                $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                            } else {
			                                var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
			                                if (datos[0].accessKey == "si") {
			                                    detalle = options.data;
			                                    detalle.StrSerie2 = data.component._parsedValue;
			                                    ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
			                                }
			                            }
			                        }
			                    }
			                }
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto_PuntoVenta,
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
			            $('<div id="txtPuntoDeVenta_Detalle_Serie3_' + consecutivoProducto_PuntoVenta + '"></div>').dxTextBox({
			                readOnly: !configuracion_transaccion_puntoventa.det_mostrar_serie3,
			                value: options.data.StrSerie3,
			                name: "txtPuntoDeVenta_Detalle_Serie3_" + consecutivoProducto_PuntoVenta,
			                disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
			                inputAttr: {
			                    id: "txtPuntoDeVenta_Detalle_Serie3_cursor_" + consecutivoProducto_PuntoVenta,
			                    style: "width: 100%; text-align:right;",
			                },
			                tabIndex: Documento_Indice_PuntoVenta,
			                onValueChanged: function (data) {
			                    indice = options.row.rowIndex + 1;
			                    detalle = options.data;
			                    detalle.StrSerie3 = data.value;
			                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
			                },
			                onKeyDown: function (data) {
			                    if (data.event.key == "Enter") {
			                        if ((!configuracion_transaccion_puntoventa.compra_electronica || configuracion_transaccion_puntoventa.det_asume_cantidad == 1 || (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor == 1)) && (!configuracion_transaccion_puntoventa.det_mostrar_factor || configuracion_transaccion_puntoventa.asigna_factor == 2) && (!configuracion_transaccion_puntoventa.det_capturar_valor_unitario) && (!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo) && (!configuracion_transaccion_puntoventa.det_capturar_valordesc) && !configuracion_transaccion_puntoventa.det_capturar_pordesc) {
			                            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                                detalle = options.data;
			                                detalle.StrSerie3 = data.component._parsedValue;
			                                GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
			                                $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                            } else {
			                                var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
			                                if (datos[0].accessKey == "si") {
			                                    detalle = options.data;
			                                    detalle.StrSerie3 = data.component._parsedValue;
			                                    ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
			                                }
			                            }
			                        }
			                    }
			                }
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto_PuntoVenta,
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

			    //Cantidad
			    {
			        caption: "Cantidad",
			        dataField: "IntCantidad",
			        width: "9%",
			        allowFiltering: true,
			        allowSorting: false,
			        disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica || configuracion_transaccion_puntoventa.det_asume_cantidad == 1 || (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor == 1)) ? true : false,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            if (configuracion_transaccion_puntoventa.det_asume_cantidad != 1 && !(configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor)) {
			                Documento_Indice_PuntoVenta++;
			            }
			            $('<div id="txtPuntoDeVenta_Detalle_Cantidad_' + consecutivoProducto_PuntoVenta + '"></div>').dxNumberBox({
			                value: options.data.IntCantidad,
			                name: "txtPuntoDeVenta_Detalle_Cantidad_" + consecutivoProducto_PuntoVenta,
			                disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica || configuracion_transaccion_puntoventa.det_asume_cantidad == 1 || (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor == 1)) ? true : false,
			                inputAttr: {
			                    id: "txtPuntoDeVenta_Detalle_Cantidad_cursor_" + consecutivoProducto_PuntoVenta,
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
			                        $rootScope.validaExistencia_PuntoVenta(detalle.StrProducto, options.row.rowIndex + 1);
			                    }
			                },
			                onFocusOut: function (data) {
			                    if (options.value != data.component._parsedValue) {
			                        detalle = options.data;
			                        detalle.IntCantidad = data.component._parsedValue;
			                        options.value = data.component._parsedValue;
			                        Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
			                    }
			                    //if (txt_hgi_Documento_Descuento > 0 && configuracion_transaccion_puntoventa.impuestos_incluidos == false) {
			                    //	//txtPuntoDeVenta_Detalle_VrDes_
			                    //	detalle.IntValorDescuento = ($("#txtPuntoDeVenta_Detalle_ValorUnitario_" + (options.row.rowIndex + 1)).dxNumberBox("instance").option().value * txt_hgi_Documento_Descuento) * detalle.IntCantidad;
			                    //	$("#txtPuntoDeVenta_Detalle_VrDes_" + documento_idControlProducto_PuntoVenta).dxNumberBox({ value: detalle.IntValorDescuento });
			                    //}
			                    //else if (configuracion_transaccion_puntoventa.impuestos_incluidos == true) {
			                    //	detalle.IntValorDescuento = ($("#txtPuntoDeVenta_Detalle_ValorUnitario_Sin_" + (options.row.rowIndex + 1)).dxNumberBox("instance").option().value * txt_hgi_Documento_Descuento) * detalle.IntCantidad;
			                    //	$("#txtPuntoDeVenta_Detalle_VrDes_" + documento_idControlProducto_PuntoVenta).dxNumberBox({ value: detalle.IntValorDescuento });
			                    //}
			                },
			                onKeyDown: function (data) {
			                    if (data.event.key == "Enter") {
			                        var cantidad_pv = parseFloat(data.event.target.value.replace(",", "."));
			                        var det_cantidad_minima_pv = parseFloat(configuracion_transaccion_puntoventa.det_cantidad_minima);

			                        if (cantidad_pv >= det_cantidad_minima_pv) {
			                            if ((!configuracion_transaccion_puntoventa.det_mostrar_factor || configuracion_transaccion_puntoventa.asigna_factor == 2) && (!configuracion_transaccion_puntoventa.det_capturar_valor_unitario) && (!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo) && (!configuracion_transaccion_puntoventa.det_capturar_valordesc) && !configuracion_transaccion_puntoventa.det_capturar_pordesc) {
			                                if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                                    detalle = options.data;
			                                    detalle.IntCantidad = data.component._parsedValue;
			                                    GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
			                                    $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                                } else {
			                                    var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
			                                    if (datos[0].accessKey == "si") {
			                                        detalle = options.data;
			                                        detalle.IntCantidad = data.component._parsedValue;
			                                        ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
			                                    }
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
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto_PuntoVenta,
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
                        $('<div id="txtPuntoDeVenta_Detalle_Factor_' + consecutivoProducto_PuntoVenta + '"></div>').dxNumberBox({
                            value: options.data.IntFactor,
                            name: "txtPuntoDeVenta_Detalle_Factor_" + consecutivoProducto_PuntoVenta,
                            disabled: (!data.habilitar_documento) ? true : (configuracion_transaccion_puntoventa.asigna_factor == 2) ? true : false,
                            inputAttr: {
                                id: "txtPuntoDeVenta_Detalle_Factor_cursor_" + consecutivoProducto_PuntoVenta,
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
                                            var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
                                            if (datos[0].accessKey == "si") {
                                                detalle = options.data;
                                                ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
                                            }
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
			            $('<div id="txtPuntoDeVenta_Detalle_ValorUnitario_' + consecutivoProducto_PuntoVenta + '"></div>').dxNumberBox({
			                value: options.data.IntValorUnitario,
			                name: "txtPuntoDeVenta_Detalle_ValorUnitario_" + consecutivoProducto_PuntoVenta,
			                disabled: (!data.habilitar_documento) ? true : (!configuracion_transaccion_puntoventa.det_capturar_valor_unitario || configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
			                buttons: [{
			                    name: id = "txtPuntoDeVenta_Detalle_ValorUnitario_Button_" + consecutivoProducto_PuntoVenta,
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
			                    id: "txtPuntoDeVenta_Detalle_ValorUnitario_cursor_" + consecutivoProducto_PuntoVenta,
			                    style: "width: 100%; text-align:right;",
			                },
			                tabIndex: Documento_Indice_PuntoVenta,
			                format: {
			                    type: "fixedPoint",
			                    precision: ptro_gen_valor_decimales_d
			                },
			                onValueChanged: function (data) {
			                    //if (options.value != data.component._parsedValue) {
			                    //	detalle = options.data;
			                    //	detalle.IntValorUnitario = data.component._parsedValue;
			                    //	options.value = data.component._parsedValue;
			                    Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
			                    //	$rootScope.validaCosto_PuntoVenta(detalle.StrProducto, detalle.IntValorUnitario, options.row.rowIndex + 1);
			                    //}							
			                    sendRequest(options, data);
			                },
			                onFocusOut: function (data) {
			                    if (options.value != data.component._parsedValue) {
			                        detalle = options.data;
			                        detalle.IntValorUnitario = data.component._parsedValue;
			                        options.value = data.component._parsedValue;
			                        Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
			                    }
			                    //if (txt_hgi_Documento_Descuento > 0 && configuracion_transaccion_puntoventa.impuestos_incluidos == false) {
			                    //	//txtPuntoDeVenta_Detalle_VrDes_
			                    //	detalle.IntValorDescuento = (detalle.IntValorUnitario * txt_hgi_Documento_Descuento) * $("#txtPuntoDeVenta_Detalle_Cantidad_" + (options.row.rowIndex + 1)).dxNumberBox("instance").option().value;
			                    //	$("#txtPuntoDeVenta_Detalle_VrDes_" + documento_idControlProducto_PuntoVenta).dxNumberBox({ value: detalle.IntValorDescuento });
			                    //}
			                    //else if (configuracion_transaccion_puntoventa.impuestos_incluidos == true) {
			                    //	detalle.IntValorDescuento = ($("#txtPuntoDeVenta_Detalle_ValorUnitario_Sin_" + (options.row.rowIndex + 1)).dxNumberBox("instance").option().value * txt_hgi_Documento_Descuento) * $("#txtPuntoDeVenta_Detalle_Cantidad_" + (options.row.rowIndex + 1)).dxNumberBox("instance").option().value;
			                    //	$("#txtPuntoDeVenta_Detalle_VrDes_" + documento_idControlProducto_PuntoVenta).dxNumberBox({ value: detalle.IntValorDescuento });
			                    //}
			                },
			                onKeyDown: function (data) {
			                    if (data.event.key == "Enter") {
			                        //% descuento
			                        if ((!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo) && (!configuracion_transaccion_puntoventa.det_capturar_valordesc) && !configuracion_transaccion_puntoventa.det_capturar_pordesc) {
			                            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                                detalle = options.data;
			                                detalle.IntValorUnitario = data.component._parsedValue;
			                                //GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
			                                //$("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                                $('#txtPuntoDeVenta_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
			                            } else {
			                                var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
			                                if (datos[0].accessKey == "si") {
			                                    detalle = options.data;
			                                    detalle.IntValorUnitario = data.component._parsedValue;
			                                    $('#txtPuntoDeVenta_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
			                                    //ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
			                                }
			                            }
			                        }
			                    }
			                }
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto_PuntoVenta,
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
						    .append($('<hidden id="txtPuntoDeVenta_Detalle_ValorUnitario_Sin_' + consecutivoProducto_PuntoVenta + '">' + options.data.IntValorUnitarioSin, + '</hidden>'))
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
			            $('<span type="number"  ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty"  id="txtPuntoDeVenta_Detalle_total_' + consecutivoProducto_PuntoVenta + '">' + FormatoHgi.monto(options.data.IntValorTotal, ptro_gen_valor_decimales_d) + '</span>').appendTo(container);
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
			            $('<div id="txtPuntoDeVenta_Detalle_Porcentaje_Des_' + consecutivoProducto_PuntoVenta + '"></div>').dxNumberBox({
			                readOnly: !configuracion_transaccion_puntoventa.det_capturar_pordesc,
			                value: options.data.IntPorDescuento,
			                name: "txtPuntoDeVenta_Detalle_Porcentaje_Des_" + consecutivoProducto_PuntoVenta,
			                disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
			                inputAttr: {
			                    id: "txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_" + consecutivoProducto_PuntoVenta,
			                    style: "width: 100%; text-align:right;",
			                },
			                tabIndex: Documento_Indice_PuntoVenta,
			                format: {
			                    type: "percent",
			                    precision: ptro_gen_porcentaje_decimales
			                },
			                onFocusOut: function (data) {
			                    if (options.value != data.component._parsedValue) {
			                        detalle = options.data;
			                        detalle.IntPorDescuento = data.component._parsedValue;
			                        options.value = data.component._parsedValue;
			                        Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
			                    }
			                },
			                onKeyDown: function (data) {
			                    if (data.event.key == "Enter") {
			                        //% descuento
			                        if ((!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo) && (!configuracion_transaccion_puntoventa.det_capturar_valordesc)) {
			                            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                                detalle = options.data;
			                                detalle.IntPorDescuento = data.component._parsedValue;
			                                GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
			                                $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                            } else {
			                                var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
			                                if (datos[0].accessKey == "si") {
			                                    detalle = options.data;
			                                    detalle.IntPorDescuento = data.component._parsedValue;
			                                    ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
			                                }
			                            }
			                        }
			                    }
			                }
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto_PuntoVenta,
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
			            $('<div id="txtPuntoDeVenta_Detalle_VrDes_' + consecutivoProducto_PuntoVenta + '"></div>').dxNumberBox({
			                readOnly: !configuracion_transaccion_puntoventa.det_capturar_valordesc,
			                value: options.data.IntValorDescuento,
			                name: "txtPuntoDeVenta_Detalle_VrDes_" + consecutivoProducto_PuntoVenta,
			                disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
			                inputAttr: {
			                    id: "txtPuntoDeVenta_Detalle_VrDes_cursor_" + consecutivoProducto_PuntoVenta,
			                    style: "width: 100%; text-align:right;",
			                },
			                tabIndex: Documento_Indice_PuntoVenta,
			                format: {
			                    type: "fixedPoint",
			                    precision: ptro_gen_valor_decimales_d
			                },
			                onFocusOut: function (data) {
			                    if (options.value != data.component._parsedValue) {
			                        detalle = options.data;
			                        detalle.IntValorDescuento = data.component._parsedValue;
			                        options.value = data.component._parsedValue;
			                        Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
			                    }
			                },
			                onKeyDown: function (data) {
			                    if (data.event.key == "Enter") {
			                        if ((!configuracion_transaccion_puntoventa.det_mostrar_sucursal) && (!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo)) {
			                            if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                                detalle = options.data;
			                                detalle.IntValorDescuento = data.component._parsedValue;
			                                GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
			                                $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                            } else {
			                                var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
			                                if (datos[0].accessKey == "si") {
			                                    detalle = options.data;
			                                    detalle.IntValorDescuento = data.component._parsedValue;
			                                    ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
			                                }
			                            }
			                        }
			                    }
			                }
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto_PuntoVenta,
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
			            $('<span type="number" ' + titulo + ' class="ng-pristine ng-untouched ng-valid ng-empty" id="txtPuntoDeVenta_Detalle_VrIva_' + consecutivoProducto_PuntoVenta + '">' + FormatoHgi.monto(options.data.IntValorIva, ptro_gen_valor_decimales_d) + '</span>').appendTo(container);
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
			            $('<span type="number" ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty" id="txtPuntoDeVenta_Detalle_VrImpuesto_' + consecutivoProducto_PuntoVenta + '">' + FormatoHgi.monto(options.data.IntVrImpuesto1, ptro_gen_valor_decimales) + '</span>').appendTo(container);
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
			            $('<span type="number" ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty" id="txtPuntoDeVenta_Detalle_VrImpuesto2_' + consecutivoProducto_PuntoVenta + '">' + FormatoHgi.monto(options.data.IntVrImpuesto2, ptro_gen_valor_decimales) + '</span>').appendTo(container);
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
			            //Documento_Indice_PuntoVenta++;
			            SrvComboTabla.ObtenerFiltro({
			                Titulo: "Sucursal",
			                Nombre: 'Documento_Detalle_Sucursal_' + consecutivoProducto_PuntoVenta,
			                urlapi2: '/api/Sucursales/Consultar?valida_permiso=false',
			                urlapi3: '/api/Sucursales/ConsultarPorCodigo?valida_permiso=false&codigo_objeto=',
			                ValidarVacio: true,
			                index: Documento_Indice_PuntoVenta,
			                LargoCodigo: 12,
			                //LargoTexto: 7,
			                Ocultar_Lista: true,
			                Valor: options.data.StrSucursal,
			                Contenedor: "gridDocumentos",
			                //Nombre_Function: "TeclaEnterDocumento_Detalle_Sucursal();",
			                //Grupo_Validacion: "ValidarGestionDocumentoDetallePagos_" + consecutivoPagoPos,
			            }).then(function (Datos) {
			                $('<div>').append(Datos).appendTo(container);
			                var index = (options.row.rowIndex + 1);
			                $("#txt_filtro_Documento_Detalle_Sucursal_" + index).change(function (data) {
			                    if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                        detalle = options.data;
			                        detalle.StrSucursal = $(this).val();
			                        //GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
			                        //$("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                        $('#txtPuntoDeVenta_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
			                    } else {
			                        var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
			                        options.data.StrSucursal = $(this).val();
			                        detalle = options.data;
			                        //ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
			                        $('#txtPuntoDeVenta_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
			                    }
			                    if ((!configuracion_transaccion_puntoventa.det_mostrar_ccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo)) {
			                        Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
			                    }
			                    //var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
			                    //options.data.StrSucursal = $(this).val();
			                    //detalle = options.data;
			                    //ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
			                });
			            })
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
			            //Documento_Indice_PuntoVenta++;
			            SrvComboTabla.ObtenerFiltro({
			                Titulo: "Centro de costo",
			                Nombre: 'Documento_Detalle_Ccosto_' + consecutivoProducto_PuntoVenta,
			                urlapi2: '/api/CentrosCostos/Consultar?valida_permiso=false',
			                urlapi3: '/api/CentrosCostos/ConsultarPorCodigo?valida_permiso=false&codigo_objeto=',
			                ValidarVacio: true,
			                index: Documento_Indice_PuntoVenta,
			                LargoCodigo: 12,
			                //LargoTexto: 7,
			                Ocultar_Lista: true,
			                Valor: options.data.StrCCosto,
			                Contenedor: "gridDocumentos",
			                //Nombre_Function: "TeclaEnterDocumentosPago_Detalle_Tercero();",
			                //Grupo_Validacion: "ValidarGestionDocumentoDetallePagos_" + consecutivoPagoPos,
			            }).then(function (Datos) {
			                $('<div>').append(Datos).appendTo(container);
			                var index = (options.row.rowIndex + 1);
			                $("#txt_filtro_Documento_Detalle_Ccosto_" + index).change(function (data) {
			                    if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                        detalle = options.data;
			                        detalle.StrCCosto = $(this).val();
			                        //GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
			                        //$("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                        $('#txtPuntoDeVenta_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
			                    } else {
			                        var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
			                        options.data.StrCCosto = $(this).val();
			                        detalle = options.data;
			                        //ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
			                        $('#txtPuntoDeVenta_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
			                    }
			                    if ((!configuracion_transaccion_puntoventa.det_mostrar_subccosto) && (!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo)) {
			                        Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
			                    }
			                    //var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
			                    ////if (datos[0].accessKey == "si") {
			                    //options.data.StrCCosto = $(this).val();
			                    //detalle = options.data;
			                    //ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
			                    ////}
			                });
			            })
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
			            //Documento_Indice_PuntoVenta++;
			            SrvComboTabla.ObtenerFiltro({
			                Titulo: "Sub Ccosto",
			                Nombre: 'Documento_Detalle_SubCcosto_' + consecutivoProducto_PuntoVenta,
			                urlapi2: '/api/SubCentrosCostos/Consultar?valida_permiso=false',
			                urlapi3: '/api/SubCentrosCostos/ConsultarPorCodigo?valida_permiso=false&codigo_objeto=',
			                ValidarVacio: true,
			                index: Documento_Indice_PuntoVenta,
			                LargoCodigo: 12,
			                //LargoTexto: 7,
			                Ocultar_Lista: true,
			                Valor: options.data.StrSubCCosto,
			                Contenedor: "gridDocumentos"
			                //Nombre_Function: "TeclaEnterDocumentosPago_Detalle_Tercero();",
			                //Grupo_Validacion: "ValidarGestionDocumentoDetallePagos_" + consecutivoPagoPos,
			            }).then(function (Datos) {
			                $('<div>').append(Datos).appendTo(container);
			                var index = (options.row.rowIndex + 1);
			                $("#txt_filtro_Documento_Detalle_SubCcosto_" + index).change(function (data) {
			                    if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                        detalle = options.data;
			                        detalle.StrSubCCosto = $(this).val();
			                        //GuardarDocumentoDetalle_PuntoVenta(detalle, options.row.rowIndex + 1);
			                        //$("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                        $('#txtPuntoDeVenta_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
			                    } else {
			                        var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
			                        options.data.StrSubCCosto = $(this).val();
			                        detalle = options.data;
			                        //ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
			                        $('#txtPuntoDeVenta_Detalle_Boton_' + (options.row.rowIndex + 1)).focus();
			                    }
			                    if ((!configuracion_transaccion_puntoventa.det_mostrar_costo || !configuracion_transaccion_puntoventa.det_capturar_costo)) {
			                        Detalle_Pendiente_Por_Actualizar_PuntoVenta(options.row.rowIndex + 1);
			                    }
			                    //var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
			                    ////if (datos[0].accessKey == "si") {
			                    //options.data.StrSubCCosto = $(this).val();
			                    //detalle = options.data;
			                    //ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
			                    ////}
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
			        disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
			        visible: configuracion_transaccion_puntoventa.det_mostrar_costo,
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            if (configuracion_transaccion_puntoventa.det_mostrar_costo) {
			                Documento_Indice_PuntoVenta++;
			            }
			            $('<div id="txtPuntoDeVenta_Detalle_VrCosto_' + consecutivoProducto_PuntoVenta + '"></div>').dxNumberBox({
			                readOnly: !configuracion_transaccion_puntoventa.det_capturar_costo,
			                value: options.data.IntValorCosto,
			                name: "txtPuntoDeVenta_Detalle_VrCosto_" + consecutivoProducto_PuntoVenta,
			                disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
			                inputAttr: {
			                    id: "txtPuntoDeVenta_Detalle_VrCosto_cursor_" + consecutivoProducto_PuntoVenta,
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
			                            var datos = $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1));
			                            if (datos[0].accessKey == "si") {
			                                detalle = options.data;
			                                detalle.IntValorCosto = data.component._parsedValue;
			                                ActualizarDocumentoDetalle_PuntoVenta(detalle, (options.row.rowIndex + 1));
			                            }
			                        }
			                    }
			                }
			            }).dxValidator({
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto_PuntoVenta,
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
			            var titulo = "title = '" + FormatoHgi.monto(options.data.IntValorImpPlastico) + "'";
			            $('<span type="number" ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty" id="txtPuntoDeVenta_Detalle_VrImpPlastico_' + consecutivoProducto + '">' + FormatoHgi.monto(options.data.IntValorImpPlastico, ptro_gen_valor_decimales_d) + '</span>').appendTo(container);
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
			        //disabled: (!data.habilitar_documento) ? !data.habilitar_documento : (configuracion_transaccion_puntoventa.compra_electronica) ? true : false,
			        cellTemplate: function (container, options) {
			            var titulo = "title = '" + FormatoHgi.monto(options.data.IntTotal, ptro_gen_valor_decimales_d) + "'";
			            $('<span type="number"  ' + titulo + 'class="ng-pristine ng-untouched ng-valid ng-empty"  id="txtPuntoDeVenta_Detalle_totalF_' + consecutivoProducto_PuntoVenta + '">' + FormatoHgi.monto(options.data.IntTotal, ptro_gen_valor_decimales_d) + '</span>').appendTo(container);
			        },
			    },

			    //Botón Guardar
			    {
			        width: "7%",
			        disabled: !data.habilitar_documento,
			        alignment: 'center',
			        cssClass: "remover_padding centrarTextoVerticalmente",
			        cellTemplate: function (container, options) {
			            //Documento_Indice_PuntoVenta++;
			            $("<div id='txtPuntoDeVenta_Detalle_Boton_" + consecutivoProducto_PuntoVenta + "' style='display:none;'></div>").dxButton({
			                icon: "check",
			                type: "success",
			                name: "txtPuntoDeVenta_Detalle_Boton" + consecutivoProducto_PuntoVenta,
			                id: "txtPuntoDeVenta_Detalle_Boton" + consecutivoProducto_PuntoVenta,
			                tabIndex: Documento_Indice_PuntoVenta + 1,
			                disabled: !data.habilitar_documento,
			                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto_PuntoVenta,
			                inputAttr: {
			                    id: "txtPuntoDeVenta_Detalle_Boton" + consecutivoProducto_PuntoVenta,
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
			                                if (configuracion_transaccion_puntoventa.control_existencias == 2 && v.message == "Saldo Inexistente") {
			                                    permite_guardar = false;
			                                    DevExpress.ui.notify(v.message, 'error', 3000);
			                                    setTimeout(function () {
			                                        $("#txtPuntoDeVenta_Detalle_Cantidad_cursor_" + index).focus();
			                                    }, 500);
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
			                                                $("#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_" + index).focus();
			                                                break;
			                                            case " Precio por Debajo Del costo":
			                                                $("#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_" + index).focus();
			                                                break;
			                                            case "Precio por debajo del Registrado al Producto":
			                                                $("#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_" + index).focus();
			                                                break;
			                                            case "Saldo Inexistente":
			                                                $("#txtPuntoDeVenta_Detalle_Cantidad_cursor_" + index).focus();
			                                                break;
			                                            default:
			                                                // code block
			                                        }
			                                    }, 500);
			                                    throw "Salir del forEach";
			                                }
			                            });
			                        } catch (e) { }
			                        if (permite_guardar) {
			                            GuardaOActualiza(options);
			                        }
			                    }
			                },
			                onContentReady: function (e) {
			                    setTimeout(function () {
			                        $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                    }
							    , 200);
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
			            Eliminar = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "" && data.habilitar_documento) ? "visibility" : "hidden";
			            $("<div>")
					    .append($('<a style="visibility:' + Eliminar + '; text-decoration: none;" title="Eliminar Producto" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
					        onClick: function () {
					            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDetalle, options.data.IdSeguridad);
					        }
					    }).removeClass("dx-button dx-button-normal dx-widget")
					    ).appendTo(container);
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
				            return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
				        }
				    },
				    {
				        column: "IntValorTotal",
				        summaryType: "sum",
				        displayFormat: "{0}",
				        customizeText: function (data) {
				            return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
				        }
				    },
                    {
                        column: "IntValorIva",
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
				        name: "diferencia",
				        column: "IntTotal",
				        summaryType: "sum",
				        displayFormat: "$ {0}",
				        cssClass: "DifenciaPagoDocumentos",
				        customizeText: function (data) {
				            return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
				        }
				    },
                ]
            }

        });

        //Crear Nueva linea en blanco
        CrearNuevoDetalle_PuntoVenta(detalle_en_blanco.detalles);

        //// Agregar fila vacía
        //setTimeout(function () {                
        //    $("#PuntoDeVenta_GridProductos").dxDataGrid("instance").addRow();
        //    //PuntoDeVenta_ModalPagoDocumento_gridMovimientos.addRow();    
        //    // Enfocar línea vacía
        //    //PuntoDeVenta_ModalPagoDocumento_gridMovimientos.option('focusedRowKey', "");
        //}, 200);

        setTimeout(function () {
            $('#PuntoDeVenta_GridProductos input[accesskey="codigo_producto"]:last').focus();
        }, 500);
    }

    //$("#PuntoDeVenta_GridProductos").on("keydown", function (e) {
    //    if (e.which === 114) {
    //        e.preventDefault();
    //        abrirModal('PuntoDeVenta_ModalPagoDocumento');

    //        ConsultarPagosDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento);

    //        imagen_de_carga = false;
    //        SrvDocumentos.ObtenerPorDocumentoPagoPos(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento).then(function (data) {
    //            ConsultarDocumentosPagoPos(data);
    //            imagen_de_carga = true;
    //        });
    //    }
    //});

    //// Función para mostrar el código y nombre del producto al mismo tiempo en el grid de productos
    //function getDisplayExpr(item) {
    //    if (!item) {
    //        return '';
    //    }

    //    return `${item.Codigo} - ${item.Descripcion}`;
    //}
    function IrAlSiguienteRegistro_PuntoVenta(index) {
        var producto_gratis = (configuracion_transaccion_puntoventa.det_mostrar_producto_gratis) ? false : true;
        //var bien_cubierto = (configuracion_transaccion_puntoventa.det_producto_cubierto) ? false : true;
        var muestra_lote = (configuracion_transaccion_puntoventa.det_mostrar_lote || Valores_Defecto.IntInventarioLote) ? false : true;
        var muestra_talla = (configuracion_transaccion_puntoventa.det_mostrar_talla || Valores_Defecto.IntInvTalla) ? false : true;
        var muestra_color = (configuracion_transaccion_puntoventa.det_mostrar_color || Valores_Defecto.IntInvColor) ? false : true;
        var muestra_serie = (configuracion_transaccion_puntoventa.det_mostrar_serie) ? false : true;
        var muestra_serie1 = (configuracion_transaccion_puntoventa.det_mostrar_serie1) ? false : true;
        var muestra_serie2 = (configuracion_transaccion_puntoventa.det_mostrar_serie2) ? false : true;
        var muestra_serie3 = (configuracion_transaccion_puntoventa.det_mostrar_serie3) ? false : true;
        var cantidad = (configuracion_transaccion_puntoventa.compra_electronica || configuracion_transaccion_puntoventa.det_asume_cantidad == 1 || (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor == 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor == 1)) ? true : false;
        var muestra_factor = (configuracion_transaccion_puntoventa.det_mostrar_factor && configuracion_transaccion_puntoventa.asigna_factor == 2) ? false : true;
        var valor_unitario = (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) ? false : true;
        var descuento = (configuracion_transaccion_puntoventa.det_capturar_pordesc) ? false : true;
        var valor_descuento = (configuracion_transaccion_puntoventa.det_capturar_valordesc) ? false : true;
        var muestra_sucursal = (configuracion_transaccion_puntoventa.det_mostrar_sucursal) ? false : true;
        var muestra_ccosto = (configuracion_transaccion_puntoventa.det_mostrar_ccosto) ? false : true;
        var muestra_subccosto = (configuracion_transaccion_puntoventa.det_mostrar_subccosto) ? false : true;
        var muestra_costo = (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) ? false : true;


        if (producto_gratis && muestra_lote && muestra_talla && muestra_color && muestra_serie && muestra_serie1 && muestra_serie2 && muestra_serie3 && cantidad && muestra_factor && valor_unitario && descuento && valor_descuento && muestra_sucursal && muestra_ccosto && muestra_subccosto) {
            if (ValidarCodigo(index)) {
                document.getElementById("txtPuntoDeVenta_Detalle_Boton_" + index).click();
            }
        }

        //else {
        //    if (configuracion_transaccion_puntoventa.det_asume_cantidad != 1) {
        //        $('#txtPuntoDeVenta_Detalle_Cantidad_' + index).focus();
        //    } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
        //        $('#txtPuntoDeVenta_Detalle_ValorUnitario_' + index).focus();
        //    } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
        //        $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_' + index).focus();
        //    } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
        //        $('#txtPuntoDeVenta_Detalle_VrDes_' + index).focus();
        //    }
        //}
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
        detalle.IntValorUnitario = $('#txtPuntoDeVenta_Detalle_ValorUnitario_' + (options.row.rowIndex + 1)).dxNumberBox("instance").option().value;
        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
            //Crear Nuevo Detalle
            detalle = {
                "IntTransaccion": txt_hgi_PuntoDeVenta_Transaccion,
                "IntDocumento": txt_hgi_PuntoDeVenta_Documento,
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
                "StrSerie": detalle.StrSerie,
                "StrSerie1": detalle.StrSerie1,
                "StrSerie2": detalle.StrSerie2,
                "StrSerie3": detalle.StrSerie3,
            }

            angular.element('#PuntoDeVentaController').scope().GuardarDetalleDocumentoCtrl(detalle);

            $("#txtPuntoDeVenta_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();


        } else {
            //ActualizarDocumentoDetalle_PuntoVenta(options.data, (options.row.rowIndex + 1));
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
        $("#lblPuntoDeVenta_existencia").text("");
        SrvDocumentos.EliminarDetalle(IdSeguridad).then(function (data) {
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

        });
    }

    /// TOTALES
    //Campos de totales y observaciones
    $("#PuntoDeVenta_Observaciones").dxTextArea({
        value: "",
        onValueChanged: function (data) {
            txt_hgi_documento_observaciones = data.value;
        }
    }).dxTextArea("instance");

    $("#PuntoDeVenta_Totales_Manuales").dxRadioGroup({
        items: datos_totales_manuales,
        layout: "horizontal",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        disabled: !configuracion_transaccion_puntoventa.encabezado_totales_manuales,
        value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, txt_hgi_documento_totales_manuales)].Codigo,
        onValueChanged: function (data) {
            txt_hgi_documento_totales_manuales = data.value;

            //if (txt_hgi_documento_totales_manuales == 1) {
            //    $("#txtDocumento_RteFte").dxNumberBox({
            //        readOnly: false,
            //    });

            //    $("#txtDocumento_RetIva").dxNumberBox({
            //        readOnly: false,
            //    });
            //}


        },
        //onContentReady: function (data) {
        //	txt_hgi_documento_totales_manuales = datos_totales_manuales[SeleccionarItem(datos_totales_manuales, datos.IntModoGral)].Codigo;

        //$('#PuntoDeVenta_Totales_Manuales').keydown(function (data) {
        //	if (data.keyCode == 13 || data.keyCode == 113) {
        //		TeclaEnterParametrosGenerales("PuntoDeVenta_Totales_Manuales");
        //	}
        //});
        //},
    });

    //$("#txtDocumento_RteFte").dxNumberBox({
    //    readOnly: true,
    //    value: 0,
    //    format: {
    //        type: "fixedPoint",
    //        precision: ptro_gen_valor_decimales
    //    },
    //    inputAttr: {
    //        style: "width: 100%; text-align:right;",
    //    },
    //});

    //$("#txtDocumento_RetIva").dxNumberBox({
    //    readOnly: true,
    //    value: 0,
    //    format: {
    //        type: "fixedPoint",
    //        precision: ptro_gen_valor_decimales
    //    },
    //    inputAttr: {
    //        style: "width: 100%; text-align:right;",
    //    },
    //});

    //$("#txtDocumento_AutReteF").dxNumberBox({
    //    readOnly: true,
    //    value: 0,
    //    format: {
    //        type: "fixedPoint",
    //        precision: ptro_gen_valor_decimales
    //    },
    //    inputAttr: {
    //        style: "width: 100%; text-align:right;",
    //    },
    //});

    //$("#txtDocumento_RetIca").dxNumberBox({
    //    readOnly: true,
    //    value: 0,
    //    format: {
    //        type: "fixedPoint",
    //        precision: ptro_gen_valor_decimales
    //    },
    //    inputAttr: {
    //        style: "width: 100%; text-align:right;",
    //    },
    //});

    //$("#txtDocumento_Neto").dxNumberBox({
    //    readOnly: true,
    //    value: 0,
    //    format: {
    //        type: "fixedPoint",
    //        precision: ptro_gen_valor_decimales
    //    },
    //    inputAttr: {
    //        style: "width: 100%; text-align:right;",
    //    },
    //});

    $("#PuntoDeVenta_Valor").dxNumberBox({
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
    });

    //Botón guardar
    $("#PuntoDeVenta_BtnGuardarDocumento").dxButton({
        icon: "save",
        text: "Guardar",
        type: "success",
        validationGroup: ValidarPuntoDeVenta,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarEncabezado_PuntoVenta();
                //Se debe Validar si se va a colocar dentro del tecla enter del tercero
                $rootScope.PuntoDeVenta_ConsultarProductos();
                $rootScope.ConsultarLotes_PuntoDeVenta("");
                $rootScope.ConsultarTallas_PuntoDeVenta("", "");
                $rootScope.ConsultarColores_PuntoDeVenta("", "", "");
            } else {
                abrirModal("modal_Documento_validacion");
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
                LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDocumento, txt_hgi_Documento_idSeguridad);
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
                    LoadSwalBasic('error', 'Proceso', data, 'btn btn-danger', 'Aceptar');
                }
                $("#lblPuntoDeVenta_UltimoDocumento").text('');
                Set_PuntoDeVenta_Transaccion('');
                txt_hgi_PuntoDeVenta_Documento = "";
                //$("#txtPuntoDeVenta_Documento").val('');
                $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: '' });

                // Limpiar formulario
                PuntoDeVenta_LimpiarDocumento();
            } catch (e) {
                //Se coloca esta validación ya que no siempre llega esta propiedad
            }
            PuntoDeVenta_IrGestion();

            // Enfocar campo Transacciones
            PuntoDeVenta_Transaccion.focus();

            //$rootScope.ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_PuntoDeVenta_Tercero);
        });
    }

    // Botón Cerrar
    $("#PuntoDeVenta_BtnSalir").dxButton({
        icon: "fas fa-sign-out-alt",
        text: "Salir",
        type: "default",
        onClick: function (e) {
            // Salir de la caja e ir al modal de Seleccionar caja
            //PuntoDeVenta_IrElegirCaja();
            //$rootScope.ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_PuntoDeVenta_Tercero);

            // Enfocar campo Caja del modal Seleccionar caja
            //PuntoDeVenta_ModalSeleccionarCaja_Caja.focus();

            // Salir de pantalla completa
            salirPantallaCompleta();

            if ((txt_hgi_PuntoDeVenta_Documento == null || txt_hgi_PuntoDeVenta_Documento == undefined || txt_hgi_PuntoDeVenta_Documento == '') || (txt_hgi_PuntoDeVenta_Transaccion == null || txt_hgi_PuntoDeVenta_Transaccion == undefined || txt_hgi_PuntoDeVenta_Transaccion == '')) {
                $('#TabsMenu .dx-item.dx-tab.dx-tab-selected .dx-icon-close').click();
            } else {
                SrvDocumentos.ObtenerDocTempSinDetalle(Datos_PuntoDeVenta_StrIdCaja, txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento).then(function (res) {
                    $('#TabsMenu .dx-item.dx-tab.dx-tab-selected .dx-icon-close').click();
                });
            }
        }
    });

    // Botón Abrir pantalla completa
    $("#PuntoDeVenta_BtnEntrarFullPantalla").dxButton({
        icon: "fullscreen",
        text: "Abrir pantalla completa",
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
        text: "Salir de pantalla completa",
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
            $("#lblPuntoDeVenta_UltimoDocumento").text('');
            Set_PuntoDeVenta_Transaccion('');
            txt_hgi_PuntoDeVenta_Documento = "";
            //$("#txtPuntoDeVenta_Documento").val('');
            $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: '' });

            // Limpiar formulario
            PuntoDeVenta_LimpiarDocumento();
            // 
            DocumentosIrAGestion();

            // Enfocar campo Transacciones
            var indexTransaccion = $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().tabIndex;
            indexTransaccion = indexTransaccion - 1;
            envia_foco_al_siguiente_campo(indexTransaccion);
        }
    });

    // Botón Imprimir documento
    $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({
        icon: "print",
        text: "Imprimir",
        visible: false,
        onClick: function (e) {
            Documento_impreso = true;
            //Actualizar Documento antes de enviar a la DIAN
            try {
                SrvDocumentos.RecalcularValores(txt_hgi_Documento_idSeguridad).then(function (data) {
                    if (configuracion_transaccion_puntoventa.tipo_documento > 0) {

                        if (url_pdf != "" && url_pdf != undefined && url_pdf != null) {
                            $.ajax({
                                url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosElectronicos/ObtenerURLArchivo', type: 'POST',
                                data: {
                                    id_transaccion: txt_hgi_PuntoDeVenta_Transaccion,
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
                            SrvDocumentosElectronicos.ObtenerDocumento(txt_hgi_Documento_idSeguridad, txt_hgi_PuntoDeVenta_Transaccion).then(function (data) {

                                //PuntoDeVenta_ConsultarDocumento(txt_hgi_Documento_idSeguridad);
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
                                    id_seguridad: txt_hgi_Documento_idSeguridad,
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
    //        //Documento_impreso = true;
    //        //Actualizar Documento antes de enviar a la DIAN
    //        //try {
    //        //    SrvDocumentos.RecalcularValores(txt_hgi_Documento_idSeguridad).then(function (data) {
    //        //        if (configuracion_transaccion_puntoventa.tipo_documento > 0) {

    //        //            if (url_pdf != "" && url_pdf != undefined && url_pdf != null) {
    //        //                $.ajax({
    //        //                    url: sessionStorage.getItem("RutaServicios") + '/api/DocumentosElectronicos/ObtenerURLArchivo', type: 'POST',
    //        //                    data: {
    //        //                        id_transaccion: txt_hgi_PuntoDeVenta_Transaccion,
    //        //                        doc_idSeguridad: txt_hgi_Documento_idSeguridad,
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
    //        //                SrvDocumentosElectronicos.ObtenerDocumento(txt_hgi_Documento_idSeguridad, txt_hgi_PuntoDeVenta_Transaccion).then(function (data) {

    //        //                    //PuntoDeVenta_ConsultarDocumento(txt_hgi_Documento_idSeguridad);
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
    //        //                        id_seguridad: txt_hgi_Documento_idSeguridad,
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
    // Base
    $(".EstadoMovimientosCaja_Base_puntoVenta").dxNumberBox({
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "padding: 0; text-align:right; font-size: 16px;",
        },
    });

    // Ventas
    $(".EstadoMovimientosCaja_Ventas_puntoVenta").dxNumberBox({
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "padding: 0; text-align:right; font-size: 16px;",
            class: 'text-green',
        },
    });

    // Recaudos
    //$(".EstadoMovimientosCaja_Recaudos_puntoVenta").dxNumberBox({
    //    readOnly: true,
    //    value: 0,
    //    format: {
    //        type: "fixedPoint",
    //        precision: ptro_gen_valor_decimales
    //    },
    //    inputAttr: {
    //        style: "padding: 0; text-align:right; font-size: 16px;",
    //        class: 'text-green',
    //    },
    //});

    // Ventas crédito
    //$(".EstadoMovimientosCaja_VentasCredito_puntoVenta").dxNumberBox({
    //    readOnly: true,
    //    value: 0,
    //    format: {
    //        type: "fixedPoint",
    //        precision: ptro_gen_valor_decimales
    //    },
    //    inputAttr: {
    //        style: "padding: 0; text-align:right; font-size: 16px;",
    //        class: 'text-danger',
    //    },
    //});

    // Retiros
    $(".EstadoMovimientosCaja_Retiros_puntoVenta").dxNumberBox({
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "padding: 0; text-align:right; font-size: 16px;",
            class: 'text-danger',
        },
    });

    // Saldo
    $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox({
        readOnly: true,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        inputAttr: {
            style: "padding: 0; font-size: 1.15rem; font-weight: 700; text-align: right;",
        },
    });

    // Botón Estado caja
    $("#BtnPuntoDeVenta_EstadoCaja").dxButton({
        icon: "fas fa-file-invoice-dollar",
        text: "Estado caja",
        type: "default",
        visible: false,
        onClick: function (e) {
            popup_estadocaja.show();
            // Mostrar Estado caja
            $(".estado_caja_container_puntoVenta").show();
            Maestro_MovimientosCaja_ObtenerEstadoCaja(Datos_PuntoDeVenta_StrIdCaja);
        }
    });

    // Botón Recaudos
    //$("#BtnPuntoDeVenta_Recaudos").dxButton({
    //    icon: "print",
    //    text: "Recaudos",
    //    type: "success",
    //    visible: true,
    //    onClick: function (e) { }
    //});

    // Botón Retiro parcial
    $("#BtnPuntoDeVenta_RetiroParcial").dxButton({
        icon: "print",
        text: "Retiro parcial",
        visible: true,
        onClick: function (e) {
            imagen_de_carga = false;
            SrvCajas.ConsultarPorId(Datos_PuntoDeVenta_StrIdCaja).then(function (resp) {

                imagen_de_carga = true;

                saldo_caja = resp.Datos.IntSaldo;
                retiro_caja = resp.Datos.IntRetiros;
                Maestro_MovimientosCaja_ActualizarEstadoCaja(resp);

                if (saldo_caja == 0) {
                    LoadSwalBasic('warning', 'Notificación', 'No hay saldos para realizar retiros', 'btn btn-warning', 'Aceptar');
                } else {
                    popup_retirocaja.show();

                    if (PerfilAdmin) {
                        // Ajustar posición contenedores
                        $(".container_left").removeClass("col-12").addClass("col-6");
                        $(".container_right").removeClass("col-12").addClass("col-6");
                        // Mostrar Estado caja
                        $(".estado_caja_container_puntoVenta").show();
                        Maestro_MovimientosCaja_ObtenerEstadoCaja(Datos_PuntoDeVenta_StrIdCaja);
                    } else {
                        SrvOpcionesPorUsuario.ConsultarPorCodigo('2640212').then(function (resp) {

                            var modal_permisosUsuario = resp;

                            // Obtener el estado de la caja
                            Maestro_MovimientosCaja_ObtenerEstadoCaja(Datos_PuntoDeVenta_StrIdCaja);

                            // Validar si se obtuvieron permisos del usuario
                            if (modal_permisosUsuario) {
                                // Validar si el usuario tiene permisos de Gestión sobre Movimientos de Caja
                                if (modal_permisosUsuario[0].Gestion == true) {
                                    // Ajustar posición contenedores
                                    $(".container_left").removeClass("col-12").addClass("col-6");
                                    $(".container_right").removeClass("col-12").addClass("col-6");
                                    // Mostrar Estado caja
                                    $(".estado_caja_container_puntoVenta").show();
                                }
                            }
                        });
                    }

                    $(".AbrirCaja_StrIdCaja_puntoVenta").dxLookup({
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
                        tabIndex: 402125,
                        onValueChanged: function (data) {
                            Datos_PuntoDeVenta_Detalle_DocRef = data.value;
                        },
                    });

                    $('.AbrirCaja_Observaciones_puntoVenta').dxTextArea({
                        tabIndex: 402126,
                        height: 80,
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
        text: "Cerrar caja",
        type: "danger",
        //validationGroup: ValidarPuntoDeVenta,
        onClick: function (e) {
            imagen_de_carga = false;
            SrvCajas.ConsultarPorId(Datos_PuntoDeVenta_StrIdCaja).then(function (resp) {

                imagen_de_carga = true;

                saldo_caja = resp.Datos.IntSaldo;
                retiro_caja = resp.Datos.IntRetiros;
                Maestro_MovimientosCaja_ActualizarEstadoCaja(resp);

                popup_cerrarcaja.show();

                if (PerfilAdmin) {
                    // Ajustar posición contenedores
                    $(".container_left").removeClass("col-12").addClass("col-6");
                    $(".container_right").removeClass("col-12").addClass("col-6");
                    // Mostrar Estado caja
                    $(".estado_caja_container_puntoVenta").show();
                    Maestro_MovimientosCaja_ObtenerEstadoCaja(Datos_PuntoDeVenta_StrIdCaja);
                } else {
                    SrvOpcionesPorUsuario.ConsultarPorCodigo('2640212').then(function (resp) {

                        var modal_permisosUsuario = resp;

                        // Obtener el estado de la caja
                        Maestro_MovimientosCaja_ObtenerEstadoCaja(Datos_PuntoDeVenta_StrIdCaja);

                        // Validar si se obtuvieron permisos del usuario
                        if (modal_permisosUsuario) {
                            // Validar si el usuario tiene permisos de Gestión sobre Movimientos de Caja
                            if (modal_permisosUsuario[0].Gestion == true) {
                                // Ajustar posición contenedores
                                $(".container_left").removeClass("col-12").addClass("col-6");
                                $(".container_right").removeClass("col-12").addClass("col-6");
                                // Mostrar Estado caja
                                $(".estado_caja_container_puntoVenta").show();
                            }
                        }
                    });
                }

                $(".AbrirCaja_StrIdCaja_puntoVenta").dxLookup({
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
                    tabIndex: 402125,
                    onValueChanged: function (data) {
                        Datos_PuntoDeVenta_Detalle_DocRef = data.value;
                    },
                });

                $('.AbrirCaja_Observaciones_puntoVenta').dxTextArea({
                    tabIndex: 402126,
                    height: 80,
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
                        SrvDocumentos.ObtenerDocPendientes(Datos_PuntoDeVenta_StrIdCaja).then(function (res) {
                            if (res.Datos.length == 0) {
                                if (caja_permiteCierreSalgo) {
                                    $("#gridDetalleCierre_puntoVenta").dxDataGrid("instance").saveEditData();
                                } else {
                                    var saldo = $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox("instance").option().value;
                                    if (saldo == 0) {
                                        $("#gridDetalleCierre_puntoVenta").dxDataGrid("instance").saveEditData();
                                    } else {
                                        LoadSwalBasic('error', 'Notificación', 'La caja no esta cuadrada', 'btn btn-danger', 'Aceptar');
                                    }
                                }
                            } else {
                                var documentosPendientesInfo = res.Datos.map(function (doc) {
                                    return '<strong>Transacción: </strong>' + doc.IntTransaccion + '&nbsp;&nbsp;&nbsp;--&nbsp;&nbsp;&nbsp;' + '<strong>Documento: </strong>' + doc.IntDocumento;
                                }).join('<hr style="margin-top: 3px !important; margin-bottom: 3px !important; width:60% !important">');
                                LoadSwalBasic('warning', 'Notificación', 'Los siguientes documentos temporales se encuentran pendientes por gestionar. Favor revisar y finalizar estos documentos para poder realizar el cierre de esta caja.<br><br>' + documentosPendientesInfo, 'btn btn-warning', 'Aceptar');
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
        text: "PAGO",
        icon: "money",
        visible: false,
        onClick: function (e) {
            if (puntoDeVenta_valorTope != 0) {
                if (saldo_caja > puntoDeVenta_valorTope) {
                    LoadSwalConfirm2('warning', 'Notificación', 'Esta sobrepasando el tope de la caja', 'btn btn-warning', 'Aceptar', CickBtnPago);
                } else {
                    CickBtnPago();
                }
            } else {
                CickBtnPago();
            }
        }
    });

    function CickBtnPago() {
        // Validar si el documento está vacío
        if (txt_hgi_PuntoDeVenta_Documento == "" || txt_hgi_PuntoDeVenta_Documento == null) {
            DevExpress.ui.notify("El documento no puede estar vacío.", 'error', 3000);
            return;
        }

        // Abrir modal Documentos pago
        abrirModal('PuntoDeVenta_ModalPagoDocumento');

        ConsultarPagosDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento);

        imagen_de_carga = false;
        SrvDocumentos.ObtenerPorDocumentoPagoPos(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento).then(function (data) {
            ConsultarDocumentosPagoPos(data);
            imagen_de_carga = true;
        });
    }

    $("#PuntoDeVenta_BtnAjuste").dxButton({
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
            //$("#txtPuntoDeVenta_Documento").val(data.IntDocumento);
            $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.IntDocumento });

            txt_hgi_PuntoDeVenta_Documento = data.IntDocumento;
            txt_hgi_Documento_idSeguridad = data.IdSeguridad;
            ConsultarDetalleProductos_PuntoVenta(data);
        });
    }

    //
    $scope.ConsultarDocumentoCtrl = function () {
        PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento);
    }

    // Consultar Documento
    PuntoDeVenta_ConsultarDocumento = function (Codigo, Imprime) {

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

        SrvDocumentos.ObtenerPorDocumento(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento).then(function (data) {
            $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: data.inactivar_btnimprimir });
            $("#PuntoDeVenta_BtnPago").dxButton({ visible: data.habilitar_btnpago, disabled: !data.habilitar_btnpago });

            //Se debe Validar si se va a colocar dentro del tecla enter del tercero
            txt_hgi_PuntoDeVenta_Tercero = data.StrTercero;
            txt_hgi_PuntoDeVenta_Vendedor = data.StrDVendedor;
            txt_hgi_PuntoDeVenta_Parametro1 = data.StrParametroDoc;
            txt_hgi_PuntoDeVenta_Bodega = data.IntBodega;
            txt_hgi_PuntoDeVenta_Bodega_D = data.IntBodegaDes;
            txt_hgi_Documento_idSeguridad = data.IdSeguridad;
            $rootScope.PuntoDeVenta_ConsultarProductos();
            $rootScope.ConsultarLotes_PuntoDeVenta("");
            $rootScope.ConsultarTallas_PuntoDeVenta("", "");
            $rootScope.ConsultarColores_PuntoDeVenta("", "", "");

            console.log(data.habilitar_btndian)
            if (data.facturae.IntEstado == 0) {
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({
                    items: opciones_btndian2,
                    disabled: !data.habilitar_btndian
                });
            } else {
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({
                    items: opciones_btndian,
                    visible: true,
                    disabled: false
                });
            }

            $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ visible: true });

            //$("#txtPuntoDeVenta_Documento").val(data.IntDocumento);
            $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.IntDocumento });

            try {
                ConsultarDetalleProductos_PuntoVenta(data);
            } catch (e) { }

            try {
                LlenarEncabezado_Documento_PuntoVenta(data);
            } catch (e) { }

            try {
                ValidaTopeUVT(data.IntSubtotal);
            } catch (e) { }

            //Si se consulta documento para imprimir
            if (Imprime) {
                $("#PuntoDeVenta_BtnImprimirDocumento").click();
                setTimeout(function () {
                    if (configuracion_transaccion_puntoventa.crea_encabezado_doc) {
                        $scope.PuntoDeVenta_ObtenerConfiguracionTransaccion(txt_hgi_PuntoDeVenta_Transaccion);
                    }
                }, 1000);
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

                // Limpiar dataGrid anexos
                //ConsultarAnexos(codigo_transaccion, datos.ultimo_consecutivo);	// Por optimización, cambiar por la función de refresh()

                $("#tabs_documento_General").addClass("active");
                $("#tabs_documento_content_General").addClass("active");
                $('#tabs_documento_General').click();
                $('#txt_filtro_PuntoDeVenta_Tercero').focus();

                $("#lblPuntoDeVenta_UltimoDocumento").text(datos.ultimo_consecutivo);
                //Se valida si manesa control de consecutivo
                documento_maneja_consecutivo = datos.maneja_consecutivo;
                //if (datos.maneja_consecutivo) {
                //$("#txtPuntoDeVenta_Documento").val(datos.ultimo_consecutivo + 1); //datos.ultimo_consecutivo
                //txt_hgi_PuntoDeVenta_Documento = datos.ultimo_consecutivo + 1;
                //}					

                configuracion_transaccion_puntoventa = datos;

                PuntoDeVenta_LimpiarDocumento();

                //Envia los datos de configuración al metodo que configura el documento según la trnasacción
                ConfiguraDocumentoTransaccion_PuntoVenta(datos);

                consecutivoProducto_PuntoVenta = 0;
                ConsultarDetalleProductos_PuntoVenta("");

                ////Edición del formulario desde la lista de documentos
                //if (documento != "" && documento != undefined) {
                //	txt_hgi_Documento_idSeguridad = documento.IdSeguridad;
                //	txt_hgi_PuntoDeVenta_Documento = documento.IntDocumento;

                //	$("#txtPuntoDeVenta_Documento").val(documento.IntDocumento);
                //	try {
                //		ConsultarDetalleProductos_PuntoVenta(documento);
                //	} catch (e) { }
                //	try {
                //		LlenarEncabezado_Documento_PuntoVenta(documento);
                //	} catch (e) { }
                //}

                //Configura los indices de los campos
                PuntoDeVenta_OrdenarIndexCampos();

                // Enfocar campo lista Terceros
                //$('#txt_filtro_PuntoDeVenta_Tercero').focus();
                //setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Tercero').focus(); }, 1000);



                //var indexTransacciones = $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().tabIndex;

                //envia_foco_al_siguiente_campo(indexTransacciones);
                //setTimeout(function () { envia_foco_al_siguiente_campo(indexTransacciones); }, 1000);

                var indexdocnew = $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox("instance").option().tabIndex;

                envia_foco_al_siguiente_campo(indexdocnew);
                setTimeout(function () { envia_foco_al_siguiente_campo(indexdocnew); }, 1000);

                //$("#PuntoDeVenta_Tercero").dxLookup({ focus: true });
                //var listaDocumentoTercero = $("#PuntoDeVenta_Tercero").dxLookup("instance");
                //listaDocumentoTercero.focus();
            });
        });
    }

    function focusFecha_PuntoVenta() {
        $('#PuntoDeVenta_txtDocumento_Fecha').focus();
    }

    function llenarSoloTotales_PuntoVenta(data) {

        $("#PuntoDeVenta_Observaciones").dxTextArea({ value: data.StrObservaciones });

        $("#PuntoDeVenta_Totales_Manuales").dxRadioGroup({ value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, data.IntTotalesManual)].Codigo });

        //$("#txtDocumento_RteFte").dxNumberBox({
        //    readOnly: true,
        //    value: data.IntRetFte,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});

        //$("#txtDocumento_RetIva").dxNumberBox({
        //    readOnly: true,
        //    value: data.IntRetIva,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});

        //$("#txtDocumento_AutReteF").dxNumberBox({
        //    readOnly: true,
        //    value: data.IntRetCree,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});

        //$("#txtDocumento_RetIca").dxNumberBox(
        //{
        //    readOnly: true,
        //    value: data.IntRetIca,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});

        //$("#txtDocumento_Neto").dxNumberBox(
        //{
        //    readOnly: true,
        //    value: data.IntNeto,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});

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

        ValidaTopeUVT(data.IntSubtotal);
    }

    //LLenar Encabezado = Cargar documento
    function LlenarEncabezado_Documento_PuntoVenta(data) {
        // Imprimir en lote: Inhabilitado temporalmente porque no se ha terminado la funcionalidad
        //// Anexos
        //// Validar si transacción maneja Anexos
        //if (data['IntTransaccion'] != '' && configuracion_transaccion_puntoventa.transaccion_maneja_anexo == true) {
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

        $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ visible: data.Permiso.Imprimir, disabled: data.inactivar_btnimprimir });

        $("#PuntoDeVenta_BtnEliminarDocumento").dxButton({ visible: true });

        //// Validar estado opción Impresión en Lote para de-habilitar botón en consecuencia
        //$("#BtnImprimirDocumentoLote").dxButton({
        //	visible: configuracion_transaccion_puntoventa.permite_impresion_lote
        //});

        url_pdf = data.facturae.StrRutaPDF;
        url_xml = data.facturae.StrRutaXML;
        //url_auditoria = data.facturae.StrUrlAuditoria;

        if (configuracion_transaccion_puntoventa.tipo_documento != 0) {
            console.log(data.habilitar_btndian)

            if (data.facturae.IntEstado == 0) {
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({
                    items: opciones_btndian2,
                    visible: true,
                    disabled: !data.habilitar_btndian
                });
            } else {
                $("#PuntoDeVenta_BtnDian").dxDropDownButton({
                    items: opciones_btndian,
                    visible: true,
                    disabled: false
                });
            }
        }


        //if (configuracion_transaccion_puntoventa.punto_venta == true) {
        //    console.log("bloquea")
        //    console.log(data.habilitar_btnpago)
        //    $("#PuntoDeVenta_BtnPago").dxButton({
        //        //visible: true,
        //        visible: data.habilitar_btnpago,
        //        disabled: !data.habilitar_btnpago
        //        //disabled: !data.habilitar_documento
        //        //disabled: true
        //    });
        //}

        if (configuracion_transaccion_puntoventa.permite_ajuste == true) {
            $("#PuntoDeVenta_BtnAjuste").dxButton({
                visible: true,
                disabled: !data.habilitar_documento
            });
        }

        txt_hgi_Documento_idSeguridad = data.IdSeguridad;
        $('#PuntoDeVenta_Tercero').dxLookup({ disabled: true });
        Set_PuntoDeVenta_Tercero(data.StrTercero);

        $("#PuntoDeVenta_documento_ref").dxNumberBox({ value: data.IntDocRef });
        if (configuracion_transaccion_puntoventa.documento_referencia) {
            $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: !data.habilitar_documento });
        }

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

        $("#PuntoDeVenta_Totales_Manuales").dxRadioGroup({ value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, data.IntTotalesManual)].Codigo });

        //$("#txtDocumento_RteFte").dxNumberBox(
        //{
        //    readOnly: true,
        //    value: data.IntRetFte,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});

        //$("#txtDocumento_RetIva").dxNumberBox(
        //{
        //    readOnly: true,
        //    value: data.IntRetIva,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});

        //$("#txtDocumento_AutReteF").dxNumberBox(
        //{
        //    readOnly: true,
        //    value: data.IntRetCree,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});

        //$("#txtDocumento_RetIca").dxNumberBox(
        //{
        //    readOnly: true,
        //    value: data.IntRetIca,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});

        //$("#txtDocumento_Neto").dxNumberBox(
        //{
        //    readOnly: true,
        //    value: data.IntNeto,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});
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

        $("#PuntoDeVenta_Total").dxNumberBox(
		{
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
            console.log(data.habilitar_btndian)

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
            $("#PuntoDeVenta_Vendedor").dxLookup({ disabled: true });
            $("#PuntoDeVenta_Bodega").dxLookup({ disabled: true });
            $("#PuntoDeVenta_Bodega_D").dxLookup({ disabled: true });
            $("#PuntoDeVenta_Cartera").dxCheckBox({ disabled: true, tabIndex: -1 });
            $("#Documento_Pedido").dxLookup({ disabled: true });
            $("#PuntoDeVenta_transaccion_ref").dxLookup({ disabled: true });
            $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true });
            $("#Documento_CboDocumentoClase").dxLookup({ disabled: true });
            $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({ disabled: true });
            $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ disabled: true });
            $("#txtDocumento_Plazo").dxNumberBox({ disabled: true });
            $("#PuntoDeVenta_Descuento").dxNumberBox({ disabled: true });
            $("#PuntoDeVenta_FormasPagoDIAN").dxLookup({ disabled: true });

            // Bloquear campos pestaña Ubicación
            //$("#Documento_Sucursal").dxLookup({ disabled: true });
            //$("#Documento_Ccosto").dxLookup({ disabled: true });
            //$("#Documento_SubCcosto").dxLookup({ disabled: true });
            $("#PuntoDeVenta_NotasDIAN").dxLookup({ disabled: true });
            //$("#PuntoDeVenta_documento_ref1").dxTextBox({ disabled: true });
            //$("#Documento_Moneda").dxLookup({ disabled: true });
            //$("#Documento_Cpto_Doc_Adicional").dxLookup({ disabled: true });
            //$("#txtDocumento_Fecha1").dxDateBox({ disabled: true });
            //$("#txtDocumento_Fecha2").dxDateBox({ disabled: true });
            //$("#txtDocumento_Fecha3").dxDateBox({ disabled: true });
            //$("#txtDocumento_Fecha4").dxDateBox({ disabled: true });

            //setTimeout(function (e) {
            //    $('#PuntoDeVenta_Tercero').dxLookup({ disabled: true });
            //    $("#PuntoDeVenta_Vendedor").dxLookup({ disabled: true });

            //	Bloquear_PuntoDeVenta_Bodega();
            //	Bloquear_PuntoDeVenta_Bodega_D();
            //	$("#PuntoDeVenta_Cartera").dxCheckBox({ disabled: true, tabIndex: -1 });
            //	Bloquear_Documento_Pedido_PuntoVenta();
            //	Bloquear_PuntoDeVenta_transaccion_ref();
            //  $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true });
            //	Bloquear_Documento_CboDocumentoClase_PuntoVenta();
            //  $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({ disabled: true });

            //	Bloquear_Documento_NotasDIAN_PuntoVenta();
            //$("#PuntoDeVenta_FormasPagoDIAN").dxLookup({ disabled: true });
            //	Bloquear_Documento_Cpto_Doc_Adicional_PuntoVenta();
            //	Bloquear_Documento_Sucursal_PuntoVenta();
            //	Bloquear_Documento_Ccosto_PuntoVenta();
            //	Bloquear_Documento_SubCcosto_PuntoVenta();
            //	$("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true });
            //	$("#txtDocumento_Referencia1").dxTextBox({ disabled: true });
            //}, 1000);
        } else {
            // Desbloquear campos pestaña General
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

            // Desbloquear campos pestaña Ubicación
            //$("#Documento_Sucursal").dxLookup({ disabled: false });
            //$("#Documento_Ccosto").dxLookup({ disabled: false });
            //$("#Documento_SubCcosto").dxLookup({ disabled: false });
            $("#PuntoDeVenta_NotasDIAN").dxLookup({ disabled: false });
            //$("#txtDocumento_Referencia1").dxTextBox({ disabled: false });
            //$("#Documento_Moneda").dxLookup({ disabled: false });
            //$("#Documento_Cpto_Doc_Adicional").dxLookup({ disabled: false });
            //$("#txtDocumento_Fecha1").dxDateBox({ disabled: false });
            //$("#txtDocumento_Fecha2").dxDateBox({ disabled: false });
            //$("#txtDocumento_Fecha3").dxDateBox({ disabled: false });
            //$("#txtDocumento_Fecha4").dxDateBox({ disabled: false });

            if (configuracion_transaccion_puntoventa.transaccion_referencia) {
                if (configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11) {
                    Desbloquear_PuntoDeVenta_transaccion_ref();
                } else {
                    Bloquear_PuntoDeVenta_transaccion_ref();
                }
            } else {
                if (configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11) {
                    $("#PuntoDeVenta_transaccion_ref").dxLookup({ disabled: true, visible: true });
                } else {
                    Bloquear_PuntoDeVenta_transaccion_ref();
                }
            }

            if (configuracion_transaccion_puntoventa.documento_referencia) {
                if (configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11) {
                    $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: false, visible: true });
                } else {
                    $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true, visible: false });
                }
            } else {
                if (configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11) {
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
                setTimeout(function (e) { Desbloquear_PuntoDeVenta_FormasPagoDIAN(); }, 1000);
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
        SrvDocumentos.CargarPedido(transaccion_pedido, txt_hgi_PuntoDeVenta_Pedido, txt_hgi_PuntoDeVenta_Bodega, "119", txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento, txt_hgi_PuntoDeVenta_Tercero).then(function (data) {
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
        SrvDocumentos.CargarEncabezadoPedido(transaccion_pedido, documento_pedido, txt_hgi_PuntoDeVenta_Bodega, "119", txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento, "0").then(function (data) {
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
        SrvDocumentos.CargarDocumentoF8(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento + 1, transaccion_carga, PuntoDeVenta_ModalCargarDocumento_Documento).then(function (data) {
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

    // Consultar anexos
    /*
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
                                cellInfo.setValue(txt_hgi_PuntoDeVenta_Transaccion);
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
                                cellInfo.setValue(txt_hgi_PuntoDeVenta_Documento);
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
    */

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

        /**
         * Resetear valores campos formulario
         */
        txt_hgi_Documento_idSeguridad = "";
        $("#lblPuntoDeVenta_existencia").text("");

        // Resetar valores variables
        txt_hgi_Documento_fecha = new Date().toDateString();
        txt_hgi_Documento_fecha_vence = new Date().toDateString();
        txt_hgi_Documento_fecha1 = new Date().toDateString();
        txt_hgi_Documento_fecha2 = new Date().toDateString();
        txt_hgi_Documento_fecha3 = new Date().toDateString();
        txt_hgi_Documento_fecha4 = new Date().toDateString();

        // Pestaña General
        Set_PuntoDeVenta_Tercero(configuracion_transaccion_puntoventa.defecto_tercero);
        Set_PuntoDeVenta_Vendedor("0");
        Set_PuntoDeVenta_Parametro1Doc("0");
        Set_PuntoDeVenta_Bodega(configuracion_transaccion_puntoventa.defecto_bodega);
        Set_PuntoDeVenta_Bodega_D(configuracion_transaccion_puntoventa.defecto_bodega_d);
        Set_Documento_CboDocumentoClase_PuntoVenta(configuracion_transaccion_puntoventa.defecto_Clase);
        $("#PuntoDeVenta_Cartera").dxCheckBox({ value: 0 });
        Set_Documento_Pedido_PuntoVenta("");
        $("#PuntoDeVenta_documento_ref").dxNumberBox({ value: 0 });
        txt_hgi_DocRef = "0";
        Set_PuntoDeVenta_FormasPagoDIAN(configuracion_transaccion_puntoventa.defecto_forma_de_pago);
        Set_PuntoDeVenta_transaccion_ref(configuracion_transaccion_puntoventa.defecto_transaccion);
        $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox({ value: new Date().toDateString() });
        $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ value: new Date().toDateString() });
        $("#txtDocumento_Plazo").dxNumberBox({ value: "0" });
        $("#PuntoDeVenta_Descuento").dxNumberBox({ value: 0 });

        //Pestaña Ubicación
        //Set_Documento_Sucursal_PuntoVenta(configuracion_transaccion_puntoventa.defecto_sucursales);
        //Set_Documento_Ccosto_PuntoVenta(configuracion_transaccion_puntoventa.defecto_centro_costo);
        //Set_Documento_SubCcosto_PuntoVenta(configuracion_transaccion_puntoventa.defecto_sub_centro_costo);
        //Set_Documento_Moneda_PuntoVenta("0");
        Set_Documento_NotasDIAN_PuntoVenta("");
        //$("#txtDocumento_Referencia1").dxTextBox({ value: "" });
        //Set_Documento_Cpto_Doc_Adicional_PuntoVenta(configuracion_transaccion_puntoventa.defecto_concepto_doc_adicional);
        //$("#txtDocumento_Fecha1").dxDateBox({ value: txt_hgi_Documento_fecha1 });
        //$("#txtDocumento_Fecha2").dxDateBox({ value: txt_hgi_Documento_fecha2 });
        //$("#txtDocumento_Fecha3").dxDateBox({ value: txt_hgi_Documento_fecha3 });
        //$("#txtDocumento_Fecha4").dxDateBox({ value: txt_hgi_Documento_fecha4 });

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
            if (configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11) {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: false, visible: true });
            } else {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true, visible: false });
            }
        } else {
            if (configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11) {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true, visible: true });
            } else {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true, visible: false });
            }
        };
        Desbloquear_PuntoDeVenta_FormasPagoDIAN();
        if (configuracion_transaccion_puntoventa.transaccion_referencia) {
            if (configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11) {
                Desbloquear_PuntoDeVenta_transaccion_ref();
            } else {
                Bloquear_PuntoDeVenta_transaccion_ref();
            }
        } else {
            if (configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11) {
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
        ConsultarDetalleProductos_PuntoVenta("");

        //**********************Totales
        $("#PuntoDeVenta_Observaciones").dxTextArea({ value: "" });
        $("#PuntoDeVenta_Totales_Manuales").dxRadioGroup({ value: datos_totales_manuales[SeleccionarItem(datos_totales_manuales, 0)].Codigo });
        //$("#txtDocumento_RteFte").dxNumberBox(
        //{
        //    readOnly: true,
        //    value: 0,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});

        //$("#txtDocumento_RetIva").dxNumberBox(
        //{
        //    readOnly: true,
        //    value: 0,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});

        //$("#txtDocumento_AutReteF").dxNumberBox(
        //{
        //    readOnly: true,
        //    value: 0,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});

        //$("#txtDocumento_RetIca").dxNumberBox(
        //{
        //    readOnly: true,
        //    value: 0,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});

        //$("#txtDocumento_Neto").dxNumberBox(
        //{
        //    readOnly: true,
        //    value: 0,
        //    format: {
        //        type: "fixedPoint",
        //        precision: ptro_gen_valor_decimales
        //    },
        //    inputAttr: {
        //        style: "width: 100%; text-align:right;",
        //    },
        //});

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
        $("#PuntoDeVenta_GridProductos").dxDataGrid({ disabled: false });
    }

    //Guarda Encabezado del documento
    GuardarEncabezado_PuntoVenta = function () {

        if (documento_maneja_consecutivo == false) {
            //txt_hgi_PuntoDeVenta_Documento = $("#txtPuntoDeVenta_Documento").val();
        }

        var ObjDocumento = ({
            IdSeguridad: txt_hgi_Documento_idSeguridad,
            IntDocumento: txt_hgi_PuntoDeVenta_Documento,
            IntTransaccion: txt_hgi_PuntoDeVenta_Transaccion,
            StrTercero: txt_hgi_PuntoDeVenta_Tercero,
            StrDVendedor: txt_hgi_PuntoDeVenta_Vendedor,
            StrParametroDoc: txt_hgi_PuntoDeVenta_Parametro1,
            IntTranAux: txt_hgi_PuntoDeVenta_transaccion_ref,
            IntDocRef: txt_hgi_DocRef,
            DatFecha: txt_hgi_Documento_fecha,
            DatVencimiento: txt_hgi_Documento_fecha_vence,
            StrPlazo: txt_hgi_Documento_Plazo,
            IntPorDescuento: txt_hgi_Documento_Descuento,
            StrMoneda: txt_hgi_PuntoDeVenta_Moneda,
            IntConceptoNotasDian: txt_hgi_PuntoDeVenta_NotasDIAN,
            StrFormaDePagoDian: txt_hgi_PuntoDeVenta_FormasPagoDIAN,
            StrConceptoDocAdicional: txt_hgi_PuntoDeVenta_CptoDocAdicional,
            DatFecha1: txt_hgi_Documento_fecha1,
            DatFecha2: txt_hgi_Documento_fecha2,
            DatFecha3: txt_hgi_Documento_fecha3,
            DatFecha4: txt_hgi_Documento_fecha4,
            StrObservaciones: txt_hgi_documento_observaciones,
            StrReferencia1: txt_hgi_Documento_Referencia1,
            IntBodega: txt_hgi_PuntoDeVenta_Bodega,
            IntBodegaDes: txt_hgi_PuntoDeVenta_Bodega_D,
            IntPedido: txt_hgi_PuntoDeVenta_Pedido,
            IntCartera: ($("#PuntoDeVenta_Cartera").dxCheckBox("instance").option().value) ? 1 : 0,
            StrSucursal: txt_hgi_PuntoDeVenta_Sucursal,
            StrCCosto: txt_hgi_PuntoDeVenta_Ccosto,
            StrSubCCosto: txt_hgi_PuntoDeVenta_SubCcosto,
            IntTotalesManual: txt_hgi_documento_totales_manuales,
            //IntRetFte: (txt_hgi_documento_totales_manuales == 1) ? $("#txtDocumento_RteFte").dxNumberBox("instance").option().value : 0,
            //IntRetIva: (txt_hgi_documento_totales_manuales == 1) ? $("#txtDocumento_RetIva").dxNumberBox("instance").option().value : 0,
            StrClase: txt_hgi_PuntoDeVenta_CboDocumentoClase,
            IntTurno: puntoDeVenta_turnoCaja,
            IntCaja: Datos_PuntoDeVenta_StrIdCaja
        });

        if (txt_hgi_Documento_idSeguridad == "" || txt_hgi_Documento_idSeguridad == undefined) {
            SrvDocumentos.Guardar(ObjDocumento, true).then(function (data) {
                DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
                //$("#txtPuntoDeVenta_Documento").val(data.IntDocumento);
                $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.IntDocumento });
                txt_hgi_PuntoDeVenta_Documento = data.IntDocumento;
                txt_hgi_Documento_idSeguridad = data.IdSeguridad;
                txt_hgi_documento_observaciones = data.StrObservaciones;
                $("#PuntoDeVenta_Observaciones").dxTextArea({
                    value: data.StrObservaciones,
                });
                ConsultarDetalleProductos_PuntoVenta(data);
                LlenarEncabezado_Documento_PuntoVenta(data);
                ValidaTopeUVT(data.IntSubtotal);
                setTimeout(function () {
                    $('input[accesskey="codigo_producto"]:last').focus();
                }, 500);
            });
        } else {
            if (txt_hgi_PuntoDeVenta_Documento == "" || txt_hgi_PuntoDeVenta_Documento == undefined) {
                DevExpress.ui.notify("Documento invalido", 'error', 6000);
            } else {

                SrvDocumentos.Editar(ObjDocumento).then(function (data) {
                    DevExpress.ui.notify("Documento actualizado con exito", 'success', 3000);
                    //$("#txtPuntoDeVenta_Documento").val(data.IntDocumento);
                    $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.IntDocumento });
                    txt_hgi_Documento_idSeguridad = data.IdSeguridad;
                    ConsultarDetalleProductos_PuntoVenta(data);
                    LlenarEncabezado_Documento_PuntoVenta(data);
                    ValidaTopeUVT(data.IntSubtotal);
                    setTimeout(function () {
                        $('input[accesskey="codigo_producto"]:last').focus();
                    }, 500);
                });
            }
        }
    }

    //Guardar Detalle del documento
    $scope.GuardarDetalleDocumentoCtrl = function (detalle, index) {
        //Validar Maximos y Minimos
        if (detalle.IntCantidad < configuracion_transaccion_puntoventa.det_cantidad_minima) {
            DevExpress.ui.notify("La cantidad minima es de " + configuracion_transaccion_puntoventa.det_cantidad_minima, 'error', 3000);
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
            if (guardando_detalle_en_proceso_PuntoVenta) {
                //DevExpress.ui.notify("El proceso anterior, aun no ha ternimado", 'error', 3000);
                return false;
            } else {
                guardando_detalle_en_proceso_PuntoVenta = true;
            }
            SrvDocumentos.GuardarDetalle(detalle).then(function (data) {

                if (puntoDeVenta_valorTope != 0) {
                    if (saldo_caja > puntoDeVenta_valorTope) {
                        LoadSwalConfirm2('warning', 'Notificación', 'Esta sobrepasando el tope de la caja', 'btn btn-warning', 'Aceptar', focusProducto);
                        //ErrorGeneral('Esta sobrepasando el tope de la caja');
                    }
                }

                consecutivoProducto_PuntoVenta = 0;
                ConsultarDetalleProductos_PuntoVenta(data);
                //665347
                //LlenarEncabezado_Documento_PuntoVenta(data);
                llenarSoloTotales_PuntoVenta(data);

                setTimeout(function () {
                    $('input[accesskey="codigo_producto"]:last').focus();
                    guardando_detalle_en_proceso_PuntoVenta = false;
                }
					, 1000);
            }, function (response) {
                guardando_detalle_en_proceso_PuntoVenta = false;
            });
        } else {

            if (guardando_detalle_en_proceso_PuntoVenta) {
                //DevExpress.ui.notify("El proceso anterior, aun no ha ternimado", 'error', 3000);
                return false;
            } else {
                guardando_detalle_en_proceso_PuntoVenta = true;
            }
            SrvDocumentos.EditarDetalle(detalle).then(function (data) {

                if (puntoDeVenta_valorTope != 0) {
                    if (saldo_caja > puntoDeVenta_valorTope) {
                        //ErrorGeneral('Esta sobrepasando el tope de la caja');
                        LoadSwalConfirm2('warning', 'Notificación', 'Esta sobrepasando el tope de la caja', 'btn btn-warning', 'Aceptar', focusProducto);

                    }
                }

                var lista_detalles_actualizados = data.detalles;
                consecutivoProducto_PuntoVenta = 0;
                //665347
                //LlenarEncabezado_Documento_PuntoVenta(data)
                llenarSoloTotales_PuntoVenta(data);

                documento_detalle_modificado_PuntoVenta = true;
                documento_detalle_pendiente_PuntoVenta = data.detalles;
                ActualizarGridDocumento_PuntoVenta(index);
                ConsultarDetalleProductos_PuntoVenta(data);

                setTimeout(function () {
                    $('#PuntoDeVenta_GridProductos').focus();
                }, 1000);

                setTimeout(function () {
                    guardando_detalle_en_proceso_PuntoVenta = false;
                }, 1000);
            }, function (response) {
                guardando_detalle_en_proceso_PuntoVenta = false;
            });
        }

        if (configuracion_transaccion_puntoventa.existencia) {
            $("#lblPuntoDeVenta_existencia").text("Existencia ");
        }

        $("#PuntoDeVenta_BtnPago").dxButton({
            visible: true,
            disabled: false
        });
    }

    function focusProducto() {
        $('#txtPuntoDeVenta_Detalle_Producto_cursor_' + consecutivoProducto_PuntoVenta).focus();
    }


    //Enviar documento a la Plataforma de FE
    EnviarDian = function () {

        if (txt_hgi_Documento_idSeguridad != "" || txt_hgi_Documento_idSeguridad != undefined) {

            var datos = txt_hgi_Documento_idSeguridad;
            var list_doc_idSeguridad = [];
            list_doc_idSeguridad.push(datos);

            //Actualizar Documento antes de enviar a la DIAN
            try {
                SrvDocumentos.RecalcularValores(txt_hgi_Documento_idSeguridad).then(function (data) {
                    SrvDocumentosElectronicos.Enviar_FE(list_doc_idSeguridad, txt_hgi_PuntoDeVenta_Transaccion).then(function (data) {
                        if (data[0].Enviado == true) {
                            DevExpress.ui.notify("El documento se sincronizó correctamente a la DIAN", 'success', 3000);
                            sessionStorage.setItem("DocEdit", txt_hgi_Documento_idSeguridad);
                            $rootScope.EditarDocumento_PuntoVenta();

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
        let ocultar_tab_ubicacion_puntoDeVenta = true;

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

        $("#lblPuntoDeVenta_existencia").text("");
        if (datos.existencia) {
            $("#lblPuntoDeVenta_existencia").attr('style', 'display:block');
            $("#lblPuntoDeVenta_existencia").text("Existencia");
        } else {
            $("#lblPuntoDeVenta_existencia").attr('style', 'display:none');
            $("#lblPuntoDeVenta_existencia").text("");
        }

        $("#PuntoDeVenta_Observaciones").dxTextArea(
		{
		    value: datos.observaciones
		});

        $("#PuntoDeVenta_Totales_Manuales").dxRadioGroup(
		{
		    disabled: !datos.encabezado_totales_manuales
		});

        if (configuracion_transaccion_puntoventa.documento_referencia) {
            if (configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11) {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: false, visible: true });
            } else {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true, visible: false });
            }
        } else {
            if (configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11) {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true, visible: true });
            } else {
                $("#PuntoDeVenta_documento_ref").dxNumberBox({ disabled: true, visible: false });
            }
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
            if (configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11) {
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
            if (configuracion_transaccion_puntoventa.tipo_documento == 2 || configuracion_transaccion_puntoventa.tipo_documento == 3 || configuracion_transaccion_puntoventa.tipo_documento == 8 || configuracion_transaccion_puntoventa.tipo_documento == 9 || configuracion_transaccion_puntoventa.tipo_documento == 11) {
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

        $("#PuntoDeVenta_Fecha_Vence").dxDateBox({ min: txt_hgi_Documento_fecha });

        mostrar_documento_fecha_vence_PuntoVenta($("#PuntoDeVenta_Cartera").dxCheckBox("instance").option().value);

        mostrar_documento_plazo_PuntoVenta(!datos.plazo_doc);

        mostrar_documento_descuento_PuntoVenta(!datos.descuento);

        /// Pestaña Ubicación
        // Sucursal
        if (datos.encabezado_maneja_sucursal) {
            Desbloquear_Documento_Sucursal_PuntoVenta();
            // Habilita pestaña
            ocultar_tab_ubicacion_puntoDeVenta = false;
        } else {
            Bloquear_Documento_Sucursal_PuntoVenta();
            Set_Documento_Sucursal_PuntoVenta(datos.defecto_sucursales);
        }

        // Centro de costo
        if (datos.encabezado_maneja_ccosto) {
            Desbloquear_Documento_Ccosto_PuntoVenta();
            // Habilita pestaña
            ocultar_tab_ubicacion_puntoDeVenta = false;
        } else {
            Bloquear_Documento_Ccosto_PuntoVenta();
            Set_Documento_Ccosto_PuntoVenta(datos.defecto_centro_costo);
        }

        // Subcentro de costo
        if (datos.encabezado_maneja_Subccosto) {
            Desbloquear_Documento_SubCcosto_PuntoVenta();
            // Habilita pestaña
            ocultar_tab_ubicacion_puntoDeVenta = false;
        } else {
            Bloquear_Documento_SubCcosto_PuntoVenta();
            Set_Documento_SubCcosto_PuntoVenta(datos.defecto_sub_centro_costo);
        }

        //Moneda
        if (datos.maneja_moneda) {
            Desbloquear_Documento_Moneda_PuntoVenta();
            // Habilita pestaña
            ocultar_tab_ubicacion_puntoDeVenta = false;
        } else {
            Bloquear_Documento_Moneda_PuntoVenta();
        }

        //Notas DIAN
        if (datos.notas_dian) {
            Desbloquear_Documento_NotasDIAN_PuntoVenta();
            // Habilita pestaña
            $("#tabs_PuntoDeVenta_Ubicacion").show();
            SrvConceptosNotasDIAN.Obtener(datos.tipo_documento).then(function (data) {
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

        // Concepto documento adicional
        if (datos.concepto_adicional) {
            if (!datos.StrConceptoDocAdicional) {
                Set_Documento_Cpto_Doc_Adicional_PuntoVenta(datos.defecto_doc_adicional);
            } else {
                Set_Documento_Cpto_Doc_Adicional_PuntoVenta(datos.StrConceptoDocAdicional);
            }

            // Habilitar campo
            Desbloquear_Documento_Cpto_Doc_Adicional_PuntoVenta();

            // Habilita pestaña
            ocultar_tab_ubicacion_puntoDeVenta = false;
        } else {
            Bloquear_Documento_Cpto_Doc_Adicional_PuntoVenta();
            Set_Documento_Cpto_Doc_Adicional_PuntoVenta(datos.defecto_doc_adicional);
        }

        //Formas de Pago
        if (datos.formas_pago) {
            if (!datos.StrFormaDePagoDian) {
                Set_PuntoDeVenta_FormasPagoDIAN(datos.defecto_forma_de_pago);
            } else {
                Set_PuntoDeVenta_FormasPagoDIAN(datos.StrFormaDePagoDian);
            }

            // Habilitar campo
            setTimeout(function (e) { Desbloquear_PuntoDeVenta_FormasPagoDIAN(); }, 1000);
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

        // Fechas
        mostrar_documento_fecha1_PuntoVenta(!datos.fechas_adicional);
        mostrar_documento_fecha2_PuntoVenta(!datos.fechas_adicional);
        mostrar_documento_fecha3_PuntoVenta(!datos.fechas_adicional);
        mostrar_documento_fecha4_PuntoVenta(!datos.fechas_adicional);

        if (datos.fechas_adicional) {
            // Habilita pestaña
            ocultar_tab_ubicacion_puntoDeVenta = false;
        }

        //Documento Referencia 1
        mostrar_documento_referencia1_PuntoVenta(!datos.encabezado_referencia1_maneja);
        $("#txtDocumento_Referencia1").dxTextBox({ label: datos.encabezado_referencia1_texto });
        if (datos.encabezado_referencia1_maneja) {
            // Habilita pestaña
            ocultar_tab_ubicacion_puntoDeVenta = false;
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

        // Mostrar botón de pago
        //if (datos.punto_venta == true) {
        //    $("#PuntoDeVenta_BtnPago").dxButton({ visible: true });
        //}

        if (datos.permite_ajuste == true) {
            $("#PuntoDeVenta_BtnAjuste").dxButton({ disabled: false, visible: true });
        }

        // Ocultar pestaña Ubicación si la transacción no maneja ninguno de esos campos
        //if (ocultar_tab_ubicacion_puntoDeVenta) {
        //    // Ocultar pestaña
        //    $("#tabs_PuntoDeVenta_Ubicacion").hide();
        //}
    }

    //Función para validar cual es el siguiente campo
    function TeclaEnterDocumento_PuntoVenta(campo) {
        var intervalo_cambio = 100;
        switch (campo) {

            /*
            //case "txt_filtro_PuntoDeVenta_Tercero":

            //	if (configuracion_transaccion_puntoventa.encabezado_maneja_Vendedor) {
            //		setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Vendedor').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	if (configuracion_transaccion_puntoventa.encabezado_maneja_bodega) {
            //		setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Bodega').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	if (configuracion_transaccion_puntoventa.encabezado_maneja_bodega_d) {
            //		setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Bodega_D').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	if (configuracion_transaccion_puntoventa.encabezado_captura_cartera) {
            //		setTimeout(function () { $('#PuntoDeVenta_Cartera').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	if (configuracion_transaccion_puntoventa.encabezado_maneja_pedido) {
            //		setTimeout(function () { $('#txt_filtro_Documento_Pedido').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a transaccion referencia
            //	if (configuracion_transaccion_puntoventa.transaccion_referencia) {
            //		setTimeout(function () { $('#txt_filtro_PuntoDeVenta_transaccion_ref').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a documento referencia
            //	if (configuracion_transaccion_puntoventa.documento_referencia) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_documento_ref"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha documento
            //	if (configuracion_transaccion_puntoventa.fecha_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Fecha"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha vence
            //	if (configuracion_transaccion_puntoventa.fecha_vence) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Fecha_Vence"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a plazo
            //	if (configuracion_transaccion_puntoventa.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_puntoventa.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            //case "txt_filtro_PuntoDeVenta_Vendedor":

            //	if (configuracion_transaccion_puntoventa.encabezado_maneja_bodega) {
            //		setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Bodega').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	if (configuracion_transaccion_puntoventa.encabezado_maneja_bodega_d) {
            //		setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Bodega_D').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	if (configuracion_transaccion_puntoventa.encabezado_captura_cartera) {
            //		setTimeout(function () { $('#PuntoDeVenta_Cartera').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	if (configuracion_transaccion_puntoventa.encabezado_maneja_pedido) {
            //		setTimeout(function () { $('#txt_filtro_Documento_Pedido').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a transaccion referencia
            //	if (configuracion_transaccion_puntoventa.transaccion_referencia) {
            //		setTimeout(function () { $('#txt_filtro_PuntoDeVenta_transaccion_ref').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a documento referencia
            //	if (configuracion_transaccion_puntoventa.documento_referencia) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_documento_ref"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha documento
            //	if (configuracion_transaccion_puntoventa.fecha_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Fecha"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha vence
            //	if (configuracion_transaccion_puntoventa.fecha_vence) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Fecha_Vence"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a plazo
            //	if (configuracion_transaccion_puntoventa.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_puntoventa.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            //case "txt_filtro_PuntoDeVenta_Bodega":
            //	if (configuracion_transaccion_puntoventa.encabezado_maneja_bodega_d) {
            //		setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Bodega_D').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	if (configuracion_transaccion_puntoventa.encabezado_captura_cartera) {
            //		setTimeout(function () { $('#PuntoDeVenta_Cartera').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	if (configuracion_transaccion_puntoventa.encabezado_maneja_pedido) {
            //		setTimeout(function () { $('#txt_filtro_Documento_Pedido').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a transaccion referencia
            //	if (configuracion_transaccion_puntoventa.transaccion_referencia) {
            //		setTimeout(function () { $('#txt_filtro_PuntoDeVenta_transaccion_ref').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a documento referencia
            //	if (configuracion_transaccion_puntoventa.documento_referencia) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_documento_ref"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha documento
            //	if (configuracion_transaccion_puntoventa.fecha_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Fecha"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha vence
            //	if (configuracion_transaccion_puntoventa.fecha_vence) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Fecha_Vence"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a plazo
            //	if (configuracion_transaccion_puntoventa.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_puntoventa.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            //case "PuntoDeVenta_Cartera":
            //	if (configuracion_transaccion_puntoventa.encabezado_maneja_pedido) {
            //		setTimeout(function () { $('#txt_filtro_Documento_Pedido').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a transaccion referencia
            //	if (configuracion_transaccion_puntoventa.transaccion_referencia) {
            //		setTimeout(function () { $('#txt_filtro_PuntoDeVenta_transaccion_ref').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a documento referencia
            //	if (configuracion_transaccion_puntoventa.documento_referencia) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_documento_ref"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha documento
            //	if (configuracion_transaccion_puntoventa.fecha_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Fecha"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha vence
            //	if (configuracion_transaccion_puntoventa.fecha_vence) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Fecha_Vence"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a plazo
            //	if (configuracion_transaccion_puntoventa.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_puntoventa.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            //case "txt_filtro_Documento_Pedido":
            //	//Foco a transaccion referencia
            //	if (configuracion_transaccion_puntoventa.transaccion_referencia) {
            //		setTimeout(function () { $('#txt_filtro_PuntoDeVenta_transaccion_ref').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a documento referencia
            //	if (configuracion_transaccion_puntoventa.documento_referencia) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_documento_ref"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha documento
            //	if (configuracion_transaccion_puntoventa.fecha_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Fecha"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha vence
            //	if (configuracion_transaccion_puntoventa.fecha_vence) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Fecha_Vence"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a plazo
            //	if (configuracion_transaccion_puntoventa.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_puntoventa.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            //case "txt_filtro_PuntoDeVenta_transaccion_ref":
            //	//Foco a documento referencia
            //	if (configuracion_transaccion_puntoventa.documento_referencia) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_documento_ref"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha documento
            //	if (configuracion_transaccion_puntoventa.fecha_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Fecha"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha vence
            //	if (configuracion_transaccion_puntoventa.fecha_vence) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Fecha_Vence"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a plazo
            //	if (configuracion_transaccion_puntoventa.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_puntoventa.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            //case "PuntoDeVenta_documento_ref":
            //	//Foco a fecha documento
            //	if (configuracion_transaccion_puntoventa.fecha_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Fecha"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a fecha vence
            //	if (configuracion_transaccion_puntoventa.fecha_vence) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Fecha_Vence"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a plazo
            //	if (configuracion_transaccion_puntoventa.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_puntoventa.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            //case "txtDocumento_Fecha":
            //	//Foco a fecha vence
            //	if (configuracion_transaccion_puntoventa.fecha_vence) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Fecha_Vence"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a plazo
            //	if (configuracion_transaccion_puntoventa.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_puntoventa.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            //case "PuntoDeVenta_Fecha_Vence":
            //	//Foco a plazo
            //	if (configuracion_transaccion_puntoventa.plazo_doc) {
            //		setTimeout(function () { $('input[accesskey="txtDocumento_Plazo"]').focus(); }, intervalo_cambio);
            //		break;
            //	}
            //	//Foco a Descuento
            //	if (configuracion_transaccion_puntoventa.descuento) {
            //		setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //		break;
            //	}

            //	break;
            //case "txtDocumento_Plazo":
            //    //Foco a Descuento
            //    if (configuracion_transaccion_puntoventa.descuento) {
            //        setTimeout(function () { $('input[accesskey="PuntoDeVenta_Descuento"]').focus(); }, intervalo_cambio);
            //        break;
            //    }
            //    ActivarTabUbicacion_PuntoVenta();
            //    TeclaEnterDocumentoUbicacion_PuntoVenta("");
            //    break;
            //case "PuntoDeVenta_Descuento":
            //    if (configuracion_transaccion_puntoventa.encabezado_maneja_sucursal) {
            //        ActivarTabUbicacion_PuntoVenta();
            //        setTimeout(function () { $('#txt_filtro_Documento_Sucursal').focus(); }, intervalo_cambio);
            //        break;
            //    }

            //    if (configuracion_transaccion_puntoventa.encabezado_maneja_ccosto) {
            //        ActivarTabUbicacion_PuntoVenta();
            //        setTimeout(function () { $('#txt_filtro_Documento_Ccosto').focus(); }, intervalo_cambio);
            //        break;
            //    }

            //    if (configuracion_transaccion_puntoventa.encabezado_maneja_Subccosto) {
            //        ActivarTabUbicacion_PuntoVenta();
            //        setTimeout(function () { $('#txt_filtro_Documento_SubCcosto').focus(); }, intervalo_cambio);
            //        break;
            //    }

            //    if (configuracion_transaccion_puntoventa.maneja_moneda) {
            //        ActivarTabUbicacion_PuntoVenta();
            //        setTimeout(function () { $('#txt_filtro_Documento_Moneda').focus(); }, intervalo_cambio);
            //        break;
            //    }


            //    if (configuracion_transaccion_puntoventa.notas_dian) {
            //        ActivarTabUbicacion_PuntoVenta();
            //        setTimeout(function () { $('#txt_filtro_PuntoDeVenta_NotasDIAN').focus(); }, intervalo_cambio);
            //        break;
            //    }


            //    if (configuracion_transaccion_puntoventa.encabezado_referencia1_maneja) {
            //        ActivarTabUbicacion_PuntoVenta();
            //        setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
            //        break;
            //    }

            //    if (configuracion_transaccion_puntoventa.formas_pago) {
            //        ActivarTabUbicacion_PuntoVenta();
            //        setTimeout(function () { $('#txt_filtro_PuntoDeVenta_FormasPagoDIAN').focus(); }, intervalo_cambio);
            //        break;
            //    }

            //    if (configuracion_transaccion_puntoventa.concepto_adicional) {
            //        ActivarTabUbicacion_PuntoVenta();
            //        setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
            //        break;
            //    }
            //    if (configuracion_transaccion_puntoventa.fechas_adicional) {
            //        ActivarTabUbicacion_PuntoVenta();
            //        setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
            //        break;
            //    }
            //    TeclaEnterDocumentoUbicacion_PuntoVenta("");
            //    break;
            */

            case "PuntoDeVenta_documento_ref":
                if (configuracion_transaccion_puntoventa.notas_dian) {
                    ActivarTabUbicacion_PuntoVenta();
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }
                ActivarTabUbicacion_PuntoVenta();
                TeclaEnterDocumentoUbicacion_PuntoVenta("");
                break;



                //Tab Ubicación 
            case "txt_filtro_Documento_Sucursal":
                TeclaEnterDocumentoUbicacion_PuntoVenta("txt_filtro_Documento_Sucursal");
                break;

            case "txt_filtro_Documento_Ccosto":
                TeclaEnterDocumentoUbicacion_PuntoVenta("txt_filtro_Documento_Ccosto");
                break;

            case "txt_filtro_Documento_SubCcosto":
                TeclaEnterDocumentoUbicacion_PuntoVenta("txt_filtro_Documento_SubCcosto");
                break;

            case "txt_filtro_Documento_Moneda":
                TeclaEnterDocumentoUbicacion_PuntoVenta("txt_filtro_Documento_Moneda");
                break;
            case "txt_filtro_PuntoDeVenta_NotasDIAN":
                TeclaEnterDocumentoUbicacion_PuntoVenta("txt_filtro_PuntoDeVenta_NotasDIAN");
                break;
            case "txtDocumento_Referencia1":
                TeclaEnterDocumentoUbicacion_PuntoVenta("txtDocumento_Referencia1");
                break;
            case "txt_filtro_PuntoDeVenta_FormasPagoDIAN":
                TeclaEnterDocumentoUbicacion_PuntoVenta("txt_filtro_PuntoDeVenta_FormasPagoDIAN");
                break;
            case "txt_filtro_Documento_Cpto_Doc_Adicional":
                TeclaEnterDocumentoUbicacion_PuntoVenta("txt_filtro_Documento_Cpto_Doc_Adicional");
                break;
            case "txtDocumento_Fecha1":
                TeclaEnterDocumentoUbicacion_PuntoVenta("txtDocumento_Fecha1");
                break;
            case "txtDocumento_Fecha2":
                TeclaEnterDocumentoUbicacion_PuntoVenta("txtDocumento_Fecha2");
                break;
            case "txtDocumento_Fecha3":
                TeclaEnterDocumentoUbicacion_PuntoVenta("txtDocumento_Fecha3");
                break;
            case "txtDocumento_Fecha4":
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;
            default:
                //setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
        }
    }

    //Valida el siguiente foco en el tab de ubicación
    function TeclaEnterDocumentoUbicacion_PuntoVenta(campo) {
        var intervalo_cambio = 100;
        switch (campo) {
            //Tab Ubicación 
            case "":

                if (configuracion_transaccion_puntoventa.encabezado_maneja_sucursal) {
                    setTimeout(function () { $('#txt_filtro_Documento_Sucursal').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_puntoventa.encabezado_maneja_ccosto) {
                    setTimeout(function () { $('#txt_filtro_Documento_Ccosto').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_puntoventa.encabezado_maneja_subccosto) {
                    setTimeout(function () { $('#txt_filtro_Documento_SubCcosto').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_puntoventa.maneja_moneda) {
                    setTimeout(function () { $('#txt_filtro_Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_puntoventa.notas_dian) {
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_puntoventa.formas_pago) {
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_FormasPagoDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_puntoventa.concepto_adicional) {
                    setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_puntoventa.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
            case "txt_filtro_Documento_Sucursal":
                if (configuracion_transaccion_puntoventa.encabezado_maneja_ccosto) {
                    setTimeout(function () { $('#txt_filtro_Documento_Ccosto').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_puntoventa.encabezado_maneja_Subccosto) {
                    setTimeout(function () { $('#txt_filtro_Documento_SubCcosto').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_puntoventa.maneja_moneda) {
                    setTimeout(function () { $('#txt_filtro_Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_puntoventa.notas_dian) {
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_puntoventa.encabezado_referencia1_maneja) {
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_puntoventa.formas_pago) {
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_FormasPagoDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_puntoventa.concepto_adicional) {
                    setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_puntoventa.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;
            case "txt_filtro_Documento_Ccosto":
                if (configuracion_transaccion_puntoventa.encabezado_maneja_Subccosto) {
                    setTimeout(function () { $('#txt_filtro_Documento_SubCcosto').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_puntoventa.maneja_moneda) {
                    setTimeout(function () { $('#txt_filtro_Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_puntoventa.notas_dian) {
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_puntoventa.encabezado_referencia1_maneja) {
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_puntoventa.formas_pago) {
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_FormasPagoDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_puntoventa.concepto_adicional) {
                    setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_puntoventa.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;
            case "txt_filtro_Documento_SubCcosto":
                if (configuracion_transaccion_puntoventa.maneja_moneda) {
                    setTimeout(function () { $('#txt_filtro_Documento_Moneda').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_puntoventa.notas_dian) {
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_puntoventa.encabezado_referencia1_maneja) {
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_puntoventa.formas_pago) {
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_FormasPagoDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_puntoventa.concepto_adicional) {
                    setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_puntoventa.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;
            case "txt_filtro_Documento_Moneda":
                if (configuracion_transaccion_puntoventa.notas_dian) {
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_NotasDIAN').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_puntoventa.encabezado_referencia1_maneja) {
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_puntoventa.formas_pago) {
                    setTimeout(function () { $('#txt_filtro_PuntoDeVenta_FormasPagoDIAN').focus(); }, intervalo_cambio);
                    break;
                }

                if (configuracion_transaccion_puntoventa.concepto_adicional) {
                    setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_puntoventa.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;
            case "txt_filtro_PuntoDeVenta_NotasDIAN":
                if (configuracion_transaccion_puntoventa.encabezado_referencia1_maneja) {
                    setTimeout(function () { $('#txtDocumento_Referencia1_Index').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_puntoventa.concepto_adicional) {
                    setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_puntoventa.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;

            case "txtDocumento_Referencia1":
                //if (configuracion_transaccion_puntoventa.formas_pago) {
                //	setTimeout(function () { $('#txt_filtro_PuntoDeVenta_FormasPagoDIAN').focus(); }, intervalo_cambio);
                //	break;
                //}
                if (configuracion_transaccion_puntoventa.concepto_adicional) {
                    setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                if (configuracion_transaccion_puntoventa.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;

            case "txt_filtro_PuntoDeVenta_FormasPagoDIAN":
                if (configuracion_transaccion_puntoventa.concepto_adicional) {
                    setTimeout(function () { $('#txt_filtro_Documento_Cpto_Doc_Adicional').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;

            case "txt_filtro_Documento_Cpto_Doc_Adicional":
                if (configuracion_transaccion_puntoventa.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha1"]').focus(); }, intervalo_cambio);
                    break;
                }
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;

            case "txtDocumento_Fecha1":
                if (configuracion_transaccion_puntoventa.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha2"]').focus(); }, intervalo_cambio);
                    break;
                }

            case "txtDocumento_Fecha2":
                if (configuracion_transaccion_puntoventa.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha3"]').focus(); }, intervalo_cambio);
                    break;
                }

            case "txtDocumento_Fecha3":
                if (configuracion_transaccion_puntoventa.fechas_adicional) {
                    setTimeout(function () { $('input[accesskey="txtDocumento_Fecha4"]').focus(); }, intervalo_cambio);
                    break;
                }

            case "txtDocumento_Fecha4":
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
                break;
            default:
                setTimeout(function () { $('#PuntoDeVenta_BtnGuardarDocumento').focus(); }, intervalo_cambio);
        }
    }

    //Tecla Enter Transacciones = Carga transacción
    $scope.TeclaEnterDocumentoTransaccionesCtrl = function (codigo_transaccion, documento) {

        if (Tecla_Enter_Transaccion) {

            // Enfocar campo Lista terceros
            //$('#txt_filtro_PuntoDeVenta_Tercero').focus();                                                           // REMOVED
            //$("#PuntoDeVenta_Tercero").dxLookup({ focus: true });                                                    // ADD
            //var listaDocumentoTercero = $("#PuntoDeVenta_Tercero").dxLookup("instance");
            //listaDocumentoTercero.focus();
            //var indexTransacciones = $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().tabIndex;

            //envia_foco_al_siguiente_campo(indexTransacciones);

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

                    // Limpiar dataGrid anexos
                    //ConsultarAnexos(codigo_transaccion, datos.ultimo_consecutivo);	// Por optimización, cambiar por la función de refresh()

                    $("#tabs_documento_General").addClass("active");
                    $("#tabs_documento_content_General").addClass("active");
                    $('#tabs_documento_General').click();
                    $('#txt_filtro_PuntoDeVenta_Tercero').focus();

                    $("#lblPuntoDeVenta_UltimoDocumento").text(datos.ultimo_consecutivo);
                    //Se valida si manesa control de consecutivo
                    documento_maneja_consecutivo = datos.maneja_consecutivo;
                    //if (datos.maneja_consecutivo) {
                    //$("#txtPuntoDeVenta_Documento").val(datos.ultimo_consecutivo + 1); //datos.ultimo_consecutivo
                    //txt_hgi_PuntoDeVenta_Documento = datos.ultimo_consecutivo + 1;
                    //}					

                    configuracion_transaccion_puntoventa = datos;

                    PuntoDeVenta_LimpiarDocumento();

                    //Envia los datos de configuración al metodo que configura el documento según la trnasacción
                    ConfiguraDocumentoTransaccion_PuntoVenta(datos);

                    consecutivoProducto_PuntoVenta = 0;
                    ConsultarDetalleProductos_PuntoVenta("");

                    ////Edición del formulario desde la lista de documentos
                    //if (documento != "" && documento != undefined) {
                    //	txt_hgi_Documento_idSeguridad = documento.IdSeguridad;
                    //	txt_hgi_PuntoDeVenta_Documento = documento.IntDocumento;

                    //	$("#txtPuntoDeVenta_Documento").val(documento.IntDocumento);
                    //	try {
                    //		ConsultarDetalleProductos_PuntoVenta(documento);
                    //	} catch (e) { }
                    //	try {
                    //		LlenarEncabezado_Documento_PuntoVenta(documento);
                    //	} catch (e) { }
                    //}

                    //Configura los indices de los campos
                    PuntoDeVenta_OrdenarIndexCampos();

                    // Enfocar campo lista Terceros
                    //$('#txt_filtro_PuntoDeVenta_Tercero').focus();
                    //setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Tercero').focus(); }, 1000);
                    var indexTransacciones = $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().tabIndex;

                    envia_foco_al_siguiente_campo(indexTransacciones);
                    setTimeout(function () { envia_foco_al_siguiente_campo(indexTransacciones); }, 1000);

                    //$("#PuntoDeVenta_Tercero").dxLookup({ focus: true });
                    //var listaDocumentoTercero = $("#PuntoDeVenta_Tercero").dxLookup("instance");
                    //listaDocumentoTercero.focus();
                });
            }

            //setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Tercero').focus(); }, 1000);
            //envia_foco_al_siguiente_campo(indexTransacciones);
        } else {
            //Se coloca nuevamente esta variable en true para que se pueda consultar la transacción
            Tecla_Enter_Transaccion = true;
        }
    }

    /**
     * Carga la configuración de una transacción por medio del código.
     * 
     * @param   {String}    codigo_transaccion - Código de la transacción
     * @author  Walter Rodriguez Castro
     */
    $scope.PuntoDeVenta_ObtenerConfiguracionTransaccion = function (codigo_transaccion) {
        // Consumir servicio para obtener la configuración de la transacción
        SrvTransacciones.ConsultarConfiguracion(codigo_transaccion, Datos_PuntoDeVenta_StrIdUsuario).then(function (datos) {

            if (datos.mensaje_control_rangos != "" && datos.mensaje_control_rangos != undefined) {
                LoadSwalBasic('error', 'Notificación', datos.mensaje_control_rangos, 'btn btn-danger', 'Aceptar');
            }
            $("#lblPuntoDeVenta_UltimoDocumento").text(datos.ultimo_consecutivo);
            //Se valida si manesa control de consecutivo
            documento_maneja_consecutivo = datos.maneja_consecutivo;
            //if (datos.maneja_consecutivo) {
            //$("#txtPuntoDeVenta_Documento").val(datos.ultimo_consecutivo + 1); //datos.ultimo_consecutivo
            //txt_hgi_PuntoDeVenta_Documento = datos.ultimo_consecutivo + 1;
            //}					

            configuracion_transaccion_puntoventa = datos;

            if (configuracion_transaccion_puntoventa.det_asume_cantidad == 0) {
                detalle_en_blanco.detalles[0].IntCantidad = 0
            }

            PuntoDeVenta_LimpiarDocumento();

            //Envia los datos de configuración al metodo que configura el documento según la trnasacción
            ConfiguraDocumentoTransaccion_PuntoVenta(datos);

            consecutivoProducto_PuntoVenta = 0;
            ConsultarDetalleProductos_PuntoVenta("");

            //Configura los indices de los campos
            PuntoDeVenta_OrdenarIndexCampos();

            // Enfocar campo lista Terceros
            //$('#txt_filtro_PuntoDeVenta_Tercero').focus();
            //setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Tercero').focus(); }, 1000);
            //var indexTransacciones = $("#PuntoDeVenta_Transaccion").dxLookup("instance").option().tabIndex;

            //envia_foco_al_siguiente_campo(indexTransacciones);
            //setTimeout(function () { envia_foco_al_siguiente_campo(indexTransacciones); }, 1000);

            //$("#PuntoDeVenta_Tercero").dxLookup({ focus: true });
            //var listaDocumentoTercero = $("#PuntoDeVenta_Tercero").dxLookup("instance");
            //listaDocumentoTercero.focus();

            // Enfocar campo Documento
            //$('#txtPuntoDeVenta_Documento').focus();


            //if (configuracion_transaccion_puntoventa.crea_encabezado_doc == 1) {
            //    if (configuracion_transaccion_puntoventa.temporal_usuario != "" && configuracion_transaccion_puntoventa.empresa_maneja_temporales == true) {
            //        $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: Number(configuracion_transaccion_puntoventa.temporal_usuario) });
            //        $("#txtPuntoDeVenta_Documento").dxNumberBox({ value: configuracion_transaccion_puntoventa.ultimo_consecutivo });
            //        PuntoDeVenta_ConsultarDocumento(Number(configuracion_transaccion_puntoventa.temporal_usuario));
            //    } else if (configuracion_transaccion_puntoventa.temporal_usuario == "" && configuracion_transaccion_puntoventa.empresa_maneja_temporales == true) {
            //        LoadSwalConfirm2('warning', 'Notificación', 'El usuario no tiene un documento temporal asignado.', 'btn btn-warning', 'Aceptar', cerrarTabPuntoVenta);
            //    } else {
            //        $("#txtPuntoDeVenta_Documento").dxNumberBox({ value: configuracion_transaccion_puntoventa.ultimo_consecutivo });
            //        $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: configuracion_transaccion_puntoventa.ultimo_consecutivo + 1 });
            //        //PuntoDeVenta_LimpiarDocumento();
            //    }
            //} else {
            //    if (configuracion_transaccion_puntoventa.temporal_usuario != "" && configuracion_transaccion_puntoventa.empresa_maneja_temporales == true) {
            //        $("#txtPuntoDeVenta_Documento").dxNumberBox({ value: configuracion_transaccion_puntoventa.ultimo_consecutivo });
            //        $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: Number(configuracion_transaccion_puntoventa.temporal_usuario) });
            //        //PuntoDeVenta_LimpiarDocumento();
            //    } else if (configuracion_transaccion_puntoventa.temporal_usuario == "" && configuracion_transaccion_puntoventa.empresa_maneja_temporales == true) {
            //        LoadSwalConfirm2('warning', 'Notificación', 'El usuario no tiene un documento temporal asignado.', 'btn btn-warning', 'Aceptar', cerrarTabPuntoVenta);
            //    } else {
            //        $("#txtPuntoDeVenta_Documento").dxNumberBox({ value: configuracion_transaccion_puntoventa.ultimo_consecutivo });
            //        $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: '' });
            //        //PuntoDeVenta_LimpiarDocumento();
            //    }
            //}



            if (configuracion_transaccion_puntoventa.temporal_usuario != "" && configuracion_transaccion_puntoventa.empresa_maneja_temporales == true) {
                if (configuracion_transaccion_puntoventa.crea_encabezado_doc == 1) {
                    $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: Number(configuracion_transaccion_puntoventa.temporal_usuario) });
                    //$("#txtPuntoDeVenta_Documento").dxNumberBox({ value: configuracion_transaccion_puntoventa.ultimo_consecutivo });
                    PuntoDeVenta_ConsultarDocumento(Number(configuracion_transaccion_puntoventa.temporal_usuario));
                } else {
                    //$("#txtPuntoDeVenta_Documento").dxNumberBox({ value: configuracion_transaccion_puntoventa.ultimo_consecutivo });
                    $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: Number(configuracion_transaccion_puntoventa.temporal_usuario) });
                }
            } else if (configuracion_transaccion_puntoventa.temporal_usuario == "" && configuracion_transaccion_puntoventa.empresa_maneja_temporales == true) {
                LoadSwalConfirm2('warning', 'Notificación', 'El usuario no tiene un documento temporal asignado.', 'btn btn-warning', 'Aceptar', cerrarTabPuntoVenta);
            } else {
                //$("#txtPuntoDeVenta_Documento").dxNumberBox({ value: configuracion_transaccion_puntoventa.ultimo_consecutivo });
                $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: '' });
                //PuntoDeVenta_LimpiarDocumento();
            }


            setTimeout(function () {
                if (configuracion_transaccion_puntoventa.crea_encabezado_doc != 1 || configuracion_transaccion_puntoventa.empresa_maneja_temporales == false) {
                    PuntoDeVenta_Documento.focus();
                }
            }, 1000);

            //setTimeout(function () {
            //    if (configuracion_transaccion_puntoventa.crea_encabezado_doc != 1) {
            //        PuntoDeVenta_Documento.focus();
            //    }
            //}, 1000);
        });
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

        // Vendedor
        if (configuracion_transaccion_puntoventa.encabezado_maneja_Vendedor && configuracion_transaccion_puntoventa.encabezado_maneja_VendedorUsuario == false) {
            Actualiza_TabIndex_PuntoDeVenta_Vendedor(index);
            index += 1;
        }

        // Bodega
        if (configuracion_transaccion_puntoventa.encabezado_maneja_bodega) {
            Actualiza_TabIndex_PuntoDeVenta_Bodega(index);
            index += 1;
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
        }

        // Forma de pago
        if (configuracion_transaccion_puntoventa.formas_pago) {
            Actualiza_TabIndex_PuntoDeVenta_FormasPagoDIAN(index);
            index += 1;
        }

        // Transacción aúxiliar
        if (configuracion_transaccion_puntoventa.transaccion_referencia) {
            $("#PuntoDeVenta_transaccion_ref").dxLookup({ tabIndex: index });
            index += 1;
        }

        //Documento referencia
        if (configuracion_transaccion_puntoventa.documento_referencia) {
            $("#PuntoDeVenta_documento_ref").dxNumberBox({ tabIndex: index });
            index += 1;
        }

        //Notas Dian
        if (configuracion_transaccion_puntoventa.notas_dian) {
            $("#PuntoDeVenta_NotasDIAN").dxLookup({ tabIndex: index });
            index += 1;
        }


        // Botón Guardar
        $("#PuntoDeVenta_BtnGuardarDocumento").attr("tabindex", index);
    }

    function ActivarF8Pedido_PuntoVenta() {

        //$("#Documento_Pedido").dxLookup({
        //	onKeyDown: function (data) {
        //	console.log("F8 Pedido ", data);
        //		if (data.event.key == "F8") {
        //			LoadSwalConfirm('warning', 'Cargar Pedido', '¿Desea cargar el pedido ' + txt_hgi_PuntoDeVenta_Pedido + '?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', $rootScope.CargarPedido);
        //		}
        //	}
        //});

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
                    SrvUsuarios.ObtenerPorCodigo(datos_usuario[0].StrIdUsuario).then(function (datos) {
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
                        SrvDocumentos.ObtenerPorDocumento(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento).then(function (datos) {
                            txt_hgi_PuntoDeVenta_Vendedor = datos.StrDVendedor;
                            Set_PuntoDeVenta_Vendedor(datos.StrDVendedor);
                        });
                    }
                }
            });

            //if (data != "0" && txt_hgi_PuntoDeVenta_Documento == "" || txt_hgi_PuntoDeVenta_Documento == undefined) {

            //	SrvTerceros.ObtenerIdentificacion(txt_hgi_PuntoDeVenta_Tercero).then(function (datosv) {
            //		txt_hgi_PuntoDeVenta_Vendedor = datosv[0].StrVendedor;
            //		Set_PuntoDeVenta_Vendedor(datosv[0].StrVendedor);
            //	});
            //}

            TeclaEnterDocumento_PuntoVenta("txt_filtro_PuntoDeVenta_Tercero");

            //if (configuracion_transaccion_puntoventa.encabezado_maneja_bodega) {
            //if ((txt_hgi_PuntoDeVenta_Bodega != "" && txt_hgi_PuntoDeVenta_Bodega != undefined) && (txt_hgi_PuntoDeVenta_Tercero != "" && txt_hgi_PuntoDeVenta_Tercero != undefined) && (txt_hgi_PuntoDeVenta_Transaccion != "" && txt_hgi_PuntoDeVenta_Transaccion != undefined)) {
            //    SrvDocumentos.ConsultarQrySaldoPedidos(txt_hgi_PuntoDeVenta_Bodega, txt_hgi_PuntoDeVenta_Tercero, configuracion_transaccion_puntoventa.encabezado_pedido_transaccion).then(function (data) {
            //        Actualiza_Maestro_Documento_Pedido_PuntoVenta(data);
            //    });
            //}
            //}
        }

    }

    $scope.TeclaEnterDocumentoVendedorCtrl = function (data) {
        TeclaEnterDocumento_PuntoVenta("txt_filtro_PuntoDeVenta_Vendedor");
    }

    $scope.TeclaEnterDocumentoBodegaCtrl = function (data) {
        TeclaEnterDocumento_PuntoVenta("txt_filtro_PuntoDeVenta_Bodega");

        //if (configuracion_transaccion_puntoventa.encabezado_maneja_bodega) {
        //if ((txt_hgi_PuntoDeVenta_Bodega != "" && txt_hgi_PuntoDeVenta_Bodega != undefined) && (txt_hgi_PuntoDeVenta_Tercero != "" && txt_hgi_PuntoDeVenta_Tercero != undefined) && (txt_hgi_PuntoDeVenta_Transaccion != "" && txt_hgi_PuntoDeVenta_Transaccion != undefined)) {
        //    SrvDocumentos.ConsultarQrySaldoPedidos(txt_hgi_PuntoDeVenta_Bodega, txt_hgi_PuntoDeVenta_Tercero, configuracion_transaccion_puntoventa.encabezado_pedido_transaccion).then(function (data) {
        //        Actualiza_Maestro_Documento_Pedido_PuntoVenta(data);
        //    });
        //}
        //}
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
            SrvDocumentos.ObtenerPorIdSeguridad(id_doc_edit).then(function (doc) {

                CargarConfiguracionTransaccion_PuntoVenta(doc).then(function (documento) {
                    //Edición del formulario desde la lista de documentos
                    if (documento != "" && documento != undefined) {
                        txt_hgi_Documento_idSeguridad = documento.IdSeguridad;
                        txt_hgi_PuntoDeVenta_Documento = documento.IntDocumento;
                        //Se debe Validar si se va a colocar dentro del tecla enter del tercero
                        txt_hgi_PuntoDeVenta_Tercero = documento.StrTercero;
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
                        } catch (e) { }
                        try {
                            LlenarEncabezado_Documento_PuntoVenta(documento);
                        } catch (e) { }
                    }
                    try {
                        ValidaTopeUVT(doc.IntSubtotal);
                    } catch (e) { }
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
            //SrvDocumentos.ObtenerPorIdSeguridad($routeParams.IdSeguridad).then(function (documento) {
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
                    //if (datos.maneja_consecutivo) {
                    //$("#txtPuntoDeVenta_Documento").val(datos.ultimo_consecutivo + 1); //datos.ultimo_consecutivo
                    //txt_hgi_PuntoDeVenta_Documento = datos.ultimo_consecutivo + 1;
                    //}

                    configuracion_transaccion_puntoventa = datos;

                    PuntoDeVenta_LimpiarDocumento();

                    //Envia los datos de configuración al metodo que configura el documento según la trnasacción
                    ConfiguraDocumentoTransaccion_PuntoVenta(datos);

                    consecutivoProducto_PuntoVenta = 0;
                    ConsultarDetalleProductos_PuntoVenta("");

                    resolve(documento);
                });
            }

            //setTimeout(function () { $('#txt_filtro_PuntoDeVenta_Tercero').focus(); }, 1000);


            envia_foco_al_siguiente_campo(indexTransacciones);

            //});
        });
    }

    $rootScope.ActualizarCantidadMaxima_PuntoVenta = function (index, cantidad) {
        if (configuracion_transaccion_puntoventa.control_existencias > 0 && configuracion_transaccion_puntoventa.det_valida_cantidad) { //Bloquea y Alerta
            if (cantidad != undefined) {
                $('#txtPuntoDeVenta_Detalle_Cantidad_' + index).dxNumberBox().dxValidator({
                    validationGroup: "ValidarGestionDocumentoDetalle_" + index,
                    validationRules: [{
                        type: "numeric",
                        message: "El campo debe ser numerico"
                    }, {
                        type: "range",
                        min: configuracion_transaccion_puntoventa.det_cantidad_minima,
                        message: "La cantidad minima es " + configuracion_transaccion_puntoventa.det_cantidad_minima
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

                if (configuracion_transaccion_puntoventa.control_existencias == 1) {//Alerta
                    if ($("#txtPuntoDeVenta_Detalle_Cantidad_" + index).dxNumberBox("instance").option().value > cantidad) {
                        DevExpress.ui.notify("Cantidad Inexistente", 'warning', 3000);
                    }
                }
                if (configuracion_transaccion_puntoventa.control_existencias == 2) {//Bloqueo
                    if ($("#txtPuntoDeVenta_Detalle_Cantidad_" + index).dxNumberBox("instance").option().value > cantidad) {
                        DevExpress.ui.notify("Cantidad Inexistente", 'error', 3000);
                    }
                }
            }
        }
    }

    $rootScope.validaExistencia_PuntoVenta = function (Producto, index) {
        if (configuracion_transaccion_puntoventa.existencia || configuracion_transaccion_puntoventa.det_valida_cantidad) {
            if (Producto != "") {
                imagen_de_carga = false;
                SrvProductos.ConsultarExistencia(Producto, txt_hgi_PuntoDeVenta_Bodega).then(function (data) {
                    var existencia = (data == undefined) ? '' : data;
                    $("#lblPuntoDeVenta_existencia").text("Existencia: " + existencia);
                    $rootScope.ActualizarCantidadMaxima_PuntoVenta(index, data);
                });
            } else {
                $("#lblPuntoDeVenta_existencia").text("Existencia");
            }
        } else {
            $("#lblPuntoDeVenta_existencia").text("");
        }


        if (configuracion_transaccion_puntoventa.det_capturar_costo || configuracion_transaccion_puntoventa.det_mostrar_costo || configuracion_transaccion_puntoventa.det_costo_precio_unitario) {
            if (Producto != "") {
                imagen_de_carga = false;
                SrvProductos.ConsultarCosto(Producto, txt_hgi_PuntoDeVenta_Bodega).then(function (costo) {
                    try {
                        var cantidad_productos = $('#txtPuntoDeVenta_Detalle_Cantidad_' + index).dxNumberBox("instance").option().value;

                        if (detalle_documento_actual.IdSeguridad == "" || detalle_documento_actual.IdSeguridad == undefined) {
                            $('#txtPuntoDeVenta_Detalle_VrCosto_' + index).dxNumberBox({ value: (costo * cantidad_productos) });
                            if (configuracion_transaccion_puntoventa.det_costo_precio_unitario) {
                                $('#txtPuntoDeVenta_Detalle_ValorUnitario_' + index).dxNumberBox({ value: costo });
                            }
                        }
                    } catch (e) {
                        console.log("sendRequest: ", e);
                    }
                });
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
                    //$("#lblPuntoDeVenta_existencia").text("Existencia: " + data);
                    //$rootScope.ActualizarPrecioMinimo_PuntoVenta(index);					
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
                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto_PuntoVenta,
            }).dxValidator({
                validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto_PuntoVenta,
                validationRules: [{
                    type: "numeric",
                    message: "El campo debe ser numerico"
                }, {
                    type: "range",
                    min: configuracion_transaccion_puntoventa.det_cantidad_minima,
                    message: "El valor minimo debe ser cero "
                }]
            }).appendTo(container);

            //if (configuracion_transaccion_puntoventa.control_costo == 1) {//Alerta
            //	if ($("#txtPuntoDeVenta_Detalle_Cantidad_" + index).dxNumberBox("instance").option().value > cantidad) {
            //		DevExpress.ui.notify("Cantidad Inexistente", 'warning', 3000);
            //	}
            //}
            //if (configuracion_transaccion_puntoventa.control_costo == 2) {//Bloqueo
            //	if ($("#txtPuntoDeVenta_Detalle_Cantidad_" + index).dxNumberBox("instance").option().value > cantidad) {
            //		DevExpress.ui.notify("Cantidad Inexistente", 'error', 3000);
            //	}
            //}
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

    //SrvComboTabla.ObtenerFiltro({
    //	Titulo: "Transacción",
    //	Nombre: 'Documento_Transaccion_Pedido',
    //	ValidarVacio: true,
    //	index: 2000,
    //	LargoCodigo: 3,
    //	LargoTexto: 9,
    //	Nombre_Function: "TeclaEnterDocumentoTransaccionesPedidos();",
    //	Grupo_Validacion: "ValidarGestionDocumentoPedido"
    //}).then(function (Datos) {
    //	$scope.Documento_Transaccion_Pedido = Datos;
    //});

    // Transacción pedido
    CargarListaLookup("/api/Transacciones/ObtenerLista", "Documento_Transaccion_Pedido", "Transacción", "IntIdTransaccion", "StrDescripcion", 2000);
    $("#Documento_Transaccion_Pedido").dxLookup({
        tabIndex: 2000,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.			
            txt_hgi_PuntoDeVenta_Transaccion_Pedido = e.value;
            var indexTransPedido = $("#Documento_Transaccion_Pedido").dxLookup("instance").option().tabIndex;

            if (txt_hgi_PuntoDeVenta_Transaccion_Pedido == undefined || txt_hgi_PuntoDeVenta_Transaccion_Pedido == '') {

                // Limpiar campos modal
                Set_Documento_Transaccion_Pedido_PuntoVenta("");
                $("#Documento_Inicial_Pedido").dxNumberBox({ value: 0 });

                // Enfocar campo Transacción pedido
                indexTransPedido = indexTransPedido - 1;
                envia_foco_al_siguiente_campo(indexTransPedido);
            } else {
                $scope.TeclaEnterDocumentoTransaccionesPedidosCtrl(txt_hgi_PuntoDeVenta_Transaccion_Pedido);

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
                    if (configuracion_transaccion_puntoventa.encabezado_maneja_pedido) {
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
            // Cerrar modal Cargar pedido
            cerrarModal('modal_Documento_Pedidos');

            // Enfocar campo Documento
            PuntoDeVenta_Documento.focus();
        },
    });

    // Obtener tab index para el modal de Cargar documento
    let PuntoDeVenta_modalCargarDocumento_Index = codPermiso_PuntoDeVenta + "01";
    PuntoDeVenta_modalCargarDocumento_Index = parseInt(PuntoDeVenta_modalCargarDocumento_Index);

    // Cargar lista de transacciones
    CargarListaLookup("/api/Transacciones/ObtenerLista?transaccion_tipo_pos=true", "PuntoDeVenta_ModalCargarDocumento_Transaccion", "Transacción", "IntIdTransaccion", "StrDescripcion", PuntoDeVenta_modalCargarDocumento_Index);

    // Mostrar campo Documento
    $("#PuntoDeVenta_ModalCargarDocumento_Documento").dxNumberBox({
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

    // Identificación
    $("#PuntoDeVenta_CrearTercero_Identificacion").dxTextBox({
        tabIndex: 4021301,
        name: "PuntoDeVenta_CrearTercero_Identificacion",
        onValueChanged: function (data) {
            Datos_Tercero_Codigo_PV = data.value;

            // Validar campo
            if (Datos_Tercero_Codigo_PV == '' || Datos_Tercero_Codigo_PV == null || Datos_Tercero_Codigo_PV.length > 50 || Datos_Tercero_Codigo_PV.length < 6) {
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
            }
            if (Datos_Tercero_Codigo_PV != "" && Datos_Tercero_Codigo_PV != undefined) {
                CalcularDV();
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
        //tabIndex: 1,
        disabled: true,
        name: "PuntoDeVenta_CrearTercero_DV",
        onValueChanged: function (data) {
            Datos_Tercero_Dv_PV = data.value;
        }
    });

    // Nombre
    $("#PuntoDeVenta_CrearTercero_Nombre").dxTextBox({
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
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_TipoIden_PV = e.value;

            if (Datos_Tercero_TipoIden_PV == '' || Datos_Tercero_TipoIden_PV == null) {
                $('#PuntoDeVenta_CrearTercero_TipoIden').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroPV,
                    validationRules: [{
                        type: "required",
                        message: "Campo Tipo de Identificación requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarTerceroPV,
        validationRules: [{
            type: "required",
            message: "Campo Tipo de Identificación requerido."
        }]
    });

    // Tipo de Persona
    CargarListaLookup("/api/DatosFijos/TipoPersonaNew/", "PuntoDeVenta_CrearTercero_TipoPersona", "", "Codigo", "Descripcion", 4021303);
    $("#PuntoDeVenta_CrearTercero_TipoPersona").dxLookup({
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_TipoPersona_PV = e.value;

            if (Datos_Tercero_TipoPersona_PV == '' || Datos_Tercero_TipoPersona_PV == null) {
                $('#PuntoDeVenta_CrearTercero_TipoPersona').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroPV,
                    validationRules: [{
                        type: "required",
                        message: "Campo Tipo Persona requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarTerceroPV,
        validationRules: [{
            type: "required",
            message: "Campo Tipo Persona requerido."
        }]
    });

    // Primer apellido
    $("#PuntoDeVenta_CrearTercero_PrimerApellido").dxTextBox({
        tabIndex: 4021304,
        name: "PuntoDeVenta_CrearTercero_PrimerApellido",
        onValueChanged: function (data) {
            Datos_Tercero_PApellido_PV = data.value;
            Concatenar();

            // Validar campo
            if (Datos_Tercero_PApellido_PV == '' || Datos_Tercero_PApellido_PV == null || Datos_Tercero_PApellido_PV.length > 150) {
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
        tabIndex: 4021305,
        name: "PuntoDeVenta_CrearTercero_SegundoApellido",
        onValueChanged: function (data) {
            Datos_Tercero_SApellido_PV = data.value;
            Concatenar();
            // Validar campo
            if (Datos_Tercero_SApellido_PV.length > 50) {
                $('#PuntoDeVenta_CrearTercero_PrimerNombre').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarTerceroPV,
                    validationRules: [{
                        type: "stringLength",
                        max: 50,
                        min: 0,
                        message: "El segundo apellido no puede ser mayor a los 50 caracteres"
                    }]
                });
            }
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
        tabIndex: 4021306,
        name: "PuntoDeVenta_CrearTercero_PrimerNombre",
        onValueChanged: function (data) {
            Datos_Tercero_PNombre_PV = data.value;
            Concatenar();

            // Validar campo
            if (Datos_Tercero_PNombre_PV == '' || Datos_Tercero_PNombre_PV == null || Datos_Tercero_PNombre_PV.length > 50) {
                $('#PuntoDeVenta_CrearTercero_PrimerNombre').dxTextBox({}).dxValidator({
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
            }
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
        tabIndex: 4021307,
        name: "PuntoDeVenta_CrearTercero_SegundoNombre",
        onValueChanged: function (data) {
            Datos_Tercero_SNombre_PV = data.value;
            Concatenar();

            // Validar campo
            if (Datos_Tercero_SNombre_PV.length > 50) {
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

    // Nombre comercial
    $("#PuntoDeVenta_CrearTercero_NombreComercial").dxTextBox({
        tabIndex: 4021308,
        name: "PuntoDeVenta_CrearTercero_NombreComercial",
        onValueChanged: function (data) {
            Datos_Tercero_NombreCom_PV = data.value;

            // Validar campo
            if (Datos_Tercero_NombreCom_PV.length > 150) {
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

    // Teléfono
    if (telefono_tercero_requerido_defecto) {
        $("#PuntoDeVenta_CrearTercero_Telefono").dxTextBox({
            tabIndex: 4021309,
            value: telefono_tercero_defecto,
            name: "PuntoDeVenta_CrearTercero_Telefono",
            onValueChanged: function (data) {
                Datos_Tercero_StrTelefono_PV = data.value;

                // Validar campo
                if (Datos_Tercero_StrTelefono_PV == '' || Datos_Tercero_StrTelefono_PV == null || Datos_Tercero_StrTelefono_PV.length > 80) {
                    $('#PuntoDeVenta_CrearTercero_Telefono').dxTextBox({}).dxValidator({
                        validationGroup: GrupoValidarTerceroPV,
                        validationRules: [
                        {
                            type: "required",
                            message: "El teléfono es requerido."
                        },
                        {
                            type: "stringLength",
                            max: 80,
                            message: "El teléfono no puede ser mayor a los 80 caracteres."
                        }]
                    });
                }
            }
        }).dxValidator({
            validationGroup: GrupoValidarTerceroPV,
            validationRules: [
            {
                type: "stringLength",
                max: 80,
                message: "El teléfono no puede ser mayor a los 80 caracteres."
            }]
        });
    } else {
        $("#PuntoDeVenta_CrearTercero_Telefono").dxTextBox({
            tabIndex: 4021309,
            value: telefono_tercero_defecto,
            name: "PuntoDeVenta_CrearTercero_Telefono",
            onValueChanged: function (data) {
                Datos_Tercero_StrTelefono_PV = data.value;

                // Validar campo
                if (Datos_Tercero_StrTelefono_PV.length > 80) {
                    $('#PuntoDeVenta_CrearTercero_Telefono').dxTextBox({}).dxValidator({
                        validationGroup: GrupoValidarTerceroPV,
                        validationRules: [
                        {
                            type: "stringLength",
                            max: 80,
                            message: "El teléfono no puede ser mayor a los 80 caracteres."
                        }]
                    });
                }
            }
        }).dxValidator({
            validationGroup: GrupoValidarTerceroPV,
            validationRules: [
            {
                type: "stringLength",
                max: 80,
                message: "El teléfono no puede ser mayor a los 80 caracteres."
            }]
        });
    }


    // Dirección
    if (direccion_tercero_requerido_defecto) {
        $("#PuntoDeVenta_CrearTercero_Direccion").dxTextBox({
            tabIndex: 4021310,
            value: direccion_tercero_defecto,
            name: "PuntoDeVenta_CrearTercero_Direccion",
            onValueChanged: function (data) {
                Datos_Tercero_Direccion_PV = data.value;
                // Validar campo
                if (Datos_Tercero_Direccion_PV == '' || Datos_Tercero_Direccion_PV == null || Datos_Tercero_Direccion_PV.length > 80) {
                    $('#PuntoDeVenta_CrearTercero_Direccion').dxTextBox({}).dxValidator({
                        validationGroup: GrupoValidarTerceroPV,
                        validationRules: [
                        {
                            type: "required",
                            message: "La dirección es requerida."
                        },
                        {
                            type: "stringLength",
                            max: 80,
                            message: "La dirección no puede ser mayor a los 80 caracteres."
                        }]
                    });
                }
            }
        }).dxValidator({
            validationGroup: GrupoValidarTerceroPV,
            validationRules: [
            {
                type: "stringLength",
                max: 80,
                message: "La dirección no puede ser mayor a los 80 caracteres."
            },
                {
                    type: "required",
                    message: "La dirección es requerida."
                }]
        });
    } else {
        $("#PuntoDeVenta_CrearTercero_Direccion").dxTextBox({
            tabIndex: 4021310,
            value: direccion_tercero_defecto,
            name: "PuntoDeVenta_CrearTercero_Direccion",
            onValueChanged: function (data) {
                Datos_Tercero_Direccion_PV = data.value;
                // Validar campo
                if (Datos_Tercero_Direccion_PV.length > 80) {
                    $('#PuntoDeVenta_CrearTercero_Direccion').dxTextBox({}).dxValidator({
                        validationGroup: GrupoValidarTerceroPV,
                        validationRules: [
                        {
                            type: "stringLength",
                            max: 80,
                            message: "La dirección no puede ser mayor a los 80 caracteres."
                        }]
                    });
                }
            }
        }).dxValidator({
            validationGroup: GrupoValidarTerceroPV,
            validationRules: [
            {
                type: "stringLength",
                max: 80,
                message: "La dirección no puede ser mayor a los 80 caracteres."
            }]
        });
    }

    // Correo Facturación Electrónica
    if (emailFE_tercero_requerido_defecto) {
        $("#PuntoDeVenta_CrearTercero_EmailFE").dxTextBox({
            tabIndex: 4021311,
            name: "PuntoDeVenta_CrearTercero_EmailFE",
            value: emailFE_tercero_defecto,
            onValueChanged: function (data) {
                Datos_Tercero_EmailFE_PV = data.value;

                // Validar campo
                if (Datos_Tercero_EmailFE_PV == '' || Datos_Tercero_EmailFE_PV == null || Datos_Tercero_EmailFE_PV.length > 200) {
                    $('#PuntoDeVenta_CrearTercero_EmailFE').dxTextBox({}).dxValidator({
                        validationGroup: GrupoValidarTerceroPV,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: "required",
                            message: "El Email de Factura Electrónica es requerido."
                        }, {
                            type: "email",
                            message: "El Email de Factura Electrónica no tiene el formato correcto"
                        }, {

                            type: "stringLength",
                            max: 200,
                            message: "El Email de Factura Electrónica no puede ser mayor a los 200 caracteres"

                        }]
                    });
                }
            }
        }).dxValidator({
            validationGroup: GrupoValidarTerceroPV,
            validationRules: [
            {
                type: "required",
                message: "El Email de Factura Electrónica es requerido."
            }, {
                type: "email",
                message: "El Email de Factura Electrónica no tiene el formato correcto"
            }, {

                type: "stringLength",
                max: 200,
                message: "El Email de Factura Electrónica no puede ser mayor a los 200 caracteres"

            }]
        });
    } else {
        $("#PuntoDeVenta_CrearTercero_EmailFE").dxTextBox({
            tabIndex: 4021311,
            name: "PuntoDeVenta_CrearTercero_EmailFE",
            value: emailFE_tercero_defecto,
            onValueChanged: function (data) {
                Datos_Tercero_EmailFE_PV = data.value;
                // Validar campo
                if (Datos_Tercero_EmailFE_PV == '' || Datos_Tercero_EmailFE_PV == null || Datos_Tercero_EmailFE_PV.length > 200) {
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
    }

    // Régimen de Ventas
    CargarListaLookup("/api/RegimenVentas/ConsultarNew?valida_permiso=false", "PuntoDeVenta_CrearTercero_RegimenV", "", "IntIdRegimen", "StrDescripcion", 4021312);
    $("#PuntoDeVenta_CrearTercero_RegimenV").dxLookup({
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_RegimenV_PV = e.value;

            if (Datos_Tercero_RegimenV_PV == '' || Datos_Tercero_RegimenV_PV == null) {
                $('#PuntoDeVenta_CrearTercero_RegimenV').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroPV,
                    validationRules: [{
                        type: "required",
                        message: "Campo Régimen Venta requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarTerceroPV,
        validationRules: [{
            type: "required",
            message: "Campo Régimen Venta requerido."
        }]
    });

    // Botón aceptar crear terceros
    $("#PuntoDeVenta_ModalCrearTerceros_BtnAceptar").dxButton({
        tabIndex: 4021313,
        text: "Guardar",
        type: "success",
        validationGroup: GrupoValidarTerceroPV,
        onClick: function (e) {

            // Identificación
            if (Datos_Tercero_Codigo_PV == '' || Datos_Tercero_Codigo_PV == null) {
                $('#PuntoDeVenta_CrearTercero_Identificacion').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarTerceroPV,
                    validationRules: [{
                        type: "required",
                        message: "La Identificación es requerida."
                    }]
                });
            }

            // Tipo de identificación
            if (Datos_Tercero_TipoIden_PV == '' || Datos_Tercero_TipoIden_PV == null) {
                $('#PuntoDeVenta_CrearTercero_TipoIden').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroPV,
                    validationRules: [{
                        type: "required",
                        message: "Campo Tipo de Identificación requerido."
                    }]
                });
            }

            // Tipo de Persona
            if (Datos_Tercero_TipoPersona_PV == '' || Datos_Tercero_TipoPersona_PV == null) {
                $('#PuntoDeVenta_CrearTercero_TipoPersona').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroPV,
                    validationRules: [{
                        type: "required",
                        message: "Campo Tipo Persona requerido."
                    }]
                });
            }

            // Primer apellido
            if (Datos_Tercero_PApellido_PV == '' || Datos_Tercero_PApellido_PV == null) {
                $('#PuntoDeVenta_CrearTercero_PrimerApellido').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarTerceroPV,
                    validationRules: [{
                        type: "required",
                        message: "El primer Apellido/Razón Social es requerido."
                    }]
                });
            }

            // Primer nombre
            if (Datos_Tercero_PNombre_PV == '' || Datos_Tercero_PNombre_PV == null) {
                $('#PuntoDeVenta_CrearTercero_PrimerNombre').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarTerceroPV,
                    validationRules: [
                    {
                        type: "required",
                        message: "Campo Primer Nombre requerido."
                    }]
                });
            }

            // Teléfono
            if (telefono_tercero_requerido_defecto) {
                if (Datos_Tercero_StrTelefono_PV == '' || Datos_Tercero_StrTelefono_PV == null) {
                    $('#PuntoDeVenta_CrearTercero_Telefono').dxTextBox({}).dxValidator({
                        validationGroup: GrupoValidarTerceroPV,
                        validationRules: [
                        {
                            type: "required",
                            message: "El teléfono es requerido."
                        }]
                    });
                }
            }

            // Dirección
            if (direccion_tercero_requerido_defecto) {
                if (Datos_Tercero_Direccion_PV == '' || Datos_Tercero_Direccion_PV == null) {
                    $('#PuntoDeVenta_CrearTercero_Direccion').dxTextBox({}).dxValidator({
                        validationGroup: GrupoValidarTerceroPV,
                        validationRules: [
                        {
                            type: "required",
                            message: "La dirección es requerida."
                        }]
                    });
                }
            }

            // Correo Facturación Electrónica
            if (emailFE_tercero_requerido_defecto) {
                if (Datos_Tercero_EmailFE_PV == '' || Datos_Tercero_EmailFE_PV == null) {
                    $('#PuntoDeVenta_CrearTercero_EmailFE').dxTextBox({}).dxValidator({
                        validationGroup: GrupoValidarTerceroPV,
                        validationRules: [
                        {
                            type: "required",
                            message: "El Email de Factura Electrónica es requerido."
                        }]
                    });
                }
            }

            // Régimen de Ventas
            if (Datos_Tercero_RegimenV_PV == '' || Datos_Tercero_RegimenV_PV == null) {
                $('#PuntoDeVenta_CrearTercero_RegimenV').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroPV,
                    validationRules: [{
                        type: "required",
                        message: "Campo Régimen Venta requerido."
                    }]
                });
            }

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
            IntTipoTercero: 0,
            StrCiudad: '0',
            StrSector: 0,
            StrSucursal: 0,
            StrBarrio: 0,
            StrVendedor: 0,
            StrEntidad: 0,
            StrCiudadBanco: 0,
            StrCausaRetiro: 0,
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

    var actualizarPagos = function () {
        var grid = $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance");
        var rows = grid.getVisibleRows();

        var recibido = 0;
        var cambio = 0;
        var total = $("#PuntoDeVenta_ModalPagoDocumento_PagoTotal").dxNumberBox("instance").option().value;

        rows.forEach(function (row) {
            if (configuracion_transaccion_puntoventa.banco_en_pos) {
                if (row.values[1] != null && row.values[3] != null && row.values[5] != null) {
                    recibido += (row.data.IntValor);
                    cambio = total - recibido;
                    //Recibido
                    $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox(
                    {
                        readOnly: true,
                        //text: "Recibido",
                        value: recibido,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                        inputAttr: {
                            style: "text-align: right; font-weight: bold; color: #5cb85c; font-size: 1.2rem;",
                        },
                    });

                    // Cambio
                    $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox(
                    {
                        readOnly: true,
                        //text: "Cambio",
                        value: (cambio == 0) ? 0 : (cambio * -1),
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                        inputAttr: {
                            style: "text-align: right; font-weight: bold; color: #d9534f; font-size: 1.2rem;",
                        },
                    });
                }
            } else {
                if (row.values[1] != null && row.values[2] != null && row.values[4] != null) {
                    recibido += (row.data.IntValor);
                    cambio = total - recibido;
                    //Recibido
                    $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox(
                    {
                        readOnly: true,
                        //text: "Recibido",
                        value: recibido,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                        inputAttr: {
                            style: "text-align: right; font-weight: bold; color: #5cb85c; font-size: 1.2rem;",
                        },
                    });

                    // Cambio
                    $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox(
                    {
                        readOnly: true,
                        //text: "Cambio",
                        value: (cambio == 0) ? 0 : (cambio * -1),
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                        inputAttr: {
                            style: "text-align: right; font-weight: bold; color: #d9534f; font-size: 1.2rem;",
                        },
                    });
                }

            }

        });

        rows.forEach(function (row) {
            if (configuracion_transaccion_puntoventa.banco_en_pos) {
                if ((row.modified || row.isNewRow) && (row.values[1] != null || row.values[1] != undefined) && (row.values[3] != null || row.values[3] != undefined) && (row.values[5] != null || row.values[5] != undefined)) {
                    grid.saveEditData(row.key);
                }
            } else {
                if ((row.modified || row.isNewRow) && (row.values[1] != null || row.values[1] != undefined) && (row.values[2] != null || row.values[2] != undefined) && (row.values[4] != null || row.values[4] != undefined)) {
                    grid.saveEditData(row.key);
                }
            }

        });
    };

    var actualizarPagosEliminar = function () {
        var grid = $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance");
        var rows = grid.getVisibleRows();
        var recibido = 0;
        var total = $("#PuntoDeVenta_ModalPagoDocumento_PagoTotal").dxNumberBox("instance").option().value;

        if (rows.length == 0) {
            //Recibido
            $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox(
            {
                readOnly: true,
                //text: "Recibido",
                value: recibido,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "text-align: right; font-weight: bold; color: #5cb85c; font-size: 1.2rem;",
                },
            });


            // Cambio
            $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox(
            {
                readOnly: true,
                //text: "Cambio",
                value: (total - recibido) * -1,
                format: {
                    type: "fixedPoint",
                    precision: ptro_gen_valor_decimales
                },
                inputAttr: {
                    style: "text-align: right; font-weight: bold; color: #d9534f; font-size: 1.2rem;",
                },
            });
        }

        if (configuracion_transaccion_puntoventa.banco_en_pos) {
            if (rows.length == 1 && (rows[0].values[1] == null || rows[0].values[1] == undefined) && (rows[0].values[3] == null || rows[0].values[3] == undefined) && (rows[0].values[5] == null || rows[0].values[5] == undefined)) {
                //Recibido
                $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox(
                {
                    readOnly: true,
                    //text: "Recibido",
                    value: recibido,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales
                    },
                    inputAttr: {
                        style: "text-align: right; font-weight: bold; color: #5cb85c; font-size: 1.2rem;",
                    },
                });


                // Cambio
                $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox(
                {
                    readOnly: true,
                    //text: "Cambio",
                    value: (total - recibido) * -1,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales
                    },
                    inputAttr: {
                        style: "text-align: right; font-weight: bold; color: #d9534f; font-size: 1.2rem;",
                    },
                });
            }

            if (rows.length == 1 && (rows[0].values[5] == null || rows[0].values[5] == undefined)) {
                //Recibido
                $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox(
                {
                    readOnly: true,
                    //text: "Recibido",
                    value: recibido,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales
                    },
                    inputAttr: {
                        style: "text-align: right; font-weight: bold; color: #5cb85c; font-size: 1.2rem;",
                    },
                });


                // Cambio
                $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox(
                {
                    readOnly: true,
                    //text: "Cambio",
                    value: (total - recibido) * -1,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales
                    },
                    inputAttr: {
                        style: "text-align: right; font-weight: bold; color: #d9534f; font-size: 1.2rem;",
                    },
                });
            }

            rows.forEach(function (row) {
                if (row.values[5] != null) {
                    recibido += (row.data.IntValor);

                    //Recibido
                    $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox(
                    {
                        readOnly: true,
                        //text: "Recibido",
                        value: recibido,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                        inputAttr: {
                            style: "text-align: right; font-weight: bold; color: #5cb85c; font-size: 1.2rem;",
                        },
                    });

                    // Cambio
                    $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox(
                    {
                        readOnly: true,
                        //text: "Cambio",
                        value: (total - recibido) * -1,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                        inputAttr: {
                            style: "text-align: right; font-weight: bold; color: #d9534f; font-size: 1.2rem;",
                        },
                    });
                }
            });
        } else {
            if (rows.length == 1 && (rows[0].values[1] == null || rows[0].values[1] == undefined) && (rows[0].values[2] == null || rows[0].values[2] == undefined) && (rows[0].values[4] == null || rows[0].values[4] == undefined)) {
                //Recibido
                $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox(
                {
                    readOnly: true,
                    //text: "Recibido",
                    value: recibido,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales
                    },
                    inputAttr: {
                        style: "text-align: right; font-weight: bold; color: #5cb85c; font-size: 1.2rem;",
                    },
                });


                // Cambio
                $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox(
                {
                    readOnly: true,
                    //text: "Cambio",
                    value: (total - recibido) * -1,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales
                    },
                    inputAttr: {
                        style: "text-align: right; font-weight: bold; color: #d9534f; font-size: 1.2rem;",
                    },
                });
            }

            if (rows.length == 1 && (rows[0].values[4] == null || rows[0].values[4] == undefined)) {
                //Recibido
                $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox(
                {
                    readOnly: true,
                    //text: "Recibido",
                    value: recibido,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales
                    },
                    inputAttr: {
                        style: "text-align: right; font-weight: bold; color: #5cb85c; font-size: 1.2rem;",
                    },
                });


                // Cambio
                $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox(
                {
                    readOnly: true,
                    //text: "Cambio",
                    value: (total - recibido) * -1,
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales
                    },
                    inputAttr: {
                        style: "text-align: right; font-weight: bold; color: #d9534f; font-size: 1.2rem;",
                    },
                });
            }

            rows.forEach(function (row) {
                if (row.values[4] != null) {
                    recibido += (row.data.IntValor);

                    //Recibido
                    $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox(
                    {
                        readOnly: true,
                        //text: "Recibido",
                        value: recibido,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                        inputAttr: {
                            style: "text-align: right; font-weight: bold; color: #5cb85c; font-size: 1.2rem;",
                        },
                    });

                    // Cambio
                    $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox(
                    {
                        readOnly: true,
                        //text: "Cambio",
                        value: (total - recibido) * -1,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                        inputAttr: {
                            style: "text-align: right; font-weight: bold; color: #d9534f; font-size: 1.2rem;",
                        },
                    });
                }
            });
        }
    };

    // Consulta y muestra grid con lista de pagos por documento
    function ConsultarPagosDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento) {

        var PuntoDeVenta_ModalPagoDocumento_gridMovimientos = $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid({

            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Documentos/ConsultarPorDocumentoPagoPosNew?codigo_transaccion=' + txt_hgi_PuntoDeVenta_Transaccion + '&codigo_documento=' + txt_hgi_PuntoDeVenta_Documento + '&valida_permiso=false',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/DocumentosPago/InsertarNew?transaccion=' + txt_hgi_PuntoDeVenta_Transaccion + '&documento=' + txt_hgi_PuntoDeVenta_Documento + '&valida_permiso=false',
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/DocumentosPago/ActualizarNew',
                //deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/DocumentosPago/EliminarPagoPosNew',
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                },
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            }),
            sorting: {
                mode: 'multiple',
            },
            scrolling: {
                mode: 'virtual',
            },
            keyboardNavigation: {
                enabled: true,
                enterKeyAction: 'startEdit',
                enterKeyDirection: 'row',
                editOnKeyPress: true,
            },
            toolbar: {
                items: [
                  {
                      location: "after",
                      widget: "dxButton",
                      visible: false,
                      options: {
                          icon: "add", elementAttr: { title: "Nuevo" },
                          onClick: function () {
                              $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").addRow();
                          }
                      }
                  }
                ]
            },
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
            keyExpr: 'IdSeguridad',
            key: ["IdSeguridad"],
            filterRow: {
                visible: true,
            },
            headerFilter: {
                visible: true
            },
            onCellClick: function (e) {
                setTimeout(function () {
                    actualizarPagos();
                }, 1000);
            },
            onFocusedCellChanged: function (e) {
                setTimeout(function () {
                    actualizarPagos();
                }, 1000);
            },
            onFocusedCellChanging: function (e) {
                var rowIndex = e.newRowIndex;
                var grid = $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance");
                var datosRow = grid.getVisibleRows()[rowIndex];

                var recibido = 0;
                var total = $("#PuntoDeVenta_ModalPagoDocumento_PagoTotal").dxNumberBox("instance").option().value

                if (configuracion_transaccion_puntoventa.banco_en_pos) {
                    if (e.newColumnIndex == 5 && e.prevColumnIndex == 5) {
                        if (e.event.key === "Enter") {
                            setTimeout(function () {
                                actualizarPagos();
                            }, 1000);

                            var columnaFormaPago = grid.columnOption("IntForPago");
                            var celdaFormaPago = datosRow.data[columnaFormaPago.dataField];
                            var tieneFormaPago = celdaFormaPago !== null && celdaFormaPago !== "" && celdaFormaPago !== undefined

                            var columnaDocRef = grid.columnOption("StrDocref");
                            var celdaDocRef = datosRow.data[columnaDocRef.dataField];
                            var tieneDocRef = celdaDocRef !== null && celdaDocRef !== "" && celdaDocRef !== undefined;

                            var columnaValor = grid.columnOption("IntValor");
                            var celdaValor = datosRow.data[columnaValor.dataField];
                            var tieneValor = celdaValor !== null && celdaValor !== "" && celdaValor !== undefined;

                            validarFormaPagoExistente(grid, rowIndex, columnaFormaPago.dataField, celdaFormaPago, columnaDocRef.dataField, celdaDocRef).then(function (formaPagoExistente) {
                                if (!formaPagoExistente && tieneFormaPago && tieneDocRef && tieneValor) {
                                    $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").saveEditData();
                                    setTimeout(function () {
                                        $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").addRow();
                                    }, 1500);
                                }

                                if (formaPagoExistente) {
                                    DevExpress.ui.notify("Ya existe un registro con la misma forma de pago y documento de referencia.", 'error', 3000);
                                    ConsultarPagosDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento);
                                }
                            });

                        }
                    }
                } else {
                    if (e.newColumnIndex == 4 && e.prevColumnIndex == 4) {
                        if (e.event.key === "Enter") {
                            setTimeout(function () {
                                actualizarPagos();
                            }, 1000);

                            var columnaFormaPago = grid.columnOption("IntForPago");
                            var celdaFormaPago = datosRow.data[columnaFormaPago.dataField];
                            var tieneFormaPago = celdaFormaPago !== null && celdaFormaPago !== "" && celdaFormaPago !== undefined

                            var columnaDocRef = grid.columnOption("StrDocref");
                            var celdaDocRef = datosRow.data[columnaDocRef.dataField];
                            var tieneDocRef = celdaDocRef !== null && celdaDocRef !== "" && celdaDocRef !== undefined

                            var columnaValor = grid.columnOption("IntValor");
                            var celdaValor = datosRow.data[columnaValor.dataField];
                            var tieneValor = celdaValor !== null && celdaValor !== "" && celdaValor !== undefined

                            validarFormaPagoExistente(grid, rowIndex, columnaFormaPago.dataField, celdaFormaPago, columnaDocRef.dataField, celdaDocRef).then(function (formaPagoExistente) {
                                if (!formaPagoExistente && tieneFormaPago && tieneDocRef && tieneValor) {
                                    $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").saveEditData();
                                    setTimeout(function () {
                                        $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").addRow();
                                    }, 1500);
                                }

                                if (formaPagoExistente) {
                                    DevExpress.ui.notify("Ya existe un registro con la misma forma de pago y documento de referencia.", 'error', 3000);
                                    ConsultarPagosDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento);
                                }
                            });

                        }
                    }
                }
            },
            onInitNewRow: function (e) {
                var grid = $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance");
                var datos = grid.getDataSource().load().done(function (g) {
                    if (g.length == 0) {
                        e.data = {
                            IntForPago: detalle_pagoPos_en_blanco.pago.IntForPago,
                            StrBanco: bancoForPagoDef,
                            StrDocref: 0
                        }
                    }
                });

                try {
                    if ($("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").totalCount() == 0) {
                        if (configuracion_transaccion_puntoventa.banco_en_pos) {
                            $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").editCell(0, 5);
                        } else {
                            $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").editCell(0, 4);
                        }
                    }
                } catch (e) {
                    setTimeout(function () {
                        if ($("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").totalCount() == 0) {
                            if (configuracion_transaccion_puntoventa.banco_en_pos) {
                                $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").editCell(0, 5);
                            } else {
                                $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").editCell(0, 4);
                            }
                        }
                    }, 200);
                }
            },
            onRowInserted: function (e) {
                if (e.data.IntValor == null || e.data.IntValor == undefined) {
                    setTimeout(function () {
                        $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").addRow();
                    }, 200);
                }
            },
            columns: [
                // ID de seguridad
                {
                    caption: "ID de seguridad",
                    dataField: "IdSeguridad",
                    //width: 0,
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
                        rowData.StrBanco = BuscarBancoDefecto(value);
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
                    //disabled: !data.habilitar_documento,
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
                    //dataType: 'number',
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
                    caption: "Gestión",
                    allowEditing: false,
                    allowSelection: false,
                    showInColumnChooser: false,
                    allowExporting: false,
                    cellTemplate: function (container, options) {
                        var grid = $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance");
                        var rowIndex = options.rowIndex;
                        var rowKey = options.key;
                        var newrow = options.row.isNewRow;
                        if (!newrow) {
                            $("<div style='text-align: center;'>")
                            .append(
                                    $("<a style='display: inline-block; text-decoration: none;' class='dx-link dx-link-delete dx-icon-trash'></a>").dxButton({
                                        elementAttr: { title: "Eliminar" },
                                        onClick: function () {
                                            //Eliminar
                                            if (rowIndex !== undefined && rowKey !== undefined && newrow !== true) {
                                                SrvDocumentos.EliminarPagoPos(rowKey).then(function (data) {
                                                    grid.refresh();
                                                    setTimeout(function () {
                                                        actualizarPagosEliminar();
                                                    }, 1000);
                                                });
                                            }
                                            else {
                                                grid.deleteRow(rowIndex);
                                                setTimeout(function () {
                                                    actualizarPagosEliminar();
                                                }, 1000);
                                            }
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                                .append($(""))
                                .appendTo(container);
                        }
                    }
                },
            ]
        }).dxDataGrid('instance');

        setTimeout(function () {
            $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").addRow();
        }, 1000);

    }

    function validarFormaPagoExistente(grid, rowIndex, columnaFormaPago, formaPago, columnaDocRef, docRef) {
        return new Promise(function (resolve, reject) {
            var filas = grid.getVisibleRows();
            var formaPagoExistente = false;

            for (var i = 0; i < filas.length; i++) {
                if (i !== rowIndex) {

                    var formaPagoFila = filas[i].data[columnaFormaPago];
                    var docRefFila = filas[i].data[columnaDocRef];

                    if (formaPagoFila == formaPago && docRefFila == docRef) {
                        formaPagoExistente = true;
                        break;
                    }
                }
            }
            resolve(formaPagoExistente)
        })
    }

    function BuscarBancoDefecto(codigo) {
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

        data.habilitar_documento = true;

        if (data == undefined || data == "") {
            DocumentosPagosPos_Storage = detalle_pagoPos_en_blanco.pago;
        } else {
            DocumentosPagosPos_Storage = data.pago;
            valor_cambio = data.Cambio;
        }

        // Recibido
        $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox(
        {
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
        });

        valor_recibido = $(".PuntoDeVenta_ModalPagoDocumento_RecibidoPos").dxNumberBox("instance").option().value;

        // Cambio
        $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox(
        {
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
        });

        // Total
        $("#PuntoDeVenta_ModalPagoDocumento_PagoTotal").dxNumberBox(
        {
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


        function AceptarPago(impresiones) {
            valor_cambio = $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox("instance").option().value;
            // Validar si la factura fue pagada totalmente
            if (valor_cambio < 0) {
                ErrorGeneral('El documento no ha sido cancelado en su totalidad');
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
                    cerrarModal('PuntoDeVenta_ModalPagoDocumento');

                    saldo_caja = data.Datos.IntSaldo;

                    if (configuracion_transaccion_puntoventa.tipo_envio_dian_pos == 0) { //No hace nada
                        txt_hgi_PuntoDeVenta_Documento = data.documento.IntDocumento;
                        PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento, true);
                    }

                    if (configuracion_transaccion_puntoventa.tipo_envio_dian_pos == 1) { //Pregunta
                        //$scope.PuntoDeVenta_ObtenerConfiguracionTransaccion(txt_hgi_PuntoDeVenta_Transaccion);
                        $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.documento.IntDocumento });
                        txt_hgi_PuntoDeVenta_Documento = data.documento.IntDocumento;
                        PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento);
                        LoadSwalConfirm('warning', 'Enviar a la DIAN', '¿Desea enviar este documento a la DIAN ?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', EnviarDian, '', NoEnvia, data.documento.IntDocumento);
                    }

                    if (configuracion_transaccion_puntoventa.tipo_envio_dian_pos == 2) {

                        //// Imprimir factura
                        //txt_hgi_PuntoDeVenta_Documento = data.documento.IntDocumento;
                        //PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento, true);

                        if (data.documento.Enviado == true) {
                            // Obtener ruta archivo PDF
                            let rutaArchivoPDF = data.documento.StrRutaPDF;

                            DevExpress.ui.notify("El documento se sincronizó correctamente a la DIAN", 'success', 3000);
                            sessionStorage.setItem("DocEdit", txt_hgi_Documento_idSeguridad);
                            $rootScope.EditarDocumento_PuntoVenta();
                            //PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento);
                            $scope.PuntoDeVenta_ObtenerConfiguracionTransaccion(txt_hgi_PuntoDeVenta_Transaccion)

                            if (rutaArchivoPDF != "") {
                                // QUEDAMO PARA QUE SE ABRA EL PDF DENTRO DEL MODAL MIENTRAS SE TERMINA DE PULIR EL AGENTE
                                configuracion_transaccion_puntoventa.IntOpcionImpresion = 1;

                                // Abrir archivo PDF en una nueva pestaña
                                if (configuracion_transaccion_puntoventa.IntOpcionImpresion == 0) {
                                    //var ventanaPDF = window.open(rutaArchivoPDF, '_blank');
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

                                        // Obtener temporal
                                        configuracion_transaccion_puntoventa.temporal_usuario = $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox("instance").option().value;

                                        // Enfocar campo según configuraciones
                                        if (configuracion_transaccion_puntoventa.temporal_usuario != "" && configuracion_transaccion_puntoventa.empresa_maneja_temporales == true) {
                                            if (configuracion_transaccion_puntoventa.crea_encabezado_doc == 1) {
                                                // Enfocar fila vacía de la grid de productos
                                                focusProducto();
                                            } else {
                                                // Enfocar documento
                                                PuntoDeVenta_Documento.focus();
                                            }
                                        } else {
                                            // Enfocar documento
                                            PuntoDeVenta_Documento.focus();
                                        }
                                    });

                                    return;
                                }

                                // Impresión directa sin confirmación
                                if (configuracion_transaccion_puntoventa.IntOpcionImpresion == 2) {
                                    // Descargar archivo PDF para su impresión directa por medio el agente local
                                    descargarPDF(rutaArchivoPDF);
                                }
                            }
                        } else {
                            console.log(data)
                            //DevExpress.ui.notify(data.documento.Strmensaje, 'error', 6000);
                            $("#txtPuntoDeVenta_DocumentoNew").dxNumberBox({ value: data.documento.IntDocumento });
                            txt_hgi_PuntoDeVenta_Documento = data.documento.IntDocumento;
                            PuntoDeVenta_ConsultarDocumento(txt_hgi_PuntoDeVenta_Documento);
                        }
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


        //Botón Aceptar
        $("#PuntoDeVenta_ModalPagoDocumento_BtnAceptar").dxButton({
            icon: "check",
            text: "Finalizar",
            type: "success",
            onClick: function (e) {
                AceptarPago(1);
            }
        });

        //Botón Imprimir 2
        //$("#PuntoDeVenta_ModalPagoDocumento_BtnImprimir2").dxButton({
        //    icon: "print",
        //    text: "Imprimir 2",
        //    type: "default",
        //    onClick: function (e) {
        //        AceptarPago(2);
        //    },
        //});

        //Botón NO Imprimir
        //$("#PuntoDeVenta_ModalPagoDocumento_BtnNoImprimir").dxButton({
        //    icon: "arrowdown",
        //    text: "No imprimir",
        //    type: "normal",
        //    onClick: function (e) {
        //        AceptarPago(0);
        //    },
        //});

        //Botón Cancelar
        $("#PuntoDeVenta_ModalPagoDocumento_BtnCancelar").dxButton({
            icon: "close",
            text: "Cancelar",
            type: "danger",
            onClick: function (e) {
                valor_cambio = $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox("instance").option().value;
                // Validar si la factura fue pagada totalmente
                if (valor_cambio < 0) {
                    ErrorGeneral('El documento no ha sido cancelado en su totalidad');
                }
                $("#PuntoDeVenta_ModalPagoDocumento_gridMovimientos").dxDataGrid("instance").cancelEditData();
                // Cerrar ventana de Pagos
                cerrarModal('PuntoDeVenta_ModalPagoDocumento');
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
        $('#txt_filtro_DocumentosPagoPos_Detalle_FPago_' + DocumentosPagosPos_Storage.length).focus();

    }

    function documento_banco_pago_pendiente_Por_Actualizar(index) {
        $("#txtdocumento_banco_pagoPos_Boton_" + index).show();
        $("#txtdocumento_banco_pagoPos_Boton_" + index).dxButton({ accessKey: "si" });
    }

    //Actualizar Documento Banco Pago
    //function ActualizarDocumentoBancoPago(detalle, index) {
    //    detalle = {
    //        "IdSeguridad": detalle.IdSeguridad,
    //        "IntTransaccion": txt_hgi_PuntoDeVenta_Transaccion,
    //        "IntDocumento": txt_hgi_PuntoDeVenta_Documento,//$("#TxtDocumentosPago_Documento").dxNumberBox("instance").option().value,
    //        "IdRegistro": index,
    //        "IntForPago": $("#txt_filtro_DocumentosPagoPos_Detalle_FPago_" + index).val(),//detalle.FPago,
    //        "StrDocRef": (detalle.DocRef == undefined || detalle.DocRef == "") ? "0" : detalle.DocRef,
    //        "StrBanco": $("#txt_filtro_DocumentosPagoPos_Detalle_Banco_" + index).val(),//detalle.StrBanco,
    //        "IntValor": $('#txtdocumento_banco_pagoPos_Valor_' + index).dxNumberBox("instance").option().value,//detalle.Valor,
    //        "StrObservaciones": ($("#txtdocumento_observacion_pagoPos_cursor_" + index).val() == undefined || $("#txtdocumento_observacion_pagoPos_cursor_" + index).val() == "") ? "" : $("#txtdocumento_observacion_pagoPos_cursor_" + index).val(),//detalle.StrObservaciones//detalle.N
    //        "StrTransref": "0",
    //    }
    //    //angular.element('#DocumentosPagoController').scope().GuardarDetallePagoDocumentoCtrl(detalle, index);		
    //    $rootScope.GuardarPagoDocumentoCtrl(detalle, index);
    //}

    //$rootScope.GuardarPagoDocumentoCtrl = function (detalle, index) {
    //    if (detalle.IdSeguridad == undefined || detalle.IdSeguridad == "") {
    //        //validación para que no guarde dos veces el mismo detalle
    //        if (guardando_doc_pago_en_proceso) {
    //            DevExpress.ui.notify("El proceso anterior, aun no ha ternimado", 'error', 3000);
    //            return false;
    //        } else {
    //            guardando_doc_pago_en_proceso = true;
    //        }
    //        $("#txtdocumento_banco_pago_Boton_" + index).hide();
    //        SrvDocumentos.GuardarPago(detalle).then(function (data) {
    //            //$("#txtdocumento_banco_pago_Boton_" + index).hide();
    //            consecutivoPagoPos = 0;
    //            valor_cambio = data.Cambio;
    //            //$('.PuntoDeVenta_ModalPagoDocumento_RecibidoPos').text("PAGO:  " + FormatoHgi.monto(data.Pagado).replace("$-", "-$"));
    //            $('.PuntoDeVenta_ModalPagoDocumento_RecibidoPos').dxNumberBox({ value: FormatoHgi.monto(data.Pagado) });
    //            $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox({ value: FormatoHgi.monto(data.Cambio) });
    //            ConsultarDocumentosPagoPos(data);
    //            setTimeout(function () {
    //                $('#txt_filtro_DocumentosPagoPos_Detalle_FPago_' + (index + 1)).focus();
    //                guardando_doc_pago_en_proceso = false;
    //            }, 2000);
    //        }, function (response) {
    //            guardando_doc_pago_en_proceso = false;
    //        });
    //    } else {
    //        SrvDocumentos.EditarPago(detalle).then(function (data) {
    //            //$("#txtdocumento_banco_pago_Boton_" + index).hide();
    //            var lista_detalles_actualizados = data.detalles;
    //            consecutivoPagoPos = 0;
    //            valor_cambio = data.Cambio;
    //            //$('.PuntoDeVenta_ModalPagoDocumento_RecibidoPos').text("PAGO:  " + FormatoHgi.monto(data.Pagado).replace("$-", "-$"));
    //            $('.PuntoDeVenta_ModalPagoDocumento_RecibidoPos').dxNumberBox({ value: FormatoHgi.monto(data.Pagado) });
    //            $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox({ value: FormatoHgi.monto(data.Cambio) });
    //            ConsultarDocumentosPagoPos(data);
    //            setTimeout(function () {
    //                $('#txt_filtro_DocumentosPagoPos_Detalle_FPago_' + (index + 1)).focus();
    //                guardando_doc_pago_en_proceso = false;
    //            }, 2000);
    //        });
    //    }
    //}

    //function EliminarPagoPos(IdSeguridad) {
    //    SrvDocumentos.EliminarPagoPos(IdSeguridad).then(function (data) {
    //        valor_cambio = data.Cambio;
    //        //$('.PuntoDeVenta_ModalPagoDocumento_RecibidoPos').text("PAGO:  " + FormatoHgi.monto(data.Pagado).replace("$-", "-$"));
    //        $('.PuntoDeVenta_ModalPagoDocumento_RecibidoPos').dxNumberBox({ value: FormatoHgi.monto(data.Pagado) });
    //        $("#PuntoDeVenta_ModalPagoDocumento_CambioPos").dxNumberBox({ value: FormatoHgi.monto(data.Cambio) });
    //        ConsultarDocumentosPagoPos(data);
    //    });
    //}

    function ValidaTopeUVT(total_doc) {
        //$("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: false });
        //$("#PuntoDeVenta_BtnPago").dxButton({ visible:true, disabled: false });

        if (configuracion_transaccion_puntoventa.punto_venta == 1 && configuracion_transaccion_puntoventa.transaccion_control_uvt > 0) {

            var tope_uvt = (configuracion_transaccion_puntoventa.valor_uvt > 0) ? (configuracion_transaccion_puntoventa.valor_uvt * 5) : 0;

            if (total_doc > tope_uvt) {

                if (configuracion_transaccion_puntoventa.transaccion_control_uvt == 1) {
                    LoadSwalBasic('error', 'Notificación', "Total del Documento supera las 5 UVT según Resolución 001092, este Documento debe ser una Factura Electrónica", 'btn btn-danger', 'Aceptar');
                }
                else if (configuracion_transaccion_puntoventa.transaccion_control_uvt == 2) {
                    LoadSwalBasic('error', 'Notificación', "Total del Documento supera las 5 UVT según Resolución 001092, este Documento debe ser una Factura Electrónica", 'btn btn-danger', 'Aceptar');
                    $("#PuntoDeVenta_BtnImprimirDocumento").dxButton({ disabled: true });

                    console.log("bloquea por UVT == 2")
                    $("#PuntoDeVenta_BtnPago").dxButton({ visible: false, disabled: true });
                }
            }
        }

    }

    //** MODAL ESTADO CAJA **//
    $('#popup_estadocaja_puntoVenta').dxScrollView({
        width: '100%',
        height: '100%',
        showScrollbar: 'onScroll',
        direction: 'vertical',
    });

    const popup_estadocaja = $('#popup_estadocaja_puntoVenta').dxPopup({
        width: 500,
        height: 250,
        container: '.dx-item-selected',
        showTitle: true,
        title: 'Estado Caja',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: true,
        showCloseButton: true,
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
        width: 700,
        height: 500,
        container: '.content-wrapper',
        showTitle: true,
        title: 'Cerrar Caja',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: false,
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
        height: 500,
        container: '.content-wrapper',
        showTitle: true,
        title: 'Retiro Parcial',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: false,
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
                  //{
                  //    location: "after",
                  //    widget: "dxButton",
                  //    //visible: Agregar,
                  //    options: {
                  //        icon: "add", elementAttr: { title: "Nuevo" },
                  //        onClick: function () {
                  //            $("#gridDetalleCierre_puntoVenta").dxDataGrid("instance").addRow();
                  //        }
                  //    }
                  //}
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
                    //IntRecaudos: $(".EstadoMovimientosCaja_Recaudos_puntoVenta").dxNumberBox("instance").option().value,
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
                    //IntRecaudos: $(".EstadoMovimientosCaja_Recaudos_puntoVenta").dxNumberBox("instance").option().value,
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

                                LoadSwalConfirm2('success', 'Notificación', 'Caja cerrada exitosamente', 'btn btn-success', 'Aceptar', alertaNoDetalle);
                                function alertaNoDetalle() {
                                    LoadSwalConfirm2('warning', 'Notificación', 'El documento no tiene datos.', 'btn btn-warning', 'Aceptar', cerrarTabPuntoVenta);
                                }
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

                                                LoadSwalConfirm3('success', 'Notificación', 'Caja cerrada exitosamente', 'btn btn-success', 'Aceptar', imprimirMovimiento, "2640213", data.Datos.IdDetReg);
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
                        dataSource: Lista_FormasPago,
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
                  //{
                  //    location: "after",
                  //    widget: "dxButton",
                  //    //visible: Agregar,
                  //    options: {
                  //        icon: "add", elementAttr: { title: "Nuevo" },
                  //        onClick: function () {
                  //            $("#gridDetalleRetiroParcial_puntoVenta").dxDataGrid("instance").addRow();
                  //        }
                  //    }
                  //}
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

                saldo_caja = $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox("instance").option().value;

                if (valor_retiro == 0 || isNaN(valor_retiro)) {
                    LoadSwalBasic('warning', 'Notificación', 'No hay detalle del retiro', 'btn btn-warning', 'Aceptar');
                } else {
                    var ObjMovimientoCaja = ({
                        StrIdCaja: Datos_PuntoDeVenta_StrIdCaja,
                        IntBase: $(".EstadoMovimientosCaja_Base_puntoVenta").dxNumberBox("instance").option().value,
                        IntVentas: $(".EstadoMovimientosCaja_Ventas_puntoVenta").dxNumberBox("instance").option().value,
                        //IntRecaudos: $(".EstadoMovimientosCaja_Recaudos_puntoVenta").dxNumberBox("instance").option().value,
                        IntRetiros: $(".EstadoMovimientosCaja_Retiros_puntoVenta").dxNumberBox("instance").option().value,
                        IntSaldo: $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox("instance").option().value,
                    });

                    var ObjEstadoCaja = ({
                        StrIdCaja: Datos_PuntoDeVenta_StrIdCaja,
                        IntBase: $(".EstadoMovimientosCaja_Base_puntoVenta").dxNumberBox("instance").option().value,
                        IntVentas: $(".EstadoMovimientosCaja_Ventas_puntoVenta").dxNumberBox("instance").option().value,
                        //IntRecaudos: $(".EstadoMovimientosCaja_Recaudos_puntoVenta").dxNumberBox("instance").option().value,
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
                        dataSource: Lista_FormasPago,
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
            };
        }

        /**
         * Actualizar estado caja
         */
        // Estado caja
        $(".EstadoMovimientosCaja_Base_puntoVenta").dxNumberBox({ value: estadoCaja.IntBase });
        $(".EstadoMovimientosCaja_Ventas_puntoVenta").dxNumberBox({ value: estadoCaja.IntVentas });
        //$(".EstadoMovimientosCaja_Recaudos_puntoVenta").dxNumberBox({ value: estadoCaja.IntRecaudos });
        //$(".EstadoMovimientosCaja_VentasCredito_puntoVenta").dxNumberBox({ value: 0 });
        $(".EstadoMovimientosCaja_Retiros_puntoVenta").dxNumberBox({ value: estadoCaja.IntRetiros });
        $(".EstadoMovimientosCaja_Saldo_puntoVenta").dxNumberBox({ value: estadoCaja.IntSaldo });
    }

    $("#PuntoDeVentaController").on("keydown", function (e) {
        if (e.which === 114) {
            e.preventDefault();

            if (puntoDeVenta_valorTope != 0) {
                if (saldo_caja > puntoDeVenta_valorTope) {
                    LoadSwalConfirm2('warning', 'Notificación', 'Esta sobrepasando el tope de la caja', 'btn btn-warning', 'Aceptar', F3abrirmodalPagoPuntoVenta);
                } else {
                    F3abrirmodalPagoPuntoVenta();
                }
            } else {
                F3abrirmodalPagoPuntoVenta();
            }
        }
    });

    function F3abrirmodalPagoPuntoVenta() {
        // Validar si el documento está vacío
        if (txt_hgi_PuntoDeVenta_Documento == "" || txt_hgi_PuntoDeVenta_Documento == null) {
            DevExpress.ui.notify("El documento no puede estar vacío.", 'error', 3000);
            return;
        }

        if ($("#PuntoDeVenta_BtnPago").is(":visible")) {
            abrirModal('PuntoDeVenta_ModalPagoDocumento');

            ConsultarPagosDocumentoPOS(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento);

            imagen_de_carga = false;
            SrvDocumentos.ObtenerPorDocumentoPagoPos(txt_hgi_PuntoDeVenta_Transaccion, txt_hgi_PuntoDeVenta_Documento).then(function (data) {
                ConsultarDocumentosPagoPos(data);
                imagen_de_carga = true;
            });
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
                        //if (configuracion_transaccion_puntoventa.det_mostrar_producto_gratis) {
                        //    setTimeout(function () { $('input[name="txtPuntoDeVenta_Detalle_Producto_Gratis_cursor_' + documento_idControlProducto_PuntoVenta + '"]').parent().focus() }, 200);
                        //} else {
                        //    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        //}
                        //if (configuracion_transaccion_puntoventa.det_producto_cubierto) {
                        //    setTimeout(function () { $('input[name="txtPuntoDeVenta_Detalle_Producto_Cubierto_cursor_' + documento_idControlProducto_PuntoVenta + '"]').parent().focus() }, 200);
                        //} else {
                        //    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        //}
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
                    //if (configuracion_transaccion_puntoventa.det_mostrar_producto_gratis) {
                    //    setTimeout(function () { $('input[name="txtPuntoDeVenta_Detalle_Producto_Gratis_cursor_' + documento_idControlProducto_PuntoVenta + '"]').parent().focus() }, 200);
                    //} else {
                    //    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    //}
                    //if (configuracion_transaccion_puntoventa.det_producto_cubierto) {
                    //    setTimeout(function () { $('input[name="txtPuntoDeVenta_Detalle_Producto_Cubierto_cursor_' + documento_idControlProducto_PuntoVenta + '"]').parent().focus() }, 200);
                    //} else {
                    //    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    //}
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
    Obtener_F4_Producto_PuntoVenta = function (Codigo) {
        return seleccionarProducto_PuntoVenta(Codigo);
    };

    var cant_busquedas = 0;
    function seleccionarProducto_PuntoVenta(Codigo) {
        fLen = Datos_F4_Producto_PuntoVenta.length;
        var ProductoExiste = false;
        for (i = 0; i < fLen; i++) {
            if (Datos_F4_Producto_PuntoVenta[i].Codigo == Codigo || Datos_F4_Producto_PuntoVenta[i].EAN == Codigo) {

                if (configuracion_transaccion_puntoventa.det_mostrar_producto_gratis) {
                    setTimeout(function () { $('input[name="txtPuntoDeVenta_Detalle_Producto_Gratis_cursor_' + documento_idControlProducto_PuntoVenta + '"]').parent().focus() }, 200);
                } else if (configuracion_transaccion_puntoventa.det_producto_cubierto) {
                    setTimeout(function () { $('input[name="txtPuntoDeVenta_Detalle_Producto_Cubierto_cursor_' + documento_idControlProducto_PuntoVenta + '"]').parent().focus() }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote && Datos_F4_Producto_PuntoVenta[i].ManejaLote == 1) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Lote_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Talla_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_asume_cantidad != 1 && (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor != 1)) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                    setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                    setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                    setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                } else {
                    setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Boton_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                }

                if (Datos_F4_Producto_PuntoVenta[i].ManejaLote == 1) {
                    prod_maneja_lote = true;
                } else {
                    prod_maneja_lote = false;
                }

                $("#txtPuntoDeVenta_Detalle_Producto_" + documento_idControlProducto_PuntoVenta).dxTextBox({ value: Datos_F4_Producto_PuntoVenta[i].Codigo });
                $('#txtPuntoDeVenta_Detalle_Descripcion_' + documento_idControlProducto_PuntoVenta).text(Datos_F4_Producto_PuntoVenta[i].Descripcion.toString());
                $("#txtPuntoDeVenta_Detalle_Cantidad_" + documento_idControlProducto_PuntoVenta).dxNumberBox({ value: (configuracion_transaccion_puntoventa.det_asume_cantidad == 0) ? 0 : (configuracion_transaccion_puntoventa.det_cantidad_minima == 0) ? 1 : configuracion_transaccion_puntoventa.det_cantidad_minima });
                $("#txtPuntoDeVenta_Detalle_ValorUnitario_" + documento_idControlProducto_PuntoVenta).dxNumberBox({ value: Datos_F4_Producto_PuntoVenta[i].Precio });
                $("#txtPuntoDeVenta_Detalle_ValorUnitario_Sin_" + documento_idControlProducto_PuntoVenta).dxNumberBox({ value: Datos_F4_Producto_PuntoVenta[i].PreciosinIva });
                documento_detalle_activo_PuntoVenta.StrProducto = Codigo;

                if (txt_hgi_Documento_Descuento > 0) {
                    $("#txtPuntoDeVenta_Detalle_Porcentaje_Des_" + documento_idControlProducto_PuntoVenta).dxNumberBox({ value: txt_hgi_Documento_Descuento });
                    detalle.IntPorDescuento = txt_hgi_Documento_Descuento;

                    //txtPuntoDeVenta_Detalle_VrDes_
                    //detalle.IntValorDescuento = (Datos_F4_Producto_PuntoVenta[i].Precio * txt_hgi_Documento_Descuento) * configuracion_transaccion_puntoventa.det_cantidad_minima;
                    //$("#txtPuntoDeVenta_Detalle_VrDes_" + documento_idControlProducto_PuntoVenta).dxNumberBox({ value: detalle.IntValorDescuento });

                }

                if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                    if (configuracion_transaccion_puntoventa.maneja_incremento_serie) {
                        $("#txtPuntoDeVenta_Detalle_Serie_" + documento_idControlProducto_PuntoVenta).dxTextBox({ value: documento_idControlProducto_PuntoVenta });
                    }
                } else {
                    if (configuracion_transaccion_puntoventa.maneja_incremento_serie) {
                        detalle.StrSerie = documento_idControlProducto_PuntoVenta;
                    }
                }

                $("#txt_filtro_Documento_Detalle_Sucursal_" + documento_idControlProducto_PuntoVenta).val(txt_hgi_PuntoDeVenta_Sucursal);
                detalle.StrSucursal = txt_hgi_PuntoDeVenta_Sucursal;

                $("#txt_filtro_Documento_Detalle_Ccosto_" + documento_idControlProducto_PuntoVenta).val(txt_hgi_PuntoDeVenta_Ccosto);
                detalle.StrCCosto = txt_hgi_PuntoDeVenta_Ccosto;

                $("#txt_filtro_Documento_Detalle_SubCcosto_" + documento_idControlProducto_PuntoVenta).val(txt_hgi_PuntoDeVenta_SubCcosto);
                detalle.StrSubCCosto = txt_hgi_PuntoDeVenta_SubCcosto;

                if (configuracion_transaccion_puntoventa.maneja_lote_vencimiento && configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                    SrvLotes.ObtenerLoteVencimiento(Codigo.codigo_producto, txt_hgi_PuntoDeVenta_Bodega, 0).then(function (item) {
                        if (item) {
                            $("#txtPuntoDeVenta_Detalle_Lote_" + documento_idControlProducto_PuntoVenta).dxTextBox({ value: item });
                        } else {

                            if (configuracion_transaccion_puntoventa.control_existencias > 0 && configuracion_transaccion_puntoventa.det_valida_cantidad) {
                                setTimeout(function () {
                                    DevExpress.ui.notify("El lote próximo a vencer no tiene existencias", 'warning', 3000);
                                }, 3000);
                            } else {
                                DevExpress.ui.notify("El lote próximo a vencer no tiene existencias", 'warning', 3000);
                            }
                        }

                        if (Codigo.Talla != undefined) {
                            $("#txtPuntoDeVenta_Detalle_Talla_" + documento_idControlProducto_PuntoVenta).dxTextBox({ value: Codigo.Talla });
                        }

                        if (Codigo.Color != undefined) {
                            $("#txtPuntoDeVenta_Detalle_Color_" + documento_idControlProducto_PuntoVenta).dxTextBox({ value: Codigo.Color });
                        }

                        if (Codigo.Factor != undefined && configuracion_transaccion_puntoventa.asigna_factor == 2) {
                            $("#txtPuntoDeVenta_Detalle_Factor_" + documento_idControlProducto_PuntoVenta).dxNumberBox({ value: Codigo.Factor });
                        }
                    });
                } else {
                    if (Codigo.Lote != undefined) {
                        $("#txtPuntoDeVenta_Detalle_Lote_" + documento_idControlProducto_PuntoVenta).dxTextBox({ value: Codigo.Lote });
                    } else {
                        $("#txtPuntoDeVenta_Detalle_Lote_" + documento_idControlProducto_PuntoVenta).dxTextBox({ value: "0" });
                    }

                    if (Codigo.Talla != undefined) {
                        $("#txtPuntoDeVenta_Detalle_Talla_" + documento_idControlProducto_PuntoVenta).dxTextBox({ value: Codigo.Talla });
                    } else {
                        $("#txtPuntoDeVenta_Detalle_Talla_" + documento_idControlProducto_PuntoVenta).dxTextBox({ value: "0" });
                    }

                    if (Codigo.Color != undefined) {
                        $("#txtPuntoDeVenta_Detalle_Color_" + documento_idControlProducto_PuntoVenta).dxTextBox({ value: Codigo.Color });
                    } else {
                        $("#txtPuntoDeVenta_Detalle_Color_" + documento_idControlProducto_PuntoVenta).dxTextBox({ value: "0" });
                    }

                    if (Codigo.Factor != undefined && configuracion_transaccion_puntoventa.asigna_factor == 2) {
                        $("#txtPuntoDeVenta_Detalle_Factor_" + documento_idControlProducto_PuntoVenta).dxNumberBox({ value: Codigo.Factor });
                    } else {
                        $("#txtPuntoDeVenta_Detalle_Factor_" + documento_idControlProducto_PuntoVenta).dxNumberBox({ value: 1 });
                    }
                }


                ProductoExiste = true;
                $rootScope.validaExistencia_PuntoVenta(Codigo, documento_idControlProducto_PuntoVenta);
                break;
            }
        }

        if (ProductoExiste == false) {
            //Si el codigo de producto, no existe, entonces se busca en todos los codigos relacionados(EAN,Equivalente)
            SrvProductos.ConsultarProductoItem(Codigo).then(function (item) {
                if (item == "" || item.codigo_producto == "" || item.codigo_producto == null) {
                    $('#txtPuntoDeVenta_Detalle_Descripcion_' + documento_idControlProducto_PuntoVenta).text("");
                    $('#txtPuntoDeVenta_Detalle_Producto_cursor_' + documento_idControlProducto_PuntoVenta).focus();
                    DevExpress.ui.notify("Producto No Existe.", 'error', 3000);
                    $('#txtPuntoDeVenta_Detalle_Producto_cursor_' + documento_idControlProducto_PuntoVenta).val("")

                    //$('#txtPuntoDeVenta_Detalle_Producto_cursor_' + documento_idControlProducto_PuntoVenta).attr('placeholder', Codigo);
                    return false;
                } else {
                    cant_busquedas += 1;
                    //Se hace esta validación, ya que si el producto se modifica mientras la vista de documentos
                    //ya esta cargada, entonces no se podria ubicar el producto en la lista local del F4
                    if (cant_busquedas < 2) {
                        seleccionarProducto_PuntoVenta(item);
                    }
                }
            });
        } else {
            //$('#txtPuntoDeVenta_Detalle_Producto_cursor_' + documento_idControlProducto_PuntoVenta).attr('placeholder', '');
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
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Talla_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_asume_cantidad != 1 && (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor != 1)) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Boton_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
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
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Talla_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_asume_cantidad != 1 && (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor != 1)) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Boton_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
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

        fLen = PuntoDeVenta_Datos_F4_Lotes.length;
        var LoteExiste = false;
        for (i = 0; i < fLen; i++) {
            if (PuntoDeVenta_Datos_F4_Lotes[i].IdSeguridad == Codigo) {
                $("#txtPuntoDeVenta_Detalle_Lote_" + documento_idControlProducto_PuntoVenta).dxTextBox({ value: PuntoDeVenta_Datos_F4_Lotes[i].StrLote });

                LoteExiste = true;
                break;
            }
        }

        if (LoteExiste == false) {

            var codigo_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_' + documento_idControlProducto_PuntoVenta).val()
            var codigo_talla = "0";
            var codigo_color = "0";

            if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                codigo_talla = $('#txtPuntoDeVenta_Detalle_Talla_cursor_' + documento_idControlProducto_PuntoVenta).val();
            }

            if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                codigo_color = $('#txtPuntoDeVenta_Detalle_Color_cursor_' + documento_idControlProducto_PuntoVenta).val()
            }

            imagen_de_carga = false;
            SrvLotes.ObtenerExistencia(codigo_producto, Codigo).then(function (resp) {
                if (resp == "no existe" || resp == "no asociado") {
                    //$('#txtPuntoDeVenta_Detalle_Lote_cursor_' + documento_idControlProducto_PuntoVenta).focus();

                    if (cant_busquedas_lote_pv == 0) {
                        LoadSwalConfirm('warning', 'Notificacion', 'Lote no existe, ¿Desea crearlo?', 'btn btn-warning', 'Aceptar', 'btn btn-light', 'Cancelar', AbrirModalLotepuntoVenta, Codigo, CancelarAlertaLotePuntoVenta);
                        cant_busquedas_lote_pv++
                    }
                    $('#txtPuntoDeVenta_Detalle_Lote_cursor_' + documento_idControlProducto_PuntoVenta).val("")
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

                if (resp == "asociado" && (configuracion_transaccion_puntoventa.det_origen_valor_unitario == 3)) {
                    imagen_de_carga = false;
                    SrvLotes.PrecioLoteProducto(codigo_producto, Codigo, codigo_talla, codigo_color).then(function (resp) {
                        $("#txtPuntoDeVenta_Detalle_ValorUnitario_" + documento_idControlProducto_PuntoVenta).dxNumberBox({ value: resp });
                        imagen_de_carga = true;
                    })
                }
            });
        }

        return true;
    }

    function CancelarAlertaLotePuntoVenta() {
        cant_busquedas_lote_pv = 0;
        $('#txtPuntoDeVenta_Detalle_Lote_cursor_' + documento_idControlProducto_PuntoVenta).focus();

    }

    function AbrirModalLotepuntoVenta(codigo_lote) {
        //cant_busquedas_lote_pv = 0;
        var codigo_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_' + documento_idControlProducto_PuntoVenta).val()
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

                $("#txtPuntoDeVenta_Detalle_Lote_" + documento_idControlProducto_PuntoVenta).dxTextBox({ value: "" });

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
                    $("#txtPuntoDeVenta_Detalle_Lote_" + documento_idControlProducto_PuntoVenta).dxTextBox({ value: res.StrLote });
                    DevExpress.ui.notify("Lote creado exitosamente", 'success', 3000);

                    if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Talla_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_asume_cantidad != 1 && (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor != 1)) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Boton_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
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
                $('#txtPuntoDeVenta_Detalle_Lote_cursor_' + documento_idControlProducto_PuntoVenta).focus();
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
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_asume_cantidad != 1 && (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor != 1)) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Boton_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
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
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Color_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_asume_cantidad != 1 && (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor != 1)) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Boton_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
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

        fLen = PuntoDeVenta_Datos_F4_Tallas.length;
        var TallaExiste = false;
        for (i = 0; i < fLen; i++) {
            if (PuntoDeVenta_Datos_F4_Tallas[i].IdSeguridad == Codigo) {
                $("#txtPuntoDeVenta_Detalle_Talla_" + documento_idControlProducto_PuntoVenta).dxTextBox({ value: PuntoDeVenta_Datos_F4_Tallas[i].StrIdTalla });

                TallaExiste = true;
                break;
            }
        }

        if (TallaExiste == false && $("#txtPuntoDeVenta_Detalle_Talla_" + documento_idControlProducto_PuntoVenta).dxTextBox("instance").option().value != "") {

            var codigo_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_' + documento_idControlProducto_PuntoVenta).val()
            var codigo_lote = "0";
            var codigo_color = "0";

            if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                codigo_lote = $('#txtPuntoDeVenta_Detalle_Lote_cursor_' + documento_idControlProducto_PuntoVenta).val()
            }

            if (configuracion_transaccion_puntoventa.det_mostrar_color && Valores_Defecto.IntInvColor) {
                codigo_color = $('#txtPuntoDeVenta_Detalle_Color_cursor_' + documento_idControlProducto_PuntoVenta).val()
            }

            imagen_de_carga = false;
            SrvLotes.ObtenerExistenciaTalla(codigo_producto, codigo_lote, Codigo).then(function (resp) {
                if (resp == "no existe" || resp == "no asociado") {
                    $('#txtPuntoDeVenta_Detalle_Talla_cursor_' + documento_idControlProducto_PuntoVenta).focus();
                    DevExpress.ui.notify("Talla no existe.", 'error', 3000);
                    $('#txtPuntoDeVenta_Detalle_Talla_cursor_' + documento_idControlProducto_PuntoVenta).val("")
                    imagen_de_carga = true;
                    return false;
                }

                //if (resp == "no asociado") {
                //    $('#txtPuntoDeVenta_Detalle_Talla_cursor_' + documento_idControlProducto_PuntoVenta).focus();
                //    DevExpress.ui.notify("Talla no asociada.", 'error', 3000);
                //    $('#txtPuntoDeVenta_Detalle_Talla_cursor_' + documento_idControlProducto_PuntoVenta).val("")
                //    imagen_de_carga = true;
                //    return false;
                //}

                if (resp == "asociado" && (configuracion_transaccion_puntoventa.det_origen_valor_unitario == 3)) {
                    imagen_de_carga = false;
                    SrvLotes.PrecioLoteProducto(codigo_producto, codigo_lote, Codigo, codigo_color).then(function (resp) {
                        $("#txtPuntoDeVenta_Detalle_ValorUnitario_" + documento_idControlProducto_PuntoVenta).dxNumberBox({ value: resp });
                        imagen_de_carga = true;
                    })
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
            Datos_F4_Colores = data.Datos;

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
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_asume_cantidad != 1 && (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor != 1)) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                            setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                        } else {
                            setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Boton_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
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
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie1) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie1_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie2) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie2_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_serie3) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Serie3_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_asume_cantidad != 1 && (configuracion_transaccion_puntoventa.transaccion_maneja_IntCalculoFactor != 1 && configuracion_transaccion_puntoventa.transaccion_maneja_IntCantidadxFactor != 1)) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Cantidad_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_factor) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Factor_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valor_unitario) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_ValorUnitario_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_pordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Porcentaje_Des_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_capturar_valordesc) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrDes_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_sucursal) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Sucursal_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_ccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_Ccosto_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_subccosto) {
                        setTimeout(function () { $('#txt_filtro_Documento_Detalle_SubCcosto_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else if (configuracion_transaccion_puntoventa.det_mostrar_costo && configuracion_transaccion_puntoventa.det_capturar_costo) {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_VrCosto_cursor_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
                    } else {
                        setTimeout(function () { $('#txtPuntoDeVenta_Detalle_Boton_' + documento_idControlProducto_PuntoVenta).focus(); }, 200);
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

        fLen = Datos_F4_Colores.length;
        var ColorExiste = false;
        for (i = 0; i < fLen; i++) {
            if (Datos_F4_Colores[i].IdSeguridad == Codigo) {
                $("#txtPuntoDeVenta_Detalle_Color_" + documento_idControlProducto_PuntoVenta).dxTextBox({ value: Datos_F4_Colores[i].StrIdColor });

                ColorExiste = true;
                break;
            }
        }

        if (ColorExiste == false && $("#txtPuntoDeVenta_Detalle_Color_" + documento_idControlProducto_PuntoVenta).dxTextBox("instance").option().value != "") {

            var codigo_producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_' + documento_idControlProducto_PuntoVenta).val()
            var codigo_lote = "0";
            var codigo_talla = "0";

            if (configuracion_transaccion_puntoventa.det_mostrar_lote && Valores_Defecto.IntInventarioLote) {
                codigo_lote = $('#txtPuntoDeVenta_Detalle_Lote_cursor_' + documento_idControlProducto_PuntoVenta).val()
            }

            if (configuracion_transaccion_puntoventa.det_mostrar_talla && Valores_Defecto.IntInvTalla) {
                codigo_talla = $('#txtPuntoDeVenta_Detalle_Talla_cursor_' + documento_idControlProducto_PuntoVenta).val()
            }

            imagen_de_carga = false;
            SrvLotes.ObtenerExistenciaColor(codigo_producto, codigo_lote, codigo_talla, Codigo).then(function (resp) {
                if (resp == "no existe" || resp == "no asociado") {
                    $('#txtPuntoDeVenta_Detalle_Color_cursor_' + documento_idControlProducto_PuntoVenta).focus();
                    DevExpress.ui.notify("Color no existe.", 'error', 3000);
                    $('#txtPuntoDeVenta_Detalle_Color_cursor_' + documento_idControlProducto_PuntoVenta).val("")
                    imagen_de_carga = true;
                    return false;
                }

                //if (resp == "no asociado") {
                //    $('#txtPuntoDeVenta_Detalle_Color_cursor_' + documento_idControlProducto_PuntoVenta).focus();
                //    DevExpress.ui.notify("Color no asociado.", 'error', 3000);
                //    $('#txtPuntoDeVenta_Detalle_Color_cursor_' + documento_idControlProducto_PuntoVenta).val("")
                //    imagen_de_carga = true;
                //    return false;
                //}

                if (resp == "asociado" && (configuracion_transaccion_puntoventa.det_origen_valor_unitario == 3)) {
                    imagen_de_carga = false;
                    SrvLotes.PrecioLoteProducto(codigo_producto, codigo_lote, codigo_talla, Codigo).then(function (resp) {
                        $("#txtPuntoDeVenta_Detalle_ValorUnitario_" + documento_idControlProducto_PuntoVenta).dxNumberBox({ value: resp });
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
        if (Documento_impreso) {
            angular.element('#PuntoDeVentaController').scope().ConsultarDocumentoCtrl();
            Documento_impreso = false;
        }
    } catch (e) {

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

////Tecla Enter Tercero
//function TeclaEnterDocumentoTerceros() {
//	angular.element('#PuntoDeVentaController').scope().TeclaEnterDocumentoTercerosCtrl(txt_hgi_PuntoDeVenta_Tercero);
//}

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
    consecutivoProducto_PuntoVenta = 0;
    if (data != "") {
        data.forEach(function (d) {
            d.StrProducto = "";
            d.StrDescripcion = "";
            d.IntGratis = 0;
            d.IntBienCubierto = 0;
            d.IntCantidad = (configuracion_transaccion_puntoventa.det_asume_cantidad == 0) ? 0 : (configuracion_transaccion_puntoventa.det_cantidad_minima == 0) ? 1 : configuracion_transaccion_puntoventa.det_cantidad_minima;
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

    //$("#txtPuntoDeVenta_Detalle_Boton_" + id).click();
    $("#txtPuntoDeVenta_Detalle_Boton_" + id).trigger("dxclick");
    //$("#txtPuntoDeVenta_Detalle_Boton_" + id).dxButton({
    //	validationGroup: "ValidarGestionDocumentoDetalle_" + id,
    //}).dxButton("instance")._clickAction();
    //validationGroup: "ValidarGestionDocumentoDetalle_" + consecutivoProducto_PuntoVenta,
    //detalle = {
    //	"IntTransaccion": txt_hgi_PuntoDeVenta_Transaccion,
    //	"IntDocumento": txt_hgi_PuntoDeVenta_Documento,
    //	"StrProducto": detalle.StrProducto,
    //	"IntGratis": detalle.IntGratis,
    //	"IntBienCubierto": detalle.IntBienCubierto,
    //	"IntCantidad": detalle.IntCantidad,
    //	"IntValorUnitario": detalle.IntValorUnitario,
    //	"IdSeguridad": detalle.IdSeguridad,
    //	"IntPorDescuento": detalle.IntPorDescuento,
    //	"IntValorDescuento": detalle.IntValorDescuento,
    //	"CantidadMaxima": detalle.CantidadMaxima
    //}

    //angular.element('#PuntoDeVentaController').scope().GuardarDetalleDocumentoCtrl(detalle);

}

//Actualizar Detalle fuera del controlador
function ActualizarDocumentoDetalle_PuntoVenta(detalle, id) {

    //if (detalle.IdSeguridad != "" && detalle.IdSeguridad != undefined) {

    //	if (detalle.IdSeguridad == "null") {
    //		DevExpress.ui.notify("El detalle actual no tiene id de seguridad", 'error', 3000);
    //		return false;
    //	}
    //	detalle = {
    //		"IdSeguridad": detalle.IdSeguridad,
    //		"IntTransaccion": detalle.IntTransaccion,
    //		"IntDocumento": detalle.IntDocumento,
    //		"StrProducto": detalle.StrProducto,
    //		"IntGratis": detalle.IntGratis,
    //		"IntBienCubierto": detalle.IntBienCubierto,
    //		"IntCantidad": detalle.IntCantidad,
    //		"IntValorUnitario": detalle.IntValorUnitario,
    //		"IdSeguridad": detalle.IdSeguridad,
    //		"IntPorDescuento": detalle.IntPorDescuento,
    //		"IntValorDescuento": detalle.IntValorDescuento,
    //	}
    //	angular.element('#PuntoDeVentaController').scope().GuardarDetalleDocumentoCtrl(detalle, index);
    //}

    //	$("#txtPuntoDeVenta_Detalle_Boton_" + index).dxButton("instance")._clickAction();
    //$("#txtPuntoDeVenta_Detalle_Boton_" + id).dxButton({
    //	validationGroup: "ValidarGestionDocumentoDetalle_" + id,
    //}).dxButton("instance")._clickAction();
    $("#txtPuntoDeVenta_Detalle_Boton_" + id).trigger("dxclick");
}

function PuntoDeVenta_AbrirModalDocumentoDetalleProductos(control, tipo) {
    //Asignamos el nombre del control que esta solicitando la busqueda del producto
    documento_idControlProducto_PuntoVenta = control;

    if (event.keyCode == "115" || tipo == "Boton") {

        //Obtener_F4_Producto_PuntoVenta(0);
        abrirModal("PuntoDeVenta_modalF4Productos");
        //Envio el foco al filtro de busqueda
        $('#txtFiltroCodigoPuntoVenta_F4Producto').val("");
        var txtconId = $('#txtFiltroCodigoPuntoVenta_F4Producto');
        if (txtconId.length == 0) {
            $('#gridF4Productos_puntoDeVenta :input:first').attr('id', 'txtFiltroCodigoPuntoVenta_F4Producto');
        }

        //$('#txtFiltroCodigoPuntoVenta_F4Producto').keydown(function (event) {
        //	if (event.keyCode == 40) {
        //		$('#gridF4Productos_puntoDeVenta tr:eq(2)').focus();
        //	}
        //});

        //$('#gridF4Productos_puntoDeVenta').dxDataGrid({ focusedRowIndex: 0 });

        //try {
        //	$('#txtFiltroCodigoPuntoVenta_F4Producto').focus();
        //} catch (e) {

        //}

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

        abrirModal("PuntoDeVenta_modal_F4_Lotes");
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

        abrirModal("PuntoDeVenta_modal_F4_Tallas");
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

        abrirModal("PuntoDeVenta_modal_F4_Colores");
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

//************Validaciones
//Tecla Enter Producto
function ValidarCodigo_PuntoVenta(indice) {
    documento_idControlProducto_PuntoVenta = indice;
    var Producto = $('#txtPuntoDeVenta_Detalle_Producto_cursor_' + indice).val();
    $('#txtPuntoDeVenta_Detalle_Descripcion_' + indice).text("");
    if (Producto != undefined && Producto != "") {
        return Obtener_F4_Producto_PuntoVenta(Producto);
    }
}

function ValidarCodigoLote_PuntoDeVenta(indice) {
    documento_idControlProducto_PuntoVenta = indice;
    var Lote = $('#txtPuntoDeVenta_Detalle_Lote_cursor_' + indice).val();
    if (Lote != undefined && Lote != "") {
        PuntoDeVenta_Obtener_F4_Lote(Lote);
    }
}

function ValidarCodigoTalla_PuntoDeVenta(indice) {
    documento_idControlProducto_PuntoVenta = indice;
    var Talla = $('#txtPuntoDeVenta_Detalle_Talla_cursor_' + indice).val();
    if (Talla != undefined && Talla != "") {
        PuntoDeVenta_Obtener_F4_Talla(Talla);
    }
}

function ValidarCodigoColor_PuntoDeVenta(indice) {
    documento_idControlProducto_PuntoVenta = indice;
    var Color = $('#txtPuntoDeVenta_Detalle_Color_cursor_' + indice).val();
    if (Color != undefined && Color != "") {
        PuntoDeVenta_Obtener_F4_Color(Color);
    }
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
function abrirPantallaCompleta(elementoHtml) {
    // Ocultar topbar
    $("#divpanelmaster").hide();

    // Ocultar menú de navegación
    $(".navbar.navbar-expand-md.navbar-light").hide();

    //// Remover margin
    //$("#PuntoDeVentaController").css("margin", "0");

    // Mostrar botón Salir pantalla completa
    $("#PuntoDeVenta_BtnSalirFullPantalla").dxButton({ visible: true });

    // Abrir pantalla completa
    if (elementoHtml.requestFullscreen) {
        elementoHtml.requestFullscreen();
    } else if (elementoHtml.webkitRequestFullscreen) { /* Safari */
        elementoHtml.webkitRequestFullscreen();
    } else if (elementoHtml.msRequestFullscreen) { /* IE11 */
        elementoHtml.msRequestFullscreen();
    }
}

function salirPantallaCompleta() {
    // Mostrar topbar
    $("#divpanelmaster").show();

    // Mostrar menú de navegación
    $(".navbar.navbar-expand-md.navbar-light").show();

    //// Agregar margin
    //$("#PuntoDeVentaController").css("margin", "1.25rem");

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
    } catch (e) {

    }
}

document.addEventListener('keyup', e => {
    // Obtener tecla presionada
    const teclaPresionada = e.key;

    //if (teclaPresionada === 'Enter') {
    //    toggleFullScreenMode();
    //}

    // Si presionaron la tecla Escape, salir del modo Pantalla completa en el POS
    if (teclaPresionada == 'Escape') {
        //salirPantallaCompleta();
        toggleFullScreenMode();
    }

    // Si presionaron la tecla Escape, salir del modo Pantalla completa en el POS
    if (teclaPresionada == 'F11') {
        toggleFullScreenMode();
    }
},
false);

function toggleFullScreenMode() {
    if (document.fullscreenElement == null) {
        //document.documentElement.requestFullscreen();

        // Mostrar topbar
        $("#divpanelmaster").show();

        // Mostrar menú de navegación
        $(".navbar.navbar-expand-md.navbar-light").show();

        //// Ocultar footer documento
        //$("#PuntoDeVenta_FooterDocumento").hide();

        // Mostrar botón Abrir pantalla completa
        $("#PuntoDeVenta_BtnEntrarFullPantalla").dxButton({ visible: true });

        // Ocultar botón Salir pantalla completa
        $("#PuntoDeVenta_BtnSalirFullPantalla").dxButton({ visible: false });
    } else if (document.exitFullscreen) {
        //document.exitFullscreen();

        return;
    }
}

document.addEventListener("fullscreenchange", toggleFullScreenMode, false);
document.addEventListener("webkitfullscreenchange", toggleFullScreenMode, false);
document.addEventListener("mozfullscreenchange", toggleFullScreenMode, false);
