app.controller('DocumentacionController', function DocumentacionController($scope, $rootScope, $location) {

    $('#lbltituloPagina').text("Documentación de Happgi");
	$('#lblRutaPagina').text("Happgi");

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
					width: 850,
					height: 625,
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
					items: [{
						itemType: 'group',
						colCount: 2,
						colSpan: 2,
						items: [
                            'IdMenu',
                            'Descripcion',
                            {
                                dataField: 'Ayuda',
                                //caption: 'Texto de ayuda',
							    editorType: 'dxHtmlEditor',
							    colSpan: 2,
							    editorOptions: {
							        height: 300,
							        encodeHtml: true,
							        //readOnly: true, 
							        elementAttr: {
							            id: "htmlEditor",
							            //class: "html-editor"
							        },
							        //className: 'html-editor',
							        //imageUpload: {
							        //    tabs: ['file', 'url'],
							        //    fileUploadMode: 'base64',
							        //},
							        //valueType: "html",
							        //variables: {
							        //    //dataSource: Edit,
							        //    escapeChar: ["{", "}"]
							        //},
							        //value: markup,
							        toolbar: {
							            items: [
                                          'undo', 'redo', 'separator',
                                          {
                                              name: 'size',
                                              acceptedValues: ['8pt', '10pt', '12pt', '14pt', '18pt', '24pt', '36pt'],
                                          },
                                          {
                                              name: 'font',
                                              acceptedValues: ['Arial', 'Courier New', 'Georgia', 'Impact', 'Lucida Console', 'Tahoma', 'Times New Roman', 'Verdana'],
                                          },
                                          'separator', 'bold', 'italic', 'strike', 'underline', 'separator', 'alignLeft', 'alignCenter', 'alignRight', 'alignJustify', 'separator',
                                          'orderedList', 'bulletList', 'separator',
                                          {
                                              name: 'header',
                                              acceptedValues: [false, 1, 2, 3, 4, 5],
                                          },
                                          'separator', 'color', 'background', 'separator', 'link', 'image', 'separator', 'clear', 'codeBlock', 'blockquote', 'separator',
                                          'insertTable', 'deleteTable', 'insertRowAbove', 'insertRowBelow', 'deleteRow', 'insertColumnLeft', 'insertColumnRight', 'deleteColumn',
                                          {
                                              multiline: true,
                                          }
							            ],
							        },
							        mediaResizing: {
							            enabled: true,
							        },
							    },
                            }
						],
					}, {
						itemType: 'group',
						colCount: 1,
						colSpan: 2,
						//caption: 'Documentación Externa',
						//items: ['TextoLink', 'Link', 'Nuevo'],
						items: ['Nuevo'],
					}],
				},
			},
			columns: [
                {
                    dataField: 'IdMenu',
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
                    dataField: 'Ayuda',
                    caption: 'Ayuda',
                    dataType: 'string',
                    //editorType: 'dxHtmlEditor',
                    visible: false,
                },
                {
                    dataField: 'Nuevo',
                    caption: 'Nuevo',
                },
			],
			showBorders: true,

		});

	    // Cargar campo Texto enriquecido
	    //$("#htmlEditor").dxHtmlEditor("option", "editing.mode", "batch");
	//    const editor = $('#htmlEditor').dxHtmlEditor({
	//        height: 725,
	//        //value: markup,
	//        imageUpload: {
	//            tabs: ['file', 'url'],
	//            fileUploadMode: 'base64',
	//        },
	//        toolbar: {
	//            items: [
    //              'undo', 'redo', 'separator',
    //              {
    //                  name: 'size',
    //                  acceptedValues: ['8pt', '10pt', '12pt', '14pt', '18pt', '24pt', '36pt'],
    //              },
    //              {
    //                  name: 'font',
    //                  acceptedValues: ['Arial', 'Courier New', 'Georgia', 'Impact', 'Lucida Console', 'Tahoma', 'Times New Roman', 'Verdana'],
    //              },
    //              'separator', 'bold', 'italic', 'strike', 'underline', 'separator',
    //              'alignLeft', 'alignCenter', 'alignRight', 'alignJustify', 'separator',
    //              'orderedList', 'bulletList', 'separator',
    //              {
    //                  name: 'header',
    //                  acceptedValues: [false, 1, 2, 3, 4, 5],
    //              }, 'separator',
    //              'color', 'background', 'separator',
    //              'link', 'image', 'separator',
    //              'clear', 'codeBlock', 'blockquote', 'separator',
    //              'insertTable', 'deleteTable',
    //              'insertRowAbove', 'insertRowBelow', 'deleteRow',
    //              'insertColumnLeft', 'insertColumnRight', 'deleteColumn',
	//            ],
	//        },
	//        mediaResizing: {
	//            enabled: true,
	//        },
	//    }).dxHtmlEditor('instance');

	//    //$('#multiline').dxCheckBox({
	//    //    text: 'Multiline toolbar',
	//    //    value: true,
	//    //    onValueChanged(e) {
	//    //        editor.option('toolbar.multiline', e.value);
	//    //    },
	//    //});

	//    //$('#image-uploader-tabs').dxSelectBox({
	//    //    items: tabs,
	//    //    value: tabs[2].value,
	//    //    valueExpr: 'value',
	//    //    displayExpr: 'name',
	//    //    onValueChanged: (e) => {
	//    //        editor.option('imageUpload.tabs', e.value);
	//    //    },
	//    //});

	});
});