
function printDiv(nombreDiv) {
    var contenido = document.getElementById(nombreDiv).innerHTML;
    var contenidoOriginal = document.body.innerHTML;
    document.body.innerHTML = contenido;
    window.print();
    document.body.innerHTML = contenidoOriginal;
}


//var win = window.open('', 'PrintWindow');
//win.document.write('<iframe style="width:100%; height:100%" id="factura_electronica" src="https://fileshab.hgidocs.co/facturaelectronica/eb821fbe-02ba-4cfc-a7a9-248711513591/FacturaEDian/fv081102143802824SETP990009422.pdf"></iframe>');

//setTimeout(function () {
//    win.document.close();
//    win.focus();
//    win.print();
//    win.close();
//}, 1000);


//// Abrir una nueva ventana o pestaña con el PDF
//var ventanaPDF = window.open('https://fileshab.hgidocs.co/facturaelectronica/eb821fbe-02ba-4cfc-a7a9-248711513591/FacturaEDian/fv081102143802824SETP990009422.pdf', '_blank');

//// Esperar a que la ventana del PDF esté completamente cargada
//ventanaPDF.onload = function () {
//    // Imprimir el PDF
//    ventanaPDF.print();
//};



//var printWindow = window.open('https://fileshab.hgidocs.co/facturaelectronica/eb821fbe-02ba-4cfc-a7a9-248711513591/FacturaEDian/fv081102143802824SETP990009422.pdf','_target');

//printWindow.print();
//setTimeout(function () {
   
//}, 500);
////Close window once print is finished
////printWindow.onafterprint = function () {
////    printWindow.close()
////};


var dataGrid;

var seleccion;
var indexSeleccionado = 0;
var IdSeleccionado;


const filter = [
  ['Product_Current_Inventory', '<>', 0],
  'or',
  [
    ['Product_Name', 'contains', 'HD'],
    'and',
    ['Product_Cost', '<', 200],
  ],
];

const fields = [
  {
  	caption: 'ID',
  	width: 50,
  	dataField: 'Product_ID',
  	dataType: 'number',
  }, {
  	dataField: 'Product_Name',
  	dataType: 'string',
  }, {
  	caption: 'Cost',
  	dataField: 'Product_Cost',
  	dataType: 'number',
  	format: 'currency',
  }, {
  	dataField: 'Product_Sale_Price',
  	caption: 'Sale Price',
  	dataType: 'number',
  	format: 'currency',
  }, {
  	dataField: 'Product_Retail_Price',
  	caption: 'Retail Price',
  	dataType: 'number',
  	format: 'currency',
  }, {
  	dataField: 'Product_Current_Inventory',
  	dataType: 'number',
  	caption: 'Inventory',
  },
];


const TAB_SIZE = 4;





Lista_Campo_Orden = [
{
	Campo: "Codigo",
	ID: "Codigo",
}, {
	Campo: "Descripcion",
	ID: "Descripcion",
}]




data_campos = [
{
	TieneMaestro: false,
	Muestra: false,
	Campo: "",
	Texto: "",
	ID: 1,
	Sp: false,
	Repite: false,
	Alto: "30",
	Borde: 0,
	OrdenC: "Codigo",
	OrdenAsc: false
},
{
	TieneMaestro: false,
	Muestra: false,
	Campo: "",
	Texto: "",
	ID: 2,
	Sp: false,
	Repite: false,
	Alto: "15",
	Borde: 0,
	OrdenC: "Codigo",
	OrdenAsc: false
}, {
	TieneMaestro: false,
	Muestra: false,
	Campo: "",
	Texto: "",
	ID: 3,
	Sp: false,
	Repite: false,
	Alto: "15",
	Borde: 0,
	OrdenC: "Codigo",
	OrdenAsc: false
}, {
	TieneMaestro: false,
	Muestra: false,
	Campo: "",
	Texto: "",
	ID: 4,
	Sp: false,
	Repite: false,
	Alto: "15",
	Borde: 0,
	OrdenC: "Codigo",
	OrdenAsc: false
}, {
	TieneMaestro: false,
	Muestra: false,
	Campo: "",
	Texto: "",
	ID: 5,
	Sp: false,
	Repite: false,
	Alto: "15",
	Borde: 0,
	OrdenC: "Codigo",
	OrdenAsc: false
}, {
	TieneMaestro: false,
	Muestra: false,
	Campo: "",
	Texto: "",
	ID: 6,
	Sp: false,
	Repite: false,
	Alto: "15",
	Borde: 0,
	OrdenC: "Codigo",
	OrdenAsc: false
}, {
	TieneMaestro: false,
	Muestra: false,
	Campo: "",
	Texto: "",
	ID: 7,
	Sp: false,
	Repite: false,
	Alto: "15",
	Borde: 0,
	OrdenC: "Codigo",
	OrdenAsc: false
}
];


