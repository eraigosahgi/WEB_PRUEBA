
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

var PerfilAdmin = false;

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

    var ValidarGestionMovimientosCaja = "ValidarGestionMovimientosCaja";
    $("#validacion_MovimientosCaja").dxValidationSummary(
    {
        validationGroup: ValidarGestionMovimientosCaja
    });


    SrvUsuariosPerfil.ObtenerPerfilAdmin(Datos_MovimientosCaja_StrIdUsuario).then(function (resp) {
        PerfilAdmin = resp;
        if (PerfilAdmin) {
            //Consulta todas las cajas
            var listaLookupMovimientosDeCaja_Caja = CargarListaLookup("/api/Cajas/ConsultarNew?valida_permiso=false", "txtMovimientosCaja_StrIdCaja", "Cajas", "StrIdCaja", "StrDescripcion", codpermiso_MovimientosCaja);
        } else {
            // Consulta las cajas asignadas a ese usuario
            var listaLookupMovimientosDeCaja_Caja = CargarListaLookup("/api/Cajas/ConsultarAsignado?valida_permiso=false", "txtMovimientosCaja_StrIdCaja", "Cajas", "StrIdCaja", "StrDescripcion", codpermiso_MovimientosCaja);
        }
    });

    /**
     * Campos filtros
     */
    // Obtener permisos del usuario / Datos_MovimientosCaja_StrIdUsuario
    // Validar si tiene perfil de Administrador
    // Sino, obtener las cajas que tenga asignadas

    // Caja
    var listaLookupMovimientosDeCaja_Caja = $("#txtMovimientosCaja_StrIdCaja").dxLookup({
        tabIndex: codpermiso_MovimientosCaja + '1',
        accessKey: 'MovimientosCaja_StrIdCaja',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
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

                // Enfocar Caja
                envia_foco_al_siguiente_campo(index - 1);
            } else {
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
                    const permisosUsuario = resp;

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

                        //// Validar campo vacío
                        //if (Datos_MovimientosCaja_DatFechaA == '' || Datos_MovimientosCaja_DatFechaA == null) {
                        //    $('#txtMovimientosCaja_DatFechaA').dxDateBox({}).dxValidator({
                        //        validationGroup: ValidarGestionMovimientosCaja,
                        //        validationRules: [
                        //            {
                        //                type: 'required',
                        //                message: 'Fecha de apertura requerido(a)'
                        //            },
                        //        ]
                        //    });
                        //}
                    },
                });
                //.dxValidator({
                //    validationGroup: ValidarGestionMovimientosCaja,
                //    validationRules: [
                //        {
                //            type: 'required',
                //            message: 'Fecha de apertura requerido(a)'
                //        },
                //    ]
                //});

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

                        //// Validar campo vacío
                        //if (Datos_MovimientosCaja_DatFechaC == '' || Datos_MovimientosCaja_DatFechaC == null) {
                        //    $('#txtMovimientosCaja_DatFechaC').dxDateBox({}).dxValidator({
                        //        validationGroup: ValidarGestionMovimientosCaja,
                        //        validationRules: [
                        //            {
                        //                type: 'required',
                        //                message: 'Fecha de cierre requerido(a)'
                        //            },
                        //        ]
                        //    });
                        //}
                    },
                });
                //.dxValidator({
                //    validationGroup: ValidarGestionMovimientosCaja,
                //    validationRules: [
                //        {
                //            type: 'required',
                //            message: 'Fecha de cierre requerido(a)'
                //        },
                //    ]
                //});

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

                        //// Validar campo vacío
                        //if (Datos_MovimientosCaja_StrIdUsuarioA == '' || Datos_MovimientosCaja_StrIdUsuarioA == null) {
                        //    $('#txtMovimientosCaja_StrIdUsuarioA').dxTextBox({}).dxValidator({
                        //        validationGroup: ValidarGestionMovimientosCaja,
                        //        validationRules: [
                        //            {
                        //                type: 'required',
                        //                message: 'Usuario de apertura requerido(a)'
                        //            },
                        //        ]
                        //    });
                        //}
                    },
                });
                //.dxValidator({
                //    validationGroup: ValidarGestionMovimientosCaja,
                //    validationRules: [
                //        {
                //            type: 'required',
                //            message: 'Usuario de apertura requerido(a)'
                //        },
                //    ]
                //});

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

                        //// Validar campo vacío
                        //if (Datos_MovimientosCaja_StrIdUsuarioC == '' || Datos_MovimientosCaja_StrIdUsuarioC == null) {
                        //    $('#txtMovimientosCaja_StrIdUsuarioC').dxTextBox({}).dxValidator({
                        //        validationGroup: ValidarGestionMovimientosCaja,
                        //        validationRules: [
                        //            {
                        //                type: 'required',
                        //                message: 'Usuario de cierre requerido(a)'
                        //            },
                        //        ]
                        //    });
                        //}
                    },
                });
                //.dxValidator({
                //    validationGroup: ValidarGestionMovimientosCaja,
                //    validationRules: [
                //        {
                //            type: 'required',
                //            message: 'Usuario de cierre requerido(a)'
                //        },
                //    ]
                //});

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
            //{
            //    type: "stringLength",
            //    max: 50,
            //    min: 1,
            //    message: "Caja permite máximo 50 caracteres."
            //}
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
    $("#EstadoMovimientosCaja_Base").dxNumberBox({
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
    $("#EstadoMovimientosCaja_Ventas").dxNumberBox({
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
    $("#EstadoMovimientosCaja_Recaudos").dxNumberBox({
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
    $("#EstadoMovimientosCaja_VentasCredito").dxNumberBox({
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
    $("#EstadoMovimientosCaja_Retiros").dxNumberBox({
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
    $("#EstadoMovimientosCaja_Saldo").dxNumberBox({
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
    $("#BtnEstadoCaja").dxButton({
        icon: "print",
        text: "Estado caja",
        type: "default",
        visible: true,
        onClick: function (e) { }
    });

    // Botón Recaudos
    $("#BtnRecaudos").dxButton({
        icon: "print",
        text: "Recaudos",
        type: "success",
        visible: true,
        onClick: function (e) { }
    });

    // Botón Retiro parcial
    $("#BtnRetiroParcial").dxButton({
        icon: "print",
        text: "Retiro parcial",
        visible: true,
        onClick: function (e) { }
    });

    //Botón Cerrar caja
    $("#BtnCerrarCaja").dxButton({
        icon: "save",
        text: "Cerrar caja",
        type: "danger",
        //validationGroup: ValidarPuntoDeVenta,
        onClick: function (e) {
            //var result = e.validationGroup.validate();
            //if (result.isValid) {
            //    GuardarEncabezado();
            //    //Se debe Validar si se va a colocar dentro del tecla enter del tercero
            //    $rootScope.PuntoDeVenta_ConsultarProductos();
            //} else {
            //    abrirModal("modal_Documento_validacion");
            //}
        },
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
        //$("#txtMovimientosCaja_Usuario").dxLookup({ value: estadoCaja.StrIdUsuarioO });
        $('#txtMovimientosCaja_StrIdUsuarioA').dxTextBox({ value: estadoCaja.StrIdUsuarioA });
        $('#txtMovimientosCaja_StrIdUsuarioC').dxTextBox({ value: estadoCaja.StrIdUsuarioC });

        // Fechas
        $('#txtMovimientosCaja_DatFechaA').dxDateBox({ value: estadoCaja.DatFechaA });
        $('#txtMovimientosCaja_DatFechaC').dxDateBox({ value: estadoCaja.DatFechaC });

        // Estado caja
        //$("#EstadoMovimientosCaja_Base").text('$' + estadoCaja.IntBase);
        $("#EstadoMovimientosCaja_Base").dxNumberBox({ value: estadoCaja.IntBase });
        //$("#EstadoMovimientosCaja_Ventas").text('$' + estadoCaja.IntVentas);
        $("#EstadoMovimientosCaja_Ventas").dxNumberBox({ value: estadoCaja.IntVentas });
        //$("#EstadoMovimientosCaja_Recaudos").text('$' + estadoCaja.IntRecaudos);
        $("#EstadoMovimientosCaja_Recaudos").dxNumberBox({ value: estadoCaja.IntRecaudos });
        //$("#EstadoMovimientosCaja_VentasCredito").text('$' + 0.00);
        $("#EstadoMovimientosCaja_VentasCredito").dxNumberBox({ value: 0 });
        //$("#EstadoMovimientosCaja_Retiros").text('$' + estadoCaja.IntRetiros);
        $("#EstadoMovimientosCaja_Retiros").dxNumberBox({ value: estadoCaja.IntRetiros });
        //$("#EstadoMovimientosCaja_Saldo").text('$' + estadoCaja.IntSaldo);
        $("#EstadoMovimientosCaja_Saldo").dxNumberBox({ value: estadoCaja.IntSaldo });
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

    //$scope.CodigoMovimientosCaja;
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
            //"export": {
            //    enabled: true,
            //    fileName: "MovimientosCaja",
            //    id: "BtnExportar",
            //    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            //},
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
            onContentReady: function (e) { },
            //onToolbarPreparing: function (e) {
            //    var dataGrid = e.component;

            //    e.toolbarOptions.items.unshift(
            //        {
            //            location: "after",
            //            widget: "dxButton",
            //            options: {
            //                icon: "refresh", elementAttr: { title: "Actualizar" },
            //                onClick: function () {
            //                    Maestro_MovimientosCaja_Obtener();
            //                }
            //            }
            //        },
            //	    {
            //	        location: "after",
            //	        widget: "dxButton",
            //	        visible: Agregar,
            //	        options: {
            //	            icon: "add", elementAttr: { title: "Nuevo" },
            //	            onClick: function () {
            //	                MovimientosCajaIrAGestion();
            //	                $rootScope.nuevaMovimientosCaja();
            //	            }
            //	        }
            //	    }
            //    )
            //},
            //onFocusedRowChanged: function (e) {
            //    try {
            //        CodigoMovimientosCajaGlobal = e.row.key;
            //    } catch (e) {
            //        $("#gridMovimientosCaja").dxDataGrid("instance").refresh();
            //    }
            //},
            columns: [
			    //{
			    //    caption: "Gestión",
			    //    width: 51,
			    //    showInColumnChooser: false,
			    //    allowExporting: false,
			    //    cellTemplate: function (container, options) {

			    //        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			    //        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			    //        $("<div>")
				//		    .append(
				//			    $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
				//			        elementAttr: { title: "Editar" },
				//			        onClick: function () {
				//			            MovimientosCajaIrAGestion();
				//			            $rootScope.editarMovimientosCaja(options.data);
				//			        }
				//			    }).removeClass("dx-button dx-button-normal dx-widget")
				//	    )
				//	    .append(
				//			    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
				//			        elementAttr: { title: "Eliminar" },
				//			        elementAttr: { title: "Eliminar" },
				//			        onClick: function () {
				//			            //Eliminar
				//			            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdRegistroCaja + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarMovimientosCaja, options.data.IntIdRegistroCaja);
				//			        }
				//			    }).removeClass("dx-button dx-button-normal dx-widget")
				//	    )
				//		    .append($(""))
				//		    .appendTo(container);
			    //    }
			    //},

				//{
				//    caption: 'IntIdRegistroCaja',
				//    dataField: 'IntIdRegistroCaja'
				//},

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

                    //cellTemplate: function (container, cellInfo) {
                    //    // Obtener estado caja
                    //    const caja_activa = cellInfo.value;

                    //    // Modificar contenedor celda
                    //    $('<div />').dxSparkline({
                    //        dataSource: options.data.dayClose,
                    //        argumentField: 'date',
                    //        valueField: 'close',
                    //        type: 'line',
                    //        showMinMax: true,
                    //        minColor: '#f00',
                    //        maxColor: '#2ab71b',
                    //        pointSize: 6,
                    //        size: {
                    //            width: 290,
                    //            height: 40,
                    //        },
                    //        tooltip: {
                    //            enabled: false,
                    //        },
                    //    }).appendTo(container);

                    //    if (caja_activa) {
                    //        //valueDiv.css({ "color": "white", "background-color": "red" });
                    //        estadoCaja.css({ "color": "white", "background-color": "red" });
                    //        //return "Abierta";
                    //    } else {
                    //        estadoCaja.css({ "color": "white", "background-color": "red" });
                    //        estadoCaja.innerText( "Cerrada" );
                    //    }

                    //    return estadoCaja;
                    //}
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

        //$('.validation-summary-errors').remove();
    }

    ////Eliminar MovimientosCaja
    //$rootScope.EliminarMovimientosCaja = function (MovimientosCaja) {
    //    SrvMovimientosCaja.Eliminar(MovimientosCaja).then(function (data) {
    //        AlmacenMovimientosCaja.push([{
    //            type: "remove",
    //            key: MovimientosCaja
    //        }]);

    //        DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
    //    });
    //}

    //// Botón actualizar
    //$("#BtnActualizarMovimientosCaja").dxButton({
    //    icon: "refresh", elementAttr: { title: "Actualizar" },
    //    onClick: function (e) {
    //        Maestro_MovimientosCaja_Obtener();
    //    }
    //});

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
});




/*
//Controlador de gestión de la MovimientosCaja
app.controller('GestionMovimientosCajaController', function GestionMovimientosCajaController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvMovimientosCaja) {

    // Botón Guardar
    $("#BtnGuardarMovimientosCaja").dxButton({
        tabIndex: codpermiso_MovimientosCaja + '12',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionMovimientosCaja,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_MovimientosCaja_IntIdRegistroCaja == '' || Datos_MovimientosCaja_IntIdRegistroCaja == null) {
                $('#txtMovimientosCaja_IntIdRegistroCaja').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionMovimientosCaja,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntIdRegistroCaja requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_MovimientosCaja_StrIdCaja == '' || Datos_MovimientosCaja_StrIdCaja == null) {
                $('#txtMovimientosCaja_StrIdCaja').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionMovimientosCaja,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrIdCaja requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_MovimientosCaja_DatFechaA == '' || Datos_MovimientosCaja_DatFechaA == null) {
                $('#txtMovimientosCaja_DatFechaA').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionMovimientosCaja,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaA requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_MovimientosCaja_StrIdUsuarioA == '' || Datos_MovimientosCaja_StrIdUsuarioA == null) {
                $('#txtMovimientosCaja_StrIdUsuarioA').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionMovimientosCaja,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrIdUsuarioA requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_MovimientosCaja_DatFechaC == '' || Datos_MovimientosCaja_DatFechaC == null) {
                $('#txtMovimientosCaja_DatFechaC').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionMovimientosCaja,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'DatFechaC requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_MovimientosCaja_StrIdUsuarioC == '' || Datos_MovimientosCaja_StrIdUsuarioC == null) {
                $('#txtMovimientosCaja_StrIdUsuarioC').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionMovimientosCaja,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'StrIdUsuarioC requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_MovimientosCaja_IntBase == '' || Datos_MovimientosCaja_IntBase == null) {
                $('#txtMovimientosCaja_IntBase').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionMovimientosCaja,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntBase requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_MovimientosCaja_IntVentas == '' || Datos_MovimientosCaja_IntVentas == null) {
                $('#txtMovimientosCaja_IntVentas').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionMovimientosCaja,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntVentas requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_MovimientosCaja_IntRecaudos == '' || Datos_MovimientosCaja_IntRecaudos == null) {
                $('#txtMovimientosCaja_IntRecaudos').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionMovimientosCaja,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntRecaudos requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_MovimientosCaja_IntRetiros == '' || Datos_MovimientosCaja_IntRetiros == null) {
                $('#txtMovimientosCaja_IntRetiros').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionMovimientosCaja,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntRetiros requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_MovimientosCaja_IntSaldo == '' || Datos_MovimientosCaja_IntSaldo == null) {
                $('#txtMovimientosCaja_IntSaldo').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionMovimientosCaja,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntSaldo requerido(a)'
                    },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_MovimientosCaja_IntEstado == '' || Datos_MovimientosCaja_IntEstado == null) {
                $('#txtMovimientosCaja_IntEstado').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionMovimientosCaja,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'IntEstado requerido(a)'
                    },
                    ]
                });
            }



            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarMovimientosCaja();
            }
        }
    });

    // Guardar MovimientosCaja
    function GuardarMovimientosCaja() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjMovimientosCaja = ({
                IntIdRegistroCaja: Datos_MovimientosCaja_IntIdRegistroCaja,
                StrIdCaja: Datos_MovimientosCaja_StrIdCaja,
                DatFechaA: Datos_MovimientosCaja_DatFechaA,
                StrIdUsuarioA: Datos_MovimientosCaja_StrIdUsuarioA,
                DatFechaC: Datos_MovimientosCaja_DatFechaC,
                StrIdUsuarioC: Datos_MovimientosCaja_StrIdUsuarioC,
                IntBase: Datos_MovimientosCaja_IntBase,
                IntVentas: Datos_MovimientosCaja_IntVentas,
                IntRecaudos: Datos_MovimientosCaja_IntRecaudos,
                IntRetiros: Datos_MovimientosCaja_IntRetiros,
                IntSaldo: Datos_MovimientosCaja_IntSaldo,
                IntEstado: Datos_MovimientosCaja_IntEstado,

            });

            SrvMovimientosCaja.Guardar(ObjMovimientosCaja).then(function (data) {
                data = data.Datos;
                var NuevaMovimientosCaja = [{
                    IntIdRegistroCaja: data.IntIdRegistroCaja,
                    StrIdCaja: data.StrIdCaja,
                    DatFechaA: data.DatFechaA,
                    StrIdUsuarioA: data.StrIdUsuarioA,
                    DatFechaC: data.DatFechaC,
                    StrIdUsuarioC: data.StrIdUsuarioC,
                    IntBase: data.IntBase,
                    IntVentas: data.IntVentas,
                    IntRecaudos: data.IntRecaudos,
                    IntRetiros: data.IntRetiros,
                    IntSaldo: data.IntSaldo,
                    IntEstado: data.IntEstado,

                }];

                CodigoMovimientosCajaGlobal = data.IntIdRegistroCaja;
                $rootScope.cargarMovimientosCaja(NuevaMovimientosCaja);
                FocoRegistro(data.IntIdRegistroCaja);
                //$("#gridMovimientosCaja").dxDataGrid("instance").refresh();
                //$("#gridMovimientosCaja").dxDataGrid("instance").focus();

                MovimientosCajaIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#MovimientosCaja_IntIdRegistroCaja').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjMovimientosCaja = ({
                IntIdRegistroCaja: Datos_MovimientosCaja_IntIdRegistroCaja,
                StrIdCaja: Datos_MovimientosCaja_StrIdCaja,
                DatFechaA: Datos_MovimientosCaja_DatFechaA,
                StrIdUsuarioA: Datos_MovimientosCaja_StrIdUsuarioA,
                DatFechaC: Datos_MovimientosCaja_DatFechaC,
                StrIdUsuarioC: Datos_MovimientosCaja_StrIdUsuarioC,
                IntBase: Datos_MovimientosCaja_IntBase,
                IntVentas: Datos_MovimientosCaja_IntVentas,
                IntRecaudos: Datos_MovimientosCaja_IntRecaudos,
                IntRetiros: Datos_MovimientosCaja_IntRetiros,
                IntSaldo: Datos_MovimientosCaja_IntSaldo,
                IntEstado: Datos_MovimientosCaja_IntEstado,

            });

            SrvMovimientosCaja.Editar(ObjMovimientosCaja, CodigoMovimientosCajaGlobal).then(function (data) {
                data = data.Datos;
                var MovimientosCajaActualizada = {
                    IntIdRegistroCaja: data.IntIdRegistroCaja,
                    StrIdCaja: data.StrIdCaja,
                    DatFechaA: data.DatFechaA,
                    StrIdUsuarioA: data.StrIdUsuarioA,
                    DatFechaC: data.DatFechaC,
                    StrIdUsuarioC: data.StrIdUsuarioC,
                    IntBase: data.IntBase,
                    IntVentas: data.IntVentas,
                    IntRecaudos: data.IntRecaudos,
                    IntRetiros: data.IntRetiros,
                    IntSaldo: data.IntSaldo,
                    IntEstado: data.IntEstado,

                };

                //Si solo cambio datos de la MovimientosCaja, entonces solo hacemos update
                AlmacenMovimientosCaja.push([{
                    type: "update",
                    key: CodigoMovimientosCajaGlobal,
                    data: MovimientosCajaActualizada
                }]);

                CodigoMovimientosCajaGlobal = data.IntIdRegistroCaja;
                limpiarMovimientosCaja();
                FocoRegistro(data.IntIdRegistroCaja);
                //$("#gridMovimientosCaja").dxDataGrid("instance").refresh();
                //$("#gridMovimientosCaja").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                MovimientosCajaIrAConsulta();
            }, function (response) {
                $('#MovimientosCaja_IntIdRegistroCaja').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridMovimientosCaja").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaMovimientosCaja = function () {
        // Limpiar formulario
        limpiarMovimientosCaja();

        Proceso = "Nuevo";

        $('input[accesskey="MovimientosCaja_IntIdRegistroCaja"]').attr('id', 'MovimientosCaja_IntIdRegistroCaja');
        $('#MovimientosCaja_IntIdRegistroCaja').focus();

    }

    //Editar
    $rootScope.editarMovimientosCaja = function (data) {
        CodigoMovimientosCajaGlobal = data.IntIdRegistroCaja;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_MovimientosCaja_IntIdRegistroCaja(data.IntIdRegistroCaja, true);
        Set_MovimientosCaja_StrIdCaja(data.StrIdCaja, true);
        Set_MovimientosCaja_DatFechaA(data.DatFechaA, true);
        Set_MovimientosCaja_StrIdUsuarioA(data.StrIdUsuarioA, true);
        Set_MovimientosCaja_DatFechaC(data.DatFechaC, true);
        Set_MovimientosCaja_StrIdUsuarioC(data.StrIdUsuarioC, true);
        Set_MovimientosCaja_IntBase(data.IntBase, true);
        Set_MovimientosCaja_IntVentas(data.IntVentas, true);
        Set_MovimientosCaja_IntRecaudos(data.IntRecaudos, true);
        Set_MovimientosCaja_IntRetiros(data.IntRetiros, true);
        Set_MovimientosCaja_IntSaldo(data.IntSaldo, true);
        Set_MovimientosCaja_IntEstado(data.IntEstado, true);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="CONTROLADOR_CAMPO"]').attr('id', 'CONTROLADOR_CAMPO');
        $('#CONTROLADOR_CAMPO').focus();

    }    

    $("#BtnCancelarMovimientosCaja").dxButton({
        tabIndex: codpermiso_MovimientosCaja + '13',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            MovimientosCajaIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoMovimientosCajaGlobal != undefined && CodigoMovimientosCajaGlobal != "") {
                AlmacenMovimientosCaja.byKey(CodigoMovimientosCajaGlobal).done(function (data) {
                    MovimientosCajaIrAGestion();
                    $rootScope.editarMovimientosCaja(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

// Funciones para asignar valores a los campos
function Set_MovimientosCaja_IntIdRegistroCaja(IntIdRegistroCaja_MovimientosCaja, deshabilitado) {
    $('#txtMovimientosCaja_IntIdRegistroCaja').dxTextBox({ value: IntIdRegistroCaja_MovimientosCaja, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_MovimientosCaja_StrIdCaja(StrIdCaja_MovimientosCaja, deshabilitado) {
    $('#txtMovimientosCaja_StrIdCaja').dxTextBox({ value: StrIdCaja_MovimientosCaja, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_MovimientosCaja_DatFechaA(DatFechaA_MovimientosCaja, deshabilitado) {
    $('#txtMovimientosCaja_DatFechaA').dxTextBox({ value: DatFechaA_MovimientosCaja, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_MovimientosCaja_DatFechaC(DatFechaC_MovimientosCaja, deshabilitado) {
    $('#txtMovimientosCaja_DatFechaC').dxTextBox({ value: DatFechaC_MovimientosCaja, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_MovimientosCaja_StrIdUsuarioA(StrIdUsuarioA_MovimientosCaja, deshabilitado) {
    $('#txtMovimientosCaja_StrIdUsuarioA').dxTextBox({ value: StrIdUsuarioA_MovimientosCaja, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_MovimientosCaja_StrIdUsuarioC(StrIdUsuarioC_MovimientosCaja, deshabilitado) {
    $('#txtMovimientosCaja_StrIdUsuarioC').dxTextBox({ value: StrIdUsuarioC_MovimientosCaja, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//function Set_MovimientosCaja_IntBase(IntBase_MovimientosCaja, deshabilitado) {
//    $('#txtMovimientosCaja_IntBase').dxTextBox({ value: IntBase_MovimientosCaja, disabled: deshabilitado }).dxValidator({ validationRules: [] });
//}

//function Set_MovimientosCaja_IntVentas(IntVentas_MovimientosCaja, deshabilitado) {
//    $('#txtMovimientosCaja_IntVentas').dxTextBox({ value: IntVentas_MovimientosCaja, disabled: deshabilitado }).dxValidator({ validationRules: [] });
//}

//function Set_MovimientosCaja_IntRecaudos(IntRecaudos_MovimientosCaja, deshabilitado) {
//    $('#txtMovimientosCaja_IntRecaudos').dxTextBox({ value: IntRecaudos_MovimientosCaja, disabled: deshabilitado }).dxValidator({ validationRules: [] });
//}

//function Set_MovimientosCaja_IntRetiros(IntRetiros_MovimientosCaja, deshabilitado) {
//    $('#txtMovimientosCaja_IntRetiros').dxTextBox({ value: IntRetiros_MovimientosCaja, disabled: deshabilitado }).dxValidator({ validationRules: [] });
//}

//function Set_MovimientosCaja_IntSaldo(IntSaldo_MovimientosCaja, deshabilitado) {
//    $('#txtMovimientosCaja_IntSaldo').dxTextBox({ value: IntSaldo_MovimientosCaja, disabled: deshabilitado }).dxValidator({ validationRules: [] });
//}

//function Set_MovimientosCaja_IntEstado(IntEstado_MovimientosCaja, deshabilitado) {
//    $('#txtMovimientosCaja_IntEstado').dxTextBox({ value: IntEstado_MovimientosCaja, disabled: deshabilitado }).dxValidator({ validationRules: [] });
//}

// Mostrar lista de MovimientosCaja
function MovimientosCajaIrAConsulta() {
    $("#PnlGridMovimientosCaja").show();
    $("#PnlGestionMovimientosCaja").hide();
}

// Mostrar formulario de gestión de MovimientosCaja
function MovimientosCajaIrAGestion() {
    $("#PnlGridMovimientosCaja").hide();
    $("#PnlGestionMovimientosCaja").show();
}

*/