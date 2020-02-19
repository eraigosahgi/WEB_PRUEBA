
DevExpress.localization.locale(navigator.language);

var Transacciones = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;

var CodigoTransaccionGlobal;
var GrupoValidarTransaccionGestion = "GrupoValidarTransaccionGestion";
var GrupoValidarConsultaDian = "GrupoValidarConsultaDian";
var GrupoValidarCopiaTransaccion = "GrupoValidarCopiaTransaccion";


Transacciones_Storage = [];
AlmacenTransacciones = new DevExpress.data.ArrayStore({
	key: "IntIdTransaccion",
	data: Transacciones_Storage
});


var
Datos_Codigo = "",
Datos_Descripcion = "",
Datos_PuntoVenta = 0,
Datos_Cuadre = 1,
Datos_OperacionDoc = 1,
Datos_TipoDocElectronico = 0,
Datos_Activa = 0,
Datos_ControlConsecutivo = 0,
Datos_Visible = 1,

//Documentos
Datos_Doc_ManejaDocRef = 0,
Datos_Doc_TributariosIva = 1,
Datos_TributariosFactura = 0,
Datos_Doc_Decimales_Detalle = 0,
Datos_Doc_Decimales_Cartera = 0,
Datos_Doc_Decimales_Totales = 0,
Datos_Doc_Plazo = 0,
Datos_Doc_Margen = -1,
Datos_Doc_Consecutivo = 0,
Datos_Doc_Observaciones = "",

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

//Impuestos
Datos_Impto_ReteFteTercero = 0,
Datos_Impto_ReteIvaTercero = 0,
Datos_Impto_ReteCreeProducto = 0;

var tzoffset = (new Date()).getTimezoneOffset() * 60000;
var fecha_actual = (new Date(Date.now() - tzoffset)).toISOString().slice(0, -1);

app.controller('TransaccionesConsultaController', function TransaccionesConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvTransacciones) {

	$('#lbltituloPagina').text("Maestro de Transacciones");
	$('#lblRutaPagina').text("Transacciones");

	obtener();

	function obtener() {
		Transacciones_Storage = [];
		AlmacenTransacciones = new DevExpress.data.ArrayStore({
			key: "IntIdTransaccion",
			data: Transacciones_Storage
		});
		SrvTransacciones.Obtener().then(function (response) {
			$rootScope.consultarTransacciones(response);
		});
	}


	$scope.CodigoTransaccion;

	//Consultar Transacciones
	$rootScope.consultarTransacciones = function (data) {
		Transacciones = data;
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
				allowExportSelectedData: false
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
			onContentReady: function (e) {
				if (Agregar) {
					$("#BtnAgregarTransaccion").dxButton({
						icon: "plus",
						onClick: function (e) {
							abrirModal('modal_Transacciones');
							$rootScope.nuevaTransaccion();
						}
					});
				}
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

					Agregar = options.data.Permiso.Ingresar;

					Editar = (options.data.Permiso.Editar == true || options.data.Permiso.Editar == "visibility") ? "visibility" : "hidden";
					Eliminar = (options.data.Permiso.Eliminar == true || options.data.Permiso.Eliminar == "visibility") ? "visibility" : "hidden";

					$("<div>")
						.append(
							$("<a style='display: inline-block;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								onClick: function () {
									abrirModal('modal_Transacciones');
									$rootScope.editarTransaccion(options.data);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								onClick: function () {

									var r = confirm("Desea eliminar la Transaccion '" + options.data.IntIdTransaccion + "' ?");
									if (r == true) {
										$rootScope.EliminarTransaccion(options.data.IntIdTransaccion);
									}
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
				dataType: "string"
			}, {
				caption: "Descripción",
				dataField: "StrDescripcion",
				dataType: "string"
			}
			]
		});
		$("#gridTransacciones").dxDataGrid("instance").refresh();

	}

	//Eliminar Transaccion
	$rootScope.EliminarTransaccion = function (Transaccion) {
		SrvTransacciones.Eliminar(Transaccion).then(function (data) {
			AlmacenTransacciones.push([{
				type: "remove",
				key: Transaccion
			}]);

			$("#gridTransacciones").dxDataGrid("instance").refresh();
		});
	}

	//Boton actualizar
	$("#BtnActualizarTransaccion").dxButton({
		icon: "refresh",
		onClick: function (e) {
			obtener();
		}
	});

	//Carga los Datos al array
	$rootScope.cargarTransacciones = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				Transacciones_Storage = d;
				AlmacenTransacciones.push([{ type: "insert", data: Transacciones_Storage }]);
			});
		}
	}


});



