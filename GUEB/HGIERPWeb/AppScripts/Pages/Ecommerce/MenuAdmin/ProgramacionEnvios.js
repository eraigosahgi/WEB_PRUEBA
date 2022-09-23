app.controller('ControllerProgramacionEnvios', function ControllerProgramacionEnvios($scope, $rootScope, $http, $location, SrvEcommerceDoc, SrvEcommerceComprador, SrvEnvios, SrvCiudades, SrvEcommerceEntrega) {

	var fecha_inicial = new Date().toDateString(), fecha_final = new Date().toDateString();
	var tipo_entrega = 0, numero_documento = "*", id_comprador = "*";

	$rootScope.ProgramacionEnvios = function () {

		$rootScope.OcultarPaneles();
		$("#PnlProgramacionEnvios").show();
		$rootScope.CrearMenu();

		$("#GridComprasParaEnvio").dxDataGrid({ dataSource: [], visible: false });

		$("#txtProgramarEnvio_FechaI").dxDateBox({
			value: fecha_inicial,
			dataType: "date",
			displayFormat: "yyyy-MM-dd",
			tabIndex: 300001,
			showClearButton: true,
			onValueChanged: function (data) {
				if (data.value == "" || data.value == null) {
					fecha_inicial = new Date().toDateString();
					$("#txtProgramarEnvio_FechaI").dxDateBox({
						value: fecha_inicial,
					});
				} else {
					fecha_inicial = new Date(data.value).toDateString();
				}
			}
		});

		$("#txtProgramarEnvio_FechaF").dxDateBox({
			value: fecha_final,
			dataType: "date",
			displayFormat: "yyyy-MM-dd",
			tabIndex: 300002,
			showClearButton: true,
			onValueChanged: function (data) {
				if (data.value == "" || data.value == null) {
					fecha_final = new Date().toDateString();
					$("#txtProgramarEnvio_FechaI").dxDateBox({
						value: fecha_final,
					});
				} else {
					fecha_final = new Date(data.value).toDateString();
				}
			}
		});

		$('#txtProgramarEnvio_TipoEntrega').dxSelectBox({
			value: "*",
			name: "txtProgramarEnvio_TipoEntrega",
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

		$("#txtProgramarEnvio_Documento").dxNumberBox({
			placeholder: 'Número Documento',
			tabIndex: 300004,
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
			$('#txtProgramarEnvio_Comprador').dxSelectBox({
				value: null,
				name: "txtProgramarEnvio_Comprador",
				tabIndex: 300005,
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

		$("#btnProgramarEnvio_Consultar").dxButton({
			tabIndex: 300006,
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
		SrvEcommerceDoc.ConsultarConEntrega(fecha_inicial, fecha_final, tipo_entrega, "3-5-6", numero_documento, id_comprador, true).then(function (response) {

			$("#GridComprasParaEnvio").dxDataGrid({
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
				scrolling: {
					columnRenderingMode: "virtual",
					preloadEnabled: true,
					renderAsync: undefined,
					rowRenderingMode: "virtual",
					scrollByContent: true,
					scrollByThumb: true,
					showScrollbar: "always",
					useNative: "auto"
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
					width: "15%",
					caption: "Fecha",
					dataField: "DatFecha",
					dataType: "date",
					format: "yyyy-MM-dd",
				},
				{
					width: "15%",
					caption: "Documento",
					dataField: "IntDocumento",
					dataType: "string",
				},
				{
					width: "45%",
					caption: "Cliente",
					cellTemplate: function (container, options) {
						$("<div>").append(
						$("<label>" + options.data.DatosComprador.IntIdentificacion + " - " + options.data.DatosComprador.StrNombres + " " + options.data.DatosComprador.StrApellidos + "</label>")
						).appendTo(container);
					}
				},
				{
					width: "15%",
					caption: "Valor",
					cellTemplate: function (container, options) {
						$("<div>").append($("<label>" + "$ " + FormatoHgi.monto(options.data.DatosPago.IntValor, 0) + "</label>")).appendTo(container);
					}
				},
				{
					width: "10%",
					cellTemplate: function (container, options) {

						var visibilidad_envio = (options.data.IntEstadoPedido == 3 || options.data.IntEstadoPedido == 5) ? "visible" : "hidden";
						var icono_envio = (options.data.IntTipoEntrega == 1) ? "icon-store2" : (options.data.IntTipoEntrega == 2) ? "icon-truck" : "";
						var mensaje_envio = (options.data.IntTipoEntrega == 1) ? "Recoger en Tienda" : (options.data.IntTipoEntrega == 2) ? "Programar Envíos" : "";

						$("<div>").append(
						$("<a id=ProgramarTodo" + options.data.Guid + " style='visibility:" + visibilidad_envio + "; display: inline-block; margin-right:10px; text-decoration: none; font-size: 20px;' title='Programar' class='dx-link dx-link-edit " + icono_envio + "' ></a>").dxButton({
							elementAttr: { title: mensaje_envio },
							onClick: function () {
								var datos_envio = [];

								if (options.data.IntTipoEntrega == 1) {
									ProgramarRecogerTienda(options.data.Guid);
								} else {
									for (var i = 0; i < options.data.DatosEntrega.length; i++) {
										var item = {
											Guid: options.data.DatosEntrega[i].Guid,
											IntValorFlete: options.data.DatosEntrega[i].IntValorFlete,
											StrNumeroGuia: options.data.DatosEntrega[i].StrNumeroGuia,
											StrItemsAsociados: options.data.DatosEntrega[i].StrItemsAsociados,
											IdEcommerceDoc: options.data.DatosEntrega[i].IdEcommerceDoc,
											StrUsuarioDespacho: sessionStorage.getItem("IdUser"),
										};
										datos_envio.push(item);
									}

									ProgramarEnvio(datos_envio);
								}


							}
						}).removeClass("dx-button dx-button-normal dx-widget")).append($("")).appendTo(container);

					}
				}
				],
				masterDetail: {
					enabled: true,
					template: function (container, options) {
						var datos_detalle = options.data.DatosEntrega;
						var tipo_entrega = options.data.IntTipoEntrega;

						$("<div id='#Grid" + options.data.Guid + "'>").dxDataGrid({
							dataSource: datos_detalle,
							showBorders: true,
							columnAutoWidth: true,
							scrolling: {
								columnRenderingMode: "virtual",
								preloadEnabled: true,
								renderAsync: undefined,
								rowRenderingMode: "virtual",
								scrollByContent: true,
								scrollByThumb: true,
								showScrollbar: "always",
								useNative: "auto"
							},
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
								caption: "Opciones",
								cellTemplate: function (container, options) {

									var pendiente = "hidden", programado = "visible", permite_actualizar = "hidden";

									if (tipo_entrega == 1) {
										pendiente = "hidden";
										programado = "hidden";
									}
									else if (options.data.StrNumeroGuia == null || options.data.StrNumeroGuia == "") {
										pendiente = "visible";
										programado = "hidden";
									}
									
									if ((options.data.StrGuiaTransportadora == null || options.data.StrGuiaTransportadora == "") && (options.data.StrNumeroGuia != null && options.data.StrNumeroGuia != ""))
										permite_actualizar = "visible";

									$("<div>").append(
									$("<a id=ActualizarDetalle" + options.data.Guid + " style='visibility:" + permite_actualizar + "; display: inline-block; margin-right:15px; text-decoration: none; font-size: 20px;' class='dx-link dx-link-edit icon-download7' ></a>&nbsp;&nbsp;").dxButton({
										elementAttr: { title: "Actualizar Estado" },
										onClick: function () {
											ValidarProgramacionEnvio(options.data.Guid);
										}
									}).removeClass("dx-button dx-button-normal dx-widget")).append(
									$("<a id=CancelarDetalle" + options.data.Guid + " style='visibility:" + programado + "; display: inline-block; margin-right:15px; text-decoration: none; font-size: 20px;' class='dx-link dx-link-edit icon-cancel-circle2' ></a>&nbsp;&nbsp;").dxButton({
										elementAttr: { title: "Cancelar Envío" },
										onClick: function () {
											CancelarEnvio(options.data.Guid);
										}
									}).removeClass("dx-button dx-button-normal dx-widget")).append(
									$("<a id=ReprogramarDetalle" + options.data.Guid + " style='visibility:" + programado + "; display: inline-block; margin-right:15px; text-decoration: none; font-size: 20px;' class='dx-link dx-link-edit icon-history' ></a>&nbsp;&nbsp;").dxButton({
										elementAttr: { title: "Reprogramar Envío" },
										onClick: function () {
											ReprogramarEnvio(options.data.Guid);
										}
									}).removeClass("dx-button dx-button-normal dx-widget")).append(
									$("<a id=VerItems" + options.data.Guid + "' style='display: inline-block; text-decoration: none; font-size: 20px; margin-right:15px;' class='dx-link dx-link-delete icon-list'></a>&nbsp;&nbsp;").dxButton({
										elementAttr: { title: "Ver Items" },
										onClick: function () {
											CargarDetallesEnvio(options);
										}
									}).removeClass("dx-button dx-button-normal dx-widget")).append(
									$("<a id=ProgramarDetalle" + options.data.Guid + " style='visibility:" + pendiente + "; display: inline-block; text-decoration: none; font-size: 20px;' class='dx-link dx-link-edit icon-truck' ></a>&nbsp;&nbsp;").dxButton({
										elementAttr: { title: "Programar" },
										onClick: function () {
											var datos_envio = [];
											var item = {
												Guid: options.data.Guid,
												IntValorFlete: options.data.IntValorFlete,
												StrNumeroGuia: options.data.StrNumeroGuia,
												StrItemsAsociados: options.data.StrItemsAsociados,
												IdEcommerceDoc: options.data.IdEcommerceDoc,
												StrUsuarioDespacho: sessionStorage.getItem("IdUser"),
											};
											datos_envio.push(item);
											ProgramarEnvio(datos_envio);
										}
									}).removeClass("dx-button dx-button-normal dx-widget"))
									.append($("")).appendTo(container);
								}
							},
							],
						}).appendTo(container);


					}
				},
			});

		});
	};

	function CargarDetallesEnvio(options) {
		$("#GridItemsEnvioAdmin").dxDataGrid({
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
		abrirModal('modal_items_envio_admin');
	};

	function ProgramarEnvio(datos_envio) {

		SrvEnvios.ProgramarEnvio(datos_envio, 1).then(function (response) {
			console.log(response);
			for (var i = 0; i < response.length; i++) {
				document.getElementById("ProgramarDetalle" + response[i].Guid).style.visibility = "hidden";

				if (response[i].StrGuiaTransportadora == null || response[i].StrGuiaTransportadora == "")
					document.getElementById("ActualizarDetalle" + response[i].Guid).style.visibility = "visible";
				else
					document.getElementById("ActualizarDetalle" + response[i].Guid).style.visibility = "hidden";

				document.getElementById("CancelarDetalle" + response[i].Guid).style.visibility = "visible";
				document.getElementById("ReprogramarDetalle" + response[i].Guid).style.visibility = "visible";

				document.getElementById('LblNumeroGuia' + response[i].Guid).innerHTML = response[i].StrNumeroGuia;
				document.getElementById('LblGuiaTransportadora' + response[i].Guid).innerHTML = response[i].StrGuiaTransportadora;

				if (response[i].StrPdfRotulo == null || response[i].StrPdfRotulo == "")
					document.getElementById("VerPdfRotulo" + response[i].Guid).style.visibility = "hidden";
				else {
					document.getElementById("VerPdfRotulo" + response[i].Guid).style.visibility = "visible";
					document.getElementById('VerPdfRotulo' + id_entrega).href = response[i].StrPdfRotulo;
				}

				if (response[i].StrPdfGuia == null || response[i].StrPdfGuia == "")
					document.getElementById("VerPdfGuia" + response[i].Guid).style.visibility = "hidden";
				else {
					document.getElementById("VerPdfGuia" + response[i].Guid).style.visibility = "visible";
					document.getElementById('VerPdfGuia' + id_entrega).href = response[i].StrPdfGuia;
				}

				if (response[i].StrEstadoEnvio != null)
					document.getElementById('LblEstado' + response[i].Guid).innerHTML = response[i].StrEstadoEnvio;

			}

			ValidarCompra(response[0].IdEcommerceDoc);

		});

	};

	function CancelarEnvio(id_entrega) {

		SrvEnvios.CancelarEnvio(id_entrega, 1, sessionStorage.getItem("IdUser")).then(function (response) {

			ValidarCompra(response.IdEcommerceDoc);

			LoadNoty('success', "El envío ha sido cancelado con éxito.");
			document.getElementById("ProgramarDetalle" + id_entrega).style.visibility = "visible";
			document.getElementById("ActualizarDetalle" + id_entrega).style.visibility = "hidden";
			document.getElementById("CancelarDetalle" + id_entrega).style.visibility = "hidden";
			document.getElementById("ReprogramarDetalle" + id_entrega).style.visibility = "hidden";

			document.getElementById('LblNumeroGuia' + id_entrega).innerHTML = "";
			document.getElementById('LblGuiaTransportadora' + id_entrega).innerHTML = "";

			document.getElementById("VerPdfRotulo" + id_entrega).style.visibility = "hidden";
			document.getElementById("VerPdfGuia" + id_entrega).style.visibility = "hidden";

			document.getElementById('LblEstado' + id_entrega).innerHTML = "";

		});

	};

	function ReprogramarEnvio(id_entrega) {

		SrvEnvios.ReprogramarEnvio(id_entrega, 1, sessionStorage.getItem("IdUser")).then(function (response) {

			for (var i = 0; i < response.length; i++) {
				document.getElementById("ProgramarDetalle" + response[i].Guid).style.visibility = "hidden";

				if (response[i].StrGuiaTransportadora == null || response[i].StrGuiaTransportadora == "")
					document.getElementById("ActualizarDetalle" + response[i].Guid).style.visibility = "visible";
				else
					document.getElementById("ActualizarDetalle" + response[i].Guid).style.visibility = "hidden";

				document.getElementById("CancelarDetalle" + response[i].Guid).style.visibility = "visible";
				document.getElementById("ReprogramarDetalle" + response[i].Guid).style.visibility = "visible";

				document.getElementById('LblNumeroGuia' + response[i].Guid).innerHTML = response[i].StrNumeroGuia;
				document.getElementById('LblGuiaTransportadora' + response[i].Guid).innerHTML = response[i].StrGuiaTransportadora;

				if (response[i].StrPdfRotulo == null || response[i].StrPdfRotulo == "")
					document.getElementById("VerPdfRotulo" + response[i].Guid).style.visibility = "hidden";
				else {
					document.getElementById("VerPdfRotulo" + response[i].Guid).style.visibility = "visible";
					document.getElementById('VerPdfRotulo' + id_entrega).href = response[i].StrPdfRotulo;
				}

				if (response[i].StrPdfGuia == null || response[i].StrPdfGuia == "")
					document.getElementById("VerPdfGuia" + response[i].Guid).style.visibility = "hidden";
				else {
					document.getElementById("VerPdfGuia" + response[i].Guid).style.visibility = "visible";
					document.getElementById('VerPdfGuia' + id_entrega).href = response[i].StrPdfGuia;
				}

				if (response[i].StrEstadoEnvio != null)
					document.getElementById('LblEstado' + response[i].Guid).innerHTML = response[i].StrEstadoEnvio;
			}

			ValidarCompra(response[0].IdEcommerceDoc);
		});

	};

	function ProgramarRecogerTienda(id_compra) {

		SrvEcommerceDoc.Obtener(id_compra).then(function (response) {

			if (response.IntEstadoPedido == 3) {

				//Notificar disponibilidad para recoger en tienda

				swal.fire({
					type: 'warning',
					title: 'Recoger Pedido en Tienda',
					html: '¿Desea notificar al comprador para recoger su pedido en tienda?',
					buttonsStyling: false,
					confirmButtonClass: 'btn btn-success',
					confirmButtonText: 'Notificar',
					cancelButtonClass: 'btn btn-warning',
					cancelButtonText: 'Cancelar',
					showCancelButton: true,
				}).then(function (result) {
					if (result.value) {

						//Envía notificación a cliente y actualiza los registros.
						SrvEnvios.ProgramarRecogerTienda(id_compra, 1, sessionStorage.getItem("IdUser")).then(function (response) {
							LoadNoty('success', "Notificación enviada con éxito.");

							if (response.StrEstadoEnvio != null)
								document.getElementById('LblEstado' + response.Guid).innerHTML = response.StrEstadoEnvio;

						});
					}
					else if (result.dismiss === swal.DismissReason.cancel) {
						swal.close();
					}
				});

			} else if (response.IntEstadoPedido == 5) {

				//Notificar pedido entregado
				swal.fire({
					type: 'warning',
					title: 'Entregar Pedido',
					html: '¿Desea finalizar el pedido?',
					buttonsStyling: false,
					confirmButtonClass: 'btn btn-success',
					confirmButtonText: 'Finalizar',
					cancelButtonClass: 'btn btn-warning',
					cancelButtonText: 'Cancelar',
					showCancelButton: true,
				}).then(function (result) {
					if (result.value) {

						//Envía notificación a cliente y actualiza los registros.
						SrvEnvios.ProgramarRecogerTienda(id_compra, 1, sessionStorage.getItem("IdUser")).then(function (response) {
							LoadNoty('success', "Pedido entregado y finalizado con éxito.");

							if (response.StrEstadoEnvio != null)
								document.getElementById('LblEstado' + response.Guid).innerHTML = response.StrEstadoEnvio;
						});
					}
					else if (result.dismiss === swal.DismissReason.cancel) {
						swal.close();
					}
				});

			}

		});

	};

	function ValidarProgramacionEnvio(id_entrega) {

		SrvEnvios.ValidarProgramacionEnvio(id_entrega, 1, sessionStorage.getItem("IdUser")).then(function (response) {

			ValidarCompra(response.IdEcommerceDoc);

			var lista_envios = [];
			lista_envios.push(response);

			document.getElementById("ProgramarDetalle" + id_entrega).style.visibility = "hidden";

			document.getElementById("CancelarDetalle" + id_entrega).style.visibility = "visible";
			document.getElementById("ReprogramarDetalle" + id_entrega).style.visibility = "visible";

			if (response.StrGuiaTransportadora == null || response.StrGuiaTransportadora == "")
				document.getElementById("ActualizarDetalle" + response.Guid).style.visibility = "visible";
			else
				document.getElementById("ActualizarDetalle" + response.Guid).style.visibility = "hidden";

			document.getElementById('LblNumeroGuia' + id_entrega).innerHTML = response.StrNumeroGuia;
			document.getElementById('LblGuiaTransportadora' + id_entrega).innerHTML = response.StrGuiaTransportadora;

			if (response.StrEstadoEnvio != null)
				document.getElementById('LblEstado' + id_entrega).innerHTML = response.StrEstadoEnvio;

			if (response.StrPdfRotulo == null || response.StrPdfRotulo == "")
				document.getElementById("VerPdfRotulo" + response.Guid).style.visibility = "hidden";
			else {
				document.getElementById("VerPdfRotulo" + response.Guid).style.visibility = "visible";
				document.getElementById('VerPdfRotulo' + id_entrega).href = response.StrPdfRotulo;
			}

			if (response.StrPdfGuia == null || response.StrPdfGuia == "")
				document.getElementById("VerPdfGuia" + response.Guid).style.visibility = "hidden";
			else {
				document.getElementById("VerPdfGuia" + response.Guid).style.visibility = "visible";
				document.getElementById('VerPdfGuia' + id_entrega).href = response.StrPdfGuia;
			}



		});

	};

	function ValidarCompra(IdEcommerceDoc) {
		SrvEcommerceDoc.Obtener(IdEcommerceDoc).then(function (data) {

			if (data.IntEstadoPedido == 3 || data.IntEstadoPedido == 6)
				document.getElementById("ProgramarTodo" + IdEcommerceDoc).style.visibility = "visible";
			else
				document.getElementById("ProgramarTodo" + IdEcommerceDoc).style.visibility = "hidden";
		});
	};

});