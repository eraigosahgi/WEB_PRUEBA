
//DevExpress.localization.locale(navigator.language);
var opcion_permiso = 10153;
var Transacciones = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;

var CodigoTransaccionGlobal;
var GrupoValidarTransaccionGestion = "GrupoValidarTransaccionGestion";
var GrupoValidarConsultaDian = "GrupoValidarConsultaDian";


Transacciones_Storage = [];
AlmacenTransacciones = new DevExpress.data.ArrayStore({
	key: "IntIdTransaccion",
	data: Transacciones_Storage
});


var
Datos_Codigo = "",
Datos_Descripcion = "",
Datos_PuntoVenta = 0,
Datos_TipoDocElectronico = 0,
Datos_Activa = 0,
Datos_ControlConsecutivo = 0,
Datos_Visible = 1,

//Documentos
Datos_Doc_ManejaDocRef = 0,
Datos_Doc_ManejaMoneda = 0,
Datos_Doc_CptoAdicional = 0,
Datos_Doc_FormaPago = 1,
Datos_Doc_ProductoGratis = 0;
Datos_Doc_IntIvaIncluido = 0,
Datos_Doc_IntManImpuesto1 = 0,
Datos_Doc_TributariosIva = 1,
Datos_TributariosFactura = 0,
Datos_Doc_Decimales_Detalle = 0,
Datos_Doc_Decimales_Cartera = 0,
Datos_Doc_Decimales_Totales = 0,
Datos_Doc_Plazo = 0,
Datos_Doc_Margen = -1,
Datos_Doc_Consecutivo = 0,
Datos_Doc_Observaciones = "",
Datos_Cartera_Maneja_Descuento = 0,
Datos_Cartera_Captura_Porcentaje_Descuento = 0,
Datos_Cartera_Captura_Descuento = 0,
Lista_Datos_Cartera_Captura_Porcentaje_Descuento = [],
Lista_Datos_Cartera_Maneja_Descuento = [],
//Dian
Datos_Dian_NroResolucion = "",
Datos_Dian_Prefijo = "",
Datos_Dian_FechaInicial = "",
Datos_Dian_FechaFinal = "",
Datos_Dian_FechaAprobacion = "",
Datos_Dian_Desde = "",
Datos_Dian_Hasta = "",
Datos_Dian_ClaveTecnica = "",
Datos_Dian_AvisoRango = "",
Datos_Dian_AvisoDias = "",
Datos_Dian_Ambiente = "",
Datos_Dian_IdSetDia = "",
Datos_Dian_FormatoResolucion = "",
Datos_Dian_Formato_Factura = 0,

//Parámetros
Datos_Parametros_ManReferencia1 = 0,
Datos_Parametros_TextoReferencia1 = "0",
Datos_Parametros_AlfaRef1 = 0,

//Impuestos
Datos_Impto_ReteFteTercero = 0,
Datos_Impto_ReteIvaTercero = 0,
Datos_Impto_ReteCreeProducto = 0;

//Defecto
Datos_Defecto_DocAdicional = "";


var tzoffset = (new Date()).getTimezoneOffset() * 60000;
var fecha_actual = (new Date(Date.now() - tzoffset)).toISOString().slice(0, -1);

var Datos_Grid;

var NuevoImpuesto = {
	"IntEmpresa": "",
	"IntTransaccion": "",
	"IntTerceroReg": "",
	"IntTerceroResp05": "",
	"IntTerceroResp07": "",
	"IntTerceroResp09": "",
	"IntTerceroGranC": "",
	"IntTerceroAutoR": "",
	"IntIva": 0,
	"IntRetIva": 0,
	"BolRetFuente": 0,
	"BolRetCree": 0,
	"IntRetIvaSubTotal": 0,
	"IntRetIca": 0,
	"IntRestaRetFte": 0,
	"IntRestaRetIva": 0,
	"IntRestaRetIca": 0,
	"IntPersonaReg": 0,
	"IdSeguridad": "1"
}

app.controller('TransaccionesConsultaController', function TransaccionesConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvTransacciones) {

	$('#lbltituloPagina').text("Maestro de Transacciones");
	$('#lblRutaPagina').text("Transacciones");


	$rootScope.obtenerTransacciones = function () {
		Transacciones_Storage = [];
		AlmacenTransacciones = new DevExpress.data.ArrayStore({
			key: "IntIdTransaccion",
			data: Transacciones_Storage
		});
		SrvTransacciones.Obtener().then(function (response) {
			$rootScope.consultarTransacciones(response);
		});
	}

	$rootScope.obtenerTransacciones();

	$scope.CodigoTransaccion;

	//Consultar Transacciones
	$rootScope.consultarTransacciones = function (data) {
		Agregar = data.Ingresar;
		Editar = data.Editar;
		Eliminar = data.Eliminar;

		Transacciones = data.Datos;
		$rootScope.cargarTransacciones(Transacciones);
		$("#gridTransacciones").dxDataGrid({
			dataSource: {
				store: AlmacenTransacciones,
				reshapeOnPush: true
			},
			"export": {
				enabled: true,
				fileName: "Transacciones",
				id: "BtnExportar",
				allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel"}
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			keyExpr: "IntIdTransaccion",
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
			onToolbarPreparing: function (e) {
				var dataGrid = e.component;

				e.toolbarOptions.items.unshift({

					location: "after",
					widget: "dxButton",
					options: {
						icon: "refresh", elementAttr: { title: "Actualizar" },
						onClick: function () {
							$rootScope.obtenerTransacciones();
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
							TransaccionesIrAGestion();
							$rootScope.nuevaTransaccion();
						}
					}
				});
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoTransaccionGlobal = e.row.key;
				} catch (e) {
					$("#gridTransacciones").dxDataGrid("instance").refresh();
				}
			},
			columns: [
			{
				caption: "Gestión",
				width: "auto",
				cellTemplate: function (container, options) {

					//Agregar = options.data.Permiso.Ingresar;

					Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
					Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

					$("<div>")
						.append(
							$("<a style='display: inline-block; text-decoration: none; margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								elementAttr: { title: "Editar" },
								onClick: function () {
									TransaccionesIrAGestion();
									$rootScope.editarTransaccion(options.data);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; text-decoration: none; margin-right:10px; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								elementAttr: { title: "Eliminar" },
								onClick: function () {
									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdTransaccion + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTransaccion, options.data.IntIdTransaccion);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a text='Copiar' style='display: inline-block; text-decoration: none; margin-right:10px; visibility:true;' class='dx-link dx-link-delete dx-icon-columnchooser'></a>&nbsp;&nbsp;").dxButton({
								elementAttr: { title: "Duplicar" },
								onClick: function () {

									swal.fire({
										title: 'Nueva Transacción',
										text: 'Por favor ingrese el código para el nuevo registro.',
										input: 'text',
										showCancelButton: true,
										inputClass: 'form-control',
										confirmButtonClass: 'btn btn-warning',
										confirmButtonText: 'Aceptar',
										cancelButtonClass: 'btn btn-light',
										cancelButtonText: 'Cerrar',
										inputValidator: function (value) {
											return !value && 'El código es requerido.'
										}
									}).then(function (result) {
										if (result.value) {
											CopiarTransaccion(options.data, result.value);
										} else {
											swal.close
										}
									});
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)

						.append($(""))
						.appendTo(container);
				}
			},
			{
				dataField: "IntIdTransaccion",
				caption: "Transacción",
				dataType: "string",
				width: "10%"
			}, {
				caption: "Descripción",
				dataField: "StrDescripcion",
				dataType: "string"
			},
			 {
			 	caption: "Consecutivo",
			 	dataField: "IntManConsecutivo",
			 	width: "10%",
			 	alignment: "center",
			 	cellTemplate: function (container, options) {
			 		Documento_Indice++;
			 		$('<div ></div>').dxCheckBox({
			 			value: options.data.IntManConsecutivo,
			 			readOnly: true,
			 		}).appendTo(container);
			 	}
			 }, {
			 	caption: "Activo",
			 	dataField: "IntEstado",
			 	width: "10%",
			 	alignment: "center",
			 	cellTemplate: function (container, options) {
			 		Documento_Indice++;
			 		$('<div ></div>').dxCheckBox({
			 			value: options.data.IntEstado,
			 			readOnly: true,
			 		}).appendTo(container);
			 	}
			 },

			]
		});
		$("#gridTransacciones").dxDataGrid("instance").refresh();

	}

	//Eliminar Transacción
	$rootScope.EliminarTransaccion = function (Transaccion) {
		SrvTransacciones.Eliminar(Transaccion).then(function (data) {
			AlmacenTransacciones.push([{
				type: "remove",
				key: Transaccion
			}]);

			$("#gridTransacciones").dxDataGrid("instance").refresh();
		});
	}

	//Carga los Datos al array
	$rootScope.cargarTransacciones = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				Transacciones_Storage = d;
				AlmacenTransacciones.push([{ type: "insert", data: Transacciones_Storage }]);
			});
		}
	}

	//Copiar Transacción
	function CopiarTransaccion(datos, codigo_destino) {

		var ObjTransacciones = ({
			//General
			IntEmpresa: datos.IntEmpresa,
			IntIdTransaccion: codigo_destino,
			StrDescripcion: datos.StrDescripcion,
			IntPuntoVenta: datos.IntPuntoVenta,
			IntCausacion: datos.IntCausacion,
			IntCuadre: datos.IntCuadre,
			IntOperacionDoc: datos.IntOperacionDoc,
			IntTipoDocumentoElectronico: datos.IntTipoDocumentoElectronico,
			IntEstado: datos.IntEstado,
			IntManConsecutivo: datos.IntManConsecutivo,
			IntVisible: datos.IntVisible,
			IntPrecioUnitario: datos.IntPrecioUnitario,
			IntImprimeCant0: datos.IntImprimeCant0,

			//Documentos
			IntDctoRef: datos.IntDctoRef,
			IntManMoneda: datos.IntManMoneda,
			IntConceptoDocAdicional: datos.IntConceptoDocAdicional,
			IntForPagoDIAN: datos.IntForPagoDIAN,
			IntGratis: datos.IntGratis,
			IntIvaIncluido: datos.IntIvaIncluido,
			IntManImpuesto1: datos.IntManImpuesto1,
			IntIva: datos.IntIva,
			IntFactura: datos.IntFactura,
			IntDecimalesDet: datos.IntDecimalesDet,
			IntDecimalesCartera: datos.IntDecimalesCartera,
			IntDecimalesTotales: datos.IntDecimalesTotales,
			IntPlazoDoc: datos.IntPlazoDoc,
			IntUtilidad: datos.IntUtilidad,
			IntActualizaConsecutivo: datos.IntActualizaConsecutivo,
			StrObservaciones: datos.StrObservaciones,
			//Cartera
			IntDescuento: datos.IntDescuento,
			IntCapPorDescuento: datos.IntCapPorDescuento,
			IntCapturaDescuento: datos.IntCapturaDescuento,

			IntCasos: datos.IntCasos,
			IntParametro1: datos.IntParametro1,
			IntOpControlReferencia: datos.IntOpControlReferencia,
			IntPagos: datos.IntPagos,
			IntForPagoDIAN: datos.IntForPagoDIAN,
			IntVlrBaseImpto: datos.IntVlrBaseImpto,
			IntTalla: datos.IntTalla,
			IntColor: datos.IntColor,
			IntLote: datos.IntLote,
			StrTerceroDef: datos.StrTerceroDef,
			StrClaseDef: datos.StrClaseDef,
			StrFPAnticiposDef: datos.StrFPAnticiposDef,
			StrValParametro1: datos.StrValParametro1,
			StrValParametro2: datos.StrValParametro2,
			StrValParametro3: datos.StrValParametro3,
			StrValParametro4: datos.StrValParametro4,
			IntEditableValor1: datos.IntEditableValor1,
			IntEditableValor2: datos.IntEditableValor2,
			IntEditableValor3: datos.IntEditableValor3,
			IntEditableValor4: datos.IntEditableValor4,
			IntManPresupuesto: datos.IntManPresupuesto,

			//Cartera
			IntDefaultCartera: datos.IntDefaultCartera,
			IntDescuentoFinProd: datos.IntDescuentoFinProd,
			IntTipoReciboPago: datos.IntTipoReciboPago,

			//Inventarios
			StrFactorTexto: datos.StrFactorTexto,
			IntTipoTransaccion: datos.IntTipoTransaccion,
			IntTipoCosteo: datos.IntTipoCosteo,
			IntIncrementaSerie: datos.IntIncrementaSerie,
			IntTrEnsamble: datos.IntTrEnsamble,
			StrBodegaDef: datos.StrBodegaDef,
			StrBodegaDDef: datos.StrBodegaDDef,
			StrCCostoDef: datos.StrCCostoDef,
			StrSubCCostoDef: datos.StrSubCCostoDef,
			StrSucursalesDef: datos.StrSucursalesDef,
			IntCambiaVrUnitario: datos.IntCambiaVrUnitario,
			IntRegrabaDoc: datos.IntRegrabaDoc,

			//Pedidos
			IntTransaccionPedido: datos.IntTransaccionPedido,
			IntTipoComprobante: datos.IntTipoComprobante,
			IntTransaccionGenDocumento: datos.IntTransaccionGenDocumento,

			//Dian
			StrNumResolucion: datos.StrNumResolucion,
			StrPrefijo: datos.StrPrefijo,
			DatFechaIniResol: datos.DatFechaIniResol,
			DatFechaResol: datos.DatFechaResol,
			DatFechaAprob: datos.DatFechaAprob,
			IntDocI: datos.IntDocI,
			IntDocF: datos.IntDocF,
			StrClaveTecnicaDIAN: datos.StrClaveTecnicaDIAN,
			IntAvisoRango: datos.IntAvisoRango,
			IntAvisoRangoDias: datos.IntAvisoRangoDias,
			IntEstadoFacturaE: datos.IntEstadoFacturaE,
			StrIdSetDian: datos.StrIdSetDian,
			StrResolucion: datos.StrResolucion,
			IntFormatoFactura: datos.IntFormatoFactura,
			IntVersionFe: datos.IntVersionFe,
			IntDocRefDian: datos.IntDocRefDian,
			InDespatchReference: datos.InDespatchReference,
			IntAdditionalReference: datos.IntAdditionalReference,
			IntFechaAdditionalReference: datos.IntFechaAdditionalReference,
			IntReceiptDocument: datos.IntReceiptDocument,

			//Parametros
			StrTipoTerceroRef: datos.StrTipoTerceroRef,
			StrMonedaDocAux: datos.StrMonedaDocAux,
			IntAplicaValParametrodatos: datos.IntAplicaValParametrodatos,
			IntAplicaValParametro2: datos.IntAplicaValParametro2,
			IntAplicaValParametro3: datos.IntAplicaValParametro3,
			IntAplicaValParametro4: datos.IntAplicaValParametro4,
			IntManReferencia1: datos.IntManReferencia1,
			StrTextoReferencia1: datos.StrTextoReferencia1,
			IntAlfaRef1: datos.IntAlfaRef1,

			//Pagos
			StrConceptoPago: datos.StrConceptoPago,
			StrTipoCarteraDiferencia: datos.StrTipoCarteraDiferencia,
			IntTipoReciboAux: datos.IntTipoReciboAux,


			//Impuestos
			IntBaseReteFteXTercero: datos.IntBaseReteFteXTercero,
			IntBaseReteIvaXTercero: datos.IntBaseReteIvaXTercero,
			IntBaseReteCreeAIU: datos.IntBaseReteCreeAIU,
			//Defecto
			StrConceptoDocAdicionalDef: datos.StrConceptoDocAdicionalDef

		});

		SrvTransacciones.Guardar(ObjTransacciones).then(function (data) {

			$rootScope.obtenerTransacciones();
			FocoRegistro(data.IntIdTransaccion);

			$("#gridTransacciones").dxDataGrid("instance").refresh();
			$("#gridTransacciones").dxDataGrid("instance").focus();

			TransaccionesIrAConsulta();
			LoadSwalBasic('success', 'Notificación', 'Registro duplicado correctamente.', 'btn btn-success', 'Aceptar');


		}, function (response) {
			$('#txtIntIdTransaccion').focus();
		});

	}

});