//0 Ninguno, 1 Izquierda, 2 Arriba, 4 Derecha, 8 Abajo, 15 todo, 14 Izquieda-Derecha, 28 Arriba-Abajo, 29 Izquieda-Derecha-Arriba</param>
var data_bordes = [
	{ ID: 0, Descripcion: "Ninguno", icon: "" },
    { ID: 2, Descripcion: "Arriba", icon: "" },
    { ID: 8, Descripcion: "Abajo", icon: "" },
    { ID: 28, Descripcion: "Arriba-Abajo", icon: "" },
    { ID: 15, Descripcion: "Todo", icon: "" },
	{ ID: 1, Descripcion: "Izquierda", icon: "" },
	{ ID: 4, Descripcion: "Derecha", icon: "" },
	{ ID: 14, Descripcion: "Izquierda-Derecha", icon: "" },
	{ ID: 29, Descripcion: "Izquieda-Derecha-Arriba", icon: "" },
];


var data_informes = [
    { ID: 1, Descripcion: "Documentos" },
    //{ ID: 2, Descripcion: "DocumentosT" },
    //{ ID: 3, Descripcion: "Detalle" },
    //{ ID: 4, Descripcion: "DetalleT" }
];



var Lista_Orden_AZ = [
    { ID: false, Descripcion: "A-Z" },
    { ID: true, Descripcion: "Z-A" }
];


function TeclaEnterInformeDocumentos_1() {

	angular.element('#DemoController').scope().TeclaEnterInformeDocumentos_1Ctrl(txt_hgi_Lista_Filtro_1);
}

function TeclaEnterInformeDocumentos_2() {

	angular.element('#DemoController').scope().TeclaEnterInformeDocumentos_2Ctrl(txt_hgi_Lista_Filtro_2);
}
function TeclaEnterInformeDocumentos_3() {

	angular.element('#DemoController').scope().TeclaEnterInformeDocumentos_3Ctrl(txt_hgi_Lista_Filtro_3);
}
function TeclaEnterInformeDocumentos_4() {

	angular.element('#DemoController').scope().TeclaEnterInformeDocumentos_4Ctrl(txt_hgi_Lista_Filtro_4);
}
function TeclaEnterInformeDocumentos_5() {

	angular.element('#DemoController').scope().TeclaEnterInformeDocumentos_5Ctrl(txt_hgi_Lista_Filtro_5);
}
function TeclaEnterInformeDocumentos_6() {

	angular.element('#DemoController').scope().TeclaEnterInformeDocumentos_6Ctrl(txt_hgi_Lista_Filtro_6);
}
function TeclaEnterInformeDocumentos_7() {

	angular.element('#DemoController').scope().TeclaEnterInformeDocumentos_7Ctrl(txt_hgi_Lista_Filtro_7);
}

function TeclaEnter_1Ctrl(valor) {
	console.log(valor);
	dataGrid._options.dataSource[0].Texto = valor;
	setTimeout(function (e) {
		$('#txtCampo_2').focus();
	}, 1000);
}
function TeclaEnter_2Ctrl(valor) {
	dataGrid._options.dataSource[1].Texto = valor;
	setTimeout(function (e) {
		$('#txtCampo_3').focus();
	}, 1000);
}
function TeclaEnter_3Ctrl(valor) {
	dataGrid._options.dataSource[2].Texto = valor;
	setTimeout(function (e) {
		$('#txtCampo_4').focus();
	}, 1000);
}
function TeclaEnter_4Ctrl(valor) {
	dataGrid._options.dataSource[3].Texto = valor;
	setTimeout(function (e) {
		$('#txtCampo_5').focus();
	}, 1000);
}
function TeclaEnter_5Ctrl(valor) {
	dataGrid._options.dataSource[4].Texto = valor;
	setTimeout(function (e) {
		$('#txtCampo_6').focus();
	}, 1000);
}
function TeclaEnter_6Ctrl(valor) {
	dataGrid._options.dataSource[5].Texto = valor;
	setTimeout(function (e) {
		$('#txtCampo_7').focus();
	}, 1000);
}
function TeclaEnter_7Ctrl(valor) {
	dataGrid._options.dataSource[6].Texto = valor;
}