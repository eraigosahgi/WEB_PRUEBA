
//variables globales del documento
var condocumento_idControlidCuenta = "";
var condocumento_detalle_activo = {};
var condocumento_detalle_pendiente = [];
var guardando_condetalle_en_proceso = false;
var ConDocumento_Indice = 100;
var EditandoDocumentoContable = false;
var detalle_comprobante_en_blanco = {
    habilitar_documento: true,
    detalles: [{
        "StrComprobante": "",
        "IntDocumento": "",
        "StrCuentaPCGA": "",
        "DescripcionPCGA": "",
        "StrCuentaNIIF": "",
        "DescripcionNIIF": "",
        "StrDetalle": "",
        "StrTercero": "0",
        "StrNombre": "",
        "StrReferencia": "0",
        "IntDebito": 0,
        "IntCredito": 0,
        "IntBase": 0,
        "IntBase2": 0,
        "IdSeguridad": "",
        "IntId": 0
    }]
};
var txt_hgi_ConDocumento_Gestion_Comprobante = "";
var txt_hgi_ConDocumento_fecha = new Date().toDateString();
var configuracion_comprobante_condocumento = { modo_contable_empresa: "0", modo_contable_usuario: "0", configuracion_comprobante_condocumento: 0, fecha_inicial_periodo: txt_hgi_ConDocumento_fecha };
var condocumento_maneja_consecutivo = false;
var txt_hgi_ConDocumento = "";
var txt_hgi_ConDocumento_idSeguridad = "";
var Datos_F4_PlanContable = [];
var Datos_F4_PlanContableEquivalente = [];
var txt_hgi_Duplicar_ConDocumento_Gestion_Comprobante;

var ConDocumentosGeneral = [];
AlmacenConDocumentosGeneral = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: ConDocumentosGeneral
});

//Controlador de consulta y gestión de ConDocumentos Contables
app.controller('ConDocumentosConsultaController', function ConDocumentosConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvConDocumentos, SrvComprobantes) {

    var txtConDocumento_Lista_Comprobantes = "";
    var txtConDocumento_Numero_ConDocumento = "";
    var fecha_inicio = new Date().toDateString();
    var fecha_fin = new Date().toDateString();

    var now = new Date().toDateString();

    $("#ConDocumento_Consulta_FechaInicial").dxDateBox({
        label: "Fecha Inicial",
        value: now,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            fecha_inicio = new Date(data.value).toDateString();
            $("#ConDocumento_Consulta_FechaFinal").dxDateBox({ min: fecha_inicio });
        }
    });

    $("#ConDocumento_Consulta_FechaFinal").dxDateBox({
        label: "Fecha Final",
        value: now,
        width: '100%',
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (data) {
            fecha_fin = new Date(data.value).toDateString();
            $("#ConDocumento_Consulta_FechaInicial").dxDateBox({ max: fecha_fin });
        }
    });

    $("#filtros_ConDocumento_NumeroConDocumento").dxNumberBox({
        label: "Documento",
        onValueChanged: function (data) {
            txtConDocumento_Numero_ConDocumento = data.value;
        }
    });

    $scope.ButtonOptionsConsultarConDocumento = {
        text: 'Consultar',
        type: 'default',
        tabIndex: 5,
        onClick: function (e) {
            ObtenerConDocumentos(txtConDocumento_Lista_Comprobantes, fecha_inicio, fecha_fin, txtConDocumento_Numero_ConDocumento);

            var filtros = {
                Comprobantes: (txtConDocumento_Lista_Comprobantes == undefined || txtConDocumento_Lista_Comprobantes == "") ? "" : txtConDocumento_Lista_Comprobantes,
                fecha_inicio: new Date(fecha_inicio).toDateString(),
                fecha_fin: new Date(fecha_fin).toDateString(),
                ConDocumento: (txtConDocumento_Numero_ConDocumento == undefined || txtConDocumento_Numero_ConDocumento == "") ? "" : txtConDocumento_Numero_ConDocumento
            };
            //var filtrojson = JSON.stringify(filtros);
            //sessionStorage.setItem("Filtro_ConDocumentos", filtrojson);
        }
    };

    $scope.ButtonOptionsLimpiarFiltroConDocumento = {
        icon: "clearformat",
        tabIndex: 6,
        onClick: function (e) {
            sessionStorage.removeItem("Filtro_ConDocumentos");
            $("#filtros_ConDocumento_Comprobante").dxDropDownBox({ value: "" });
            txtConDocumento_Lista_Comprobantes = "";
            $("#filtros_ConDocumento_NumeroConDocumento").dxNumberBox({ value: "" });
            $("#ConDocumento_Consulta_FechaInicial").dxDateBox({ value: new Date().toDateString() });
            $("#ConDocumento_Consulta_FechaFinal").dxDateBox({ value: new Date().toDateString() });

        },
        onInitialized: function (e) {
            setTimeout(function () {
                $('div[data-dx-button="ButtonOptionsLimpiarFiltro"]').prop('title', 'Limpiar Filtros');
            }, 1000);
        }
    };


    //Carga de Comprobantes
    SrvComprobantes.ObtenerSinPermiso().then(function (datos) {
        var ConDocumentosDatosComprobantes = function () {
            return new DevExpress.data.CustomStore({
                loadMode: "raw",
                key: "Codigo",
                load: function () {
                    return JSON.parse(JSON.stringify(datos));
                }
            });
        };

        $("#filtros_ConDocumento_Comprobante").dxDropDownBox({
            label: "Comprobantes",
            dropDownOptions: { width: 500 },
            valueExpr: "Codigo",
            placeholder: "Seleccione un Item",
            displayExpr: "Descripcion",
            showClearButton: true,
            dataSource: ConDocumentosDatosComprobantes(),
            contentTemplate: function (e) {
                var value = e.component.option("value"),
					$dataGrid = $("<div>").dxDataGrid({
					    dataSource: e.component.option("dataSource"),
					    allowColumnResizing: true,
					    columns:
						[{
						    caption: "Id",
						    dataField: "Codigo",
						    width: "15%"
						},
						{
						    caption: "Descripción",
						    dataField: "Descripcion",
						    title: "Descripcion",

						}],
					    hoverStateEnabled: true,
					    paging: { enabled: true, pageSize: 10 },
					    filterRow: { visible: true },
					    scrolling: { mode: "virtual" },
					    height: 300,
					    selection: { mode: "multiple" },
					    selectedRowKeys: value,
					    onSelectionChanged: function (selectedItems) {
					        var keys = selectedItems.selectedRowKeys;
					        e.component.option("value", keys);
					        txtConDocumento_Lista_Comprobantes = keys;
					    }
					});

                dataGrid = $dataGrid.dxDataGrid("instance");

                e.component.on("valueChanged", function (args) {
                    var value = args.value;
                    dataGrid.selectRows(value, false);

                    $("#filtros_ConDocumento_Comprobante").dxDropDownBox({
                        buttons: [{
                            name: "btnaceptar",
                            location: "before",
                            options: {
                                icon: "check",
                                type: "default",
                                visible: true,
                                onClick: function () {
                                    $("#filtros_ConDocumento_Comprobante").dxDropDownBox("instance").close();
                                    $("#filtros_ConDocumento_Comprobante").dxDropDownBox({
                                        buttons: [{
                                            options: {
                                                visible: false,
                                            }
                                        }]
                                    });
                                }
                            }
                        }]
                    });
                });

                return $dataGrid;
            }
        });

        $("#ConDocumento_Consulta_FechaInicial").dxDateBox({ value: new Date().toDateString() });
        $("#ConDocumento_Consulta_FechaFinal").dxDateBox({ value: new Date().toDateString() });
    });

    //Obtener lista de ConDocumentos
    function ObtenerConDocumentos(Comprobantes, f_inicio, f_fin, ConDocumento) {
        SrvConDocumentos.ObtenerGeneral(Comprobantes, f_inicio, f_fin, ConDocumento).then(function (ConDocumentos) {

            var existe_diferencia = false;
            var Eliminar = ConDocumentos.Eliminar;
            var Editar = ConDocumentos.Editar;
            var Agregar = ConDocumentos.Ingresar;
            var Imprimir = ConDocumentos.Imprimir;

            ConDocumentos = ConDocumentos.Datos;

            AlmacenConDocumentosGeneral = new DevExpress.data.ArrayStore({
                key: "IdSeguridad",
                data: ConDocumentos
            });

            $("#ListagridConDocumentos").dxDataGrid({
                "export": {
                    enabled: true,
                    fileName: "ConDocumentos",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                dataSource: {
                    store: AlmacenConDocumentosGeneral,
                    reshapeOnPush: true
                },
                //dataSource: ConDocumentos,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                allowColumnResizing: true,
                keyExpr: "IdSeguridad",
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: Agregar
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
                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({

                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                ObtenerConDocumentos(txtConDocumento_Lista_Comprobantes, fecha_inicio, fecha_fin, txtConDocumento_Numero_ConDocumento);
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
					            ConDocumentosIrAGestion();
					            $("#ConDocumento_Gestion_Comprobante").dxLookup("instance").focus();
					            $("#ConDocumento_Gestion_Comprobante").dxLookup({ value: "" })
					            LimpiarConDocumento();
					        }
					    }
					})
                },
                onContentReady: function (e) {
                    if (existe_diferencia) {
                        $(".DifenciaConDocumentos").attr("class", "ExisteDifenciaConDocumentos");
                    }
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoCuentaGlobal = e.row.key;
                    } catch (e) {
                        $("#ListagridConDocumentos").dxDataGrid("instance").refresh();
                    }
                }, onCellPrepared: function (options) {
                    var fieldData = options.value,
						fieldHtml = "";
                    try {

                        if (options.column.dataField == "credito" || options.column.dataField == "debito") {
                            if (fieldData != undefined) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }

                        if (options.column.dataField == "diferencia") {
                            if (fieldData != undefined) {
                                if (fieldData != 0) {
                                    existe_diferencia = true;
                                }
                            }
                        }


                    } catch (err) {
                    }

                },
                columns: [
				{
				    caption: "Gestión",
				    width: 70,
				    showInColumnChooser: false,
				    cellTemplate: function (container, options) {


				        //var linkPDF = (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF != "") ? '<a style="margin-top:-15px; margin-left:10px; display: inline-block;"   href="' + options.data.facturae.StrRutaPDF + '" target="_blank"; class="icon-file-pdf" title="ver PDF"></a>' : ""
				        var linkPDF;

				        if (Imprimir) {
				            linkPDF = '<a style="margin-left:10px; cursor:pointer;" title="Imprimir" class="icon-file-pdf" title="Ver PDF"></a>';
				        }

				        try {
				            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
				        } catch (e) { }

				        try {
				            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";
				        } catch (e) { }

				        $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                        .append(
                            $("<a style='scale: 1.2; text-decoration: none; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                elementAttr: { title: "Ver" },
                                onClick: function () {
                                    LimpiarConDocumento();
                                    $("#ConDocumento_Gestion_Comprobante").dxLookup({ value: "" })
                                    ConDocumentosIrAGestion();

                                    EditandoDocumentoContable = true;
                                    $("#ConDocumento_Gestion_Comprobante").dxLookup({ value: options.data.StrComprobante })

                                    $("#txtConDocumentoGestion").focus();
                                    $("#txtConDocumentoGestion").val(options.data.IntDocumento);
                                    //txt_hgi_ConDocumento = options.data.IntDocumento;
                                    //ConsultarConDocumento(options.data.IntDocumento);
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append(
								$(linkPDF).dxButton({
								    elementAttr: { title: "Imprimir" },
								    onClick: function () {
								        //imprimir comprobante
								        if (options.data.IdSeguridad == null) {
								            LoadSwalBasic('error', 'Proceso', "Documento sin Id de Seguridad", 'btn btn-danger', 'Aceptar');
								        } else {
								            $.ajax({
								                url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
								                headers:
												{
												    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
												},
								                success: function (datos) {

								                    OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
								                        auth: JSON.stringify(datos),
								                        id_seguridad: options.data.IdSeguridad,
								                        tipo_documento: 4
								                    });
								                }
								            });
								        }
								    }
								}).removeClass("dx-button dx-button-normal dx-widget")
						).append()
							.append($(""))
							.appendTo(container);
				    }
				},
				{
				    caption: "Fecha",
				    dataField: "DatFecha",
				    dataType: "date",
				    format: "yyyy-MM-dd",
				    width: '100px'
				},
				{
				    caption: "Comprobante",
				    dataField: "Comprobante",
				    dataType: "string",
				    cellTemplate: function (container, options) {
				        $("<div> " + options.data.StrComprobante + " - " + options.data.Comprobante + "</div>").append().appendTo(container)
				    },
				},
				//Documento
				{
				    caption: "Documento",
				    dataField: "IntDocumento",
				    dataType: "string",
				},
				//Débito
				{
				    caption: "Débito",
				    dataField: "debito",
				},
				//Crédito
				{
				    caption: "Crédito",
				    dataField: "credito",
				},
				//Diferencia
				{
				    caption: "Diferencia",
				    dataField: "diferencia",
				    cellTemplate: function (container, options) {

				        if (options.value != 0) {
				            options.value = FormatoHgi.monto(options.value, ptro_gen_valor_decimales);
				            $("<div style='font-weight: 700; color: red;  padding:2px;'>")
							//$("<div style='background-color: red; color: white;  padding:2px;'>")
							.append(options.value)
							.appendTo(container);
				        } else {
				            options.value = FormatoHgi.monto(options.value, ptro_gen_valor_decimales);
				            $("<div>")
							.append(options.value)
							.appendTo(container);
				        }



				    },
				}
                ]
                //Totales
				, summary: {
				    totalItems: [

					{
					    column: "debito",
					    summaryType: "sum",
					    displayFormat: "{0}",
					    cssClass: "totalesConDocumentos",
					    customizeText: function (data) {
					        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
					    }
					},
					{
					    column: "credito",
					    summaryType: "sum",
					    displayFormat: "{0}",
					    cssClass: "totalesConDocumentos",
					    customizeText: function (data) {
					        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
					    }
					},
					{
					    name: "diferencia",
					    column: "diferencia",
					    summaryType: "sum",
					    displayFormat: "$ {0}",
					    cssClass: "DifenciaConDocumentos",
					    customizeText: function (data) {
					        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
					    }
					},

				    ],


				}

            });



        });
    }

    //if (sessionStorage.getItem("Filtro_ConDocumentos") != undefined) {
    //	//Consulta la información guarda en cache
    //	var datos = JSON.parse(sessionStorage.getItem("Filtro_ConDocumentos"));
    //	ObtenerConDocumentos(datos.Comprobantes, datos.fecha_inicio, datos.fecha_fin, datos.ConDocumento);

    //	setTimeout(function () {

    //		txtConDocumento_Lista_Comprobantes = datos.Comprobantes;
    //		$("#filtros_ConDocumento_Comprobante").dxDropDownBox({ value: datos.Comprobantes });
    //		$("#ConDocumento_Consulta_FechaInicial").dxDateBox({ value: new Date(datos.fecha_inicio).toDateString() });
    //		$("#ConDocumento_Consulta_FechaFinal").dxDateBox({ value: new Date(datos.fecha_fin).toDateString() });
    //		$("#filtros_ConDocumento_NumeroConDocumento").dxNumberBox({ value: datos.ConDocumento });

    //	}, 1000);
    //} else {
    //	//Consultar con la fecha actual por defecto
    ObtenerConDocumentos("", new Date().toDateString(), new Date().toDateString(), "", "");
    //}



    //Eliminar ConDocumento
    function EliminarConDocumento(IdSeguridad) {
        SrvConDocumentos.Eliminar(IdSeguridad).then(function (data) {
            ObtenerConDocumentos(txtConDocumento_Lista_Comprobantes, fecha_inicio, fecha_fin, txtConDocumento_Numero_ConDocumento);
        });
    }


});