var transaccion_impuestos = [];

var AlmacenImpuestos = new DevExpress.data.ArrayStore({
	key: "IdSeguridad",
	data: transaccion_impuestos,
});
var Lista_Impuestos_Transaccion = [];

var Impuestos_Indice = 100;


var impuestos_en_blanco = [{
	"IntEmpresa": null,
	"IntTransaccion": null,
	"IntTerceroReg": null,
	"IntTerceroResp05": null,
	"IntTerceroResp07": null,
	"IntTerceroResp09": null,
	"IntTerceroGranC": null,
	"IntTerceroAutoR": null,
	"IntIva": null,
	"IntRetIva": null,
	"BolRetFuente": null,
	"BolRetCree": null,
	"IntRetIvaSubTotal": null,
	"IntRetIca": null,
	"IntRestaRetFte": null,
	"IntRestaRetIva": null,
	"IntRestaRetIca": null,
	"IntPersonaReg": null,
}];



app.controller('TransaccionesGestionController', function TransaccionesGestionController($scope, $rootScope, $routeParams, $location, SrvComboTabla, SrvTransacciones, SrvRegimenTrib, SrvFEResolucion, SrvDatosFijos) {

	$("#summary_transaccion").dxValidationSummary({ validationGroup: GrupoValidarTransaccionGestion });

	$("#TxtTransaccion_Codigo").dxTextBox({
		tabIndex: opcion_permiso + 1000,
		name: "controlTxtTransaccion_Codigo",
		accessKey: "IntIdTransaccion",
		onValueChanged: function (data) {
			Datos_Codigo = data.value;
		}
		, onFocusOut: function (data) {
			if (Proceso == "Nuevo") {
				MaestroExiste(AlmacenTransacciones, "IntIdTransaccion", "StrDescripcion", data.component._changedValue);
			}
		}
	}).dxValidator({
		validationGroup: GrupoValidarTransaccionGestion,
		validationRules: [{
			type: "required",
			message: "El código es requerido."
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "El valor en letras no puede ser mayor a 50 caracteres."
		}]
	});

	$("#TxtTransaccion_Descripcion").dxTextBox({
		tabIndex: opcion_permiso + 1001,
		name: "controlTxtTransaccion_Descripcion",
		onValueChanged: function (data) {
			Datos_Descripcion = data.value;
		},
		onKeyDown: function (data) {
			if (data.event.keyCode == "13") {
				CambiarTab("General");
			}
		},

	}).dxValidator({
		validationGroup: GrupoValidarTransaccionGestion,
		validationRules: [{
			type: "required",
			message: "La descripción es requerida."
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "El valor en letras no puede ser mayor a 50 caracteres"
		}]
	});


	/*PESTAÑA GENERAL*/

	//$("#TxtTransaccion_PuntoVenta").dxCheckBox({
	//	tabIndex: opcion_permiso + 1001,
	//	text: 'Punto Venta',
	//	onValueChanged: function (data) {
	//		Datos_PuntoVenta = (data.value == true || data.value == "1") ? 1 : 0;
	//	}
	//});

	$("#TxtTransaccion_Activa").dxCheckBox({
		tabIndex: opcion_permiso + 1002,
		text: 'Activa',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_Activa = data.value;
		}
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Cuadre',
		urlapi: '/api/DatosFijos/ConsultarOperaciones/',
		ValidarVacio: true,
		index: opcion_permiso + 1003,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtTransaccion_Cuadre = Datos;
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'OperacionDoc',
		Titulo: 'Operación Documento',
		urlapi: '/api/DatosFijos/ConsultarOperaciones/',
		ValidarVacio: true,
		index: opcion_permiso + 1004,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtTransaccion_OperacionDoc = Datos;
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'TipoDocElectronico',
		Titulo: 'Tipo Documento Electrónico',
		urlapi: '/api/DatosFijos/ConsultarTipoDocumentoElectronico/',
		ValidarVacio: true,
		index: opcion_permiso + 1005,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtTransaccion_TipoDocElectronico = Datos;
	});

	$("#TxtTransaccion_ControlConsecutivo").dxCheckBox({
		tabIndex: opcion_permiso + 1006,
		text: 'Control Consecutivo',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_ControlConsecutivo = data.value;
		}
	});

	$("#TxtTransaccion_Visible").dxCheckBox({
		tabIndex: opcion_permiso + 1007,
		text: 'Visible',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_Visible = data.value;
		},
		onClick: function () {
			CambiarTab("Documentos");
		},
		onContentReady: function (e) {
			$('#TxtTransaccion_Visible').keydown(function (data) {
				if (data.keyCode == 13 || data.keyCode == 113) {
					CambiarTab("Documentos");
					setTimeout(function (e) {
						$("#TxtTransaccion_Doc_ManejaDocRef").focus();
					}, 400);

				}
			});
		}
	});


	/*PESTAÑA DOCUMENTOS*/

	$("#TxtTransaccion_Doc_ManejaDocRef").dxCheckBox({
		tabIndex: opcion_permiso + 1007,
		text: 'Maneja Doc Ref',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_Doc_ManejaDocRef = data.value;
		}
	});

	$("#TxtTransaccion_Doc_ManejaMoneda").dxCheckBox({
		tabIndex: opcion_permiso + 1008,
		text: 'Maneja Moneda',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_Doc_ManejaMoneda = data.value;
		}
	});

	$("#TxtTransaccion_Doc_Cpto_Doc_Adicional").dxCheckBox({
		tabIndex: opcion_permiso + 1009,
		text: 'Cpto. Doc. Adicional',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_Doc_CptoAdicional = data.value;
		}
	});

	$("#TxtTransaccion_Doc_Forma_Pago").dxCheckBox({
		tabIndex: opcion_permiso + 1010,
		text: 'Forma de Pago Documento',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_Doc_FormaPago = data.value;
		}
	});

	$("#TxtTransaccion_Doc_Producto_Gratis").dxCheckBox({
		tabIndex: opcion_permiso + 1011,
		text: 'Producto Gratis',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_Doc_ProductoGratis = data.value;
		}
	});

	SrvComboTabla.ObtenerFiltro({
		Titulo: 'Iva',
		Nombre: 'TributariosIva',
		urlapi: '/api/DatosFijos/ConsultarTipoIva/',
		ValidarVacio: true,
		index: opcion_permiso + 1012,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtTransaccion_Doc_Tributarios_Iva = Datos;
	});

	SrvComboTabla.ObtenerFiltro({
		Titulo: 'Factura',
		Nombre: 'TributariosFactura',
		urlapi: '/api/DatosFijos/ConsultarFactura/',
		ValidarVacio: true,
		index: opcion_permiso + 1013,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtTransaccion_Doc_Tributarios_Factura = Datos;
	});

	$("#TxtTransaccion_Doc_IntIvaIncluido").dxCheckBox({
		tabIndex: opcion_permiso + 1014,
		text: 'Imp. Incluidos',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;

			Datos_Doc_IntIvaIncluido = data.value;
		}
	});

	$("#TxtTransaccion_Doc_IntManImpuesto1").dxCheckBox({
		tabIndex: opcion_permiso + 1015,
		text: 'Impuesto1',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;

			Datos_Doc_IntManImpuesto1 = data.value;
		}
	});

	$("#TxtTransaccion_Doc_Decimales_Detalle").dxNumberBox({
		tabIndex: opcion_permiso + 1016,
		showSpinButtons: true,
		onValueChanged: function (data) {
			Datos_Doc_Decimales_Detalle = data.value;
		}
	});

	$("#TxtTransaccion_Doc_Decimales_Cartera").dxNumberBox({
		tabIndex: opcion_permiso + 1017,
		showSpinButtons: true,
		onValueChanged: function (data) {
			Datos_Doc_Decimales_Cartera = data.value;
		}
	});

	$("#TxtTransaccion_Doc_Decimales_Totales").dxNumberBox({
		tabIndex: opcion_permiso + 1018,
		showSpinButtons: true,
		onValueChanged: function (data) {
			Datos_Doc_Decimales_Totales = data.value;
		}
	});

	$("#TxtTransaccion_Doc_Plazo").dxRadioGroup({
		tabIndex: opcion_permiso + 1019,
		items: datos_plazo,
		layout: "vertical",
		displayExpr: "Descripcion",
		valueExpr: "Codigo",
		onValueChanged: function (data) {
			Datos_Doc_Plazo = data.value;
		},
		onContentReady: function (e) {
			$('#TxtTransaccion_Doc_Plazo').keydown(function (data) {
				if (data.keyCode == 13 || data.keyCode == 113) {
					$("#TxtTransaccion_Doc_Margen").focus();
				}
			});
		}
	});

	$("#TxtTransaccion_Doc_Margen").dxRadioGroup({
		tabIndex: opcion_permiso + 1020,
		items: datos_operaciones,
		layout: "vertical",
		displayExpr: "Descripcion",
		valueExpr: "Codigo",
		onValueChanged: function (data) {
			Datos_Doc_Margen = data.value;
		},
		onContentReady: function (e) {
			$('#TxtTransaccion_Doc_Margen').keydown(function (data) {
				if (data.keyCode == 13 || data.keyCode == 113) {
					$('textarea[name="controlTxtTransaccion_Observaciones"]').focus();
				}
			});
		}
	});

	//$("#TxtTransaccion_Doc_Consecutivo").dxRadioGroup({
	//	tabIndex: opcion_permiso + 1021,
	//	items: datos_consecutivo,
	//	layout: "vertical",
	//	displayExpr: "Descripcion",
	//	valueExpr: "Codigo",
	//	onValueChanged: function (data) {
	//		Datos_ControlConsecutivo = data.value;
	//	},
	//	onContentReady: function (e) {
	//		$('#TxtTransaccion_Doc_Consecutivo').keydown(function (data) {
	//			if (data.keyCode == 13 || data.keyCode == 113) {
	//				$('textarea[name="controlTxtTransaccion_Observaciones"]').focus();
	//			}
	//		});
	//	}
	//});

	$("#TxtTransaccion_Doc_Observaciones").dxTextArea({
		tabIndex: opcion_permiso + 1022,
		placeholder: 'Observaciones',
		name: "controlTxtTransaccion_Observaciones",
		onValueChanged: function (data) {
			Datos_Doc_Observaciones = data.value;
		},
		onKeyDown: function (data) {
			if (data.event.keyCode == "13") {
				CambiarTab("Cartera");
			}
		},
	});


	/*PESTAÑA CARTERA*/

	SrvDatosFijos.ConsultarManejaDescuento().then(function (Datos) {
		Lista_Datos_Cartera_Maneja_Descuento = Datos;
		$("#TxtTransaccion_Cartera_Maneja_Descuento").dxSelectBox({
			tabIndex: opcion_permiso + 1023,
			dataSource: Datos,
			displayExpr: "Descripcion",
			valueExpr: "Codigo",
			value: 0,
			searchEnabled: true,
			onValueChanged: function (data) {
				Datos_Cartera_Maneja_Descuento = data.value;
			}
		});
		$("#TxtTransaccion_Cartera_Maneja_Descuento").dxSelectBox({ value: Lista_Datos_Cartera_Maneja_Descuento[SeleccionarItem(Lista_Datos_Cartera_Maneja_Descuento, 0)].Codigo });
	});

	SrvDatosFijos.ConsultarCapturaPorcentajeDescuento().then(function (Datos) {
		Lista_Datos_Cartera_Captura_Porcentaje_Descuento = Datos;
		$("#TxtTransaccion_Cartera_Captura_Porcentaje_Descuento").dxSelectBox({
			tabIndex: opcion_permiso + 1024,
			dataSource: Datos,
			displayExpr: "Descripcion",
			valueExpr: "Codigo",
			searchEnabled: true,
			onValueChanged: function (data) {
				Datos_Cartera_Captura_Porcentaje_Descuento = data.value;
			}
		});
		$("#TxtTransaccion_Cartera_Captura_Porcentaje_Descuento").dxSelectBox({ value: Lista_Datos_Cartera_Captura_Porcentaje_Descuento[SeleccionarItem(Lista_Datos_Cartera_Captura_Porcentaje_Descuento, 0)].Codigo });
	});

	$("#TxtTransaccion_Cartera_Captura_Descuento").dxCheckBox({
		tabIndex: opcion_permiso + 1025,
		text: 'Captura Descuento',
		onValueChanged: function (data) {
			Datos_Cartera_Captura_Descuento = (data.value) ? 1 : 0;
		},
		onContentReady: function (e) {
			$('#TxtTransaccion_Cartera_Captura_Descuento').keydown(function (data) {
				if (data.keyCode == 13 || data.keyCode == 113) {
					CambiarTab("Dian");
				}
			});
		}
	});


	/*PESTAÑA DIAN*/

	$("#TxtTransaccion_Dian_NroResolucion").dxTextBox({
		tabIndex: opcion_permiso + 1026,
		name: "controlDian_NroResolucion",
		onValueChanged: function (data) {
			Datos_Dian_NroResolucion = data.value;
		}
	});

	$("#TxtTransaccion_Dian_Prefijo").dxTextBox({
		tabIndex: opcion_permiso + 1027,
		name: "controlDian_Prefijo",
		onValueChanged: function (data) {
			Datos_Dian_Prefijo = data.value;
		}
	});

	$("#TxtTransaccion_Dian_FechaInicial").dxDateBox({
		tabIndex: opcion_permiso + 1028,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			Datos_Dian_FechaInicial = data.value;
		}
	});

	$("#TxtTransaccion_Dian_FechaFinal").dxDateBox({
		tabIndex: opcion_permiso + 1029,
		value: fecha_actual,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			Datos_Dian_FechaFinal = data.value;
		}
	});

	$("#TxtTransaccion_Dian_FechaAprobacion").dxDateBox({
		tabIndex: opcion_permiso + 1030,
		value: fecha_actual,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			Datos_Dian_FechaAprobacion = data.value;
		}
	});

	$("#TxtTransaccion_Dian_Desde").dxTextBox({
		tabIndex: opcion_permiso + 1031,
		name: "controlDian_Desde",
		onValueChanged: function (data) {
			Datos_Dian_Desde = data.value;
		}
	});

	$("#TxtTransaccion_Dian_Hasta").dxTextBox({
		tabIndex: opcion_permiso + 1032,
		name: "controlDian_Hasta",
		onValueChanged: function (data) {
			Datos_Dian_Hasta = data.value;
		}
	});

	$("#TxtTransaccion_Dian_ClaveTecnica").dxTextBox({
		tabIndex: opcion_permiso + 1033,
		name: "controlDian_ClaveTecnica",
		onValueChanged: function (data) {
			Datos_Dian_ClaveTecnica = data.value;
		}
	});

	$("#TxtTransaccion_Dian_AvisoRango").dxTextBox({
		tabIndex: opcion_permiso + 1034,
		name: "controlDian_AvisoRango",
		onValueChanged: function (data) {
			Datos_Dian_AvisoRango = data.value;
		}
	});

	$("#TxtTransaccion_Dian_AvisoDias").dxTextBox({
		tabIndex: opcion_permiso + 1035,
		name: "controlDian_AvisoDias",
		onValueChanged: function (data) {
			Datos_Dian_AvisoDias = data.value;
		}
	});

	SrvComboTabla.ObtenerFiltro({
		Titulo: 'Ambiente',
		Nombre: 'DianAmbiente',
		urlapi: '/api/DatosFijos/ConsultarFacturacionElectronica/',
		ValidarVacio: true,
		index: opcion_permiso + 1036,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: GrupoValidarConsultaDian
	}).then(function (Datos) {
		$scope.TxtTransaccion_Dian_Ambiente = Datos;
	});

	SrvComboTabla.ObtenerFiltro({
		Titulo: 'OrderReference',
		Nombre: 'DianOrderReference',
		urlapi: '/api/DatosFijos/DocRefDian/',
		ValidarVacio: true,
		index: opcion_permiso + 1036,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: GrupoValidarConsultaDian
	}).then(function (Datos) {
		$scope.TxtTransaccion_Dian_OrderReference = Datos;
	});

	$("#TxtTransaccion_Dian_IdSetDian").dxTextBox({
		tabIndex: opcion_permiso + 1037,
		name: "controlDian_IdSetDian",
		onValueChanged: function (data) {
			Datos_Dian_IdSetDia = data.value;
		}
	});

	$("#TxtTransaccion_Dian_FormatoResolucion").dxTextBox({
		tabIndex: opcion_permiso + 1038,
		name: "controlDian_FormatoResolucion",
		onValueChanged: function (data) {
			Datos_Dian_FormatoResolucion = data.value;
		},

	});

	$("#TxtTransaccion_Doc_Formato_Factura").dxNumberBox({
		tabIndex: opcion_permiso + 1039,
		showSpinButtons: true,
		onValueChanged: function (data) {
			Datos_Dian_Formato_Factura = data.value;
		},
		onKeyDown: function (data) {
			if (data.event.keyCode == "13") {
				CambiarTab("Parametros");
			}
		},
	});

	$("#BtnTransaccion_Dian_Consultar").dxButton({
		icon: 'search',
		text: "Consultar Datos",
		type: "normal",
		validationGroup: GrupoValidarConsultaDian,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				ConsultarDatosDian();
			}
		}
	});


	/*PESTAÑA PARÁMETROS*/

	$("#TxtTransaccion_Parametros_ManReferencia1").dxCheckBox({
		tabIndex: opcion_permiso + 1040,
		text: 'Referencia 1',
		onValueChanged: function (data) {
			Datos_Parametros_ManReferencia1 = (data.value) ? 1 : 0;

			if (data.value) {
				$("#TxtTransaccion_Parametros_TextoReferencia1").dxTextBox({ disabled: false });
				$("#TxtTransaccion_Parametros_AlfaRef1").dxCheckBox({ disabled: false });
			} else {
				$("#TxtTransaccion_Parametros_TextoReferencia1").dxTextBox({ disabled: true });
				$("#TxtTransaccion_Parametros_AlfaRef1").dxCheckBox({ disabled: true });
			}
		},
	});

	$("#TxtTransaccion_Parametros_TextoReferencia1").dxTextBox({
		tabIndex: opcion_permiso + 1041,
		name: "controlParametros_TextoReferencia1",
		onValueChanged: function (data) {
			Datos_Parametros_TextoReferencia1 = data.value;
		}
	});

	$("#TxtTransaccion_Parametros_AlfaRef1").dxCheckBox({
		tabIndex: opcion_permiso + 1042,
		text: 'Alfa.',
		onValueChanged: function (data) {
			Datos_Parametros_AlfaRef1 = (data.value) ? 1 : 0;
		},
		onContentReady: function (e) {
			$('#TxtTransaccion_Parametros_AlfaRef1').keydown(function (data) {
				if (data.keyCode == 13 || data.keyCode == 113) {
					CambiarTab("Impuestos");
				}
			});
		}
	});


	/*PESTAÑA IMPUESTOS*/

	$("#TxtTransaccion_Impto_ReteFteTercero").dxCheckBox({
		tabIndex: opcion_permiso + 1043,
		text: 'Bases ReteFte Por Tercero',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_Impto_ReteFteTercero = data.value;
		}
	});

	$("#TxtTransaccion_Impto_ReteIvaTercero").dxCheckBox({
		tabIndex: opcion_permiso + 1044,
		text: 'Bases ReteIVA Por Tercero',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_Impto_ReteIvaTercero = data.value;
		}
	});

	$("#TxtTransaccion_Impto_ReteCreeProducto").dxCheckBox({
		tabIndex: opcion_permiso + 1045,
		text: 'Bases ReteCREE Por Producto (AIU)',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_Impto_ReteCreeProducto = data.value;
		},
		onContentReady: function (e) {
			$('#TxtTransaccion_Impto_ReteCreeProducto').keydown(function (data) {
				if (data.keyCode == 13 || data.keyCode == 113) {
					CambiarTab("Defecto");
					$("#txt_filtro_TxtTransaccion_CboCptoDocAdicional").focus();
				}
			});
		}
	});

	SrvComboTabla.ObtenerFiltro({
		Titulo: "Concepto Documento Adicional",
		Nombre: 'TxtTransaccion_CboCptoDocAdicional',
		urlapi: '/api/ConceptosDocAdicionalDIAN/Consultar',
		ValidarVacio: true,
		index: 9,
		Nombre_Function: "TeclaEnterTransaccionDocAdicional();",
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: GrupoValidarTransaccionGestion
	}).then(function (Datos) {
		$scope.TxtTransaccion_CboCptoDocAdicional = Datos;
	});

	//Tecla Enter Transacciones
	$scope.TeclaEnterTransaccionDocAdicionalCtrl = function () {

		setTimeout(function () {
			$("#BtnGuardarTransaccion").focus();
		}, 500);


	}

	/*BOTONES FORMULARIO*/
	$("#BtnGuardarTransaccion").dxButton({
		tabIndex: 1043,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: GrupoValidarTransaccionGestion,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarTransaccion();
			}
		}
	});

	$("#BtnCancelarTransaccion").dxButton({
		tabIndex: 1044,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			TransaccionesIrAConsulta();
		}
	});

	function GuardarTransaccion() {

		var cod_empresa = 1;
		var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

		if (datos_usuario != undefined)
			cod_empresa = datos_usuario[0].IntEmpresaAd;


		Lista_Impuestos_Transaccion = [];
		AlmacenImpuestos.load().done(function (result) {
			result.forEach(function callback(item) {
				if (item.IntTerceroReg !== "" && item.IntTerceroReg !== null) {
					var datos = {
						"IntEmpresa": (item.IntEmpresa == "") ? cod_empresa : item.IntEmpresa,
						"IntTransaccion": (item.IntTransaccion == "") ? Datos_Codigo : item.IntTransaccion,
						"IntTerceroReg": item.IntTerceroReg,
						"IntTerceroResp05": item.IntTerceroResp05,
						"IntTerceroResp07": item.IntTerceroResp07,
						"IntTerceroResp09": item.IntTerceroResp09,
						"IntTerceroGranC": item.IntTerceroGranC,
						"IntTerceroAutoR": item.IntTerceroAutoR,
						"IntIva": item.IntIva,
						"IntRetIva": item.IntRetIva,
						"BolRetFuente": item.BolRetFuente,
						"BolRetCree": item.BolRetCree,
						"IntRetIvaSubTotal": item.IntRetIvaSubTotal,
						"IntRetIca": item.IntRetIca,
						"IntRestaRetFte": item.IntRestaRetFte,
						"IntRestaRetIva": item.IntRestaRetIva,
						"IntRestaRetIca": item.IntRestaRetIca,
						"IntPersonaReg": item.IntPersonaReg
					}
					Lista_Impuestos_Transaccion.push(datos);
				}
			});
		});


		//Nuevo
		if (Proceso == "Nuevo") {

			var ObjTransacciones = ({
				//General
				IntEmpresa: cod_empresa,
				IntIdTransaccion: Datos_Codigo,
				StrDescripcion: Datos_Descripcion,
				IntPuntoVenta: Datos_PuntoVenta,
				IntCuadre: txt_hgi_Cuadre,
				IntOperacionDoc: txt_hgi_OperacionDoc,
				IntTipoDocumentoElectronico: txt_hgi_TipoDocElectronico,
				IntEstado: Datos_Activa,
				IntManConsecutivo: Datos_ControlConsecutivo,
				IntVisible: Datos_Visible,

				//Documentos
				IntDctoRef: Datos_Doc_ManejaDocRef,
				IntManMoneda: Datos_Doc_ManejaMoneda,
				IntConceptoDocAdicional: Datos_Doc_CptoAdicional,
				IntForPagoDIAN: Datos_Doc_FormaPago,
				IntGratis: Datos_Doc_ProductoGratis,
				IntIvaIncluido: Datos_Doc_IntIvaIncluido,
				IntManImpuesto1: Datos_Doc_IntManImpuesto1,
				IntIva: txt_hgi_TributariosIva,
				IntFactura: txt_hgi_TributariosFactura,
				IntDecimalesDet: Datos_Doc_Decimales_Detalle,
				IntDecimalesCartera: Datos_Doc_Decimales_Cartera,
				IntDecimalesTotales: Datos_Doc_Decimales_Totales,
				IntPlazoDoc: Datos_Doc_Plazo,
				IntUtilidad: Datos_Doc_Margen,
				IntActualizaConsecutivo: Datos_Doc_Consecutivo,
				StrObservaciones: Datos_Doc_Observaciones,
				IntDescuento: Datos_Cartera_Maneja_Descuento,
				IntCapPorDescuento: Datos_Cartera_Captura_Porcentaje_Descuento,
				IntCapturaDescuento: Datos_Cartera_Captura_Descuento,

				//Dian
				StrNumResolucion: Datos_Dian_NroResolucion,
				StrPrefijo: Datos_Dian_Prefijo,
				DatFechaIniResol: Datos_Dian_FechaInicial,
				DatFechaResol: Datos_Dian_FechaFinal,
				DatFechaAprob: Datos_Dian_FechaAprobacion,
				IntDocI: Datos_Dian_Desde,
				IntDocF: Datos_Dian_Hasta,
				StrClaveTecnicaDIAN: Datos_Dian_ClaveTecnica,
				IntAvisoRango: Datos_Dian_AvisoRango,
				IntAvisoRangoDias: Datos_Dian_AvisoDias,
				IntEstadoFacturaE: txt_hgi_DianAmbiente,
				IntDocRefDian : txt_hgi_DianOrderReference,
				StrIdSetDian: Datos_Dian_IdSetDia,
				StrResolucion: Datos_Dian_FormatoResolucion,
				IntFormatoFactura: Datos_Dian_Formato_Factura,

				//Parametros
				IntManReferencia1: Datos_Parametros_ManReferencia1,
				StrTextoReferencia1: Datos_Parametros_TextoReferencia1,
				IntAlfaRef1: Datos_Parametros_AlfaRef1,

				//Impuestos
				IntBaseReteFteXTercero: Datos_Impto_ReteFteTercero,
				IntBaseReteIvaXTercero: Datos_Impto_ReteIvaTercero,
				IntBaseReteCreeAIU: Datos_Impto_ReteCreeProducto,
				TblRetRegimen: Lista_Impuestos_Transaccion,

				//Defecto
				StrConceptoDocAdicionalDef: txt_hgi_TxtTransaccion_CboCptoDocAdicional,
			});


			SrvTransacciones.Guardar(ObjTransacciones).then(function (data) {

				//var NuevaTransaccion = [];

				//NuevaTransaccion.push(ContruirObjeto(data));

				//CodigoTransaccionGlobal = data.IntIdTransaccion;
				//$rootScope.cargarTransacciones(NuevaTransaccion);

				$rootScope.obtenerTransacciones();
				FocoRegistro(data.IntIdTransaccion);

				$("#gridTransacciones").dxDataGrid("instance").refresh();
				$("#gridTransacciones").dxDataGrid("instance").focus();

				TransaccionesIrAConsulta();
				limpiarImpuesto();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
			}, function (response) {
				$('#txtIntIdTransaccion').focus();
			});
		}

		//Editar
		if (Proceso == "Editar") {



			var ObjTransacciones = ({
				//General
				IntEmpresa: cod_empresa,
				IntIdTransaccion: Datos_Codigo,
				StrDescripcion: Datos_Descripcion,
				IntPuntoVenta: Datos_PuntoVenta,
				IntCuadre: txt_hgi_Cuadre,
				IntOperacionDoc: txt_hgi_OperacionDoc,
				IntTipoDocumentoElectronico: txt_hgi_TipoDocElectronico,
				IntEstado: Datos_Activa,
				IntManConsecutivo: Datos_ControlConsecutivo,
				IntVisible: Datos_Visible,

				//Documentos
				IntDctoRef: Datos_Doc_ManejaDocRef,
				IntManMoneda: Datos_Doc_ManejaMoneda,
				IntConceptoDocAdicional: Datos_Doc_CptoAdicional,
				IntForPagoDIAN: Datos_Doc_FormaPago,
				IntGratis: Datos_Doc_ProductoGratis,
				IntIvaIncluido: Datos_Doc_IntIvaIncluido,
				IntManImpuesto1: Datos_Doc_IntManImpuesto1,
				IntIva: txt_hgi_TributariosIva,
				IntFactura: txt_hgi_TributariosFactura,
				IntDecimalesDet: Datos_Doc_Decimales_Detalle,
				IntDecimalesCartera: Datos_Doc_Decimales_Cartera,
				IntDecimalesTotales: Datos_Doc_Decimales_Totales,
				IntPlazoDoc: Datos_Doc_Plazo,
				IntUtilidad: Datos_Doc_Margen,
				IntActualizaConsecutivo: Datos_Doc_Consecutivo,
				StrObservaciones: Datos_Doc_Observaciones,

				//Cartera
				IntDescuento: Datos_Cartera_Maneja_Descuento,
				IntCapPorDescuento: Datos_Cartera_Captura_Porcentaje_Descuento,
				IntCapturaDescuento: Datos_Cartera_Captura_Descuento,

				//Dian
				StrNumResolucion: Datos_Dian_NroResolucion,
				StrPrefijo: Datos_Dian_Prefijo,
				DatFechaIniResol: Datos_Dian_FechaInicial,
				DatFechaResol: Datos_Dian_FechaFinal,
				DatFechaAprob: Datos_Dian_FechaAprobacion,
				IntDocI: Datos_Dian_Desde,
				IntDocF: Datos_Dian_Hasta,
				StrClaveTecnicaDIAN: Datos_Dian_ClaveTecnica,
				IntAvisoRango: Datos_Dian_AvisoRango,
				IntAvisoRangoDias: Datos_Dian_AvisoDias,
				IntEstadoFacturaE: txt_hgi_DianAmbiente,
				IntDocRefDian: txt_hgi_DianOrderReference,
				StrIdSetDian: Datos_Dian_IdSetDia,
				StrResolucion: Datos_Dian_FormatoResolucion,
				IntFormatoFactura: Datos_Dian_Formato_Factura,

				//Parametros
				IntManReferencia1: Datos_Parametros_ManReferencia1,
				StrTextoReferencia1: Datos_Parametros_TextoReferencia1,
				IntAlfaRef1: Datos_Parametros_AlfaRef1,

				//Impuestos
				IntBaseReteFteXTercero: Datos_Impto_ReteFteTercero,
				IntBaseReteIvaXTercero: Datos_Impto_ReteIvaTercero,
				IntBaseReteCreeAIU: Datos_Impto_ReteCreeProducto,
				TblRetRegimen: Lista_Impuestos_Transaccion,

				//Defecto
				StrConceptoDocAdicionalDef: txt_hgi_TxtTransaccion_CboCptoDocAdicional,
			});




			SrvTransacciones.Editar(ObjTransacciones).then(function (data) {

				var TransaccionActualizada = ContruirObjeto(data);

				//Si solo cambio datos de la transacción, entonces solo hacemos update
				//AlmacenTransacciones.push([{
				//	type: "update",
				//	key: data.IntIdTransaccion,
				//	data: TransaccionActualizada
				//}]);

				//CodigoTransaccionGlobal = data.IntIdTransaccion;
				//limpiarTransaccion();
				$rootScope.obtenerTransacciones();
				FocoRegistro(data.IntIdTransaccion);

				$("#gridTransacciones").dxDataGrid("instance").refresh();
				$("#gridTransacciones").dxDataGrid("instance").focus();

				TransaccionesIrAConsulta();

				limpiarImpuesto();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
			}, function (response) {
				$('#txtIntIdTransaccion').focus();
			});

		}

	}

	function limpiarImpuesto() {
		NuevoImpuesto = {
			"IntEmpresa": "",
			"IntTransaccion": "",
			"IntTerceroReg": "",
			"IntTerceroResp05": "",
			"IntTerceroResp07": "",
			"IntTerceroResp09": "",
			"IntTerceroGranC": "",
			"IntTerceroAutoR": "",
			"IntIva": 0,
			"IntRetIva": 0,
			"BolRetFuente": 0,
			"BolRetCree": 0,
			"IntRetIvaSubTotal": 0,
			"IntRetIca": 0,
			"IntRestaRetFte": 0,
			"IntRestaRetIva": 0,
			"IntRestaRetIca": 0,
			"IntPersonaReg": 0,
			"IdSeguridad": "1"
		}
	}

	$rootScope.nuevaTransaccion = function () {
		limpiarTransaccion();

		AlmacenImpuestos.clear();
		//NuevoImpuesto.IntEmpresa = 1;
		//NuevoImpuesto.IntTransaccion = "001";
		AlmacenImpuestos.push([{ type: "insert", data: NuevoImpuesto }]);

		CambiarTab("General");

		Proceso = "Nuevo";
		$('input[accesskey="IntIdTransaccion"]').attr('id', 'txtIntIdTransaccion');
		setTimeout(function () {
			$('#txtIntIdTransaccion').focus();
		}, 500);

	}

	$rootScope.editarTransaccion = function (data) {
		CodigoTransaccionGlobal = data.IntIdTransaccion;

		Proceso = "Editar";

		$("#TxtTransaccion_Codigo").dxTextBox({ disabled: true, value: data.IntIdTransaccion });
		$("#TxtTransaccion_Descripcion").dxTextBox({ value: data.StrDescripcion });

		//GENERAL
		$("#TxtTransaccion_PuntoVenta").dxCheckBox({ value: data.IntPuntoVenta });
		//$("#TxtTransaccion_Cuadre").dxRadioGroup({ value: datos_operaciones[SeleccionarItem(datos_operaciones, data.IntCuadre)].Codigo });
		//$("#TxtTransaccion_OperacionDoc").dxRadioGroup({ value: datos_operaciones[SeleccionarItem(datos_operaciones, data.IntOperacionDoc)].Codigo });
		Set_Cuadre(data.IntCuadre);
		Set_OperacionDoc(data.IntOperacionDoc);
		Set_TipoDocElectronico(data.IntTipoDocumentoElectronico);
		$("#TxtTransaccion_Activa").dxCheckBox({ value: data.IntEstado });
		$("#TxtTransaccion_ControlConsecutivo").dxCheckBox({ value: data.IntManConsecutivo });
		$("#TxtTransaccion_Visible").dxCheckBox({ value: data.IntVisible });

		//DOCUMENTOS
		$("#TxtTransaccion_Doc_ManejaDocRef").dxCheckBox({ value: data.IntDctoRef });
		$("#TxtTransaccion_Doc_ManejaMoneda").dxCheckBox({ value: data.IntManMoneda });

		$("#TxtTransaccion_Doc_Cpto_Doc_Adicional").dxCheckBox({ value: data.IntConceptoDocAdicional });
		$("#TxtTransaccion_Doc_Forma_Pago").dxCheckBox({ value: data.IntForPagoDIAN });
		$("#TxtTransaccion_Doc_Producto_Gratis").dxCheckBox({ value: data.IntGratis });

		$("#TxtTransaccion_Doc_IntIvaIncluido").dxCheckBox({ value: data.IntIvaIncluido });
		$("#TxtTransaccion_Doc_IntManImpuesto1").dxCheckBox({ value: data.IntManImpuesto1 });

		Set_TributariosIva(data.IntIva);
		Set_TributariosFactura(data.IntFactura);
		$("#TxtTransaccion_Doc_Decimales_Detalle").dxNumberBox({ value: data.IntDecimalesDet });
		$("#TxtTransaccion_Doc_Decimales_Cartera").dxNumberBox({ value: data.IntDecimalesCartera });
		$("#TxtTransaccion_Doc_Decimales_Totales").dxNumberBox({ value: data.IntDecimalesTotales });
		$("#TxtTransaccion_Doc_Plazo").dxRadioGroup({ value: datos_plazo[SeleccionarItem(datos_plazo, data.IntPlazoDoc)].Codigo });
		$("#TxtTransaccion_Doc_Margen").dxRadioGroup({ value: datos_operaciones[SeleccionarItem(datos_operaciones, data.IntUtilidad)].Codigo });
		$("#TxtTransaccion_Doc_Consecutivo").dxRadioGroup({ value: datos_consecutivo[SeleccionarItem(datos_consecutivo, data.IntActualizaConsecutivo)].Codigo });
		$("#TxtTransaccion_Doc_Observaciones").dxTextArea({ value: data.StrObservaciones });
		//Cartera		
		$("#TxtTransaccion_Cartera_Maneja_Descuento").dxSelectBox({ value: Lista_Datos_Cartera_Maneja_Descuento[SeleccionarItem(Lista_Datos_Cartera_Maneja_Descuento, data.IntDescuento)].Codigo });
		$("#TxtTransaccion_Cartera_Captura_Porcentaje_Descuento").dxSelectBox({ value: Lista_Datos_Cartera_Captura_Porcentaje_Descuento[SeleccionarItem(Lista_Datos_Cartera_Captura_Porcentaje_Descuento, data.IntCapPorDescuento)].Codigo });
		$("#TxtTransaccion_Cartera_Captura_Descuento").dxCheckBox({ value: data.IntCapturaDescuento });

		//DIAN
		$("#TxtTransaccion_Dian_NroResolucion").dxTextBox({ value: data.StrNumResolucion });
		$("#TxtTransaccion_Dian_Prefijo").dxTextBox({ value: data.StrPrefijo });
		$("#TxtTransaccion_Dian_FechaInicial").dxDateBox({ value: data.DatFechaIniResol });
		$("#TxtTransaccion_Dian_FechaFinal").dxDateBox({ value: data.DatFechaResol });
		$("#TxtTransaccion_Dian_FechaAprobacion").dxDateBox({ value: data.DatFechaAprob });
		$("#TxtTransaccion_Dian_Desde").dxTextBox({ value: data.IntDocI });
		$("#TxtTransaccion_Dian_Hasta").dxTextBox({ value: data.IntDocF });
		$("#TxtTransaccion_Dian_ClaveTecnica").dxTextBox({ value: data.StrClaveTecnicaDIAN });
		$("#TxtTransaccion_Dian_AvisoRango").dxTextBox({ value: data.IntAvisoRango });
		$("#TxtTransaccion_Dian_AvisoDias").dxTextBox({ value: data.IntAvisoRangoDias });
		Set_DianAmbiente(data.IntEstadoFacturaE);
		Set_DianOrderReference(data.IntDocRefDian);
		$("#TxtTransaccion_Dian_IdSetDian").dxTextBox({ value: data.StrIdSetDian });
		$("#TxtTransaccion_Dian_FormatoResolucion").dxTextBox({ value: data.StrResolucion });
		$("#TxtTransaccion_Doc_Formato_Factura").dxNumberBox({ value: data.IntFormatoFactura });

		//PARAMETROS
		$("#TxtTransaccion_Parametros_ManReferencia1").dxCheckBox({ value: data.IntManReferencia1 });
		$("#TxtTransaccion_Parametros_TextoReferencia1").dxTextBox({ value: data.StrTextoReferencia1, disabled: (data.IntManReferencia1 == 1) ? false : true });
		$("#TxtTransaccion_Parametros_AlfaRef1").dxCheckBox({ value: data.IntAlfaRef1, disabled: (data.IntManReferencia1 == 1) ? false : true });

		//IMPUESTOS
		$("#TxtTransaccion_Impto_ReteFteTercero").dxCheckBox({ value: data.IntBaseReteFteXTercero });
		$("#TxtTransaccion_Impto_ReteIvaTercero").dxCheckBox({ value: data.IntBaseReteIvaXTercero });
		$("#TxtTransaccion_Impto_ReteCreeProducto").dxCheckBox({ value: data.IntBaseReteCreeAIU });

		//Defecto
		Set_TxtTransaccion_CboCptoDocAdicional(data.StrConceptoDocAdicionalDef);


		//Deshabilitamos el control de cogido
		AlmacenImpuestos.clear();
		if (data.TblRetRegimen != "") {
			CargarGridImpuestos(data.TblRetRegimen);

			var Exite_item_blanco = false;
			//Evalua si ya esta el Item en blanco para no agregarlo mas de una vez
			AlmacenImpuestos.load().done(function (result) {
				result.forEach(function callback(item) {
					if (item.IntTerceroReg === "" || item.IntTerceroReg === null) {
						Exite_item_blanco = true;
					}
				});
				if (!Exite_item_blanco) {
					NuevoImpuesto.IntEmpresa = data.IntEmpresa;
					NuevoImpuesto.IntTransaccion = data.IntIdTransaccion;
					NuevoImpuesto.IdSeguridad = "1";//(new Date(Date.now() - tzoffset)).toISOString().slice(0, -1);
					AlmacenImpuestos.push([{ type: "insert", data: NuevoImpuesto }]);
				}
			});

		} else {

			var Exite_item_blanco = false;
			//Evalua si ya esta el Item en blanco para no agregarlo mas de una vez
			AlmacenImpuestos.load().done(function (result) {
				result.forEach(function callback(item) {
					if (item.IntTerceroReg === "" || item.IntTerceroReg === null) {
						Exite_item_blanco = true;
					}
				});
				if (!Exite_item_blanco) {
					NuevoImpuesto.IntEmpresa = data.IntEmpresa;
					NuevoImpuesto.IntTransaccion = data.IntIdTransaccion;
					NuevoImpuesto.IdSeguridad = "1",//(new Date(Date.now() - tzoffset)).toISOString().slice(0, -1);
					AlmacenImpuestos.push([{ type: "insert", data: NuevoImpuesto }]);
				}
			});
			var Datos = [];
			Datos.push(NuevoImpuesto);
			CargarGridImpuestos(Datos);
		}



		CambiarTab("General");

		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="controlTxtTransaccion_Descripcion"]').focus();
		}, 100);
	}

	limpiarTransaccion = function () {

		CargarGridImpuestos("");

		$("#TxtTransaccion_Codigo").dxTextBox({ disabled: false, value: "" });
		$("#TxtTransaccion_Descripcion").dxTextBox({ value: "" });

		//GENERAL
		$("#TxtTransaccion_PuntoVenta").dxCheckBox({ value: 0 });
		$("#TxtTransaccion_Cuadre").dxRadioGroup({ value: datos_operaciones[0].Codigo });
		$("#TxtTransaccion_OperacionDoc").dxRadioGroup({ value: datos_operaciones[0].Codigo });
		Set_Cuadre(1);
		Set_OperacionDoc(1);
		Set_TipoDocElectronico(0);
		$("#TxtTransaccion_Activa").dxCheckBox({ value: false });
		$("#TxtTransaccion_ControlConsecutivo").dxCheckBox({ value: false });
		$("#TxtTransaccion_Visible").dxCheckBox({ value: true });

		//DOCUMENTOS
		$("#TxtTransaccion_Doc_ManejaDocRef").dxCheckBox({ value: false });
		$("#TxtTransaccion_Doc_ManejaMoneda").dxCheckBox({ value: false });

		$("#TxtTransaccion_Doc_IntIvaIncluido").dxCheckBox({ value: 0 });
		$("#TxtTransaccion_Doc_IntManImpuesto1").dxCheckBox({ value: 0 });

		Set_TributariosIva(1);
		Set_TributariosFactura(0);
		$("#TxtTransaccion_Doc_Decimales_Detalle").dxNumberBox({ value: 0 });
		$("#TxtTransaccion_Doc_Decimales_Cartera").dxNumberBox({ value: 0 });
		$("#TxtTransaccion_Doc_Decimales_Totales").dxNumberBox({ value: 0 });
		$("#TxtTransaccion_Doc_Plazo").dxRadioGroup({ value: datos_plazo[0].Codigo });
		$("#TxtTransaccion_Doc_Margen").dxRadioGroup({ value: datos_operaciones[2].Codigo });
		$("#TxtTransaccion_Doc_Consecutivo").dxRadioGroup({ value: datos_consecutivo[0].Codigo });
		$("#TxtTransaccion_Doc_Observaciones").dxTextArea({ value: "" });

		//DIAN
		$("#TxtTransaccion_Dian_NroResolucion").dxTextBox({ value: "" });
		$("#TxtTransaccion_Dian_Prefijo").dxTextBox({ value: "" });
		$("#TxtTransaccion_Dian_FechaInicial").dxDateBox({ value: "" });
		$("#TxtTransaccion_Dian_FechaFinal").dxDateBox({ value: "" });
		$("#TxtTransaccion_Dian_FechaAprobacion").dxDateBox({ value: "" });
		$("#TxtTransaccion_Dian_Desde").dxTextBox({ value: "" });
		$("#TxtTransaccion_Dian_Hasta").dxTextBox({ value: "" });
		$("#TxtTransaccion_Dian_ClaveTecnica").dxTextBox({ value: "" });
		$("#TxtTransaccion_Dian_AvisoRango").dxTextBox({ value: "" });
		$("#TxtTransaccion_Dian_AvisoDias").dxTextBox({ value: "" });
		Set_DianAmbiente(0);
		Set_DianOrderReference(0);
		$("#TxtTransaccion_Dian_IdSetDian").dxTextBox({ value: "" });
		$("#TxtTransaccion_Dian_FormatoResolucion").dxTextBox({ value: "" });
		$("#TxtTransaccion_Doc_Formato_Factura").dxNumberBox({ value: 0 });

		//PARAMETROS
		$("#TxtTransaccion_Parametros_ManReferencia1").dxCheckBox({ value: 0 });
		$("#TxtTransaccion_Parametros_TextoReferencia1").dxTextBox({ value: "", disabled: true });
		$("#TxtTransaccion_Parametros_AlfaRef1").dxCheckBox({ value: 0, disabled: true });

		//IMPUESTOS
		$("#TxtTransaccion_Impto_ReteFteTercero").dxCheckBox({ value: false });
		$("#TxtTransaccion_Impto_ReteIvaTercero").dxCheckBox({ value: false });
		$("#TxtTransaccion_Impto_ReteCreeProducto").dxCheckBox({ value: false });
		//Defecto
		Set_TxtTransaccion_CboCptoDocAdicional(0);
		txt_hgi_TxtTransaccion_CboCptoDocAdicional = "0";

		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="TxtTransaccion_Codigo"]').focus();
		}, 100);

		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
	}

	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoTransaccionGlobal != undefined && CodigoTransaccionGlobal != "") {
				AlmacenTransacciones.byKey(CodigoTransaccionGlobal)
					.done(function (data) {
						TransaccionesIrAGestion();
						$rootScope.editarTransaccion(data);
					})
					.fail(function (error) {
						console.log(error);
					});
			}
		}
	});

	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridTransacciones").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	function ConsultarDatosDian() {

		var cod_empresa = 1;
		var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

		if (datos_usuario != undefined)
			cod_empresa = datos_usuario[0].IntEmpresaAd;

		var ObjTransacciones = ({
			//General
			IntEmpresa: cod_empresa,
			IntIdTransaccion: Datos_Codigo,
			IntTipoDocumentoElectronico: txt_hgi_TipoDocElectronico,

			//Dian
			StrNumResolucion: Datos_Dian_NroResolucion,
			StrPrefijo: Datos_Dian_Prefijo,
			DatFechaIniResol: Datos_Dian_FechaInicial,
			DatFechaResol: Datos_Dian_FechaFinal,
			DatFechaAprob: Datos_Dian_FechaAprobacion,
			IntDocI: Datos_Dian_Desde,
			IntDocF: Datos_Dian_Hasta,
			StrClaveTecnicaDIAN: Datos_Dian_ClaveTecnica,
			IntAvisoRango: Datos_Dian_AvisoRango,
			IntAvisoRangoDias: Datos_Dian_AvisoDias,
			IntEstadoFacturaE: txt_hgi_DianAmbiente,
			IntDocRefDian: txt_hgi_DianOrderReference,
			StrIdSetDian: Datos_Dian_IdSetDia,
			StrResolucion: Datos_Dian_FormatoResolucion,
			IntFormatoFactura: Datos_Dian_Formato_Factura,
			//Defecto
			StrConceptoDocAdicionalDef: txt_hgi_TxtTransaccion_CboCptoDocAdicional,
		});

		SrvFEResolucion.Consultar(ObjTransacciones).then(function (data) {

			if (data != null) {
				$("#TxtTransaccion_Dian_Prefijo").dxTextBox({ value: data.Prefijo });
				$("#TxtTransaccion_Dian_FechaInicial").dxDateBox({ value: data.FechaVigenciaInicial });
				$("#TxtTransaccion_Dian_FechaFinal").dxDateBox({ value: data.FechaVigenciaFinal });
				$("#TxtTransaccion_Dian_FechaAprobacion").dxDateBox({ value: data.FechaResolucion });
				$("#TxtTransaccion_Dian_Desde").dxTextBox({ value: data.RangoInicial });
				$("#TxtTransaccion_Dian_Hasta").dxTextBox({ value: data.RangoFinal });
				$("#TxtTransaccion_Dian_ClaveTecnica").dxTextBox({ value: data.ClaveTecnica });
			}

		}, function (response) {
			//$('#txtIntIdTransaccion').focus();
		});

	}

	function CargarGridImpuestos(data) {

		if (data == undefined || data == "") {
			transaccion_impuestos = impuestos_en_blanco;
		} else {
			transaccion_impuestos = data;
		}

		AlmacenImpuestos = new DevExpress.data.ArrayStore({
			key: "IdSeguridad",
			data: transaccion_impuestos
		});

		var consecutivo_impuestos = 0;

		var Lista_de_Regimen = [];
		SrvRegimenTrib.Obtener().then(function (data) {
			Lista_de_Regimen = data;
			$("#gridTransaccionesImpuestos").dxDataGrid({
				dataSource: {
					store: AlmacenImpuestos,
					reshapeOnPush: true
				},
				rowAlternationEnabled: true,
				showRowLines: true,
				showColumnLines: true,
				showBorders: true,
				scrolling: {
					mode: "virtual"
				},
				onContentReady: function (e) {
					$("input[type=text]").focus(function () {
						this.select();
					});
					//Texto seleccionado al tener Foco
					$("input[type=number]").focus(function () {
						this.select();
					});
					$('#gridTransaccionesImpuestos tr td').keydown(function (data) {
						if (data.keyCode == 13 || data.keyCode == 113) {
							var dato = data.target;
							var control = dato.querySelector('.dx-texteditor-input');
							if (control != null) {
								//setTimeout(function () {
								$('#' + control.id).focus();
								//}, 500);
							} else {
								control = dato.querySelector('input');
								if (control != null) {
									//setTimeout(function () {
									$("input[name=" + control.name + "]").parent().focus()
									//}, 500);
								}
							}
						}
					});
				},
				allowColumnResizing: true,
				columns: [
				//Botón Eliminar
				{
					caption: "",
					width: "3%",
					cellTemplate: function (container, options) {
						$("<div>")
						.append(
								$('<a style="display: inline-block; visibility:visibility; margin-top:10px;" title="Eliminar Producto" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
									onClick: function () {
										LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.Eliminar_Impuesto_Transaccion, options.data.IdSeguridad);
									}
								}).removeClass("dx-button dx-button-normal dx-widget")
						)
							.append($(""))
							.appendTo(container);
					}
				},
				//Regimen
				{
					caption: "Regimen",
					dataField: "IntTerceroReg",
					width: "24%",
					allowFiltering: false,
					allowSorting: false,
					cellTemplate: function (container, options) {
						Impuestos_Indice++;
						consecutivo_impuestos = (options.row.rowIndex + 1);
						var Regimen = "";
						if (options.data.IntTerceroReg === "" || options.data.IntTerceroReg === null) {
							Regimen = "";
						} else {
							try {
								Regimen = Lista_de_Regimen[SeleccionarItem(Lista_de_Regimen, options.data.IntTerceroReg)].Codigo;
							} catch (e) {
							}
						}

						$('<div id="txtDocumento_Impuestos_regimen_' + consecutivo_impuestos + '"></div>').dxSelectBox({
							dataSource: Lista_de_Regimen,
							value: Regimen,
							name: "txtDocumento_Impuestos_regimen_" + consecutivo_impuestos,
							displayExpr: "Descripcion",
							valueExpr: "Codigo",
							inputAttr: {
								accessKey: "txtDocumento_Impuestos_regimen_" + consecutivo_impuestos,
								id: "txtDocumento_Impuestos_regimen_cursor_" + consecutivo_impuestos,
							},
							tabIndex: Impuestos_Indice,
							onValueChanged: function (data) {
								//console.log(data);								
								options.data.IntTerceroReg = data.value;
								Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
								var Id = options.data.IdSeguridad.toString().length;
								if (Id < 5) {

									var Cantidad_Registros = 0;
									AlmacenImpuestos.load().done(function (result) {

										if (consecutivo_impuestos == result.length) {
											var OtroImpuesto = {
												"IntEmpresa": "",
												"IntTransaccion": "",
												"IntTerceroReg": "",
												"IntTerceroResp05": "",
												"IntTerceroResp07": "",
												"IntTerceroResp09": "",
												"IntTerceroGranC": "",
												"IntTerceroAutoR": "",
												"IntIva": 0,
												"IntRetIva": 0,
												"BolRetFuente": 0,
												"BolRetCree": 0,
												"IntRetIvaSubTotal": 0,
												"IntRetIca": 0,
												"IntRestaRetFte": 0,
												"IntRestaRetIva": 0,
												"IntRestaRetIca": 0,
												"IntPersonaReg": 0,
												"IdSeguridad": Math.floor(Math.random() * 1000)
											}
											AlmacenImpuestos.push([{ type: "insert", data: OtroImpuesto }]);
										}
									});
								}
							},
						}).appendTo(container);

					}
				},
				//Resp07
				{
					caption: "Resp07",
					dataField: "IntTerceroResp07",
					width: "6%",
					allowFiltering: false,
					allowSorting: false,
					cellTemplate: function (container, options) {
						Impuestos_Indice++;

						$('<div id="txtDocumento_Impuestos_Resp07_' + consecutivo_impuestos + '"></div>').dxCheckBox({
							value: options.data.IntTerceroResp07,
							name: "txtDocumento_Impuestos_Resp07_" + consecutivo_impuestos,
							inputAttr: {
								accessKey: "txtDocumento_Impuestos_Resp07_" + consecutivo_impuestos,
								id: "txtDocumento_Impuestos_Resp07_cursor_" + consecutivo_impuestos,
							},
							tabIndex: Impuestos_Indice,
							onValueChanged: function (data) {
								options.data.IntTerceroResp07 = data.value;
								Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
							},
						}).appendTo(container);
					}
				},
				//Resp09
				{
					caption: "Resp09",
					dataField: "IntTerceroResp09",
					width: "6%",
					allowFiltering: false,
					allowSorting: false,
					cellTemplate: function (container, options) {
						Impuestos_Indice++;

						$('<div id="txtDocumento_Impuestos_Resp09_' + consecutivo_impuestos + '"></div>').dxCheckBox({
							value: options.data.IntTerceroResp09,
							name: "txtDocumento_Impuestos_Resp09_" + consecutivo_impuestos,
							inputAttr: {
								accessKey: "txtDocumento_Impuestos_Resp09_" + consecutivo_impuestos,
								id: "txtDocumento_Impuestos_Resp09_cursor_" + consecutivo_impuestos,
							},
							tabIndex: Impuestos_Indice,
							onValueChanged: function (data) {
								options.data.IntTerceroResp09 = data.value;
								Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
							},
						}).appendTo(container);
					}
				},
				//GC
				{
					caption: "GC",
					dataField: "IntTerceroGranC",
					width: "6%",
					allowFiltering: false,
					allowSorting: false,
					cellTemplate: function (container, options) {
						Impuestos_Indice++;

						$('<div id="txtDocumento_Impuestos_TerceroGranC_' + consecutivo_impuestos + '"></div>').dxCheckBox({
							value: options.data.IntTerceroGranC,
							name: "txtDocumento_Impuestos_TerceroGranC_" + consecutivo_impuestos,
							inputAttr: {
								accessKey: "txtDocumento_Impuestos_TerceroGranC_" + consecutivo_impuestos,
								id: "txtDocumento_Impuestos_TerceroGranC_cursor_" + consecutivo_impuestos,
							},
							tabIndex: Impuestos_Indice,
							onValueChanged: function (data) {
								options.data.IntTerceroGranC = data.value;
								Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
							},
						}).appendTo(container);
					}
				},
				//AR
				{
					caption: "AR",
					dataField: "IntTerceroAutoR",
					width: "6%",
					allowFiltering: false,
					allowSorting: false,
					cellTemplate: function (container, options) {
						Impuestos_Indice++;

						$('<div id="txtDocumento_Impuestos_TerceroAutoR_' + consecutivo_impuestos + '"></div>').dxCheckBox({
							value: options.data.IntTerceroAutoR,
							name: "txtDocumento_Impuestos_TerceroAutoR_" + consecutivo_impuestos,
							inputAttr: {
								accessKey: "txtDocumento_Impuestos_TerceroAutoR_" + consecutivo_impuestos,
								id: "txtDocumento_Impuestos_TerceroAutoR_cursor_" + consecutivo_impuestos,
							},
							tabIndex: Impuestos_Indice,
							onValueChanged: function (data) {
								options.data.IntTerceroAutoR = data.value;
								Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
							},
						}).appendTo(container);
					}
				},
				//IVA
				{
					caption: "IVA",
					dataField: "IntIva",
					width: "6%",
					allowFiltering: false,
					allowSorting: false,
					cellTemplate: function (container, options) {
						Impuestos_Indice++;

						$('<div id="txtDocumento_Impuestos_Iva_' + consecutivo_impuestos + '"></div>').dxCheckBox({
							value: options.data.IntIva,
							name: "txtDocumento_Impuestos_Iva_" + consecutivo_impuestos,
							inputAttr: {
								accessKey: "txtDocumento_Impuestos_Iva_" + consecutivo_impuestos,
								id: "txtDocumento_Impuestos_Iva_cursor_" + consecutivo_impuestos,
							},
							tabIndex: Impuestos_Indice,
							onValueChanged: function (data) {
								options.data.IntIva = data.value;
								Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
							},
						}).appendTo(container);
					}
				},
				//Ret Iva
				{
					caption: "Ret Iva",
					dataField: "IntRetIva",
					width: "7%",
					allowFiltering: false,
					allowSorting: false,
					cellTemplate: function (container, options) {
						Impuestos_Indice++;
						$('<div id="txtDocumento_Impuestos_RetIva_' + consecutivo_impuestos + '"></div>').dxNumberBox({
							value: options.data.IntRetIva,
							format: {
								type: "percent",
								precision: ptro_gen_porcentaje_decimales,
							},
							name: "txtDocumento_Impuestos_RetIva_" + consecutivo_impuestos,
							inputAttr: {
								accessKey: "txtDocumento_Impuestos_RetIva_" + consecutivo_impuestos,
								id: "txtDocumento_Impuestos_RetIva_cursor_" + consecutivo_impuestos,
							},
							tabIndex: Impuestos_Indice,
							onValueChanged: function (data) {
								options.data.IntRetIva = data.value;
								Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
							},
						}).appendTo(container);
					}
				},
				//Ret Fte
				{
					caption: "Ret Fte",
					dataField: "BolRetFuente",
					width: "6%",
					allowFiltering: false,
					allowSorting: false,
					cellTemplate: function (container, options) {
						Impuestos_Indice++;

						$('<div id="txtDocumento_Impuestos_RetFuente_' + consecutivo_impuestos + '"></div>').dxCheckBox({
							value: options.data.BolRetFuente,
							name: "txtDocumento_Impuestos_RetFuente_" + consecutivo_impuestos,
							inputAttr: {
								accessKey: "txtDocumento_Impuestos_RetFuente_" + consecutivo_impuestos,
								id: "txtDocumento_Impuestos_RetFuente_cursor_" + consecutivo_impuestos,
							},
							tabIndex: Impuestos_Indice,
							onValueChanged: function (data) {
								options.data.BolRetFuente = data.value;
								Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
							},
						}).appendTo(container);
					}
				},
				//Ret Ica
				//{
				//	caption: "Ret Ica",
				//	dataField: "IntRetIca",
				//	width: "6%",
				//	allowFiltering: false,
				//	allowSorting: false,
				//	cellTemplate: function (container, options) {
				//		Impuestos_Indice++;

				//		$('<div id="txtDocumento_Impuestos_RetIca_' + consecutivo_impuestos + '"></div>').dxCheckBox({
				//			value: options.data.IntRetIca,
				//			name: "txtDocumento_Impuestos_RetIca_" + consecutivo_impuestos,
				//			inputAttr: {
				//				accessKey: "txtDocumento_Impuestos_RetIca_" + consecutivo_impuestos,
				//				id: "txtDocumento_Impuestos_RetIca_cursor_" + consecutivo_impuestos,
				//			},
				//			tabIndex: Impuestos_Indice,
				//			onValueChanged: function (data) {
				//				options.data.IntRetIca = data.value;
				//				Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
				//			},
				//		}).appendTo(container);
				//	}
				//},
				//R IVA S
				{
					caption: "R IVA S",
					dataField: "IntRetIvaSubTotal",
					width: "7%",
					allowFiltering: false,
					allowSorting: false,
					cellTemplate: function (container, options) {
						Impuestos_Indice++;
						$('<div id="txtDocumento_Impuestos_RetIvaSubTotal_' + consecutivo_impuestos + '"></div>').dxNumberBox({
							value: options.data.IntRetIvaSubTotal,
							format: {
								type: "percent",
								precision: ptro_gen_porcentaje_decimales,
							},
							name: "txtDocumento_Impuestos_RetIvaSubTotal_" + consecutivo_impuestos,
							inputAttr: {
								accessKey: "txtDocumento_Impuestos_RetIvaSubTotal_" + consecutivo_impuestos,
								id: "txtDocumento_Impuestos_RetIvaSubTotal_cursor_" + consecutivo_impuestos,
							},
							tabIndex: Impuestos_Indice,
							onValueChanged: function (data) {
								options.data.IntRetIvaSubTotal = data.value;
								Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
							},
						}).appendTo(container);
					}
				},
				//RR Fte
				{
					caption: "RR Fte",
					dataField: "IntRestaRetFte",
					width: "6%",
					allowFiltering: false,
					allowSorting: false,
					cellTemplate: function (container, options) {
						Impuestos_Indice++;

						$('<div id="txtDocumento_Impuestos_RestaRetFte_' + consecutivo_impuestos + '"></div>').dxCheckBox({
							value: options.data.IntRestaRetFte,
							name: "txtDocumento_Impuestos_RestaRetFte_" + consecutivo_impuestos,
							inputAttr: {
								accessKey: "txtDocumento_Impuestos_RestaRetFte_" + consecutivo_impuestos,
								id: "txtDocumento_Impuestos_RestaRetFte_cursor_" + consecutivo_impuestos,
							},
							tabIndex: Impuestos_Indice,
							onValueChanged: function (data) {
								options.data.IntRestaRetFte = data.value;
								Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
							},
						}).appendTo(container);
					}
				},
				//RR IVA
				{
					caption: "RR IVA",
					dataField: "IntRestaRetIva",
					width: "6%",
					allowFiltering: false,
					allowSorting: false,
					cellTemplate: function (container, options) {
						Impuestos_Indice++;

						$('<div id="txtDocumento_Impuestos_IntRestaRetIva_' + consecutivo_impuestos + '"></div>').dxCheckBox({
							value: options.data.IntRestaRetIva,
							name: "txtDocumento_Impuestos_IntRestaRetIva_" + consecutivo_impuestos,
							inputAttr: {
								accessKey: "txtDocumento_Impuestos_IntRestaRetIva_" + consecutivo_impuestos,
								id: "txtDocumento_Impuestos_IntRestaRetIva_cursor_" + consecutivo_impuestos,
							},
							tabIndex: Impuestos_Indice,
							onValueChanged: function (data) {
								options.data.IntRestaRetIva = data.value;
								Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
							},
						}).appendTo(container);
					}
				},
				//RR Ica
				//{
				//	caption: "RR Ica",
				//	dataField: "IntRestaRetIca",
				//	width: "6%",
				//	allowFiltering: false,
				//	allowSorting: false,
				//	cellTemplate: function (container, options) {
				//		Impuestos_Indice++;

				//		$('<div id="txtDocumento_Impuestos_IntRestaRetIca_' + consecutivo_impuestos + '"></div>').dxCheckBox({
				//			value: options.data.IntRestaRetIca,
				//			name: "txtDocumento_Impuestos_IntRestaRetIca_" + consecutivo_impuestos,
				//			inputAttr: {
				//				accessKey: "txtDocumento_Impuestos_IntRestaRetIca_" + consecutivo_impuestos,
				//				id: "txtDocumento_Impuestos_IntRestaRetIca_cursor_" + consecutivo_impuestos,
				//			},
				//			tabIndex: Impuestos_Indice,
				//			onValueChanged: function (data) {
				//				options.data.IntRestaRetIca = data.value;
				//				Cambio_Impuesto_Por_Actualizar((options.row.rowIndex + 1), options.data);
				//			},
				//		}).appendTo(container);
				//	}
				//},
				//Botón Guardar
				//{
				//	width: "8%",
				//	cellTemplate: function (container, options) {
				//		//Documento_Indice++;
				//		$("<div id='txtImpuesto_Item_Boton_" + consecutivo_impuestos + "' style='display:none;'></div>").dxButton({
				//			icon: "check",
				//			type: "success",
				//			name: "txtImpuesto_Item_Boton" + consecutivo_impuestos,
				//			id: "txtImpuesto_Item_Boton" + consecutivo_impuestos,
				//			inputAttr: {
				//				id: "txtImpuesto_Item_Boton" + consecutivo_impuestos,
				//				style: "width: 100%; text-align:center;",
				//			},
				//			accessKey: "No",
				//			onClick: function (e) {
				//				//var result = e.validationGroup.validate();
				//				//if (result.isValid) {
				//				//	if (options.data.IdSeguridad == "" || options.data.IdSeguridad == undefined) {
				//				//		//Añadir item a array de impuestos.
				//				//		$("#txtImpuesto_Item_Boton_" + (options.row.rowIndex + 1)).hide();
				//				//	} else {
				//				//		//Actualizar item en array de impuestos.
				//				//	}
				//				//}
				//			},
				//			//onContentReady: function (e) {

				//			//	setTimeout(function () {
				//			//		$("#txtImpuesto_Item_Boton_" + (options.row.rowIndex + 1)).hide();
				//			//	}
				//			//	, 200);

				//			//}
				//		}).appendTo(container);
				//	},
				//}
				]
			});

		});
	}

	$rootScope.Eliminar_Impuesto_Transaccion = function (IdSeguridad) {

		AlmacenImpuestos.push([{
			type: "remove",
			key: IdSeguridad
		}]);
	}


});


