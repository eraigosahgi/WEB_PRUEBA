
var GrupoValidarRegistroGestion = "GrupoValidarRegistroGestion";

var app = angular.module("app_registro", ["AppSrvComboTabla", "AppSrvTerceros"]);
app.controller('GestionRegistroController', function GestionRegistroController($scope, $http, $rootScope, $location, SrvComboTabla, SrvTerceros) {

    //******Produccion
    sessionStorage.setItem("RutaServicios", "https://srvmigracion.happgi.com:8109/HAPPGI_REPORTES_AYUDA/"); //Servicio Crea Base de datos
    sessionStorage.setItem("RutaServiciosIPCliente", "https://srvmigracion.happgi.com:8109/"); //Servicio generico para todos los clientes de happgi

    var url_pagina_web_happgi = "https://happgi.com/";
    var url_aplicacion_web_happgi = "https://mi.happgi.com/";
    var url_servicio_portal_registro = "https://srvregistro.hgi.com.co/"; //Url Del servicio de registro
    //************************************
    //*****Pruebas
    //sessionStorage.setItem("RutaServicios", "http://localhost:60000/"); //Servicio Crea Base de datos
    ///sessionStorage.setItem("RutaServiciosIPCliente", "http://localhost:60000/"); //Servicio generico para todos los clientes de happgi

    //var url_pagina_web_happgi = "https://pruebas.happgi.com/";
    //var url_aplicacion_web_happgi = "http://localhost:53538/";
    //var url_servicio_portal_registro = "http://localhost:60002/"; //Url Del servicio de registro
    //***********************************



    let planesSuscripcion;
    let lista_planes = [];

    // Obtener detalle consumo documentos plan con AJAX
    $.ajax({
        url: url_aplicacion_web_happgi + '/api/planes/consultar',
        dataType: 'JSON',
        async: false,
        success: function (planes) {
            // Validar que se haga obtenido datos desde servicio
            if (planes) {
                lista_planes = planes;
                planesSuscripcion = planes;
            }





            $scope.IdRegistro = "";

            var id_pago = ObtenerParametroGet("ref_pagohgi");

            if (id_pago != undefined && id_pago != null && id_pago != "") {
                //Indica que el los datos contenidos en el tab, ya fueron finalizados

                $("#tab_registro_1").removeClass("bg-light active");
                $("#tab_registro_1").addClass("bg-success");
                $("#tab_content_registro_1").removeClass("active");
                $("#icon_registro_1").removeClass("icon-pencil");
                $("#icon_registro_1").addClass("icon-checkmark4");

                $("#tab_registro_2").removeClass("bg-light active");
                $("#tab_registro_2").addClass("bg-success");
                $("#tab_content_registro_2").removeClass("active");
                $("#icon_registro_2").removeClass("icon-clipboard6");
                $("#icon_registro_2").addClass("icon-checkmark4");

                $("#tab_registro_3").removeClass("bg-light active");
                $("#tab_registro_3").addClass("bg-success");
                $("#tab_content_registro_3").removeClass("active");
                $("#icon_registro_3").removeClass("icon-credit-card");
                $("#icon_registro_3").addClass("icon-checkmark4");

                //Activa el siguiente Tab
                $("#tab_registro_4").removeClass("bg-light");
                $("#tab_registro_4").addClass("bg-success");
                $("#icon_registro_4").addClass("icon-checkmark4");
                $("#tab_content_registro_4").addClass("active");
                $("#tab_registro_4").click();

                $("#BtnIrAutenticacion").dxButton({
                    icon: "user",
                    text: "Autenticarme",
                    type: "success",
                    onClick: function (e) {
                        window.location.assign(url_aplicacion_web_happgi + "/Views/Pages/Login/Autenticacion.html");
                    }
                });

                $http({ url: url_aplicacion_web_happgi + '/api/HgipayConsultarPago?payment_identifier=' + id_pago, method: 'Get' }).then(function (datos) {
                    if (datos.data.Estado == "0") {
                        $('#LblMensajeRegistro').text("Tu pago ha sido APROBADO, muy pronto recibirás un correo electrónico con los datos para comenzar a disfrutar de nuestros beneficios.");
                        $("#BtnIrAutenticacion").show();
                        fbq('track', 'Purchase', { value: datos.data.Valor, currency: 'COP' });
                        window.location.assign(url_pagina_web_happgi + "/gracias-compra-happgi");
                    }
                    else if (datos.data.Estado == "1") {
                        $("#DivEstadoProceso").removeClass("alert-success");
                        $("#DivEstadoProceso").addClass("alert-danger");
                        $('#LblMensajeRegistro').text("Tu pago ha sido RECHAZADO, por favor intenta nuevamente.");

                        $("#BtnIrAutenticacion").dxButton({
                            icon: "menu",
                            text: "Registro",
                            type: "default",
                            onClick: function (e) {
                                window.location.assign('Registro.html');
                            }
                        });
                    }
                    else if (datos.data.Estado == "3") {
                        $("#DivEstadoProceso").removeClass("alert-success");
                        $("#DivEstadoProceso").addClass("alert-danger");
                        $('#LblMensajeRegistro').text("Tu pago ha sido FÁLLIDO, por favor intenta nuevamente.");

                        $("#BtnIrAutenticacion").dxButton({
                            icon: "menu",
                            text: "Registro",
                            type: "default",
                            onClick: function (e) {
                                window.location.assign('Registro.html');
                            }
                        });
                    }
                    else {
                        $("#DivEstadoProceso").removeClass("alert-success");
                        $("#DivEstadoProceso").addClass("alert-warning");
                        $('#LblMensajeRegistro').text("Tu pago se encuentra en proceso de verificación.");
                        $("#BtnIrAutenticacion").hide();
                    }
                });

            } else {
                CargarFormularios();
            }

            function CargarFormularios() {

                //FORMULARIO DATOS CLIENTE
                $("#summary_Registros").dxValidationSummary({ validationGroup: GrupoValidarRegistroGestion });

                $("#txtRegistro_Identificacion").dxTextBox({
                    tabIndex: 1,
                    name: "controltxtRegistro_Identificacion",
                    onValueChanged: function (data) {
                        $("#txtRegistro_DV").dxTextBox({ disabled: false });
                        Datos_Registro_Identificacion = data.value;
                        ConsultarCliente(Datos_Registro_Identificacion);
                    }
                }).dxValidator({
                    validationGroup: GrupoValidarRegistroGestion,
                    validationRules: [{
                        type: "required",
                        message: "La identificación es requerida."
                    }]
                });

                $("#txtRegistro_DV").dxTextBox({
                    tabIndex: 2,
                    name: "controltxtRegistro_DV"
                }).dxValidator({
                    validationGroup: GrupoValidarRegistroGestion,
                    validationRules: [{
                        type: "required",
                        message: "El dígito de verificación es requerido."
                    }]
                });

                $('#txtRegistro_Tipo_Id').dxSelectBox({
                    tabIndex: 3,
                    placeholder: 'Seleccione el tipo de identificación',
                    dataSource: tipos_identificacion,
                    displayExpr: 'Descripcion',
                    valueExpr: 'Codigo',
                    searchEnabled: true,
                }).dxValidator({
                    validationGroup: GrupoValidarRegistroGestion,
                    validationRules: [{
                        type: "required",
                        message: "El tipo de identificación es requerido."
                    }]
                });

                $('#txtRegistro_Tipo_Persona').dxSelectBox({
                    tabIndex: 4,
                    placeholder: 'Seleccione el tipo de persona',
                    dataSource: tipos_persona,
                    displayExpr: 'Descripcion',
                    valueExpr: 'Codigo',
                    searchEnabled: true,
                }).dxValidator({
                    validationGroup: GrupoValidarRegistroGestion,
                    validationRules: [{
                        type: "required",
                        message: "El tipo de persona es requerido."
                    }]
                });

                $("#txtRegistro_Razon_Social").dxTextBox({
                    tabIndex: 5,
                    name: "controltxtRegistro_Razon_Social",
                    onValueChanged: function (data) {
                        Datos_Registro_Razon_Social = data.value;
                    }
                }).dxValidator({
                    validationGroup: GrupoValidarRegistroGestion,
                    validationRules: [{
                        type: "required",
                        message: "El nombre o razón social es requerido."
                    }]
                });

                $("#txtRegistro_Telefono").dxTextBox({
                    tabIndex: 6,
                    name: "controltxtRegistro_Telefono",
                    onValueChanged: function (data) {
                        Datos_Registro_StrTelefono = data.value;
                    }
                }).dxValidator({
                    validationGroup: GrupoValidarRegistroGestion,
                    validationRules: [{
                        type: "required",
                        message: "El teléfono es requerido."
                    }]
                });

                $("#txtRegistro_Direccion").dxTextBox({
                    tabIndex: 7,
                    name: "controltxtRegistro_Direccion",
                    onValueChanged: function (data) {
                        Datos_Registro_Direccion = data.value;
                    }
                }).dxValidator({
                    validationGroup: GrupoValidarRegistroGestion,
                    validationRules: [{
                        type: "required",
                        message: "La dirección es requerida."
                    },
					 {
					     type: 'stringLength',
					     max: 50,
					     message: 'La dirección no puede contener mas de 50 caracteres',
					 }]
                });

                $("#txtRegistro_Email").dxTextBox({
                    tabIndex: 8,
                    name: "controltxtRegistro_Email",
                    onValueChanged: function (data) {
                        Datos_Registro_Email = data.value;
                    }
                }).dxValidator({
                    validationGroup: GrupoValidarRegistroGestion,
                    validationRules: [{
                        type: "required",
                        message: "El E-mail es requerido."
                    }]
                });

                //Botón guardar
                $("#BtnContinuarRegistroDatos").dxButton({
                    tabIndex: 9,
                    icon: 'arrowright',
                    text: "Continuar",
                    type: "default",
                    validationGroup: GrupoValidarRegistroGestion,
                    onClick: function (e) {
                        var result = e.validationGroup.validate();
                        if (result.isValid) {
                            //Indica que el los datos contenidos en el tab, ya fueron finalizados
                            $("#tab_registro_1").removeClass("bg-light active");
                            $("#tab_registro_1").addClass("bg-success");
                            $("#tab_content_registro_1").removeClass("active");
                            $("#icon_registro_1").removeClass("icon-pencil");
                            $("#icon_registro_1").addClass("icon-checkmark4");

                            //Activa el siguiente Tab
                            $("#tab_registro_2").addClass("active");
                            $("#tab_content_registro_2").addClass("active");
                            $("#tab_registro_2").click();
                            //Registra el pixel de facebook
                            fbq('track', 'AddPaymentInfo');
                        }
                    }
                });

                $("#BtnCancelarRegistro").dxButton({
                    tabIndex: 10,
                    icon: "close",
                    text: "Cancelar",
                    type: "normal",
                    onClick: function (e) {
                        //window.location.assign("https://www.happgi.com/");
                        history.back();
                    }
                });

                function ConsultarCliente(empresa) {
                    $('#wait').show();
                    $.ajax({
                        url: url_aplicacion_web_happgi + '/Api/Licenciamiento/ValidacionLicencia?identificacion_empresa=' + empresa + '&eliminar_archivo=true',
                        type: 'GET',
                        success: function (resp) {
                            $('#wait').hide();
                            if (resp) {
                                if (resp.Notificacion.Mensaje != "No se encontró la licencia de uso del producto.") {
                                    if (resp.InfoServidor != null) {
                                        if (resp.InfoServidor.BaseDatos != "" && resp.InfoServidor.BaseDatos != null && resp.InfoServidor.BaseDatos != undefined) {
                                            $("#BtnContinuarRegistroDatos").dxButton({ disabled: true });
                                            LoadSwalBasic('error', 'Notificación', 'Cliente ya posee la base de datos ' + resp.InfoServidor.BaseDatos, 'btn btn-danger', 'Aceptar');
                                            Limpiar();
                                        }
                                    }
                                } else {
                                    $http({ url: sessionStorage.getItem("RutaServicios") + '/api/Terceros/CalcularDvSinAutenticacion?codigo_identificacion=' + Datos_Registro_Identificacion, method: 'Get' }).then(function (datos) {
                                        $("#txtRegistro_DV").dxTextBox({ value: datos.data.dv, disabled: true });
                                    });

                                    $("#BtnContinuarRegistroDatos").dxButton({ disabled: false });
                                }
                            }

                        }, error: function (request, status, error) {
                            $('#wait').hide();
                            LoadSwalBasic('error', 'Notificación', request.responseJSON, 'btn btn-danger', 'Aceptar');
                        }
                    });
                }

                function Limpiar() {
                    $("#txtRegistro_Razon_Social").dxTextBox({ value: '' });
                    $("#txtRegistro_Tipo_Id").dxSelectBox({ value: '' });
                    $("#txtRegistro_Email").dxTextBox({ value: '' });
                    $("#txtRegistro_Direccion").dxTextBox({ value: '' });
                    $("#txtRegistro_Telefono").dxTextBox({ value: '' });
                    $("#txtRegistro_DV").dxTextBox({ value: '' });
                    $('#txtRegistro_Tipo_Persona').dxSelectBox({ value: '' });
                    $("#BtnContinuarRegistroDatos").dxButton({ disabled: true });
                }






                //FORMULARIO DATOS PLAN
                $('#listaPlanes').dxLookup({
                    searchExpr: ['nombrePlan'],
                    valueExpr: 'idPlan',
                    displayExpr: 'nombrePlan',
                    showPopupTitle: false,
                    placeholder: "Seleccionar plan",
                    useNativeScrolling: true,
                    cancelButtonText: "Cerrar",
                    items: planesSuscripcion,
                    dropDownOptions: {
                        hideOnOutsideClick: true,
                        showTitle: true,
                    },
                    onValueChanged: function (e) {

                        var plan_seleccionado = {};
                        for (var i = 0; i < planesSuscripcion.length; i++) {
                            if (e.value == planesSuscripcion[i].idPlan) {
                                plan_seleccionado = planesSuscripcion[i];
                                break;
                            }
                        }

                        $('#modulosPlan').dxList({
                            dataSource: new DevExpress.data.DataSource({
                                store: new DevExpress.data.ArrayStore({
                                    key: 'AplicacionCodigo',
                                    data: plan_seleccionado.modulosPlan.detallesModulo,
                                }),
                            }),
                            selectedItemKeys: null,
                            keyExpr: 'AplicacionCodigo',
                            displayExpr: 'AplicacionDescripcion',
                            selectAllText: 'Todos',
                            showSelectionControls: true,
                            selectionMode: 'multiple',
                            itemTemplate(data) {
                                return $("<label style='margin-bottom: 0 !important;'>" + data.AplicacionDescripcion + "</label>").append($());
                            },
                            onSelectionChanged() {
                                CargarValoresPlan(plan_seleccionado);
                            },
                        });

                        $('#cantUsuariosPlan').dxNumberBox({
                            value: plan_seleccionado.usuariosPlan.numUsuarios,
                            readOnly: (plan_seleccionado.usuariosPlan.permiteAddUsuario) ? false : true,
                            showSpinButtons: true,
                            min: plan_seleccionado.usuariosPlan.numUsuarios,
                            onValueChanged: function (e) {
                                CargarValoresPlan(plan_seleccionado);
                            }
                        });

                        $("#lblcantidadDocumentos").text(plan_seleccionado.numDocumentos);

                        CargarValoresPlan(plan_seleccionado);

                    },
                });

                $("#BtnContinuarRegistroPlan").dxButton({
                    icon: 'arrowright',
                    text: "Continuar",
                    type: "default",
                    validationGroup: GrupoValidarRegistroGestion,
                    onClick: function (e) {
                        var result = e.validationGroup.validate();
                        if (result.isValid) {
                            FinalizarSeleccionPlan();
                            fbq('track', 'CustomizeProduct');
                        }
                    }
                });

                $("#BtnAtrasRegistroPlan").dxButton({
                    icon: "arrowleft",
                    text: "",
                    type: "normal",
                    onClick: function (e) {
                        //Indica que el los datos contenidos en el tab, ya fueron finalizados
                        $("#tab_registro_2").removeClass("bg-success active");
                        $("#tab_registro_2").addClass("bg-light");
                        $("#tab_content_registro_2").removeClass("active");
                        $("#icon_registro_2").removeClass("icon-checkmark4");
                        $("#icon_registro_2").addClass("icon-clipboard6");

                        //Activa el siguiente Tab
                        $("#tab_registro_1").addClass("bg-light active");
                        $("#tab_content_registro_1").addClass("active");
                        $("#tab_registro_1").click();
                    }
                });

                var code = ObtenerParametroGet("code");

                if (code == undefined || code == null || code == "")
                    code = planesSuscripcion[0].idPlan;

                $("#listaPlanes").dxLookup("instance").option('value', code);

                function CargarValoresPlan(datos_plan) {

                    var modulos_contratados = $('#modulosPlan').dxList("instance").option().selectedItems,
                        usuarios_contratados = $('#cantUsuariosPlan').dxNumberBox("instance").option().value;

                    var precio_plan = datos_plan.valorPlan * meses_vigencia_plan;
                    $('#LblPlanPrecio').text("$ " + FormatoHgi.monto(precio_plan));

                    var total_plan = precio_plan;
                    $('#LblPlanTotal').text("$ " + FormatoHgi.monto(total_plan));

                    var precio_usuarios = 0;

                    if (datos_plan.usuariosPlan.valorUsuarioAdd > 0) {
                        precio_usuarios = datos_plan.usuariosPlan.valorUsuarioAdd * meses_vigencia_plan;
                    }

                    $('#LblUsuariosPrecio').text("$ " + FormatoHgi.monto(precio_usuarios));

                    var total_usuarios = precio_usuarios * (usuarios_contratados - datos_plan.usuariosPlan.numUsuarios);
                    $('#LblUsuariosTotal').text("$ " + FormatoHgi.monto(total_usuarios));

                    var precios_modulos = [], valor_modulos = 0;
                    var modulos_plan = datos_plan.modulosPlan.detallesModulo;
                    for (var i = 0; i < modulos_plan.length; i++) {

                        var valor_item_existe = 0;

                        if (modulos_contratados.length > 1) {
                            var modulos = modulos_contratados;
                            for (var e = 1; e < modulos.length; e++) {
                                valor_item_existe = 0;
                                if (modulos_plan[i].AplicacionCodigo == modulos[e].AplicacionCodigo) {
                                    valor_item_existe = modulos_plan[i].valorModuloAdd * meses_vigencia_plan;
                                    valor_modulos += valor_item_existe;
                                    break;
                                }
                            }
                        }

                        precios_item = {
                            CodigoApp: modulos_plan[i].AplicacionCodigo,
                            ModuloPrecio: "$ " + FormatoHgi.monto(modulos_plan[i].valorModuloAdd * meses_vigencia_plan),
                            ModuloTotal: "$ " + FormatoHgi.monto(valor_item_existe),
                        };

                        precios_modulos.push(precios_item);
                    }

                    $scope.ListaModulosPrecio = precios_modulos;
                    $scope.ListaModulosTotal = precios_modulos;

                    if (!$scope.$$phase)
                        $scope.$apply();

                    var valor_plan = total_plan + valor_modulos + total_usuarios;
                    $('#LblPlanValorTotal').text("$ " + FormatoHgi.monto(valor_plan));

                    try {
                        $('#LblRegistroConfirmarValor').text("$ " + FormatoHgi.monto(valor_plan));
                    } catch (e) {
                    }

                    return valor_plan;
                }

                function FinalizarSeleccionPlan() {
                    var continua_proceso = true;
                    var modulos = $('#modulosPlan').dxList("instance").option().selectedItemKeys;

                    if (modulos == null || modulos.length == 0) {
                        continua_proceso = false;
                        LoadSwalBasic('error', 'Notificación', 'Debes seleccionar al menos un módulo.', 'btn btn-danger', 'Aceptar');
                    } else if (modulos.length == 1) {
                        if (modulos[0] == "24") {
                            continua_proceso = false;
                            LoadSwalBasic('error', 'Notificación', 'Para incluir el módulo Contabilidad, debes seleccionar también el módulo Nómina Electrónica o Facturación Electrónica.', 'btn btn-danger', 'Aceptar');
                        }
                    }

                    if (continua_proceso) {
                        //Indica que el los datos contenidos en el tab, ya fueron finalizados
                        $("#tab_registro_2").removeClass("bg-light active");
                        $("#tab_registro_2").addClass("bg-success");
                        $("#tab_content_registro_2").removeClass("active");
                        $("#icon_registro_2").removeClass("icon-clipboard6");
                        $("#icon_registro_2").addClass("icon-checkmark4");

                        //Activa el siguiente Tab
                        $("#tab_registro_3").addClass("active");
                        $("#tab_content_registro_3").addClass("active");
                        $("#tab_registro_3").click();

                        CargarResumenRegistro();
                    }
                }

                //FORMULARIO CONFIRMACIÓN
                function CargarResumenRegistro() {
                    //DATOS CLIENTE
                    $('#LblRegistroConfirmarId').text($('#txtRegistro_Tipo_Id').dxSelectBox("instance").option().value + " " + Datos_Registro_Identificacion + "-" + $('#txtRegistro_DV').dxTextBox("instance").option().value);
                    $('#LblRegistroConfirmarNombre').text(Datos_Registro_Razon_Social);
                    $('#LblRegistroConfirmarTipoP').text($('#txtRegistro_Tipo_Persona').dxSelectBox("instance").option().text);
                    $('#LblRegistroConfirmarDireccion').text(Datos_Registro_Direccion);
                    $('#LblRegistroConfirmarTel').text(Datos_Registro_StrTelefono);
                    $('#LblRegistroConfirmarMail').text(Datos_Registro_Email);

                    //DATOS PLAN
                    var plan_seleccionado = {};
                    for (var i = 0; i < planesSuscripcion.length; i++) {
                        if ($('#listaPlanes').dxLookup("instance").option().value == planesSuscripcion[i].idPlan) {
                            plan_seleccionado = planesSuscripcion[i];
                            break;
                        }
                    }

                    $('#LblRegistroConfirmarEdicion').text(plan_seleccionado.edicionPlan);
                    $('#LblRegistroConfirmarPlan').text(plan_seleccionado.nombrePlan);

                    var modulos_contratados = $('#modulosPlan').dxList("instance").option().selectedItems;
                    $scope.RegistroModulosSeleccionados = modulos_contratados;

                    $('#LblRegistroConfirmarUsuarios').text($('#cantUsuariosPlan').dxNumberBox("instance").option().value);
                    $('#LblRegistroConfirmarDocumentos').text(plan_seleccionado.numDocumentos);

                    CargarValoresPlan(plan_seleccionado);

                    $("#BtnContinuarRegistroConfirmar").dxButton({
                        icon: 'money',
                        text: "Continuar",
                        type: "default",
                        validationGroup: GrupoValidarRegistroGestion,
                        onClick: function (e) {

                            //Indica que el los datos contenidos en el tab, ya fueron finalizados
                            $("#tab_registro_3").removeClass("bg-light");
                            $("#tab_registro_3").addClass("bg-success");
                            $("#icon_registro_3").removeClass("icon-credit-card");
                            $("#icon_registro_3").addClass("icon-checkmark4");

                            swal.fire({
                                type: 'warning',
                                title: 'COMPRA DE PLAN',
                                html: 'Estas a punto de iniciar el proceso de pago de tu plan.<br /><br />¿Deseas continuar?',
                                buttonsStyling: false,
                                confirmButtonClass: 'btn btn-warning',
                                confirmButtonText: 'Aceptar',
                                cancelButtonText: 'Cancelar',
                                cancelButtonClass: 'btn btn-default',
                                showCancelButton: true,
                            }).then(function (result) {
                                if (result.value) {

                                    fbq('track', 'SubmitApplication');

                                    var modulos = "", valor_plan = CargarValoresPlan(plan_seleccionado);
                                    for (var i = 0; i < modulos_contratados.length; i++) {
                                        modulos = modulos + modulos_contratados[i].AplicacionDescripcion;

                                        if (i < (modulos_contratados.length - 1))
                                            modulos = modulos + "/";
                                    }

                                    var detalle_plan = "<br /><br /><b>DETALLES</b><br />Edición: " + plan_seleccionado.edicionPlan + "<br />Plan: " + plan_seleccionado.nombrePlan + "<br />Módulos: " + modulos + "<br />Número Documentos: "
                                    + plan_seleccionado.numDocumentos + "<br />Número Usuarios: " + $('#cantUsuariosPlan').dxNumberBox("instance").option().value + "<br />Valor: $" + FormatoHgi.monto(valor_plan);

                                    var DatosPago = ({
                                        StrClienteTipoId: $('#txtRegistro_Tipo_Id').dxSelectBox("instance").option().value,
                                        StrClienteIdentificacion: Datos_Registro_Identificacion,
                                        StrClienteNombre: Datos_Registro_Razon_Social,
                                        StrClienteTelefono: Datos_Registro_StrTelefono,
                                        StrClienteEmail: Datos_Registro_Email,
                                        StrRutaSync: 'tic@hgi.com.co',
                                        StrDescripcionPago: 'COMPRA DE PLAN' + "</br>" + detalle_plan,
                                        IntValor: valor_plan,
                                        StrClienteTipoPersona: $('#txtRegistro_Tipo_Persona').dxSelectBox('instance').option('value'),
                                        StrClienteDv: $('#txtRegistro_DV').dxTextBox("instance").option().value,
                                    });


                                    var licencias_modulos = [];

                                    for (var i = 0; i < modulos_contratados.length; i++) {
                                        var item_licenia = {
                                            AplicacionCodigo: modulos_contratados[i].AplicacionCodigo,
                                            AplicacionDescripcion: modulos_contratados[i].AplicacionDescripcion,
                                            EdicionAplicativo: plan_seleccionado.edicionCodigoPlan,
                                            EdicionDescripcion: plan_seleccionado.edicionPlan,
                                            NumeroAccesos: $('#cantUsuariosPlan').dxNumberBox("instance").option().value,
                                        };

                                        licencias_modulos.push(item_licenia);
                                    }

                                    var datos_licencia = {
                                        ProductoCodigo: plan_seleccionado.idPlan,
                                        ProductoDescripcion: plan_seleccionado.nombrePlan,
                                        TerceroTipoId: $('#txtRegistro_Tipo_Id').dxSelectBox("instance").option().value,
                                        TerceroIdentificacion: Datos_Registro_Identificacion,
                                        TerceroDv: $('#txtRegistro_DV').dxTextBox("instance").option().value,
                                        TerceroNombre: Datos_Registro_Razon_Social,
                                        TerceroEmail: Datos_Registro_Email,
                                        TerceroDireccion: Datos_Registro_Direccion,
                                        TerceroTelefono: Datos_Registro_StrTelefono,
                                        TerceroTipoPersona: $('#txtRegistro_Tipo_Persona').dxSelectBox("instance").option().value,
                                        IP: sessionStorage.getItem("RutaServiciosIPCliente"),
                                        LicenciasRegistradas: licencias_modulos,
                                    };

                                    DatosPago.Respuesta_Licencia_Happgi = datos_licencia;

                                    $http({ url: url_servicio_portal_registro + '/Api/PagosElectronicos/IniciarPagoHGIPay?completar=true&tipo_proceso=1', data: DatosPago, method: 'Post' }).then(function (response) {



                                        $http({ url: url_aplicacion_web_happgi + '/Api/Licenciamiento/LicenciaTemporal?nueva_licencia=true', data: datos_licencia, method: 'Post' }).then(function (datos) {
                                            window.location.assign(response.data);
                                        });

                                    }, function (response) {
                                        $('#wait').hide();
                                        swal.fire({
                                            title: 'Notificación', text: response.data, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
                                        });
                                    });


                                } else {
                                    //Indica que el los datos contenidos en el tab, ya fueron finalizados
                                    $("#tab_registro_3").removeClass("bg-success");
                                    $("#tab_registro_3").addClass("bg-light");
                                    $("#icon_registro_3").removeClass("icon-checkmark4");
                                    $("#icon_registro_3").addClass("icon-credit-card");
                                    swal.close();
                                }
                            });


                        }
                    });

                    $("#BtnAtrasRegistroConfirmar").dxButton({
                        icon: "arrowleft",
                        text: "",
                        type: "normal",
                        onClick: function (e) {

                            //Indica que el los datos contenidos en el tab, ya fueron finalizados
                            $("#tab_registro_3").removeClass("bg-success active");
                            $("#tab_registro_3").addClass("bg-light");
                            $("#tab_content_registro_3").removeClass("active");
                            $("#icon_registro_3").removeClass("icon-checkmark4");
                            $("#icon_registro_3").addClass("icon-credit-card");

                            //Activa el siguiente Tab
                            $("#tab_registro_3").removeClass("bg-success active");
                            $("#tab_registro_2").addClass("bg-light active");
                            $("#tab_content_registro_2").addClass("active");
                            $("#icon_registro_2").removeClass("icon-checkmark4");
                            $("#icon_registro_2").addClass("icon-clipboard6");
                            $("#tab_registro_2").click();
                        }
                    });
                }
            }

        },
        error: function () {
            console.log("Ocurrió un error al tratar de obtener los detalles de consumo del plan.");

            return;
        }
    });




});