app.controller('ConDocumentosGestionController', function ConDocumentosGestionController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvConDocumentos, SrvComprobantes) {

    // Botón Duplicar comprobante
    $scope.ButtonOptionsDuplicarConDocumento = {
        icon: "repeat",
        text: "Duplicar",
        tabIndex: 6,
        onClick: function (e) {
            AbrirModalDuplicarComprobante();
        },
        onInitialized: function (e) {
            setTimeout(function () {
                $('div[data-dx-button="ButtonOptionsDuplicarConDocumento"]').prop('title', 'Duplicar comprobante');
            }, 1000);
        }
    };

    //Comprobantes Duplicar
    CargarListaLookup("/api/Comprobantes/ConsultarNew?valida_permiso=false", "Duplicar_ConDocumento_Gestion_Comprobante", "Comprobantes", "StrIdComprobante", "StrDescripcion", 999);
    $("#Duplicar_ConDocumento_Gestion_Comprobante").dxLookup({
        label: "Comprobante",
        tabIndex: 999,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_Duplicar_ConDocumento_Gestion_Comprobante = e.value;
        },
    });

    //SrvListaGenerica.ObtenerFiltro({
    //    Titulo: "Comprobante",
    //    Nombre: 'Duplicar_ConDocumento_Gestion_Comprobante',
    //    urlapi: '/api/Comprobantes/ConsultarNew?valida_permiso=false',
    //    ValidarVacio: true,
    //    index: 90000,
    //    LargoCodigo: 3,
    //    LargoTexto: 9,
    //    Campo_Codigo: "StrIdComprobante",
    //    Campo_Descripcion: "StrDescripcion",
    //    //Grupo_Validacion: "ValidarGestionDuplicarConDocumento"
    //}).then(function (Datos) {
    //    $scope.Duplicar_ConDocumento_Gestion_Comprobante = Datos;
    //});

    $("#Duplicar_ConDocumento_Gestion_Documento").keydown(function (data) {

    });

    $("#txtConDocumentoDescripcionCuenta").dxLookup({
        dataSource: DevExpress.data.AspNet.createStore({
            key: "StrIdCuenta",
            loadUrl: sessionStorage.getItem("RutaServicios") + "api/PlanContable/ConsultarNew?valida_permiso=false",
            loadParams: { select: "[ 'StrIdCuenta','StrDescripcion']" },
            onBeforeSend: function (method, ajaxOptions) {
                ajaxOptions.headers = {
                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                };
            }
        }),
        valueExpr: "StrIdCuenta",
        displayExpr: "StrDescripcion",
        label: "Cuenta",
        value: "",
        placeholder: "",
        readOnly: true
    });

    $("#BtnGuardarConDocumento_Duplicar_Comprobante").dxButton({
        tabIndex: 90002,
        icon: "save",
        text: "Aceptar",
        type: "default",
        onClick: function (e) {
            if (txt_hgi_Duplicar_ConDocumento_Gestion_Comprobante) {
                if ($("#Duplicar_ConDocumento_Gestion_Documento").val()) {
                    SrvConDocumentos.DuplicarComprobante(txt_hgi_ConDocumento_Gestion_Comprobante, $("#txtConDocumentoGestion").val(), txt_hgi_Duplicar_ConDocumento_Gestion_Comprobante, $("#Duplicar_ConDocumento_Gestion_Documento").val()).then(function (data) {
                        DevExpress.ui.notify("Documento duplicado con éxito.", 'success', 3000);
                        $("#txtConDocumentoGestion").val(data.IntDocumento);
                        txt_hgi_ConDocumento = data.IntDocumento;
                        txt_hgi_ConDocumento_idSeguridad = data.IdSeguridad;
                        ConsultarConDocumentosDetalle(data);
                        LlenarEncabezado_ConDocumento(data);
                        setTimeout(function () {
                            $('input[accesskey="codigo_Cuenta"]:last').focus();
                        }, 500);

                        //Actualiza el grid de lista de documentos
                        AlmacenConDocumentosGeneral.push([{
                            type: "update",
                            key: txt_hgi_ConDocumento_idSeguridad,
                            data: data
                        }]);

                        $("#ListagridConDocumentos").dxDataGrid("instance").refresh();

                        cerrarModal('modal_ConDocumento_Duplicar_Comprobante');
                    });
                } else {
                    DevExpress.ui.notify("Debe seleccionar el documento referecencia", 'error', 3000);
                }
            } else {
                DevExpress.ui.notify("Debe seleccionar el comprobante referecencia", 'error', 3000);
            }

        },

    });

    $("#BtnCancelarConDocumento_Duplicar_Comprobante").dxButton({
        tabIndex: 503,
        icon: "close",
        text: "Cancelar",
        type: "normal",
        onClick: function (e) {
        }
    });

    function AbrirModalDuplicarComprobante() {

        if (txt_hgi_ConDocumento_Gestion_Comprobante) {
            if ($("#txtConDocumentoGestion").val()) {
                if (txt_hgi_ConDocumento_idSeguridad) {
                    $("#Duplicar_ConDocumento_Gestion_Comprobante").dxLookup({ value: txt_hgi_ConDocumento_Gestion_Comprobante })
                    $("#Duplicar_ConDocumento_Gestion_Documento").val($("#txtConDocumentoGestion").val());
                    abrirModal('modal_ConDocumento_Duplicar_Comprobante');
                    $("#txt_filtro_Duplicar_ConDocumento_Gestion_Comprobante").focus();
                } else {
                    DevExpress.ui.notify("Para duplicar el comprobante, debe crear el encabezado del documento.", 'error', 3000);
                }
            } else {
                DevExpress.ui.notify("Para duplicar el comprobante, debe crear el encabezado del documento.", 'error', 3000);
            }

        } else {
            DevExpress.ui.notify("Para duplicar el comprobante, debe crear el encabezado del documento.", 'error', 3000);
        }


    }

    //***************************************Duplicar Comprobante
    //Eliminar ConDocumento
    function EliminarConDocumento(IdSeguridad) {
        SrvConDocumentos.Eliminar(IdSeguridad).then(function (data) {
            ConDocumentosIrAConsulta();

            AlmacenConDocumentosGeneral.push([{
                type: "remove",
                key: IdSeguridad
            }]);

            $("#ListagridConDocumentos").dxDataGrid("instance").refresh();

        });
    }

    function RefrescarComprobanteContableNivel2(Codigo, condocumento_idControlidCuenta) {
        fLen = Datos_F4_PlanContable.length;
        var CuentaExiste = false;
        for (i = 0; i < fLen; i++) {
            if (Datos_F4_PlanContable[i].IdCuenta == Codigo) {

                if (Datos_F4_PlanContable[i].CuentaMovimiento) {

                    //Activar Campos
                    //Tercero
                    if (Datos_F4_PlanContable[i].Tercero == 0) {
                        $('#txtConDocumento_Detalle_Tercero_' + condocumento_idControlidCuenta).dxTextBox({ disabled: true });
                    } else {
                        $('#txtConDocumento_Detalle_Tercero_' + condocumento_idControlidCuenta).dxTextBox({ disabled: false });
                    }

                    //Documento Referencia
                    if (Datos_F4_PlanContable[i].Referencia == 0) {
                        $('#txtConDocumento_Detalle_Referencia_' + condocumento_idControlidCuenta).dxTextBox({ disabled: true });
                    } else {
                        $('#txtConDocumento_Detalle_Referencia_' + condocumento_idControlidCuenta).dxTextBox({ disabled: false });
                    }

                    //Documento Base
                    if (Datos_F4_PlanContable[i].Base == 0) {
                        $('#txtConDocumento_Detalle_Base_' + condocumento_idControlidCuenta).dxNumberBox({ disabled: true });
                    } else {
                        $('#txtConDocumento_Detalle_Base_' + condocumento_idControlidCuenta).dxNumberBox({ disabled: false });
                    }
                }
                break;
            }
        }
        return true;
    }

    function RefrescarComprobanteContable(condocumento_detalle) {

        var cant = condocumento_detalle.length;
        for (z = 0; z < cant; z++) {
            if (configuracion_comprobante_condocumento.modo_contable_usuario == "0") {

                try {
                    RefrescarComprobanteContableNivel2(condocumento_detalle[z].StrCuentaPCGA, (z + 1));
                } catch (e) {

                }
            } else {
                RefrescarComprobanteContableNivel2(condocumento_detalle[z].StrCuentaNIIF, (z + 1));
            }
        }


    }

    var ValidarGestionConDocumento = "ValidarGestionConDocumento";
    $("#summary_condocumento").dxValidationSummary({
        validationGroup: ValidarGestionConDocumento
    });

    var ValidarGestionConDocumentoDetalle = "ValidarGestionConDocumentoDetalle";

    $("#summary_condocumento_detalle").dxValidationSummary({
        validationGroup: ValidarGestionConDocumentoDetalle,
    });

    $('#lbltituloPagina').text("Documentos Contables");
    $('#lblRutaPagina').text("Documentos Contables");

    $("#txtConDocumentoDescripcionCredito").dxNumberBox({
        label: "Crédito",
        readOnly: true,
        value: 0,
        inputAttr: {
            style: "text-align:right;",
        }
    });

    $("#txtConDocumentoDescripcionDebito").dxNumberBox({
        label: "Débito",
        readOnly: true,
        value: 0,
        inputAttr: {
            style: "text-align:right;",
        }
    });

    $("#txtConDocumentoDescripcionDiferencia").dxNumberBox({
        label: "Diferencia",
        readOnly: true,
        value: 0,
        inputAttr: {
            style: "text-align:right;",
        },
        inputAttr: {
            style: "background-color: white; color:black; text-align:right;"
        },
    });

    // Comprobante encabezado
    CargarListaLookup("/api/Comprobantes/ConsultarNew?valida_permiso=false", "ConDocumento_Gestion_Comprobante", "Comprobantes", "StrIdComprobante", "StrDescripcion", 999);
    $("#ConDocumento_Gestion_Comprobante").dxLookup({
        label: "Comprobante",
        tabIndex: 999,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {

            txt_hgi_ConDocumento_Gestion_Comprobante = e.value;

            $("#ConDocumento_Gestion_Comprobante").dxLookup({
                validationMessagePosition: 'right'
            }).dxValidator({
                validationGroup: ValidarGestionConDocumento,
                validationRules: [{
                    type: "required",
                    message: "Debe seleccionar el comprobante"
                }]
            });

            TeclaEnterConDocumentoComprobantes();

        },
    });

    $("#txtConDocumentoGestion").keydown(function (data) {

        if (data.key == "Enter") {
            //Asignamos el valor del textbox a la variable
            txt_hgi_ConDocumento = $("#txtConDocumentoGestion").val();

            //Consultamos el documento
            if (txt_hgi_ConDocumento != "") {
                ConsultarConDocumento(txt_hgi_ConDocumento);
            } else {
                $("#Fecha_ConDocumento_Gestion_Comprobante_cursor").focus();
            }

        }
        if (data.key == "F8") {
            AbrirModalDuplicarComprobante();
        }
    });

    var now = new Date().toDateString();

    $("#Fecha_ConDocumento_Gestion_Comprobante").dxDateBox({
        label: "Fecha",
        value: now,
        displayFormat: "yyyy-MM-dd",
        tabIndex: 2,
        inputAttr: {
            id: "Fecha_ConDocumento_Gestion_Comprobante_cursor",
        },
        onValueChanged: function (data) {
            txt_hgi_ConDocumento_fecha = new Date(data.value).toDateString();
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                $("#BtnGuardarConDocumento").focus();
            }
        },
    }).dxValidator({
        validationGroup: "ValidarGestionConDocumento",
        validationRules: [
		{
		    type: "required",
		    message: "La fecha es requerida para crear o actualizar el documento"
		},
        ]
    });

    //Botoón guardar
    $("#BtnGuardarConDocumento").dxButton({
        icon: "save",
        text: "Guardar",
        type: "success",
        validationGroup: ValidarGestionConDocumento,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarEncabezadoConDocumento();
            } else {
                abrirModal("modal_ConDocumento_validacion");
            }
        },

    });

    $("#BtnEliminarConDocumento").dxButton({
        icon: "close",
        text: "Eliminar",
        type: "danger",
        visible: false,
        validationGroup: ValidarGestionConDocumento,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el documento: ' + $("#txtConDocumentoGestion").val() + ' ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarConDocumento, txt_hgi_ConDocumento_idSeguridad);
            } else {
                abrirModal("modal_ConDocumento_validacion");
            }
        }
    });

    //Eliminar Documento
    function EliminarDocumento(IdSeguridad) {
        SrvConDocumentos.Eliminar(IdSeguridad).then(function (data) {
            window.location.assign("../Masters/Master.html#!/Documentos");
        });
    }

    $("#BtnAtrasConDocumento").dxButton({
        icon: "undo",
        text: "Atras",
        type: "default",
        onClick: function (e) {
            ConDocumentosIrAConsulta();
        }
    });

    $("#BtnNuevoConDocumento").dxButton({
        icon: "add",
        text: "Nuevo",
        onClick: function (e) {

            $("#ConDocumento_Gestion_Comprobante").dxLookup({ value: "" });
            LimpiarConDocumento();
            ConDocumentosIrAGestion();

            // Enfocar campo Comprobante
            var indexCombrobante = $("#ConDocumento_Gestion_Comprobante").dxLookup("instance").option().tabIndex;
            indexCombrobante = indexCombrobante - 1;
            envia_foco_al_siguiente_campo(indexCombrobante);
        }
    });

    $("#BtnImprimirConDocumento").dxButton({
        icon: "print",
        text: "Imprimir",
        visible: false,
        onClick: function (e) {
            $.ajax({
                url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
                headers:
				{
				    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
				},
                success: function (datos) {
                    if (txt_hgi_ConDocumento_idSeguridad != undefined && txt_hgi_ConDocumento_idSeguridad != "") {
                        OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
                            auth: JSON.stringify(datos),
                            id_seguridad: txt_hgi_ConDocumento_idSeguridad,
                            tipo_documento: 4
                        });
                    }
                }
            });
        }
    });


    ConsultarConDocumentosDetalle("");

    function ConsultarConDocumentosDetalle(data) {
        if (data == undefined || data == "") {
            condocumento_detalle = detalle_comprobante_en_blanco.detalles;
        } else {
            condocumento_detalle = data.detalles;
        }
        AlmacenConDocumentos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: condocumento_detalle
        });

        consecutivoComprobante = 0;
        $("#gridConDocumentos").dxDataGrid({
            dataSource: {
                store: AlmacenConDocumentos,
                reshapeOnPush: true
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: false,
            paging: {
                pageSize: 1000
            },
            //scrolling: {
            //	mode: "virtual"
            //},
            onFocusedCellChanging: function (e) {

                var registro_anterior = e.prevRowIndex + 1;
                var registro_actual = e.newRowIndex + 1;
                consecutivoComprobante = e.newRowIndex + 1;
                condocumento_idControlidCuenta = e.newRowIndex + 1;

                if (registro_anterior != registro_actual) {
                    actualizar_descripcion_campos_encabezado(registro_actual);
                    if (registro_anterior > 0) {

                        try {
                            var datos = $("#txtConDocumento_Detalle_Boton_" + registro_anterior);
                            setTimeout(function () {
                                if (datos[0].accessKey == "si") {

                                    var result = DevExpress.validationEngine.validateGroup('ValidarGestionConDocumentoDetalle_' + registro_anterior);
                                    if (result.isValid) {
                                        ActualizarConDocumentoDetalle(e.rows[e.prevRowIndex].data, registro_anterior);
                                    } else {
                                        DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
                                    }
                                }
                            }, 10);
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
                $('#gridConDocumentos tr td').keydown(function (data) {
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

                RefrescarComprobanteContable(condocumento_detalle);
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
			        consecutivoComprobante = (options.row.rowIndex + 1);
			        $('<div style=\"width: "100%"\">')
						.append($('<label class="ng-pristine ng-untouched ng-valid ng-empty"  style="width: 100%; margin-top: 7px;" >' + (options.row.rowIndex + 1) + '</label>'))
						.appendTo(container);
			    },
			},
			//Id de Seguridad
			{
			    caption: "",
			    dataField: "IdSeguridad",
			    visible: false,
			    allowColumnResizing: false,
			    cellTemplate: function (container, options) {
			        $('<hidden>')
						.append($('<hidden  id="txtIdSeguridad_' + consecutivoComprobante + '">' + options.data.IdSeguridad + '</hidden>'))
						.appendTo(container);
			    },
			},
			//Cuenta 
			{
			    caption: "Cuenta",
			    dataField: (configuracion_comprobante_condocumento.modo_contable_usuario == "0") ? "StrCuentaPCGA" : "StrCuentaNIIF",
			    width: "15%",
			    allowFiltering: false,
			    allowSorting: false,
			    disabled: !data.habilitar_documento,
			    cellTemplate: function (container, options) {
			        ConDocumento_Indice++;
			        $('<div style="border: none;" id="txtConDocumento_Detalle_CuentaContable_' + consecutivoComprobante + '"></div>').dxTextBox({
			            value: (configuracion_comprobante_condocumento.modo_contable_usuario == "") ? options.data.StrCuentaPCGA : options.data.StrCuentaNIIF,
			            name: "txtConDocumento_Detalle_CuentaContable_" + consecutivoComprobante,
			            disabled: !data.habilitar_documento,
			            inputAttr: {
			                id: "txtConDocumento_Detalle_CuentaContable_cursor_" + consecutivoComprobante,
			            },
			            tabIndex: ConDocumento_Indice,
			            accessKey: "codigo_Cuenta",
			            format: {
			                type: "fixedPoint",
			                precision: ptro_gen_cantidad_decimales
			            },
			            onValueChanged: function (data) {
			                indice = options.row.rowIndex + 1;
			                detalle = options.data;
			                (configuracion_comprobante_condocumento.modo_contable_usuario == "0") ? detalle.StrCuentaPCGA = data.value : detalle.StrCuentaNIIF = data.value;
			                ValidarConDocumentoCodigoCuenta(indice);
			                if ($('#txtConDocumento_Detalle_CuentaContable_cursor_' + indice).val() != "") {
			                    condocumento_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                }
			            },
			            onFocusIn: function (data) {
			                var index = options.row.rowIndex + 1;
			                condocumento_idControlidCuenta = index;
			            },
			            onFocusOut: function (data) {
			                ////	if ($('#txtConDocumento_Detalle_CuentaContable_cursor_' + (options.row.rowIndex + 1)).val() != "" && $('#txtConDocumento_Detalle_CuentaContable_cursor_' + (options.row.rowIndex + 1)).val() != undefined) {
			                //condocumento_idControlidCuenta = (options.row.rowIndex + 1);
			                ////Obtener_F4_PlanContable($('#txtConDocumento_Detalle_CuentaContable_cursor_' + (options.row.rowIndex + 1)).val());
			                //ValidarConDocumentoCodigoCuenta(options.row.rowIndex + 1);
			                ////}
			            },
			            onKeyDown: function (data) {
			                if (data.event.key == "F4") {
			                    data.event.preventDefault();
			                    condocumento_detalle_activo = options.data;
			                    AbrirModalConDocumentoDetallePlanContable(options.row.rowIndex + 1, "");
			                }
			                if (data.event.key == "Enter") {
			                    ValidarConDocumentoCodigoCuenta(options.row.rowIndex + 1);
			                    //Obtener_F4_PlanContable($('#txtConDocumento_Detalle_CuentaContable_cursor_' + (options.row.rowIndex + 1)).val());
			                }
			            },
			            buttons: [{
			                name: "BtnDocumento_Detalle_Cuenta_" + consecutivoComprobante,
			                location: "after",
			                options: {
			                    icon: "search",
			                    onClick: function () {
			                        AbrirModalConDocumentoDetallePlanContable(options.row.rowIndex + 1, "Boton");
			                    }
			                }
			            }]
			        }).dxValidator({
			            validationGroup: "ValidarGestionConDocumentoDetalle_" + consecutivoComprobante,
			            validationRules: [
						{
						    type: "required",
						    message: "La cuenta es requerida "
						},
			            ]
			        }).appendTo(container);
			    }
			},
			//Cuenta EQ
			{
			    caption: (configuracion_comprobante_condocumento.modo_contable_usuario == "0") ? "Cuenta NIIF" : "Cuenta PCGA",
			    dataField: (configuracion_comprobante_condocumento.modo_contable_usuario == "0") ? "StrCuentaNIIF" : "StrCuentaPCGA",
			    width: "15%",
			    visible: (configuracion_comprobante_condocumento.modo_contable_empresa == "2") ? true : false,
			    allowFiltering: false,
			    allowSorting: false,
			    disabled: !data.habilitar_documento,
			    cellTemplate: function (container, options) {
			        ConDocumento_Indice++;
			        $('<div style="border: none;" id="txtConDocumento_Detalle_CuentaEQ_' + consecutivoComprobante + '"></div>').dxTextBox({
			            value: (configuracion_comprobante_condocumento.modo_contable_usuario == "") ? options.data.StrCuentaNIIF : options.data.StrCuentaPCGA,
			            name: "txtConDocumento_Detalle_CuentaEQ_" + consecutivoComprobante,
			            disabled: !data.habilitar_documento,
			            inputAttr: {
			                id: "txtConDocumento_Detalle_CuentaEQ_cursor_" + consecutivoComprobante,
			            },
			            tabIndex: ConDocumento_Indice,
			            accessKey: "codigo_CuentaEQ",
			            format: {
			                type: "fixedPoint",
			                precision: ptro_gen_cantidad_decimales
			            },
			            onValueChanged: function (data) {
			                indice = options.row.rowIndex + 1;
			                detalle = options.data;
			                (configuracion_comprobante_condocumento.modo_contable_usuario == "0") ? detalle.StrCuentaNIIF = data.value : detalle.StrCuentaPCGA = data.value;
			                //ValidarConDocumentoCodigoCuenta(indice);
			                if ($('#txtConDocumento_Detalle_CuentaEQ_cursor_' + indice).val() != "") {
			                    //ActualizarConDocumentoDetalle(detalle);
			                    condocumento_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                }
			            },
			            onFocusOut: function (data) {
			                //if ($('#txtConDocumento_Detalle_CuentaEQ_cursor_' + (options.row.rowIndex + 1)).val() != "" && $('#txtConDocumento_Detalle_CuentaEQ_cursor_' + (options.row.rowIndex + 1)).val() != undefined) {
			                //    condocumento_idControlidCuenta = (options.row.rowIndex + 1);
			                //    Obtener_F4_PlanContableEquivalente($('#txtConDocumento_Detalle_CuentaEQ_cursor_' + (options.row.rowIndex + 1)).val());
			                //}

			            },
			            onKeyDown: function (data) {
			                if (data.event.key == "F4") {
			                    condocumento_detalle_activo = options.data;
			                    AbrirModalConDocumentoDetallePlanContableEquivalente(options.row.rowIndex + 1, "");
			                }
			                if (data.event.key == "Enter") {
			                    condocumento_idControlidCuenta = (options.row.rowIndex + 1);
			                    Obtener_F4_PlanContableEquivalente($('#txtConDocumento_Detalle_CuentaEQ_cursor_' + (options.row.rowIndex + 1)).val());
			                }


			            },
			            buttons: [{
			                name: "BtnDocumento_Detalle_Cuenta_" + consecutivoComprobante,
			                location: "after",
			                options: {
			                    icon: "search",
			                    onClick: function () {
			                        AbrirModalConDocumentoDetallePlanContableEquivalente(options.row.rowIndex + 1, "Boton");
			                    }
			                }
			            }]


			        }).dxValidator({
			            validationGroup: "ValidarGestionConDocumentoDetalle_" + consecutivoComprobante,
			            validationRules: [
						{
						    type: "required",
						    message: "La Cuenta Equivalente es requerida "
						},
						 {
						     type: "stringLength",
						     max: 50,
						     message: "Cuenta invalido"
						 }]
			        }).appendTo(container);
			    }
			},
			//Detalle
			{
			    caption: "Detalle",
			    dataField: "StrDetalle",
			    width: "35%",
			    visible: true,
			    allowFiltering: false,
			    allowSorting: false,
			    cellTemplate: function (container, options) {
			        ConDocumento_Indice++;
			        $('<div style="border: none;" id="txtConDocumento_Detalle_' + consecutivoComprobante + '"></div>').dxTextBox({
			            value: options.data.StrDetalle,
			            name: "txtConDocumento_Detalle_" + consecutivoComprobante,
			            disabled: !data.habilitar_documento,
			            inputAttr: {
			                id: "txtConDocumento_Detalle_cursor_" + consecutivoComprobante,
			                style: "width: 100%;",
			            },

			            tabIndex: ConDocumento_Indice,
			            onValueChanged: function (data) {
			                indice = options.row.rowIndex + 1;
			                detalle = options.data;
			                detalle.StrDetalle = data.value;
			                //if ($('#txtConDocumento_Detalle_' + indice).text() != "") {								
			                condocumento_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                //}
			            },
			            //onFocusOut: function (data) {
			            //	if (options.value != data.component._parsedValue) {
			            //		detalle = options.data;
			            //		detalle.StrDetalle = data.component._parsedValue;
			            //		options.value = data.component._parsedValue;
			            //		condocumento_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			            //	}
			            //},
			            onKeyDown: function (data) {
			                if (data.event.key == "Enter") {
			                    irAlSiguienteCampoConDocumento("Detalle", $("#txtConDocumento_Detalle_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));
			                }
			            }


			        }).appendTo(container);
			    }
			},
			//Tercero
			{
			    caption: "Tercero",
			    dataField: "StrTercero",
			    width: "15%",
			    allowFiltering: false,
			    allowSorting: false,
			    disabled: !data.habilitar_documento,
			    cellTemplate: function (container, options) {
			        ConDocumento_Indice++;
			        $('<div style="border: none;" id="txtConDocumento_Detalle_Tercero_' + consecutivoComprobante + '"></div>').dxTextBox({
			            value: options.data.StrTercero,
			            name: "txtConDocumento_Detalle_Tercero_" + consecutivoComprobante,
			            disabled: !data.habilitar_documento,
			            inputAttr: {
			                id: "txtConDocumento_Detalle_Tercero_cursor_" + consecutivoComprobante,
			            },
			            tabIndex: ConDocumento_Indice,
			            accessKey: "codigo_Tercero",
			            format: {
			                type: "fixedPoint",
			                precision: ptro_gen_cantidad_decimales
			            },
			            onValueChanged: function (data) {
			                indice = options.row.rowIndex + 1;
			                detalle = options.data;
			                detalle.StrTercero = data.value;
			                ValidarConDocumentoTercero(indice);
			                //if ($('#txtConDocumento_Detalle_Descripcion_Tercero_' + indice).text() != "") {
			                condocumento_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			                //}
			            },
			            onFocusOut: function (data) {
			                if ($('#txtConDocumento_Detalle_Descripcion_Tercero_' + (options.row.rowIndex + 1)).text() == "" || $('#txtConDocumento_Detalle_Descripcion_Tercero_' + (options.row.rowIndex + 1)).text() == undefined) {
			                    condocumento_idControlidCuenta = options.row.rowIndex + 1;
			                    ValidarConDocumentoTercero(options.row.rowIndex + 1);
			                }

			            },
			            onKeyDown: function (data) {

			                if (data.event.key == "F4") {
			                    condocumento_idControlidCuenta = options.row.rowIndex + 1;
			                    condocumento_detalle_activo = options.data;
			                    AbrirModalConDocumentoDetalleTerceros(options.row.rowIndex + 1, "");
			                }
			                if (data.event.key == "Enter") {
			                    irAlSiguienteCampoConDocumento("Tercero", $("#txtConDocumento_Detalle_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));
			                }
			            },
			            buttons: [{
			                name: "BtnDocumento_Detalle_Cuenta_" + consecutivoComprobante,
			                location: "after",
			                options: {
			                    icon: "search",
			                    onClick: function () {
			                        condocumento_idControlidCuenta = options.row.rowIndex + 1;
			                        AbrirModalConDocumentoDetalleTerceros(options.row.rowIndex + 1, "Boton");
			                    }
			                }
			            }]


			        }).dxValidator({
			            validationGroup: "ValidarGestionConDocumentoDetalle_" + consecutivoComprobante,
			            validationRules: [
						{
						    type: "required",
						    min: configuracion_transaccion_documento.det_Debito_minima,
						    message: "La Debito minima es " + configuracion_transaccion_documento.det_Debito_minima
						},
							{
							    type: "stringLength",
							    max: 50,
							    message: "Cuenta invalido"
							}]
			        }).appendTo(container);
			    }
			},
			//Referencia
			{
			    caption: "Referencia",
			    dataField: "StrReferencia",
			    width: "9%",
			    allowFiltering: false,
			    allowSorting: false,
			    disabled: !data.habilitar_documento,
			    cellTemplate: function (container, options) {
			        ConDocumento_Indice++;
			        $('<div style="border: none;" id="txtConDocumento_Detalle_Referencia_' + consecutivoComprobante + '"></div>').dxTextBox({
			            value: options.data.StrReferencia,
			            name: "txtConDocumento_Detalle_Referencia_" + consecutivoComprobante,
			            disabled: !data.habilitar_documento,
			            inputAttr: {
			                id: "txtConDocumento_Detalle_Referencia_cursor_" + consecutivoComprobante,
			                style: "width: 100%; text-align:right;",
			            },

			            tabIndex: ConDocumento_Indice,
			            onValueChanged: function (data) {
			                indice = options.row.rowIndex + 1;
			                detalle = options.data;
			                detalle.StrReferencia = data.value;
			                condocumento_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			            },
			            //onFocusOut: function (data) {
			            //	if (options.value != data.component._parsedValue) {
			            //		detalle = options.data;
			            //		detalle.StrReferencia = data.component._parsedValue;
			            //		options.value = data.component._parsedValue;
			            //		condocumento_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			            //	}
			            //},
			            //onKeyDown: function (data) {
			            //	if (data.event.key == "Enter") {

			            //	}
			            //}


			        }).appendTo(container);
			    },


			},
			//Debito
			{
			    caption: "Débito",
			    dataField: "IntDebito",
			    width: "9%",
			    allowFiltering: false,
			    allowSorting: false,
			    disabled: !data.habilitar_documento,
			    cellTemplate: function (container, options) {
			        ConDocumento_Indice++;
			        $('<div style="border: none;" id="txtConDocumento_Detalle_Debito_' + consecutivoComprobante + '"></div>').dxNumberBox({
			            value: options.data.IntDebito,
			            name: "txtConDocumento_Detalle_Debito_" + consecutivoComprobante,
			            disabled: !data.habilitar_documento,
			            inputAttr: {
			                id: "txtConDocumento_Detalle_Debito_cursor_" + consecutivoComprobante,
			                style: "width: 100%; text-align:right;",
			            },

			            tabIndex: ConDocumento_Indice,
			            format: {
			                type: "fixedPoint",
			                precision: ptro_gen_cantidad_decimales
			            },
			            onValueChanged: function (data) {
			                indice = options.row.rowIndex + 1;
			                detalle = options.data;
			                detalle.IntDebito = data.value;
			                condocumento_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			            },
			            //onFocusOut: function (data) {
			            //    if (options.value != data.component._parsedValue) {
			            //        detalle = options.data;
			            //        detalle.IntDebito = data.component._parsedValue;
			            //        options.value = data.component._parsedValue;
			            //        condocumento_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			            //    }
			            //},
			        }).dxValidator({
			            validationGroup: "ValidarGestionConDocumentoDetalle_" + consecutivoComprobante,
			            validationRules: [{
			                type: "numeric",
			                message: "El campo debe ser numerico"
			            }]
			        }).appendTo(container);
			    },


			},
			//Credito
			{
			    caption: "Crédito",
			    dataField: "IntCredito",
			    width: "9%",
			    allowFiltering: false,
			    allowSorting: false,
			    disabled: !data.habilitar_documento,
			    cellTemplate: function (container, options) {
			        ConDocumento_Indice++;
			        $('<div style="border: none;" id="txtConDocumento_Detalle_Credito_' + consecutivoComprobante + '"></div>').dxNumberBox({
			            value: options.data.IntCredito,
			            name: "txtConDocumento_Detalle_Credito_" + consecutivoComprobante,
			            disabled: !data.habilitar_documento,
			            inputAttr: {
			                id: "txtConDocumento_Detalle_Credito_cursor_" + consecutivoComprobante,
			                style: "width: 100%; text-align:right;",
			            },
			            tabIndex: ConDocumento_Indice,
			            format: {
			                type: "fixedPoint",
			                precision: ptro_gen_cantidad_decimales
			            },
			            onValueChanged: function (data) {
			                indice = options.row.rowIndex + 1;
			                detalle = options.data;
			                detalle.IntCredito = data.value;
			                condocumento_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			            },
			            //onFocusOut: function (data) {
			            //    if (options.value != data.component._parsedValue) {
			            //        detalle = options.data;
			            //        detalle.IntCredito = data.component._parsedValue;
			            //        options.value = data.component._parsedValue;
			            //        condocumento_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			            //    }
			            //},
			            onKeyDown: function (data) {
			                if (data.event.key == "Enter") {

			                    var resultado = irAlSiguienteCampoConDocumento("Credito", $("#txtConDocumento_Detalle_CuentaContable_cursor_" + (options.row.rowIndex + 1)).val(), (options.row.rowIndex + 1));

			                    if (resultado) {

			                        if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                            detalle = options.data;
			                            detalle.IntCredito = data.component._parsedValue;
			                            GuardarConDocumentoDetalle(detalle);


			                            setTimeout(function () {
			                                $("#txtConDocumento_Detalle_CuentaContable_cursor_" + (options.row.rowIndex + 2)).focus();
			                            }
										, 200);

			                        } else {
			                            var datos = $("#txtConDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
			                            if (datos[0].accessKey == "si") {
			                                detalle = options.data;
			                                detalle.IntCredito = data.component._parsedValue;
			                                ActualizarConDocumentoDetalle(detalle, (options.row.rowIndex + 1));
			                                setTimeout(function () {
			                                    $("#txtConDocumento_Detalle_CuentaContable_cursor_" + (options.row.rowIndex + 2)).focus();
			                                }
										, 200);
			                            }
			                            else {
			                                setTimeout(function () {
			                                    try {
			                                        $("#txtConDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).click();
			                                    } catch (e) {
			                                    }
			                                    $("#txtConDocumento_Detalle_CuentaContable_cursor_" + (options.row.rowIndex + 2)).focus();
			                                }
										, 200);
			                            }
			                        }
			                    }
			                }
			            }
			        }).dxValidator({
			            validationGroup: "ValidarGestionConDocumentoDetalle_" + consecutivoComprobante,
			            validationRules: [{
			                type: "numeric",
			                message: "El campo debe ser numerico"
			            }]
			        }).appendTo(container);
			    },


			},
			//Base
			{
			    caption: "Base",
			    dataField: "IntBase",
			    width: "9%",
			    allowFiltering: false,
			    allowSorting: false,
			    disabled: !data.habilitar_documento,
			    cellTemplate: function (container, options) {
			        ConDocumento_Indice++;
			        $('<div style="border: none;" id="txtConDocumento_Detalle_Base_' + consecutivoComprobante + '"></div>').dxNumberBox({
			            value: options.data.IntBase,
			            name: "txtConDocumento_Detalle_Base_" + consecutivoComprobante,
			            disabled: !data.habilitar_documento,
			            inputAttr: {
			                id: "txtConDocumento_Detalle_Base_cursor_" + consecutivoComprobante,
			                style: "width: 100%; text-align:right;",
			            },

			            tabIndex: ConDocumento_Indice,
			            format: {
			                type: "fixedPoint",
			                precision: ptro_gen_cantidad_decimales
			            },
			            onValueChanged: function (data) {
			                indice = options.row.rowIndex + 1;
			                detalle = options.data;
			                detalle.IntBase = data.value;
			                condocumento_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			            },
			            //onFocusOut: function (data) {
			            //	if (options.value != data.component._parsedValue) {
			            //		detalle = options.data;
			            //		detalle.IntBase = data.component._parsedValue;
			            //		options.value = data.component._parsedValue;
			            //		condocumento_detalle_pendiente_Por_Actualizar(options.row.rowIndex + 1);
			            //	}
			            //},
			            onKeyDown: function (data) {
			                if (data.event.key == "Enter") {
			                    if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                        detalle = options.data;
			                        detalle.IntBase = data.component._parsedValue;
			                        GuardarConDocumentoDetalle(detalle);
			                        //$("#txtConDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                    } else {
			                        var datos = $("#txtConDocumento_Detalle_Boton_" + (options.row.rowIndex + 1));
			                        if (datos[0].accessKey == "si") {
			                            detalle = options.data;
			                            detalle.IntBase = data.component._parsedValue;
			                            ActualizarConDocumentoDetalle(detalle, (options.row.rowIndex + 1));
			                        }
			                    }
			                }
			            }
			        }).dxValidator({
			            validationGroup: ValidarGestionConDocumentoDetalle,
			            validationRules: [{
			                type: "numeric",
			                message: "El campo debe ser numerico"
			            }]
			        }).appendTo(container);
			    },
			},
			//Botón Eliminar
			{
			    caption: "",
			    width: 25,
			    allowFiltering: false,
			    allowSorting: false,
			    alignment: 'center',
			    cellTemplate: function (container, options) {
			        Eliminar = (options.data.IdSeguridad != undefined && options.data.IdSeguridad != "" && data.habilitar_documento) ? "visibility" : "hidden";
			        $("<div>")
					.append(
							$('<a style="display: inline-block; visibility:' + Eliminar + '; margin-top:7px;" title="Eliminar Cuenta" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
							    onClick: function () {
							        var cuenta = (configuracion_comprobante_condocumento.modo_contable_usuario == "0") ? options.data.StrCuentaPCGA : options.data.StrCuentaNIIF;

							        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + cuenta + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarConDetalle, options.data.IdSeguridad);
							        //LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarConDetalle, options.data.IdSeguridad);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
			    }
			},
			//Botón
			{
			    width: 40,
			    allowFiltering: false,
			    allowSorting: false,
			    alignment: 'center',
			    disabled: !data.habilitar_documento,
			    cellTemplate: function (container, options) {
			        //ConDocumento_Indice++;
			        $("<div id='txtConDocumento_Detalle_Boton_" + consecutivoComprobante + "' style='display:none;'></div>").dxButton({
			            icon: "check",
			            type: "success",
			            name: "txtConDocumento_Detalle_Boton" + consecutivoComprobante,
			            id: "txtConDocumento_Detalle_Boton" + consecutivoComprobante,
			            disabled: !data.habilitar_documento,
			            validationGroup: "ValidarGestionConDocumentoDetalle_" + consecutivoComprobante,
			            inputAttr: {
			                id: "txtConDocumento_Detalle_Boton" + consecutivoComprobante,
			                style: "width: 100%; text-align:center;",
			            },
			            accessKey: "No",
			            onClick: function (e) {
			                var result = e.validationGroup.validate();
			                if (result.isValid) {
			                    if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
			                        GuardarConDocumentoDetalle(detalle);
			                        //$("#txtConDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                    } else {
			                        ActualizarConDocumentoDetalle(options.data, (options.row.rowIndex + 1));
			                    }
			                } else {
			                    DevExpress.ui.notify("Debe validar los campos que estan en color rojo para poder guardar", 'error', 3000);
			                }
			            },
			            onContentReady: function (e) {
			                setTimeout(function () {
			                    $("#txtConDocumento_Detalle_Boton_" + (options.row.rowIndex + 1)).hide();
			                }, 200);
			            }
			        }).appendTo(container);
			    }
			}
            ]
            //Totales	

            //, summary: {
            //	totalItems: [
            //	{
            //		column: "IntDebito",
            //		summaryType: "sum",
            //		displayFormat: "{0}",
            //		customizeText: function (data) {
            //			return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
            //		}
            //	},
            //	{
            //		column: "IntCredito",
            //		summaryType: "sum",
            //		displayFormat: "{0}",
            //		customizeText: function (data) {
            //			return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
            //		}
            //	}
            //	]
            //}
        });

        //Crear Nueva linea en blanco
        CrearNuevoConDetalle(detalle_comprobante_en_blanco.detalles);
    }

    //Limpia el formulario 
    LimpiarConDocumento = function () {

        $("#BtnImprimirConDocumento").dxButton({ visible: false });

        $("#BtnEliminarConDocumento").dxButton({ visible: false });

        if (!EditandoDocumentoContable) {
            txt_hgi_ConDocumento = "";
            $("#txtConDocumentoGestion").val("");
        }

        txt_hgi_ConDocumento_idSeguridad = "";

        $("#lbl_ConDocumento_ultimo_ConDocumento").text("");

        txt_hgi_ConDocumento_fecha = new Date().toDateString();
        $("#Fecha_ConDocumento_Gestion_Comprobante").dxDateBox({ value: txt_hgi_ConDocumento_fecha, disabled: false });

        //Detalle condocumento
        ConsultarConDocumentosDetalle("");

        $("#txtConDocumentoDescripcionCuenta").dxLookup({ label: "Cuenta", value: "", readOnly: true, placeholder: "" });
        $("#txtConDocumentoDescripcionTercero").dxSelectBox({ label: "Tercero", value: "", readOnly: true, placeholder: "" });

        $("#txtConDocumentoDescripcionCredito").dxNumberBox({
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales_d
            },
            value: 0
        });

        $("#txtConDocumentoDescripcionDebito").dxNumberBox({
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales_d
            },
            value: 0
        });

        $("#txtConDocumentoDescripcionDiferencia").dxNumberBox({
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales_d
            },
            inputAttr: {
                style: "background-color: white; color:black; text-align:right;"
            },
            value: 0
        });

        $("#gridConDocumentos").dxDataGrid({ disabled: false });
    }

    //Guarda Encabezado del documento
    GuardarEncabezadoConDocumento = function () {

        if (condocumento_maneja_consecutivo == false) {
            txt_hgi_ConDocumento = $("#txtConDocumentoGestion").val();
        }

        var ObjDocumento = ({
            IdSeguridad: txt_hgi_ConDocumento_idSeguridad,
            IntDocumento: txt_hgi_ConDocumento,
            StrComprobante: txt_hgi_ConDocumento_Gestion_Comprobante,
            DatFecha: txt_hgi_ConDocumento_fecha
        });

        if (txt_hgi_ConDocumento_idSeguridad == "" || txt_hgi_ConDocumento_idSeguridad == undefined) {
            SrvConDocumentos.Guardar(ObjDocumento).then(function (data) {
                DevExpress.ui.notify("Documento guardado con exito", 'success', 3000);
                $("#txtConDocumentoGestion").val(data.IntDocumento);
                txt_hgi_ConDocumento = data.IntDocumento;
                txt_hgi_ConDocumento_idSeguridad = data.IdSeguridad;
                ConsultarConDocumentosDetalle(data);
                LlenarEncabezado_ConDocumento(data);

                setTimeout(function () {
                    $('input[accesskey="codigo_Cuenta"]:last').focus();
                }
					, 500);


                //Actualiza el grid de lista de documentos
                AlmacenConDocumentosGeneral.push([{
                    type: "insert",
                    data: data
                }]);

                $("#ListagridConDocumentos").dxDataGrid("instance").refresh();

            });
        } else {
            if (txt_hgi_ConDocumento == "" || txt_hgi_ConDocumento == undefined) {
                DevExpress.ui.notify("Documento invalido", 'error', 6000);
            } else {
                SrvConDocumentos.Editar(ObjDocumento).then(function (data) {
                    DevExpress.ui.notify("Documento actualizado con exito", 'success', 3000);
                    $("#txtConDocumentoGestion").val(data.IntDocumento);
                    txt_hgi_ConDocumento_idSeguridad = data.IdSeguridad;
                    ConsultarConDocumentosDetalle(data);
                    LlenarEncabezado_ConDocumento(data);



                    setTimeout(function () {
                        $('input[accesskey="codigo_Cuenta"]:last').focus();
                    }
					, 500);

                    //Actualiza el grid de lista de documentos
                    AlmacenConDocumentosGeneral.push([{
                        type: "update",
                        key: txt_hgi_ConDocumento_idSeguridad,
                        data: data
                    }]);

                    $("#ListagridConDocumentos").dxDataGrid("instance").refresh();

                });
            }
        }
    }

    //Guardar Detalle del documento
    $scope.GuardarDetalleConDocumentoCtrl = function (detalle, index) {

        if (detalle.IntCredito > 0 && detalle.IntDebito > 0) {
            DevExpress.ui.notify("Débito y crédito contienen valores", 'error', 3000);
            return false;
        }


        if (detalle.IdSeguridad == undefined || detalle.IdSeguridad == "") {
            //validación para que no guarde dos veces el mismo detalle
            if (guardando_condetalle_en_proceso) {
                DevExpress.ui.notify("El proceso anterior, aun no ha ternimado", 'error', 3000);
                return false;
            } else {
                guardando_condetalle_en_proceso = true;
            }
            SrvConDocumentos.GuardarDetalle(detalle).then(function (data) {
                $("#txtConDocumento_Detalle_Boton_" + index).hide();
                consecutivoComprobante = 0;
                ConsultarConDocumentosDetalle(data);
                LlenarEncabezado_ConDocumento(data);
                txt_hgi_ConDocumento_idSeguridad = data.IdSeguridad;

                setTimeout(function () {
                    $('input[accesskey="codigo_Cuenta"]:last').focus();
                    guardando_condetalle_en_proceso = false;
                }
					, 500);


                //Actualiza el grid de lista de documentos
                AlmacenConDocumentosGeneral.push([{
                    type: "update",
                    key: txt_hgi_ConDocumento_idSeguridad,
                    data: data
                }]);

                $("#ListagridConDocumentos").dxDataGrid("instance").refresh();


            }, function (response) {
                guardando_condetalle_en_proceso = false;
            });
        } else {
            SrvConDocumentos.EditarDetalle(detalle).then(function (data) {
                $("#txtConDocumento_Detalle_Boton_" + index).hide();
                var lista_detalles_actualizados = data.detalles;
                consecutivoComprobante = 0;
                LlenarEncabezado_ConDocumento(data)
                condocumento_detalle_modificado = true;
                condocumento_detalle_pendiente = data.detalles;
                ActualizarGrid_DocumentoContable(index);
                txt_hgi_ConDocumento_idSeguridad = data.IdSeguridad;

                setTimeout(function () {
                    $('#gridConDocumentos').focus();
                }
					, 1000);

                //Actualiza el grid de lista de documentos
                AlmacenConDocumentosGeneral.push([{
                    type: "update",
                    key: txt_hgi_ConDocumento_idSeguridad,
                    data: data
                }]);

                $("#ListagridConDocumentos").dxDataGrid("instance").refresh();

            });
        }

    }

    //Eliminar Detalle Documento Contable
    function EliminarConDetalle(IdSeguridad) {
        SrvConDocumentos.EliminarDetalle(IdSeguridad).then(function (data) {
            LlenarEncabezado_ConDocumento(data);
            ConsultarConDocumentosDetalle(data);

            //Actualiza el grid de lista de documentos
            AlmacenConDocumentosGeneral.push([{
                type: "update",
                key: data.IdSeguridad,
                data: data
            }]);

            $("#ListagridConDocumentos").dxDataGrid("instance").refresh();
        });
    }

    //Actualizar Grid
    function ActualizarGrid_DocumentoContable(index) {
        var fLen = condocumento_detalle_pendiente.length;
        for (i = 0; i < fLen; i++) {
            if (condocumento_detalle_pendiente[i].IdSeguridad == detalle.IdSeguridad) {


                ConDetalle_actualizado(index);
                break;
            }
        }
    }

    //Consultar ConDocumento
    ConsultarConDocumento = function (Codigo) {


        if (txt_hgi_ConDocumento_Gestion_Comprobante == undefined || txt_hgi_ConDocumento_Gestion_Comprobante == "") {
            DevExpress.ui.notify("Debe seleccionar la transaccion", 'error', 3000);
            return false;
        }
        if (txt_hgi_ConDocumento == undefined || txt_hgi_ConDocumento == "") {
            //DevExpress.ui.notify("Debe ingresar el numero del documento", 'error', 3000);
            return false;
        }

        SrvConDocumentos.ObtenerPorDocumento(txt_hgi_ConDocumento_Gestion_Comprobante, txt_hgi_ConDocumento).then(function (data) {
            LimpiarConDocumento();

            $("#txtConDocumentoGestion").val(data.IntDocumento);
            $("#lbl_ConDocumento_ultimo_ConDocumento").text(data.IntDocumento);

            try {
                ConsultarConDocumentosDetalle(data);
            } catch (e) { }

            try {
                LlenarEncabezado_ConDocumento(data);
            } catch (e) { }
        });

    }

    //LLenar Encabezado ConDocumento
    function LlenarEncabezado_ConDocumento(data) {

        $("#BtnImprimirConDocumento").dxButton({ visible: data.Permiso.Imprimir });

        $("#BtnEliminarConDocumento").dxButton({ visible: data.Permiso.Eliminar });

        txt_hgi_ConDocumento_idSeguridad = data.IdSeguridad;
        txt_hgi_ConDocumento_fecha = data.DatFecha;
        txt_hgi_ConDocumento = data.IntDocumento;

        $("#txtConDocumentoDescripcionCredito").dxNumberBox({
            readOnly: true,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales_d
            },
            value: data.credito
        });
        $("#txtConDocumentoDescripcionDebito").dxNumberBox({
            readOnly: true,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales_d
            },
            value: data.debito
        });
        $("#txtConDocumentoDescripcionDiferencia").dxNumberBox({
            readOnly: true,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales_d
            },
            inputAttr: {
                style: "background-color: white; color:black; text-align:right;"
            },
            value: data.diferencia
        });


        if (data.diferencia != 0) {
            $("#txtConDocumentoDescripcionDiferencia").dxNumberBox({
                readOnly: true,
                inputAttr: {
                    style: "background-color: white; color:red; text-align:right; border: 1px solid red"
                }
            });
        } else {
            $("#txtConDocumentoDescripcionDiferencia").dxNumberBox({
                readOnly: true,
                inputAttr: {
                    style: "background-color: white; color:black; text-align:right; border: none"
                }
            });
        }

        $("#Fecha_ConDocumento_Gestion_Comprobante").dxDateBox({
            type: "date",
            displayFormat: "yyyy-MM-dd",
            value: data.DatFecha
			, disabled: !data.habilitar_documento
        });
    }

    $scope.AsignarUltimoConDocumento = function () {
        $("#txtConDocumentoGestion").val(configuracion_comprobante_condocumento.ultimo_consecutivo);
        $("#txtConDocumentoGestion").focus();
    }

    //Tecla Enter Comprobante
    $scope.TeclaEnterConDocumentoComprobantesCtrl = function (codigo_comprobante) {
        //Validamos que el comprobante no este vacio para ir a buscar la configuración
        if (codigo_comprobante != undefined && codigo_comprobante != "") {

            LimpiarConDocumento();

            SrvComprobantes.ConsultarConfiguracion(codigo_comprobante).then(function (datos) {

                $("#lbl_ConDocumento_ultimo_ConDocumento").text(datos.ultimo_consecutivo);
                configuracion_comprobante_condocumento.ultimo_consecutivo = datos.ultimo_consecutivo;
                //Se valida si manesa control de consecutivo
                condocumento_maneja_consecutivo = datos.maneja_consecutivo;

                configuracion_comprobante_condocumento = datos;

                ConsultarConDocumentosDetalle(detalle_en_blanco);

                if (EditandoDocumentoContable) {
                    try {
                        txt_hgi_ConDocumento = $('#txtConDocumentoGestion').val();
                        ConsultarConDocumento(txt_hgi_ConDocumento);
                        EditandoDocumentoContable = false;
                    } catch (e) {
                        EditandoDocumentoContable = false;
                    }
                } else {
                    $('#txtConDocumentoGestion').val("");
                    txt_hgi_ConDocumento = "";

                }

                ////Edición del formulario desde la lista de documentos
                //if (documento != "" && documento != undefined) {
                //	txt_hgi_ConDocumento_idSeguridad = documento.IdSeguridad;
                //	txt_hgi_ConDocumento = documento.IntDocumento;

                //	$("#txtConDocumentoGestion").val(documento.IntDocumento);
                //	try {
                //		ConsultarConDocumentosDetalle(documento);
                //	} catch (e) { }
                //	try {
                //		LlenarEncabezado_ConDocumento(documento);
                //	} catch (e) { }

                //	setTimeout(function () {
                //		//Si aun no cargo el tercero, entonces la ejecucón no fue secuencial
                //		if ($("#txt_filtro_Documento_Tercero").val() == "" || $("#txt_filtro_Documento_Tercero").val() == undefined) {
                //			//Creamos recursividad para que carge nuevamente los datos del documento.
                //			$scope.TeclaEnterDocumentoTransaccionesCtrl(codigo_comprobante, documento);
                //		}
                //	}, 200);

                //}
            });

            setTimeout(function () { $('#txtConDocumentoGestion').focus(); }, 1000);
        } else {

            LimpiarConDocumento();
            //envia_foco_al_siguiente_campo(-1);
            //$("#txt_lista_ConDocumento_Gestion_Comprobante").dxLookup("instance").focus();
        }
    }
});