app.controller('TransaccionesGestionController', function TransaccionesGestionController($scope, $rootScope, $location, SrvComboTabla, SrvTransacciones) {

	$("#summary_transaccion").dxValidationSummary({ validationGroup: GrupoValidarTransaccionGestion });

	$("#TxtTransaccion_Codigo").dxTextBox({
		tabIndex: 5,
		name: "controlTxtTransaccion_Codigo",
		accessKey: "IntIdTransaccion",
		onValueChanged: function (data) {
			Datos_Codigo = data.value;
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
			message: "El valor en letras no puede ser mayor a 50 caracteres"
		}]
	});


	$("#TxtTransaccion_Descripcion").dxTextBox({
		tabIndex: 5,
		name: "controlTxtTransaccion_Descripcion",
		onValueChanged: function (data) {
			Datos_Descripcion = data.value;
		}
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

	$("#TxtTransaccion_PuntoVenta").dxCheckBox({
		text: 'Punto Venta',
		onValueChanged: function (data) {
			Datos_PuntoVenta = data.value;
		}
	});

	$("#TxtTransaccion_Cuadre").dxRadioGroup({
		items: datos_operaciones,
		layout: "horizontal",
		displayExpr: "Descripcion",
		valueExpr: "Codigo",
		onValueChanged: function (data) {
			Datos_Cuadre = data.value;
		}
	});

	$("#TxtTransaccion_OperacionDoc").dxRadioGroup({
		items: datos_operaciones,
		displayExpr: "Descripcion",
		valueExpr: "Codigo",
		layout: "horizontal",
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;

			Datos_OperacionDoc = data.value;
		}
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'TipoDocElectronico',
		urlapi: '/api/DatosFijos/ConsultarTipoDocumentoElectronico/',
		ValidarVacio: true,
		index: 4,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtTransaccion_TipoDocElectronico = Datos;
	});

	$("#TxtTransaccion_Activa").dxCheckBox({
		text: 'Activa',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_Activa = data.value;
		}
	});

	$("#TxtTransaccion_ControlConsecutivo").dxCheckBox({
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
		text: 'Visible',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_Visible = data.value;
		}
	});


	/*PESTAÑA DOCUMENTOS*/

	$("#TxtTransaccion_Doc_ManejaDocRef").dxCheckBox({
		text: 'Maneja Doc Ref',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_Doc_ManejaDocRef = data.value;
		}
	});

	SrvComboTabla.ObtenerFiltro({
		Titulo: 'Iva',
		Nombre: 'TributariosIva',
		urlapi: '/api/DatosFijos/ConsultarTipoIva/',
		ValidarVacio: true,
		index: 4,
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
		index: 4,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtTransaccion_Doc_Tributarios_Factura = Datos;
	});

	$("#TxtTransaccion_Doc_Decimales_Detalle").dxNumberBox({
		showSpinButtons: true,
		onValueChanged: function (data) {
			Datos_Doc_Decimales_Detalle = data.value;
		}
	});

	$("#TxtTransaccion_Doc_Decimales_Cartera").dxNumberBox({
		showSpinButtons: true,
		onValueChanged: function (data) {
			Datos_Doc_Decimales_Cartera = data.value;
		}
	});

	$("#TxtTransaccion_Doc_Decimales_Totales").dxNumberBox({
		showSpinButtons: true,
		onValueChanged: function (data) {
			Datos_Doc_Decimales_Totales = data.value;
		}
	});

	$("#TxtTransaccion_Doc_Plazo").dxRadioGroup({
		items: datos_plazo,
		layout: "vertical",
		displayExpr: "Descripcion",
		valueExpr: "Codigo",
		onValueChanged: function (data) {
			Datos_Doc_Plazo = data.value;
		}
	});

	$("#TxtTransaccion_Doc_Margen").dxRadioGroup({
		items: datos_operaciones,
		layout: "vertical",
		displayExpr: "Descripcion",
		valueExpr: "Codigo",
		onValueChanged: function (data) {
			Datos_Doc_Margen = data.value;
		}
	});

	$("#TxtTransaccion_Doc_Consecutivo").dxRadioGroup({
		items: datos_consecutivo,
		layout: "vertical",
		displayExpr: "Descripcion",
		valueExpr: "Codigo",
		onValueChanged: function (data) {
			Datos_ControlConsecutivo = data.value;
		}
	});

	$("#TxtTransaccion_Doc_Observaciones").dxTextArea({
		placeholder: 'Observaciones',
		onValueChanged: function (data) {
			Datos_Doc_Observaciones = data.value;
		}
	});


	/*PESTAÑA DIAN*/

	$("#TxtTransaccion_Dian_NroResolucion").dxTextBox({
		tabIndex: 5,
		name: "controlDian_NroResolucion",
		onValueChanged: function (data) {
			Datos_Dian_NroResolucion = data.value;
		}
	});

	$("#TxtTransaccion_Dian_Prefijo").dxTextBox({
		tabIndex: 5,
		name: "controlDian_NroResolucion",
		onValueChanged: function (data) {
			Datos_Dian_Prefijo = data.value;
		}
	});

	$("#TxtTransaccion_Dian_FechaInicial").dxDateBox({
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			Datos_Dian_FechaInicial = data.value;
		}
	});

	$("#TxtTransaccion_Dian_FechaFinal").dxDateBox({
		value: fecha_actual,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			Datos_Dian_FechaFinal = data.value;
		}
	});

	$("#TxtTransaccion_Dian_FechaAprobacion").dxDateBox({
		value: fecha_actual,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
		}
	});

	$("#TxtTransaccion_Dian_Desde").dxTextBox({
		tabIndex: 5,
		name: "controlDian_NroResolucion",
		onValueChanged: function (data) {
			Datos_Dian_Desde = data.value;
		}
	});

	$("#TxtTransaccion_Dian_Hasta").dxTextBox({
		tabIndex: 5,
		name: "controlDian_NroResolucion",
		onValueChanged: function (data) {
			Datos_Dian_NroResolucion = data.value;
		}
	});

	$("#TxtTransaccion_Dian_ClaveTecnica").dxTextBox({
		tabIndex: 5,
		name: "controlDian_NroResolucion",
		onValueChanged: function (data) {
			Datos_Dian_ClaveTecnica = data.value;
		}
	});

	$("#TxtTransaccion_Dian_AvisoRango").dxTextBox({
		tabIndex: 5,
		name: "controlDian_NroResolucion",
		onValueChanged: function (data) {
			Datos_Dian_AvisoRango = data.value;
		}
	});

	$("#TxtTransaccion_Dian_AvisoDias").dxTextBox({
		tabIndex: 5,
		name: "controlDian_NroResolucion",
		onValueChanged: function (data) {
			Datos_Dian_AvisoDias = data.value;
		}
	});

	SrvComboTabla.ObtenerFiltro({
		Titulo: 'Titulo',
		Nombre: 'DianAmbiente',
		urlapi: '/api/DatosFijos/ConsultarFacturacionElectronica/',
		ValidarVacio: true,
		index: 4,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: GrupoValidarConsultaDian
	}).then(function (Datos) {
		$scope.TxtTransaccion_Dian_Ambiente = Datos;
	});

	$("#TxtTransaccion_Dian_IdSetDian").dxTextBox({
		tabIndex: 5,
		name: "controlDian_NroResolucion",
		onValueChanged: function (data) {
			Datos_Dian_IdSetDia = data.value;
		}
	});

	$("#TxtTransaccion_Dian_FormatoResolucion").dxTextBox({
		tabIndex: 5,
		name: "controlDian_NroResolucion",
		onValueChanged: function (data) {
			Datos_Dian_FormatoResolucion = data.value;
		}
	});

	$("#BtnTransaccion_Dian_Consultar").dxButton({
		tabIndex: 3,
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


	/*PESTAÑA IMPUESTOS*/

	$("#TxtTransaccion_Impto_ReteFteTercero").dxCheckBox({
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
		text: 'Bases ReteCREE Por Producto (AIU)',
		onValueChanged: function (data) {
			if (data.value == true)
				data.value = 1;
			else
				data.value = 0;
			Datos_Impto_ReteCreeProducto = data.value;
		}
	});


	/*PESTAÑA OPCIONES*/

	$("#BtnTransaccion_Opciones_Copiar").dxButton({
		tabIndex: 7,
		icon: 'copy',
		text: "Copiar",
		type: "normal",
		onClick: function (e) {
		}
	});



	/*BOTONES FORMULARIO*/
	$("#BtnGuardarTransaccion").dxButton({
		tabIndex: 3,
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
		tabIndex: 4,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
		}
	});


	function GuardarTransaccion() {

		var cod_empresa = 1;
		var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

		if (datos_usuario != undefined)
			cod_empresa = datos_usuario[0].IntEmpresaAd;

		//Nuevo
		if (Proceso == "Nuevo") {

			var ObjTransacciones = ({
				//General
				IntEmpresa: cod_empresa,
				IntIdTransaccion: Datos_Codigo,
				StrDescripcion: Datos_Descripcion,
				IntPuntoVenta: Datos_PuntoVenta,
				IntCausacion: 1,
				IntCuadre: Datos_Cuadre,
				IntOperacionDoc: Datos_OperacionDoc,
				IntTipoDocumentoElectronico: txt_hgi_TipoDocElectronico,
				IntEstado: Datos_Activa,
				IntManConsecutivo: Datos_ControlConsecutivo,
				IntVisible: Datos_Visible,
				IntPrecioUnitario: 1,
				IntImprimeCant0: 1,


				//Documentos
				IntDctoRef: Datos_Doc_ManejaDocRef,
				IntIva: txt_hgi_TributariosIva,
				IntFactura: txt_hgi_TributariosFactura,
				IntDecimalesDet: Datos_Doc_Decimales_Detalle,
				IntDecimalesCartera: Datos_Doc_Decimales_Cartera,
				IntDecimalesTotales: Datos_Doc_Decimales_Totales,
				IntPlazoDoc: Datos_Doc_Plazo,
				IntUtilidad: Datos_Doc_Margen,
				IntActualizaConsecutivo: Datos_Doc_Consecutivo,
				StrObservaciones: Datos_Doc_Observaciones,
				IntCasos: 0,
				IntParametro1: 0,
				IntOpControlReferencia: 0,
				IntPagos: 0,
				IntForPagoDIAN: 0,
				IntConceptoDocAdicional: 0,
				IntGratis: 0,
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
				StrIdSetDian: Datos_Dian_IdSetDia,
				StrResolucion: Datos_Dian_FormatoResolucion,
				IntVersionFe: 1,
				IntDocRefDian: 0,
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


				//Pagos
				StrConceptoPago: 0,
				StrTipoCarteraDiferencia: 0,
				IntTipoReciboAux: 0,


				//Impuestos
				IntBaseReteFteXTercero: Datos_Impto_ReteFteTercero,
				IntBaseReteIvaXTercero: Datos_Impto_ReteIvaTercero,
				IntBaseReteCreeAIU: Datos_Impto_ReteCreeProducto,
			});

			SrvTransacciones.Guardar(ObjTransacciones).then(function (data) {
				var NuevaTransaccion = [{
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
					IntIva: data.IntIva,
					IntFactura: data.IntFactura,
					IntDecimalesDet: data.IntDecimalesDet,
					IntDecimalesCartera: data.IntDecimalesCartera,
					IntDecimalesTotales: data.IntDecimalesTotales,
					IntPlazoDoc: data.IntPlazoDoc,
					IntUtilidad: data.IntUtilidad,
					IntActualizaConsecutivo: data.IntActualizaConsecutivo,
					StrObservaciones: data.StrObservaciones,
					IntCasos: 0,
					IntParametro1: 0,
					IntOpControlReferencia: 0,
					IntPagos: 0,
					IntForPagoDIAN: 0,
					IntConceptoDocAdicional: 0,
					IntGratis: 0,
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
					IntVersionFe: 1,
					IntDocRefDian: 0,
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

					//Pagos
					StrConceptoPago: 0,
					StrTipoCarteraDiferencia: 0,
					IntTipoReciboAux: 0,

					//Impuestos
					IntBaseReteFteXTercero: data.IntBaseReteFteXTercero,
					IntBaseReteIvaXTercero: data.IntBaseReteIvaXTercero,
					IntBaseReteCreeAIU: data.IntBaseReteCreeAIU,

					Permiso: {
						Agregar: Agregar,
						Editar: Editar,
						Eliminar: Eliminar
					}
				}];

				CodigoTransaccionGlobal = data.IntIdTransaccion;
				$rootScope.cargarTransacciones(NuevaTransaccion);
				FocoRegistro(data.IntIdTransaccion);

				$("#gridTransacciones").dxDataGrid("instance").refresh();
				$("#gridTransacciones").dxDataGrid("instance").focus();

				//Cierro la vista modal
				cerrarModal('modal_Transacciones');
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
				IntCausacion: 1,
				IntCuadre: Datos_Cuadre,
				IntOperacionDoc: Datos_OperacionDoc,
				IntTipoDocumentoElectronico: txt_hgi_TipoDocElectronico,
				IntEstado: Datos_Activa,
				IntManConsecutivo: Datos_ControlConsecutivo,
				IntVisible: Datos_Visible,
				IntPrecioUnitario: 1,
				IntImprimeCant0: 1,

				//Documentos
				IntDctoRef: Datos_Doc_ManejaDocRef,
				IntIva: txt_hgi_TributariosIva,
				IntFactura: txt_hgi_TributariosFactura,
				IntDecimalesDet: Datos_Doc_Decimales_Detalle,
				IntDecimalesCartera: Datos_Doc_Decimales_Cartera,
				IntDecimalesTotales: Datos_Doc_Decimales_Totales,
				IntPlazoDoc: Datos_Doc_Plazo,
				IntUtilidad: Datos_Doc_Margen,
				IntActualizaConsecutivo: Datos_Doc_Consecutivo,
				StrObservaciones: Datos_Doc_Observaciones,
				IntCasos: 0,
				IntParametro1: 0,
				IntOpControlReferencia: 0,
				IntPagos: 0,
				IntForPagoDIAN: 0,
				IntConceptoDocAdicional: 0,
				IntGratis: 0,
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
				StrIdSetDian: Datos_Dian_IdSetDia,
				StrResolucion: Datos_Dian_FormatoResolucion,
				IntVersionFe: 1,
				IntDocRefDian: 0,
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

				//Pagos
				StrConceptoPago: 0,
				StrTipoCarteraDiferencia: 0,
				IntTipoReciboAux: 0,

				//Impuestos
				IntBaseReteFteXTercero: Datos_Impto_ReteFteTercero,
				IntBaseReteIvaXTercero: Datos_Impto_ReteIvaTercero,
				IntBaseReteCreeAIU: Datos_Impto_ReteCreeProducto,
			});

			SrvTransacciones.Editar(ObjTransacciones).then(function (data) {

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
					IntIva: data.IntIva,
					IntFactura: data.IntFactura,
					IntDecimalesDet: data.IntDecimalesDet,
					IntDecimalesCartera: data.IntDecimalesCartera,
					IntDecimalesTotales: data.IntDecimalesTotales,
					IntPlazoDoc: data.IntPlazoDoc,
					IntUtilidad: data.IntUtilidad,
					IntActualizaConsecutivo: data.IntActualizaConsecutivo,
					StrObservaciones: data.StrObservaciones,
					IntCasos: 0,
					IntParametro1: 0,
					IntOpControlReferencia: 0,
					IntPagos: 0,
					IntForPagoDIAN: 0,
					IntConceptoDocAdicional: 0,
					IntGratis: 0,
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
					IntVersionFe: 1,
					IntDocRefDian: 0,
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


					//Pagos
					StrConceptoPago: 0,
					StrTipoCarteraDiferencia: 0,
					IntTipoReciboAux: 0,

					//Impuestos
					IntBaseReteFteXTercero: data.IntBaseReteFteXTercero,
					IntBaseReteIvaXTercero: data.IntBaseReteIvaXTercero,
					IntBaseReteCreeAIU: data.IntBaseReteCreeAIU,

					Permiso: {
						Agregar: Agregar,
						Editar: Editar,
						Eliminar: Eliminar
					}
				};

				//Si solo cambio datos de la transacción, entonces solo hacemos update
				AlmacenTransacciones.push([{
					type: "update",
					key: data.IntIdTransaccion,
					data: TransaccionActualizada
				}]);

				CodigoTransaccionGlobal = data.IntIdTransaccion;
				limpiarTransaccion();
				FocoRegistro(data.IntIdTransaccion);

				$("#gridTransacciones").dxDataGrid("instance").refresh();
				$("#gridTransacciones").dxDataGrid("instance").focus();

				//Cierro la vista modal				
				cerrarModal('modal_Transacciones');
			}, function (response) {
				$('#txtIntIdTransaccion').focus();
			});

		}

	}

	$rootScope.nuevaTransaccion = function () {
		limpiarTransaccion();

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
		$("#TxtTransaccion_Cuadre").dxRadioGroup({ value: datos_operaciones[SeleccionarItem(datos_operaciones, data.IntCuadre)].Codigo });
		$("#TxtTransaccion_OperacionDoc").dxRadioGroup({ value: datos_operaciones[SeleccionarItem(datos_operaciones, data.IntOperacionDoc)].Codigo });
		Set_TipoDocElectronico(data.IntTipoDocumentoElectronico);
		$("#TxtTransaccion_Activa").dxCheckBox({ value: data.IntEstado });
		$("#TxtTransaccion_ControlConsecutivo").dxCheckBox({ value: data.IntManConsecutivo });
		$("#TxtTransaccion_Visible").dxCheckBox({ value: data.IntVisible });

		//DOCUMENTOS
		$("#TxtTransaccion_Doc_ManejaDocRef").dxCheckBox({ value: data.IntDctoRef });
		Set_TributariosIva(data.IntIva);
		Set_TributariosFactura(data.IntFactura);
		$("#TxtTransaccion_Doc_Decimales_Detalle").dxNumberBox({ value: data.IntDecimalesDet });
		$("#TxtTransaccion_Doc_Decimales_Cartera").dxNumberBox({ value: data.IntDecimalesCartera });
		$("#TxtTransaccion_Doc_Decimales_Totales").dxNumberBox({ value: data.IntDecimalesTotales });
		$("#TxtTransaccion_Doc_Plazo").dxRadioGroup({ value: datos_plazo[SeleccionarItem(datos_plazo, data.IntPlazoDoc)].Codigo });
		$("#TxtTransaccion_Doc_Margen").dxRadioGroup({ value: datos_operaciones[SeleccionarItem(datos_operaciones, data.IntUtilidad)].Codigo });
		$("#TxtTransaccion_Doc_Consecutivo").dxRadioGroup({ value: datos_consecutivo[SeleccionarItem(datos_consecutivo, data.IntActualizaConsecutivo)].Codigo });
		$("#TxtTransaccion_Doc_Observaciones").dxTextArea({ value: data.StrObservaciones });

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
		$("#TxtTransaccion_Dian_IdSetDian").dxTextBox({ value: data.StrIdSetDian });
		$("#TxtTransaccion_Dian_FormatoResolucion").dxTextBox({ value: data.StrResolucion });

		//IMPUESTOS
		$("#TxtTransaccion_Impto_ReteFteTercero").dxCheckBox({ value: data.IntBaseReteFteXTercero });
		$("#TxtTransaccion_Impto_ReteIvaTercero").dxCheckBox({ value: data.IntBaseReteIvaXTercero });
		$("#TxtTransaccion_Impto_ReteCreeProducto").dxCheckBox({ value: data.IntBaseReteCreeAIU });

		//Deshabilitamos el control de cogido

		setTimeout(function () {
			//Enviamos el foco a la descripción del registro
			$('input[name="controlTxtTransaccion_Descripcion"]').focus();
		}, 100);
	}

	limpiarTransaccion = function () {
		$("#TxtTransaccion_Codigo").dxTextBox({ disabled: false, value: "" });
		$("#TxtTransaccion_Descripcion").dxTextBox({ value: "" });

		//GENERAL
		$("#TxtTransaccion_PuntoVenta").dxCheckBox({ value: false });
		$("#TxtTransaccion_Cuadre").dxRadioGroup({ value: datos_operaciones[0].Codigo });
		$("#TxtTransaccion_OperacionDoc").dxRadioGroup({ value: datos_operaciones[0].Codigo });
		Set_TipoDocElectronico(0);
		$("#TxtTransaccion_Activa").dxCheckBox({ value: false });
		$("#TxtTransaccion_ControlConsecutivo").dxCheckBox({ value: false });
		$("#TxtTransaccion_Visible").dxCheckBox({ value: true });

		//DOCUMENTOS
		$("#TxtTransaccion_Doc_ManejaDocRef").dxCheckBox({ value: false });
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
		$("#TxtTransaccion_Dian_IdSetDian").dxTextBox({ value: "" });
		$("#TxtTransaccion_Dian_FormatoResolucion").dxTextBox({ value: "" });

		//IMPUESTOS
		$("#TxtTransaccion_Impto_ReteFteTercero").dxCheckBox({ value: false });
		$("#TxtTransaccion_Impto_ReteIvaTercero").dxCheckBox({ value: false });
		$("#TxtTransaccion_Impto_ReteCreeProducto").dxCheckBox({ value: false });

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
						abrirModal('modal_Transacciones');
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

	function SeleccionarItem(miArray, ID) {
		for (var i = 0; i < miArray.length; i += 1) {
			if (ID == miArray[i].Codigo) {
				return i;
			}
		}
	}


	function ConsultarDatosDian() {

	}


});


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
{ Codigo: 1, Descripcion: 'Al Imprimir', },
];