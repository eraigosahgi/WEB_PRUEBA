app.controller('PosConsultaProductosController', function PosConsultaProductosController($scope, $rootScope, $location, $routeParams, SrvUsuarios, SrvOpcionesPorUsuario, SrvProductos) {
    var vienedecosulta = $routeParams.ConsultaProd;
    var body_cp = document.getElementById('body_consulta_producto');
    var contenedor_ppal_cp = document.getElementById('cont_ppal_consulta_prod');

    if (vienedecosulta) {
        $rootScope.ListaTabsMenu('2640213', 'Punto de Venta', 'PuntoDeVenta', true);
        $('#consultaprod_encabezado').show()
        body_cp.style.minHeight = 'calc(100vh - 80px)';
        body_cp.style.padding = '15px';
    } else {
        $('#consultaprod_encabezado').hide()
        body_cp.style.minHeight = 'auto';
        body_cp.style.padding = '0px';
    }

    SrvUsuarios.ObtenerUsuarioCP().then(function (resp_user) {

        var data_usuario = resp_user[0];
        
        if (vienedecosulta) {
            var elementoHtml = document.documentElement;
            PantallaCompleta_ConsultaProd(elementoHtml)
        } else {
            $("#divpanelmaster").show();
            $("#TabsMenu .dx-tabpanel-tabs").show();
            $(".navbar.navbar-expand-md.navbar-light").show();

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
        }

        $rootScope.LimpiarConsultaProducto = function () {
            $("#txtCodigo_ConsultaProductos").dxTextBox({ value: "" });
            $('#ImagenProd_ConsultaProductos').removeAttr("src");
            if (esSVGTexto(img_placeholder)) {
                $("#ImagenProd_ConsultaProductos").attr("src", img_placeholder);
            } else {
                $('#ImagenProd_ConsultaProductos').attr("src", "data:image/png;base64, " + img_placeholder);
            }

            $("#lblNombre_ConsultaProductos").text("---");
            $("#lblCodigo_ConsultaProductos").text("Código: ---");
            $("#lblLinea_ConsultaProductos").text("Línea: ---");

            $("#lblPrecio_ConsultaProductos").text("---");
            $("#lblExistencia_ConsultaProductos").text("---");

            $('#GridBodegas_ConsultaProductos').dxDataGrid({ dataSource: [] });

            try {
                $("#txtCodigo_ConsultaProductos").dxTextBox("instance").focus();
            } catch (e) {

            }
        }

        var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
        sessionStorage.removeItem("Token_add");

        var datos_empresa = JSON.parse(sessionStorage.getItem("ListadoEmpresas"));

        var img_placeholder = ""

        if (datos_empresa != undefined || datos_empresa != null) {

            for (var i = 0; i < datos_empresa.length; i++) {
                if (datos_empresa[i].IntIdEmpresa == datos_usuario[0].IntEmpresaAd) {
                    if (datos_empresa[i].Logo != null) {
                        img_placeholder = datos_empresa[i].Logo;
                    } else {
                        img_placeholder =
                            'data:image/svg+xml;utf8,' + encodeURIComponent(`
                                <svg xmlns="http://www.w3.org/2000/svg" width="360" height="360" viewBox="0 0 360 360">
                                  <defs>
                                    <linearGradient id="g" x1="0" y1="0" x2="1" y2="1">
                                      <stop offset="0" stop-color="#f3f4f6"/>
                                      <stop offset="1" stop-color="#e5e7eb"/>
                                    </linearGradient>
                                  </defs>
          
                                  <!-- fondo -->
                                  <rect width="360" height="360" rx="16" fill="url(#g)"/>

                                  <!-- marco / icono -->
                                  <g stroke="#9aa0a6" fill="none" stroke-width="4">
                                    <!-- marco interior centrado -->
                                    <rect x="30" y="50" width="300" height="200" rx="16"/>

                                    <!-- sol -->
                                    <circle cx="110" cy="110" r="25"/>

                                    <!-- montañas (ajustadas) -->
                                    <path d="M40,230 L130,180 L210,240 L320,200"/>
                                  </g>
                                </svg>
                            `);
                    }
                    break;
                }
            }
        }

        var Datos_Codigo_Producto_cp = '';

        var Datos_Supervisor_Pass_cp = '',
            Datos_Supervisor_Pass_cp = '';

        var GrupoValidarLoginSupervisor_cp = "GrupoValidarLoginSupervisor_cp";

        $("#GrupoValidarLoginSupervisor_cp").dxValidationSummary({
            validationGroup: GrupoValidarLoginSupervisor_cp
        });

        $rootScope.LimpiarConsultaProducto();

        $("#txtCodigo_ConsultaProductos").dxTextBox({
            placeholder: "Código / Alterno / EAN",
            onValueChanged: function (e) {
                Datos_Codigo_Producto_cp = e.value;
            },
            onKeyDown: function (data) {
                if (data.event.key == "Enter") {
                    setTimeout(function () {
                        ConsultarProducto($("#txtCodigo_ConsultaProductos").dxTextBox('instance').option('value'))
                    }, 100);
                }
            }
        });

        $("#BtnConsultar_ConsultaProductos").dxButton({
            icon: 'search',
            text: "",
            type: "default",
            elementAttr: { class: "btniconsearch" },
            onClick: function (e) {
                ConsultarProducto(Datos_Codigo_Producto_cp)
            }
        });

        $("#BtnSalirAdmin_ConsultaProductos").dxButton({
            icon: "fas fa-sign-out-alt",
            text: "",
            type: "default",
            onClick: function (e) {
                imagen_de_carga = false;
                sessionStorage.removeItem("Token_add");
                SrvOpcionesPorUsuario.ConsultarPorCodigo('2640216').then(function (resp) {
                    imagen_de_carga = true;
                    var modal_permisosUsuario = resp;
                    // Validar si se obtuvieron permisos del usuario
                    if (modal_permisosUsuario && modal_permisosUsuario.length > 0) {
                        // Validar si el usuario tiene permisos de consulta Estado Caja
                        if (modal_permisosUsuario[0].Gestion == true) {
                            cerrarModal("modal_supervisor_cp")
                            SalirVista_ConsultaProd();
                        } else {
                            AbrirModalSupervisor_cp();
                        }
                    }
                });
            }
        });

        $('#GridBodegas_ConsultaProductos').dxDataGrid({
            height: 210,
            dataSource: [],
            paging: {
                pageSize: 10000,
            },
            visible: (data_usuario.IntMuestraBodegaPv != 0) ? true : false,
            remoteOperations: true,
            rowAlternationEnabled: true,
            showBorders: false,
            columns: [
                {
                    dataField: 'IntBodega',
                    caption: 'Bodega',
                },
                {
                    dataField: 'Bodega',
                    caption: 'Descripción',
                },
                {
                    dataField: 'CantidadFinal',
                    caption: 'Cantidad',
                    visible: (data_usuario.IntMuestraBodegaPv == 2) ? true : false,
                    dataType: 'number',
                    calculateDisplayValue: (row) => {
                        const v = row.CantidadFinal;
                        if (v == null || v <= 0) return 'Sin Existencia';
                        return FormatoHgi.monto(v, ptro_gen_valor_decimales);
                    },
                },
            ],
        });

        let limpiarTimerId = null;
        function programarLimpieza() {
            if (limpiarTimerId !== null) {
                clearTimeout(limpiarTimerId);
                limpiarTimerId = null;
            }
            limpiarTimerId = setTimeout(() => {
                $rootScope.LimpiarConsultaProducto();
                limpiarTimerId = null;
            }, (data_usuario.IntTiempoVistaConsultaPv * 1000));
        }

        function ConsultarProducto(codigo_producto) {

            if (limpiarTimerId !== null) {
                clearTimeout(limpiarTimerId);
                limpiarTimerId = null;
            }

            var cod_prod = codigo_producto;
            $("#txtCodigo_ConsultaProductos").dxTextBox({ value: "" });
            $('#GridBodegas_ConsultaProductos').dxDataGrid({ dataSource: [] });

            if (cod_prod != null && cod_prod != '' && cod_prod != undefined) {
                imagen_de_carga = false;
                SrvProductos.ConsultaProductosGeneral(cod_prod, data_usuario.IntMuestraImagenPv, data_usuario.IntMuestraExistenciaTotalPv, data_usuario.IntMuestraBodegaPv, data_usuario.IntListaPrecioPv).then(function (resp) {
                    imagen_de_carga = true;
                    if (resp && resp.dt_producto.length != 0) {
                        var datos_prod = resp.dt_producto[0];

                        $('#GridBodegas_ConsultaProductos').dxDataGrid({ dataSource: resp.dt_saldos_bodega });

                        $("#lblNombre_ConsultaProductos").text(datos_prod.StrDescripcion);
                        $("#lblCodigo_ConsultaProductos").text("Código: " + datos_prod.StrIdProducto);
                        $("#lblLinea_ConsultaProductos").text("Línea: " + datos_prod.StrLinea);

                        if (data_usuario.IntMuestraListaPrPv == 1) {
                            $("#lblPrecio_ConsultaProductos").text(FormatoHgi.monto(datos_prod.PrecioLista, ptro_gen_valor_decimales));
                        } else {
                            $("#lblPrecio_ConsultaProductos").text("No disponible");
                        }

                        if (data_usuario.IntMuestraExistenciaTotalPv == 1) {
                            if (resp.cantidad_total <= 0) {
                                $("#lblExistencia_ConsultaProductos").text("Sin existencia");
                            } else {
                                $("#lblExistencia_ConsultaProductos").text(FormatoHgi.monto(resp.cantidad_total, ptro_gen_cantidad_decimales));
                            }
                        } else {
                            $("#lblExistencia_ConsultaProductos").text("No disponible");
                        }


                        $('#ImagenPresentacion_Producto').removeAttr("src");

                        if (data_usuario.IntMuestraImagenPv == 1) {
                            if (resp.imagen_prod != undefined && resp.imagen_prod != "") {
                                $('#ImagenProd_ConsultaProductos').attr("src", "data:image/png;base64, " + resp.imagen_prod);
                            } else {
                                if (esSVGTexto(img_placeholder)) {
                                    $("#ImagenProd_ConsultaProductos").attr("src", img_placeholder);
                                } else {
                                    $('#ImagenProd_ConsultaProductos').attr("src", "data:image/png;base64, " + img_placeholder);
                                }

                            }
                        } else {
                            if (esSVGTexto(img_placeholder)) {
                                $("#ImagenProd_ConsultaProductos").attr("src", img_placeholder);
                            } else {
                                $('#ImagenProd_ConsultaProductos').attr("src", "data:image/png;base64, " + img_placeholder);
                            }
                        }

                        programarLimpieza();

                    } else {
                        $rootScope.LimpiarConsultaProducto();
                        DevExpress.ui.notify("Producto no existe", 'warning', 3000);

                    }
                })
            }
        }
        function esSVGTexto(v) {
            const s = v.trim().toLowerCase();;

            if (s.includes("data:image/svg+xml")) {
                return true;
            } else {
                return false;
            }
        }

        function AbrirModalSupervisor_cp() {
            abrirModalNew('modal_supervisor_cp')

            LimpiarCamposSupervisor_cp();

            $("#Btn_Supervisor_Aceptar_cp").dxButton({
                icon: "check",
                text: "Ingresar",
                type: "success",
                tabIndex: 264021603,
                validationGroup: GrupoValidarLoginSupervisor_cp,
                onClick: function (e) {
                    // Usuario supervisor
                    $("#ConsultaProductos_Supervisor_User").dxTextBox({}).dxValidator({
                        validationGroup: GrupoValidarLoginSupervisor_cp,
                        validationRules: [{
                            type: "required",
                            message: "Usuario supervisor requerido."
                        }]
                    });
                    // Pass supervisor
                    $('#ConsultaProductos_Supervisor_Pass').dxTextBox({}).dxValidator({
                        validationGroup: GrupoValidarLoginSupervisor_cp,
                        validationRules: [{
                            type: "required",
                            message: "Contraseña requerida."
                        }]
                    });

                    var result = e.validationGroup.validate();
                    if (result.isValid) {

                        if (Datos_Supervisor_User_cp.toLowerCase().trim() != datos_usuario[0].StrIdUsuario.toLowerCase().trim()) {
                            imagen_de_carga = false;
                            SrvUsuarios.CambioSupervisor(Datos_Supervisor_User_cp, Datos_Supervisor_Pass_cp).then(function (res) {
                                sessionStorage.setItem("Token_add", res.JwtToken);
                                imagen_de_carga = false;
                                SrvOpcionesPorUsuario.ConsultarPorCodigo('2640216').then(function (resp) {
                                    imagen_de_carga = true;
                                    var modal_permisosUsuario = resp;
                                    // Validar si se obtuvieron permisos del usuario
                                    if (modal_permisosUsuario && modal_permisosUsuario.length > 0) {
                                        // Validar si el nuevo usuario tiene permisos de edicion
                                        if (modal_permisosUsuario[0].Gestion == true) {
                                            cerrarModal("modal_supervisor_cp")
                                            SalirVista_ConsultaProd();
                                        } else {
                                            cerrarModal("modal_supervisor_cp")
                                            LoadSwalBasic('warning', 'Notificacion', "El usuario no tiene permisos para esta ejecución.", 'btn btn-warning', 'Aceptar');
                                            sessionStorage.removeItem("Token_add");
                                        }
                                    }
                                });
                            })
                        } else {
                            LimpiarCamposSupervisor_cp();
                            LoadSwalBasic('warning', 'Notificacion', "Usuario actual sin permisos, favor ingresar un usuario con permisos", 'btn btn-warning', 'Aceptar');
                        }
                    }
                }
            })
        }

        //** Campo modal supervisor **/
        $("#ConsultaProductos_Supervisor_User").dxTextBox({
            label: "Supervisor",
            tabIndex: 264021601,
            onValueChanged: function (data) {
                Datos_Supervisor_User_cp = data.value;
                // Validar campo
                $("#ConsultaProductos_Supervisor_User").dxValidator({
                    validationGroup: GrupoValidarLoginSupervisor_cp,
                    validationRules: [{
                        type: "required",
                        message: "Usuario supervisor requerido."
                    }]
                });
            }
        }).dxValidator({
            validationGroup: GrupoValidarLoginSupervisor_cp,
            validationRules: [{
                type: "required",
                message: "Usuario supervisor requerido."
            }]
        });

        $("#ConsultaProductos_Supervisor_Pass").dxTextBox({
            label: "Contraseña",
            tabIndex: 264021602,
            mode: 'password',
            onValueChanged: function (data) {
                Datos_Supervisor_Pass_cp = data.value;
                // Validar campo
                $("#ConsultaProductos_Supervisor_Pass").dxValidator({
                    validationGroup: GrupoValidarLoginSupervisor_cp,
                    validationRules: [{
                        type: "required",
                        message: "Contraseña requerida."
                    }]
                });
            }
        }).dxValidator({
            validationGroup: GrupoValidarLoginSupervisor_cp,
            validationRules: [{
                type: "required",
                message: "Contraseña requerida."
            }]
        });

        $("#Btn_Supervisor_Cancelar_cp").dxButton({
            icon: "close",
            text: "Cancelar",
            type: "normal",
            tabIndex: 264021604,
            onClick: function (e) {
                LimpiarCamposSupervisor_cp();
                cerrarModal("modal_supervisor_cp")
            }
        })

        $("#Btn_Supervisor_Aceptar_cp").dxButton({
            icon: "check",
            text: "Ingresar",
            type: "success",
            tabIndex: 264021603,
            validationGroup: GrupoValidarLoginSupervisor_cp,
        })

        var LimpiarCamposSupervisor_cp = function () {
            sessionStorage.removeItem("Token_add");

            $("#ConsultaProductos_Supervisor_User").dxTextBox({ value: '' }).dxValidator({ validationRules: [] });
            $("#ConsultaProductos_Supervisor_Pass").dxTextBox({ value: '' }).dxValidator({ validationRules: [] });
            $("#ConsultaProductos_Supervisor_User").dxTextBox("instance").focus();

            Datos_Supervisor_User_cp = '';
            Datos_Supervisor_Pass_cp = '';
        }

        $("#cont_ppal_consulta_prod").on("keydown", function (e) {
            if (e.which === 27) {
                e.preventDefault();
                if ($("#modal_supervisor_cp").is(":visible")) {
                    LimpiarCamposSupervisor_cp()
                    cerrarModal("modal_supervisor_cp")
                }
            }
        });

        function PantallaCompleta_ConsultaProd(elementoHtml) {


            // Abrir pantalla completa
            if (elementoHtml.requestFullscreen) {
                elementoHtml.requestFullscreen();
            } else if (elementoHtml.webkitRequestFullscreen) { /* Safari */
                elementoHtml.webkitRequestFullscreen();
            } else if (elementoHtml.msRequestFullscreen) { /* IE11 */
                elementoHtml.msRequestFullscreen();
            }

            // Ocultar topbar
            $("#divpanelmaster").hide();

            //Ocultar tabs
            $("#TabsMenu .dx-tabpanel-tabs").hide();

            // Ocultar menú de navegación
            $(".navbar.navbar-expand-md.navbar-light").hide();

            sessionStorage.removeItem("Token_add");
        }

        function SalirVista_ConsultaProd() {

            $("#divpanelmaster").show();
            $("#TabsMenu .dx-tabpanel-tabs").show();
            $(".navbar.navbar-expand-md.navbar-light").show();

            $('#TabsMenu .dx-item.dx-tab.dx-tab-selected .dx-icon-close').click();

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
        }
    })
});