app.controller('F4PlanContableController', function F4PlanContableController($scope, $rootScope, $location, SrvPlanContable) {

    SrvPlanContable.ObtenerCuentasDetalle().then(function (data) {
        Datos_F4_PlanContable = data.Datos;
        $("#gridF4PlanContable").dxDataGrid({
            dataSource: data.Datos,
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "IdCuenta",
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
                    $('#txtFiltroDescripcion_').focus();
                } else {
                    $('#txtFiltroCodigo_').focus();
                }
            },
            onToolbarPreparing: function (e) {
                setTimeout(function () {
                    $('#gridF4PlanContable :input:first').attr('id', 'txtFiltroCodigo_');
                    $('#gridF4PlanContable :input:eq(1)').attr('id', 'txtFiltroDescripcion_');
                    $('#gridF4PlanContable :input:eq(1)').focus();

                    $('#gridF4PlanContable :input:first').attr('tabindex', '1000000');
                    $('#gridF4PlanContable :input:eq(1)').attr('tabindex', '1000001');

                    $('#txtFiltroCodigo_').attr('title', 'Para buscar por la descripción presione la tecla enter o la tecla Tab');

                    $('#txtFiltroCodigo_').keydown(function (event) {
                        if (event.keyCode == 39) {
                            $('#txtFiltroDescripcion_').focus();
                        }
                        if (event.keyCode == 40) {
                            $('#gridF4PlanContable').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4PlanContable tr:eq(2)').focus();
                        }
                    });
                    $('#txtFiltroDescripcion_').keydown(function (event) {
                        if (event.keyCode == 37) {
                            $('#txtFiltroCodigo_').focus();
                        } if (event.keyCode == 40) {
                            $('#gridF4PlanContable').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4PlanContable tr:eq(2)').focus();
                        }
                    });
                }, 200)
            },
            onKeyDown: function (data) {
                if (data.event.originalEvent.key == 'Enter') {
                    Obtener_F4_PlanContable(CodigoCuentaGlobal);
                    cerrarModal('modal_F4_PlanContable');
                    //Se debe buscar el foco del siguiente campo
                    if (configuracion_comprobante_condocumento.modo_contable_empresa == "2") { //Mixto						
                        setTimeout(function () { $('#txtConDocumento_Detalle_CuentaEQ_cursor_' + condocumento_idControlidCuenta).focus() }, 200);
                    } else {
                        setTimeout(function () { $('#txtConDocumento_Detalle_cursor_' + condocumento_idControlidCuenta).focus() }, 200);
                    }
                }
            }
			, onFocusedRowChanged: function (e) {
			    try {
			        CodigoCuentaGlobal = e.row.key;
			    } catch (e) {
			        $("#gridF4PlanContable").dxDataGrid("instance").refresh();
			    }
			},
            onRowDblClick: function (e) {
                Obtener_F4_PlanContable(e.key);
                cerrarModal('modal_F4_PlanContable');
                //Se debe buscar el foco del siguiente campo
                if (configuracion_comprobante_condocumento.modo_contable_empresa == "2") { //Mixto						
                    setTimeout(function () { $('#txtConDocumento_Detalle_CuentaEQ_cursor_' + condocumento_idControlidCuenta).focus() }, 200);
                } else {
                    setTimeout(function () { $('#txtConDocumento_Detalle_cursor_' + condocumento_idControlidCuenta).focus() }, 200);
                }
            },
            columns: [
			{
			    caption: "Codigo",
			    dataField: "IdCuenta"
			}, {
			    caption: "Descripcion",
			    dataField: "Descripcion"
			}
            ]
        });


    });


    //Proceso que gestiona el comprobante seleccionado
    Obtener_F4_PlanContable = function (Codigo) {
        return SeleccionarComprobanteContable(Codigo);
    };

    function SeleccionarComprobanteContable(Codigo) {
        fLen = Datos_F4_PlanContable.length;
        var CuentaExiste = false;
        for (i = 0; i < fLen; i++) {
            if (Datos_F4_PlanContable[i].IdCuenta == Codigo) {

                if (Datos_F4_PlanContable[i].CuentaMovimiento) {
                    $("#txtConDocumento_Detalle_CuentaContable_" + condocumento_idControlidCuenta).dxTextBox({ value: Datos_F4_PlanContable[i].IdCuenta });
                    //$('#txtConDocumento_Detalle_CuentaContable_cursor_' + condocumento_idControlidCuenta).val(Datos_F4_PlanContable[i].IdCuenta);
                    //Cuenta Equivalente
                    if (configuracion_comprobante_condocumento.modo_contable_empresa == "2") {
                        if ($('#txtConDocumento_Detalle_CuentaEQ_cursor_' + condocumento_idControlidCuenta).val() == "" || $('#txtConDocumento_Detalle_CuentaEQ_cursor_' + condocumento_idControlidCuenta).val() == undefined) {
                            $('#txtConDocumento_Detalle_CuentaEQ_' + condocumento_idControlidCuenta).dxTextBox({ value: Datos_F4_PlanContable[i].CuentaEQ });
                        }
                    }

                    //Activar Campos
                    //Tercero
                    if (Datos_F4_PlanContable[i].Tercero == 0) {
                        $('#txtConDocumento_Detalle_Tercero_' + condocumento_idControlidCuenta).dxTextBox({ value: "0" });
                        $("#txtConDocumentoDescripcionTercero").dxSelectBox({ value: 0 });
                        $('#txtConDocumento_Detalle_Tercero_' + condocumento_idControlidCuenta).dxTextBox({ disabled: true });
                    } else {
                        $('#txtConDocumento_Detalle_Tercero_' + condocumento_idControlidCuenta).dxTextBox({ disabled: false });
                    }

                    //Documento Referencia
                    if (Datos_F4_PlanContable[i].Referencia == 0) {
                        $('#txtConDocumento_Detalle_Referencia_' + condocumento_idControlidCuenta).dxTextBox({ value: "0" });
                        $('#txtConDocumento_Detalle_Referencia_' + condocumento_idControlidCuenta).dxTextBox({ disabled: true });
                    } else {
                        $('#txtConDocumento_Detalle_Referencia_' + condocumento_idControlidCuenta).dxTextBox({ disabled: false });
                    }

                    //Documento Base
                    if (Datos_F4_PlanContable[i].Base == 0) {
                        $('#txtConDocumento_Detalle_Base_' + condocumento_idControlidCuenta).dxNumberBox({ value: 0 });
                        $('#txtConDocumento_Detalle_Base_' + condocumento_idControlidCuenta).dxNumberBox({ disabled: true });
                    } else {
                        $('#txtConDocumento_Detalle_Base_' + condocumento_idControlidCuenta).dxNumberBox({ disabled: false });
                    }



                    //condocumento_detalle_activo.StrCuenta = Codigo;

                    CuentaExiste = true;

                    //Asignar codigo a la lista inferior de cuenta
                    $("#txtConDocumentoDescripcionCuenta").dxLookup({ value: Codigo });
                } else {
                    DevExpress.ui.notify("Cuenta no existe o no es de nivel de detalle", 'error', 3000);
                }
                break;
            }
        }

        if (CuentaExiste == false) {

            $("#txtConDocumentoDescripcionCuenta").dxLookup({ value: "" });

            $('#txtConDocumento_Detalle_CuentaContable_cursor_' + condocumento_idControlidCuenta).focus();
            DevExpress.ui.notify("Cuenta no existe o no es de nivel de detalle", 'error', 3000);
            return false;
        }
        return true;
    }


});


