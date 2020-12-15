Bancos_Storage = [];
AlmacenBancos = new DevExpress.data.ArrayStore({
    key: "StrIdUnidad",

    data: Bancos_Storage
});


//Controlador de Consulta de Grid
app.controller('ConsultaBancosController', function ConsultaBancosController($scope, $rootScope, $location, SrvBancos, SrvComboTabla, SrvDatosFijos, SrvEntidadesFinancieras) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Bancos");
    $('#lblRutaPagina').text("Bancos");


    var lista_entidades;

    SrvEntidadesFinancieras.ObtenerSinPermiso().then(function (Datos) {
        lista_entidades = Datos;
        ObtenerBancos();
    });



    function ObtenerBancos() {
        Bancos_Storage = [];

        SrvBancos.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenBancos = new DevExpress.data.ArrayStore({
                key: "StrIdBanco",
                data: response.Datos
            });

            //Cargar Grid gridBancos
            $("#gridBancos").dxDataGrid({
                dataSource: {
                    store: AlmacenBancos,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "Bancos",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "StrIdBanco",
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
                    title: "Selector de Columnas"
                },
                onContentReady: function (e) {
                    $("#gridBancos").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerBancos();
                                    }
                                }
                            },
                                {
                                    location: "after",
                                    widget: "dxButton",
                                    visible: Agregar,
                                    options: {
                                        icon: "add", elementAttr: { title: "Nuevo" },
                                        onClick: function () {
                                            BancosIrAGestion();
                                            $rootScope.nuevoBancos();
                                        }
                                    }
                                })
                        }
                    });
                },
                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({

                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                ObtenerBancos();
                            }
                        }
                    },
                    {
                        location: "after",
                        widget: "dxButton",
                        visible: Agregar,
                        options: {
                            icon: "add", elementAttr: { title: "Nuevo" },
                            onClick: function () {
                                BancosIrAGestion();
                                $rootscope.nuevoBancos();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoBancosGlobal = e.row.key;
                    } catch (e) {
                        $("#gridBancos").dxDataGrid("instance").refresh();
                    }
                },
                columns: [
                {
                    caption: "Gestión",
                    width: "auto",
                    cellTemplate: function (container, options) {

                        //Agregar = options.data.Ingresar;

                        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
                        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

                        $("<div>")
                            .append(
                                $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {
                                        BancosIrAGestion();
                                        var data =
                                        {
                                            StrIdBanco: options.data.StrIdBanco,
                                            StrDescripcion: options.data.StrDescripcion,
                                            StrCuentaPCGA: options.data.StrCuentaPCGA,
                                            StrCuentaNIIF: options.data.StrCuentaNIIF,
                                            IntTipoCuenta: options.data.IntTipoCuenta,
                                            StrSucursal: options.data.StrSucursal,
                                            StrCCosto: options.data.StrCCosto,
                                            StrSubCCosto: options.data.StrSubCCosto,
                                            IntConsecutivo: options.data.IntConsecutivo,
                                            IntIncrementa: options.data.IntIncrementa,
                                            IntFormatoEgreso: options.data.IntFormatoEgreso,
                                            IntConsElectronica: options.data.IntConsElectronica,
                                            StrEntidad: options.data.StrEntidad,
                                            IntAch: options.data.IntAch,
                                            StrTercero: options.data.StrTercero,
                                            StrComercioConfigId: options.data.StrComercioConfigId,
                                            StrComercioConfigDescrip: options.data.StrComercioConfigDescrip,
                                            IdSeguridad: options.data.IdSeguridad


                                        };
                                        $rootScope.editarBancos(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdBanco + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarBancos, options.data.StrIdBanco);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }
                },

                {
                    dataField: "StrIdBanco",
                    caption: "Codigo",
                    dataType: "string",
                    width: "20%",
                },
                {
                    caption: "Descripción",
                    dataField: "StrDescripcion",
                    dataType: "string"
                }, {

                    caption: "Consecutivo",
                    dataField: "IntConsecutivo",

                }, {

                    caption: "Cuenta PCGA",
                    dataField: "StrCuentaPCGA",


                }, {

                    caption: "Cuenta NIFF",
                    dataField: "StrCuentaNIIF",

                }, {

                    caption: "Tipo de Cuenta",
                    dataField: "IntTipoCuenta",
                    dataType: "Int",


                }, {

                    caption: "Entidad Financiera",
                    dataField: "StrEntidad",
                    dataType: "string",
                    lookup: {
                        dataSource: lista_entidades,
                        displayExpr: "Descripcion",
                        valueExpr: "Codigo"
                    }

                }

                ]

            });


        });

    }

    function CargarBancos(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenBancos.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoBancos;
    //Consultar Bancos
    $rootScope.consultarBancos = function (data) {
        Bancos = data;
        $rootScope.cargarBancos(Bancos);
        $("#gridBancos").dxDataGrid({
            dataSource: {
                store: AlmacenBancos,
                reshapeOnPush: true
            }
        });
        $("#gridBancos").dxDataGrid("instance").refresh();

    }
    //Eliminar Bancos
    $rootScope.EliminarBancos = function (Bancos) {
        SrvBancos.Eliminar(Bancos).then(function (dato) {
            AlmacenBancos.push([{
                type: "remove",
                key: Bancos
            }]);

            $("#gridBancos").dxDataGrid("instance").refresh();
        });
    }

    //Boton actualizar
    $("#BtnActualizarBanco").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerBancos();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarBancos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Bancos_Storage = d;
                AlmacenBancos.push([{ type: "insert", data: Bancos_Storage }]);
            });
        }
    }

});

