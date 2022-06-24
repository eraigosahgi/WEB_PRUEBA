ConceptosPago_Storage = [];
AlmacenConceptosPago = new DevExpress.data.ArrayStore({
    key: "StrIdUnidad",

    data: ConceptosPago_Storage
});
//Controlador de Consulta de Grid
app.controller('ConsultaConceptosPagoController', function ConsultaConceptosPagoController($scope, $rootScope, $location, SrvConceptosPago, SrvComboTabla) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Conceptos de Pago");
    $('#lblRutaPagina').text("ConceptosPago");

    ObtenerConceptosPago();

    function ObtenerConceptosPago() {
        ConceptosPago_Storage = [];

        SrvConceptosPago.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenConceptosPago = new DevExpress.data.ArrayStore({
                key: "StrIdConceptoPago",
                data: response.Datos
            });

            //Cargar Grid gridConceptosPago
            $("#gridConceptosPago").dxDataGrid({
                dataSource: {
                    store: AlmacenConceptosPago,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "ConceptosPago",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "StrIdConceptoPago",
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
                    $("#gridConceptosPago").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerConceptosPago();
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
                                            ConceptosPagoIrAGestion();
                                            $rootScope.nuevoConceptosPago();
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
                                ObtenerConceptosPago();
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
                                ConceptosPagoIrAGestion();
                                $rootscope.nuevoConceptosPago();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoConceptosPagoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridConceptosPago").dxDataGrid("instance").refresh();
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
                                        ConceptosPagoIrAGestion();
                                        var data =
                                        {
                                            StrIdConceptoPago: options.data.StrIdConceptoPago,
                                            StrDescripcion: options.data.StrDescripcion,
                                            IntTipoConcepto: options.data.IntTipoConcepto,
                                            StrCuentaNIIF: options.data.StrCuentaNIIF,
                                            StrCuentaPCGA: options.data.StrCuentaPCGA,
                                            IntValor: options.data.IntValor,
                                            IntCartera: options.data.IntCartera,
                                            IntActualizaValor: options.data.IntActualizaValor,
                                            IntValidasaldocartera: options.data.IntValidasaldocartera,
                                            IntOperacion: options.data.IntOperacion,
                                            IntComision: options.data.IntComision,
                                            IdSeguridad: options.data.IdSeguridad

                                        };
                                        $rootScope.editarConceptosPago(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdConceptoPago + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarConceptosPago, options.data.StrIdConceptoPago);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }
                },

                {
                    dataField: "StrIdConceptoPago",
                    caption: "Codigo",
                    dataType: "string",
                    width: "20%",
                },
                {
                    caption: "Descripción",
                    dataField: "StrDescripcion",
                    dataType: "string"
                },
                {
                    dataField: "IntTipoConcepto",
                    caption: "Tipo",
                    dataType: "int",
                    width: "20%",

                }, {
                    caption: "Valor",
                    dataField: "IntValor",
                    dataType: "int"
                }

                ]

            });


        });

    }

    function CargarConceptosPago(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenConceptosPago.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoConceptosPago;
    //Consultar ConceptosPago
    $rootScope.consultarConceptosPago = function (data) {
        ConceptosPago = data;
        $rootScope.cargarConceptosPago(ConceptosPago);
        $("#gridConceptosPago").dxDataGrid({
            dataSource: {
                store: AlmacenConceptosPago,
                reshapeOnPush: true
            }
        });
        $("#gridConceptosPago").dxDataGrid("instance").refresh();

    }
    //Eliminar ConceptosPago
    $rootScope.EliminarConceptosPago = function (ConceptosPago) {
        SrvConceptosPago.Eliminar(ConceptosPago).then(function (dato) {
            AlmacenConceptosPago.push([{
                type: "remove",
                key: ConceptosPago
            }]);

            $("#gridConceptosPago").dxDataGrid("instance").refresh();
        });
    }

    //Boton actualizar
    $("#BtnActualizarConceptosPago").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerConceptosPago();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarConceptosPago = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                ConceptosPago_Storage = d;
                AlmacenConceptosPago.push([{ type: "insert", data: ConceptosPago_Storage }]);
            });
        }
    }

});