function AbrirModalConDocumentoDetallePlanContable(control, tipo) {
    //Asignamos el nombre del control que esta solicitando la busqueda del Cuenta
    condocumento_idControlidCuenta = control;

    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModal("modal_F4_PlanContable");

        $("#gridF4PlanContable").dxDataGrid({
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "IdCuenta",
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
            columns: [
			{
			    caption: "Codigo",
			    dataField: "IdCuenta"
			}, {
			    caption: "Descripcion",
			    dataField: "Descripcion"
			}]
        });

        //Envio el foco al filtro de busqueda
        $('#txtFiltroCodigo_F4PlanContable').val("");
        var txtconId = $('#txtFiltroCodigo_F4PlanContable');
        if (txtconId.length == 0) {
            $('#gridF4PlanContable :input:first').attr('id', 'txtFiltroCodigo_F4PlanContable');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4PlanContable :input:first').attr('id', 'txtFiltroCodigo_');
        $('#gridF4PlanContable :input:eq(1)').attr('id', 'txtFiltroDescripcion_');
        $('#gridF4PlanContable :input:eq(1)').focus();

        $('#gridF4PlanContable :input:first').attr('tabindex', '1000000');
        $('#gridF4PlanContable :input:eq(1)').attr('tabindex', '1000001');

        $('#txtFiltroCodigo_').attr('title', 'Para buscar por la descripción presione la tecla enter o la tecla Tab');

        $('#txtFiltroCodigo_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescripcion_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4PlanContable').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4PlanContable tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescripcion_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigo_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4PlanContable').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4PlanContable tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigo_').focus(function () {
            $('#gridF4PlanContable').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescripcion_').focus(function () {
            $('#gridF4PlanContable').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4PlanContable').dxDataGrid("instance").clearFilter();


    }
}

//************Validaciones
//Tecla Enter Cuenta principal
function ValidarConDocumentoCodigoCuenta(indice) {
    documento_idControlProducto = indice;
    var Cuenta = $('#txtConDocumento_Detalle_CuentaContable_cursor_' + indice).val();
    $("#txtConDocumentoDescripcionCuenta").dxLookup({ value: "" });
    if (Cuenta != undefined && Cuenta != "") {
        Obtener_F4_PlanContable(Cuenta);
    }
}

//Tecla Enter Tercero
function ValidarConDocumentoTercero(indice) {
    documento_idControlConDocumentoDetalle = indice;
    var Tercero = $('#txtConDocumento_Detalle_Tercero_cursor_' + indice).val();
    $("#txtConDocumentoDescripcionTercero").dxSelectBox({ value: "" });
    if (Tercero != undefined && Tercero != "") {
        Obtener_F4_ConDocumentosTercero(Tercero);
    }
}

app.controller('F4ConDocumentoTerceroController', function F4ConDocumentoTerceroController($scope, $rootScope, $location, SrvTerceros) {

    //$rootScope.ConsultarCuentas = function () {
    imagen_de_carga = false;
    SrvTerceros.ObtenerSinPermiso().then(function (data) {
        imagen_de_carga = true;
        Datos_F4_ConDocumentosTercero = data;
        $("#gridF4ConDocumentoTercero").dxDataGrid({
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
                    $('#txtFiltroDescripcion_Tercero').focus();
                } else {
                    $('#txtFiltroCodigo_Tercero').focus();
                }
            },
            onToolbarPreparing: function (e) {
                setTimeout(function () {
                    $('#gridF4ConDocumentoTercero :input:first').attr('id', 'txtFiltroCodigo_Tercero');
                    $('#gridF4ConDocumentoTercero :input:eq(1)').attr('id', 'txtFiltroDescripcion_Tercero');
                    $('#gridF4ConDocumentoTercero :input:eq(1)').focus();

                    $('#gridF4ConDocumentoTercero :input:first').attr('tabindex', '1100000');
                    $('#gridF4ConDocumentoTercero :input:eq(1)').attr('tabindex', '1100001');

                    $('#txtFiltroCodigo_Tercero').attr('title', 'Para buscar por la descripción presione la tecla enter o la tecla Tab');

                    $('#txtFiltroCodigo_Tercero').keydown(function (event) {
                        if (event.keyCode == 39) {
                            $('#txtFiltroDescripcion_Tercero').focus();
                        }
                        if (event.keyCode == 40) {
                            $('#gridF4ConDocumentoTercero').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4ConDocumentoTercero tr:eq(2)').focus();
                        }
                    });
                    $('#txtFiltroDescripcion_Tercero').keydown(function (event) {
                        if (event.keyCode == 37) {
                            $('#txtFiltroCodigo_Tercero').focus();
                        } if (event.keyCode == 40) {
                            $('#gridF4ConDocumentoTercero').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4ConDocumentoTercero tr:eq(2)').focus();
                        }
                    });
                }, 200)
            },
            onKeyDown: function (data) {
                if (data.event.originalEvent.key == 'Enter') {
                    Obtener_F4_ConDocumentosTercero(CodigoCuentaGlobal);
                    cerrarModal('modal_F4_ConDocumentoTercero');

                    if (configuracion_comprobante_condocumento.Referencia == 1) {
                        setTimeout(function () { $('#txtConDocumento_Detalle_Referencia_cursor_' + condocumento_idControlidCuenta).focus() }, 200);
                    } else {
                        setTimeout(function () { $('#txtConDocumento_Detalle_Debito_cursor_' + condocumento_idControlidCuenta).focus(); }, 200);
                    }
                }
            }
			, onFocusedRowChanged: function (e) {
			    try {
			        CodigoCuentaGlobal = e.row.key;
			    } catch (e) {
			        $("#gridF4ConDocumentoTercero").dxDataGrid("instance").refresh();
			    }
			},
            onRowDblClick: function (e) {
                Obtener_F4_ConDocumentosTercero(e.key);
                cerrarModal('modal_F4_ConDocumentoTercero');
                if (configuracion_comprobante_condocumento.Referencia == 1) {
                    setTimeout(function () { $('#txtConDocumento_Detalle_Referencia_cursor_' + condocumento_idControlidCuenta).focus() }, 200);
                } else {
                    setTimeout(function () { $('#txtConDocumento_Detalle_Debito_cursor_' + condocumento_idControlidCuenta).focus(); }, 200);
                }
            },
            columns: [
			{
			    caption: "Codigo",
			    dataField: "Codigo"
			}, {
			    caption: "Descripcion",
			    dataField: "Descripcion"
			}

            ]
        });


        $("#txtConDocumentoDescripcionTercero").dxSelectBox({
            label: "Tercero",
            dataSource: new DevExpress.data.ArrayStore({
                data: Datos_F4_ConDocumentosTercero,
                key: "Codigo"
            }),
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            readOnly: true,
            placeholder: ""
        });

    });


    //Tercero

    //Proceso que gestiona el comprobante seleccionado
    Obtener_F4_ConDocumentosTercero = function (Codigo) {
        return SeleccionarConDocumentosTercero(Codigo);
    };

    function SeleccionarConDocumentosTercero(Codigo) {
        fLen = Datos_F4_ConDocumentosTercero.length;
        var CuentaExiste = false;
        for (i = 0; i < fLen; i++) {
            if (Datos_F4_ConDocumentosTercero[i].Codigo == Codigo) {
                $("#txtConDocumento_Detalle_Tercero_" + condocumento_idControlidCuenta).dxTextBox({ value: Datos_F4_ConDocumentosTercero[i].Codigo });
                //condocumento_detalle_activo.StrTercero = Codigo;

                CuentaExiste = true;

                //Asignar codigo a la lista inferior de Tercero
                $("#txtConDocumentoDescripcionTercero").dxSelectBox({ value: Codigo });

                break;
            }
        }

        if (CuentaExiste == false) {

            $("#txtConDocumentoDescripcionTercero").dxSelectBox({ value: "" });

            $('#txtConDocumento_Detalle_Tercero_cursor_' + condocumento_idControlidCuenta).focus();
            DevExpress.ui.notify("Tercero No Existe", 'error', 3000);
            return false;
        }
        return true;
    }


});

