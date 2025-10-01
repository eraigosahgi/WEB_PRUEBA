
//DevExpress.localization.locale(navigator.language);

var MovimientosCaja = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoMovimientosCajaGlobal;
var codpermiso_MovimientosCaja = "40212";

MovimientosCaja_Storage = [];
AlmacenMovimientosCaja = new DevExpress.data.ArrayStore({
    key: "IntIdRegistroCaja",
    data: MovimientosCaja_Storage
});

detalle_apertura_storage = [];
var AlmacenDetalleApertura = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: detalle_apertura_storage,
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

var saldo_caja = 0;
var retiro_caja = 0;
var valor_retiro = 0;
var valor_cierre = 0;
var fecha_inicio_filtro = new Date().toDateString();
var fecha_fin_filtro = new Date().toDateString();


app.controller('ConsultaMovimientosCajaController', function ConsultaMovimientosCajaController($scope, $rootScope, $location, SrvMovimientosCaja, SrvCajas, SrvUsuariosPerfil, SrvOpcionesPorUsuario, SrvDetalleMovCaja, SrvDetalleMovCaja1, SrvDenominaciones, SrvFormasPago, SrvDocumentos) {

    var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
    if (lista_modulos != undefined || lista_modulos != null) {

        for (var i = 0; i < lista_modulos.length; i++) {
            if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                break;
            }
        }
    }

    var periodo = JSON.parse(sessionStorage.getItem("DatosUsuario"));
    var FechaFPeriodo = periodo[0].FechaFPeriodo;
    var FechaIPeriodo = periodo[0].FechaIPeriodo;

    const EstadoCaja_items_all = [
        { key: "ventas", text: "Ventas", icon: "cart" },
        { key: "devs", text: "Devoluciones", icon: "repeat" },
        { key: "rec", text: "Recaudos", icon: "money" },
        { key: "egre", text: "Egresos", icon: "undo" }
    ];

    fecha_inicio_filtro = new Date(FechaIPeriodo).toDateString();
    fecha_fin_filtro = new Date(FechaFPeriodo).toDateString();

    // Instanciar variables
    var Datos_MovimientosCaja_StrIdCaja,
        //Datos_MovimientosCaja_IntIdRegistroCaja,
        //Datos_MovimientosCaja_IntBase,
        //Datos_MovimientosCaja_IntVentas,
        //Datos_MovimientosCaja_IntRecaudos,
        //Datos_MovimientosCaja_IntRetiros,
        //Datos_MovimientosCaja_IntSaldo,
        //Datos_MovimientosCaja_IntEstado,
        Proceso = "Nuevo";

    // Obtener fecha y hora actual
    let Datos_MovimientosCaja_DatFechaA = new Date().toDateString(),
        Datos_MovimientosCaja_DatFechaC = new Date().toDateString();

    // Obtener datos usuario actual
    const datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    // Obtener usuario actual
    let Datos_MovimientosCaja_StrIdUsuario = datos_usuario[0].StrIdUsuario;

    // Usuario de apertura
    let Datos_MovimientosCaja_StrIdUsuarioA = datos_usuario[0].StrIdUsuario;

    // Usuario de cierre
    let Datos_MovimientosCaja_StrIdUsuarioC = datos_usuario[0].StrIdUsuario;

    var PerfilAdmin = false;
    var permisosUsuario = [];

    var Datos_MovimientosCaja_Detalle_DocRef = '',
        Datos_MovimientosCaja_Detalle_Observaciones = '';

    var listaLookupMovimientosDeCaja_Caja;
    var listaFormasPago = [];
    var listaFormasPago_Efectivo = [];
    var listaDenominaciones = [];

    var ValidarGestionMovimientosCaja = "ValidarGestionMovimientosCaja";
    $("#validacion_MovimientosCaja").dxValidationSummary(
        {
            validationGroup: ValidarGestionMovimientosCaja
        });

    SrvDenominaciones.ObtenerSinPermiso().then(function (data) {
        listaDenominaciones = data.Datos;
    });

    SrvFormasPago.ObtenerActivas().then(function (data) {
        listaFormasPago = data;
    });

    $.ajax({
        type: "GET",
        url: sessionStorage.getItem("RutaServicios") + '/api/FormasPago/ConsultarActivasEfectivo?valida_permiso=false',
        headers:
        {
            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
        },
        success: function (datos) {
            listaFormasPago_Efectivo = datos;
        },
    }).fail(function (response) {
        DevExpress.ui.notify(response, 'error', 9000);
    });

    SrvUsuariosPerfil.ObtenerPerfilAdmin(Datos_MovimientosCaja_StrIdUsuario).then(function (resp) {
        PerfilAdmin = resp;
        if (PerfilAdmin) {

            //Consulta todas las cajas
            $('#txtMovimientosCaja_StrIdCaja').dxLookup({
                label: "Caja",
                accessKey: 'MovimientosCaja_StrIdCaja',
                dataSource: DevExpress.data.AspNet.createStore({
                    key: 'StrIdCaja',
                    loadUrl: sessionStorage.getItem("RutaServicios") + "/api/Cajas/ConsultarNew?valida_permiso=false&activas=false&estados=true",
                    loadParams: { select: "[ 'StrIdCaja', 'StrDescripcion', 'IntActiva', 'IntEstado']" },
                    onBeforeSend: function (method, ajaxOptions) {
                        ajaxOptions.data.sort = '[{"selector":' + "'StrIdCaja'" + ', "desc":false}]'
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
                                        $('#txtMovimientosCaja_StrIdCaja').dxLookup("instance").close();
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
                        $("#BtnActualizarCajaMov").dxButton({ visible: true });
                        // Enfocar el siguiente campo
                        envia_foco_al_siguiente_campo(e.component._options._optionManager._options.tabIndex);
                        return;
                    }
                    $("#BtnActualizarCajaMov").dxButton({ visible: false });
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
        }
        else {
            // Consulta las cajas asignadas a ese usuario
            $('#txtMovimientosCaja_StrIdCaja').dxLookup({
                label: "Caja",
                accessKey: 'MovimientosCaja_StrIdCaja',
                dataSource: DevExpress.data.AspNet.createStore({
                    key: 'StrIdCaja',
                    loadUrl: sessionStorage.getItem("RutaServicios") + "/api/Cajas/ConsultarAsignado?valida_permiso=false&activas=false&estados=true",
                    loadParams: { select: "[ 'StrIdCaja', 'StrDescripcion', 'IntActiva', 'IntEstado']" },
                    onBeforeSend: function (method, ajaxOptions) {
                        ajaxOptions.data.sort = '[{"selector":' + "'StrIdCaja'" + ', "desc":false}]'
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
                                        $('#txtMovimientosCaja_StrIdCaja').dxLookup("instance").close();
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
                    $("#BtnActualizarCajaMov").dxButton({ visible: false });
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
        }

        // Enfocar caja del modal Seleccionar caja
        var index = $("#txtMovimientosCaja_StrIdCaja").dxLookup("instance").option().tabIndex;
        envia_foco_al_siguiente_campo(Number(index - 1));
    });




    /**
     * Campos filtros
     */
    // Obtener permisos del usuario / Datos_MovimientosCaja_StrIdUsuario
    // Validar si tiene perfil de Administrador
    // Sino, obtener las cajas que tenga asignadas

    // Caja
    var LookupMovimientosDeCaja_Caja = $("#txtMovimientosCaja_StrIdCaja").dxLookup({
        label: "Caja",
        tabIndex: codpermiso_MovimientosCaja + '3',
        accessKey: 'MovimientosCaja_StrIdCaja',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            ConsultarMovimientoCaja();
        },
    }).dxValidator({
        validationGroup: ValidarGestionMovimientosCaja,
        validationRules: [
            {
                type: 'required',
                message: 'Caja requerido(a)'
            },
        ]
    });

    function ConsultarMovimientoCaja() {
        Datos_MovimientosCaja_StrIdCaja = $("#txtMovimientosCaja_StrIdCaja").dxLookup("instance").option().value;
        var index = $("#txtMovimientosCaja_StrIdCaja").dxLookup("instance").option().tabIndex;

        // Validar si el campo está vacío = no han seleccionado una caja
        if (Datos_MovimientosCaja_StrIdCaja == null || Datos_MovimientosCaja_StrIdCaja == '') {
            // Limpiar vista
            limpiarMovimientosCaja();

            // Ocultar campos
            $(".campo_encabezado").hide();

            // Ocultar Estado caja
            $(".estado_caja_container").hide();

            // Ajustar posición contenedores
            $("#PnlGridMovimientosCaja .row .container_left").removeClass("col-md-6").addClass("col-md-12");

            $("#BtnAbrirCajaMov").dxButton({ disabled: true });
            $("#BtnRetiroParcialMov").dxButton({ disabled: true });
            $("#BtnCerrarCajaMov").dxButton({ disabled: true });
            $("#BtnActualizarCajaMov").dxButton({ disabled: true });


            // Enfocar Caja
            envia_foco_al_siguiente_campo(index - 1);

        } else {
            SrvCajas.ConsultarPorId(Datos_MovimientosCaja_StrIdCaja).then(function (resp) {

                //Consulta el estado de la caja para habilitar o no los botones
                var estado = resp.Datos.IntEstado;
                if (estado) {
                    $("#BtnAbrirCajaMov").dxButton({ disabled: true });
                    $("#BtnRetiroParcialMov").dxButton({ disabled: false });
                    $("#BtnCerrarCajaMov").dxButton({ disabled: false });
                    $("#BtnActualizarCajaMov").dxButton({ disabled: false });
                } else {
                    $("#BtnAbrirCajaMov").dxButton({ disabled: false });
                    $("#BtnRetiroParcialMov").dxButton({ disabled: true });
                    $("#BtnCerrarCajaMov").dxButton({ disabled: true });
                    $("#BtnActualizarCajaMov").dxButton({ disabled: true });
                }
            });

            /**
             * Consultar los Movimientos de la Caja
             */
            // Validar si usuario tiene permisos de administrador
            if (Datos_MovimientosCaja_StrIdUsuario != null) {
                // Consultar permisos del usuario
                if (PerfilAdmin) {
                    // Habilitar campo Usuario
                    $("#txtMovimientosCaja_Usuario").dxLookup({ disabled: false, readOnly: false });
                    // Obtener Movimientos de Caja
                    Maestro_MovimientosCaja_Obtener(Datos_MovimientosCaja_StrIdCaja, Datos_MovimientosCaja_StrIdUsuario, fecha_inicio_filtro, fecha_fin_filtro);
                    // Ajustar posición contenedores
                    $("#PnlGridMovimientosCaja .row .container_left").removeClass("col-md-12").addClass("col-md-6");

                    // Mostrar Estado caja
                    $(".estado_caja_container").show();
                    // Enfocar Caja
                    envia_foco_al_siguiente_campo(Number(index));
                } else {
                    // Deshabilitar campo Usuario
                    $("#txtMovimientosCaja_Usuario").dxLookup({ disabled: true, readOnly: true });
                }
            }

            /**
            * Consultar el Estado de la Caja
            */
            // Consultar permisos del usuario
            SrvOpcionesPorUsuario.ConsultarPorCodigo('2640212').then(function (resp) {

                permisosUsuario = resp;

                // Obtener el estado de la caja
                Maestro_MovimientosCaja_ObtenerEstadoCaja(Datos_MovimientosCaja_StrIdCaja, false);

                // Validar si se obtuvieron permisos del usuario
                if (permisosUsuario) {
                    // Validar si el usuario tiene permisos de Gestión sobre Movimientos de Caja
                    if (permisosUsuario[0].Gestion == true) {
                        // Ajustar posición contenedores
                        $("#PnlGridMovimientosCaja .row .container_left").removeClass("col-md-12").addClass("col-md-6");

                        // Mostrar Estado caja
                        $(".estado_caja_container").show();

                        $("#BtnActualizarCajaMov").dxButton({ visible: true });
                    }
                }
            });

            // Mostrar campos
            $(".campo_encabezado").show();

            // Fecha de apertura
            $('#txtMovimientosCaja_DatFechaA').dxDateBox({
                label: "Fecha de apertura",
                tabIndex: -1,
                accessKey: 'MovimientosCaja_DatFechaA',
                type: 'datetime',
                value: Datos_MovimientosCaja_DatFechaA,
                readOnly: true,
                displayFormat: 'yyyy-MM-dd HH:mm:ss',
                inputAttr: { 'aria-label': 'Fecha de apertura' },
                onValueChanged: function (data) {
                    // Obtener valor campo
                    Datos_MovimientosCaja_DatFechaA = data.value;
                },
            });


            // Fecha de cierre
            $('#txtMovimientosCaja_DatFechaC').dxDateBox({
                label: "Fecha de cierre",
                tabIndex: -1,
                accessKey: 'MovimientosCaja_DatFechaC',
                type: 'datetime',
                value: Datos_MovimientosCaja_DatFechaC,
                readOnly: true,
                displayFormat: 'yyyy-MM-dd HH:mm:ss',
                inputAttr: { 'aria-label': 'Fecha de cierre' },
                onValueChanged: function (data) {
                    // Obtener valor campo
                    Datos_MovimientosCaja_DatFechaC = data.value;
                },
            });


            // Usuario de apertura
            $('#txtMovimientosCaja_StrIdUsuarioA').dxTextBox({
                label: "Usuario de apertura",
                tabIndex: -1,
                accessKey: 'MovimientosCaja_StrIdUsuarioA',
                value: Datos_MovimientosCaja_StrIdUsuarioA,
                readOnly: true,
                inputAttr: { 'aria-label': 'Usuario de apertura' },
                onValueChanged: function (data) {
                    // Obtener valor campo
                    Datos_MovimientosCaja_StrIdUsuarioA = data.value;
                },
            });

            // Usuario de cierre
            $('#txtMovimientosCaja_StrIdUsuarioC').dxTextBox({
                label: "Usuario de cierre",
                tabIndex: -1,
                accessKey: 'MovimientosCaja_StrIdUsuarioC',
                value: Datos_MovimientosCaja_StrIdUsuarioC,
                readOnly: true,
                inputAttr: { 'aria-label': 'Usuario de cierre' },
                onValueChanged: function (data) {
                    // Obtener valor campo
                    Datos_MovimientosCaja_StrIdUsuarioC = data.value;
                },
            });


            // Enfocar al siguiente campo
            envia_foco_al_siguiente_campo(index);
        }
    }

    // Usuario
    var listaLookupMovimientosDeCaja_Usuario = CargarListaLookup("/api/Usuarios/ConsultarNew?valida_permiso=false", "txtMovimientosCaja_Usuario", "Usuarios", "StrIdUsuario", "StrNombre", 402124);
    var listaLookupMovimientosDeCaja_Usuario = $("#txtMovimientosCaja_Usuario").dxLookup({
        label: "Usuario",
        disabled: true,
        readOnly: true,
        tabIndex: codpermiso_MovimientosCaja + '4',
        accessKey: 'MovimientosCaja_Usuario',
        value: Datos_MovimientosCaja_StrIdUsuario,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_MovimientosCaja_StrIdUsuario = e.value;
            var index = $("#txtMovimientosCaja_Usuario").dxLookup("instance").option().tabIndex;

            // Validar campo vacío
            if (Datos_MovimientosCaja_StrIdUsuario == '' || Datos_MovimientosCaja_StrIdUsuario == null) {
                // Enfocar Usuario
                envia_foco_al_siguiente_campo(index - 1);
            } else {
                // Enfocar siguiente campo			
                envia_foco_al_siguiente_campo(index);
                //ConsultarMovimientoCaja();
                Maestro_MovimientosCaja_Obtener(Datos_MovimientosCaja_StrIdCaja, Datos_MovimientosCaja_StrIdUsuario, fecha_inicio_filtro, fecha_fin_filtro);
            }
        },
    });

    /**
     * Estado caja
     */
    // Base
    $(".EstadoMovimientosCaja_Base").dxNumberBox({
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

    $(".EstadoMovimientosCaja_EfectivoCaja").dxNumberBox({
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

    // Ventas
    $(".EstadoMovimientosCaja_Ventas").dxNumberBox({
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
    $(".EstadoMovimientosCaja_Recaudos").dxNumberBox({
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

    // Notas Debito
    $(".EstadoMovimientosCaja_NotaDebito").dxNumberBox({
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

    // Ventas crédito
    $(".EstadoMovimientosCaja_VentasCredito").dxNumberBox({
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

    // Retiros
    $(".EstadoMovimientosCaja_Retiros").dxNumberBox({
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

    // Notas Credito
    $(".EstadoMovimientosCaja_NotaCredito").dxNumberBox({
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
    $(".EstadoMovimientosCaja_Saldo").dxNumberBox({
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

    // Botón Abrir Caja
    $("#BtnAbrirCajaMov").dxButton({
        disabled: true,
        icon: "fas fa-lock-open",
        text: "Abrir Caja",
        type: "success",
        visible: true,
        onClick: function (e) {
            var selectcaja = $("#txtMovimientosCaja_StrIdCaja").dxLookup("instance").option().value;
            imagen_de_carga = false;
            SrvCajas.ConsultarPorId(selectcaja).then(function (resp) {

                imagen_de_carga = true;

                saldo_caja = resp.Datos.EfectivoSaldo;

                popup_abrircaja.show();

                $(".EstadoMovimientosCaja_Base").dxNumberBox({ value: resp.Datos.EfectivoSaldo });
                $(".EstadoMovimientosCaja_Saldo").dxNumberBox({ value: resp.Datos.EfectivoSaldo });

                if (PerfilAdmin) {
                    $(".container_left").removeClass("col-12").addClass("col-6");
                    $(".container_right").removeClass("col-12").addClass("col-6");
                    $(".estado_caja_container").show();
                    popup_abrircaja.option('toolbarItems[0].visible', true);
                } else {
                    SrvOpcionesPorUsuario.ConsultarPorCodigo('2640212').then(function (resp) {

                        var modal_permisosUsuario = resp;

                        // Validar si se obtuvieron permisos del usuario
                        if (modal_permisosUsuario) {
                            // Validar si el usuario tiene permisos de Gestión sobre Movimientos de Caja
                            if (modal_permisosUsuario[0].Gestion == true) {
                                $(".container_left").removeClass("col-12").addClass("col-6");
                                $(".container_right").removeClass("col-12").addClass("col-6");
                                $(".estado_caja_container").show();
                                popup_abrircaja.option('toolbarItems[0].visible', true);
                            }
                        }
                    });
                }

                //Se cargan los campos del modal
                var modal_caja = $(".AbrirCaja_StrIdCaja").dxLookup({
                    label: "Caja",
                    disabled: true,
                    dropDownOptions: {
                        hideOnOutsideClick: true,
                        showTitle: true,
                    },
                    value: selectcaja,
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

                var modal_usuario = $(".AbrirCaja_StrIdUsuario").dxLookup({
                    label: "Usuario",
                    disabled: true,
                    dropDownOptions: {
                        hideOnOutsideClick: true,
                        showTitle: true,
                    },
                    value: datos_usuario[0].StrIdUsuario,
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

                $('.AbrirCaja_DocRef').dxTextBox({
                    label: "Docuemnto Ref",
                    tabIndex: 402125,
                    onValueChanged: function (data) {
                        Datos_MovimientosCaja_Detalle_DocRef = data.value;
                    },
                });

                $('.AbrirCaja_Observaciones').dxTextArea({
                    label: "Observaciones",
                    tabIndex: 402126,
                    height: 70,
                    onValueChanged: function (data) {
                        Datos_MovimientosCaja_Detalle_Observaciones = data.value;
                    },
                });

                $("#BtnConfirmarAbrirCajaMov").dxButton({
                    icon: "check",
                    text: "Abrir Caja",
                    type: "success",
                    visible: true,
                    onClick: function (e) {
                        $("#gridDetalleApertura").dxDataGrid("instance").saveEditData();
                    }
                });

                $("#BtnCancelarAbrirCajaMov").dxButton({
                    icon: "close",
                    text: "Cancelar",
                    type: "danger",
                    onClick: function (e) {
                        popup_abrircaja.hide();
                        limpiarmodalapertura();
                    },
                });

                ConsultarDetalleApertura(1, 0);
            });
        }
    });

    // Botón Retiro parcial
    $("#BtnRetiroParcialMov").dxButton({
        disabled: true,
        icon: "print",
        text: "Retiro parcial",
        type: "default",
        visible: true,
        onClick: function (e) {
            var selectcaja = $("#txtMovimientosCaja_StrIdCaja").dxLookup("instance").option().value;
            imagen_de_carga = false;
            SrvCajas.ConsultarPorId(selectcaja).then(function (resp) {

                imagen_de_carga = true;

                saldo_caja = resp.Datos.Efectivo;
                retiro_caja = resp.Datos.RetirosEfectivo;
                var valor_tope = resp.Datos.IntTopeRetiro;

                if (saldo_caja == 0) {
                    LoadSwalBasic('warning', 'Notificación', 'No hay saldos para realizar retiros', 'btn btn-warning', 'Aceptar');
                } else {
                    popup_retirocaja.show();

                    $(".EstadoMovimientosCaja_Base").dxNumberBox({ value: resp.Datos.IntBase });
                    $(".EstadoMovimientosCaja_EfectivoCaja").dxNumberBox({ value: resp.Datos.EfectivoSaldo });
                    $(".EstadoMovimientosCaja_Ventas").dxNumberBox({ value: resp.Datos.IntVentas });
                    $(".EstadoMovimientosCaja_Recaudos").dxNumberBox({ value: resp.Datos.IntRecaudos });
                    $(".EstadoMovimientosCaja_Retiros").dxNumberBox({ value: resp.Datos.RetirosEfectivo });
                    $(".EstadoMovimientosCaja_Saldo").dxNumberBox({ value: resp.Datos.Efectivo });

                    if (PerfilAdmin) {
                        $(".container_left").removeClass("col-12").addClass("col-6");
                        $(".container_right").removeClass("col-12").addClass("col-6");
                        $(".estado_caja_container").show();
                        popup_retirocaja.option('toolbarItems[0].visible', true);
                    } else {
                        SrvOpcionesPorUsuario.ConsultarPorCodigo('2640212').then(function (resp) {

                            var modal_permisosUsuario = resp;

                            // Validar si se obtuvieron permisos del usuario
                            if (modal_permisosUsuario) {
                                // Validar si el usuario tiene permisos de Gestión sobre Movimientos de Caja
                                if (modal_permisosUsuario[0].Gestion == true) {
                                    $(".container_left").removeClass("col-12").addClass("col-6");
                                    $(".container_right").removeClass("col-12").addClass("col-6");
                                    $(".estado_caja_container").show();
                                    popup_retirocaja.option('toolbarItems[0].visible', true);
                                }
                            }
                        });
                    }

                    //Se cargan los campos del modal
                    var modal_caja = $(".AbrirCaja_StrIdCaja").dxLookup({
                        label: "Caja",
                        disabled: true,
                        dropDownOptions: {
                            hideOnOutsideClick: true,
                            showTitle: true,
                        },
                        value: selectcaja,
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

                    var modal_usuario = $(".AbrirCaja_StrIdUsuario").dxLookup({
                        label: "Usuario",
                        disabled: true,
                        dropDownOptions: {
                            hideOnOutsideClick: true,
                            showTitle: true,
                        },
                        value: datos_usuario[0].StrIdUsuario,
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

                    $('.AbrirCaja_DocRef').dxTextBox({
                        label: "Documento Ref",
                        tabIndex: 402125,
                        onValueChanged: function (data) {
                            Datos_MovimientosCaja_Detalle_DocRef = data.value;
                        },
                    });

                    $('.AbrirCaja_Observaciones').dxTextArea({
                        label: "Observaciones",
                        tabIndex: 402126,
                        height: 70,
                        onValueChanged: function (data) {
                            Datos_MovimientosCaja_Detalle_Observaciones = data.value;
                        },
                    });

                    $("#BtnConfirmarRetiroCajaMov").dxButton({
                        icon: "check",
                        text: "Retiro Parcial",
                        type: "success",
                        visible: true,
                        onClick: function (e) {
                            var convertir = FormatoHgi.monto(valor_tope, ptro_gen_valor_decimales);
                            var retiro = $(".EstadoMovimientosCaja_Retiros").dxNumberBox("instance").option().value;
                            if (valor_tope != 0 && retiro > valor_tope) {
                                LoadSwalBasic('error', 'Notificación', 'El valor que desea retirar supera el tope establecido para esta caja. <br /> <br /> Tope de retiro: ' + convertir + ' $', 'btn btn-danger', 'Aceptar');
                            } else {
                                $("#gridDetalleRetiroParcial").dxDataGrid("instance").saveEditData();
                            }
                        }
                    });

                    $("#BtnCancelarRetiroCajaMov").dxButton({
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
        },
    });

    //Botón Cerrar Caja
    $("#BtnCerrarCajaMov").dxButton({
        disabled: true,
        icon: "fas fa-lock",
        text: "Cerrar caja",
        type: "danger",
        onClick: function (e) {
            var selectcaja = $("#txtMovimientosCaja_StrIdCaja").dxLookup("instance").option().value
            imagen_de_carga = false;
            SrvCajas.ConsultarPorId(selectcaja).then(function (resp) {
                imagen_de_carga = true;

                saldo_caja = resp.Datos.Efectivo;
                retiro_caja = resp.Datos.RetirosEfectivo;
                var caja_permiteCierreSaldo = resp.Datos.IntPermiteCierreSaldo

                popup_cerrarcaja.show();

                $(".EstadoMovimientosCaja_Base").dxNumberBox({ value: resp.Datos.IntBase });
                $(".EstadoMovimientosCaja_EfectivoCaja").dxNumberBox({ value: resp.Datos.EfectivoSaldo });
                $(".EstadoMovimientosCaja_Ventas").dxNumberBox({ value: resp.Datos.IntVentas });
                $(".EstadoMovimientosCaja_Recaudos").dxNumberBox({ value: resp.Datos.IntRecaudos });
                $(".EstadoMovimientosCaja_Retiros").dxNumberBox({ value: resp.Datos.RetirosEfectivo });
                $(".EstadoMovimientosCaja_Saldo").dxNumberBox({ value: resp.Datos.Efectivo });

                if (PerfilAdmin) {
                    $(".container_left").removeClass("col-12").addClass("col-6");
                    $(".container_right").removeClass("col-12").addClass("col-6");
                    $(".estado_caja_container").show();
                    popup_cerrarcaja.option('toolbarItems[0].visible', true);
                } else {
                    SrvOpcionesPorUsuario.ConsultarPorCodigo('2640212').then(function (resp) {

                        var modal_permisosUsuario = resp;

                        // Validar si se obtuvieron permisos del usuario
                        if (modal_permisosUsuario) {
                            // Validar si el usuario tiene permisos de Gestión sobre Movimientos de Caja
                            if (modal_permisosUsuario[0].Gestion == true) {
                                // Ajustar posición contenedores
                                $(".container_left").removeClass("col-12").addClass("col-6");
                                $(".container_right").removeClass("col-12").addClass("col-6");
                                // Mostrar Estado caja
                                $(".estado_caja_container").show();
                                popup_cerrarcaja.option('toolbarItems[0].visible', true);

                            }
                        }
                    });
                }

                //Se cargan los campos del modal
                var modal_caja = $(".AbrirCaja_StrIdCaja").dxLookup({
                    label: "Caja",
                    disabled: true,
                    dropDownOptions: {
                        hideOnOutsideClick: true,
                        showTitle: true,
                    },
                    value: selectcaja,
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

                var modal_usuario = $(".AbrirCaja_StrIdUsuario").dxLookup({
                    label: "Usuario",
                    disabled: true,
                    dropDownOptions: {
                        hideOnOutsideClick: true,
                        showTitle: true,
                    },
                    value: datos_usuario[0].StrIdUsuario,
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

                $('.AbrirCaja_DocRef').dxTextBox({
                    label: "Documento Ref",
                    tabIndex: 402125,
                    onValueChanged: function (data) {
                        Datos_MovimientosCaja_Detalle_DocRef = data.value;
                    },
                });

                $('.AbrirCaja_Observaciones').dxTextArea({
                    label: "Observaciones",
                    tabIndex: 402126,
                    height: 70,
                    onValueChanged: function (data) {
                        Datos_MovimientosCaja_Detalle_Observaciones = data.value;
                    },
                });

                $("#BtnConfirmarCerrarCajaMov").dxButton({
                    icon: "check",
                    text: "Cerrar Caja",
                    type: "success",
                    visible: true,
                    onClick: function (e) {
                        SrvDocumentos.ObtenerDocPendientes(Datos_MovimientosCaja_StrIdCaja).then(function (res) {
                            if (res.Datos.length === 0) {
                                if (caja_permiteCierreSaldo) {
                                    $("#gridDetalleCierre").dxDataGrid("instance").saveEditData();
                                    var saldo = $(".EstadoMovimientosCaja_Saldo").dxNumberBox("instance").option().value;
                                    $(".EstadoMovimientosCaja_Base").dxNumberBox({ value: saldo });
                                    $(".EstadoMovimientosCaja_Saldo").dxNumberBox({ value: saldo });
                                } else {
                                    var saldo = $(".EstadoMovimientosCaja_Saldo").dxNumberBox("instance").option().value;
                                    if (saldo === 0) {
                                        $("#gridDetalleCierre").dxDataGrid("instance").saveEditData();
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

                $("#BtnCancelarCerrarCajaMov").dxButton({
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

    $("#BtnActualizarCajaMov").dxButton({
        disabled: true,
        icon: "refresh",
        text: "Actualizar",
        type: "normal",
        visible: false,
        onClick: function (e) {
            ConsultarMovimientoCaja();
        }
    });

    // Consultar el estado de la caja por ID
    function Maestro_MovimientosCaja_ObtenerEstadoCaja(idCaja, isBoton) {
        //Esto es para que no muestre el gif animado
        imagen_de_carga = false;
        SrvCajas.ConsultarPorId(idCaja).then(function (resp) {
            Maestro_MovimientosCaja_ActualizarEstadoCaja(resp, isBoton);
            imagen_de_carga = true;
        });
    }

    // Actualizar estado caja
    function Maestro_MovimientosCaja_ActualizarEstadoCaja(caja, isBoton) {

        try {
            document.querySelectorAll(".border_tab_color").forEach(el => {
                el.style.setProperty("border-top-color", "#4DB6AC", "important");
            });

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

        function getEstadoCajaItemsByEdicion(edicion) {
            const e = Number(edicion || 0);
            return e > 1 ? EstadoCaja_items_all : EstadoCaja_items_all.filter(i => i.key === "ventas");
        }

        // 1) Inicializa con la edición actual
        let EstadoCaja_items_tabs = getEstadoCajaItemsByEdicion($rootScope.Edicion);

        const EstadoCaja_MultiV = $(".EstadoCaja_MultiV").dxMultiView({
            deferRendering: false,
            animationEnabled: false,
            selectedIndex: 0,
            items: EstadoCaja_items_tabs.map(t => ({ key: t.key })),
            itemTemplate: function (itemData, itemIndex, itemElement) {
                const key = EstadoCaja_items_tabs[itemIndex].key;
                const $host = $(`
                      <div style="margin-bottom: 15px;">
                        <div id="Grid${key}_GrupoMovCaja" style="height: 150px;"></div>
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

        const EstadoCaja_Tabs = $(".EstadoCaja_Tabs").dxTabs({
            dataSource: EstadoCaja_items_tabs,
            selectedIndex: 0,
            onSelectionChanged(e) {
                EstadoCaja_MultiV.option("selectedIndex", e.component.option("selectedIndex"));
                const key = EstadoCaja_items_tabs[e.component.option("selectedIndex")].key;
            }
        }).dxTabs("instance");

        const EstadoCaja_MultiVBtn = $(".EstadoCaja_MultiVBtn").dxMultiView({
            deferRendering: false,
            animationEnabled: false,
            selectedIndex: 0,
            items: EstadoCaja_items_tabs.map(t => ({ key: t.key })),
            itemTemplate: function (itemData, itemIndex, itemElement) {
                const key = EstadoCaja_items_tabs[itemIndex].key;
                const $host = $(`
                      <div style="margin-bottom: 15px;">
                        <div id="Grid${key}_GrupoMovCajaBtn" style="height: 150px;"></div>
                      </div>
                    `);

                itemElement.append($host);
            },
            onSelectionChanged(e) {
                try {
                    var index_view = e.component.option('selectedIndex')
                    EstadoCaja_TabsBtn.option("selectedIndex", index_view);
                } catch (e) {

                }
            },
        }).dxMultiView("instance");

        const EstadoCaja_TabsBtn = $(".EstadoCaja_TabsBtn").dxTabs({
            dataSource: EstadoCaja_items_tabs,
            selectedIndex: 0,
            onSelectionChanged(e) {
                EstadoCaja_MultiVBtn.option("selectedIndex", e.component.option("selectedIndex"));
                const key = EstadoCaja_items_tabs[e.component.option("selectedIndex")].key;
            }
        }).dxTabs("instance");

        try {
            EstadoCaja_Tabs.option("selectedIndex", 0);
            EstadoCaja_MultiV.option("selectedIndex", 0);

            EstadoCaja_TabsBtn.option("selectedIndex", 0);
            EstadoCaja_MultiVBtn.option("selectedIndex", 0);
        } catch (e) {

        }

        //Grid Ventas
        $('#Gridventas_GrupoMovCaja').dxDataGrid({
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
        $('#Griddevs_GrupoMovCaja').dxDataGrid({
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
        $('#Gridrec_GrupoMovCaja').dxDataGrid({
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
        $('#Gridegre_GrupoMovCaja').dxDataGrid({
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

        //Grid VentasBtn
        $('#Gridventas_GrupoMovCajaBtn').dxDataGrid({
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

        //Grid DevolucionesBtn
        $('#Griddevs_GrupoMovCajaBtn').dxDataGrid({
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

        //Grid RecaudosBtn
        $('#Gridrec_GrupoMovCajaBtn').dxDataGrid({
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

        // Grid EgresosBtn
        $('#Gridegre_GrupoMovCajaBtn').dxDataGrid({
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

            document.querySelectorAll(".border_tab_color").forEach(el => {
                el.style.setProperty("border-top-color", color, "important");
            });

            document.documentElement
                .style.setProperty("--tab-selected-bg", color);

            try {
                EstadoCaja_Tabs.option("selectedIndex", 0);
                EstadoCaja_MultiV.option("selectedIndex", 0);

                EstadoCaja_TabsBtn.option("selectedIndex", 0);
                EstadoCaja_MultiVBtn.option("selectedIndex", 0);
            } catch (e) { }

            ConsultarMovimientosPorGrupo(medio, isBoton);
        });

        //Nuevo estado de caja
        $(".EstadoMovimientosCaja_Base").dxNumberBox({ value: estadoCaja.IntBase });
        $(".EstadoMovimientosCaja_EfectivoCaja").dxNumberBox({ value: estadoCaja.EfectivoSaldo });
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

        if (isBoton) {
            var gridventa = $('#Gridventas_GrupoMovCajaBtn').dxDataGrid("instance")
            gridventa.option("dataSource", estadoCaja.ListaVentas);
            gridventa.refresh();

            if ($rootScope.Edicion > 1) {
                var griddevol = $('#Griddevs_GrupoMovCajaBtn').dxDataGrid("instance")
                griddevol.option("dataSource", estadoCaja.ListaDevoluciones);
                griddevol.refresh();

                var gridrec = $('#Gridrec_GrupoMovCajaBtn').dxDataGrid("instance")
                gridrec.option("dataSource", estadoCaja.ListaRecaudos);
                gridrec.refresh();

                var gridegre = $('#Gridegre_GrupoMovCajaBtn').dxDataGrid("instance")
                gridegre.option("dataSource", estadoCaja.ListaEgresos);
                gridegre.refresh();
            }
        } else {
            var gridventa = $('#Gridventas_GrupoMovCaja').dxDataGrid("instance")
            gridventa.option("dataSource", estadoCaja.ListaVentas);
            gridventa.refresh();

            if ($rootScope.Edicion > 1) {
                var griddevol = $('#Griddevs_GrupoMovCaja').dxDataGrid("instance")
                griddevol.option("dataSource", estadoCaja.ListaDevoluciones);
                griddevol.refresh();

                var gridrec = $('#Gridrec_GrupoMovCaja').dxDataGrid("instance")
                gridrec.option("dataSource", estadoCaja.ListaRecaudos);
                gridrec.refresh();

                var gridegre = $('#Gridegre_GrupoMovCaja').dxDataGrid("instance")
                gridegre.option("dataSource", estadoCaja.ListaEgresos);
                gridegre.refresh();
            }
        }
    }

    function ConsultarMovimientosPorGrupo(medio, isBoton) {
        SrvCajas.MovimientosporGrupo(Datos_MovimientosCaja_StrIdCaja, medio).then(function (resp) {

            var estadoCaja = resp.Datos;

            if (isBoton) {
                var gridventa = $('#Gridventas_GrupoMovCajaBtn').dxDataGrid("instance")
                gridventa.option("dataSource", estadoCaja.ListaVentas);
                gridventa.refresh();

                if ($rootScope.Edicion > 1) {
                    var griddevol = $('#Griddevs_GrupoMovCajaBtn').dxDataGrid("instance")
                    griddevol.option("dataSource", estadoCaja.ListaDevoluciones);
                    griddevol.refresh();

                    var gridrec = $('#Gridrec_GrupoMovCajaBtn').dxDataGrid("instance")
                    gridrec.option("dataSource", estadoCaja.ListaRecaudos);
                    gridrec.refresh();

                    var gridegre = $('#Gridegre_GrupoMovCajaBtn').dxDataGrid("instance")
                    gridegre.option("dataSource", estadoCaja.ListaEgresos);
                    gridegre.refresh();
                }
            } else {
                var gridventa = $('#Gridventas_GrupoMovCaja').dxDataGrid("instance")
                gridventa.option("dataSource", estadoCaja.ListaVentas);
                gridventa.refresh();

                if ($rootScope.Edicion > 1) {
                    var griddevol = $('#Griddevs_GrupoMovCaja').dxDataGrid("instance")
                    griddevol.option("dataSource", estadoCaja.ListaDevoluciones);
                    griddevol.refresh();

                    var gridrec = $('#Gridrec_GrupoMovCaja').dxDataGrid("instance")
                    gridrec.option("dataSource", estadoCaja.ListaRecaudos);
                    gridrec.refresh();

                    var gridegre = $('#Gridegre_GrupoMovCaja').dxDataGrid("instance")
                    gridegre.option("dataSource", estadoCaja.ListaEgresos);
                    gridegre.refresh();
                }
            }
        });
    }

    // Consultar los movimientos de la caja
    function Maestro_MovimientosCaja_Obtener(caja, usuario, fechaInicio, fechaFin) {

        $("#gridMovimientosCaja").dxDataGrid({});
        MovimientosCaja_Storage = [];
        AlmacenMovimientosCaja = new DevExpress.data.ArrayStore({
            key: "IntIdRegistroCaja",
            data: MovimientosCaja_Storage,
            onPush: function (changes) {
                $("#gridMovimientosCaja").dxDataGrid("instance").refresh();
            },
        });
        //Esto es para que no muestre el gif animado
        imagen_de_carga = false;
        SrvMovimientosCaja.ObtenerFiltrado(caja, usuario, fechaInicio, fechaFin).then(function (response) {
            $rootScope.consultarMovimientosCaja(response);
            imagen_de_carga = true;
        });
    }

    //Consultar MovimientosCaja
    $rootScope.consultarMovimientosCaja = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        MovimientosCaja = data;
        $rootScope.cargarMovimientosCaja(MovimientosCaja);
        $("#gridMovimientosCaja").dxDataGrid({
            visible: true,
            disabled: false,
            readOnly: false,
            dataSource: {
                store: AlmacenMovimientosCaja,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IntIdRegistroCaja"],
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
            columnChooser: {
                enabled: true,
                mode: "select",
                title: "Selector de columnas"
            },
            toolbar: {
                items: [
                    {
                        location: 'before',
                        widget: 'dxDateBox',
                        options: {
                            label: "Desde",
                            value: fecha_inicio_filtro,
                            width: '100%',
                            displayFormat: "yyyy-MM-dd",
                            onValueChanged(data) {
                                fecha_inicio_filtro = data.value;
                                fecha_inicio_filtro = new Date(fecha_inicio_filtro).toDateString()
                                //ConsultarMovimientoCaja();
                                Maestro_MovimientosCaja_Obtener(Datos_MovimientosCaja_StrIdCaja, Datos_MovimientosCaja_StrIdUsuario, fecha_inicio_filtro, fecha_fin_filtro);
                            },
                        },
                    },
                    {
                        location: 'before',
                        widget: 'dxDateBox',
                        options: {
                            label: "Hasta",
                            value: fecha_fin_filtro,
                            width: '100%',
                            displayFormat: "yyyy-MM-dd",
                            onValueChanged(data) {
                                fecha_fin_filtro = data.value;
                                fecha_fin_filtro = new Date(fecha_fin_filtro).toDateString()
                                //ConsultarMovimientoCaja();
                                Maestro_MovimientosCaja_Obtener(Datos_MovimientosCaja_StrIdCaja, Datos_MovimientosCaja_StrIdUsuario, fecha_inicio_filtro, fecha_fin_filtro);

                            },
                        },
                    },
                    'columnChooserButton',
                ]
            },
            columns: [
                {
                    caption: 'Caja',
                    dataField: 'StrIdCaja',
                    width: 70,
                    alignment: 'center',
                },
                {
                    caption: 'Fecha de apertura',
                    dataField: 'DatFechaA',
                    dataType: "date",
                    format: "yyyy-MM-dd",
                },
                {
                    caption: 'Usuario de apertura',
                    dataField: 'StrIdUsuarioA'
                },
                {
                    caption: 'Fecha de cierre',
                    dataField: 'DatFechaC',
                    dataType: "date",
                    format: "yyyy-MM-dd",
                },
                {
                    caption: 'Usuario de cierre',
                    dataField: 'StrIdUsuarioC'
                },
                {
                    caption: 'Base',
                    dataField: 'IntBase',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d
                    },
                },
                {
                    caption: 'Ventas',
                    dataField: 'IntVentas',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d
                    },
                },
                //{
                //    caption: 'Recaudos',
                //    dataField: 'IntRecaudos',
                //    format: {
                //        type: "fixedPoint",
                //        precision: ptro_gen_valor_decimales_d
                //    },
                //},
                {
                    caption: 'Retiros',
                    dataField: 'IntRetiros',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d
                    },
                },
                {
                    caption: 'Saldo',
                    dataField: 'IntSaldo',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d
                    },
                },
                {
                    caption: 'Estado',
                    dataField: 'IntEstado',
                    dataType: "text",
                    width: 90,
                    alignment: 'center',
                    customizeText: function (cellInfo) {
                        // Obtener estado caja
                        const estado_caja = cellInfo.value;

                        if (estado_caja) {
                            cellInfo.value = "Abierta";
                        } else {
                            cellInfo.value = "Cerrada";
                        }

                        return cellInfo.value;
                    }
                },
            ]
        });
    }

    // Función para limpiar el formulario de MovimientosCaja
    limpiarMovimientosCaja = function () {

        // ** Campos

        // Fecha de apertura
        $('#txtMovimientosCaja_DatFechaA').dxDateBox({ value: '' });

        // Fecha de cierre
        $('#txtMovimientosCaja_DatFechaC').dxDateBox({ value: '' });

        // Usuario de apertura        
        $('#txtMovimientosCaja_StrIdUsuarioA').dxTextBox({ value: '' });

        // Usuario de cierre
        $('#txtMovimientosCaja_StrIdUsuarioC').dxTextBox({ value: '' });

        //Grid
        $("#gridMovimientosCaja").dxDataGrid({
            visible: false,
            disabled: true,
            readOnly: true,
            dataSource: null,
        });

        //Estado caja
        Maestro_MovimientosCaja_ActualizarEstadoCaja('');
    }

    //Carga los Datos al array
    $rootScope.cargarMovimientosCaja = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                MovimientosCaja_Storage = d;
                AlmacenMovimientosCaja.push([{ type: "insert", data: MovimientosCaja_Storage }]);
            });
        }
        //$("#gridMovimientosCaja").dxDataGrid("instance").refresh();
    }

    //** MODAL ESTADO CAJA **//
    $('#popup_estadocaja').dxScrollView({
        width: '100%',
        height: '100%',
        showScrollbar: 'onScroll',
        direction: 'vertical',
    });

    const popup_estadocaja = $('#popup_estadocaja').dxPopup({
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
                    var desc_caja = $("#txtMovimientosCaja_StrIdCaja").dxLookup("option", "text");

                    return $(`<div class="row">
                                <div class="col-4">
                                    <span class="EstadoMovimientosCaja_Caja_puntoVenta"><b>Caja:</b> ${Datos_MovimientosCaja_StrIdCaja}  - ${desc_caja}</span>
                                </div>

                                <div class="col-4 text-center">
                                    <span class="EstadoMovimientosCaja_Usuario_puntoVenta"><b>Usuario:</b> ${Datos_MovimientosCaja_StrIdUsuario}</span>
                                </div>

                                <div class="col-4 d-flex justify-content-end">
                                    <span class="EstadoMovimientosCaja_Fecha_puntoVenta"><b>Fecha:</b> ${year}-${month}-${day}</span>
                                </div>
                            </div>`);
                }
            }
        ],
    }).dxPopup('instance');
    //** FINALIZA MODAL ESTADO CAJA **//

    //** MODAL ABRIR CAJA **//
    $('#popup_abrircaja').dxScrollView({
        width: '100%',
        height: '100%',
        showScrollbar: 'onScroll',
        direction: 'vertical',
    });

    const popup_abrircaja = $('#popup_abrircaja').dxPopup({
        width: 700,
        height: 330,
        container: '.content-wrapper',
        showTitle: true,
        title: 'Abrir Caja',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: false,
        toolbarItems: [
            {
                widget: "dxButton",
                toolbar: "top",
                location: "after",
                visible: false,
                options: {
                    icon: "fas fa-file-invoice-dollar",
                    elementAttr: { class: "btniconpagos" },
                    hint: "Estado Caja",
                    onClick: function () {
                        popup_estadocaja.show();
                        // Mostrar Estado caja
                        $(".estado_caja_container").show();
                        Maestro_MovimientosCaja_ObtenerEstadoCaja(Datos_MovimientosCaja_StrIdCaja, true);
                    }
                }
            }
        ]
    }).dxPopup('instance');
    //** FINALIZA MODAL ABRIR CAJA **//

    //** MODAL CERRAR CAJA **//
    $('#popup_cerrarcaja').dxScrollView({
        width: '100%',
        height: '100%',
        showScrollbar: 'onScroll',
        direction: 'vertical',
    });

    const popup_cerrarcaja = $('#popup_cerrarcaja').dxPopup({
        width: 700,
        height: 330,
        container: '.content-wrapper',
        showTitle: true,
        title: 'Cerrar Caja',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: false,
        toolbarItems: [
            {
                widget: "dxButton",
                toolbar: "top",
                location: "after",
                visible: false,
                options: {
                    icon: "fas fa-file-invoice-dollar",
                    elementAttr: { class: "btniconpagos" },
                    hint: "Estado Caja",
                    onClick: function () {
                        popup_estadocaja.show();
                        // Mostrar Estado caja
                        $(".estado_caja_container").show();
                        Maestro_MovimientosCaja_ObtenerEstadoCaja(Datos_MovimientosCaja_StrIdCaja, true);
                    }
                }
            }
        ]
    }).dxPopup('instance');
    //** FINALIZA MODAL CERRAR CAJA **//

    //** MODAL RETIRO PARCIAL CAJA **//
    $('#popup_retirocaja').dxScrollView({
        width: '100%',
        height: '100%',
        showScrollbar: 'onScroll',
        direction: 'vertical',
    });

    const popup_retirocaja = $('#popup_retirocaja').dxPopup({
        width: 700,
        height: 330,
        container: '.content-wrapper',
        showTitle: true,
        title: 'Retiro Parcial',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: false,
        toolbarItems: [
            {
                widget: "dxButton",
                toolbar: "top",
                location: "after",
                visible: false,
                options: {
                    icon: "fas fa-file-invoice-dollar",
                    elementAttr: { class: "btniconpagos" },
                    hint: "Estado Caja",
                    onClick: function () {
                        popup_estadocaja.show();
                        // Mostrar Estado caja
                        $(".estado_caja_container").show();
                        Maestro_MovimientosCaja_ObtenerEstadoCaja(Datos_MovimientosCaja_StrIdCaja, true);
                    }
                }
            }
        ]
    }).dxPopup('instance');
    //** FINALIZA MODAL RETIRO PARCIAL CAJA **//

    //** GRID DETALLE APERTURA **//
    var actualizarValoresAbrir = function () {
        var total = saldo_caja;
        var grid = $("#gridDetalleApertura").dxDataGrid("instance");
        var rows = grid.getVisibleRows();
        rows.forEach(function (valor, indice, array) {
            total += (valor.data.IntCant * valor.data.IntValorUni);
        });

        $(".EstadoMovimientosCaja_Base").dxNumberBox({
            readOnly: true,
            value: total,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
            inputAttr: {
                style: "padding: 0; text-align:right; font-size: 16px;",
            },
        });

        $(".EstadoMovimientosCaja_Saldo").dxNumberBox({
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

    function ConsultarDetalleApertura(estado_caja, tipo_mov) {

        var bool_estado_caja;

        if (estado_caja == 1) {
            bool_estado_caja = true;
        } else {
            bool_estado_caja = false;
        }

        $(".AbrirCaja_DocRef").dxTextBox({ value: '' });
        $(".AbrirCaja_Observaciones").dxTextArea({ value: '' });
        AlmacenDetalleApertura.clear();

        $("#gridDetalleApertura").dxDataGrid({
            dataSource: {
                key: "IdSeguridad",
                store: AlmacenDetalleApertura,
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
                    //    options: {
                    //        icon: "add", elementAttr: { title: "Nuevo" },
                    //        onClick: function () {
                    //            $("#gridDetalleApertura").dxDataGrid("instance").addRow();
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
            key: "IdSeguridad",
            filterRow: {
                visible: true,
                //applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            onCellClick: function (e) {
                actualizarValoresAbrir();
            },
            onFocusedCellChanged: function (e) {
                actualizarValoresAbrir();
            },
            onFocusedCellChanging: function (e) {
                var rowIndex = e.newRowIndex;
                var grid = $("#gridDetalleApertura").dxDataGrid("instance");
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

                        actualizarValoresAbrir();

                        if (tieneFormaPago && tieneCantidad && tieneValorUni) {
                            $("#gridDetalleApertura").dxDataGrid("instance").addRow();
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

                lista_rows.forEach(function (e) {
                    if (e.data.IntFormaPago != null || e.data.IntDenominacion != null || e.data.IntCant != 0 || e.data.IntValorUni != 0) {
                        lista_registro.push(e.data);
                    }
                })

                var ObjMovimientoCaja = ({
                    StrIdCaja: Datos_MovimientosCaja_StrIdCaja,
                    DatFechaA: new Date().toDateString(),
                    StrIdUsuarioA: datos_usuario[0].StrIdUsuario,
                    DatFechaC: null,
                    StrIdUsuarioC: null,
                    IntBase: $(".EstadoMovimientosCaja_Base").dxNumberBox("instance").option().value,
                    IntVentas: 0,
                    IntRecaudos: 0,
                    IntRetiros: 0,
                    IntSaldo: $(".EstadoMovimientosCaja_Saldo").dxNumberBox("instance").option().value,
                    IntEstado: estado_caja
                });

                SrvMovimientosCaja.Guardar(ObjMovimientoCaja).then(function (data) {

                    var ObjEstadoCaja = ({
                        IntEstado: bool_estado_caja,
                        StrIdCaja: Datos_MovimientosCaja_StrIdCaja,
                        DatFechaA: new Date().toDateString(),
                        StrIdUsuarioA: datos_usuario[0].StrIdUsuario,
                        DatFechaC: null,
                        StrIdUsuarioC: null,
                        IntBase: $(".EstadoMovimientosCaja_Base").dxNumberBox("instance").option().value,
                        IntVentas: 0,
                        IntRecaudos: 0,
                        IntRetiros: 0,
                        IntSaldo: $(".EstadoMovimientosCaja_Saldo").dxNumberBox("instance").option().value,
                        Intturno: data.Datos.IntIdRegistroCaja,
                    });

                    var ObjDetalleMovCaja = ({
                        IntIdRegCaja: data.Datos.IntIdRegistroCaja,
                        StrIdUsuario: datos_usuario[0].StrIdUsuario,
                        DatFecha: new Date().toDateString(),
                        IntDocumento: Datos_MovimientosCaja_Detalle_DocRef,
                        IntTipo: tipo_mov,
                        IntValor: $(".EstadoMovimientosCaja_Saldo").dxNumberBox("instance").option().value,
                        StrObs: Datos_MovimientosCaja_Detalle_Observaciones,
                        IntTurno: 0,
                    });

                    SrvCajas.EditarEstado(false, ObjEstadoCaja).then(function (data) {
                        $("#BtnAbrirCajaMov").dxButton({ disabled: true });
                        $("#BtnRetiroParcialMov").dxButton({ disabled: false });
                        $("#BtnCerrarCajaMov").dxButton({ disabled: false });
                        $("#BtnActualizarCajaMov").dxButton({ disabled: false });

                        SrvDetalleMovCaja.Guardar(ObjDetalleMovCaja).then(function (data) {

                            var i = 0;

                            var todoVacio = lista_rows.every(function (row) {
                                return row.data.IntCant == 0 && row.data.IntValorUni == 0 && row.data.IntFormaPago == null && row.data.IntDenominacion == null;
                            });

                            if (todoVacio) {
                                //Cierro la vista modal
                                popup_abrircaja.hide();
                                limpiarmodalapertura();

                                LoadSwalConfirm2('success', 'Notificación', 'Caja abierta exitosamente', 'btn btn-success', 'Aceptar', alertaNoDetalle);
                                function alertaNoDetalle() {
                                    LoadSwalBasic('warning', 'Notificación', 'El documento no tiene datos.', 'btn btn-warning', 'Aceptar');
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
                                                popup_abrircaja.hide();
                                                limpiarmodalapertura();

                                                LoadSwalConfirm3('success', 'Notificación', 'Caja abierta exitosamente', 'btn btn-success', 'Aceptar', imprimirMovimiento, "2640212", data.Datos.IdDetReg);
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
                        dataSource: listaFormasPago_Efectivo,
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
                                        var grid = $("#gridDetalleApertura").dxDataGrid("instance");
                                        var rowIndex = options.rowIndex;
                                        var rowKey = options.key;
                                        if (rowIndex !== undefined && rowKey !== undefined) {
                                            try {
                                                grid.deleteRow(rowIndex);
                                                actualizarValoresAbrir();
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
            $("#gridDetalleApertura").dxDataGrid("instance").addRow();
        }, 700);
    }
    //** FINALIZA GRID DETALLE APERTURA **//



    //** GRID DETALLE CIERRE **//
    var actualizarValoresCerrar = function () {
        var total = saldo_caja;
        var retiro = retiro_caja;
        var grid = $("#gridDetalleCierre").dxDataGrid("instance");
        var rows = grid.getVisibleRows();
        var valores_validos = retiro_caja;
        var total_valido = saldo_caja;

        rows.forEach(function (valor, indice, array) {
            total -= (valor.data.IntCant * valor.data.IntValorUni);
            retiro += (valor.data.IntCant * valor.data.IntValorUni);
        });
        if (total < 0) {
            rows.forEach(function (valor, indice, array) {
                if (valor.data.IntCant * valor.data.IntValorUni <= $(".EstadoMovimientosCaja_Base").dxNumberBox("instance").option().value && valor.data.IntCant * valor.data.IntValorUni <= total_valido) {
                    //if (total_valido > 0) {
                    total_valido -= (valor.data.IntCant * valor.data.IntValorUni);
                    valores_validos += (valor.data.IntCant * valor.data.IntValorUni);
                    //}
                }
            });

            $(".EstadoMovimientosCaja_Retiros").dxNumberBox({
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

            $(".EstadoMovimientosCaja_Saldo").dxNumberBox({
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
            $(".EstadoMovimientosCaja_Retiros").dxNumberBox({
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

            $(".EstadoMovimientosCaja_Saldo").dxNumberBox({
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

        $(".AbrirCaja_DocRef").dxTextBox({ value: '' });
        $(".AbrirCaja_Observaciones").dxTextArea({ value: '' });
        AlmacenDetalleCierre.clear();

        $("#gridDetalleCierre").dxDataGrid({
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
                    //            $("#gridDetalleCierre").dxDataGrid("instance").addRow();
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
                var grid = $("#gridDetalleCierre").dxDataGrid("instance");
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
                            $(".EstadoMovimientosCaja_Retiros").dxNumberBox({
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

                            $(".EstadoMovimientosCaja_Saldo").dxNumberBox({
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
                                $("#gridDetalleCierre").dxDataGrid("instance").addRow();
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
                    StrIdCaja: Datos_MovimientosCaja_StrIdCaja,
                    DatFechaC: new Date().toDateString(),
                    StrIdUsuarioC: datos_usuario[0].StrIdUsuario,
                    IntBase: $(".EstadoMovimientosCaja_Base").dxNumberBox("instance").option().value,
                    IntVentas: $(".EstadoMovimientosCaja_Ventas").dxNumberBox("instance").option().value,
                    IntRecaudos: $(".EstadoMovimientosCaja_Recaudos").dxNumberBox("instance").option().value,
                    IntRetiros: $(".EstadoMovimientosCaja_Retiros").dxNumberBox("instance").option().value,
                    IntSaldo: $(".EstadoMovimientosCaja_Saldo").dxNumberBox("instance").option().value,
                    IntEstado: estado_caja
                });

                var ObjEstadoCaja = ({
                    IntEstado: bool_estado_caja,
                    StrIdCaja: Datos_MovimientosCaja_StrIdCaja,
                    DatFechaC: new Date().toDateString(),
                    StrIdUsuarioC: datos_usuario[0].StrIdUsuario,
                    IntBase: $(".EstadoMovimientosCaja_Saldo").dxNumberBox("instance").option().value,
                    IntVentas: 0,
                    IntRecaudos: $(".EstadoMovimientosCaja_Recaudos").dxNumberBox("instance").option().value,
                    IntRetiros: 0,
                    IntSaldo: $(".EstadoMovimientosCaja_Saldo").dxNumberBox("instance").option().value,
                });

                SrvMovimientosCaja.Editar(false, ObjMovimientoCaja).then(function (data) {

                    var ObjDetalleMovCaja = ({
                        IntIdRegCaja: data.Datos.IntIdRegistroCaja,
                        StrIdUsuario: datos_usuario[0].StrIdUsuario,
                        DatFecha: new Date().toDateString(),
                        IntDocumento: Datos_MovimientosCaja_Detalle_DocRef,
                        IntTipo: tipo_mov,
                        IntValor: valor_cierre,
                        StrObs: Datos_MovimientosCaja_Detalle_Observaciones,
                        IntTurno: 0,
                    });

                    SrvCajas.EditarEstadoC(false, ObjEstadoCaja).then(function (data) {
                        $("#BtnAbrirCajaMov").dxButton({ disabled: false });
                        $("#BtnRetiroParcialMov").dxButton({ disabled: true });
                        $("#BtnCerrarCajaMov").dxButton({ disabled: true });
                        $("#BtnActualizarCajaMov").dxButton({ disabled: true });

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
                                    LoadSwalBasic('warning', 'Notificación', 'El documento no tiene datos.', 'btn btn-warning', 'Aceptar');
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

                                        SrvDetalleMovCaja1.Guardar(ObjDetalleMovCaja1).then(function (resp) {
                                            i++;
                                            if (i == lista_registro.length) {
                                                //Cierro la vista modal
                                                popup_cerrarcaja.hide();
                                                limpiarmodalcierre();

                                                LoadSwalConfirm3('success', 'Notificación', 'Caja cerrada exitosamente', 'btn btn-success', 'Aceptar', imprimirMovimiento, "2640212", data.Datos.IdDetReg);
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
                        dataSource: listaFormasPago_Efectivo,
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
                                        var grid = $("#gridDetalleCierre").dxDataGrid("instance");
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
            $("#gridDetalleCierre").dxDataGrid("instance").addRow();
        }, 700);
    }
    //** FINALIZA GRID DETALLE CIERRE **//

    //** GRID DETALLE RETIRO **//

    var actualizarValoresRetiro = function () {
        var total = saldo_caja;
        var retiro = retiro_caja;
        var grid = $("#gridDetalleRetiroParcial").dxDataGrid("instance");
        var rows = grid.getVisibleRows();
        var valores_validos = retiro_caja;
        var total_valido = saldo_caja;

        rows.forEach(function (valor, indice, array) {
            total -= (valor.data.IntCant * valor.data.IntValorUni);
            retiro += (valor.data.IntCant * valor.data.IntValorUni);
        });

        if (total < 0) {
            $("#BtnConfirmarRetiroCajaMov").dxButton({ disabled: true });
            //LoadSwalBasic('error', 'Notificación', 'La suma de las salidas sobrepasa el total', 'btn btn-danger', 'Aceptar');
        } else {
            $("#BtnConfirmarRetiroCajaMov").dxButton({ disabled: false });

            $(".EstadoMovimientosCaja_Retiros").dxNumberBox({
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

            $(".EstadoMovimientosCaja_Saldo").dxNumberBox({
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

        $(".AbrirCaja_DocRef").dxTextBox({ value: '' });
        $(".AbrirCaja_Observaciones").dxTextArea({ value: '' });
        AlmacenDetalleCierre.clear();

        $("#gridDetalleRetiroParcial").dxDataGrid({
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
                    //            $("#gridDetalleRetiroParcial").dxDataGrid("instance").addRow();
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
                var grid = $("#gridDetalleRetiroParcial").dxDataGrid("instance");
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
                            $("#BtnConfirmarRetiroCajaMov").dxButton({ disabled: true });
                            LoadSwalBasic('error', 'Notificación', 'La suma de las salidas sobrepasa el total', 'btn btn-danger', 'Aceptar');
                        } else {
                            $("#BtnConfirmarRetiroCajaMov").dxButton({ disabled: false });

                            $(".EstadoMovimientosCaja_Retiros").dxNumberBox({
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

                            $(".EstadoMovimientosCaja_Saldo").dxNumberBox({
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
                                $("#gridDetalleRetiroParcial").dxDataGrid("instance").addRow();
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

                if (valor_retiro == 0 || isNaN(valor_retiro)) {
                    LoadSwalBasic('warning', 'Notificación', 'No hay detalle del retiro', 'btn btn-warning', 'Aceptar');
                } else {

                    var ObjMovimientoCaja = ({
                        StrIdCaja: Datos_MovimientosCaja_StrIdCaja,
                        IntBase: $(".EstadoMovimientosCaja_Base").dxNumberBox("instance").option().value,
                        IntVentas: $(".EstadoMovimientosCaja_Ventas").dxNumberBox("instance").option().value,
                        IntRecaudos: $(".EstadoMovimientosCaja_Recaudos").dxNumberBox("instance").option().value,
                        IntRetiros: $(".EstadoMovimientosCaja_Retiros").dxNumberBox("instance").option().value,
                        IntSaldo: $(".EstadoMovimientosCaja_Saldo").dxNumberBox("instance").option().value,
                    });

                    var ObjEstadoCaja = ({
                        StrIdCaja: Datos_MovimientosCaja_StrIdCaja,
                        IntBase: $(".EstadoMovimientosCaja_Base").dxNumberBox("instance").option().value,
                        IntVentas: $(".EstadoMovimientosCaja_Ventas").dxNumberBox("instance").option().value,
                        IntRecaudos: $(".EstadoMovimientosCaja_Recaudos").dxNumberBox("instance").option().value,
                        IntRetiros: $(".EstadoMovimientosCaja_Retiros").dxNumberBox("instance").option().value,
                        IntSaldo: $(".EstadoMovimientosCaja_Saldo").dxNumberBox("instance").option().value,
                    });

                    SrvMovimientosCaja.EditarRetiro(false, ObjMovimientoCaja).then(function (data) {

                        var ObjDetalleMovCaja = ({
                            IntIdRegCaja: data.Datos.IntIdRegistroCaja,
                            StrIdUsuario: Datos_MovimientosCaja_StrIdUsuario,
                            DatFecha: new Date().toDateString(),
                            IntDocumento: Datos_MovimientosCaja_Detalle_DocRef,
                            IntTipo: tipo_mov,
                            IntValor: valor_retiro,
                            StrObs: Datos_MovimientosCaja_Detalle_Observaciones,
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

                                                    LoadSwalConfirm3('success', 'Notificación', 'Retiro parcial exitoso', 'btn btn-success', 'Aceptar', imprimirMovimiento, "2640212", data.Datos.IdDetReg);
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
                        dataSource: listaFormasPago_Efectivo,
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
                                        var grid = $("#gridDetalleRetiroParcial").dxDataGrid("instance");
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
            $("#gridDetalleRetiroParcial").dxDataGrid("instance").addRow();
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
    }

    function limpiarmodalapertura() {
        $(".AbrirCaja_DocRef").dxTextBox({ value: '' });
        $(".AbrirCaja_Observaciones").dxTextArea({ value: '' });
        AlmacenDetalleApertura.clear();
        $("#gridDetalleApertura").dxDataGrid("instance").cancelEditData();
        ConsultarMovimientoCaja();
    }

    function limpiarmodalcierre() {
        $(".AbrirCaja_DocRef").dxTextBox({ value: '' });
        $(".AbrirCaja_Observaciones").dxTextArea({ value: '' });
        AlmacenDetalleCierre.clear();
        $("#gridDetalleCierre").dxDataGrid("instance").cancelEditData();
        ConsultarMovimientoCaja();
    }

    function limpiarmodalretiro() {
        $(".AbrirCaja_DocRef").dxTextBox({ value: '' });
        $(".AbrirCaja_Observaciones").dxTextArea({ value: '' });
        AlmacenDetalleRetiro.clear();
        $("#gridDetalleRetiroParcial").dxDataGrid("instance").cancelEditData();
        ConsultarMovimientoCaja();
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


});
