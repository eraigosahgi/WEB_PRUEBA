var Agregar = false;
var Editar = false;
var Eliminar = false;

DocumentosPago_Storage = [];
AlmacenDocumentosPago = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: DocumentosPago_Storage
});

var
Datos_DocumentosPago_Fecha,
Datos_DocumentosPago_F_Pago,
Datos_DocumentosPago_Banco,
Datos_DocumentosPago_Pago,
Datos_DocumentosPago_Diferencia,
Datos_DocumentosPago_Observaciones;

app.controller('DocumentosPagoConsultaController', function DocumentosPagoConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvDocumentosPago, SrvTerceros, SrvTransacciones, SrvConceptosPago, SrvPlanContable, SrvConDocumentos) {
	$('#lbltituloPagina').text("Consulta de Pagos");
	$('#lblRutaPagina').text("Consulta de Pagos");

	var txtDocumento_Lista_Transacciones = "";
	var txtDocumento_Numero_Documento = "";
	var fecha_inicio = new Date().toDateString();
	var fecha_fin = new Date().toDateString();

	var now = new Date().toDateString();

	//Tercero
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Tercero",
		Nombre: 'Filtro_Documento_Tercero',
		//urlapi: '/api/Terceros/Consultar?valida_permiso=false',
		urlapi2: '/api/Terceros/Consultar?valida_permiso=false',
		urlapi3: '/api/Terceros/ConsultarPorCodigo?codigo_identificacion=',
		ValidarVacio: true,
		index: 4,
		LargoCodigo: 4,
		LargoTexto: 8,
		Campo_Seguridad: "IdSeguridad",
		EsFiltro: true
	}
	).then(function (Datos) {
		$scope.Filtro_Documento_Tercero = Datos;
	});




	$("#Documento_Consulta_FechaInicial").dxDateBox({
		value: now,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			fecha_inicio = new Date(data.value).toISOString();
			$("#Documento_Consulta_FechaFinal").dxDateBox({ min: fecha_inicio });
		}

	});

	$("#Documento_Consulta_FechaFinal").dxDateBox({
		value: now,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			fecha_fin = new Date(data.value).toISOString();
			$("#Documento_Consulta_FechaInicial").dxDateBox({ max: fecha_fin });
		}

	});

	//Carga de transacciones
	SrvTransacciones.ObtenerSinPermiso().then(function (datos) {
		var DocumentosDatosTransacciones = function () {
			return new DevExpress.data.CustomStore({
				loadMode: "raw",
				key: "Codigo",
				load: function () {
					return JSON.parse(JSON.stringify(datos));
				}
			});
		};



		$("#filtros_Documento_Transaccion").dxDropDownBox({
			dropDownOptions: { width: 500 },
			valueExpr: "Codigo",
			placeholder: "Seleccione un Item",
			displayExpr: "Descripcion",
			showClearButton: true,
			dataSource: DocumentosDatosTransacciones(),
			contentTemplate: function (e) {
				var value = e.component.option("value"),
					$dataGrid = $("<div>").dxDataGrid({
						dataSource: e.component.option("dataSource"),
						allowColumnResizing: true,
						columns:
							[
								 {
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
							txtDocumento_Lista_Transacciones = keys;
						}
					});

				dataGrid = $dataGrid.dxDataGrid("instance");

				e.component.on("valueChanged", function (args) {
					var value = args.value;
					dataGrid.selectRows(value, false);



					$("#filtros_Documento_Transaccion").dxDropDownBox({
						buttons: [{
							name: "btnaceptar",
							location: "before",
							options: {
								icon: "check",
								type: "default",
								visible: true,
								onClick: function () {
									$("#filtros_Documento_Transaccion").dxDropDownBox("instance").close();
									$("#filtros_Documento_Transaccion").dxDropDownBox({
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


		$("#Documento_Consulta_FechaInicial").dxDateBox({ value: new Date().toDateString() });
		$("#Documento_Consulta_FechaFinal").dxDateBox({ value: new Date().toDateString() });
	});


	$("#filtros_Documento_NumeroDocumento").dxNumberBox({
		onValueChanged: function (data) {
			txtDocumento_Numero_Documento = data.value;
		}
	});

	$scope.ButtonOptionsConsultar = {
		text: 'Consultar',
		type: 'default',
		tabIndex: 5,
		onClick: function (e) {
			ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Tercero);

			var filtros = {
				transacciones: (txtDocumento_Lista_Transacciones == undefined || txtDocumento_Lista_Transacciones == "") ? "" : txtDocumento_Lista_Transacciones,
				fecha_inicio: new Date(fecha_inicio).toDateString(),
				fecha_fin: new Date(fecha_fin).toDateString(),
				documento: (txtDocumento_Numero_Documento == undefined || txtDocumento_Numero_Documento == "") ? "" : txtDocumento_Numero_Documento,
				tercero: (txt_hgi_Filtro_Documento_Tercero == undefined || txt_hgi_Filtro_Documento_Tercero == "") ? "" : txt_hgi_Filtro_Documento_Tercero
			};
			var filtrojson = JSON.stringify(filtros);
			sessionStorage.setItem("Filtro_Documentos", filtrojson);
		}
	};


	

	//Obtener lista de documentos
	function ObtenerDocumentos(Transacciones, f_inicio, f_fin, Documento, Tercero) {
		SrvDocumentos.ObtenerGeneral(Transacciones, f_inicio, f_fin, Documento, Tercero).then(function (Documentos) {
			Eliminar = Documentos.Eliminar;
			Editar = Documentos.Editar;
			Agregar = Documentos.Ingresar;
			Documentos = Documentos.Datos;
			$("#ListagridDocumentosPaago").dxDataGrid({
				"export": {
					enabled: true,
					fileName: "Documentos",
					id: "BtnExportar",
					allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
				},
				dataSource: Documentos,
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
								ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Tercero);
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
								window.location.assign("../Masters/Master.html#!/DocumentosGestion");
							}
						}
					})
				},
				onContentReady: function (e) {
					if (Agregar) {
						$("#BtnAgregarDocumento").dxButton({
							icon: "plus",
							onClick: function (e) {
								//console.log("Funcion para crear nuevo Documento");
							}
						});
					}
				},
				onFocusedRowChanged: function (e) {
					try {
						CodigoProductoGlobal = e.row.key;
					} catch (e) {
						$("#ListagridDocumentosPaago").dxDataGrid("instance").refresh();
					}
				}, onCellPrepared: function (options) {
					var fieldData = options.value,
						fieldHtml = "";
					try {

						if (options.column.dataField == "IntTotal" || options.column.dataField == "IntValor" || options.column.dataField == "IntSubtotal" || options.column.dataField == "IntDDescuento" || options.column.dataField == "IntVrImpuesto1" || options.column.dataField == "IntIva" || options.column.dataField == "IntNeto" || options.column.dataField == "IntRetFte") {
							if (fieldData != undefined) {
								var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
								options.cellElement.html(resultado);
							}
						}
					} catch (err) {
					}

				},
				columns: [
				{
					caption: "Gestión",
					width: "auto",
					cellTemplate: function (container, options) {


						//var linkPDF = (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF != "") ? '<a style="margin-top:-15px; margin-left:10px; display: inline-block;"   href="' + options.data.facturae.StrRutaPDF + '" target="_blank"; class="icon-file-pdf" title="ver PDF"></a>' : ""
						var linkPDF = '<a style="margin-top:-15px; margin-left:10px; display: inline-block; cursor:pointer;" title="Imprimir" class="icon-file-pdf" title="ver PDF"></a>';

						var linkXML = (options.data.facturae.StrRutaXML != null && options.data.facturae.StrRutaXML != "") ? '<a style="margin-top:-15px; margin-left:10px; display: inline-block;"   href="' + options.data.facturae.StrRutaXML + '" target="_blank"; class="icon-file-xml" title="ver XML"></a>' : ""

						try {
							Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
						} catch (e) { }


						try {
							Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";
						} catch (e) { }


						$("<div>")
							.append(
								$("<a style=' display: inline-block;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
									elementAttr: { title: "Editar" },
									onClick: function () {
										window.location.assign("../Masters/Master.html#!/DocumentosGestion/" + options.data.IdSeguridad);
									}
								}).removeClass("dx-button dx-button-normal dx-widget")
						)
						.append(
								$("<a style=' display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
									elementAttr: { title: "Eliminar" },
									onClick: function () {
										LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', EliminarDocumento, options.data.IdSeguridad);
									}
								}).removeClass("dx-button dx-button-normal dx-widget")
						).append(
								$(linkPDF).dxButton({
									elementAttr: { title: "Vista Previa" },
									onClick: function () {
										if (options.data.facturae.StrRutaPDF != null && options.data.facturae.StrRutaPDF) {
											window.open(options.data.facturae.StrRutaPDF);
										} else {

											if (options.data.IdSeguridad == null) {
												LoadSwalBasic('error', 'Proceso', "Documento sin Id de Seguridad", 'btn btn-danger', 'Aceptar');
											} else {
												SrvDocumentosElectronicos.ObtenerDocumento(options.data.IdSeguridad, options.data.StrTransaccion).then(function (data) {
													if (data.Ruta_Plataforma != "No se encontró una configuración para el ambiente y la versión solicitados.") {
														window.open(data.Ruta_Plataforma + "/Views/ReportDesigner/ReportViewer.aspx?Documento=" + data.Documento + "&Configuracion=" + data.Configuracion);
													} else {
														LoadSwalBasic('error', 'Proceso', "Debe configurar un ambiente en la transacción", 'btn btn-danger', 'Aceptar');
													}
												});
											}

										}
									}
								}).removeClass("dx-button dx-button-normal dx-widget")
						).append(
								$(linkXML).dxButton({
									onClick: function () {

									}
								}).removeClass("dx-button dx-button-normal dx-widget")
						)

							.append($(""))
							.appendTo(container);
					}
				},

				{
					dataField: "IdSeguridad",
					visible: false
				}, {
					caption: "Transacción",
					dataField: "IntTransaccion",
					dataType: "string",
				}, {
					caption: "Documento",
					dataField: "IntDocumento",
					dataType: "string",
				}, {
					caption: "Doc. Ref",
					dataField: "IntDocRef",
					dataType: "string",
					visible: false
				}
				, {
					caption: "Fecha",
					dataField: "DatFecha",
					dataType: "date",
					format: "yyyy-MM-dd",
				}, {
					caption: "Vencimiento",
					dataField: "DatVencimiento",
					dataType: "date",
					format: "yyyy-MM-dd",
					visible: false
				}, {
					caption: "Identificación",
					dataField: "StrTercero",
				}, {
					caption: "Nombre",
					dataField: "Nombre_Tercero",
					dataType: "string"
				},
				{
					caption: "Total",
					dataField: "IntTotal",

				}, {
					caption: "Valor",
					dataField: "IntValor",

					visible: false
				},
				{
					caption: "Sub total",
					dataField: "IntSubtotal",

					visible: false
				},
				{
					caption: "Descuento",
					dataField: "IntDDescuento",

					visible: false
				},
				{
					caption: "Imp. Consumo",
					dataField: "IntVrImpuesto1",

					visible: false
				},
				{
					caption: "Iva",
					dataField: "IntIva",

					visible: false
				},
				{
					caption: "Neto",
					dataField: "IntNeto",

					visible: false
				},
				{
					caption: "RetFte",
					dataField: "IntRetFte",

					visible: false
				}


				]

				//Totales
				, summary: {
					totalItems: [
					{
						column: "IntTotal",
						summaryType: "sum",
						displayFormat: "{0}",
						customizeText: function (data) {
							return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
						}
					},
					{
						column: "IntValor",
						summaryType: "sum",
						displayFormat: "{0}",
						customizeText: function (data) {
							return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
						}
					},
					{
						column: "IntSubtotal",
						summaryType: "sum",
						displayFormat: "{0}",
						customizeText: function (data) {
							return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
						}
					}, {
						column: "IntDDescuento",
						summaryType: "sum",
						displayFormat: "{0}",
						customizeText: function (data) {
							return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
						}
					},
					{
						column: "IntVrImpuesto1",
						summaryType: "sum",
						displayFormat: "{0}",
						customizeText: function (data) {
							return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
						}
					},
					{
						column: "IntIva",
						summaryType: "sum",
						displayFormat: "{0}",
						customizeText: function (data) {
							return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
						}
					},
					{
						column: "IntNeto",
						summaryType: "sum",
						displayFormat: "{0}",
						customizeText: function (data) {
							return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
						}
					},
					{
						column: "IntRetFte",
						summaryType: "sum",
						displayFormat: "{0}",
						customizeText: function (data) {
							return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
						}
					}
					]
				}

			});

			


		});
	}


	//Eliminar Documento
	function EliminarDocumento(IdSeguridad) {
		SrvDocumentos.Eliminar(IdSeguridad).then(function (data) {
			$("#lbldocumento_existencia").text("");
			try {
				if (data != "" && data != undefined) {
					LoadSwalBasic('error', 'Proceso', data, 'btn btn-danger', 'Aceptar');
				}
			} catch (e) {
				//Se coloca esta validación ya que no siempre llega esta propiedad
			}
			ObtenerDocumentos(txtDocumento_Lista_Transacciones, fecha_inicio, fecha_fin, txtDocumento_Numero_Documento, txt_hgi_Filtro_Documento_Tercero);
		});
	}
});
app.controller('DocumentosPagoController', function DocumentosPagoController($scope, $rootScope, $location, SrvComboTabla, SrvDocumentosPago, SrvTerceros, SrvTransacciones, SrvConceptosPago, SrvPlanContable, SrvConDocumentos) {


	var now = new Date().toDateString();

    $('#lbltituloPagina').text("Documentos de Pago");
    $('#lblRutaPagina').text("DocumentosPago");


    var ValidarGestionDocumentosPago = "ValidarGestionDocumentosPago";
    $("#summary_Documentos_Pago").dxValidationSummary(
	{
	    validationGroup: ValidarGestionDocumentosPago
	});


    //Campos
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Transacción",
        Nombre: 'DocumentosPago_Transaccion',
        urlapi: '/api/Transacciones/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 20000,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: ValidarGestionDocumentosPago
    }).then(function (Datos) {
        $scope.TxtDocumentosPago_Transaccion = Datos;
        setTimeout(function () {
            $("#txt_filtro_DocumentosPago_Transaccion").focus();
        }, 500)
    });

    $("#TxtDocumentosPago_Documento").dxNumberBox({
    	tabIndex: 0,
        name: "Documento",
        onValueChanged: function (data) {
            Datos_DocumentosPago_Banco = data.value;
        },
        //onKeyDown: function (data) {
        //    if (data.event.key == "Enter") {
        //        SrvTomaFisica.ObtenerBodega(txt_hgi_TomaFisica_Bodega, datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd).then(function (response) {
        //            ObtenerBodega(response.Datos);
        //        });
        //    }
        //}

    });


    SrvComboTabla.ObtenerFiltro({
        Titulo: "Tercero",
        Nombre: 'DocumentosPago_Tercero',
        urlapi2: '/api/Terceros/Consultar?valida_permiso=false',
        urlapi3: '/api/Terceros/ConsultarPorCodigo?codigo_identificacion=',
        ValidarVacio: true,
        index: 20001,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: ValidarGestionDocumentosPago
    }).then(function (Datos) {
        $scope.TxtDocumentosPago_Tercero = Datos;
    })



    $("#TxtDocumentosPago_Fecha").dxDateBox({        
        tabIndex: 20002,
        type: "date",
        displayFormat: "yyyy-MM-dd",
        value: new Date(now).toDateString()
    });


    $("#TxtDocumentosPago_F_Pago").dxDateBox({        
        tabIndex: 20003,
        type: "date",
        displayFormat: "yyyy-MM-dd",
        value: new Date(now).toDateString()
    });



    $("#BtnGrabar").dxButton({
        icon: "save",
        text: "Grabar",
        type: "success",
        tabIndex: 20004,
        validationGroup: ValidarGestionDocumentosPago,
        //onClick: function (e) {
        //    var result = e.validationGroup.validate();
        //    if (result.isValid) {
        //        GuardarEncabezado();
        //    } else {
        //        abrirModal("modal_Documento_validacion");
        //    }
        //},

    });


    $("#BtnCerrar").dxButton({
        tabIndex: 14,
        icon: "undo",
        text: "Atras",
        type: "default",
        //onClick: function (e) {
        //    $("#PnlgridBancos").show();
        //    $("#PnlGestionBancos").hide();
        //}
    })


    $("#BtnAnular").dxButton({
        tabIndex: 14,
        icon: "cut",
        text: "Anular",
        type: "danger",
        //onClick: function (e) {
        //    $("#PnlgridBancos").show();
        //    $("#PnlGestionBancos").hide();
        //}
    })


    $("#BtnImprimir").dxButton({
        tabIndex: 14,
        icon: "print",
        text: "Imprimir",
        type: "default",
        //onClick: function (e) {
        //    $("#PnlgridBancos").show();
        //    $("#PnlGestionBancos").hide();
        //}
    })



    /*Campos después de las grids*/

    SrvComboTabla.ObtenerFiltro({
        Titulo: "Concepto",
        Nombre: 'DocumentosPago_Concepto',
        urlapi: '/api/ConceptosPago/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 6,
        LargoCodigo: 12,
        LargoTexto: 0,
        Ocultar_Lista: true,
        Grupo_Validacion: "ValidarGestionDocumentosPago"
    }
).then(function (Datos) {
    $scope.TxtDocumentosPago_Concepto = Datos;
});


    SrvComboTabla.ObtenerFiltro({
        Titulo: "Cuenta",
        Nombre: 'DocumentosPago_Cuenta',
        urlapi: '/api/PlanContable/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 7,
        LargoCodigo: 12,
        LargoTexto: 0,
        Ocultar_Lista: true,
        Grupo_Validacion: "ValidarGestionDocumentosPago",
    }
        ).then(function (Datos) {
            $scope.TxtDocumentosPago_Cuenta = Datos;
        });


    SrvComboTabla.ObtenerFiltro({
        Titulo: "Tercero",
        Nombre: 'DocumentosPago_Terceros',
        urlapi: '/api/Terceros/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 8,
        LargoCodigo: 12,
        LargoTexto: 0,
        Ocultar_Lista: true,
        Grupo_Validacion: "ValidarGestionDocumentosPago"
    }
	).then(function (Datos) {
	    $scope.TxtDocumentosPago_Terceros = Datos;
	});


    $("#TxtDocumentosPago_Banco").dxNumberBox({
        tabIndex: 11,
        name: "Banco",
        format: "#,##0.00",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_DocumentosPago_Banco = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionDocumentosPago,
        validationRules: [{
            type: "stringLength",
            max: 50,
            message: "El banco no puede ser mayor a 50 caracteres"
        }]
    });


    $("#TxtDocumentosPago_Pago").dxNumberBox({
        tabIndex: 9,
        name: "Pago",
        format: "#,##0.00",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_DocumentosPago_Pago = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionDocumentosPago,
        validationRules: [{
            type: "stringLength",
            max: 50,
            message: "El pago no puede ser mayor a 50 caracteres"
        }]
    });

    $("#TxtDocumentosPago_Diferencia").dxNumberBox({
        tabIndex: 10,
        name: "Diferencia",
        format: "#,##0.00",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_DocumentosPago_Diferencia = data.value;
        }
    });

    $("#TxtDocumentosPago_Observaciones").dxTextArea({
        tabIndex: 12,
        placeholder: 'Observaciones',
        name: "DocumentosPago_Observaciones",
        onValueChanged: function (data) {
            Datos_DocumentosPago_Observaciones = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionDocumentosPago,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "No está permitido caracteres mayor a 50. "
        }]
    });




    /*GRIDS*/

   


    //Cargar Grid Cartera
    $("#gridCartera").dxDataGrid({
        dataSource: {
            store: DocumentosPago_Storage,
            reshapeOnPush: true
        },        
        columns: [


        {
            //dataField: "StridSeguridad",
            caption: "Transacción",

        },
        {
            caption: "Des",
            //dataField: "Ano",
        },
        {
            caption: "Doc",
            //dataField: "Periodo",
        },
        {
            caption: "Doc Ref",
            //dataField: "SaldoI",
        },
        {
            //dataField: "SaldoF",
            caption: "Inmueble",

        }, {
            caption: "Referencia",
            //dataField: "SaldoF",

        }, {
            caption: "Fecha",
            //dataField: "SaldoF",

        }, {
            caption: "Edad",
            //dataField: "SaldoF",

        }, {
            caption: "Valor",
            //dataField: "SaldoF",
        }


        ]
    });

    //Cargar Grid Documentos Pago
    $("#gridDocumentos_Pago").dxDataGrid({
        dataSource: {
            store: DocumentosPago_Storage,
            reshapeOnPush: true
        },
     
        columns: [


        {
            //dataField: "StridSeguridad",
            caption: "Transacción",
        },
        {
            caption: "Número de Documento",
            //dataField: "Ano",
        },
        {
            caption: "Concepto de Pago",
            //dataField: "Periodo",
        },
        {
            caption: "Naturaleza",
            //dataField: "SaldoI",
        },
        {
            caption: "Doc Ref",
            //dataField: "SaldoF",

        }, {
            caption: "Valor",
            //dataField: "SaldoF",
        }

        ]
    });

	//Cargar Grid Movimiento Bancario
    $("#gridMovimiento_Bancario").dxDataGrid({
    	dataSource: {
    		store: DocumentosPago_Storage,
    		reshapeOnPush: true
    	},
    	columns: [


        {
        	caption: "Forma Pago",
        },
        {

        	//dataField: "Banco",
        	caption: "Banco",
        },
        {
        	caption: "Doc Ref",

        },
        {
        	caption: "Valor",
        	//dataField: "SaldoI",
        },
        {
        	caption: "Naturaleza",
        	//dataField: "SaldoF",
        }

    	]
    });


});






