

//variables globales del documento
var idControlProducto = "";
var Datos_F4_Producto = [];
var consecutivoProducto = 0;


var Indice = 4;
var documento_productos = [];

documento_productos = [{
	"IdSeguridad": "",
	"IdProducto": "",
	"StrProducto": "",
	"Cantidad": "",
	"VrUnitario": "",
	"VrTotal": "",
	"VrIva": "",
	"IntPorDescuento": "",
	"IntValorDescuento": ""
}
];
var AlmacenDocumentos = new DevExpress.data.ArrayStore({
	key: "IdProducto",
	data: documento_productos
});



//Variables del formulario
var UltimoDocumentoConsultado = "";
var txt_hgi_fecha = new Date().toISOString();
var txt_hgi_DocRef = "";
var txt_hgi_Documento = "0";

app.controller('DocumentosGestionController', function DocumentosGestionController($scope, $rootScope, $location, SrvComboTabla, SrvDocumentos, SrvTransacciones) {

	$('#lbltituloPagina').text("Documentos");
	$('#lblRutaPagina').text("Documentos");




	///Transacción
	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Transaccion',
		urlapi: '/api/Transacciones/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 0,
		LargoCodigo: 3,
		LargoTexto: 9,
		Nombre_Function: "TeclaEnterTransacciones();"
	}
		).then(function (Datos) {
			$scope.CboUnidades = Datos;
			setTimeout(function () {
				$("#txt_filtro_Transaccion").focus();
				Datos_hgi_TxtTransaccionRef = Datos_hgi_Transaccion;
			}, 1000);

		});

	//Documento
	$("#txtDocumento").dxTextBox({
		value: "",
		tabIndex: 0,
		onFocusOut: function (data) {
			//Validamos si el codigo consultado es el mismo para no consultar
			if (txt_hgi_Documento != UltimoDocumentoConsultado) {
				ConsultarDocumento(txt_hgi_Documento);
				UltimoDocumentoConsultado = txt_hgi_Documento;
			}
		},
		onValueChanged: function (data) {
			txt_hgi_Documento = data.value;
		}
	});

	//Tercero
	SrvComboTabla.ObtenerFiltro({
		Nombre: 'txtTercero',
		urlapi: '/api/Terceros/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 1,
		LargoCodigo: 4,
		LargoTexto: 8,
		Nombre_Function: "TeclaEnterTerceros();"
	}
	).then(function (Datos) {
		$scope.txtTercero = Datos;
	});

	//Documento Referencia
	$("#txtDocRef").dxTextBox({
		value: "",
		tabIndex: 2
		, onValueChanged: function (data) {
			txt_hgi_DocRef = data.value;
		}
	});

	//Transaccion referencia
	SrvComboTabla.ObtenerFiltro(
	{
		Nombre: 'TxtTransaccionRef',
		//urlapi: '/api/Unidades/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 0,
		LargoCodigo: 12,
		LargoTexto: 0,
		Ocultar_Lista: true
	}
		).then(function (Datos) {
			$scope.CboTransaccionRef = Datos;
		});
	//Fecha del documento
	$("#txtFecha").dxDateBox({
		value: txt_hgi_fecha,
		dataType: "date",
		displayFormat: "yyyy-MM-dd",
		tabIndex: 3
		, onValueChanged: function (data) {
			txt_hgi_fecha = new Date(data.value).toISOString();
		}
	});

	//Detalle documento			
	//Consultar Detalle de productos
	ConsultarDetalleProductos();
	function ConsultarDetalleProductos() {
		$("#gridDocumentos").dxDataGrid({
			dataSource: {
				store: AlmacenDocumentos,
				reshapeOnPush: true
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			keyboardNavigation: {
				enterKeyAction: "startEdit",
				enterKeyDirection: "row",
				editOnKeyPress: true
			},


			onCellPrepared: function (options) {
				var fieldData = options.value,
					fieldHtml = "";
				try {


				} catch (err) {
				}

			}


		, columns: [

			{
				caption: "",
				width: "3%",
				cellTemplate: function (container, options) {

					Eliminar = "visibility";

					$("<div>")
					.append(
							$('<a style="display: inline-block; visibility:' + Eliminar + '; margin-top:10px;" title="Eliminar Producto" class="dx-link dx-link-delete dx-icon-trash"></a>;').dxButton({
								onClick: function () {

									//var r = confirm("Desea eliminar el Producto '" + options.data.StrIdUnidad + "' ?");
									var r = confirm("Desea eliminar el Producto ?");
									if (r == true) {
										//$rootScope.EliminarUnidad(options.data.StrIdUnidad);
									}
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
				}
			},
			{
				dataField: "IdSeguridad",
				width: "1%",
				visible: false,
				cellTemplate: function (container, options) {
					consecutivoProducto++;
					$('<div style=\"width: 100%">')
						.append($('<label class="ng-pristine ng-untouched ng-valid ng-empty"  id="txtIdSeguridad_' + consecutivoProducto + '"  style=\"width: 100%; margin-top:10px; margin-left:6px; font-size:16px" >' + options.data.IdSeguridad + '</label>'))
						.appendTo(container);
				},
			},

			{
				dataField: "Producto",
				width: "15%",
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					Indice++;
					$('<div style=\"width: 100%">')
						.append($('<input class="form-control dx-Next ng-pristine ng-untouched ng-valid ng-empty" onkeydown="AbrirModalProductos(' + consecutivoProducto + ')"   tabindex="' + Indice + '" style=\"width: 100%" id=txtProducto_' + consecutivoProducto + "  onblur=ValidarCodigo('txtProducto_" + consecutivoProducto + "'); value=" + options.data.IdProducto + '>'))
						.appendTo(container);
				},
			}, {
				dataField: "Descripción",
				width: "35%",
				visible: true,
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					$('<div style=\"width: "100%"\">')
						.append($('<label class="ng-pristine ng-untouched ng-valid ng-empty"  id="txtDescripcion_' + consecutivoProducto + '"  style=\"width: 100%; margin-top:10px; margin-left:6px; font-size:16px" >' + options.data.StrProducto + '</label>'))
						.appendTo(container);
				},
			},
			{
				dataField: "Cantidad",
				width: "10%",
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					Indice++;
					$('<div style=\"width:100%"\">')
						.append($('<input type="number" class="form-control  dx-Next  ng-pristine ng-untouched ng-valid ng-empty" id="txtCantidad_' + consecutivoProducto + '" tabindex="' + Indice + '" style=\"width: 100%" onchange=console.log("Prueba") onkeydown=GuardarDetalle(' + Indice + ',' + consecutivoProducto + ') value="">'))
						.appendTo(container);
				},


			},
			,
			{
				dataField: "Vr Unitario",
				width: "10%",
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					Indice++;
					$('<div style=\"width:100%"\">')
						.append($('<input type="number" class="form-control  dx-Next ng-pristine ng-untouched ng-valid ng-empty" id="txtValorUnitario_' + consecutivoProducto + '" tabindex="' + Indice + '" style=\"width: 100%" onchange=console.log("Prueba") onkeydown=GuardarDetalle(' + Indice + ',' + consecutivoProducto + ') value="">'))
						.appendTo(container);
				},


			},
			,
			{
				dataField: "Vr Total",
				width: "10%",
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					$('<div style=\"width: "100%"\">')
						.append($('<label class="ng-pristine ng-untouched ng-valid ng-empty"  style=\"width: 100%; margin-top:10px; margin-left:6px" >' + options.data.VrTotal + '</label>'))
						.appendTo(container);
				},


			},
			{
				dataField: "PDes",
				width: "10%",
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					Indice++;
					$('<div style=\"width: "100%"\">')
						.append($('<input type="number" class="form-control  dx-Next ng-pristine ng-untouched ng-valid ng-empty" id="txtPDes_' + consecutivoProducto + '" tabindex="' + Indice + '" style=\"width: 100%" onchange=console.log("Prueba") onkeydown=GuardarDetalle(' + Indice + ',' + consecutivoProducto + ') value="">'))
						.appendTo(container);
				},


			},
			{
				dataField: "Vr Des",
				width: "10%",
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					Indice++;
					$('<div style=\"width: "100%"\">')
						.append($('<input type="number" class="form-control  dx-Next ng-pristine ng-untouched ng-valid ng-empty" id="txtVrDes_' + consecutivoProducto + '" tabindex="' + Indice + '" style=\"width: 100%" onchange=console.log("Prueba") onkeydown=GuardarDetalle(' + Indice + ',' + consecutivoProducto + ') value="">'))
						.appendTo(container);
				},


			},
			{
				dataField: "Vr Iva",
				width: "10%",
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {
					$('<div style=\"width: "100%"\">')
						.append($('<label class="ng-pristine ng-untouched ng-valid ng-empty"  style=\"width: 100%; margin-top:10px; margin-left:6px" >' + options.data.VrIva + '</label>'))
						.appendTo(container);
				},


			},
		]
		});
	}

	//Campos de totales y observaciones
	$("#txtObservaciones").dxTextArea({
		value: "",
		onValueChanged: function (data) {
		}
	}).dxTextArea("instance");

	//**************************

	$("#txtRteFte").dxTextBox({
		readOnly: true
		, value: "0.00"
	});

	$("#txtRetIva").dxTextBox({
		readOnly: true
		, value: "0.00"
	});
	$("#txtAutReteF").dxTextBox({
		readOnly: true
		, value: "0.00"
	});
	$("#txtRetIca").dxTextBox({
		readOnly: true
		, value: "0.00"
	});
	$("#txtNeto").dxTextBox({
		readOnly: true
		, value: "0.00"
	});

	//*************************


	$("#txtValor").dxTextBox({
		readOnly: true
		, value: "0.00"
	});

	$("#txtDescuento").dxTextBox({
		readOnly: true
		, value: "0.00"
	});
	$("#txtSubTotal").dxTextBox({
		readOnly: true
		, value: "0.00"
	});
	$("#txtIva").dxTextBox({
		readOnly: true
		, value: "0.00"
	});
	$("#txtImpCon").dxTextBox({
		readOnly: true
		, value: "0.00"
	});
	$("#txtTotal").dxTextBox({
		readOnly: true
		, value: "0.00"
	});
	//Campos de totales

	$("#frmDocumento").on("submit", function (e) {
		GuardarEncabezado();
		e.preventDefault();
	});

	//Guardar Encabezado del documento
	GuardarEncabezado = function () {

		var ObjDocumento = ({
			IntTransaccion: txt_hgi_Transaccion,
			StrTercero: txt_hgi_txtTercero,
			DatFecha: txt_hgi_fecha,
			IntDocRef: txt_hgi_DocRef
		});
		DevExpress.ui.notify("Guardando Documento", 'success', 3000);
		console.log(ObjDocumento);
		SrvDocumentos.Guardar(ObjDocumento).then(function (data) {
			$("#txtDocumento").dxTextBox({ value: data.IntDocumento });
			$('#txtProducto_1').focus();
		});


	}

	//Consultar Documento
	ConsultarDocumento = function (Codigo) {
		LimpiarDocumento();

		if (txt_hgi_Transaccion == undefined || txt_hgi_Transaccion == "") {
			DevExpress.ui.notify("Debe seleccionar la transaccion", 'error', 3000);
			return false;
		}
		if (txt_hgi_Documento == undefined || txt_hgi_Documento == "") {
			DevExpress.ui.notify("Debe ingresar el numero del documento", 'error', 3000);
			return false;
		}
		console.log("Consulto");
		//SrvDocumentos.Obtener(Codigo).then(function (data) {
		//	$("#txtDocumento").dxTextBox({ value: data.IntDocumento });
		//	Set_Transaccion(data.IntTransaccion);
		//});
	}


	LimpiarDocumento = function () {
		//$("#txtDocumento").dxTextBox({ value: "" });
		Set_txtTercero("");
		Set_TxtTransaccionRef("");
		$("#txtDocRef").dxTextBox({ value: "" });
		$("#txtFecha").dxDateBox({ value: new Date().toISOString() });
		ConsultarDetalleProductos();
	}

	//Tecla Enter Transacciones
	$scope.TeclaEnterTransaccionesCtrl = function (codigo_transaccion) {
		//Validamos que la transacción no este vacia para ir a buscar la configuración
		if (codigo_transaccion != undefined && codigo_transaccion != "") {
			SrvTransacciones.ConsultarConfiguracion(codigo_transaccion).then(function (configuracion_transaccion) {
				DevExpress.ui.notify("Ultimo documento: " + configuracion_transaccion.ultimo_consecutivo, 'success', 6000);
				console.log(configuracion_transaccion);
			});
		}
	}
	//Tecla Enter Terceros
	$scope.TeclaEnterTercerosCtrl = function (data) {
		//	$rootScope.ConsultarProductos();
		console.log("Enter Tercero");
	}


	//Guardar Detalle del documento
	$scope.GuardarDetalleDocumentoCtrl = function (detalle) {

		SrvDocumentos.GuardarDetalle(detalle).then(function (data) {
			console.log("Respuesta del Detalle", data);
			//cargarDocumentos(detalle_en_blanco);
			//var detalle_en_blanco = [{
			//	"IdProducto": "",
			//	"StrProducto": "",
			//	"Cantidad": "",
			//	"VrUnitario": "",
			//	"VrTotal": "",
			//	"VrIva": "",
			//	"IdSeguridad": ""
			//}]
			//cargarDocumentos(detalle_en_blanco);
			//setTimeout(function () {
			//	$('.dx-Grid-Next:eq(' + Index + 1 + ')').focus();
			//}
			//	, 2000);
		}
		);
	}


});

