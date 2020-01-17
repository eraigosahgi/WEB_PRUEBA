
var Indice = 4;
var employees = [];

employees = [{
	"ID": 1,
	"FirstName": "Harina",
}, {
	"ID": 20,
	"FirstName": "Reloj",
}
,
{
	"ID": 4,
	"FirstName": "Telefono",
},
{
	"ID": 5,
	"FirstName": "Computador",
}

];
var AlmacenDocumentos = new DevExpress.data.ArrayStore({
	key: "ID",
	data: employees
});

app.controller('DocumentosGestionController', function DocumentosGestionController($scope, $rootScope, $location, SrvComboTabla) {

	$('#lbltituloPagina').text("Documentos");
	$('#lblRutaPagina').text("Documentos");


	SrvComboTabla.ObtenerFiltro(
	{
		Titulo: 'Transacciones',
		Nombre: 'Unidades',
		urlapi: '/api/Unidades/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 0,
		LargoCodigo: 3,
		LargoTexto: 9
	}
		).then(function (Datos) {
			$scope.CboUnidades = Datos;
			setTimeout(function () {
				$("#txt_filtro_Unidades").focus();
			}, 1000);
		});

	$("#txtDocumento").dxTextBox({
		value: "",
		tabIndex: 1
	});





	SrvComboTabla.ObtenerFiltro(
{
	Titulo: '',
	Nombre: 'txtTercero',
	urlapi: '/api/Unidades/Consultar?valida_permiso=false',
	ValidarVacio: true,
	index: 2,
	LargoCodigo: 3,
	LargoTexto: 9
}
	).then(function (Datos) {
		$scope.txtTercero = Datos;		
	});

	$("#txtDocumento2").dxTextBox({
		value: "",
		tabIndex: 3
	});

	$("#txtDocumento3").dxDateBox({
		type: "date",		
		tabIndex: 4
	});




	$("#txtTotal1").dxTextBox({
		disabled: true
		,value: "0.00"
	});

	$("#txtTotal2").dxTextBox({
		disabled: true
		, value: "0.00"
	});
	$("#txtTotal3").dxTextBox({
		disabled: true
		, value: "0.00"
	});
	$("#txtTotal4").dxTextBox({
		disabled: true
		, value: "0.00"
	});
	$("#txtTotal5").dxTextBox({
		disabled: true
		, value: "0.00"
	});
	$("#txtTotal6").dxTextBox({
		disabled: true
		, value: "0.00"
	});
	


	$("#gridDocumentos").dxDataGrid({
		dataSource: {
			store: AlmacenDocumentos,
			reshapeOnPush: true
		},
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
				$('<div style=\"width: 100%">')
					.append($('<input class="form-control dx-Next ng-pristine ng-untouched ng-valid ng-empty"  tabindex="' + Indice + '" style=\"width: 100%" name=txtName_' + options.data.ID + '  onchange=obtener(); value=' + options.data.ID + '>'))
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
					.append($('<input disabled class="form-control ng-pristine ng-untouched ng-valid ng-empty"  style=\"width: 100%" onchange=console.log("Prueba")  onkeydown=Obtenerrr()    value=' + options.data.FirstName + '>'))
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
					.append($('<input class="form-control  dx-Next  ng-pristine ng-untouched ng-valid ng-empty" tabindex="' + Indice + '" style=\"width: 100%" onchange=console.log("Prueba") onkeydown=Cerrar("' + Indice + '") value="">'))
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
				$('<div style=\"width:100%"\">')
					.append($('<input disabled class="form-control  ng-pristine ng-untouched ng-valid ng-empty"  style=\"width: 100%" onchange=console.log("Prueba") onkeydown=Cerrar("' + Indice + '") value="">'))
					.appendTo(container);
			},


		},
		{
			dataField: "Vr Iva",
			width: "20%",
			allowFiltering: false,
			allowSorting: false,
			cellTemplate: function (container, options) {				
				$('<div style=\"width:100%"\">')
					.append($('<input disabled class="form-control ng-pristine ng-untouched ng-valid ng-empty"  style=\"width: 100%" onchange=console.log("Prueba") onkeydown=Cerrar("' + Indice + '") value="">'))
					.appendTo(container);
			},


		},


	]
	});

});



function cargarDocumentos(data) {
	if (data != "") {
		data.forEach(function (d) {
			Documentos = d;
			AlmacenDocumentos.push([{ type: "insert", data: Documentos }]);
		});
	}
}

function Obtenerrr() {
	if (event.keyCode == 115) {
		Click_Hgi_Facturador();
	}
}

function Cerrar(Index) {

	if (event.keyCode == 13) {
		if (Index == Indice) {
			var data = [{
				"ID": 0,
				"FirstName": "",
			}]
			Indice = 5;
			cargarDocumentos(data);
			setTimeout(function () {
				$('.dx-Grid-Next:eq(' + Index + ')').focus()
			}
				, 2000);

		}

	}
}
