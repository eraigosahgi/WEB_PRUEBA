app.controller('ControllerMisPedidos', function ControllerMisPedidos($scope, $rootScope, $http, $location, SrvEcommerceDoc, SrvDatosFijos, SrvProductos) {

	$rootScope.CargarPedidosComprador = function () {

		$rootScope.OcultarPaneles();
		$("#PnlMenuMisPedidos").show();
		$rootScope.CrearMenu();

		SrvDatosFijos.ConsultarEstadosCompra().then(function (data) {

			var lista_estados = [];

			for (var i = 0; i < data.length; i++) {

				var item = { id: data[i].Codigo, text: data[i].Descripcion, icon: "spinright", };
				lista_estados.push(item);
			}

			$("#MenuEstadosPedidos").dxTabs({
				dataSource: lista_estados,
				selectedIndex: 0,
				onItemClick: function (e) {

					CargarPedidosEstado(e.itemData.id);
				}
			});

			CargarPedidosEstado(data[0].Codigo);

		}, function errorCallback(response) {
			$('#wait').hide();
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});

		});


	}

	function CargarPedidosEstado(estado) {
		$scope.MensajeEstadosPedido = null;
		$scope.ListaPedidosComprador = null;
		SrvEcommerceDoc.ObtenerDocumentoComprador(sessionStorage.getItem("IdUser"), estado).then(function (data) {

			if (data.length > 0)
				$scope.ListaPedidosComprador = data;
			else
				$scope.MensajeEstadosPedido = "No se encontraron pedidos para el estado indicado.";

		}, function errorCallback(response) {
			$('#wait').hide();
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});

		});
	}

	//Construye los botones decada pedido, según el estado del pago
	$scope.CargarBotonesMisPedidos = function () {

		var lista_pedidos = [];
		lista_pedidos = $scope.ListaPedidosComprador;

		for (var i = 0; i < lista_pedidos.length; i++) {

			var btn_texto = (lista_pedidos[i].IntEstadoPagoE == -1) ? "Pagar"
			: (lista_pedidos[i].IntEstadoPagoE == 888 || lista_pedidos[i].IntEstadoPagoE == 999) ? "Validar Pago"
			: "Repetir Pedido";

			var btn_icon = (lista_pedidos[i].IntEstadoPagoE == -1) ? "money"
			: (lista_pedidos[i].IntEstadoPagoE == 888 || lista_pedidos[i].IntEstadoPagoE == 999) ? "check"
			: "repeat";

			$("#BtnProcesoPedido" + lista_pedidos[i].Guid).dxButton({
				type: 'default',
				icon: btn_icon,
				text: btn_texto,
				useSubmitBehavior: false,
			});

			$("#BtnDetallesPedido" + lista_pedidos[i].Guid).dxButton({
				type: 'Normal',
				icon: 'detailslayout',
				//text: 'Detalles',
				useSubmitBehavior: false,
			});

			if (lista_pedidos[i].IntEstadoPagoE == -1) {
				$("#BtnCancelarPedido" + lista_pedidos[i].Guid).dxButton({
					type: 'default',
					icon: '',
					text: 'Cancelar',
					disabled: (lista_pedidos[i].IntEstadoPagoE == 888) ? true : false,
					useSubmitBehavior: false,
				});
			}

		}
	}

	$scope.ProcesarPedido = function (datos) {

		if (datos.IntEstadoPagoE == -1) {

			$scope.IniciarPago(datos);
		}
		else if (datos.IntEstadoPagoE == 888 || datos.IntEstadoPagoE == 999) {
			$rootScope.OcultarPaneles();
			$("#PnlDetalleCompra").show();

			if (sessionStorage.getItem("IdUser") != null && sessionStorage.getItem("IdUser") != undefined)
				$rootScope.CrearMenu();

			sessionStorage.setItem("ref_doc", datos.Guid)

			$rootScope.VerificarPago();
		}
		else if (datos.IntEstadoPagoE == 1 || datos.IntEstadoPagoE == 0) {

			//Recalcular detalles del pedido
			var datos_recalcular = {
				id_comprador: sessionStorage.getItem("IdUser"),
				seleccion_carrito: datos.StrDataCarroCompras,
				precio_tercero: true,
				ip_imagenes: sessionStorage.getItem("RutaServicios"),
			};

			SrvEcommerceDoc.RecalcularListaSeleccion(datos_recalcular).then(function (response) {

				//almacenar resultado en sessionStorage
				if (response != null && response != "") {

					var lista_seleccion_nueva = [], lista_productos = [];
					lista_productos = JSON.parse(response);

					for (var i = 0; i < lista_productos.length; i++) {
						lista_seleccion_nueva.push(lista_productos[i]);
					}

					localStorage.setItem("SeleccionEcommerce", JSON.stringify(lista_seleccion_nueva));

					LoadSwalBasic('success', 'Notificación', 'Los productos han sido cargados con éxito al carrito de compras.', 'btn btn-info', 'Aceptar');

					//recargar Carrito
					$rootScope.CargarResumenCarrito();
				}
			});
		}
	}

	$scope.VerDetalles = function (datos) {

		SrvEcommerceDoc.ObtenerDetallePedido(datos.Guid).then(function (data) {
			if (data != null || data != undefined) {

				if (datos.IntEstadoPedido == 3) {
					$("#DivModalDetallesCompra").show();

					if (data.TransaccionDocumento != "" && data.NumeroDocumento > 0) {
						$('#LblDetDocNumeroDocumento').text(data.TransaccionDocumento + " - " + data.NumeroDocumento);
						$('#LblDetDocFechaDocumento').text(data.FechaDocumento);
					}

					if (data.GuiaTransportadora != null) {
						$('#LblDetDocGuia').removeClass('text-danger');
						$('#LblDetDocGuia').text(data.GuiaTransportadora);
						$('#LblDetDocTransportadora').text(data.DescripcionTransportadora);
					} else {

						$('#LblDetDocGuia').addClass('text-danger');
						$('#LblDetDocGuia').text("No Programado");
						$('#LblDetDocTransportadora').text("");
					}

					if (data.CiudadEntrega != null) {
						$('#LblDetDocDireccionEntrega').removeClass('text-danger');
						$('#LblDetDocDireccionEntrega').text(data.DireccionEntrega);

						var ciudad = data.CiudadEntrega;

						if (data.DepartamentoEntrega)
							ciudad = ciudad + " / " + data.DepartamentoEntrega;

						$('#LblDetDocCiudadEntrega').text(ciudad);
					} else {
						$('#LblDetDocDireccionEntrega').addClass('text-danger');
						$('#LblDetDocDireccionEntrega').text("No Programado");
						$('#LblDetDocCiudadEntrega').text("");
					}

					if (data.FechaEntrega != null) {
						$('#LblDetDocFechaEntrega').removeClass('text-danger');
						$('#LblDetDocFechaEntrega').text(data.FechaEntrega);
						$('#LblDetDocFechaEntregaMsg').text(data.MensajeFechaEntrega);
					} else {
						$('#LblDetDocFechaEntrega').addClass('text-danger');
						$('#LblDetDocFechaEntrega').text("No Programado");
						$('#LblDetDocFechaEntregaMsg').text("");
					}

				} else {
					$("#DivModalDetallesCompra").hide();
				}


				$('#LblDetDocValorDocumento').text(FormatoHgi.monto(datos.ValorCompra, ptro_gen_valor_decimales));
				$('#LblDetDocValorEnvio').text(FormatoHgi.monto(data.ValorEnvio, ptro_gen_valor_decimales));

				var valor_total = datos.ValorCompra + data.ValorEnvio;
				$('#LblDetDocTotalCompra').text(FormatoHgi.monto(valor_total, ptro_gen_valor_decimales));
			}
		});

		var lista_detalles_pedido = [];
		lista_detalles_pedido = JSON.parse(datos.StrDataCarroCompras);
		$scope.DetallesPedidoComprador = lista_detalles_pedido;
		abrirModal('modal_detalles_pedido_ecommerce');
	}

	$scope.IniciarPago = function (datos) {

		SrvProductos.ValidarListaEcommerce(JSON.parse(datos.StrDataCarroCompras)).then(function (data) {
			var lista_items = data;
			$scope.DetallePedidoPagoDirecto = lista_items;

			$("#BtnPagarPedidoConfirmado").dxButton({
				type: 'default',
				text: 'Continuar',
				icon: 'arrowright',
				useSubmitBehavior: false,
				onClick: function (data) {

					var datos_item = {
						Guid: datos.Guid,
						DatFecha: datos.DatFecha,
						StrDataComprador: datos.StrDataComprador,
						StrDataCarroCompras: JSON.stringify(lista_items),
						StrDataPagoE: datos.StrDataPagoE,
						IntEstadoPagoE: datos.IntEstadoPagoE,
						StrObservaciones: datos.StrObservaciones,
						IntEmpresa: datos.IntEmpresa,
						IntTransaccion: datos.IntTransaccion,
						IntDocumento: datos.IntDocumento,
						GuidComprador: datos.GuidComprador,
						GuidDocumento: datos.GuidDocumento,
						DatFechaDocumento: datos.DatFechaDocumento,
						IntEstadoPedido: datos.IntEstadoPedido,
					};

					SrvEcommerceDoc.Actualizar(datos_item).then(function (data) {
						SrvEcommerceDoc.IniciarPago(datos.Guid, sessionStorage.getItem("TipoEntrega")).then(function (data) {
							window.location.replace(data);
						});
					});
				}
			});

			var total_compra = 0;

			for (var i = 0; i < lista_items.length; i++) {
				if (lista_items[i].ProductoAgotado == false && lista_items[i].CantidadNoDisponible == false) {
					total_compra = total_compra + lista_items[i].PrecioTotal;
				}
			}

			$('#TotalPagoDirecto').text("$ " + FormatoHgi.monto(total_compra, 2));

			abrirModal('modal_detalles_pago_directo_ecommerce');

		});
	}

	$scope.CancelarPedido = function (datos) {
		SrvEcommerceDoc.CancelarPedido(datos.Guid).then(function (data) {

			if (datos.Guid == sessionStorage.getItem("IdCompra")) {
				localStorage.removeItem("SeleccionEcommerce");
				sessionStorage.removeItem("IdCompra");
				$rootScope.CargarResumenCarrito();
			}

			LoadSwalBasic('success', 'Notificación', 'Tu Pedido ha sido cancelado con éxito.', 'btn btn-info', 'Aceptar');
			ActualizarLista(data, true);
		});
	}

	function ActualizarLista(doc_ecommerce, eliminar_item) {
		var lista_pedidos = [];
		lista_pedidos = $scope.ListaPedidosComprador

		for (var i = 0; i < lista_pedidos.length; i++) {
			if (doc_ecommerce.Guid == lista_pedidos[i].Guid) {
				if (eliminar_item == false) {
					lista_pedidos[i].DatFecha = doc_ecommerce.DatFecha;
					lista_pedidos[i].DatFechaDocumento = doc_ecommerce.DatFechaDocumento;
					lista_pedidos[i].Guid = doc_ecommerce.Guid;
					lista_pedidos[i].GuidComprador = doc_ecommerce.GuidComprador;
					lista_pedidos[i].GuidDocumento = doc_ecommerce.GuidDocumento;
					lista_pedidos[i].IntDocumento = doc_ecommerce.IntDocumento;
					lista_pedidos[i].IntEmpresa = doc_ecommerce.IntEmpresa;
					lista_pedidos[i].IntEstadoPagoE = doc_ecommerce.IntEstadoPagoE;
					lista_pedidos[i].IntTransaccion = doc_ecommerce.IntTransaccion;
					lista_pedidos[i].StrDataCarroCompras = doc_ecommerce.StrDataCarroCompras;
					lista_pedidos[i].StrDataComprador = doc_ecommerce.StrDataComprador;
					lista_pedidos[i].StrDataPagoE = doc_ecommerce.StrDataPagoE;
					lista_pedidos[i].StrObservaciones = doc_ecommerce.StrObservaciones
					lista_pedidos[i].ValorCompra = doc_ecommerce.ValorCompra
					lista_pedidos[i].DatosPago = doc_ecommerce.DatosPago
					lista_pedidos[i].IntEstadoPedido = doc_ecommerce.IntEstadoPedido
					lista_pedidos[i].DesEstadoPedido = doc_ecommerce.DesEstadoPedido
				} else {
					lista_pedidos.splice(i, 1);
				}

				break;
			}
		}

		if (lista_pedidos.length > 0)
			$scope.ListaPedidosComprador = lista_pedidos;
		else
			$scope.MensajeEstadosPedido = "No se encontraron pedidos para el estado indicado.";
	}

	$scope.ClassEstadoPedido = function (datos) {
		if (datos.IntEstadoPedido == 0 || datos.IntEstadoPedido == 4)
			return "bg-danger"
		else if (datos.IntEstadoPedido == 1)
			return "bg-grey";
		else if (datos.IntEstadoPedido == 2)
			return "bg-primary";
		else if (datos.IntEstadoPedido == 3)
			return "bg-success";
	}

});