var tipos_identificacion = [
  {
      "Codigo": "RC",
      "Descripcion": "RC - Registro Civil"
  },
  {
      "Codigo": "TI",
      "Descripcion": "TI - Tarjeta de Identidad"
  },
  {
      "Codigo": "CC",
      "Descripcion": "CC - Cedula de Ciudadania"
  },
  {
      "Codigo": "TE",
      "Descripcion": "TE - Tarjeta de Extranjería"
  },
  {
      "Codigo": "CE",
      "Descripcion": "CE - Cedula de Extranjería"
  },
  {
      "Codigo": "NI",
      "Descripcion": "NI - Numero de Identificación Tributaria"
  },
  {
      "Codigo": "PA",
      "Descripcion": "PA - Pasaporte"
  },
  {
      "Codigo": "DE",
      "Descripcion": "DE - Tipo de Documento Extranjero"
  },
  {
      "Codigo": "PT",
      "Descripcion": "PT - Permiso por Protección Temporal"
  },
  {
      "Codigo": "PE",
      "Descripcion": "PE - Permiso Especial de permanencia"
  }
]

var tipos_persona = [
  {
      "Codigo": "1",
      "Descripcion": "Natural"
  },
  {
      "Codigo": "2",
      "Descripcion": "Jurídica"
  }
]

var tipos_edicion = [
  {
      "Codigo": "1",
      "Descripcion": "LITE"
  },
  {
      "Codigo": "2",
      "Descripcion": "PLUS"
  }
]