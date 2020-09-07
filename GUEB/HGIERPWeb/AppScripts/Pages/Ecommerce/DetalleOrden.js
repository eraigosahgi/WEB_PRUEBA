app.controller('ControllerDetalleOrden', function ControllerDetalleOrden($scope, $rootScope, $http, $location) {

	var lista_seleccion = [];

	$rootScope.ConsultarDetalleOrden = function () {

		var seleccion_session = sessionStorage.getItem("SeleccionEcommerce");

		if (seleccion_session == null || seleccion_session == undefined || seleccion_session == '') {

			LoadSwalBasic('info', 'Notificación', 'Debe seleccionar al menos un producto para continuar.', 'btn btn-info', 'Aceptar');
			$("#ListaProductosEcommerce").show();
			$("#PnlDetalleOrden").hide();
		} else {

			$("#ListaProductosEcommerce").hide();
			$("#PnlDetalleOrden").show();
			lista_seleccion = lista_seleccion = JSON.parse(seleccion_session);
			$rootScope.CargarDatos();
		}

	}

	$("#btnCerrarDetalleOrden").dxButton({
		type: 'default',
		icon: 'close',
		useSubmitBehavior: false,
		onClick: function (e) {

		}
	});

	$scope.CerrarDetalle = function () {
		$("#ListaProductosEcommerce").show();
		$("#PnlDetalleOrden").hide();
	}

	$scope.FinalizarCompra = function () {		
		$("#PnlConfirmarCompra").show();
		$("#PnlDetalleOrden").hide();
		$rootScope.ConfirmarCompraCargarResumenCarrito();
	}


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
					if (options.column.dataField == "PrecioTotal" || options.column.dataField == "PrecioProducto") {
						if (fieldData != undefined) {
							var resultado = FormatoHgi.monto(fieldData, 2);
							options.cellElement.html(resultado);
						}
					}
				} catch (err) { }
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
						$("<label>" + FormatoHgi.monto(options.data.PrecioProducto, 2) + "</label>")
						).appendTo(container);
					}
				},
				{
					cssClass: "col-md-2 col-xs-6",
					caption: "Cantidad",
					cellTemplate: function (container, options) {

						$("<div>").append(
						$("<label></label>").dxNumberBox({
							showSpinButtons: true,
							min: 1,
							value: options.data.CantidadProducto,
							disabled: (options.data.SaldoFinal < 0) ? true : false,
							onValueChanged: function (data) {

								var valor_total = FormatoHgi.monto(options.data.PrecioProducto * data.value, 2);
								$('#ValorTotal' + options.data.CodigoControl).text(valor_total);

								var nombre_control = "Plantilla" + sessionStorage.getItem("PlantillaEcommerce") + options.data.CodigoControl;
								for (var i = 0; i < lista_seleccion.length; i++) {

									if (lista_seleccion[i].CodigoProducto == options.data.CodigoProducto) {
										lista_seleccion[i].CantidadProducto = data.value;
										lista_seleccion[i].PrecioTotal = data.value * lista_seleccion[i].PrecioProducto;
										sessionStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));
										CargarValores();
										$("#Cant" + nombre_control).dxNumberBox({ value: data.value });
										$("#BtnAgregar" + nombre_control).click();
										break;
									}
								}
							}
						})).appendTo(container);
					}
				},
				{
					cssClass: "col-md-2 hidden-xs",
					caption: "Total",
					alignment: "right",
					cellTemplate: function (container, options) {
						var valor_total = options.data.CantidadProducto * options.data.PrecioProducto;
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
												lista_seleccion[i].PrecioTotal = 0 * lista_seleccion[i].PrecioProducto;
												sessionStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion));

												var nombre_control = "Plantilla" + sessionStorage.getItem("PlantillaEcommerce") + options.data.CodigoControl;
												$("#BtnAgregar" + nombre_control).click();
												$rootScope.ConsultarDetalleOrden();
												swal.close();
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


	function CargarValores() {

		var subtotal = 0, total_iva = 0, total_compra = 0, total_dto = 0;

		for (var i = 0; i < lista_seleccion.length; i++) {
			total_iva = total_iva + (lista_seleccion[i].CantidadProducto * lista_seleccion[i].ValorIva);
			total_compra = total_compra + lista_seleccion[i].PrecioTotal;
			total_dto = total_dto + (lista_seleccion[i].CantidadProducto * lista_seleccion[i].ValorDescuento);
			subtotal = total_compra - total_iva;
		}

		$('#SubtotalCompra').text("$ " + FormatoHgi.monto(subtotal, 2));
		$('#IvaCompra').text("$ " + FormatoHgi.monto(total_iva, 2));
		$('#TotalOrden').text("$ " + FormatoHgi.monto(total_compra, 2));
	}

});

