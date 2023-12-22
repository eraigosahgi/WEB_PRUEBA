
//DevExpress.localization.locale(navigator.language);

var MovimientosCaja = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoMovimientosCajaGlobal;
var codpermiso_MovimientosCaja = "2640212";

MovimientosCaja_Storage = [];
AlmacenMovimientosCaja = new DevExpress.data.ArrayStore({
    key: "IntIdRegistroCaja",
    data: MovimientosCaja_Storage
});



app.controller('ConsultaMovimientosCajaController', function ConsultaMovimientosCajaController($scope, $rootScope, $location, SrvMovimientosCaja, SrvCajas, SrvUsuariosPerfil, SrvOpcionesPorUsuario) {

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
    let Datos_MovimientosCaja_DatFechaA = new Date(),
        Datos_MovimientosCaja_DatFechaC = new Date();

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

    var listaLookupMovimientosDeCaja_Caja;

    var ValidarGestionMovimientosCaja = "ValidarGestionMovimientosCaja";
    $("#validacion_MovimientosCaja").dxValidationSummary(
    {
        validationGroup: ValidarGestionMovimientosCaja
    });
    
    SrvUsuariosPerfil.ObtenerPerfilAdmin(Datos_MovimientosCaja_StrIdUsuario).then(function (resp) {
        PerfilAdmin = resp;
        if (PerfilAdmin) {
            //Consulta todas las cajas
            //listaLookupMovimientosDeCaja_Caja = CargarListaLookup("/api/Cajas/ConsultarNew?valida_permiso=false", "txtMovimientosCaja_StrIdCaja", "Cajas", "StrIdCaja", "StrDescripcion", codpermiso_MovimientosCaja);
            $('#txtMovimientosCaja_StrIdCaja').dxLookup({
                tabIndex: codPermiso_PuntoDeVenta,
                dataSource: DevExpress.data.AspNet.createStore({
                    key: 'StrIdCaja',
                    loadUrl: sessionStorage.getItem("RutaServicios") + "/api/Cajas/ConsultarNew?valida_permiso=false&activas=false&estados=true",
                    //loadParams: { select: "[ '" + codigo + "','" + descripcion + "']" },
                    loadParams: { select: "[ 'StrIdCaja', 'StrDescripcion', 'IntActiva', 'IntEstado']" },
                    //loadParams: { select: "[ 'IdSeguridad','" + codigo + "','" + descripcion + "']" },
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
                                        var indexTransaccion = $('#' + Nombre).dxLookup("instance").option().tabIndex;
                                        $('#' + Nombre).dxLookup("instance").close();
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
                    envia_foco_al_siguiente_campo_ComboTabla(e.component._options._optionManager._options.tabIndex);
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
        } else {
            // Consulta las cajas asignadas a ese usuario
            listaLookupMovimientosDeCaja_Caja = CargarListaLookup("/api/Cajas/ConsultarAsignado?valida_permiso=false", "txtMovimientosCaja_StrIdCaja", "Cajas", "StrIdCaja", "StrDescripcion", codpermiso_MovimientosCaja);
        }
    });




    /**
     * Campos filtros
     */
    // Obtener permisos del usuario / Datos_MovimientosCaja_StrIdUsuario
    // Validar si tiene perfil de Administrador
    // Sino, obtener las cajas que tenga asignadas

    // Caja
    var LookupMovimientosDeCaja_Caja = $("#txtMovimientosCaja_StrIdCaja").dxLookup({
        tabIndex: codpermiso_MovimientosCaja + '1',
        accessKey: 'MovimientosCaja_StrIdCaja',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
                   
            Datos_MovimientosCaja_StrIdCaja = e.value;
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

                // Agregar validación
                $('#txtMovimientosCaja_StrIdCaja').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionMovimientosCaja,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Caja requerido(a)'
                        },
                    ]
                });

                $("#BtnAbrirCajaMov").dxButton({ disabled: true });
                $("#BtnRetiroParcialMov").dxButton({ disabled: true });
                $("#BtnCerrarCajaMov").dxButton({ disabled: true });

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
                    } else {
                        $("#BtnAbrirCajaMov").dxButton({ disabled: false });
                        $("#BtnRetiroParcialMov").dxButton({ disabled: true });
                        $("#BtnCerrarCajaMov").dxButton({ disabled: true });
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
                            Maestro_MovimientosCaja_Obtener();
                            // Ajustar posición contenedores
                            $("#PnlGridMovimientosCaja .row .container_left").removeClass("col-md-12").addClass("col-md-6");

                            // Mostrar Estado caja
                            $(".estado_caja_container").show();
                        } else {
                            // Deshabilitar campo Usuario
                            $("#txtMovimientosCaja_Usuario").dxLookup({ disabled: true, readOnly: true });
                        }
                }

                /**
                * Consultar el Estado de la Caja
                */
                // Consultar permisos del usuario
                SrvOpcionesPorUsuario.Obtener(Datos_MovimientosCaja_StrIdUsuario).then(function (resp) {

                    permisosUsuario = resp;
                    
                    // Obtener el estado de la caja
                    Maestro_MovimientosCaja_ObtenerEstadoCaja(Datos_MovimientosCaja_StrIdCaja);

                    // Validar si se obtuvieron permisos del usuario
                    if (permisosUsuario) {
                        // Validar si el usuario tiene permisos de Gestión sobre Movimientos de Caja
                        if (permisosUsuario[47].Gestion == true) {
                            // Ajustar posición contenedores
                            $("#PnlGridMovimientosCaja .row .container_left").removeClass("col-md-12").addClass("col-md-6");

                            // Mostrar Estado caja
                            $(".estado_caja_container").show();
                        }
                    }
                });

                // Mostrar campos
                $(".campo_encabezado").show();

                // Fecha de apertura
                $('#txtMovimientosCaja_DatFechaA').dxDateBox({
                    tabIndex: -1,
                    accessKey: 'MovimientosCaja_DatFechaA',
                    type: 'datetime',
                    value: Datos_MovimientosCaja_DatFechaA,
                    readOnly: true,
                    inputAttr: { 'aria-label': 'Fecha de apertura' },
                    onValueChanged: function (data) {
                        // Obtener valor campo
                        Datos_MovimientosCaja_DatFechaA = data.value;
                    },
                });


                // Fecha de cierre
                $('#txtMovimientosCaja_DatFechaC').dxDateBox({
                    tabIndex: -1,
                    accessKey: 'MovimientosCaja_DatFechaC',
                    type: 'datetime',
                    value: Datos_MovimientosCaja_DatFechaC,
                    readOnly: true,
                    inputAttr: { 'aria-label': 'Fecha de cierre' },
                    onValueChanged: function (data) {
                        // Obtener valor campo
                        Datos_MovimientosCaja_DatFechaC = data.value;
                    },
                });


                // Usuario de apertura
                $('#txtMovimientosCaja_StrIdUsuarioA').dxTextBox({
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

    // Usuario
    var listaLookupMovimientosDeCaja_Usuario = CargarListaLookup("/api/Usuarios/ConsultarNew?valida_permiso=false", "txtMovimientosCaja_Usuario", "Usuarios", "StrIdUsuario", "StrNombre", -1);
    var listaLookupMovimientosDeCaja_Usuario = $("#txtMovimientosCaja_Usuario").dxLookup({
        disabled: true,
        readOnly: true,
        tabIndex: codpermiso_MovimientosCaja + '2',
        accessKey: 'MovimientosCaja_Usuario',
        value: Datos_MovimientosCaja_StrIdUsuario,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            Datos_MovimientosCaja_StrIdUsuario = e.value;
            var index = $("#txtMovimientosCaja_Usuario").dxLookup("instance").option().tabIndex;

            // Validar campo vacío
            if (Datos_MovimientosCaja_StrIdUsuario == '' || Datos_MovimientosCaja_StrIdUsuario == null) {
                // Enfocar Usuario
                envia_foco_al_siguiente_campo(index - 1);
            } else {
                // Enfocar siguiente campo			
                envia_foco_al_siguiente_campo(index);
            }
        },
    });

    /**
     * Estado caja
     */
    // Base
    $(".EstadoMovimientosCaja_Base").dxNumberBox({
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
        icon: "check",
        text: "Abrir Caja",
        type: "success",
        visible: true,
        onClick: function (e) {

            popup_abrircaja.show();

            var selectcaja = $("#txtMovimientosCaja_StrIdCaja").dxLookup("instance").option().value

            if (PerfilAdmin) {
                // Ajustar posición contenedores
                $(".container_left").removeClass("col-12").addClass("col-6");
                $(".container_right").removeClass("col-12").addClass("col-6");
                // Mostrar Estado caja
                $(".estado_caja_container").show();
                Maestro_MovimientosCaja_ObtenerEstadoCaja(selectcaja);
            } else {
                SrvOpcionesPorUsuario.Obtener(Datos_MovimientosCaja_StrIdUsuario).then(function (resp) {

                    var modal_permisosUsuario = resp;
                    console.log(modal_permisosUsuario)

                    // Obtener el estado de la caja
                    Maestro_MovimientosCaja_ObtenerEstadoCaja(selectcaja);

                    // Validar si se obtuvieron permisos del usuario
                    if (modal_permisosUsuario) {
                        // Validar si el usuario tiene permisos de Gestión sobre Movimientos de Caja
                        if (modal_permisosUsuario[47].Gestion == true) {
                            // Ajustar posición contenedores
                            $(".container_left").removeClass("col-12").addClass("col-6");
                            $(".container_right").removeClass("col-12").addClass("col-6");
                            // Mostrar Estado caja
                            $(".estado_caja_container").show();
                        }
                    }
                });
            }
            
            //Se cargan los campos del modal
            var modal_caja = $("#AbrirCaja_StrIdCaja").dxLookup({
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

            var modal_usuario = $("#AbrirCaja_StrIdUsuario").dxLookup({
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

            $('#AbrirCaja_DocRef').dxTextBox({
                tabIndex: 402125,
                onValueChanged: function (data) {

                },
            });

            $('#AbrirCaja_Observaciones').dxTextArea({
                tabIndex: 402126,
                height: 100,
                onValueChanged: function (data) {

                },
            });

            $("#BtnConfirmarAbrirCajaMov").dxButton({
                icon: "check",
                text: "Abrir Caja",
                type: "success",
                visible: true,
                onClick: function (e) {
                    popup_abrircaja.hide();
                }
            });

            $("#BtnCancelarAbrirCajaMov").dxButton({
                icon: "close",
                text: "Cancelar",
                type: "danger",
                onClick: function (e) {
                    popup_abrircaja.hide();
                },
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
        onClick: function (e) { }
    });

    //Botón Cerrar Caja
    $("#BtnCerrarCajaMov").dxButton({
        disabled: true,
        icon: "close",
        text: "Cerrar caja",
        type: "danger",
        //validationGroup: ValidarPuntoDeVenta,
        onClick: function (e) { },
    });


    // Consultar el estado de la caja por ID
    function Maestro_MovimientosCaja_ObtenerEstadoCaja(idCaja) {
        SrvCajas.ConsultarPorId(idCaja).then(function (resp) {
            Maestro_MovimientosCaja_ActualizarEstadoCaja(resp);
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
        // Usuarios
        $('#txtMovimientosCaja_StrIdUsuarioA').dxTextBox({ value: estadoCaja.StrIdUsuarioA });
        $('#txtMovimientosCaja_StrIdUsuarioC').dxTextBox({ value: estadoCaja.StrIdUsuarioC });

        // Fechas
        $('#txtMovimientosCaja_DatFechaA').dxDateBox({ value: estadoCaja.DatFechaA });
        $('#txtMovimientosCaja_DatFechaC').dxDateBox({ value: estadoCaja.DatFechaC });

        // Estado caja
        $(".EstadoMovimientosCaja_Base").dxNumberBox({ value: estadoCaja.IntBase });
        $(".EstadoMovimientosCaja_Ventas").dxNumberBox({ value: estadoCaja.IntVentas });
        $(".EstadoMovimientosCaja_Recaudos").dxNumberBox({ value: estadoCaja.IntRecaudos });
        $(".EstadoMovimientosCaja_VentasCredito").dxNumberBox({ value: 0 });
        $(".EstadoMovimientosCaja_Retiros").dxNumberBox({ value: estadoCaja.IntRetiros });
        $(".EstadoMovimientosCaja_Saldo").dxNumberBox({ value: estadoCaja.IntSaldo });
    }

    // Consultar los movimientos de la caja
    function Maestro_MovimientosCaja_Obtener() {

        $("#gridMovimientosCaja").dxDataGrid({});
        MovimientosCaja_Storage = [];
        AlmacenMovimientosCaja = new DevExpress.data.ArrayStore({
            key: "IntIdRegistroCaja",
            data: MovimientosCaja_Storage,
            onPush: function (changes) {
                $("#gridMovimientosCaja").dxDataGrid("instance").refresh();
            },
        });

        SrvMovimientosCaja.Obtener().then(function (response) {
            $rootScope.consultarMovimientosCaja(response);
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
                pageSize: 20
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [15, 20, 25],
                showInfo: true
            },
            columnChooser: {
                enabled: true,
                mode: "select",
                title: "Selector de columnas"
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
                {
                    caption: 'Recaudos',
                    dataField: 'IntRecaudos',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales_d
                    },
                },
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

        /**
         * Campos
         */
        // Fecha de apertura
        $('#txtMovimientosCaja_DatFechaA').dxDateBox({ value: '' });

        // Fecha de cierre
        $('#txtMovimientosCaja_DatFechaC').dxDateBox({ value: '' });

        // Usuario de apertura        
        $('#txtMovimientosCaja_StrIdUsuarioA').dxTextBox({ value: '' });

        // Usuario de cierre
        $('#txtMovimientosCaja_StrIdUsuarioC').dxTextBox({ value: '' });

        /**
         * Grid
         */
        $("#gridMovimientosCaja").dxDataGrid({
            visible: false,
            disabled: true,
            readOnly: true,
            dataSource: null,
        });

        /**
         * Estado caja
         */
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

    //** MODAL ABRIR CAJA **//

    const popup_abrircaja = $('#popup_abrircaja').dxPopup({
        width: 700,
        height: 500,
        container: '.content-wrapper',
        showTitle: true,
        title: 'Abrir Caja',
        visible: false,
        dragEnabled: false,
        hideOnOutsideClick: false,
        showCloseButton: false,
    }).dxPopup('instance');

    //** FINALIZA MODAL ABRIR CAJA **//
});