function AbrirModalConDocumentoDetalleTerceros(control, tipo) {
    //Asignamos el nombre del control que esta solicitando la busqueda del Tercero
    documento_idControlTercero = control;

    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModal("modal_F4_ConDocumentoTercero");

        $("#gridF4ConDocumentoTercero").dxDataGrid({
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
            columns: [
			{
			    caption: "Codigo",
			    dataField: "Codigo"
			}, {
			    caption: "Descripcion",
			    dataField: "Descripcion"
			}]
        });
        //Envio el foco al filtro de busqueda
        $('#txtFiltroCodigo_F4ConDocumentoTercero').val("");
        var txtconId = $('#txtFiltroCodigo_F4ConDocumentoTercero');
        if (txtconId.length == 0) {
            $('#gridF4ConDocumentoTercero :input:first').attr('id', 'txtFiltroCodigo_F4ConDocumentoTercero');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4ConDocumentoTercero :input:first').attr('id', 'txtFiltroCodigo_Tercero');
        $('#gridF4ConDocumentoTercero :input:eq(1)').attr('id', 'txtFiltroDescripcion_Tercero');
        $('#gridF4ConDocumentoTercero :input:eq(1)').focus();

        $('#gridF4ConDocumentoTercero :input:first').attr('tabindex', '1100000');
        $('#gridF4ConDocumentoTercero :input:eq(1)').attr('tabindex', '1100001');

        $('#txtFiltroCodigo_Tercero').attr('title', 'Para buscar por la descripción presione la tecla enter o la tecla Tab');

        $('#txtFiltroCodigo_Tercero').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescripcion_Tercero').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4ConDocumentoTercero').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4ConDocumentoTercero tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescripcion_Tercero').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigo_Tercero').focus();
            } if (event.keyCode == 40) {
                $('#gridF4ConDocumentoTercero').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4ConDocumentoTercero tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigo_Tercero').focus(function () {
            $('#gridF4ConDocumentoTercero').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescripcion_Tercero').focus(function () {
            $('#gridF4ConDocumentoTercero').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4ConDocumentoTercero').dxDataGrid("instance").clearFilter();
    }
}