function ContruirObjeto(data) {

	var TransaccionActualizada = {

		//General
		IntEmpresa: data.IntEmpresa,
		IntIdTransaccion: data.IntIdTransaccion,
		StrDescripcion: data.StrDescripcion,
		IntPuntoVenta: data.IntPuntoVenta,
		IntCausacion: 1,
		IntCuadre: data.IntCuadre,
		IntOperacionDoc: data.IntOperacionDoc,
		IntTipoDocumentoElectronico: data.IntTipoDocumentoElectronico,
		IntEstado: data.IntEstado,
		IntManConsecutivo: data.IntManConsecutivo,
		IntVisible: data.IntVisible,
		IntPrecioUnitario: 1,
		IntImprimeCant0: 1,

		//Documentos
		IntDctoRef: data.IntDctoRef,
		IntManMoneda: data.IntManMoneda,
		IntConceptoDocAdicional: data.IntConceptoDocAdicional,
		IntForPagoDIAN: data.IntForPagoDIAN,
		IntGratis: data.IntGratis,
		IntIvaIncluido: data.IntIvaIncluido,
		IntManImpuesto1: data.IntManImpuesto1,
		IntIva: data.IntIva,
		IntFactura: data.IntFactura,
		IntDecimalesDet: data.IntDecimalesDet,
		IntDecimalesCartera: data.IntDecimalesCartera,
		IntDecimalesTotales: data.IntDecimalesTotales,
		IntPlazoDoc: data.IntPlazoDoc,
		IntUtilidad: data.IntUtilidad,
		IntActualizaConsecutivo: data.IntActualizaConsecutivo,
		StrObservaciones: data.StrObservaciones,
		//Cartera
		IntDescuento: 0,
		IntCapPorDescuento: 0,
		IntCapturaDescuento: 0,

		IntCasos: 0,
		IntParametro1: 0,
		IntOpControlReferencia: 0,
		IntPagos: 0,
		IntForPagoDIAN: 0,
		IntVlrBaseImpto: 0,
		IntTalla: 0,
		IntColor: 0,
		IntLote: 0,
		StrTerceroDef: 0,
		StrClaseDef: 0,
		StrFPAnticiposDef: 0,
		StrValParametro1: "Valor 1",
		StrValParametro2: "Valor 2",
		StrValParametro3: "Valor 3",
		StrValParametro4: "Valor 4",
		IntEditableValor1: 0,
		IntEditableValor2: 0,
		IntEditableValor3: 0,
		IntEditableValor4: 0,
		IntManPresupuesto: 0,

		//Cartera
		IntDefaultCartera: 1,
		IntDescuentoFinProd: 0,
		IntTipoReciboPago: 0,

		//Inventarios
		StrFactorTexto: "Factor",
		IntTipoTransaccion: 3,
		IntTipoCosteo: 1,
		IntIncrementaSerie: 1,
		IntTrEnsamble: 0,
		StrBodegaDef: 0,
		StrBodegaDDef: 0,
		StrCCostoDef: 0,
		StrSubCCostoDef: 0,
		StrSucursalesDef: 0,
		IntCambiaVrUnitario: 0,
		IntRegrabaDoc: 0,

		//Pedidos
		IntTransaccionPedido: 0,
		IntTipoComprobante: 0,
		IntTransaccionGenDocumento: 0,

		//Dian
		StrNumResolucion: data.StrNumResolucion,
		StrPrefijo: data.StrPrefijo,
		DatFechaIniResol: data.DatFechaIniResol,
		DatFechaResol: data.DatFechaResol,
		DatFechaAprob: data.DatFechaAprob,
		IntDocI: data.IntDocI,
		IntDocF: data.IntDocF,
		StrClaveTecnicaDIAN: data.StrClaveTecnicaDIAN,
		IntAvisoRango: data.IntAvisoRango,
		IntAvisoRangoDias: data.IntAvisoRangoDias,
		IntEstadoFacturaE: data.IntEstadoFacturaE,
		StrIdSetDian: data.StrIdSetDian,
		StrResolucion: data.StrResolucion,
		IntFormatoFactura: data.IntFormatoFactura,
		IntVersionFe: 1,
		IntDocRefDian: data.IntDocRefDian,
		InDespatchReference: 0,
		IntAdditionalReference: 0,
		IntFechaAdditionalReference: 0,
		IntReceiptDocument: 0,

		//Parametros
		StrTipoTerceroRef: "*",
		StrMonedaDocAux: 0,
		IntAplicaValParametro1: 0,
		IntAplicaValParametro2: 0,
		IntAplicaValParametro3: 0,
		IntAplicaValParametro4: 0,
		IntManReferencia1: data.IntManReferencia1,
		StrTextoReferencia1: data.StrTextoReferencia1,
		IntAlfaRef1: data.IntAlfaRef1,

		//Pagos
		StrConceptoPago: 0,
		StrTipoCarteraDiferencia: 0,
		IntTipoReciboAux: 0,

		//Impuestos
		IntBaseReteFteXTercero: data.IntBaseReteFteXTercero,
		IntBaseReteIvaXTercero: data.IntBaseReteIvaXTercero,
		IntBaseReteCreeAIU: data.IntBaseReteCreeAIU,
		//Defecto
		StrConceptoDocAdicionalDef: data.StrConceptoDocAdicionalDef,
		Permiso: {
			Agregar: Agregar,
			Editar: Editar,
			Eliminar: Eliminar
		}
	}

	return TransaccionActualizada;
}