//Controlador de gestión del ConceptosPago
app.controller('GestionConceptosPagoController', function GestionConceptosPagoController($scope, $rootScope, $location, SrvConceptosPago, SrvComboTabla, SrvDatosFijos) {
    var
        Datos_ConceptoPago_StrIdConceptoPago = "",
        Datos_ConceptoPago_StrDescripcion = "",
        Datos_ConceptoPago_IntTipoConcepto = 0,
        Datos_ConceptoPago_StrCuentaNIIF = "",
        Datos_ConceptoPago_StrCuentaPCGA = "";
    Datos_ConceptoPago_IntValor = 0;
    Datos_ConceptoPago_IntCartera = 0;
    Datos_ConceptoPago_IntActualizaValor = 0;
    Datos_ConceptoPago_IntValidasaldocartera = 0;
    Datos_ConceptoPago_IntComision = 0;
    Datos_ConceptoPago_IntOperacion = 0;
    Datos_ConceptoPago_IdSeguridad = "";


    var ValidarGestionConceptosPago = "ValidarGestionConceptosPago";
    $("#summary_ConceptosPago").dxValidationSummary(
	{
	    validationGroup: ValidarGestionConceptosPago
	});


    /*Campos del maestro con sus validaciones*/
    $("#txtStrIdConceptoPago").dxTextBox({
        tabIndex: 23101440,
        //index: 101431000,
        accessKey: "StrIdConceptoPago",
        onValueChanged: function (data) {
            Datos_ConceptoPago_StrIdConceptoPago = data.value;
        }
		, onFocusOut: function (data) {
		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenConceptosPago, "StrIdConceptoPago", "StrDescripcion", data.component._changedValue);
		    }
		}

    }).dxValidator({
        validationGroup: ValidarGestionConceptosPago,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el código del Conceptos de Pago"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código del Conceptos de Pago no puede ser mayor a 50 caracteres"
        }]
    });


    $("#txtConceptoPago_Descripcion").dxTextBox({
        tabIndex: 23101441,
        //index: 101431001,
        name: "Descripcion",
        onValueChanged: function (data) {
            Datos_ConceptoPago_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionConceptosPago,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción del Conceptos de Pago"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción del Conceptos de Pago no puede ser mayor a 50 caracteres"
        }]
    });


    SrvDatosFijos.ConsultarTipoConceptoPago().then(function (Datos) {
        Datos_ConceptoPago_IntTipoConcepto = Datos;
        $("#txtConceptoPago_Tipo").dxSelectBox({
            tabIndex: 23101442,
            //index: 101431002,
            dataSource: Datos,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            searchEnabled: true,
            onValueChanged: function (data) {
                Datos_ConceptoPago_IntTipoConcepto = data.value;

            }
        });

    });


    $("#txtConceptoPago_Valor").dxNumberBox({
        tabIndex: 23101443,
        //index: 101431003,
        format: {
            name: "Valor",
            type: "decimal",
        },
        inputAttr: {
            style: "text-align: right;",
        },
        onValueChanged: function (data) {
            Datos_ConceptoPago_IntValor = data.value;
        }
    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: "Cuenta PCGA",
        Nombre: 'txtMaestroConceptosPago_CuentaPCGA',
        urlapi: '/api/PlanContable/ConsultarPCGA?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        index: 23101444,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionConceptosPago"
    }).then(function (Datos) {
        $scope.txtMaestroConceptosPago_CuentaPCGA = Datos;
    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: "Cuenta NIIF",
        Nombre: 'txtMaestroConceptosPago_CuentaNIIF',
        urlapi: '/api/PlanContable/ConsultarNIIF?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        index: 23101445,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionConceptosPago"
    }).then(function (Datos) {
        $scope.txtMaestroConceptosPago_CuentaNIIF = Datos;
    });

    $("#txtConceptosPago_IntCartera").dxCheckBox({
        tabIndex: 23101446,
        //index: 101431006,
        text: 'Actualiza Cartera',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_ConceptoPago_IntCartera = data.value;
        }
    });

    $("#txtConceptosPago_ActualizaValor").dxCheckBox({
        tabIndex: 23101447,
        //index: 101431007,
        text: 'Actualiza Valor',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_ConceptoPago_IntActualizaValor = data.value;
        }
    });

    $("#txtConceptosPago_ValidaSaldoCartera").dxCheckBox({
        tabIndex: 23101448,
        //index: 101431008,
        text: 'Valida Saldo Cartera',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_ConceptoPago_IntValidasaldocartera = data.value;
        }
    });




    $("#txtConceptoPago_Comision").dxRadioGroup({
        tabIndex: 23101449,
        //index: 101431009,
        items: datos_IntComision,
        layout: "vertical",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_ConceptoPago_IntComision = data.value;
        },
        onContentReady: function (e) {
            $('#txtConceptoPago_Comision').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    $("#txtConceptoPago_Operacion").focus();
                }
            });
        }
    });

    $("#txtConceptoPago_Operacion").dxRadioGroup({
        tabIndex: 231014410,
        //index: 1014310010,
        items: datos_IntOperacion,
        layout: "vertical",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_ConceptoPago_IntOperacion = data.value;
        },
        onContentReady: function (e) {
            $('#txtConceptoPago_Operacion').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    $('textarea[name="controlTxtTransaccion_Observaciones"]').focus();
                }
            });
        }
    });


    //Botón guardar
    $("#BtnActualizarConceptosPago").dxButton({
        tabIndex: 231014411,
        //index: 1014310011,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionConceptosPago,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarConceptosPago();
            }
        }
    });

    $("#BtnCancelarConceptosPago").dxButton({
        tabIndex: 231014412,
        //index: 1014310012,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlgridConceptosPago").show();
            $("#PnlGestionConceptosPago").hide();
        }
    });

    //Guardar ConceptosPago
    function GuardarConceptosPago() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjConceptosPago = ({

                StrIdConceptoPago: Datos_ConceptoPago_StrIdConceptoPago,
                StrDescripcion: Datos_ConceptoPago_StrDescripcion,
                IntTipoConcepto: Datos_ConceptoPago_IntTipoConcepto,
                StrCuentaNIIF: txt_hgi_txtMaestroConceptosPago_CuentaNIIF,
                StrCuentaPCGA: txt_hgi_txtMaestroConceptosPago_CuentaPCGA,
                IntValor: Datos_ConceptoPago_IntValor,
                IntCartera: Datos_ConceptoPago_IntCartera,
                IntActualizaValor: Datos_ConceptoPago_IntActualizaValor,
                IntValidasaldocartera: Datos_ConceptoPago_IntValidasaldocartera,
                IntOperacion: Datos_ConceptoPago_IntOperacion,
                IntComision: Datos_ConceptoPago_IntComision,
                IdSeguridad: Datos_ConceptoPago_IdSeguridad

            });

            SrvConceptosPago.Guardar(ObjConceptosPago).then(function (data) {


                var nuevoConceptosPago = [
                                {
                                    StrIdConceptoPago: Datos_ConceptoPago_StrIdConceptoPago,
                                    StrDescripcion: Datos_ConceptoPago_StrDescripcion,
                                    IntTipoConcepto: Datos_ConceptoPago_IntTipoConcepto,
                                    StrCuentaNIIF: txt_hgi_txtMaestroConceptosPago_CuentaNIIF,
                                    StrCuentaPCGA: txt_hgi_txtMaestroConceptosPago_CuentaPCGA,
                                    IntValor: Datos_ConceptoPago_IntValor,
                                    IntCartera: Datos_ConceptoPago_IntCartera,
                                    IntActualizaValor: Datos_ConceptoPago_IntActualizaValor,
                                    IntValidasaldocartera: Datos_ConceptoPago_IntValidasaldocartera,
                                    IntOperacion: Datos_ConceptoPago_IntOperacion,
                                    IntComision: Datos_ConceptoPago_IntComision,
                                    IdSeguridad: Datos_ConceptoPago_IdSeguridad

                                }];
                CodigoConceptosPagoGlobal = data.Datos.StrIdConceptoPago;
                $rootScope.cargarConceptosPago(nuevoConceptosPago);
                FocoRegistro(data.Datos.StrIdConceptoPago);
                $("#gridConceptosPago").dxDataGrid("instance").refresh();
                $("#gridConceptosPago").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_ConceptosPago');
                $("#PnlgridConceptosPago").show();
                $("#PnlGestionConceptosPago").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtStrIdConceptoPago').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjConceptosPago = ({

                StrIdConceptoPago: Datos_ConceptoPago_StrIdConceptoPago,
                StrDescripcion: Datos_ConceptoPago_StrDescripcion,
                IntTipoConcepto: Datos_ConceptoPago_IntTipoConcepto,
                StrCuentaNIIF: txt_hgi_txtMaestroConceptosPago_CuentaNIIF,
                StrCuentaPCGA: txt_hgi_txtMaestroConceptosPago_CuentaPCGA,
                IntValor: Datos_ConceptoPago_IntValor,
                IntCartera: Datos_ConceptoPago_IntCartera,
                IntActualizaValor: Datos_ConceptoPago_IntActualizaValor,
                IntValidasaldocartera: Datos_ConceptoPago_IntValidasaldocartera,
                IntOperacion: Datos_ConceptoPago_IntOperacion,
                IntComision: Datos_ConceptoPago_IntComision,
                IdSeguridad: Datos_ConceptoPago_IdSeguridad

            });

            SrvConceptosPago.Editar(ObjConceptosPago, CodigoConceptosPagoGlobal).then(function (data) {

                var ConceptosPagoActualizado =


                                {
                                    StrIdConceptoPago: Datos_ConceptoPago_StrIdConceptoPago,
                                    StrDescripcion: Datos_ConceptoPago_StrDescripcion,
                                    IntTipoConcepto: Datos_ConceptoPago_IntTipoConcepto,
                                    StrCuentaNIIF: txt_hgi_txtMaestroConceptosPago_CuentaNIIF,
                                    StrCuentaPCGA: txt_hgi_txtMaestroConceptosPago_CuentaPCGA,
                                    IntValor: Datos_ConceptoPago_IntValor,
                                    IntCartera: Datos_ConceptoPago_IntCartera,
                                    IntActualizaValor: Datos_ConceptoPago_IntActualizaValor,
                                    IntValidasaldocartera: Datos_ConceptoPago_IntValidasaldocartera,
                                    IntOperacion: Datos_ConceptoPago_IntOperacion,
                                    IntComision: Datos_ConceptoPago_IntComision,
                                    IdSeguridad: Datos_ConceptoPago_IdSeguridad
                                }



                //Si solo cambio datos del ConceptosPago, entonces solo hacemos update
                AlmacenConceptosPago.push([{
                    type: "update",
                    key: data.Datos.StrIdConceptoPago,
                    data: ConceptosPagoActualizado
                }]);

                LimpiarConceptosPago();
                FocoRegistro(data.Datos.StrIdConceptoPago);
                $("#gridConceptosPago").dxDataGrid("instance").refresh();
                $("#gridConceptosPago").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_ConceptosPago');
                $("#PnlgridConceptosPago").show();
                $("#PnlGestionConceptosPago").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtStrIdConceptoPago').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridConceptosPago").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoConceptosPago = function () {
        LimpiarConceptosPago();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdConceptoPago"]').attr('id', 'txtStrIdConceptoPagofoco');
        setTimeout(function () {
            $('#txtStrIdConceptoPagofoco').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarConceptosPago = function (data) {
        CodigoConceptosPagoGlobal = data.StrIdConceptoPago;
        $("#txtStrIdConceptoPago").dxTextBox({ value: data.StrIdConceptoPago });
        $("#txtConceptoPago_Descripcion").dxTextBox({ value: data.StrDescripcion });
        $("#txtConceptoPago_Tipo").dxSelectBox({ value: data.IntTipoConcepto });
        $("#txtConceptoPago_Valor").dxNumberBox({ value: data.IntValor });
        Set_txtMaestroConceptosPago_CuentaNIIF(data.StrCuentaNIIF);
        Set_txtMaestroConceptosPago_CuentaPCGA(data.StrCuentaPCGA);
        $("#txtConceptosPago_IntCartera").dxCheckBox({ value: data.IntCartera });
        $("#txtConceptosPago_ActualizaValor").dxCheckBox({ value: data.IntActualizaValor });
        $("#txtConceptosPago_ValidaSaldoCartera").dxCheckBox({ value: data.IntValidasaldocartera });

        try {

            $("#txtConceptoPago_Comision").dxRadioGroup({ value: Datos_ConceptoPago_IntComision[SeleccionarItem(Datos_ConceptoPago_IntComision, data.IntComision)].Codigo });
            $("#txtConceptoPago_Operacion").dxRadioGroup({ value: Datos_ConceptoPago_IntOperacion[SeleccionarItem(Datos_ConceptoPago_IntOperacion, data.IntOperacion)].Codigo });
        } catch (e) {

        }




        Proceso = "Editar";
        //Deshabilitamos el control de cógido
        $("#txtStrIdConceptoPago").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="Descripcion"]').focus();
        }, 500);
    }



    //Limpia la pantalla para crear nuevo registro
    LimpiarConceptosPago = function () {
        $("#txtStrIdConceptoPago").dxTextBox({ value: "" });
        $("#txtStrIdConceptoPago").dxTextBox({ disabled: false });
        $("#txtConceptoPago_Tipo").dxSelectBox({ value: false });
        $("#txtConceptoPago_Descripcion").dxTextBox({ value: "" });
        $("#txtConceptoPago_Valor").dxNumberBox({ value: "" });
        Set_txtMaestroConceptosPago_CuentaNIIF("");
        Set_txtMaestroConceptosPago_CuentaPCGA("");
        $("#txtConceptosPago_IntCartera").dxCheckBox({ value: false });
        $("#txtConceptosPago_ActualizaValor").dxCheckBox({ value: false });
        $("#txtConceptosPago_ValidaSaldoCartera").dxCheckBox({ value: false });
        $("#txtConceptoPago_Comision").dxRadioGroup({ value: false });
        $("#txtConceptoPago_Operacion").dxRadioGroup({ value: false });


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }


    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoConceptosPagoGlobal != undefined && CodigoConceptosPagoGlobal != "") {
                AlmacenConceptosPago.byKey(CodigoConceptosPagoGlobal)
                    .done(function (data) {
                        //abrirModal('modal_ConceptosPago');
                        $("#PnlgridConceptosPago").hide();
                        $("#PnlGestionConceptosPago").show();
                        $rootScope.editarConceptosPago(data);
                    })
                    .fail(function (error) {
                        console.log(error);
                    });
            }
        }

    });



});


var datos_IntComision = [
{ Codigo: 0, Descripcion: 'Suma', },
{ Codigo: 1, Descripcion: 'Suma Iva', },
{ Codigo: 2, Descripcion: 'Resta', },
{ Codigo: 3, Descripcion: 'Ninguna', },
];

var datos_IntOperacion = [
{ Codigo: 0, Descripcion: 'Suma', },
{ Codigo: 1, Descripcion: 'Resta', },
{ Codigo: 2, Descripcion: 'Ninguna', },
];


//Gestionar consulta y edición
function ConceptosPagoIrAConsulta() {
    $("#PnlgridConceptosPago").show();
    $("#PnlGestionConceptosPago").hide();
}

function ConceptosPagoIrAGestion() {
    $("#PnlgridConceptosPago").hide();
    $("#PnlGestionConceptosPago").show();
}