//Gestionar consulta y edición
function ConDocumentosIrAConsulta() {
    $("#ListagridConDocumentos").dxDataGrid("instance").refresh();
    $("#PnlGridConDocumentos").show();
    $("#PnlGestionConDocumentos").hide();
}

function ConDocumentosIrAGestion() {
    $("#PnlGridConDocumentos").hide();
    $("#PnlGestionConDocumentos").show();
}

//Tecla Enter Comprobante
function TeclaEnterConDocumentoComprobantes() {
    angular.element('#ConDocumentosGestionController').scope().TeclaEnterConDocumentoComprobantesCtrl(txt_hgi_ConDocumento_Gestion_Comprobante);
}

//Carga nuevo Producto
function CrearNuevoConDetalle(data) {
    consecutivoComprobante = 0;
    if (data != "") {
        data.forEach(function (d) {
            Documentos = d;
            AlmacenConDocumentos.push([{ type: "insert", data: Documentos }]);
        });
    }
}

//GuardarConDocumentoDetalle
function GuardarConDocumentoDetalle(detalle) {

    detalle = {
        "StrComprobante": txt_hgi_ConDocumento_Gestion_Comprobante,
        "IntDocumento": txt_hgi_ConDocumento,
        "StrCuentaPCGA": detalle.StrCuentaPCGA,
        "StrCuentaNIIF": detalle.StrCuentaNIIF,
        "StrDetalle": detalle.StrDetalle,
        "StrTercero": detalle.StrTercero,
        "StrReferencia": (detalle.StrReferencia == undefined) ? "0" : detalle.StrReferencia,
        "IntDebito": detalle.IntDebito,
        "IntCredito": detalle.IntCredito,
        "IntBase": detalle.IntBase,
    }
    angular.element('#ConDocumentosGestionController').scope().GuardarDetalleConDocumentoCtrl(detalle);

}

