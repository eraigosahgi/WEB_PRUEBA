

app.controller('CambioPeriodoController', function CambioPeriodoController($scope, $rootScope, $location, SrvComboTabla, SrvUsuarios, SrvCalendario, SrvCalendarioNom) {

	//Se definen titulos para la pagina y su ubicación
	var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

	var fecha_nueva = new Date(datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd, 01);

	var Datos_StrMoneda;
	var Proceso = "Nuevo";
	var GrupoValidarCambioPeriodo = "GrupoValidarCambioPeriodo";

	$("#summaryCambioPeriodo").dxValidationSummary({ validationGroup: GrupoValidarCambioPeriodo });

	$rootScope.cambiarPeriodo = function () {
		Set_Anyo(datos_usuario[0].IntAnoAd);
		Set_Periodo(datos_usuario[0].IntPeriodoAd);
		Set_Empresa(datos_usuario[0].IntEmpresaAd);
		Set_Modo(String(datos_usuario[0].IntModoCo));
		$("#TxtCambioPeriodo_ValorLetras").dxTextBox({ value: (datos_usuario[0].StrMoneda == undefined || datos_usuario[0].StrMoneda == "undefined") ? "" : datos_usuario[0].StrMoneda });


		SrvCalendario.ConsultarEstado(datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd, datos_usuario[0].IntEmpresaAd).then(function (data) {

			//Actualiza_Maestro_Periodo(Datos_hgi_Periodo);
			try {
				//$("#txtCalendario_Estado").dxSwitch({ value: data.Datos.IntCerrado, disabled: !data.Activado });				
				$("#txtCalendario_Estado").dxSwitch({
					value: !data.Datos.IntCerrado,
					disabled: !data.Activado,
					width: "14%",
					switchedOffText: "Cerrado",
					switchedOnText: "Abierto",
					onValueChanged: function (data) {

						var TblCalendarioEstado = ({
							IntEmpresa: datos_usuario[0].IntEmpresaAd,
							IntAno: datos_usuario[0].IntAnoAd,
							IntPeriodo: datos_usuario[0].IntPeriodoAd,
							IntAplicativo: 1,
							IntCerrado: (data.value == true) ? 0 : 1,
						});

						SrvCalendario.CerrarCalendario(TblCalendarioEstado).then(function (data) {
							LoadSwalBasic('success', 'Notificación', "Registro actualizado de manera correcta", 'btn btn-success', 'Aceptar');
							Actualizar_Periodo_Master_Page(datos_usuario[0].IntPeriodoAd, datos_usuario[0].IntAnoAd, data.Datos.IntCerrado, datos_usuario[0].IntModoCo);
						}, function errorCallback(response) {
							$('#wait').hide();
							LoadSwalBasic('warning', 'Notificación', response, 'btn btn-warning', 'Aceptar');
						});

					}
				});


			} catch (e) {
				$('#wait').hide();
				LoadSwalBasic('warning', 'Notificación', e.message, 'btn btn-warning', 'Aceptar');
			}

		}, function errorCallback(response) {
			$('#wait').hide();
			LoadSwalBasic('warning', 'Notificación', response, 'btn btn-warning', 'Aceptar');
		});


	}

	$scope.TeclaEnterAnyoCtrl = function (Codigo) {

		var cod_app = sessionStorage.getItem("AplicacionCodigo");

		if (cod_app == 25) {
			SrvCalendarioNom.ConsultarSinPermiso(Codigo).then(function (data) {

				try {
					LlenarFiltroPeriodo(data, Codigo);
				} catch (e) {
					$('#wait').hide();
					LoadSwalBasic('warning', 'Notificación', e.message, 'btn btn-warning', 'Aceptar');
				}

			}, function errorCallback(response) {
				$('#wait').hide();
				LoadSwalBasic('warning', 'Notificación', response, 'btn btn-warning', 'Aceptar');
			});
		} else {
			SrvCalendario.ConsultarSinPermiso(Codigo).then(function (data) {

				try {
					LlenarFiltroPeriodo(data, Codigo);
				} catch (e) {
					$('#wait').hide();
					LoadSwalBasic('warning', 'Notificación', e.message, 'btn btn-warning', 'Aceptar');
				}

			}, function errorCallback(response) {
				$('#wait').hide();
				LoadSwalBasic('warning', 'Notificación', response, 'btn btn-warning', 'Aceptar');
			});
		}
	};

	function LlenarFiltroPeriodo(data, Codigo) {
		/*$('#txt_lista_Periodo').dxSelectBox({
			dataSource: data
		});*/
		if (data != '') {
			Actualiza_Maestro_Periodo(data);
			//Actualiza el periodo en el MasterPage
			//Actualizar_Periodo_Master_Page(data);

			if (datos_usuario[0].IntAnoAd == Codigo) {
				Set_Periodo(datos_usuario[0].IntPeriodoAd);
			} else {
				Set_Periodo(data[0].Codigo);
			}
		}
	}

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Anyo',
		Titulo: 'Año',
		//urlapi: '/api/ParametrosAnyo/Consultar?valida_permiso=false',
		urlapi: (sessionStorage.getItem("AplicacionCodigo") == "25") ? '/api/CalendarioNom/ConsultarAnyo?valida_permiso=false' : '/api/CalendarioAdmin/ConsultarAnyo?valida_permiso=false',
		ValidarVacio: true,
		index: 1,
		LargoCodigo: 3,
		LargoTexto: 9,
		Nombre_Function: "CargarListaPeriodo();",
		Mensaje_Validacion: "Debe seleccionar el Año",
		Grupo_Validacion: GrupoValidarCambioPeriodo
	}).then(function (Datos) {
		$scope.TxtCambioPeriodo_Anyo = Datos;
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Periodo',
		//urlapi: '/api/CalendarioAdmin/Consultar?anyo=' + datos_usuario[0].IntAnoAd + '&valida_permiso=false',
		ValidarVacio: true,
		index: 2,
		LargoCodigo: 3,
		LargoTexto: 9,
		Grupo_Validacion: GrupoValidarCambioPeriodo,
		Mensaje_Validacion: "Debe seleccionar el Periodo"
	}).then(function (Datos) {
		$scope.TxtCambioPeriodo_Periodo = Datos;
		setTimeout(function () {
			$rootScope.cambiarPeriodo();
		}, 1000);
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Empresa',
		urlapi: '/api/Empresas/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 3,
		LargoCodigo: 3,
		LargoTexto: 9,
		Mensaje_Validacion: "Debe seleccionar la empresa",
		Grupo_Validacion: GrupoValidarCambioPeriodo
	}).then(function (Datos) {
		$scope.TxtCambioPeriodo_Empresa = Datos;
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'Modo',
		urlapi: '/api/DatosFijos/ConsultarModoCon/',
		ValidarVacio: true,
		index: 4,
		LargoCodigo: 3,
		LargoTexto: 9,
		Mensaje_Validacion: "Debe seleccionar el Modo",
		Grupo_Validacion: GrupoValidarCambioPeriodo
	}).then(function (Datos) {
		$scope.TxtCambioPeriodo_ModoCon = Datos;
	});

	$("#TxtCambioPeriodo_ValorLetras").dxTextBox({
		tabIndex: 5,
		name: "controlValorLetras",
		onValueChanged: function (data) {
			Datos_StrMoneda = data.value;
		}
	}).dxValidator({
		validationGroup: GrupoValidarCambioPeriodo,
		validationRules: [{
			type: "stringLength",
			max: 50,
			min: 0,
			message: "El valor en letras no puede ser mayor a 50 caracteres"
		}]
	});

	//Guardar cambio periodo.
	function GuardarPeriodo() {

		var cod_app = sessionStorage.getItem("AplicacionCodigo");

		SrvUsuarios.CambioEmpresa(txt_hgi_Anyo, txt_hgi_Periodo, txt_hgi_Empresa, txt_hgi_Modo, Datos_StrMoneda, cod_app).then(function (data) {

			try {
				if (data != null) {



					if (data.JwtToken != null && data.JwtToken != "") {
						SessionStorageToken(data);
						//Actualiza el periodo en el MasterPage
						SrvCalendario.ConsultarEstado(datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd, datos_usuario[0].IntEmpresaAd).then(function (data) {
							Actualizar_Periodo_Master_Page(datos_usuario[0].IntPeriodoAd, datos_usuario[0].IntAnoAd, data.Datos.IntCerrado, datos_usuario[0].IntModoCo);
						});

						if (data.Notificacion != null) {
							index_validaciones_inventario = 0;
							var datos = JSON.parse(data.Notificacion.Mensaje);
							lista_validaciones_inventario = datos;
							LoadSwalMensajeValidaciones(lista_validaciones_inventario[index_validaciones_inventario]["Mensaje"]);

						} else {
							cerrarModal('modal_CambioPeriodo');

							swal.fire({
								type: 'success',
								title: 'Notificación',
								html: 'Cambio de periodo éxitoso.',
								buttonsStyling: false,
								confirmButtonClass: 'btn btn-success',
								confirmButtonText: 'Aceptar',
								showCancelButton: false,
							}).then(function (result) {
								if (result.value) {
									$rootScope.ListaTabsMenu('2310524', 'Cambio Periodo', 'CambioPeriodo', true);
								}
							});

						}

					} else {
						LoadSwalBasic('warning', 'Notificación', 'Autenticación inválida.', 'btn btn-warning', 'Aceptar');
					}


				}
			} catch (e) {
				$('#wait').hide();
				LoadSwalBasic('warning', 'Notificación', e.message, 'btn btn-warning', 'Aceptar');
			}


		}, function errorCallback(response) {
			$('#wait').hide();
			LoadSwalBasic('warning', 'Notificación', response, 'btn btn-warning', 'Aceptar');
		}, function errorCallback(response) {
			$('#wait').hide();
			LoadSwalBasic('warning', 'Notificación', response, 'btn btn-warning', 'Aceptar');
		});

	}

	$("#BtnCerrarModal").dxButton({
		tabIndex: 6,
		icon: "close",
		text: "Cancelar",
		type: "normal",
		onClick: function (e) {
			window.location.assign('Master.html');
		}
	});

	$("#BtnGuardarCambioPeriodo").dxButton({
		tabIndex: 7,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: GrupoValidarCambioPeriodo,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarPeriodo();
			}
		}
	});



	//setTimeout(function () {
	//	$rootScope.cambiarPeriodo();
	//}, 500);

});


function CargarListaPeriodo() {
	console.log("Ingresamos");
	angular.element('#CambioPeriodoController').scope().TeclaEnterAnyoCtrl(txt_hgi_Anyo);
}