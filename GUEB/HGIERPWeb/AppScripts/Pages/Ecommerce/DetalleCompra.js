app.controller('ControllerDetalleCompra', function ControllerDetalleCompra($scope, $rootScope, $http, $location, SrvEcommerceDoc) {

	$rootScope.CargarDetalleCompra = function () {

		sessionStorage.removeItem("IdCompra");
		sessionStorage.removeItem("SeleccionEcommerce");
		sessionStorage.removeItem("");
		sessionStorage.removeItem("");
		$("#ListaProductosEcommerce").hide();
		$("#PnlDetalleCompra").show();


		SrvEcommerceDoc.Obtener(ObtenerParametroGet("ref_doc")).then(function (data) {
			//Carga la información del comprador.
			var datos_comprador = JSON.parse(data.StrDataComprador);
			$('#DetalleCompra_IdComprador').text(datos_comprador.StrTipoId + " - " + datos_comprador.IntIdentificacion);
			$('#DetalleCompra_NombreComprador').text(datos_comprador.StrNombres + " " + datos_comprador.StrApellidos);
			$('#DetalleCompra_IdMail').text(datos_comprador.StrMail);
			$('#DetalleCompra_IdTelefono').text(datos_comprador.StrTelefono);
			$('#DetalleCompra_IdDireccion').text(datos_comprador.StrDireccion);

			//Carga la información de la compra
			var datos_pago = JSON.parse(data.StrDataPagoE);

			if (datos_pago.StrIdSeguridadPago != null)
				$('#DetalleCompra_IdPago').text(datos_pago.StrIdSeguridadPago);
			else
				$('#DetalleCompra_IdPago').text("N/A");

			if (datos_pago.StrPagoTransaccionCUS != "")
				$('#DetalleCompra_NTransaccion').text(datos_pago.StrPagoTransaccionCUS);
			else
				$('#DetalleCompra_NTransaccion').text("N/A");

			if (datos_pago.StrPagoDesBanco != null)
				$('#DetalleCompra_DesBanco').text(datos_pago.StrPagoDesBanco);
			else
				$('#DetalleCompra_DesBanco').text("N/A");

			$('#DetalleCompra_ValorPago').text(FormatoHgi.monto(datos_pago.IntValor, 2));
			$('#DetalleCompra_MensajePago').text(datos_pago.StrMensajeVerificacion);

			if (data.IntTransaccion != null && data.IntDocumento != null)
				$('#DetalleCompra_DocumentoGenerado').text(data.IntTransaccion + " - " + data.IntDocumento);
			else
				$('#DetalleCompra_DocumentoGenerado').text("N/A");

			$('#DetalleCompra_Observaciones').text(data.StrObservaciones);

			//Si el pago se encuentra aprobado Carga los detalles de la compra
			if (data.IntEstadoPagoE == 1) {
				$("#PnlDatosCompra").show();

				var lista_productos = JSON.parse(data.StrDataCarroCompras);
				$scope.SeleccionProductos = lista_productos;

				var subtotal = 0, total_iva = 0, total_compra = 0, total_dto = 0;

				for (var i = 0; i < lista_productos.length; i++) {
					total_iva = total_iva + (lista_productos[i].CantidadProducto * lista_productos[i].ValorIva);
					total_compra = total_compra + lista_productos[i].PrecioTotal;
					total_dto = total_dto + (lista_productos[i].CantidadProducto * lista_productos[i].ValorDescuento);
					subtotal = total_compra - total_iva;
				}

				$('#DetalleCompra_SubtotalCompra').text(FormatoHgi.monto(subtotal, 2));
				$('#DetalleCompra_IvaCompra').text(FormatoHgi.monto(total_iva, 2));
				$('#DetalleCompra_TotalCompra').text(FormatoHgi.monto(total_compra, 2));
			} else {
				$("#PnlDatosCompra").hide();
			}


		});
	}


});

