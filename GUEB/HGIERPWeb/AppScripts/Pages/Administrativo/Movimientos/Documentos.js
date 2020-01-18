

//variables globales del documento
var idControlProducto = "";
var Datos_F4_Producto = [];
var consecutivoProducto = 0;


var Indice = 3;
var documento_productos = [];

documento_productos = [{
	"IdProducto": "0",
	"StrProducto": "Prueba 1",
	"Cantidad": 0,
	"VrUnitario": 0,
	"VrTotal": 0,
	"VrIva": 0
}
];
var AlmacenDocumentos = new DevExpress.data.ArrayStore({
	key: "IdProducto",
	data: documento_productos
});




app.controller('DocumentosGestionController', function DocumentosGestionController($scope, $rootScope, $location, SrvComboTabla) {

	$('#lbltituloPagina').text("Documentos");
	$('#lblRutaPagina').text("Documentos");


	var fecha_documento = new Date();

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
			}, 1000);
		});

	//Documento
	$("#txtDocumento").dxTextBox({
		value: "",
		tabIndex: 0
	});

	//Tercero
	SrvComboTabla.ObtenerFiltro({		
		Nombre: 'txtTercero',
		urlapi: '/api/Terceros/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 1,
		LargoCodigo: 4,
		LargoTexto: 8
	}
	).then(function (Datos) {
		$scope.txtTercero = Datos;
	});

	//Documento Referencia
	$("#txtDocumento2").dxTextBox({
		value: "",
		tabIndex: 2
	});

	//Transaccion referencia
	SrvComboTabla.ObtenerFiltro(
	{
		Nombre: 'TxtTransaccionRef',
		urlapi: '/api/Unidades/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 0,
		LargoCodigo: 12,
		LargoTexto: 0,
		Ocultar_Lista: true
	}
		).then(function (Datos) {
			$scope.CboTransaccionRef = Datos;
		});




	//Detalle documento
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
			dataField: "Producto",
			width: "20%",
			allowFiltering: false,
			allowSorting: false,
			cellTemplate: function (container, options) {
				Indice++;
				consecutivoProducto++;
				$('<div style=\"width: 100%">')
					.append($('<input class="form-control dx-Next ng-pristine ng-untouched ng-valid ng-empty" onkeydown="AbrirModalProductos(' + consecutivoProducto + ')"   tabindex="' + Indice + '" style=\"width: 100%" id=txtProducto_' + consecutivoProducto + '  onchange=ValidarCodigo("#txtName_' + options.data.IdProducto + '"); value=' + options.data.IdProducto + '>'))
					.appendTo(container);
			},


		}, {
			dataField: "Descripción",
			width: "30%",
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
					.append($('<input class="form-control  dx-Next  ng-pristine ng-untouched ng-valid ng-empty" id="txtCantidad_' + consecutivoProducto + '" tabindex="' + Indice + '" style=\"width: 100%" onchange=console.log("Prueba") onkeydown=Cerrar("' + Indice + '") value="">'))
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
					.append($('<input class="form-control  dx-Next ng-pristine ng-untouched ng-valid ng-empty" tabindex="' + Indice + '" style=\"width: 100%" onchange=console.log("Prueba") onkeydown=Cerrar("' + Indice + '") value="">'))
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
			dataField: "Vr Iva",
			width: "20%",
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


	//Campos de totales
	$("#txtFecha").dxDateBox({
		value: fecha_documento,
		dataType: "date",
		displayFormat: "yyyy-MM-dd",
		tabIndex: 3
	});

	$("#txtTotal1").dxTextBox({
		readOnly: true
		, value: "0.00"
	});

	$("#txtTotal2").dxTextBox({
		readOnly: true
		, value: "0.00"
	});
	$("#txtTotal3").dxTextBox({
		readOnly: true
		, value: "0.00"
	});
	$("#txtTotal4").dxTextBox({
		readOnly: true
		, value: "0.00"
	});
	$("#txtTotal5").dxTextBox({
		readOnly: true
		, value: "0.00"
	});
	$("#txtTotal6").dxTextBox({
		readOnly: true
		, value: "0.00"
	});
	//Campos de totales


	//Panel de botones
	$("#BtnGuardar").dxButton({
		//icon: "check",
		type: "success",
		text: "Guardar",
		onClick: function (e) {
			DevExpress.ui.notify("Guardar");
		}
	});




	$scope.TeclaEnterTransaccionesCtrl = function (data) {
		//Aqui se debe colocar logica de tecla enter transacción
		$("#txtDocumento").dxTextBox({ value: data });
	}

});

//Controlador de Productos
app.controller('F4ProductosController', function F4ProductosController($scope, $rootScope, $location, SrvUnidades) {
	SrvUnidades.ObtenerSinPermiso().then(function (data) {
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
				//if (Agregar) {
				//	$("#BtnAgregar").dxButton({
				//		icon: "plus",
				//		onClick: function (e) {
				//			abrirModal('modal_Unidades');
				//			$rootScope.nuevaUnidad();
				//		}
				//	});
				//}
			},
			onKeyDown: function(data) { 
				if (data.event.originalEvent.key=='Enter'){  
					Obtener_F4_Prodcuto(CodigoProductoGlobal);
					cerrarModal('modal_F4_Productos');
					$('#txtCantidad_' + idControlProducto).focus();
				}        
			}
			,onFocusedRowChanged: function (e) {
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
			}]
		});
	});

	//Proceso que gestiona el producto seleccionado
	Obtener_F4_Prodcuto = function (Codigo) {
		fLen = Datos_F4_Producto.length;
		for (i = 0; i < fLen; i++) {
			if (Datos_F4_Producto[i].Codigo == Codigo) {
				$('#txtProducto_' + idControlProducto).val(Datos_F4_Producto[i].Codigo.toString());
				$('#txtDescripcion_' + idControlProducto).text(Datos_F4_Producto[i].Descripcion.toString());
				$('#txtCantidad_' + idControlProducto).focus();
				break;
			}
		}

	};




});








//Tecla Enter Transacciones
function TeclaEnterTransacciones() {

	angular.element('#DocumentosGestionController').scope().TeclaEnterTransaccionesCtrl(txt_hgi_Transaccion);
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


function ValidarCodigo(data) {
	alert($(data).val());
}





function Cerrar(Index) {
	if (event.keyCode == 13) {
		if (Index == Indice) {
			var data = [{
				"IdProducto": "",
				"StrProducto": "",
				"Cantidad": 1,
				"VrUnitario": 10.000,
				"VrTotal": 50.000,
				"VrIva": "19%"
			}]
			Indice = 4;
			cargarDocumentos(data);
			setTimeout(function () {
				$('.dx-Grid-Next:eq(' + Index + ')').focus()
			}
				, 2000);

		}

	}
}



//Funcion para abrir ventana modal de productos con F4
function AbrirModalProductos(control) {
	//Asignamos el nombre del control que esta solicitando la busqueda del producto
	idControlProducto = control;

	if (event.keyCode == "115") {
		//Obtener_F4_Prodcuto(0);
		abrirModal("modal_F4_Productos");
		//Envio el foco al filtro de busqueda
		$('#gridF4Productos :input:first').focus();
		$('#gridF4Productos :input:first').attr('id', 'txtFiltroCodigo_F4Producto'); $('#txtFiltroCodigo_F4Producto').keydown(function (event) {
			if (event.keyCode == 40) {
				$('#gridF4Productos tr:eq(2)').focus();				
			}
		}); $('#gridF4Productos').dxDataGrid({ focusedRowIndex: 0 });
	}
}

