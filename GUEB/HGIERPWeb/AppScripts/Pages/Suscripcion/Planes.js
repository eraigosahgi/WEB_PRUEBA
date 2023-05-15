/**
* Definir variables
*/
// Lista de planes con sus detalles
let datosPlanActual;
const planesSuscripcion = [
    {
        idPlan: '1419',
        nombrePlan: 'PLAN 24',
        valorPlan: 6000,
        edicionPlan: 'Happgi Lite',
        numDocumentos: 24,
        usuariosPlan: {
            numUsuarios: 1,
            permiteAddUsuario: false,
            valorUsuarioAdd: -1,
            maxPermitido: 1,
        },
        modulosPlan: [
            {
                maxPermitido: 2,
                permiteAddModulo: true,
                detallesModulo: [
                    {
                        idModulo: '0',
                        valorModuloAdd: 4000,
                        nombreModulo: 'Nómina Electrónica',
                    },
                    {
                        idModulo: '1',
                        valorModuloAdd: 4000,
                        nombreModulo: 'Facturación Electrónica',
                    },
                ]
            },
        ]
    },
    {
        idPlan: '1415',
        nombrePlan: 'PLAN 100',
        valorPlan: 19750,
        edicionPlan: 'Happgi Lite',
        numDocumentos: 100,
        usuariosPlan: {
            numUsuarios: 1,
            permiteAddUsuario: true,
            valorUsuarioAdd: 15000,
            maxPermitido: -1,
        },
        modulosPlan: [
            {
                maxPermitido: 2,
                permiteAddModulo: true,
                detallesModulo: [
                    {
                        idModulo: '0',
                        valorModuloAdd: 10000,
                        nombreModulo: 'Nómina Electrónica',
                    },
                    {
                        idModulo: '1',
                        valorModuloAdd: 10000,
                        nombreModulo: 'Facturación Electrónica',
                    },
                    {
                        idModulo: '2',
                        valorModuloAdd: 35000,
                        nombreModulo: 'Contabilidad',
                    },
                ]
            },
        ]
    },
    {
        idPlan: '1408',
        nombrePlan: 'PLAN 500',
        valorPlan: 40000,
        edicionPlan: 'Happgi Lite',
        numDocumentos: 500,
        usuariosPlan: {
            numUsuarios: 2,
            permiteAddUsuario: true,
            valorUsuarioAdd: 15000,
            maxPermitido: -1,
        },
        modulosPlan: [
            {
                maxPermitido: 2,
                permiteAddModulo: true,
                detallesModulo: [
                    {
                        idModulo: '0',
                        valorModuloAdd: 20000,
                        nombreModulo: 'Nómina Electrónica',
                    },
                    {
                        idModulo: '1',
                        valorModuloAdd: 20000,
                        nombreModulo: 'Facturación Electrónica',
                    },
                    {
                        idModulo: '2',
                        valorModuloAdd: 35000,
                        nombreModulo: 'Contabilidad',
                    },
                ]
            },
        ]
    },
    {
        idPlan: '1409',
        nombrePlan: 'PLAN PLUS',
        valorPlan: 75000,
        edicionPlan: 'Happgi Plus',
        numDocumentos: 1200,
        usuariosPlan: {
            numUsuarios: 2,
            permiteAddUsuario: true,
            valorUsuarioAdd: 25000,
            maxPermitido: -1,
        },
        modulosPlan: [
            {
                maxPermitido: 2,
                permiteAddModulo: true,
                detallesModulo: [
                    {
                        idModulo: '0',
                        valorModuloAdd: 30000,
                        nombreModulo: 'Nómina Electrónica',
                    },
                    {
                        idModulo: '1',
                        valorModuloAdd: 30000,
                        nombreModulo: 'Facturación Electrónica',
                    },
                    {
                        idModulo: '2',
                        valorModuloAdd: 45000,
                        nombreModulo: 'Contabilidad',
                    },
                ]
            },
        ]
    },
];
console.log("Planes: ", planesSuscripcion);
//planesSuscripcion[0].modulosPlan[0].detallesModulo[0].nombreModulo

// Tipo de procesos que se pueden hacer con los planes
const tiposProcesoSuscripcion = [
    {
        idProceso: '0',
        nombreProceso: 'Renovar plan',
    },
    {
        idProceso: '1',
        nombreProceso: 'Cambiar plan',
    }
];
console.log("Procesos: ", tiposProcesoSuscripcion);


