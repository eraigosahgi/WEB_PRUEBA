var app = angular.module('app', ['dx', "ngRoute", 'AppSrvLicenciamiento', 'AppSrvAutenticacion']);
app.controller('ControllerInicioEcommerce', function ControllerCarroCompras($scope, $rootScope, $http, $location, SrvLicenciamiento, SrvAutenticacion) {

	$('#TxtMensajeTituloEcommerce').text("¡Bienvenido!");
	$('#TxtMensajeContenidoEcommerce').text("En breve serás direccionado a nuestra Tienda Virtual.");

	sessionStorage.clear();

	$('#ImgBienvenidaInicioEcommerce').show();
	$('#ImgMensajeInicioEcommerce').hide();


	try {
		var id_empresa = ObtenerParametroGet("ID");
		var ref_doc = ObtenerParametroGet("ref_doc");

		if (id_empresa != "") {

			SrvLicenciamiento.ValidacionLicenciaEcommerce(id_empresa).then(function (respuesta_licencia) {

				try {

					if (respuesta_licencia != null) {
						if (respuesta_licencia.Notificacion != null) {
							if (respuesta_licencia.Notificacion.Codigo != 0) {
								throw new Error(respuesta_licencia.Notificacion.Mensaje);
							}
						}

						if (respuesta_licencia.DatosAdicionales != null) {
							if (respuesta_licencia.DatosAdicionales.RutaServiciosWeb == null || respuesta_licencia.DatosAdicionales.RutaServiciosWeb == "")
								throw new Error("No se encontró una dirección IP configurada en la licencia de uso del producto.");
							else {
								sessionStorage.setItem("RutaServicios", respuesta_licencia.DatosAdicionales.RutaServiciosWeb);
								//Obtiene la versión de la base de datos del cliente para realizar la redirección al subdominio correspondiente.
								SrvLicenciamiento.RegistroClienteEcommerce(respuesta_licencia).then(function (registro_bd) {

									if (registro_bd != null) {

										SrvLicenciamiento.RutaVersionEcommerce(registro_bd.IntVersionBd, respuesta_licencia.IdentificacionEmpresa).then(function (ruta_redireccion) {

											if (ruta_redireccion != null) {

												ruta_redireccion = ruta_redireccion + "?ID=" + respuesta_licencia.IdentificacionEmpresa + "&IP=@" + respuesta_licencia.DatosAdicionales.RutaServiciosWeb;
																								
												if (ref_doc != "")
													ruta_redireccion = ruta_redireccion + "&ref_doc=" + ref_doc;

												window.location.assign(ruta_redireccion);
											} else
												throw new Error("La plataforma no se encuentra disponible en su versión actual.");

										}, function errorCallback(response) {
											CargarMensaje(response);
										});
									}
									else
										throw new Error("No se ha encontrado una configuración para el ingreso a la plataforma.");


								}, function errorCallback(response) {
									CargarMensaje(response);
								});

							}
						}

					} else
						throw new Error("No se encontró la licencia de uso del producto.");

				} catch (e) {
					CargarMensaje(e.message);
				}

			});
		} else {
			throw new Error("El ID de la empresa es inválido.");
		}

	} catch (e) {
		CargarMensaje(e.message);
	}



	function CargarMensaje(mensaje) {
		$('#wait').hide();
		$('#ImgBienvenidaInicioEcommerce').hide();
		$('#ImgMensajeInicioEcommerce').show();
		$('#TxtMensajeTituloEcommerce').text("¡Lo Sentimos!");
		$('#TxtMensajeContenidoEcommerce').text(mensaje);

	}







});