var datos_operaciones = [
{ Codigo: 1, Descripcion: 'Suma', },
{ Codigo: -1, Descripcion: 'Resta', },
{ Codigo: 0, Descripcion: 'Ninguna', },
];

var datos_plazo = [
{ Codigo: 0, Descripcion: 'Del Tercero', },
{ Codigo: 1, Descripcion: 'Del Documento', },
{ Codigo: 2, Descripcion: 'Sin Plazo', },
];

var datos_consecutivo = [
{ Codigo: 0, Descripcion: 'Al Grabar', },
{
	Codigo:
	1, Descripcion: 'Al Imprimir',
},
];

//Gestionar consulta y edición
function TransaccionesIrAConsulta() {
	$("#PnlGridTransacciones").show();
	$("#PnlGestionTransacciones").hide();
}

function TransaccionesIrAGestion() {
	$("#PnlGridTransacciones").hide();
	$("#PnlGestionTransacciones").show();
}





function CambiarTab(Tab) {
	cerrarModal("panelfondoComboTabla");
	$("#tabs_documento_General").removeClass("active");
	$("#tabs_transaccion_content_General").removeClass("active");

	$("#tabs_documento_Documentos").removeClass("active");
	$("#tabs_transaccion_content_Documentos").removeClass("active");

	$("#tabs_documento_Cartera").removeClass("active");
	$("#tabs_transaccion_content_Cartera").removeClass("active");

	$("#tabs_documento_Dian").removeClass("active");
	$("#tabs_transaccion_content_Dian").removeClass("active");

	$("#tabs_documento_Parametros").removeClass("active");
	$("#tabs_transaccion_content_Parametros").removeClass("active");

	$("#tabs_documento_Impuestos").removeClass("active");
	$("#tabs_transaccion_content_Impuestos").removeClass("active");

	$("#tabs_documento_Defecto").removeClass("active");
	$("#tabs_transaccion_content_Defecto").removeClass("active");

	$("#tabs_documento_" + Tab).addClass("active");
	$("#tabs_transaccion_content_" + Tab).addClass("active");
	$("#tabs_documento_" + Tab).click();
}



function Cambio_Impuesto_Por_Actualizar(index, data) {
	//$("#txtImpuesto_Item_Boton_" + index).show();
	//$("#txtImpuesto_Item_Boton_" + index).dxButton({ accessKey: "si" });

	AlmacenImpuestos.push([{
		type: "update",
		key: data.IdSeguridad,
		data: data
	}]);
	$("#gridTransaccionesImpuestos").dxDataGrid("instance").refresh();
}




function SeleccionarItem(miArray, ID) {
	for (var i = 0; i < miArray.length; i += 1) {
		if (ID == miArray[i].Codigo) {
			return i;
		}
	}
}

//Tecla Enter Documento Adicional
function TeclaEnterTransaccionDocAdicional() {
	angular.element('#TransaccionesGestionController').scope().TeclaEnterTransaccionDocAdicionalCtrl();
}