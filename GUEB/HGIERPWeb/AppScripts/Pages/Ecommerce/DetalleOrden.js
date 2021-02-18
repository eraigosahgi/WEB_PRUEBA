app.controller('ControllerDetalleOrden', function ControllerDetalleOrden($scope, $rootScope, $http, $location, SrvEcommerceComprador, SrvProcesosEcommerce, SrvProductos) {

	var lista_seleccion = [];

	$rootScope.ConsultarDetalleOrden = function () {

		var seleccion_session = sessionStorage.getItem("SeleccionEcommerce");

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
				sessionStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));
				$rootScope.CargarDatos();
				$rootScope.CargarResumenCarrito();
			});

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

	$rootScope.CargarDatos = function () {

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
					if (options.column.dataField == "PrecioTotal" || options.column.dataField == "PrecioConIva") {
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

					var imagen_producto = $rootScope.GestionarImgPresentacion(options.data.Imagenes);
					$("<div>").append($("<img height='80px' width='100%' src='" + imagen_producto + "'>")).appendTo(container);
				}
			},
			{
				cssClass: "col-md-3 col-xs-6",
				caption: "Descripción",
				dataField: "DescripcionProducto",
			},
			{
				cssClass: "col-md-2 hidden-xs",
				caption: "Precio",
				alignment: "right",
				cellTemplate: function (container, options) {
					$("<div>").append(
					$("<label>" + FormatoHgi.monto(options.data.PrecioConIva, 2) + "</label>")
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

								var nombre_control = "Plantilla" + sessionStorage.getItem("PlantillaEcommerce") + options.data.CodigoControl;

								var cantidad_item = data.value;

								for (var i = 0; i < lista_seleccion.length; i++) {

									var id_dxNumber = "CantPlantilla" + sessionStorage.getItem("PlantillaEcommerce") + lista_seleccion[i].CodigoControl;

									if (lista_seleccion[i].CodigoProducto == options.data.CodigoProducto) {

										//Valida si la cantidad es diferente de la actual y actualiza.
										if (options.data.CantidadProducto != cantidad_item) {

											var cantidad_anterior = lista_seleccion[i].CantidadProducto;

											lista_seleccion[i].CantidadProducto = cantidad_item;
											lista_seleccion[i].PrecioTotal = cantidad_item * lista_seleccion[i].PrecioConIva;

											SrvProductos.ValidarCantProductoEcommerce(lista_seleccion[i]).then(function (data) {

												if (data.ProductoAgotado) {

													lista_seleccion[i].ClaveSeguridad = data.ClaveSeguridad;
													lista_seleccion[i].CantidadProducto = cantidad_anterior;
													lista_seleccion[i].PrecioTotal = cantidad_anterior * lista_seleccion[i].PrecioConIva;
													lista_seleccion[i].ProductoAgotado = data.ProductoAgotado;
													lista_seleccion[i].CantidadNoDisponible = data.CantidadNoDisponible;
													lista_seleccion[i].MensajeDisponibilidad = data.MensajeDisponibilidad;
													lista_seleccion[i].SaldoInventario = data.SaldoInventario;

													sessionStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));

													$rootScope.ActualizarItemTienda(data);
													$rootScope.CargarResumenCarrito();

													LoadNoty('danger', "El producto " + options.data.CodigoProducto + " - " + options.data.DescripcionProducto + " se encuentra AGOTADO.");

												} else if (data.CantidadNoDisponible) {

													lista_seleccion[i].CantidadProducto = cantidad_anterior;
													lista_seleccion[i].PrecioTotal = cantidad_anterior * lista_seleccion[i].PrecioConIva;

													sessionStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));
													$rootScope.CargarResumenCarrito();

													LoadNoty('warning', "El producto " + options.data.CodigoProducto + " - " + options.data.DescripcionProducto + " no se encuentra disponible en la cantidad ingresada.");

												} else {

													var valor_total = FormatoHgi.monto(options.data.PrecioConIva * cantidad_item, 2);
													$('#ValorTotal' + options.data.CodigoControl).text(valor_total);

													CargarValores();

													lista_seleccion[i].ClaveSeguridad = data.ClaveSeguridad;

													sessionStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));
													$rootScope.CargarResumenCarrito();

													LoadNoty('info', "La cantidad del producto " + options.data.CodigoProducto + " - " + options.data.DescripcionProducto + " ha sido actualizado.");

												}
											});
										}

										break;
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
					var valor_total = options.data.CantidadProducto * options.data.PrecioConIva;
					$("<div>").append(
					$("<label id='ValorTotal" + options.data.CodigoControl + "'>" + FormatoHgi.monto(options.data.PrecioTotal, 2) + "</label>")
					).appendTo(container);
				}
			},
			{
				cssClass: "col-md-2 hidden-xs",
				alignment: "right",
				cellTemplate: function (container, options) {

					$("<div>").append(
					$("<label id=Eliminar" + options.data.CodigoControl + "' style='margin-left:5%; display: inline-block; font-size: 20px' class='dx-link dx-link-delete dx-icon-trash'></label>").dxButton({
						value: options.data.CantidadProducto,
						onClick: function (data) {
							swal.fire({
								title: 'Edición de Compra',
								text: '¿Desea eliminar el producto del carrito de compras?',
								type: 'warning',
								buttonsStyling: false,
								showCancelButton: true,
								confirmButtonText: 'Aceptar',
								cancelButtonText: 'Cancelar',
								confirmButtonClass: 'btn btn-warning',
								cancelButtonClass: 'btn btn-light',
							}).then(function (result) {
								if (result.value) {

									var i;
									var seleccion_session = [];
									seleccion_session = sessionStorage.getItem("SeleccionEcommerce");

									if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {
										i = 0;
									} else {
										i = lista_seleccion.length;
										lista_seleccion = JSON.parse(seleccion_session);
									}

									for (var i = 0; i < lista_seleccion.length; i++) {
										if (lista_seleccion[i].CodigoProducto == options.data.CodigoProducto) {
											lista_seleccion[i].CantidadProducto = 0;
											lista_seleccion[i].PrecioTotal = 0 * lista_seleccion[i].PrecioConIva;

											sessionStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));

											var nombre_control = "Plantilla" + sessionStorage.getItem("PlantillaEcommerce") + options.data.CodigoControl;
											$("#BtnAgregar" + nombre_control).click();
											$rootScope.ConsultarDetalleOrden();
											swal.close();
											break;
										}
									}
								}
							});

						}
					}).removeClass("dx-button dx-button-normal dx-widget")
					).appendTo(container);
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


