


app.controller('DocumentacionController', function DocumentacionController($scope, $rootScope, $location) {

	$('#lbltituloPagina').text("Documentación de happgi");
	$('#lblRutaPagina').text("happgi");


	$(() => {
		$('#gridContainer').dxDataGrid({
			dataSource: DevExpress.data.AspNet.createStore({
				key: 'IdMenu',
				loadUrl: sessionStorage.getItem("RutaServicios") + '/Api/DocumentacionApi/Consultar',
				insertUrl: sessionStorage.getItem("RutaServicios") + '/Api/DocumentacionApi/Insertar',
				updateUrl: sessionStorage.getItem("RutaServicios") + '/Api/DocumentacionApi/Actualizar',
				onBeforeSend(method, ajaxOptions) {
					ajaxOptions.headers = { 'Authorization': 'Bearer ' + sessionStorage.getItem("Token") }

				}
			}),
			//	loadUrl: '/Diccionario/DiccionarioAyuda.json',
			//	insertUrl: '/Api/Documentacion/Insertar',
			//	updateUrl: '/Api/Documentacion/Actualizar',
			//	onBeforeSend(method, ajaxOptions) {
			//		ajaxOptions.xhrFields = { withCredentials: true };
			//	},
			//}),		
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			//focusedRowEnabled: true,			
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
			editing: {
				refreshMode: 'reshape',
				mode: 'popup',
				allowAdding: true,
				allowUpdating: true,
				//allowDeleting: true,
				popup: {
					title: 'Documentar',
					showTitle: true,
					width: 700,
					height: 525,
				},
				useIcons: true,
				"texts": {
					addRow: "Agregar una fila",
					cancelAllChanges: "Descartar cambios",
					cancelRowChanges: "Cancelar",
					confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
					deleteRow: "Eliminar",
					editRow: "Editar",
					saveAllChanges: "Salvar cambios",
					saveRowChanges: "Salvar",
					undeleteRow: "Recuperar",
					validationCancelChanges: "Cancelar cambios"

				},
				form: {
					items: [{
						itemType: 'group',
						colCount: 2,
						colSpan: 2,
						items: ['IdMenu', 'Descripcion', {
							dataField: 'Ayuda',
							editorType: 'dxTextArea',
							colSpan: 2,
							editorOptions: {
								height: 100,
							},
						}],
					}, {
						itemType: 'group',
						colCount: 1,
						colSpan: 2,
						caption: 'Documentación Externa',
						items: ['TextoLink', 'Link', 'Nuevo'],
					}],
				},
			},
			columns: ['IdMenu', 'Descripcion', 'Ayuda', 'Link', 'TextoLink', 'Nuevo'],
			showBorders: true,

		});
	});

});