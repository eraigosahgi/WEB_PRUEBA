app.controller('ControllerPedidoEnCurso', function ControllerPedidoEnCurso($scope, $rootScope, $http, $location, SrvEcommerceDoc, SrvEnvios) {

	var carga_lote = false, carga_talla = false, carga_color = false, lista_seleccion = [];
	var descripcion_lote = "Lote", descripcion_talla = "Talla", descripcion_color = "Color";

	$rootScope.SeleccionEnvioPedidoCurso = function (tipo_seleccion) {

		var valor_envio = 0, total_compra = 0;
		$scope.DescripcionTipoEnvio = "";

		if (tipo_seleccion != undefined && tipo_seleccion != null) {

			sessionStorage.setItem("TipoEntrega", tipo_seleccion);

			var lista_seleccion = JSON.parse(localStorage.getItem("SeleccionEcommerce"));

			if (lista_seleccion != null) {
				for (var i = 0; i < lista_seleccion.length; i++) {
					if (lista_seleccion[i].ProductoAgotado == false && lista_seleccion[i].CantidadNoDisponible == false)
						total_compra = total_compra + lista_seleccion[i].PrecioTotal;
				}
			}

			if (tipo_seleccion == 1) {
				valor_envio = 0;

				$scope.DescripcionTipoEnvio = "(Recoger en Tienda)";
				$('#PedidoCurso_ValorEnvio').removeClass('text-danger');
				$('#PedidoCurso_ValorEnvio').text(FormatoHgi.monto(valor_envio, 2));

				$('#PedidoCurso_TotalCompra').text(FormatoHgi.monto(total_compra, 2));

			} else {
				SrvEnvios.CotizarEnvio(localStorage.getItem("SeleccionEcommerce"), sessionStorage.getItem("IdCompra"), 1, "").then(function (data) {
					valor_envio = data.shippingCost;

					$scope.DescripcionTipoEnvio = "(Envío a Domicilio)";
					$('#PedidoCurso_ValorEnvio').removeClass('text-danger');
					$('#PedidoCurso_ValorEnvio').text(FormatoHgi.monto(valor_envio, 2));

					$('#PedidoCurso_ValorEnvio').removeClass('text-danger');
					$('#PedidoCurso_ValorEnvio').text(FormatoHgi.monto(valor_envio, 2));

					var valor_total_compra = total_compra + valor_envio;

					$('#PedidoCurso_TotalCompra').text(FormatoHgi.monto(valor_total_compra, 2));

				}, function errorCallback(response) {
					$('#wait').hide();
					swal.fire({
						title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
					});
				});
			}
		} else {
			sessionStorage.removeItem("TipoEntrega");
			DatosEnvioPedidoCurso();
		}
	}

	DatosEnvioPedidoCurso();

	function BtnPagarDetalleAuth() {

		var inicia_pago = true;

		if (sessionStorage.getItem("ManejaEnvio") == "true" && sessionStorage.getItem("EnvioGratis") == "false") {
			var tipo_entrega = sessionStorage.getItem("TipoEntrega");

			if (tipo_entrega == undefined) {
				inicia_pago = false;
				LoadSwalBasic('warning', 'Notificación', 'Debe seleccionar el Método de Entrega', 'btn btn-warning', 'Aceptar');
			}
		}

		if (inicia_pago) {
			SrvEcommerceDoc.IniciarPago(sessionStorage.getItem("IdCompra"), sessionStorage.getItem("TipoEntrega")).then(function (data) {
				sessionStorage.removeItem("TipoEntrega");
				window.location.replace(data);
			});
		}
	}

	function BtnConfirmarDetalleAuth() {

		var TblEcommerceDoc =
				{
					StrDataCarroCompras: JSON.stringify($scope.SeleccionProductos),
					GuidComprador: sessionStorage.getItem("IdUser"),
					StrObservaciones: $("#txtObservacionesCompraAuth").dxTextArea("instance").option().value
				}

		SrvEcommerceDoc.Guardar(TblEcommerceDoc).then(function (data) {

			carga_lote = (localStorage.getItem("carga_lote") == "false") ? false : true;
			carga_talla = (localStorage.getItem("carga_talla") == "false") ? false : true;
			carga_color = (localStorage.getItem("carga_color") == "false") ? false : true;
			descripcion_lote = localStorage.getItem("descripcion_lote"), descripcion_talla = localStorage.getItem("descripcion_talla"), descripcion_color = localStorage.getItem("descripcion_color");

			sessionStorage.setItem("IdCompra", data.Guid);

			localStorage.setItem("SeleccionEcommerce", data.StrDataCarroCompras);

			var lista_seleccion = [], total_compra = 0;

			lista_seleccion = lista_seleccion = JSON.parse(data.StrDataCarroCompras);

			$scope.TxtLoteCarrito = carga_lote;
			$scope.TxtTallaCarrito = carga_talla;
			$scope.TxtColorCarrito = carga_color;

			if (carga_lote) {
				$scope.DescripcionLote = descripcion_lote;
			}

			if (carga_talla) {
				$scope.DescripcionTalla = descripcion_talla;
			}

			if (carga_color) {
				$scope.DescripcionColor = descripcion_color;
			}

			$scope.DetallePedidoCurso = lista_seleccion;

			for (var i = 0; i < lista_seleccion.length; i++) {
				if (lista_seleccion[i].ProductoAgotado == false && lista_seleccion[i].CantidadNoDisponible == false)
					total_compra = total_compra + lista_seleccion[i].PrecioTotal;
			}

			$('#PedidoCurso_TotalCompra').text("$ " + FormatoHgi.monto(total_compra, 2));

			$("#BtnPagarDetalleAuth").dxButton({
				visible: true,
			});

			$("#BtnCancelarPDetalleAuth").dxButton({
				visible: true,
			});

			$("#BtnConfirmarDetalleAuth").dxButton({
				visible: false,
			});

			$("#BtnContinuarDetalleAuth").dxButton({
				visible: false,
			});

			DatosEnvioPedidoCurso();

		}, function errorCallback(response) {
			$rootScope.OcultarPaneles();
			$('#wait').hide();
			$("#PnlConfirmarCompra").hide();
			$("#ListaProductosEcommerce").show();
			localStorage.removeItem("SeleccionEcommerce");
			$rootScope.CargarResumenCarrito();
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});
		});
	}

	$("#BtnContinuarDetalleAuth").dxButton({
		tabIndex: 10012,
		type: 'default',
		icon: 'cart',
		text: 'Seguir Comprando',
		visible: (sessionStorage.getItem("IdCompra") == undefined || sessionStorage.getItem("IdCompra") == null) ? true : false,
		onClick: function () {
			$rootScope.CerrarFormulario();
		}
	});

	$("#BtnPagarDetalleAuth").dxButton({
		tabIndex: 10012,
		icon: 'money',
		text: "Generar Pago",
		type: "default",
		visible: (sessionStorage.getItem("IdCompra") == undefined || sessionStorage.getItem("IdCompra") == null) ? false : true,
		onClick: function () {
			BtnPagarDetalleAuth();
		}
	});

	$("#BtnCancelarPDetalleAuth").dxButton({
		tabIndex: 10013,
		icon: 'clear',
		text: "Cancelar Compra",
		type: "default",
		visible: (sessionStorage.getItem("IdCompra") == undefined || sessionStorage.getItem("IdCompra") == null) ? false : true,
		onClick: function () {

			SrvEcommerceDoc.CancelarPedido(sessionStorage.getItem("IdCompra")).then(function (data) {

				sessionStorage.removeItem("IdCompra");
				sessionStorage.removeItem("DatosComprador");
				sessionStorage.removeItem("TipoEntrega");

				$("#BtnPagarDetalleAuth").dxButton({ visible: false });
				$("#BtnCancelarPDetalleAuth").dxButton({ visible: false });
				$("#BtnConfirmarDetalleAuth").dxButton({ visible: true });
				$("#BtnContinuarDetalleAuth").dxButton({ visible: true });

				$rootScope.PedidoEnCurso();

				LoadSwalBasic('success', 'Notificación', 'Tu Pedido ha sido cancelado con éxito.', 'btn btn-info', 'Aceptar');
			});

			
		}
	});

	$("#BtnConfirmarDetalleAuth").dxButton({
		tabIndex: 10013,
		icon: 'todo',
		text: "Confirmar Pedido",
		type: "default",
		visible: true,
		visible: (sessionStorage.getItem("IdCompra") == undefined || sessionStorage.getItem("IdCompra") == null) ? true : false,
		onClick: function (e) {
			BtnConfirmarDetalleAuth();
		}
	});

	function DatosEnvioPedidoCurso() {
		var idCompra = sessionStorage.getItem("IdCompra");

		if (idCompra == null || idCompra == undefined) {
			$("#DivPedidoCurso_SeleccionarEnvio").hide();
		} else {
			$("#DivPedidoCurso_SeleccionarEnvio").show();
		}

		var total_compra = 0;

		lista_seleccion = lista_seleccion = JSON.parse(localStorage.getItem("SeleccionEcommerce"));
		$scope.DetallePedidoCurso = lista_seleccion;

		if (lista_seleccion != null) {
			for (var i = 0; i < lista_seleccion.length; i++) {
				if (lista_seleccion[i].ProductoAgotado == false && lista_seleccion[i].CantidadNoDisponible == false)
					total_compra = total_compra + lista_seleccion[i].PrecioTotal;
			}
		}

		if (sessionStorage.getItem("ManejaEnvio") == "true") {

			if (sessionStorage.getItem("EnvioGratis") == "true") {
				$('#PedidoCurso_ValorEnvio').addClass('text-danger');
				$('#PedidoCurso_ValorEnvio').text("Envío Gratis");

				$("#DivPedidoCurso_SeleccionarEnvio").hide();
			} else {

				if (sessionStorage.getItem("RecoleccionTienda") == "true")
					$("#DivPedidoCurso_RecogerTienda").show();
				else
					$("#DivPedidoCurso_RecogerTienda").hide();

				$('#PedidoCurso_ValorEnvio').addClass('text-danger');
				$('#PedidoCurso_ValorEnvio').text("A Calcular");

				var tipo_entrega = sessionStorage.getItem("TipoEntrega");

				if (tipo_entrega != undefined) {
					$rootScope.SeleccionEnvioPedidoCurso(tipo_entrega);
				}
			}

			$("#PedidoCurso_VlrEnvio").show();

		} else {
			$("#PedidoCurso_VlrEnvio").hide();
			$("#DivPedidoCurso_SeleccionarEnvio").hide();
		}
	}



});