//Actualizar Detalle fuera del controlador
function ActualizarConDocumentoDetalle(detalle, index) {

    if (detalle.IdSeguridad != "" && detalle.IdSeguridad != undefined) {

        if (detalle.IdSeguridad == "null") {
            DevExpress.ui.notify("El detalle actual no tiene id de seguridad", 'error', 3000);
            return false;
        }

        detalle = {
            "IdSeguridad": detalle.IdSeguridad,
            "StrComprobante": txt_hgi_ConDocumento_Gestion_Comprobante,
            "IntDocumento": txt_hgi_ConDocumento,
            "StrCuentaPCGA": detalle.StrCuentaPCGA,
            "StrCuentaNIIF": detalle.StrCuentaNIIF,
            "StrDetalle": detalle.StrDetalle,
            "StrTercero": detalle.StrTercero,
            "StrReferencia": (detalle.StrReferencia == undefined) ? "0" : detalle.StrReferencia,
            "IntDebito": detalle.IntDebito,
            "IntCredito": detalle.IntCredito,
            "IntBase": detalle.IntBase,
        }
        angular.element('#ConDocumentosGestionController').scope().GuardarDetalleConDocumentoCtrl(detalle, index);
    }
}

function irAlSiguienteCampoConDocumento(campo, Codigo, index) {

    fLen = Datos_F4_PlanContable.length;
    var CuentaExiste = false;
    for (i = 0; i < fLen; i++) {
        if (Datos_F4_PlanContable[i].IdCuenta == Codigo) {

            switch (campo) {
                case "Detalle":
                    //Tercero
                    if (Datos_F4_PlanContable[i].Tercero == 1) {
                        setTimeout(function () { $('#txtConDocumento_Detalle_Tercero_cursor' + index).focus(); }, 200);
                        break;
                    }
                    //Documento Referencia
                    if (Datos_F4_PlanContable[i].Referencia == 1) {
                        setTimeout(function () { $('#txtConDocumento_Detalle_Referencia_cursor' + index).focus(); }, 200);
                        break;
                    }
                    setTimeout(function () { $('#txtConDocumento_Detalle_Debito_cursor_' + index).focus(); }, 200);

                    break;
                case "Tercero":
                    //Documento Referencia
                    if (Datos_F4_PlanContable[i].Referencia == 1) {
                        setTimeout(function () { $('#txtConDocumento_Detalle_Referencia_cursor' + index).focus(); }, 200);
                        break;
                    }
                    setTimeout(function () { $('#txtConDocumento_Detalle_Debito_cursor_' + index).focus(); }, 200);

                    break;
                case "Referencia":
                    setTimeout(function () { $('#txtConDocumento_Detalle_Debito_cursor_' + index).focus(); }, 200);
                    break;
                case "Debito":
                    setTimeout(function () { $('#txtConDocumento_Detalle_Credito_cursor_' + index).focus(); }, 200);
                    break;
                case "Credito":
                    if (Datos_F4_PlanContable[i].Base == 1) {
                        setTimeout(function () { $('#txtConDocumento_Detalle_Base_cursor_' + index).focus(); }, 200);
                        break;
                    } else {
                        return true;
                        break;
                    }
                    break;
            }

            break;
        }

    }


}

