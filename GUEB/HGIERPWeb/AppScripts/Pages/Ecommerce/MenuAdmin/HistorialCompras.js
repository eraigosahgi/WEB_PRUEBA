app.controller('ControllerHistorialCompras', function ControllerHistorialCompras($scope, $rootScope, $http, $location, SrvEcommerceDoc, SrvEcommerceComprador, SrvEnvios, SrvDatosFijos) {

	var fecha_inicial = new Date().toDateString(), fecha_final = new Date().toDateString();
	var tipo_entrega = 0, estado_compra = "*", numero_documento = "*", id_comprador = "*";

	$rootScope.HistorialCompras = function () {

		$rootScope.OcultarPaneles();
		$("#PnlHistorialCompras").show();
		$rootScope.CrearMenu();

		$("#GridHistorialCompras").dxDataGrid({ dataSource: [], visible: false });

		$("#txtHistorialCompras_FechaI").dxDateBox({
			value: fecha_inicial,
			dataType: "date",
			displayFormat: "yyyy-MM-dd",
			tabIndex: 300001,
			showClearButton: true,
			onValueChanged: function (data) {
				if (data.value == "" || data.value == null) {
					fecha_inicial = new Date().toDateString();
					$("#txtHistorialCompras_FechaI").dxDateBox({
						value: fecha_inicial,
					});
				} else {
					fecha_inicial = new Date(data.value).toDateString();
				}
			}
		});

		$("#txtHistorialCompras_FechaF").dxDateBox({
			value: fecha_final,
			dataType: "date",
			displayFormat: "yyyy-MM-dd",
			tabIndex: 300002,
			showClearButton: true,
			onValueChanged: function (data) {
				if (data.value == "" || data.value == null) {
					fecha_final = new Date().toDateString();
					$("#txtHistorialCompras_FechaI").dxDateBox({
						value: fecha_final,
					});
				} else {
					fecha_final = new Date(data.value).toDateString();
				}
			}
		});

		$('#txtHistorialCompras_TipoEntrega').dxSelectBox({
			value: "*",
			name: "txtHistorialCompras_TipoEntrega",
			tabIndex: 300003,
			dataSource: [{ "Codigo": "*", "Descripcion": "Todos" }, { "Codigo": "1", "Descripcion": "Recoger en Tienda" }, { "Codigo": "2", "Descripcion": "Envío a Domicilio" }],
			displayExpr: 'Descripcion',
			valueExpr: 'Codigo',
			searchEnabled: true,
			searchMode: "contains",
			searchExpr: ['Codigo', 'Descripcion'],
			placeholder: "Tipo Entrega",
			showClearButton: true,
			onSelectionChanged: function (e) {
				if (e.selectedItem == null)
					tipo_entrega = "*";
				else
					tipo_entrega = e.selectedItem.Codigo;
			},
		});

		SrvDatosFijos.ConsultarEstadosCompra().then(function (response) {
			$('#txtHistorialCompras_EstadoCompra').dxSelectBox({
				value: null,
				name: "txtHistorialCompras_Documento",
				tabIndex: 300004,
				dataSource: response,
				displayExpr: 'Descripcion',
				valueExpr: 'Codigo',
				searchEnabled: true,
				searchMode: "contains",
				searchExpr: ['Codigo', 'Descripcion'],
				placeholder: "Estado Compra",
				showClearButton: true,
				onSelectionChanged: function (e) {
					if (e.selectedItem == null)
						estado_compra = "*";
					else
						estado_compra = e.selectedItem.Codigo;
				},
			});
		});

		$("#txtHistorialCompras_Documento").dxNumberBox({
			placeholder: 'Número Documento',
			tabIndex: 300005,
			showClearButton: true,
			onValueChanged: function (data) {
				if (data.value == "" || data.value == null) {
					numero_documento = "*";
				} else {
					numero_documento = data.value;
				}
			}
		});

		SrvEcommerceComprador.ObtenerTodos().then(function (response) {
			$('#txtHistorialCompras_Comprador').dxSelectBox({
				value: null,
				name: "txtHistorialCompras_Comprador",
				tabIndex: 300006,
				dataSource: response,
				displayExpr: 'NombreCompleto',
				valueExpr: 'Guid',
				searchEnabled: true,
				searchMode: "contains",
				searchExpr: ['IntIdentificacion', 'NombreCompleto'],
				placeholder: "Comprador",
				showClearButton: true,
				onSelectionChanged: function (e) {
					if (e.selectedItem == null)
						id_comprador = "*";
					else
						id_comprador = e.selectedItem.Codigo;
				},
			});
		});

		$("#btnHistorialCompras_Consultar").dxButton({
			tabIndex: 300007,
			type: 'default',
			icon: 'find',
			text: 'Consultar',
			useSubmitBehavior: false,
			onClick: function (e) {
				ConsultarInformacion();
			}
		});

	};

	function ConsultarInformacion() {
		//fecha_inicial, fecha_final, tipo_entrega, estado_compra, numero_documento, id_comprador
		SrvEcommerceDoc.ConsultarConEntrega(fecha_inicial, fecha_final, tipo_entrega, estado_compra, numero_documento, id_comprador, false).then(function (response) {
			
			$("#GridHistorialCompras").dxDataGrid({
				dataSource: response,
				visible: true,
				noDataText: "No se encontró información",
				showColumnLines: false,
				showRowLines: true,
				rowAlternationEnabled: true,
				showBorders: true,
				paging: {
					pageSize: 10
				},
				pager: {
					showPageSizeSelector: true,
					allowedPageSizes: [10, 15, 20],
					showInfo: true
				},
				loadPanel: {
					enabled: true
				},
				headerFilter: {
					visible: false
				},
				onCellPrepared: function (options) {
					var fieldData = options.value,
						fieldHtml = "";
					try {
						if (options.column.dataField == "PrecioTotal" || options.column.dataField == "PrecioSeleccion") {
							if (fieldData != undefined) {
								var resultado = FormatoHgi.monto(fieldData, 2);
								options.cellElement.html(resultado);
							}
						}
					} catch (err) {
					}
				},
				onSelectionChanged(e) {
					e.component.collapseAll(-1);
					e.component.expandRow(e.currentSelectedRowKeys[0]);
				},
				columns: [
				{
					caption: "Fecha",
					dataField: "DatFecha",
					dataType: "date",
					format: "yyyy-MM-dd",
				},
				{
					caption: "Documento",
					dataField: "IntDocumento",
				},
				{
					width: "40%",
					caption: "Cliente",
					cellTemplate: function (container, options) {
						$("<div>").append(
						$("<label>" + options.data.DatosComprador.IntIdentificacion + " - " + options.data.DatosComprador.StrNombres + " " + options.data.DatosComprador.StrApellidos + "</label>")
						).appendTo(container);
					}
				},
				{
					caption: "Estado",
					dataField: "DesEstadoPedido",
				},
				{
					caption: "Entrega",
					dataField: "DesTipoEntrega",
				},
				{
					caption: "Valor",
					cellTemplate: function (container, options) {
						var valor_compra = 0;

						if (options.data.DatosPago != null)
							valor_compra = options.data.DatosPago.IntValor

						$("<div>").append($("<label>" + "$ " + FormatoHgi.monto(valor_compra, 0) + "</label>")).appendTo(container);
					}
				}
				],
				masterDetail: {
					enabled: true,
					template: function (container, options) {
						var datos_detalle = options.data.DatosEntrega;
						var tipo_entrega = options.data.IntTipoEntrega;
						
						SrvEnvios.ActualizarEntregas(options.data.Guid, 1).then(function (response) {

							$("<div id='#Grid" + options.data.Guid + "'>").dxDataGrid({
								dataSource: response,
								showBorders: true,
								columnAutoWidth: true,
								columns: [
								{
									visible: (options.data.IntTipoEntrega == 1) ? true : false,
									caption: "Número Contacto",
									dataField: "StrTelefono",
								},
								{
									visible: (options.data.IntTipoEntrega == 1) ? false : true,
									caption: "Transportadora",
									cellTemplate: function (container, options) {
										if (options.data.Transportadora != null)
											$("<div>").append($("<label>" + options.data.Transportadora.StrNombre + "</label>")).appendTo(container);
									}
								},
								{
									visible: (options.data.IntTipoEntrega == 1) ? false : true,
									caption: "Valor Envío",
									cellTemplate: function (container, options) {
										$("<div>").append($("<label>" + "$ " + FormatoHgi.monto(options.data.IntValorFlete, 0) + "</label>")).appendTo(container);
									}
								},
								{
									visible: (options.data.IntTipoEntrega == 1) ? false : true,
									caption: "N.Guía",
									cellTemplate: function (container, options) {
										$("<div>").append($("<label id=LblNumeroGuia" + options.data.Guid + ">" + options.data.StrNumeroGuia + "</label>")).appendTo(container);
									}
								},
								{
									visible: (options.data.IntTipoEntrega == 1) ? false : true,
									caption: "Guía Transportadora",
									cellTemplate: function (container, options) {
										$("<div>").append($("<label id=LblGuiaTransportadora" + options.data.Guid + ">" + options.data.StrGuiaTransportadora + "</label>")).appendTo(container);
									}
								},
								{
									caption: "Detalles",
									cellTemplate: function (container, options) {
										if (options.data.StrEstadoEnvio != null)
											$("<div>").append($("<label id=LblEstado" + options.data.Guid + ">" + options.data.StrEstadoEnvio + "</label>")).appendTo(container);
										else
											$("<div>").append($("<label id=LblEstado" + options.data.Guid + "></label>")).appendTo(container);
									}
								},
								{
									visible: (options.data.IntTipoEntrega == 1) ? false : true,
									caption: "Rótulo",
									cellTemplate: function (container, options) {

										var visibilidad_guia = "visible";

										if (options.data.StrPdfRotulo == null || options.data.StrPdfRotulo == "")
											visibilidad_guia = "hidden";

										$("<div>").append($("<a id=VerPdfRotulo" + options.data.Guid + " href='" + options.data.StrPdfRotulo + "' target='_blank' style='visibility:" + visibilidad_guia + "; display: inline-block; text-decoration: none; font-size: 20px;' class='dx-link dx-link-edit icon-file-pdf' ></a>")).append($("")).appendTo(container);
									}
								},
								{
									visible: (options.data.IntTipoEntrega == 1) ? false : true,
									caption: "Guía",
									cellTemplate: function (container, options) {

										var visibilidad_guia = "visible";

										if (options.data.StrPdfGuia == null || options.data.StrPdfGuia == "")
											visibilidad_guia = "hidden";

										$("<div>").append($("<a id=VerPdfGuia" + options.data.Guid + " href='" + options.data.StrPdfGuia + "' target='_blank' style='visibility:" + visibilidad_guia + "; display: inline-block; text-decoration: none; font-size: 20px;' class='dx-link dx-link-edit icon-file-pdf' ></a>")).append($("")).appendTo(container);
									}
								},
								{
									cellTemplate: function (container, options) {

										$("<div>").append(
										$("<a id=VerItems" + options.data.Guid + "' style='display: inline-block; text-decoration: none; font-size: 20px; margin-right:15px;' class='dx-link dx-link-delete icon-list'></a>&nbsp;&nbsp;").dxButton({
											elementAttr: { title: "Ver Items" },
											onClick: function () {
												CargarDetallesEnvio(options);
											}
										}).removeClass("dx-button dx-button-normal dx-widget"))
										.append($("")).appendTo(container);
									}
								},
								],
							}).appendTo(container);

						});						

					}
				},
			});

		});
	};

	function CargarDetallesEnvio(options) {
		$("#GridItemsHistorialAdmin").dxDataGrid({
			dataSource: options.data.ItemsAsociados,
			showColumnLines: false,
			showRowLines: true,
			rowAlternationEnabled: true,
			showBorders: true,
			columns: [
			{
				caption: "Producto",
				cellTemplate: function (container, options) {

					var producto = "";

					if (options.data.TipoCodigoPrducto == 1)
						producto = options.data.CodigoAlterno;
					else
						producto = options.data.CodigoProducto;

					$("<div>").append($("<p>" + producto + " - " + options.data.DescripcionProducto + "</p>")).appendTo(container);
				}
			},
			{
				caption: "Detalles",
				cellTemplate: function (container, options) {

					$("<div style='margin-bottom: -3%'>").append($("<p>" + "Cantidad: " + options.data.CantidadProducto + "</p>")).appendTo(container);
					$("<div style='margin-bottom: -3%'>").append($("<p>" + "Unidad: " + options.data.CodigoUnidadPrincipal + "</p>")).appendTo(container);

					var descripcion_lote = localStorage.getItem("descripcion_lote"), descripcion_talla = localStorage.getItem("descripcion_talla"), descripcion_color = localStorage.getItem("descripcion_color");
					var carga_lote = (localStorage.getItem("carga_lote") == "false") ? false : true;
					var carga_talla = (localStorage.getItem("carga_talla") == "false") ? false : true;
					var carga_color = (localStorage.getItem("carga_color") == "false") ? false : true;

					if (carga_lote)
						if (options.data.DescripcionLoteSeleccion != null)
							$("<div style='margin-bottom: -3%'>").append($("<label class='font-size-sm text-muted'>" + descripcion_lote + ": " + options.data.DescripcionLoteSeleccion + "</label>")).appendTo(container);

					if (carga_talla)
						if (options.data.DescripcionTallaSeleccion != null)
							$("<div style='margin-bottom: -3%'>").append($("<label class='font-size-sm text-muted'>" + descripcion_talla + ": " + options.data.DescripcionTallaSeleccion + "</label>")).appendTo(container);

					if (carga_color)
						if (options.data.DescripcionColorSeleccion != null)
							$("<div style='margin-bottom: -3%'>").append($("<label class='font-size-sm text-muted'>" + descripcion_color + ": " + options.data.DescripcionColorSeleccion + "</label>")).appendTo(container);
				}
			},
			{
				caption: "Total",
				alignment: "right",
				cellTemplate: function (container, options) {
					var valor_total = options.data.CantidadProducto * options.data.PrecioSeleccion;
					$("<div>").append($("<label>" + "$ " + FormatoHgi.monto(valor_total, 0) + "</label>")).appendTo(container);
				}
			},
			],
		});
		abrirModal('modal_items_historial_admin');
	};


});