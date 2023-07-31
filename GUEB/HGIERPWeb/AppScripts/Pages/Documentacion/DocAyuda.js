app.controller('DocAyudaController', function DocAyudaController($scope, $rootScope, $location) {

	$('#lbltituloPagina').text("Documentación de Happgi");
	$('#lblRutaPagina').text("Documentación de Happgi");

	const Documentacion = [
	    {
		    ID: 1,
		    Descripcion: 'Guía Cambio Correo Recepción Documentos Electrónicos',
		    Archivo: 'https://mi.happgi.com/Manuales/Guía_Cambio_Correo_Recepción_Documentos_Electrónicos.pdf',
	    },
	    {
		    ID: 2,
		    Descripcion: 'Manual de registro y habilitación para Documento Soporte',
		    Archivo: 'https://mi.happgi.com/Manuales/Registro_Habilitación_Documento_Soporte.pdf',
	    },
	    {
		    ID: 3,
		    Descripcion: 'Guía de implementación Radian',
		    Archivo: 'https://mi.happgi.com/Manuales/Guía_implementación_Radian.pdf',
	    },
	    {
		    ID: 4,
		    Descripcion: 'Formato de Importación Toma Fisica',
		    Archivo: 'https://mi.happgi.com/EstructuraArchivos/TblFisico.xlsx',
	    },
	    {
		    ID: 5,
		    Descripcion: 'Guia de Habilitación Facturador Electrónico validación previa - HGIdocs',
		    Archivo: 'https://mi.happgi.com/Manuales/Guia_de_Habilitación_Facturador_Electrónico_validación_previa_HGIdocs.pdf',
	    },
        {
		    ID: 6,
		    Descripcion: 'Guia de Habilitación Nómina Electrónica validación previa - HGIdocs',
		    Archivo: 'https://mi.happgi.com/Manuales/guia-habilitacion-nomina-electronica-validacion-previa-hgidocs.pdf',
        },
		{
			ID: 7,
			Descripcion: 'Manual de Cambios Happgi',
			Archivo: 'https://mi.happgi.com/Manuales/Manual_de_Cambios_Happgi.pdf',
		},
        {
			ID: 8,
			Descripcion: 'Manual de Reducción de la jornada laboral',
			Archivo: 'https://mi.happgi.com/Manuales/REDUCCION_JORNADA_LABORAL.pdf',
		},
	];

    // Grid Documentación de Happgi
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
				    $('<div> <a target="_blank" class="icon-file-pdf" href="' + options.value + '"></a>')
				      .appendTo(container);
			    },
		    },
		],
	});
});