///Actualiza en las listas inferiores, la descripción de la cuenta y el tercero
function actualizar_descripcion_campos_encabezado(registro_actual) {


    var cuenta = $("#txtConDocumento_Detalle_CuentaContable_cursor_" + registro_actual).val();
    if (cuenta != undefined) {
        $("#txtConDocumentoDescripcionCuenta").dxLookup({ value: cuenta });
    } else {
        $("#txtConDocumentoDescripcionCuenta").dxLookup({ value: "" });
    }

    var tercero = $("#txtConDocumento_Detalle_Tercero_cursor_" + registro_actual).val();
    if (tercero != undefined) {
        $("#txtConDocumentoDescripcionTercero").dxSelectBox({ value: tercero });
    } else {
        $("#txtConDocumentoDescripcionTercero").dxSelectBox({ value: "" });
    }
}

function condocumento_detalle_pendiente_Por_Actualizar(index) {
    $("#txtConDocumento_Detalle_Boton_" + index).show();
    $("#txtConDocumento_Detalle_Boton_" + index).dxButton({ accessKey: "si" });
}

function ConDetalle_actualizado(index) {
    $("#txtConDocumento_Detalle_Boton_" + index).hide();
    $("#txtConDocumento_Detalle_Boton_" + index).dxButton({ accessKey: "no" });
}

app.controller('F4PlanContableEquivalenteController', function F4PlanContableEquivalenteController($scope, $rootScope, $location, SrvPlanContable) {

    SrvPlanContable.ObtenerEquivalente().then(function (data) {
        Datos_F4_PlanContableEquivalente = data;
        $("#gridF4PlanContableEquivalente").dxDataGrid({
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
                    $('#txtFiltroDescripcion_Equivalente_').focus();
                } else {
                    $('#txtFiltroCodigo_Equivalente_').focus();
                }
            },
            onToolbarPreparing: function (e) {
                setTimeout(function () {
                    $('#gridF4PlanContableEquivalente :input:first').attr('id', 'txtFiltroCodigo_Equivalente_');
                    $('#gridF4PlanContableEquivalente :input:eq(1)').attr('id', 'txtFiltroDescripcion_Equivalente_');
                    $('#gridF4PlanContableEquivalente :input:eq(1)').focus();


                    $('#gridF4PlanContableEquivalente :input:first').attr('tabindex', '4000000');
                    $('#gridF4PlanContableEquivalente :input:eq(1)').attr('tabindex', '4000001');

                    $('#txtFiltroCodigo_Equivalente_').attr('title', 'Para buscar por la descripción presione la tecla enter o la tecla Tab');

                    $('#txtFiltroCodigo_Equivalente_').keydown(function (event) {
                        if (event.keyCode == 39) {
                            $('#txtFiltroDescripcion_Equivalente_').focus();
                        }
                        if (event.keyCode == 40) {
                            $('#gridF4PlanContableEquivalente').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4PlanContableEquivalente tr:eq(2)').focus();
                        }
                    });
                    $('#txtFiltroDescripcion_Equivalente_').keydown(function (event) {
                        if (event.keyCode == 37) {
                            $('#txtFiltroCodigo_Equivalente_').focus();
                        } if (event.keyCode == 40) {
                            $('#gridF4PlanContableEquivalente').dxDataGrid({ focusedRowIndex: 0 });
                            $('#gridF4PlanContableEquivalente tr:eq(2)').focus();
                        }
                    });
                }, 200)
            },
            onKeyDown: function (data) {
                if (data.event.originalEvent.key == 'Enter') {
                    Obtener_F4_PlanContableEquivalente(CodigoCuentaGlobal);
                    cerrarModal('modal_F4_PlanContableEquivalente');
                    //Se debe buscar el foco del siguiente campo

                    setTimeout(function () { $('#txtConDocumento_Detalle_cursor_' + condocumento_idControlidCuenta).focus() }, 200);

                }
            }
			, onFocusedRowChanged: function (e) {
			    try {
			        CodigoCuentaGlobal = e.row.key;
			    } catch (e) {
			        $("#gridF4PlanContableEquivalente").dxDataGrid("instance").refresh();
			    }
			},
            onRowDblClick: function (e) {
                Obtener_F4_PlanContableEquivalente(e.key);
                cerrarModal('modal_F4_PlanContableEquivalente');
                //Se debe buscar el foco del siguiente campo
                if (configuracion_comprobante_condocumento.modo_contable_empresa == "2") { //Mixto						
                    setTimeout(function () { $('#txtConDocumento_Detalle_CuentaEQ_cursor_' + condocumento_idControlidCuenta).focus() }, 200);
                } else {
                    setTimeout(function () { $('#txtConDocumento_Detalle_cursor_' + condocumento_idControlidCuenta).focus() }, 200);
                }
            },
            columns: [
			{
			    caption: "Codigo",
			    dataField: "Codigo"
			}, {
			    caption: "Descripcion",
			    dataField: "Descripcion"
			}
            ]
        });

    });

    //Proceso que gestiona el comprobante seleccionado
    Obtener_F4_PlanContableEquivalente = function (Codigo) {
        return SeleccionarComprobanteContableEquivalente(Codigo);
    };

    function SeleccionarComprobanteContableEquivalente(Codigo) {
        var total = Datos_F4_PlanContableEquivalente.length;
        var CuentaExiste = false;
        for (i = 0; i < total; i++) {
            if (Datos_F4_PlanContableEquivalente[i].Codigo == Codigo) {

                if (Datos_F4_PlanContableEquivalente[i].CuentaMovimiento) {
                    $("#txtConDocumento_Detalle_CuentaEQ_" + condocumento_idControlidCuenta).dxTextBox({ value: Datos_F4_PlanContableEquivalente[i].Codigo });
                    CuentaExiste = true;
                } else {
                    DevExpress.ui.notify("Cuenta no existe o no es de nivel de detalle", 'error', 3000);
                }
                break;
            }
        }
        if (CuentaExiste == false) {
            $('#txtConDocumento_Detalle_CuentaEQ_cursor_' + condocumento_idControlidCuenta).focus();
            DevExpress.ui.notify("Cuenta no existe o no es de nivel de detalle", 'error', 3000);
            return false;
        }
        return true;
    }

});

function AbrirModalConDocumentoDetallePlanContableEquivalente(control, tipo) {
    //Asignamos el nombre del control que esta solicitando la busqueda del Cuenta
    condocumento_idControlidCuenta = control;

    if (event.keyCode == "115" || tipo == "Boton") {

        abrirModal("modal_F4_PlanContableEquivalente");

        $("#gridF4PlanContableEquivalente").dxDataGrid({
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
            columns: [
			{
			    caption: "Codigo",
			    dataField: "Codigo"
			}, {
			    caption: "Descripcion",
			    dataField: "Descripcion"
			}
            ]
        });

        //Envio el foco al filtro de busqueda
        $('#txtFiltroCodigo_Equivalente_F4PlanContableEquivalente').val("");
        var txtconId = $('#txtFiltroCodigo_Equivalente_F4PlanContableEquivalente');
        if (txtconId.length == 0) {
            $('#gridF4PlanContableEquivalente :input:first').attr('id', 'txtFiltroCodigo_Equivalente_F4PlanContableEquivalente');
        }

        ////*********Se agrega procedimiento para crear funciones de teclas en el grid
        $('#gridF4PlanContableEquivalente :input:first').attr('id', 'txtFiltroCodigo_Equivalente_');
        $('#gridF4PlanContableEquivalente :input:eq(1)').attr('id', 'txtFiltroDescripcion_Equivalente_');
        $('#gridF4PlanContableEquivalente :input:eq(1)').focus();


        $('#gridF4PlanContableEquivalente :input:first').attr('tabindex', '4000000');
        $('#gridF4PlanContableEquivalente :input:eq(1)').attr('tabindex', '4000001');

        $('#txtFiltroCodigo_Equivalente_').attr('title', 'Para buscar por la descripción presione la tecla enter o la tecla Tab');

        $('#txtFiltroCodigo_Equivalente_').keydown(function (event) {
            if (event.keyCode == 39) {
                $('#txtFiltroDescripcion_Equivalente_').focus();
            }
            if (event.keyCode == 40) {
                $('#gridF4PlanContableEquivalente').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4PlanContableEquivalente tr:eq(2)').focus();
            }
        });
        $('#txtFiltroDescripcion_Equivalente_').keydown(function (event) {
            if (event.keyCode == 37) {
                $('#txtFiltroCodigo_Equivalente_').focus();
            } if (event.keyCode == 40) {
                $('#gridF4PlanContableEquivalente').dxDataGrid({ focusedRowIndex: 0 });
                $('#gridF4PlanContableEquivalente tr:eq(2)').focus();
            }
        });

        $('#txtFiltroCodigo_Equivalente_').focus(function () {
            $('#gridF4PlanContableEquivalente').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'codigo';
        });
        $('#txtFiltroDescripcion_Equivalente_').focus(function () {
            $('#gridF4PlanContableEquivalente').dxDataGrid({ focusedRowIndex: -1 });
            foco_campo_actual_ = 'descripcion';
        });

        $('#gridF4PlanContableEquivalente').dxDataGrid("instance").clearFilter();


    }
}