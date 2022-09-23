app.controller('ControllerDetalleOrden', function ControllerDetalleOrden($scope, $rootScope, $http, $location, SrvEcommerceComprador, SrvProcesosEcommerce, SrvProductos) {

	var lista_seleccion = [];

	var carga_lote = false, carga_talla = false, carga_color = false;
	var descripcion_lote = "Lote", descripcion_talla = "Talla", descripcion_color = "Color";

	$rootScope.ConsultarDetalleOrden = function () {


		if (sessionStorage.getItem("IdUser") != undefined || sessionStorage.getItem("IdUser") != null) {
			$rootScope.PedidoEnCurso();
		}
		else if (sessionStorage.getItem("IdCompra") == undefined || sessionStorage.getItem("IdCompra") == null) {
			var seleccion_session = localStorage.getItem("SeleccionEcommerce");

			if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {

				LoadSwalBasic('info', 'Notificación', 'Debe seleccionar al menos un producto para continuar.', 'btn btn-info', 'Aceptar');
				$rootScope.OcultarPaneles();
				$("#ListaProductosEcommerce").show();
				$("#PnlDetalleOrden").hide();
			} else {
				$rootScope.OcultarPaneles();
				$("#PnlConfirmarCompra").hide();
				$("#ListaProductosEcommerce").hide();
				$("#PnlDetalleOrden").show();

				$("#PanelFinalizarOrden").show();
				$("#PanelValidarExistenciaComprador").hide();

				lista_seleccion = JSON.parse(seleccion_session);

				SrvProductos.ValidarListaEcommerce(lista_seleccion).then(function (data) {
					lista_seleccion = data;
					localStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));
					$rootScope.CargarDatos();
					$rootScope.CargarResumenCarrito();
				});

			}
		} else {
			$rootScope.ContinuarSinRegistro();
		}

	}

	$("#btnCerrarDetalleOrden").dxButton({
		type: 'default',
		icon: 'close',
		useSubmitBehavior: false,
	});

	$("#BtnContinuarDetalleOrden").dxButton({
		type: 'default',
		icon: 'cart',
		text: 'Seguir Comprando',
		useSubmitBehavior: false,
	});

	$("#BtnFinalizarDetalleOrden").dxButton({
		type: 'default',
		icon: 'arrowright',
		text: 'Finalizar Compra',
		useSubmitBehavior: false,
	});

	$("#BotonLimpiarSeleccion").dxButton({
		type: 'default',
		icon: 'trash',
		text: 'Limpiar Bolsa',
		useSubmitBehavior: false,
		onClick: function (e) {

			localStorage.removeItem("SeleccionEcommerce");
			lista_productos = [];
			lista_seleccion = [];
			$rootScope.CargarResumenCarrito();
			$rootScope.CargarProductos(true);
			$rootScope.CerrarFormulario();
		}
	});

	$rootScope.CargarDatos = function () {

		carga_lote = (localStorage.getItem("carga_lote") == "false") ? false : true;
		carga_talla = (localStorage.getItem("carga_talla") == "false") ? false : true;
		carga_color = (localStorage.getItem("carga_color") == "false") ? false : true;
		descripcion_lote = localStorage.getItem("descripcion_lote"), descripcion_talla = localStorage.getItem("descripcion_talla"), descripcion_color = localStorage.getItem("descripcion_color");

		$("#GridProductosSeleccionados").dxDataGrid({
			dataSource: lista_seleccion,
			noDataText: "No se encontraron productos seleccionados.",
			showColumnLines: false,
			showRowLines: false,
			rowAlternationEnabled: false,
			showBorders: false,
			paging: {
				pageSize: 5
			},
			pager: {
				showPageSizeSelector: true,
				allowedPageSizes: [5, 10, 15, 20],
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
			columns: [
			{
				width: 100,
				cssClass: "hidden-xs",
				allowFiltering: false,
				allowSorting: false,
				cellTemplate: function (container, options) {

					var imagen_producto = $rootScope.GestionarImgPresentacion(options.data.ImagenPresentacion);
					$("<div>").append($("<img height='80px' width='100%' src='" + imagen_producto + "'>")).appendTo(container);
				}
			},
			{
				cssClass: "col-md-3 col-xs-6",
				caption: "Descripción",
				//dataField: "DescripcionProducto",
				cellTemplate: function (container, options) {
					$("<div>").append($("<label>" + options.data.DescripcionProducto + "</label>")).appendTo(container);


					if (options.data.TipoCodigoPrducto == 0 || options.data.TipoCodigoPrducto == 2) {
						$("<div style='margin-bottom: -5%'>").append($("<label class='font-size-sm text-muted'>Cód. " + options.data.CodigoProducto + "</label>")).appendTo(container);
					}
					if (options.data.TipoCodigoPrducto == 1 || options.data.TipoCodigoPrducto == 2) {
						$("<div style='margin-bottom: -5%'>").append($("<label class='font-size-sm text-muted'>Cód. " + options.data.CodigoAlterno + "</label>")).appendTo(container);
					}

					if (options.data.ManejaLote == 1) {

						//<div data-ng-show="1" class="font-size-sm text-muted"><div data-ng-show="TxtLoteCarrito" class="ng-binding">Lote L: 2</div></div>

						if (carga_lote)
							$("<div style='margin-bottom: -5%'>").append($("<label class='font-size-sm text-muted'>" + descripcion_lote + ": " + options.data.DescripcionLoteSeleccion + "</label>")).appendTo(container);

						if (carga_talla)
							$("<div style='margin-bottom: -5%'>").append($("<label class='font-size-sm text-muted'>" + descripcion_talla + ": " + options.data.DescripcionTallaSeleccion + "</label>")).appendTo(container);

						if (carga_color)
							$("<div style='margin-bottom: -5%'>").append($("<label class='font-size-sm text-muted'>" + descripcion_color + ": " + options.data.DescripcionColorSeleccion + "</label>")).appendTo(container);
					}

				}
			},
			{
				cssClass: "col-md-2 hidden-xs",
				caption: "Precio",
				alignment: "right",
				cellTemplate: function (container, options) {
					$("<div>").append(
					$("<label>" + FormatoHgi.monto(options.data.PrecioSeleccion, 2) + "</label>")
					).appendTo(container);
				}
			},
			{
				cssClass: "col-md-2 col-xs-6",
				caption: "Cantidad",
				cellTemplate: function (container, options) {

					if (options.data.ProductoAgotado == true || options.data.CantidadNoDisponible == true) {

						$rootScope.ActualizarItemTienda(options.data);

						$("<div>").append(
								$("<label style='text-align: center !important; color: red; font-weight: 600; background: rgba(255, 255, 255,0.8);	font-size: 10px; text-transform: uppercase;	transition: all 0.3s ease-out;'>" + options.data.MensajeDisponibilidad + "</label>")
							.removeClass("dx-button dx-button-normal dx-widget"))
							.append($(""))
							.appendTo(container);

					} else {
						$("<div>").append(
						$("<label></label>").dxNumberBox({
							showSpinButtons: true,
							min: 1,
							value: options.data.CantidadProducto,
							disabled: (options.data.SaldoInventario < 0) ? true : false,
							onValueChanged: function (data) {

								//var nombre_control = "Plantilla" + sessionStorage.getItem("PlantillaEcommerce") + options.data.CodigoControl;

								var cantidad_item = data.value;

								var item_procesar = null;

								for (var i = 0; i < lista_seleccion.length; i++) {

									//var id_dxNumber = "CantPlantilla" + sessionStorage.getItem("PlantillaEcommerce") + lista_seleccion[i].CodigoControl;

									if (lista_seleccion[i].ManejaLote == 0) {
										if (lista_seleccion[i].CodigoProducto == options.data.CodigoProducto) {
											item_procesar = lista_seleccion[i];
											break;
										}
									}
									else if (lista_seleccion[i].ManejaLote == 1) {
										if (lista_seleccion[i].CodigoProducto == options.data.CodigoProducto
										&& lista_seleccion[i].CodigoLoteSeleccion == options.data.CodigoLoteSeleccion
										&& lista_seleccion[i].CodigoTallaSeleccion == options.data.CodigoTallaSeleccion
										&& lista_seleccion[i].CodigoColorSeleccion == options.data.CodigoColorSeleccion) {
											item_procesar = lista_seleccion[i];
											break;
										}
									}
								}

								if (item_procesar != null) {
									//Valida si la cantidad es diferente de la actual y actualiza.
									if (options.data.CantidadProducto != cantidad_item) {

										var cantidad_anterior = lista_seleccion[i].CantidadProducto;

										lista_seleccion[i].CantidadProducto = cantidad_item;
										lista_seleccion[i].PrecioTotal = cantidad_item * lista_seleccion[i].PrecioSeleccion;

										SrvProductos.ValidarCantProductoEcommerce(lista_seleccion[i]).then(function (data) {

											if (data.ProductoAgotado) {

												lista_seleccion[i].ClaveSeguridad = data.ClaveSeguridad;
												lista_seleccion[i].CantidadProducto = cantidad_anterior;
												lista_seleccion[i].PrecioTotal = cantidad_anterior * lista_seleccion[i].PrecioSeleccion;
												lista_seleccion[i].ProductoAgotado = data.ProductoAgotado;
												lista_seleccion[i].CantidadNoDisponible = data.CantidadNoDisponible;
												lista_seleccion[i].MensajeDisponibilidad = data.MensajeDisponibilidad;
												lista_seleccion[i].SaldoInventario = data.SaldoInventario;

												localStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));

												$rootScope.ActualizarItemTienda(data);
												$rootScope.CargarResumenCarrito();

												LoadNoty('danger', "El producto " + options.data.CodigoProducto + " - " + options.data.DescripcionProducto + " se encuentra AGOTADO.");

											} else if (data.CantidadNoDisponible) {

												lista_seleccion[i].CantidadProducto = cantidad_anterior;
												lista_seleccion[i].PrecioTotal = cantidad_anterior * lista_seleccion[i].PrecioSeleccion;

												localStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));
												$rootScope.CargarResumenCarrito();

												LoadNoty('warning', "El producto " + options.data.CodigoProducto + " - " + options.data.DescripcionProducto + " no se encuentra disponible en la cantidad ingresada.");

											} else {

												var valor_total = FormatoHgi.monto(options.data.PrecioSeleccion * cantidad_item, 2);

												var codigo_control = options.data.CodigoControl;

												if (options.data.ManejaLote == 1) {
													if (carga_lote)
														codigo_control += options.data.CodigoLoteSeleccion;

													if (carga_talla)
														codigo_control += options.data.CodigoTallaSeleccion;

													if (carga_color)
														codigo_control += options.data.CodigoColorSeleccion;
												}

												$('#ValorTotal' + codigo_control).text(valor_total);

												CargarValores();

												lista_seleccion[i].ClaveSeguridad = data.ClaveSeguridad;

												localStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));
												$rootScope.CargarResumenCarrito();

												LoadNoty('info', "La cantidad del producto " + options.data.CodigoProducto + " - " + options.data.DescripcionProducto + " ha sido actualizado.");

											}
										});
									}
								}

							}
						})).appendTo(container);
					}


				}
			},
			{
				cssClass: "col-md-2 hidden-xs",
				caption: "Total",
				alignment: "right",
				cellTemplate: function (container, options) {
					var valor_total = options.data.CantidadProducto * options.data.PrecioSeleccion;

					var codigo_control = options.data.CodigoControl;

					if (options.data.ManejaLote == 1) {
						if (carga_lote)
							codigo_control += options.data.CodigoLoteSeleccion;

						if (carga_talla)
							codigo_control += options.data.CodigoTallaSeleccion;

						if (carga_color)
							codigo_control += options.data.CodigoColorSeleccion;
					}


					$("<div>").append(
					$("<label id='ValorTotal" + codigo_control + "'>" + FormatoHgi.monto(options.data.PrecioTotal, 0) + "</label>")
					).appendTo(container);
				}
			},
			{
				cssClass: "col-md-2 hidden-xs",
				alignment: "right",
				cellTemplate: function (container, options) {

					$("<div>").append(
					$("<a id=Eliminar" + options.data.CodigoControl + "' style='display: inline-block; margin-right:10px; text-decoration: none; font-size: 20px;' title='Eliminar' class='dx-link dx-link-edit dx-icon-trash' ></a>&nbsp;&nbsp;").dxButton({
						elementAttr: { title: "Eliminar" },
						value: options.data.CantidadProducto,
						onClick: function () {
							$rootScope.EliminarItemCarrito(options.data, true);
						}
					}).removeClass("dx-button dx-button-normal dx-widget")).append($("")).appendTo(container);

				}
			}
			]
		});

		CargarValores();
	}

	$rootScope.FinalizarOrden = function () {

		if (sessionStorage.getItem("IdUser") != null && sessionStorage.getItem("IdUser") != undefined) {
			$rootScope.PedidoEnCurso();
		} else {
			$rootScope.ValidarExitenciaComprador();
		}
	}

	function CargarValores() {

		var total_compra = 0;

		for (var i = 0; i < lista_seleccion.length; i++) {
			if (lista_seleccion[i].ProductoAgotado == false && lista_seleccion[i].CantidadNoDisponible == false) {
				total_compra = total_compra + lista_seleccion[i].PrecioTotal;
			}
		}

		$('#TotalOrden').text("$ " + FormatoHgi.monto(total_compra, 2));
	}

});


