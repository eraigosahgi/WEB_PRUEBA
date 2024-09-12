//DevExpress.localization.locale(navigator.language);

var FormasPago = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoFormaPagoGlobal;

FormasPago_Storage = [];
AlmacenFormasPago = new DevExpress.data.ArrayStore({
    key: "IntIdFormaPago",
    data: FormasPago_Storage
});

app.controller('ConsultaFormasPagoController', function ConsultaFormasPagoController($scope, $rootScope, $location, SrvFormasPago) {

    Maestro_FormasPago_Obtener();

    function Maestro_FormasPago_Obtener() {
        $("#gridFormasPago").dxDataGrid({});
        FormasPago_Storage = [];
        AlmacenFormasPago = new DevExpress.data.ArrayStore({
            key: "IntIdFormaPago",
            data: FormasPago_Storage,
            onPush: function (changes) {
                $("#gridFormasPago").dxDataGrid("instance").refresh();
            },
        });
        SrvFormasPago.Obtener().then(function (response) {
            $rootScope.consultarFormasPago(response);
        });
    }

    $scope.CodigoFormaPago;

    //Consultar FormasPago
    $rootScope.consultarFormasPago = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        FormasPago = data;
        $rootScope.cargarFormasPago(FormasPago);
        $("#gridFormasPago").dxDataGrid({
            dataSource: {
                store: AlmacenFormasPago,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "FormasPago",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IntIdFormaPago"],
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
            onContentReady: function (e) {

            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            Maestro_FormasPago_Obtener();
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
				            FormasPagoIrAGestion();
				            $rootScope.nuevaFormaPago();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoFormaPagoGlobal = e.row.key;
                } catch (e) {
                    $("#gridFormasPago").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			{
			    caption: "Gestión",
			    width: 100,
			    showInColumnChooser: false,
			    cellTemplate: function (container, options) {

			        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			        $("<div style='text-align: center;'>")
                        .append(
                            $("<a style='color:#0f0f0f; scale: 1.2; padding: 0px 10px 0px 0px; display: inline-block; text-decoration: none;  margin-right:10px; visibility:visibility'  title='Ver' class='dx-link dx-link-edit dx-icon-info'></a>&nbsp;&nbsp; ").dxButton({
                                elementAttr: { title: "Ver" },
                                onClick: function () {
                                    FormasPagoIrAGestion();
                                    $rootScope.editarFormaPago(options.data, true);
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                        )
						.append(
							$("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							    elementAttr: { title: "Editar" },
							    onClick: function () {
							        FormasPagoIrAGestion();
							        $rootScope.editarFormaPago(options.data);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					    )
					    .append(
							$("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							    elementAttr: { title: "Eliminar" },
							    onClick: function () {
							        //Eliminar
							        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdFormaPago + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarFormaPago, options.data.IntIdFormaPago);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					    )
						.append($(""))
						.appendTo(container);
			    }
			},
			{
			    caption: "Código",
			    dataField: "IntIdFormaPago",
			    dataType: "string"
			}, {
			    caption: "Descripción",
			    dataField: "StrDescripcion",
			    dataType: "string"
			}, {
			    caption: "Grupo",
			    dataField: "IntFpGrupo",
			    dataType: "int",
			    lookup: {
			        dataSource: DevExpress.data.AspNet.createStore({
			            loadUrl: sessionStorage.getItem("RutaServicios") + '/api/DatosFijos/ConsultarFormaPagoNew/',
			            loadParams: { select: "['Codigo','Descripcion']" },
			            onBeforeSend: function (method, ajaxOptions) {
			                ajaxOptions.headers = {
			                    'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
			                };
			            }
			        }),
			        valueExpr: 'Codigo',
			        displayExpr: 'Descripcion'
			    }
			}, {
			    caption: "Consulta",
			    dataField: "IntConsulta",
			    dataType: "boolean"
			}, {
			    caption: "Código DIAN",
			    dataField: "StrCodigoDIAN",
			    dataType: "string",
			    lookup: {
			        dataSource: DevExpress.data.AspNet.createStore({
			            key: 'StrIdCodigo',
			            loadUrl: sessionStorage.getItem("RutaServicios") + '/api/FEListasApi/ConsultarListaNew?codigo_lista=2',
			            loadParams: { select: "['CodigoItem','DescripcionItem']" },
			            onBeforeSend: function (method, ajaxOptions) {
			                ajaxOptions.headers = {
			                    'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
			                };
			            }
			        }),
			        valueExpr: 'CodigoItem',
			        displayExpr: 'DescripcionItem'
			    }
			}]
        });
    }

    //Eliminar FormaPago
    $rootScope.EliminarFormaPago = function (FormaPago) {
        SrvFormasPago.Eliminar(FormaPago).then(function (data) {
            AlmacenFormasPago.push([{
                type: "remove",
                key: FormaPago
            }]);
        });
    }

    //Boton actualizar
    $("#BtnActualizarFormaPago").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_FormasPago_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarFormasPago = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                FormasPago_Storage = d;
                AlmacenFormasPago.push([{ type: "insert", data: FormasPago_Storage }]);
            });
        }
    }

});

//Controlador de gestión de la FormaPago
app.controller('GestionFormasPagoController', function GestionFormasPagoController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvFormasPago) {

    var Datos_FormaPago_StrCodigoDIAN = null,
		Datos_FormaPago_StrDescripcion = "",
		Datos_FormaPago_IntFpGrupo = 0,
		Datos_FormaPago_IntConsulta = 0,
		Datos_FormaPago_IntDescuento = 0,
        Datos_FormaPago_IntComision = 0,
		Datos_FormaPago_IntFpPuntosColombia,
		Datos_FormaPago_IntIdFormaPago = 0,
		Datos_FormaPago_IntPos = 0,
		Datos_FormaPago_IntRetencion = 0,
        Datos_FormaPago_Banco = 0,
        Datos_FormaPago_FPagoDian = 0
    Proceso = "Nuevo";

    var ValidarGestionFormasPago = "ValidarGestionFormasPago";
    $("#summary_FormasPago").dxValidationSummary({ validationGroup: ValidarGestionFormasPago });

    // Código
    $("#txtFormaPago_Id").dxTextBox({
        label: "Código",
        name: "controlCodigo",
        tabIndex: 23101430,
        accessKey: "IntIdFormaPago",
        onValueChanged: function (data) {
            Datos_FormaPago_IntIdFormaPago = parseInt(data.value);

            // Validar campo vacío
            if (Datos_FormaPago_IntIdFormaPago == '' || Datos_FormaPago_IntIdFormaPago == null || Datos_FormaPago_IntIdFormaPago.length > 4) {
                $('#txtFormaPago_Id').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFormasPago,
                    validationRules: [
                        {
                            type: "required",
                            message: "Código requerido(a)"
                        },
                        {
                            type: "stringLength",
                            max: 4,
                            min: 0,
                            message: "El código no permite más 4 caracteres"
                        },
                        {
                            type: "pattern",
                            pattern: "^[0-9]+$",
                            message: "El código no debe contener letras ni caracteres especiales."
                        }
                    ]
                });
            }
        },
        //onFocusOut: function (data) {
        //	if (Proceso == "Nuevo") {
        //		MaestroExiste(AlmacenFormasPago, "IntIdFormaPago", "StrDescripcion", data.component._changedValue);
        //	}
        //}
    }).dxValidator({
        validationGroup: ValidarGestionFormasPago,
        validationRules: [
            {
                type: "required",
                message: "Código requerido(a)"
            },
            {
                type: "stringLength",
                max: 4,
                min: 0,
                message: "El código no permite más 4 caracteres"
            },
            {
                type: "pattern",
                pattern: "^[0-9]+$",
                message: "El código no debe contener letras ni caracteres especiales."
            }
        ]
    });

    // Descripción
    $("#txtFormaPago_Descripcion").dxTextBox({
        label: "Descripción",
        name: "controlDescripcion",
        tabIndex: 23101431,
        onValueChanged: function (data) {
            Datos_FormaPago_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_FormaPago_StrDescripcion == '' || Datos_FormaPago_StrDescripcion == null || Datos_FormaPago_StrDescripcion.length > 50) {
                $('#txtFormaPago_Descripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFormasPago,
                    validationRules: [
                        {
                            type: "required",
                            message: "Descripción requerido(a)"
                        },
                        {
                            type: "stringLength",
                            max: 50,
                            min: 0,
                            message: "El campo descripción no permite más 50 caracteres"
                        }
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionFormasPago,
        validationRules: [
            {
                type: "required",
                message: "Descripción requerido(a)"
            },
            {
                type: "stringLength",
                max: 50,
                min: 0,
                message: "El campo descripción no permite más 50 caracteres"
            }
        ]
    });

    // Grupo
    CargarListaLookup("/api/DatosFijos/ConsultarFormaPagoNew/", "txtFormaPago_Grupo", "", "Codigo", "Descripcion", 23101432);
    $("#txtFormaPago_Grupo").dxLookup({
        label: "Grupo",
        tabIndex: 23101432,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            Datos_FormaPago_IntFpGrupo = e.value;

            // Validar campo vacío
            if (Datos_FormaPago_IntFpGrupo == '' || Datos_FormaPago_IntFpGrupo == null) {
                $('#txtFormaPago_Grupo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionFormasPago,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Grupo requerido(a)'
                        },
                    ]
                });
            }
        },
        onClosed: function (data) {
            var index = $("#txtFormaPago_Grupo").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
    }).dxValidator({
        validationGroup: ValidarGestionFormasPago,
        validationRules: [
            {
                type: 'required',
                message: 'Grupo requerido(a)'
            },
        ]
    });

    // Puntos Colombia
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Puntos Colombia',
        Nombre: 'FormaPagoPuntosC',
        urlapi: '/api/DatosFijos/ConsultarFormaPagoPColombiaNew/',
        ValidarVacio: true,
        //index: 23101433,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "Codigo",
        Campo_Descripcion: "Descripcion",
    }).then(function (Datos) {
        $scope.txtFormaPago_PuntosColombia = Datos;
    });

    // % Com.Banco
    $("#txtFormaPago_ComBanco").dxNumberBox({
        //tabIndex: 23101434,
        format: "#0,##%",
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales
        },
        onValueChanged: function (data) {
            Datos_FormaPago_IntComision = data.value;
        }
    });

    // % Ret.Banco
    $("#txtFormaPago_RetBanco").dxNumberBox({
        //tabIndex: 23101435,
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales
        },
        onValueChanged: function (data) {
            Datos_FormaPago_IntRetencion = data.value;
        }
    });

    // POS táctil
    $("#txtFormaPago_PosTactil").dxCheckBox({
        //tabIndex: 23101437,
        text: 'POS táctil',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_FormaPago_IntPos = data.value;
        }
    });

    // Forma de Pago DIAN
    CargarListaLookup("/api/FEListasApi/ConsultarListaNew?codigo_lista=2", "txt_lista_FormaPagoFPagoDian", "", "CodigoItem", "DescripcionItem", 23101433);
    $("#txt_lista_FormaPagoFPagoDian").dxLookup({
        label: "Código DIAN",
        tabIndex: 23101433,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            Datos_FormaPago_FPagoDian = e.value;
        },
        onClosed: function (data) {
            var index = $("#txt_lista_FormaPagoFPagoDian").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
    });

    // Banco
    CargarListaLookup("/api/Bancos/ConsultarNew?valida_permiso=false", "FormasPago_Banco", "Bancos", "StrIdBanco", "StrDescripcion", 23101435);
    $("#FormasPago_Banco").dxLookup({
        label: "Banco",
        tabIndex: 23101434,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            Datos_FormaPago_Banco = e.value;

            // Validar campo vacío
            if (Datos_FormaPago_Banco == '' || Datos_FormaPago_Banco == null) {
                $('#FormasPago_Banco').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionFormasPago,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Banco requerido(a)'
                        },
                    ]
                });
            }
        },
        onClosed: function (data) {
            var index = $("#FormasPago_Banco").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
    }).dxValidator({
        validationGroup: ValidarGestionFormasPago,
        validationRules: [
            {
                type: 'required',
                message: 'Banco requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Consulta
    $("#txtFormaPago_Consulta").dxCheckBox({
        //tabIndex: 23101436,
        tabIndex: 23101435,
        text: 'Consulta',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_FormaPago_IntConsulta = data.value;
        }
    });

    // Botón Guardar
    $("#BtnGuardarFormaPago").dxButton({
        tabIndex: 23101436,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionFormasPago,
        onClick: function (e) {

            // Validar campo vacío
            if (Datos_FormaPago_IntIdFormaPago == '' || Datos_FormaPago_IntIdFormaPago == null || Datos_FormaPago_IntIdFormaPago.length > 4) {
                $('#txtFormaPago_Id').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFormasPago,
                    validationRules: [
                        {
                            type: "required",
                            message: "Código requerido(a)"
                        },
                        {
                            type: "stringLength",
                            max: 4,
                            min: 0,
                            message: "El código no permite más 4 caracteres"
                        },
                        {
                            type: "pattern",
                            pattern: "^[0-9]+$",
                            message: "El código no debe contener letras ni caracteres especiales."
                        }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_FormaPago_StrDescripcion == '' || Datos_FormaPago_StrDescripcion == null || Datos_FormaPago_StrDescripcion.length > 50) {
                $('#txtFormaPago_Descripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionFormasPago,
                    validationRules: [
                        {
                            type: "required",
                            message: "Descripción requerido(a)"
                        },
                        {
                            type: "stringLength",
                            max: 50,
                            min: 0,
                            message: "El campo descripción no permite más 50 caracteres"
                        }
                    ]
                });
            }


            // Validar campo vacío
            if (Datos_FormaPago_IntFpGrupo == '' || Datos_FormaPago_IntFpGrupo == null) {
                $('#txtFormaPago_Grupo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionFormasPago,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Grupo requerido(a)'
                        },
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_FormaPago_Banco == '' || Datos_FormaPago_Banco == null) {
                $('#FormasPago_Banco').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionFormasPago,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Banco requerido(a)'
                        },
                    ]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarFormaPago();
            }
        }
    });

    //Guardar FormaPago
    function GuardarFormaPago() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjFormasPago = ({
                IntComision: Datos_FormaPago_IntComision,
                IntConsulta: Datos_FormaPago_IntConsulta,
                IntDescuento: Datos_FormaPago_IntDescuento,
                IntFpGrupo: Datos_FormaPago_IntFpGrupo,
                IntFpPuntosColombia: txt_hgi_FormaPagoPuntosC,
                IntIdFormaPago: Datos_FormaPago_IntIdFormaPago,
                IntPos: Datos_FormaPago_IntPos,
                IntRetencion: Datos_FormaPago_IntRetencion,
                StrCodigoDIAN: Datos_FormaPago_FPagoDian,
                StrDescripcion: Datos_FormaPago_StrDescripcion,
                StrIdBancoFPago: Datos_FormaPago_Banco,
            });

            var existe_formapago = MaestroExiste(AlmacenFormasPago, "IntIdFormaPago", "StrDescripcion", Datos_FormaPago_IntIdFormaPago.toString());

            if (!existe_formapago) {
                SrvFormasPago.Guardar(ObjFormasPago).then(function (data) {
                    data = data.Datos;
                    var NuevaFormaPago = [{
                        IntComision: data.IntComision,
                        IntConsulta: data.IntConsulta,
                        IntDescuento: data.IntDescuento,
                        IntFpGrupo: data.IntFpGrupo,
                        IntFpPuntosColombia: data.IntFpPuntosColombia,
                        IntIdFormaPago: data.IntIdFormaPago,
                        IntPos: data.IntPos,
                        IntRetencion: data.IntRetencion,
                        StrCodigoDIAN: data.StrCodigoDIAN,
                        StrDescripcion: data.StrDescripcion,
                        StrIdBancoFPago: data.StrIdBancoFPago,
                    }];

                    CodigoFormaPagoGlobal = data.IntIdFormaPago;
                    $rootScope.cargarFormasPago(NuevaFormaPago);
                    FocoRegistro(data.IntIdFormaPago);

                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                    FormasPagoIrAConsulta();
                }, function (response) {
                    $('#txtStrIdFormaPago').focus();
                });
            }
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjFormasPago = ({
                IntComision: Datos_FormaPago_IntComision,
                IntConsulta: Datos_FormaPago_IntConsulta,
                IntDescuento: Datos_FormaPago_IntDescuento,
                IntFpGrupo: Datos_FormaPago_IntFpGrupo,
                IntFpPuntosColombia: txt_hgi_FormaPagoPuntosC,
                IntIdFormaPago: Datos_FormaPago_IntIdFormaPago,
                IntPos: Datos_FormaPago_IntPos,
                IntRetencion: Datos_FormaPago_IntRetencion,
                StrCodigoDIAN: Datos_FormaPago_FPagoDian,
                StrDescripcion: Datos_FormaPago_StrDescripcion,
                StrIdBancoFPago: Datos_FormaPago_Banco,
            });

            SrvFormasPago.Editar(ObjFormasPago, CodigoFormaPagoGlobal).then(function (data) {
                data = data.Datos;
                var FormaPagoActualizada = {
                    IntComision: data.IntComision,
                    IntConsulta: data.IntConsulta,
                    IntDescuento: data.IntDescuento,
                    IntFpGrupo: data.IntFpGrupo,
                    IntFpPuntosColombia: data.IntFpPuntosColombia,
                    IntIdFormaPago: data.IntIdFormaPago,
                    IntPos: data.IntPos,
                    IntRetencion: data.IntRetencion,
                    StrCodigoDIAN: data.StrCodigoDIAN,
                    StrDescripcion: data.StrDescripcion,
                    StrIdBancoFPago: data.StrIdBancoFPago,
                };

                //Validamos si cambio la clave primaria del Maestro
                if (data.IntIdFormaPago != CodigoFormaPagoGlobal) {

                    //Eliminamos la FormaPago
                    AlmacenFormasPago.push([{
                        type: "remove",
                        key: CodigoFormaPagoGlobal
                    }]);
                    //Se carga nuevamente la FormaPago					
                    $rootScope.cargarFormasPago([FormaPagoActualizada]);
                } else {
                    //Si solo cambio datos de la FormaPago, entonces solo hacemos update
                    AlmacenFormasPago.push([{
                        type: "update",
                        key: CodigoFormaPagoGlobal,
                        data: FormaPagoActualizada
                    }]);
                }
                CodigoFormaPagoGlobal = data.IntIdFormaPago;
                limpiarFormaPago();
                FocoRegistro(data.IntIdFormaPago);

                //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                FormasPagoIrAConsulta();
            }, function (response) {
                $('#txtStrIdFormaPago').focus();
            });
        }
    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridFormasPago").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaFormaPago = function () {
        limpiarFormaPago();
        Proceso = "Nuevo";
        $('input[accesskey="IntIdFormaPago"]').attr('id', 'txtIntIdFormaPago');
        setTimeout(function () {
            $('#txtIntIdFormaPago').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarFormaPago = function (data, solo_ver) {

        //try {
        //	if (txt_Error_hgi_FormaPagoFPagoDian != "") {
        //		$("#lbl_Formas_de_Pago_Error_Serial_Factura").text(txt_Error_hgi_FormaPagoFPagoDian);
        //	}
        //} catch (e) {
        //	$("#lbl_Formas_de_Pago_Error_Serial_Factura").text(txt_Error_hgi_FormaPagoFPagoDian);
        //}

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoFormaPagoGlobal = data.IntIdFormaPago;
        $("#txtFormaPago_Id").dxTextBox({ value: data.IntIdFormaPago, disabled: true }).dxValidator({ validationRules: [] });
        $("#txtFormaPago_Descripcion").dxTextBox({ value: data.StrDescripcion, disabled: solo_ver }).dxValidator({ validationRules: [] });
        $('#txtFormaPago_Grupo').dxLookup({ value: (data.IntFpGrupo != null) ? data.IntFpGrupo.toString() : "", disabled: solo_ver }).dxValidator({ validationRules: [] });

        Bloquear_FormaPagoPuntosC();
        $("#txtFormaPago_ComBanco").dxNumberBox({ value: data.IntComision, disabled: true });
        $("#txtFormaPago_RetBanco").dxNumberBox({ value: data.IntRetencion, disabled: true });
        $("#txtFormaPago_PosTactil").dxCheckBox({ value: data.IntPos, disabled: true });

        $('#txt_lista_FormaPagoFPagoDian').dxLookup({ value: data.StrCodigoDIAN, disabled: solo_ver });
        $('#FormasPago_Banco').dxLookup({ value: data.StrIdBancoFPago, disabled: solo_ver }).dxValidator({ validationRules: [] });
        $("#txtFormaPago_Consulta").dxCheckBox({ value: data.IntConsulta, disabled: solo_ver });

        Proceso = "Editar";
        $('input[accesskey="IntIdFormaPago"]').attr('id', 'txtIntIdFormaPago');

        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);

        $("#BtnGuardarFormaPago").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

    }

    limpiarFormaPago = function () {

        $("#txtFormaPago_Id").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtFormaPago_Descripcion").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $('#txtFormaPago_Grupo').dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });

        Set_FormaPagoPuntosC("");
        Bloquear_FormaPagoPuntosC();
        $("#txtFormaPago_ComBanco").dxNumberBox({ value: 0, disabled: true });
        $("#txtFormaPago_RetBanco").dxNumberBox({ value: 0, disabled: true });
        $("#txtFormaPago_PosTactil").dxCheckBox({ value: false, disabled: true });

        $("#txtFormaPago_Consulta").dxCheckBox({ value: false, disabled: false });
        $('#txt_lista_FormaPagoFPagoDian').dxLookup({ value: 1, disabled: false });
        $('#FormasPago_Banco').dxLookup({ value: null, disabled: false }).dxValidator({ validationRules: [] });

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarFormaPago").dxButton({
            visible: true
        });
    }

    $("#BtnCancelarFormaPago").dxButton({
        tabIndex: -1,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            FormasPagoIrAConsulta();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoFormaPagoGlobal != undefined && CodigoFormaPagoGlobal != "") {
                AlmacenFormasPago.byKey(CodigoFormaPagoGlobal)
					.done(function (data) {
					    FormasPagoIrAGestion();
					    $rootScope.editarFormaPago(CodigoFormaPagoGlobal, data.StrDescripcion, data.StrCodigoDIAN);
					}).fail(function (error) {
					    console.log(error);
					});
            }
        }
    });
});


function Set_FormaPago_Banco(FormaPago_Banco) {
    $("#FormasPago_Banco").dxLookup({ value: FormaPago_Banco });
}

//Gestionar consulta y edición
function FormasPagoIrAConsulta() {
    $("#PnlGridFormasPago").show();
    $("#PnlGestionFormasPago").hide();
}

function FormasPagoIrAGestion() {
    $("#PnlGridFormasPago").hide();
    $("#PnlGestionFormasPago").show();
}