//Controlador de Productos
app.controller('F4ProductosController', function F4ProductosController($scope, $rootScope, $location, SrvUnidades, SrvProductos) {


	$rootScope.ConsultarProductos = function () {
		SrvProductos.ObtenerSinPermiso().then(function (data) {
			Datos_F4_Producto = data;
			$("#gridF4Productos").dxDataGrid({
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
					$('#txtFiltroCodigo_F4Producto').focus();
				},
				onKeyDown: function (data) {
					if (data.event.originalEvent.key == 'Enter') {
						Obtener_F4_Prodcuto(CodigoProductoGlobal);
						cerrarModal('modal_F4_Productos');
						$('#txtCantidad_' + idControlProducto).focus();
					}
				}
				, onFocusedRowChanged: function (e) {
					try {
						CodigoProductoGlobal = e.row.key;
					} catch (e) {
						$("#gridF4Productos").dxDataGrid("instance").refresh();
					}
				},
				onRowDblClick: function (e) {
					Obtener_F4_Prodcuto(e.key);
					cerrarModal('modal_F4_Productos');
				},
				columns: [
				{
					caption: "Codigo",
					dataField: "Codigo"
				}, {
					caption: "Descripcion",
					dataField: "Descripcion"
				}
				//, {
				//	caption: "Precio",
				//	dataField: "Precio"
				//}
				]
			});
		});
	}


	//Se debe Validar si se va a colocar dentro del tecla enter del tercero
	$rootScope.ConsultarProductos();

	//Proceso que gestiona el producto seleccionado
	Obtener_F4_Prodcuto = function (Codigo) {
		seleccionarProducto(Codigo);
	};

	function seleccionarProducto(Codigo) {
		fLen = Datos_F4_Producto.length;
		var ProductoExiste = false;
		for (i = 0; i < fLen; i++) {
			if (Datos_F4_Producto[i].Codigo == Codigo) {
				$('#txtProducto_' + idControlProducto).val(Datos_F4_Producto[i].Codigo.toString());
				$('#txtDescripcion_' + idControlProducto).text(Datos_F4_Producto[i].Descripcion.toString());
				$('#txtCantidad_' + idControlProducto).val(1);
				$('#txtValorUnitario_' + idControlProducto).val(Datos_F4_Producto[i].Precio);
				$('#txtCantidad_' + idControlProducto).focus();
				ProductoExiste = true;
				break;
			}
		}

		if (ProductoExiste == false) {
			$('#txtDescripcion_' + idControlProducto).text("");
			$('#txtProducto_' + idControlProducto).focus();
			DevExpress.ui.notify("Producto No Existe", 'error', 3000);
		}
	}

});


