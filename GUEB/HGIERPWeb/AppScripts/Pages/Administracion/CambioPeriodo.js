
app.controller('CambioPeriodoController', function CambioPeriodoController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvUsuarios, SrvCalendario, SrvCalendarioNom) {

    var codigo_app = JSON.parse(sessionStorage.getItem("AplicacionCodigo"));
    var edicion = JSON.parse(sessionStorage.getItem("ListadoModulos")).find(x => x.AplicacionCodigo == codigo_app);

    $scope.Edicion = edicion.EdicionAplicativo;

    //Se definen titulos para la pagina y su ubicación
    var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    var datos_defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    var fecha_nueva = new Date(datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd, 01);

    var Datos_StrMoneda, Datos_Estado, txt_hgi_Empresa = datos_usuario[0].IntEmpresaAd, txt_hgi_Modo, txt_hgi_Anyo = datos_usuario[0].IntAnoAd, txt_hgi_Periodo = datos_usuario[0].IntPeriodoAd;
    var Proceso = "Nuevo";
    var GrupoValidarCambioPeriodo = "GrupoValidarCambioPeriodo";

    $("#summaryCambioPeriodo").dxValidationSummary({ validationGroup: GrupoValidarCambioPeriodo });

    $rootScope.cambiarPeriodo = function () {
        $("#TxtCambioPeriodo_Anyo").dxLookup({ value: datos_usuario[0].IntAnoAd });
        $("#TxtCambioPeriodo_Periodo").dxLookup({ value: datos_usuario[0].IntPeriodoAd });
        $("#TxtCambioPeriodo_Empresa").dxLookup({ value: datos_usuario[0].IntEmpresaAd });

        if (datos_defecto.IntModoGral == 2) {
            $("#TxtCambioPeriodo_ModoCon").dxLookup({ value: String(datos_usuario[0].IntModoCo), disabled: false });
        } else {
            $("#TxtCambioPeriodo_ModoCon").dxLookup({ value: String(datos_defecto.IntModoGral), disabled: true });
        }

        $("#TxtCambioPeriodo_ValorLetras").dxTextBox({ value: (datos_usuario[0].StrMoneda == undefined || datos_usuario[0].StrMoneda == "undefined") ? "" : datos_usuario[0].StrMoneda });

        SrvCalendario.ConsultarEstado(datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd, datos_usuario[0].IntEmpresaAd).then(function (data) {

            try {
                Datos_Estado = (!data.Datos.IntCerrado == true) ? 0 : 1;
                $("#txtCalendario_Estado").dxSwitch({
                    value: !data.Datos.IntCerrado,
                    disabled: !data.Activado,
                    width: "100%",
                    switchedOffText: "Cerrado",
                    switchedOnText: "Abierto",
                    onValueChanged: function (data) {
                        Datos_Estado = (data.value == true) ? 0 : 1;
                        var TblCalendarioEstado = ({
                            IntEmpresa: datos_usuario[0].IntEmpresaAd,
                            IntAno: datos_usuario[0].IntAnoAd,
                            IntPeriodo: datos_usuario[0].IntPeriodoAd,
                            IntAplicativo: 1,
                            IntCerrado: Datos_Estado,
                        });

                        SrvCalendario.CerrarCalendario(TblCalendarioEstado).then(function (data) {
                            LoadSwalBasic('success', 'Notificación', "Registro actualizado de manera correcta", 'btn btn-success', 'Aceptar');
                            Actualizar_Periodo_Master_Page(datos_usuario[0].IntPeriodoAd, datos_usuario[0].IntAnoAd, data.Datos.IntCerrado, datos_usuario[0].IntModoCo);
                        }, function errorCallback(response) {
                            $('#wait').hide();
                            LoadSwalBasic('warning', 'Notificación', response, 'btn btn-warning', 'Aceptar');
                        });
                    }
                });

            } catch (e) {
                $('#wait').hide();
                LoadSwalBasic('warning', 'Notificación', e.message, 'btn btn-warning', 'Aceptar');
            }

        }, function errorCallback(response) {
            $('#wait').hide();
            LoadSwalBasic('warning', 'Notificación', response, 'btn btn-warning', 'Aceptar');
        });
    }

    $scope.TeclaEnterAnyoCtrl = function (Codigo) {
        var cod_app = sessionStorage.getItem("AplicacionCodigo");
        var url = (sessionStorage.getItem("AplicacionCodigo") == "25") ? '/api/CalendarioNom/ObtenerPeriodos?anyo=' + Codigo + '&valida_permiso=false' : '/api/CalendarioAdmin/ObtenerPeriodos?anyo=' + Codigo + '&valida_permiso=false';
        CargarListaLookup(url, "TxtCambioPeriodo_Periodo", "Periodo", "IntPeriodo", "IntPeriodo", 2310524001);
        $("#TxtCambioPeriodo_Periodo").dxLookup({ value: null });
    };


    // Año
    var url = (sessionStorage.getItem("AplicacionCodigo") == "25") ? '/api/CalendarioNom/ObtenerLista?valida_permiso=false' : '/api/CalendarioAdmin/ObtenerLista?valida_permiso=false';
    CargarListaLookup(url, "TxtCambioPeriodo_Anyo", "Año", "key", "key", 2310524000);
    $("#TxtCambioPeriodo_Anyo").dxLookup({
        label: "Año",
        tabIndex: 2310524000,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        itemTemplate: function (datos) {
            try {
                return datos.key;
            } catch (e) { }
        },
        onValueChanged: function (e) {
            txt_hgi_Anyo = e.value; $scope.TeclaEnterAnyoCtrl(txt_hgi_Anyo);
        }, onClosed: function (e) {
            var indexT = $("#TxtCambioPeriodo_Anyo").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(indexT);
        },
    }).dxValidator({
        validationGroup: GrupoValidarCambioPeriodo,
        validationRules: [{
            type: "required",
            message: "Debe seleccionar el Año"
        }]
    });

    // Periodo
    $("#TxtCambioPeriodo_Periodo").dxLookup({
        label: "Periodo",
        tabIndex: 2310524001,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        itemTemplate: function (datos) {
            try {
                return datos["IntPeriodo"];
            } catch (e) { }
        },
        onValueChanged: function (e) {
            txt_hgi_Periodo = e.value;
        },
        onClosed: function (e) {
            var indexT = $("#TxtCambioPeriodo_Periodo").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(indexT);
        },
    }).dxValidator({
        validationGroup: GrupoValidarCambioPeriodo,
        validationRules: [{
            type: "required",
            message: "Debe seleccionar el Periodo"
        }]
    });

    // Empresa
    CargarListaLookup("/api/Empresas/ConsultarNew?valida_permiso=false", "TxtCambioPeriodo_Empresa", "", "IntIdEmpresa", "StrEmpresa", 2310524002);
    $("#TxtCambioPeriodo_Empresa").dxLookup({
        label: "Empresa",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_Empresa = e.value;

            if (txt_hgi_Empresa == '' || txt_hgi_Empresa == null) {
                $('#TxtCambioPeriodo_Empresa').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarCambioPeriodo,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar la empresa"
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarCambioPeriodo,
        validationRules: [{
            type: "required",
            message: "Debe seleccionar la empresa"
        }]
    });

    // Modo
    CargarListaLookup("/api/DatosFijos/ConsultarModoConNew/", "TxtCambioPeriodo_ModoCon", "", "Codigo", "Descripcion", 2310524003);
    $("#TxtCambioPeriodo_ModoCon").dxLookup({
        label: "Modo",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_Modo = e.value;

            if (txt_hgi_Modo == '' || txt_hgi_Modo == null) {
                $('#TxtCambioPeriodo_Empresa').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarCambioPeriodo,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar el Modo"
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarCambioPeriodo,
        validationRules: [{
            type: "required",
            message: "Debe seleccionar el Modo"
        }]
    });

    // Valor letras
    $("#TxtCambioPeriodo_ValorLetras").dxTextBox({
        label: "Valor letras",
        tabIndex: 2310524004,
        name: "controlValorLetras",
        onValueChanged: function (data) {
            Datos_StrMoneda = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarCambioPeriodo,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El valor en letras no puede ser mayor a 50 caracteres"
        }]
    });

    $rootScope.cambiarPeriodo();

    //Guardar cambio periodo.
    function GuardarPeriodo() {

        var cod_app = sessionStorage.getItem("AplicacionCodigo");

        SrvUsuarios.CambioEmpresa(txt_hgi_Anyo, txt_hgi_Periodo, txt_hgi_Empresa, txt_hgi_Modo, Datos_StrMoneda, cod_app).then(function (data) {

            try {
                if (data != null) {

                    if (data.JwtToken != null && data.JwtToken != "") {
                        SessionStorageToken(data);
                        $rootScope.ListaTabsMenu('2310524', 'Cambio Periodo', 'CambioPeriodo', true);

                        //Actualiza el periodo en el MasterPage
                        SrvCalendario.ConsultarEstado(datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd, datos_usuario[0].IntEmpresaAd).then(function (data) {
                            Actualizar_Periodo_Master_Page(datos_usuario[0].IntPeriodoAd, datos_usuario[0].IntAnoAd, data.Datos.IntCerrado, datos_usuario[0].IntModoCo);
                        });

                        if (data.Notificacion != null) {
                            index_validaciones_inventario = 0;
                            var datos = JSON.parse(data.Notificacion.Mensaje);
                            lista_validaciones_inventario = datos;
                            LoadSwalMensajeValidaciones(lista_validaciones_inventario[index_validaciones_inventario]["Mensaje"]);
                        } else {
                            swal.fire({
                                type: 'success',
                                title: 'Notificación',
                                html: 'Cambio de periodo éxitoso.',
                                buttonsStyling: false,
                                confirmButtonClass: 'btn btn-success',
                                confirmButtonText: 'Aceptar',
                                showCancelButton: false,
                            }).then(function (result) {
                                if (result.value) {
                                    Actualizar_Periodo_Master_Page(txt_hgi_Periodo, txt_hgi_Anyo, Datos_Estado, txt_hgi_Modo);
                                }
                            });
                        }

                    } else {
                        LoadSwalBasic('warning', 'Notificación', 'Autenticación inválida.', 'btn btn-warning', 'Aceptar');
                    }


                }
            } catch (e) {
                $('#wait').hide();
                LoadSwalBasic('warning', 'Notificación', e.message, 'btn btn-warning', 'Aceptar');
            }


        }, function errorCallback(response) {
            $('#wait').hide();
            LoadSwalBasic('warning', 'Notificación', response, 'btn btn-warning', 'Aceptar');
        }, function errorCallback(response) {
            $('#wait').hide();
            LoadSwalBasic('warning', 'Notificación', response, 'btn btn-warning', 'Aceptar');
        });

    }

    $("#BtnCerrarCambioPeriodo").dxButton({
        tabIndex: 2310524005,
        icon: "close",
        text: "Cancelar",
        type: "normal",
        onClick: function (e) {

            var cod_app = sessionStorage.getItem("AplicacionCodigo"), codigo_permiso = "2310524";

            if (cod_app == null) {
                var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
                cod_app = datos_usuario[0].Aplicacion;
            }

            $rootScope.ListaTabsMenu(codigo_permiso, 'Cambio Periodo', 'CambioPeriodo', true);

        }
    });

    $("#BtnGuardarCambioPeriodo").dxButton({
        tabIndex: 7,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: GrupoValidarCambioPeriodo,
        onClick: function (e) {

            $("#TxtCambioPeriodo_Anyo").dxLookup({}).dxValidator({
                validationGroup: GrupoValidarCambioPeriodo,
                validationRules: [{
                    type: "required",
                    message: "Debe seleccionar el Año"
                }]
            });

            // Periodo
            $("#TxtCambioPeriodo_Periodo").dxLookup({}).dxValidator({
                validationGroup: GrupoValidarCambioPeriodo,
                validationRules: [{
                    type: "required",
                    message: "Debe seleccionar el Periodo"
                }]
            });

            // Empresa
            $("#TxtCambioPeriodo_Empresa").dxLookup({}).dxValidator({
                validationGroup: GrupoValidarCambioPeriodo,
                validationRules: [{
                    type: "required",
                    message: "Debe seleccionar la Empresa"
                }]
            });

            // Modo
            $("#TxtCambioPeriodo_ModoCon").dxLookup({}).dxValidator({
                validationGroup: GrupoValidarCambioPeriodo,
                validationRules: [{
                    type: "required",
                    message: "Debe seleccionar el Modo"
                }]
            });

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarPeriodo();
            }
        }
    });

});