//app.controller('PlanesController', function PlanesController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvUsuarios, SrvCalendario, SrvCalendarioNom) {
app.controller('PlanesController', function PlanesController($scope, $rootScope, SrvListaGenerica, SrvUsuarios) {
    //console.log("PlanesController loaded...");

    /**
     * Definir variables
     */
    //// Lista de planes con sus detalles
    //const planesSuscripcion = [
    //    {
    //        idPlan: '1419',
    //        nombrePlan: 'PLAN 24',
    //        valorPlan: 6000,
    //        edicionPlan: 'Happgi Lite',
    //        numDocumentos: 24,
    //        usuariosPlan: {
    //            numUsuarios: 1,
    //            permiteAddUsuario: false,
    //            valorUsuarioAdd: 0,
    //            maxPermitido: 1,
    //        },
    //        modulosPlan: [
    //            {
    //                maxPermitido: 2,
    //                permiteAddModulo: true,
    //                detallesModulo: [
    //                    {
    //                        idModulo: '0',
    //                        valorModuloAdd: 4000,
    //                        nombreModulo: 'Nómina Electrónica',
    //                    },
    //                    {
    //                        idModulo: '1',
    //                        valorModuloAdd: 4000,
    //                        nombreModulo: 'Facturación Electrónica',
    //                    },
    //                ]
    //            },
    //        ]
    //    },
    //    {
    //        idPlan: '1415',
    //        nombrePlan: 'PLAN 100',
    //        valorPlan: 19750,
    //        edicionPlan: 'Happgi Lite',
    //        numDocumentos: 100,
    //        usuariosPlan: {
    //            numUsuarios: 1,
    //            permiteAddUsuario: true,
    //            valorUsuarioAdd: 15000,
    //            maxPermitido: -1,
    //        },
    //        modulosPlan: [
    //            {
    //                maxPermitido: 2,
    //                permiteAddModulo: true,
    //                detallesModulo: [
    //                    {
    //                        idModulo: '0',                    
    //                        valorModuloAdd: 10000,
    //                        nombreModulo: 'Nómina Electrónica',
    //                    },
    //                    {
    //                        idModulo: '1',
    //                        valorModuloAdd: 10000,
    //                        nombreModulo: 'Facturación Electrónica',
    //                    },
    //                    {
    //                        idModulo: '2',
    //                        valorModuloAdd: 35000,
    //                        nombreModulo: 'Contabilidad',
    //                    },
    //                ]                        
    //            },
    //        ]
    //    },
    //];
    //console.log("Planes: ", planesSuscripcion);

    //// Tipo de procesos que se pueden hacer con los planes
    //const tiposProcesoSuscripcion = [
    //    {
    //        idProceso: '0',
    //        nombreProceso: 'Renovar plan',
    //    },
    //    {
    //        idProceso: '1',
    //        nombreProceso: 'Cambiar plan',
    //    }
    //];
    //console.log("Procesos: ", tiposProcesoSuscripcion);



/*
	//Se definen titulos para la pagina y su ubicación
	var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

	var fecha_nueva = new Date(datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd, 01);

	var Datos_StrMoneda, Datos_Estado, txt_hgi_Anyo = datos_usuario[0].IntAnoAd, txt_hgi_Periodo = datos_usuario[0].IntPeriodoAd;
	
	var GrupoValidarCambioPeriodo = "GrupoValidarCambioPeriodo";

	$("#summaryCambioPeriodo").dxValidationSummary({ validationGroup: GrupoValidarCambioPeriodo });

	$rootScope.cambiarPeriodo = function () {
		$("#TxtCambioPeriodo_Anyo").dxLookup({ value: datos_usuario[0].IntAnoAd });
		$("#TxtCambioPeriodo_Periodo").dxLookup({ value: datos_usuario[0].IntPeriodoAd });
		Set_Empresa(datos_usuario[0].IntEmpresaAd);
		Set_Modo(String(datos_usuario[0].IntModoCo));
		$("#TxtCambioPeriodo_ValorLetras").dxTextBox({ value: (datos_usuario[0].StrMoneda == undefined || datos_usuario[0].StrMoneda == "undefined") ? "" : datos_usuario[0].StrMoneda });

		SrvCalendario.ConsultarEstado(datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd, datos_usuario[0].IntEmpresaAd).then(function (data) {

			try {
				Datos_Estado = (!data.Datos.IntCerrado == true) ? 0 : 1;
				$("#txtCalendario_Estado").dxSwitch({
					value: !data.Datos.IntCerrado,
					disabled: !data.Activado,
					width: "14%",
					switchedOffText: "Cerrado",
					switchedOnText: "Abierto",
					onValueChanged: function (data) {
						Datos_Estado = (data.value == true) ? 0 : 1;
						var TblCalendarioEstado = ({
							IntEmpresa: datos_usuario[0].IntEmpresaAd,
							IntAno: datos_usuario[0].IntAnoAd,
							IntPeriodo: datos_usuario[0].IntPeriodoAd,
							IntAplicativo: 1,
							IntCerrado: Datos_Estado,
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
		var url = (sessionStorage.getItem("AplicacionCodigo") == "25") ? '/api/CalendarioNom/ObtenerPeriodos?anyo=' + Codigo + '&valida_permiso=false' : '/api/CalendarioAdmin/ObtenerPeriodos?anyo=' + Codigo + '&valida_permiso=false';
		CargarListaLookup(url, "TxtCambioPeriodo_Periodo", "Periodo", "IntPeriodo", "IntPeriodo", 2310524001);
	};

	function LlenarFiltroPeriodo(data, Codigo) {
		/*$('#txt_lista_Periodo').dxSelectBox({
			dataSource: data
		});*/
/*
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

	var url = (sessionStorage.getItem("AplicacionCodigo") == "25") ? '/api/CalendarioNom/ObtenerLista?valida_permiso=false' : '/api/CalendarioAdmin/ObtenerLista?valida_permiso=false';
    // Año
	CargarListaLookup(url, "TxtCambioPeriodo_Anyo", "Año", "key", "key", 2310524000);
	$("#TxtCambioPeriodo_Anyo").dxLookup({
	    tabIndex: 2310524000,
	    dropDownOptions: {
	        hideOnOutsideClick: true,
	        showTitle: true,
	    },
		itemTemplate: function (datos) {
			try {
				return datos.key;
			} catch (e) { }
		},
		onValueChanged: function (e) {
			txt_hgi_Anyo = e.value;$scope.TeclaEnterAnyoCtrl(txt_hgi_Anyo);			
		}, onClosed: function (e) {
			var indexT = $("#TxtCambioPeriodo_Anyo").dxLookup("instance").option().tabIndex;
			envia_foco_al_siguiente_campo(indexT);
		},
	}).dxValidator({
		validationGroup: GrupoValidarCambioPeriodo,
		validationRules: [{
			type: "required",
			message: "Debe seleccionar el Año"
		}]
	});

    // Periodo
	$("#TxtCambioPeriodo_Periodo").dxLookup({
	    tabIndex: 2310524001,
	    dropDownOptions: {
	        hideOnOutsideClick: true,
	        showTitle: true,
	    },
		itemTemplate: function (datos) {
			try {
				return datos["IntPeriodo"];
			} catch (e) { }
		},
		onValueChanged: function (e) {
			txt_hgi_Periodo = e.value;			
		},
		onClosed: function (e) {
			var indexT = $("#TxtCambioPeriodo_Periodo").dxLookup("instance").option().tabIndex;
			envia_foco_al_siguiente_campo(indexT);
		},
	}).dxValidator({
		validationGroup: GrupoValidarCambioPeriodo,
		validationRules: [{
			type: "required",
			message: "Debe seleccionar el Periodo"
		}]
	});

    // Empresa
	SrvListaGenerica.ObtenerFiltro({
		Nombre: 'Empresa',
		urlapi: '/api/Empresas/ConsultarNew?valida_permiso=false',
		ValidarVacio: true,
		index: 2310524002,
		LargoCodigo: 3,
		LargoTexto: 9,
		Mensaje_Validacion: "Debe seleccionar la Empresa",
		Grupo_Validacion: GrupoValidarCambioPeriodo,
		Campo_Codigo: "IntIdEmpresa",
		Campo_Descripcion: "StrEmpresa",
	}).then(function (Datos) {
		$scope.TxtCambioPeriodo_Empresa = Datos;
		setTimeout(function () {
			$rootScope.cambiarPeriodo();
		}, 1000);
	});

    // Modo
	SrvListaGenerica.ObtenerFiltro({
		Nombre: 'Modo',
		urlapi: '/api/DatosFijos/ConsultarModoConNew/',
		ValidarVacio: true,
		index: 2310524003,
		LargoCodigo: 3,
		LargoTexto: 9,
		Mensaje_Validacion: "Debe seleccionar el Modo",
		Grupo_Validacion: GrupoValidarCambioPeriodo,
		Campo_Codigo: "Codigo",
		Campo_Descripcion: "Descripcion",
	}).then(function (Datos) {
		$scope.TxtCambioPeriodo_ModoCon = Datos;
	});

    // Valor letras
	$("#TxtCambioPeriodo_ValorLetras").dxTextBox({
		tabIndex: 2310524004,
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
						$rootScope.ListaTabsMenu('2310524', 'Cambio Periodo', 'CambioPeriodo', true);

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
									Actualizar_Periodo_Master_Page(txt_hgi_Periodo, txt_hgi_Anyo, Datos_Estado, txt_hgi_Modo);									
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

	$("#BtnCerrarCambioPeriodo").dxButton({
		tabIndex: 2310524005,
		icon: "close",
		text: "Cancelar",
		type: "normal",
		onClick: function (e) {
			$rootScope.ListaTabsMenu('2310524', 'Cambio Periodo', 'CambioPeriodo', true);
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
*/

});