//Controlador de gestión del Bancos
app.controller('GestionBancosController', function GestionBancosController($scope, $rootScope, $location, SrvBancos, SrvComboTabla, SrvDatosFijos) {
    var

    Datos_StrIdBanco = "",
    Datos_StrDescripcion = "",
    Datos_IntConsecutivo = 0;
    Datos_StrCuentaNIIF = "",
    Datos_StrCuentaPCGA = "",
    Datos_IntTipoCuenta = 0,
    Datos_StrSucursal = "",
    Datos_StrCCosto = "",
    Datos_StrSubCCosto = "",
    Datos_IntIncrementa = 0,
    Datos_IntFormatoEgreso = 0,
    Datos_IntConsElectronica = 0,
    Datos_StrEntidad = "",
    Datos_IntAch = 0,
    Datos_StrTercero = "",
    Datos_StrComercioConfigId = "",
    Datos_StrComercioConfigDescrip = "",
    Datos_IdSeguridad = "";


    var ValidarGestionBancos = "ValidarGestionBancos";
    $("#summary_Bancos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionBancos
	});


    /*Campos del maestro con sus validaciones*/
    $("#txtBancos_Codigo").dxTextBox({
        tabIndex: 23101490,
        accessKey: "StrIdBanco",
        onValueChanged: function (data) {
            Datos_StrIdBanco = data.value;
        }
		, onFocusOut: function (data) {
		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenBancos, "StrIdBanco", "StrDescripcion", data.component._changedValue);
		    }
		}

    }).dxValidator({
        validationGroup: ValidarGestionBancos,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el código del Bancos"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código del Bancos no puede ser mayor a 50 caracteres"
        }]
    });


    $("#txtBancos_Descripcion").dxTextBox({
        tabIndex: 23101491,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionBancos,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción del Bancos"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción del Bancos no puede ser mayor a 50 caracteres"
        }]
    });

    /////////////// Bancos //////////////////

    $("#txtBancos_Consecutivo").dxNumberBox({
        tabIndex: 23101492,
        name: "Consecutivo",
        onValueChanged: function (data) {
            Datos_IntConsecutivo = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionBancos,
        validationRules: [{
            type: "required",
            message: "Debe indicar el consecutivo del Bancos"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El consecutivo del Bancos no puede ser mayor a 50 caracteres"
        }]
    });


    $("#txtBancos_AutoIncremento").dxCheckBox({
        tabIndex: 23101493,
        text: 'AutoIncremento',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_IntIncrementa = data.value;
        }
    });



    SrvComboTabla.ObtenerFiltro({
        Titulo: "Cuenta PCGA",
        Nombre: 'txtMaestroBancos_CuentaPCGA',
        urlapi: '/api/PlanContable/ConsultarPCGA?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        index: 23101494,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionBancos"
    }).then(function (Datos) {
        $scope.txtMaestroBancos_CuentaPCGA = Datos;
    });


    SrvComboTabla.ObtenerFiltro({
        Titulo: "Cuenta NIIF",
        Nombre: 'txtMaestroBancos_CuentaNIIF',
        urlapi: '/api/PlanContable/ConsultarNIIF?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        index: 23101495,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionBancos"
    }).then(function (Datos) {
        $scope.txtMaestroBancos_CuentaNIIF = Datos;
    });

    SrvDatosFijos.ConsultarTipoBancos().then(function (Datos) {
        Datos_IntTipoCuenta = Datos;
        $("#txtBancos_Tipo").dxSelectBox({
            tabIndex: 23101496,
            dataSource: Datos,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            searchEnabled: true,
            onValueChanged: function (data) {
                Datos_IntTipoCuenta = data.value;

            }
        });

    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: "Entidad Financiera",
        Nombre: 'txtMaestroBancos_EntidadFin',
        urlapi: 'api/EntidadesFinancieras/Consultar?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        index: 23101497,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionBancos"
    }).then(function (Datos) {
        $scope.txtMaestroBancos_EntidadFin = Datos;
    });


    SrvComboTabla.ObtenerFiltro({
        Titulo: "Tercero",
        Nombre: 'txtMaestroBancos_Tercero',
        urlapi: 'api/Terceros/Consultar?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        index: 23101498,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionBancos"
    }).then(function (Datos) {
        $scope.txtMaestroBancos_Tercero = Datos;
    });



    SrvDatosFijos.ConsultarTiposBancos().then(function (Datos) {
        Datos_IntFormatoEgreso = Datos;
        $("#txtBancos_Formato").dxSelectBox({
            tabIndex: 23101499,
            dataSource: Datos,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            searchEnabled: true,
            onValueChanged: function (data) {
                Datos_IntFormatoEgreso = data.value;

            }
        });

    });


    SrvComboTabla.ObtenerFiltro({
        Titulo: "C.Costo",
        Nombre: 'txtMaestroBancos_CCosto',
        urlapi: 'api/CentrosCostos/Consultar?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        index: 23101500,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionBancos"
    }).then(function (Datos) {
        $scope.txtMaestroBancos_CCosto = Datos;
    });


    //// RED

    $("#txtRed").dxRadioGroup({
        tabIndex: 23101501,
        items: datos_IntAch,
        layout: "vertical",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_IntAch = data.value;
        },
        onContentReady: function (e) {
            $('#txtRed').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    $("#BtnActualizarBanco").focus();
                }
            });
        }
    });



    //Botón guardar
    $("#BtnActualizarBanco").dxButton({
        tabIndex: 23101502,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionBancos,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarBancos();
            }
        }
    });

    $("#BtnCancelarBanco").dxButton({
        tabIndex: 23101503,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlgridBancos").show();
            $("#PnlGestionBancos").hide();
        }
    });



    //Guardar Bancos
    function GuardarBancos() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjBancos = ({

                StrIdBanco: Datos_StrIdBanco,
                StrDescripcion: Datos_StrDescripcion,
                IntConsecutivo: Datos_IntConsecutivo,
                IntIncrementa: Datos_IntIncrementa,
                StrCuentaNIIF: txt_hgi_txtMaestroBancos_CuentaNIIF,
                StrCuentaPCGA: txt_hgi_txtMaestroBancos_CuentaPCGA,
                IntTipoCuenta: Datos_IntTipoCuenta,
                StrEntidad: txt_hgi_txtMaestroBancos_EntidadFin,
                StrTercero: txt_hgi_txtMaestroBancos_Tercero,
                IntFormatoEgreso: Datos_IntFormatoEgreso,
                StrCCosto: txt_hgi_txtMaestroBancos_CCosto,
                IntAch: Datos_IntAch,
                IdSeguridad: Datos_IdSeguridad


            });

            SrvBancos.Guardar(ObjBancos).then(function (data) {


                var nuevoBancos = [
                                {
                                    StrIdBanco: Datos_StrIdBanco,
                                    StrDescripcion: Datos_StrDescripcion,
                                    IntConsecutivo: Datos_IntConsecutivo,
                                    IntIncrementa: Datos_IntIncrementa,
                                    StrCuentaNIIF: txt_hgi_txtMaestroBancos_CuentaNIIF,
                                    StrCuentaPCGA: txt_hgi_txtMaestroBancos_CuentaPCGA,
                                    IntTipoCuenta: Datos_IntTipoCuenta,
                                    StrEntidad: txt_hgi_txtMaestroBancos_EntidadFin,
                                    StrTercero: txt_hgi_txtMaestroBancos_Tercero,
                                    IntFormatoEgreso: Datos_IntFormatoEgreso,
                                    StrCCosto: txt_hgi_txtMaestroBancos_CCosto,
                                    IntAch: Datos_IntAch,
                                    IdSeguridad: Datos_IdSeguridad


                                }];
                CodigoBancosGlobal = data.Datos.StrIdBanco;
                $rootScope.cargarBancos(nuevoBancos);
                FocoRegistro(data.Datos.StrIdBanco);
                $("#gridBancos").dxDataGrid("instance").refresh();
                $("#gridBancos").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_Bancos');
                $("#PnlgridBancos").show();
                $("#PnlGestionBancos").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtBancos_Codigo').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjBancos = ({

                StrIdBanco: Datos_StrIdBanco,
                StrDescripcion: Datos_StrDescripcion,
                IntConsecutivo: Datos_IntConsecutivo,
                IntIncrementa: Datos_IntIncrementa,
                StrCuentaNIIF: txt_hgi_txtMaestroBancos_CuentaNIIF,
                StrCuentaPCGA: txt_hgi_txtMaestroBancos_CuentaPCGA,
                IntTipoCuenta: Datos_IntTipoCuenta,
                StrEntidad: txt_hgi_txtMaestroBancos_EntidadFin,
                StrTercero: txt_hgi_txtMaestroBancos_Tercero,
                IntFormatoEgreso: Datos_IntFormatoEgreso,
                StrCCosto: txt_hgi_txtMaestroBancos_CCosto,
                IntAch: Datos_IntAch,
                IdSeguridad: Datos_IdSeguridad

            });

            SrvBancos.Editar(ObjBancos, CodigoBancosGlobal).then(function (data) {

                var BancosActualizado =


                                {
                                    StrIdBanco: Datos_StrIdBanco,
                                    StrDescripcion: Datos_StrDescripcion,
                                    IntConsecutivo: Datos_IntConsecutivo,
                                    IntIncrementa: Datos_IntIncrementa,
                                    StrCuentaNIIF: txt_hgi_txtMaestroBancos_CuentaNIIF,
                                    StrCuentaPCGA: txt_hgi_txtMaestroBancos_CuentaPCGA,
                                    IntTipoCuenta: Datos_IntTipoCuenta,
                                    StrEntidad: txt_hgi_txtMaestroBancos_EntidadFin,
                                    StrTercero: txt_hgi_txtMaestroBancos_Tercero,
                                    IntFormatoEgreso: Datos_IntFormatoEgreso,
                                    StrCCosto: txt_hgi_txtMaestroBancos_CCosto,
                                    IntAch: Datos_IntAch,
                                    IdSeguridad: Datos_IdSeguridad
                                }



                //Si solo cambio datos del Bancos, entonces solo hacemos update
                AlmacenBancos.push([{
                    type: "update",
                    key: data.Datos.StrIdBanco,
                    data: BancosActualizado
                }]);

                LimpiarBancos();
                FocoRegistro(data.Datos.StrIdBanco);
                $("#gridBancos").dxDataGrid("instance").refresh();
                $("#gridBancos").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_Bancos');
                $("#PnlgridBancos").show();
                $("#PnlGestionBancos").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtBancos_Codigo').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridBancos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoBancos = function () {
        LimpiarBancos();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdBanco"]').attr('id', 'txtBancos_Codigofoco');
        setTimeout(function () {
            $('#txtBancos_Codigofoco').focus();
        }, 500);
        LimpiarSaldos("");
        //Aqui debe ocultar el tab de saldos

        $("#tabs_documento_Saldos").hide();
        $("#tabs_bancos_content_Saldos").removeClass("active");
        $("#tabs_documento_Datos").addClass("active");
        $("#tabs_documento_Datos").click();
    }


    

    //Editar
    $rootScope.editarBancos = function (data) {
        CodigoBancosGlobal = data.StrIdBanco;
        $("#txtBancos_Codigo").dxTextBox({ value: data.StrIdBanco });
        $("#txtBancos_Descripcion").dxTextBox({ value: data.StrDescripcion });
        $("#txtBancos_Consecutivo").dxNumberBox({ value: data.IntConsecutivo });
        $("#txtBancos_AutoIncremento").dxCheckBox({ value: data.IntIncrementa });
        Set_txtMaestroBancos_CuentaPCGA(data.StrCuentaPCGA);
        Set_txtMaestroBancos_CuentaNIIF(data.StrCuentaNIIF);
        $("#txtBancos_Tipo").dxSelectBox({ value: data.IntTipoCuenta });
        Set_txtMaestroBancos_EntidadFin(data.StrEntidad);
        Set_txtMaestroBancos_Tercero(data.StrTercero);
        $("#txtBancos_Formato").dxSelectBox({ value: data.IntFormatoEgreso });
        Set_txtMaestroBancos_CCosto(data.StrCCosto);
        $("#txtRed").dxRadioGroup({ value: datos_IntAch[SeleccionarItem(datos_IntAch, data.IntAch)].Codigo });



        Proceso = "Editar";
        //Deshabilitamos el control de cógido
        $("#txtBancos_Codigo").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);

        // Proceso para limpiar el saldo
        LimpiarSaldos(data.StrIdBanco);
        //Aqui debe mostrar el tab de saldos
        $("#tabs_documento_Saldos").show();        
        $("#tabs_documento_Datos").click();
        $("#tabs_documento_Saldos").removeClass("active");
        $("#tabs_documento_Datos").addClass("active");        


    }

    //Limpia la pantalla para crear nuevo registro
    LimpiarBancos = function () {

        $("#txtBancos_Codigo").dxTextBox({ value: "" });
        $("#txtBancos_Codigo").dxTextBox({ disabled: false });
        $("#txtBancos_Descripcion").dxTextBox({ value: "" });
        $("#txtBancos_Consecutivo").dxNumberBox({ value: "" });
        $("#txtBancos_AutoIncremento").dxCheckBox({ value: false });
        Set_txtMaestroBancos_CuentaPCGA("");
        Set_txtMaestroBancos_CuentaNIIF("");
        $("#txtBancos_Tipo").dxSelectBox({ value: "" });
        Set_txtMaestroBancos_EntidadFin("");
        Set_txtMaestroBancos_Tercero("");
        $("#txtBancos_Formato").dxSelectBox({ value: false });
        Set_txtMaestroBancos_CCosto("");
        $("#txtRed").dxRadioGroup({ value: false });


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }


    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoBancosGlobal != undefined && CodigoBancosGlobal != "") {
                AlmacenBancos.byKey(CodigoBancosGlobal)
                    .done(function (data) {
                        //abrirModal('modal_Bancos');
                        $("#PnlgridBancos").hide();
                        $("#PnlGestionBancos").show();
                        $rootScope.editarBancos(data);
                    })
                    .fail(function (error) {
                        console.log(error);
                    });
            }
        }

    });



    /// Saldos ///
    function LimpiarSaldos(idBanco) {
        Saldos_Storage = [];

        AlmacenSaldos = new DevExpress.data.ArrayStore({
            key: "StridSeguridad",
            data: []
        });



        //Cargar Grid gridBancos
        $("#gridBancosSaldos").dxDataGrid({
            dataSource: {
                store: AlmacenSaldos,
                reshapeOnPush: true
            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({

                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            ObtenerSaldos(idBanco);
                        }
                    }
                })
            },


            columns: [


            {
                dataField: "StridSeguridad",
                caption: "StridSeguridad",
                visible: false
            },
            {
                caption: "Año",
                dataField: "Ano",
            },
            {
                caption: "Periodo",
                dataField: "Periodo",
            },
            {
                caption: "Saldo Inicial",
                dataField: "SaldoI",
            },
            {
                caption: "Saldo Final",
                dataField: "SaldoF",
            }

            ]
        });


    }

    function ObtenerSaldos(idBanco) {
        Saldos_Storage = [];

        SrvBancos.ObtenerSaldos(idBanco).then(function (response) {

            AlmacenSaldos = new DevExpress.data.ArrayStore({
                key: "IdSeguridad",
                data: response
            });

            //Cargar Grid gridBancos
            $("#gridBancosSaldos").dxDataGrid({
                dataSource: {
                    store: AlmacenSaldos,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "Saldo Banco",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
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
                    pageSize: 10
                },
                pager: {
                    showPageSizeSelector: true,
                    allowedPageSizes: [10, 15, 20],
                    showInfo: true
                },

                onCellPrepared: function (options) {
                    var fieldData = options.value,
                    fieldHtml = "";
                    try {

                        if (options.column.dataField == "SaldoI" || options.column.dataField == "SaldoF") {
                            if (fieldData != undefined) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }
                    } catch (error) {
                    }

                },
                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({

                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                ObtenerSaldos(idBanco);
                            }
                        }
                    })
                },

                

                

                columns: [


                {
                    dataField: "StridSeguridad",
                    caption: "StridSeguridad",
                    visible: false
                },
                {
                    caption: "Año",
                    dataField: "Ano",
                },
                {
                    caption: "Periodo",
                    dataField: "Periodo",
                },
                {
                    caption: "Saldo Inicial",
                    dataField: "SaldoI",
                },
                {
                    caption: "Saldo Final",
                    dataField: "SaldoF",
                }

                ]

            });


        });

    }



});



var datos_IntAch = [
{ Codigo: 0, Descripcion: 'AchCenit', },
{ Codigo: 1, Descripcion: 'AchColombia', },
];


//Gestionar consulta y edición
function BancosIrAConsulta() {
    $("#PnlgridBancos").show();
    $("#PnlGestionBancos").hide();
}

function BancosIrAGestion() {
    $("#PnlgridBancos").hide();
    $("#PnlGestionBancos").show();
}
