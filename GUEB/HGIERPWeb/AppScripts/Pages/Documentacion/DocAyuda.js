app.controller('DocAyudaController', function DocAyudaController($scope, $rootScope, $location) {

	$('#lbltituloPagina').text("Documentación de happgi");
	$('#lblRutaPagina').text("happgi");




	const Documentacion = [
	{
		ID: 1,
		Descripcion: 'Guía Cambio Correo Recepción Documentos Electrónicos.pdf',
		Archivo: 'https://mi.happgi.com/Manuales/Guía_Cambio_Correo_Recepción_Documentos_Electrónicos.pdf',
	},
	//{
	//	ID: 2,
	//	Descripcion: 'Guía implementación Radian.pdf',
	//	Archivo: 'https://mi.happgi.com/Manuales/ManualUsuarioHappgiAdministracion.pdf',
	//},
	];


	$('#gridDocAyudaContainer').dxDataGrid({
		dataSource: Documentacion,
		rowAlternationEnabled: true,
		showBorders: true,
		keyExpr: 'ID',
		showBorders: true,
		columns: [
		{
			dataField: 'Descripcion',
			caption: 'Descripción',

		},
		{
			dataField: 'Archivo',
			width: 100,
			alignment: 'center',
			allowFiltering: false,
			allowSorting: false,
			cellTemplate(container, options) {
				$('<div> <a style="margin-left:5%;" target="_blank" class="icon-file-pdf" href="' + options.value + '"></a>')
				  .appendTo(container);
			},
		},

		],
	});
});