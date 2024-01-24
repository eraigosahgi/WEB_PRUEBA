// Instanciar variables globales
var editor;
let estadosOpcionesMenu = [
    {
        Codigo: 0,
        Descripcion: 'Ninguno',
    },
    {
        Codigo: 1,
        Descripcion: 'Nuevo',
    },
    {
        Codigo: 2,
        Descripcion: 'Actualización',
    },
];

// Controlador Documentación
app.controller('DocumentacionController', function DocumentacionController($scope, $rootScope, $location) {

	$(() => {
		$('#gridDocumentacion').dxDataGrid({
			dataSource: DevExpress.data.AspNet.createStore({
				key: 'IdOpcion',
				loadUrl: sessionStorage.getItem("RutaServicios") + '/Api/DocumentacionApi/Consultar',
				insertUrl: sessionStorage.getItem("RutaServicios") + '/Api/DocumentacionApi/Insertar',
				updateUrl: sessionStorage.getItem("RutaServicios") + '/Api/DocumentacionApi/Actualizar',
				deleteUrl: sessionStorage.getItem("RutaServicios") + '/Api/DocumentacionApi/Eliminar',
				onBeforeSend(method, ajaxOptions) {
					ajaxOptions.headers = { 'Authorization': 'Bearer ' + sessionStorage.getItem("Token") }
				}
			}),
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
				pageSize: 15
			},
			pager: {
				showPageSizeSelector: true,
				allowedPageSizes: [40, 80, 200],
				showInfo: true
			},
            showBorders: true,
			editing: {
				refreshMode: 'reshape',
				mode: 'popup',
				allowAdding: true,
				allowUpdating: true,
				allowDeleting: true,
				popup: {
					title: 'ENLACE DE AYUDA',
					showTitle: true,
					width: 850,
					height: 'auto',
				},
				useIcons: true,
				"texts": {
					addRow: "Agregar ayuda",
					cancelAllChanges: "Descartar cambios",
					cancelRowChanges: "Cancelar",
					confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
					deleteRow: "Eliminar",
					editRow: "Editar",
					saveAllChanges: "Guardar cambios",
					saveRowChanges: "Guardar",
					undeleteRow: "Recuperar",
					validationCancelChanges: "Cancelar cambios"
				},
				form: {
				    labelLocation: 'left',
				    labelMode: 'floating',
					items: [
                        {
						    itemType: 'group',
						    colCount: 2,
						    colSpan: 2,
						    caption: 'Opción del menú',
						    items: [
                                {
                                    dataField: 'IdOpcion',
                                    caption: 'ID',
                                    isRequired: true
                                },
                                {
                                    dataField: 'Descripcion',
                                    caption: 'Descripción',
                                    isRequired: true
                                },
							    //{
							    //	dataField: 'StrAyuda',
							    //	caption: 'Texto de Ayuda',
							    //	editorType: 'dxHtmlEditor',
							    //	colSpan: 2,
							    //	editorOptions: {									
							    //		height: 300,
							    //		encodeHtml: true,
							    //		//readOnly: true, 
							    //		elementAttr: {
							    //			id: "htmlEditorHGI",
							    //			//class: "html-editor"
							    //		},
							    //		//className: 'html-editor',
							    //		//imageUpload: {
							    //		//    tabs: ['file', 'url'],
							    //		//    fileUploadMode: 'base64',
							    //		//},
							    //		//valueType: "html",
							    //		//variables: {
							    //		//    //dataSource: Edit,
							    //		//    escapeChar: ["{", "}"]
							    //		//},
							    //		toolbar: {																				
							    //			multiline: false,
							    //			items: [
							    //			  'undo', 'redo', 'separator',
							    //			  {
							    //			  	name: 'size',
							    //			  	acceptedValues: ['8pt', '10pt', '12pt', '14pt', '18pt', '24pt', '36pt'],
							    //			  },
							    //			  {
							    //			  	name: 'font',
							    //			  	acceptedValues: ['Arial', 'Courier New', 'Georgia', 'Impact', 'Lucida Console', 'Tahoma', 'Times New Roman', 'Verdana'],
							    //			  },
							    //			  'separator', 'bold', 'italic', 'strike', 'underline', 'separator',
							    //			  'alignLeft', 'alignCenter', 'alignRight', 'alignJustify', 'separator',
							    //			  'orderedList', 'bulletList', 'separator',
							    //			  {
							    //			  	name: 'header',
							    //			  	acceptedValues: [false, 1, 2, 3, 4, 5],
							    //			  }, 'separator',
							    //			  'color', 'background', 'separator',
							    //			  'link', 'image', 'separator',
							    //			  'clear', 'codeBlock', 'blockquote', 'separator',
							    //			  'insertTable', 'deleteTable',
							    //			  'insertRowAbove', 'insertRowBelow', 'deleteRow',
							    //			  'insertColumnLeft', 'insertColumnRight', 'deleteColumn',
							    //			],
							    //		},
							    //		mediaResizing: {
							    //			enabled: true,
							    //		},
							    //	},
							    //}
						    ],
                        },
                        {
                            itemType: 'group',
                            colCount: 2,
                            colSpan: 2,
                            caption: 'Happgi',
                            items: [
                                {
                                    dataField: 'StrAyuda',
                                    caption: 'Link de ayuda Happgi',
                                },
                                {
                                    dataField: 'IntEstadoAyuda',
                                    caption: 'Estado',
                                },
                            ]
                        },
                        {
						    itemType: 'group',
						    colCount: 2,
						    colSpan: 2,
						    caption: 'ERP Web',
						    items: [
                                {
                                    dataField: 'StrAyudaHGI',
                                    caption: 'Link de ayuda',
                                },
                                {
                                    dataField: 'IntEstadoAyudaHGI',
                                    caption: 'Estado',
                                },
						    ]
                        },
					],
				},
			},
			columns: [
				{
					dataField: 'IdOpcion',
					caption: 'ID',
					dataType: 'number',
					alignment: 'left',
				},
				{
					dataField: 'Descripcion',
					caption: 'Descripción',
					dataType: 'string',
				},
				{
				    dataField: 'StrAyuda',
				    caption: 'Link de ayuda Happgi',
					dataType: 'string',
					//editorType: 'dxHtmlEditor',
					visible: true,
				},
				{
				    dataField: 'IntEstadoAyuda',
				    caption: 'Estado',
				    value: 0,
				    width: 150,
					lookup: {
					    dataSource: estadosOpcionesMenu,
					    valueExpr: 'Codigo',
					    displayExpr: 'Descripcion',
					},
				},
                {
                    dataField: 'StrAyudaHGI',
                    caption: 'Link de ayuda ERP Web',
					dataType: 'string',
					//editorType: 'dxHtmlEditor',
					visible: true,
				},
                {
                    dataField: 'IntEstadoAyudaHGI',
                    caption: 'Estado',
                    value: 0,
                    width: 150,
                    lookup: {
                        dataSource: estadosOpcionesMenu,
                        valueExpr: 'Codigo',
                        displayExpr: 'Descripcion',
                    },
                },
			],
		});
	});
});