//Tecla Enter Producto
function ValidarCodigo(data) {
	var Producto = $('#' + data).val();
	if (Producto != undefined && Producto != "") {
		Obtener_F4_Prodcuto(Producto);
	}
}


//Tecla Enter Transacciones
function TeclaEnterTransacciones() {

	angular.element('#DocumentosGestionController').scope().TeclaEnterTransaccionesCtrl(txt_hgi_Transaccion);
}


//Tecla Enter Transacciones
function TeclaEnterTerceros() {

	angular.element('#DocumentosGestionController').scope().TeclaEnterTercerosCtrl(txt_hgi_txtTercero);
}



//Carga nuevo Producto
function cargarDocumentos(data) {
	consecutivoProducto = 0;
	if (data != "") {
		data.forEach(function (d) {
			Documentos = d;
			AlmacenDocumentos.push([{ type: "insert", data: Documentos }]);
		});
	}
}


//Guardar Detalle fuera del controlador
function GuardarDetalle(Index, consecutivo) {
	if (event.keyCode == 13) {
		if (Index == Indice) {

			detalle = {
				"IntTransaccion": txt_hgi_Transaccion,
				"IntDocumento": txt_hgi_Documento,
				"StrProducto": $('#txtProducto_' + consecutivo).val(),
				"IntCantidad": $('#txtCantidad_' + consecutivo).val(),
				"IntValorUnitario": $('#txtValorUnitario_' + consecutivo).val(),
				"IdSeguridad": $('#txtIdSeguridad_' + consecutivo).val(),
				"IntPorDescuento": $('#txtPDes_' + consecutivo).val(),
				"IntValorDescuento": $('#txtVDes_' + consecutivo).val(),
			}
			angular.element('#DocumentosGestionController').scope().GuardarDetalleDocumentoCtrl(detalle);
		}
	}
}



//Funcion para abrir ventana modal de productos con F4
function AbrirModalProductos(control) {
	//Asignamos el nombre del control que esta solicitando la busqueda del producto
	idControlProducto = control;

	if (event.keyCode == "115") {
		setTimeout(function () {
			$('#gridF4Productos :input:first').focus();
		}, 1000);

		//Obtener_F4_Prodcuto(0);
		abrirModal("modal_F4_Productos");
		//Envio el foco al filtro de busqueda
		$('#txtFiltroCodigo_F4Producto').val("");
		var txtconId = $('#txtFiltroCodigo_F4Producto');
		if (txtconId.length == 0) {
			$('#gridF4Productos :input:first').attr('id', 'txtFiltroCodigo_F4Producto');
		}


		$('#txtFiltroCodigo_F4Producto').keydown(function (event) {
			if (event.keyCode == 40) {
				$('#gridF4Productos tr:eq(2)').focus();
			}
		});

		$('#gridF4Productos').dxDataGrid({ focusedRowIndex: 0 });

		try {
			$('#txtFiltroCodigo_F4Producto').focus();
		} catch (e) {

		}
	}
}

