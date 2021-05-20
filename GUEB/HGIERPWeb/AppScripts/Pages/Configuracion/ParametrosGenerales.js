Correos_Storage = [];
AlmacenCorreos = new DevExpress.data.ArrayStore({
	key: "IdSeguridad",
	data: Correos_Storage
});

var PlantillasCorreo_Storage = [], Tipos_Planilla_Correos = [];
AlmacenPlantillasCorreo = new DevExpress.data.ArrayStore({
	key: "IdSeguridad",
	data: PlantillasCorreo_Storage
});


var GrupoValidarParametrosGenerales = "GrupoValidarParametrosGenerales";
var opcion_permiso = 10532;
app.controller('ParametrosGeneralesController', function ParametrosGeneralesController($scope, $rootScope, $location, SrvComboTabla, SrvParametrosGenerales, SrvFormatosNet, SrvCorreos, SrvConceptosNom, SrvPlantillasCorreo, SrvDatosFijos) {

	//Campos Pestaña General
	var Datos_IntModoGral;

	//Campos Pestaña Administrativo
	var Datos_StrFormatoValor, Datos_StrFormatoValorD, Datos_StrFormatoPrecio, Datos_StrFormatoCantidad, Datos_StrFormatoPorcentaje, Datos_IntDecimalesAdm, Datos_IntDecimalesAdmD,
	Datos_IntDecimalesPrecio, Datos_IntDecimalesCan, Datos_IntDecimalesPorcentaje;

	//Campos Pestaña Contable
	var Datos_IntInterfazLinea, Datos_IntConCuadra, Datos_IntDescuadreInterfaz, Datos_IntDecimalesCon, Datos_StrFormatoValorContable;

	//Campos Pestaña Nómina/General
	var Datos_IntInTerValo, Datos_IntPeriodosNom, Datos_StrFormatoCantidadN, Datos_StrFormatoValorN, Datos_IntDecimalesNom, Datos_IntFormatoDocumentoNom;

	function SeleccionarItem(miArray, ID) {
		for (var i = 0; i < miArray.length; i += 1) {
			if (ID == miArray[i].Codigo) {
				return i;
			}
		}
	}

	$("#tabs_parametros_Admin").hide();
	$("#tabs_parametros_Contable").hide();
	$("#tabs_parametros_Nomina").hide();

	//Campos Pestaña Contable
	SrvComboTabla.ObtenerFiltro({
		Nombre: 'ContableIntFormatoDocumentoCon',
		Titulo: 'Formato Docs',
		//urlapi: '/api/FormatosNet/Consultar?codigo=*&tipo=4&valida_permiso=false',
		ValidarVacio: true,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtPrm_Contable_IntFormatoDocumentoCon = Datos;
		setTimeout(function () {
			Bloquear_ContableIntFormatoDocumentoCon();
		}, 1400);
	});

	//Campos Pestaña Nómina
	SrvComboTabla.ObtenerFiltro({
		Nombre: 'NominaIntFormatoDocumentoNom',
		Titulo: 'Formato Planilla Pago',
		//urlapi: '/api/FormatosNet/Consultar?codigo=*&tipo=5&valida_permiso=false',
		ValidarVacio: true,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtPrm_Nomina_IntFormatoDocumentoNom = Datos;
		setTimeout(function () {
			Bloquear_NominaIntFormatoDocumentoNom();
		}, 1400);
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'NominaStrConceptoBasico',
		Titulo: 'Básico',
		ValidarVacio: true,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtPrm_Nomina_StrConceptoBasico = Datos;
		setTimeout(function () {
			Bloquear_NominaStrConceptoBasico();
		}, 1400);
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'NominaStrConceptoBasicoTurno',
		Titulo: 'Básico',
		ValidarVacio: true,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtPrm_Nomina_StrConceptoBasicoTurno = Datos;
		setTimeout(function () {
			Bloquear_NominaStrConceptoBasicoTurno();
		}, 1400);
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'NominaStrCHorasOD',
		Titulo: 'Horas OD',
		ValidarVacio: true,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtPrm_Nomina_StrCHorasOD = Datos;
		setTimeout(function () {
			Bloquear_NominaStrCHorasOD();
		}, 1400);
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'NominaStrCHorasON',
		Titulo: 'Horas ON',
		ValidarVacio: true,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtPrm_Nomina_StrCHorasON = Datos;
		setTimeout(function () {
			Bloquear_NominaStrCHorasON();
		}, 1400);
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'NominaStrCHorasFD',
		Titulo: 'Horas FD',
		ValidarVacio: true,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtPrm_Nomina_StrCHorasFD = Datos;
		setTimeout(function () {
			Bloquear_NominaStrCHorasFD();
		}, 1400);
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'NominaStrCHorasFN',
		Titulo: 'Horas FN',
		ValidarVacio: true,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtPrm_Nomina_StrCHorasFN = Datos;
		setTimeout(function () {
			Bloquear_NominaStrCHorasFN();
		}, 1400);
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'NominaStrCHorasED',
		Titulo: 'Horas ED',
		ValidarVacio: true,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtPrm_Nomina_StrCHorasED = Datos;
		setTimeout(function () {
			Bloquear_NominaStrCHorasED();
		}, 1400);
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'NominaStrCHorasEN',
		Titulo: 'Horas EN',
		ValidarVacio: true,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtPrm_Nomina_StrCHorasEN = Datos;
		setTimeout(function () {
			Bloquear_NominaStrCHorasEN();
		}, 1400);
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'NominaStrCHorasEFD',
		Titulo: 'Horas EFD',
		ValidarVacio: true,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtPrm_Nomina_StrCHorasEFD = Datos;
		setTimeout(function () {
			Bloquear_NominaStrCHorasEFD();
		}, 1400);
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'NominaStrCHorasEFN',
		Titulo: 'Horas EFN',
		ValidarVacio: true,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtPrm_Nomina_StrCHorasEFN = Datos;
		setTimeout(function () {
			Bloquear_NominaStrCHorasEFN();
		}, 1400);
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'NominaStrConceptoCesantias',
		Titulo: 'Cesantías',
		ValidarVacio: true,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtPrm_Nomina_StrConceptoCesantias = Datos;
		setTimeout(function () {
			Bloquear_NominaStrConceptoCesantias();
		}, 1400);
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'NominaStrConceptoIntCesantias',
		Titulo: 'Cesantías',
		ValidarVacio: true,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtPrm_Nomina_StrConceptoIntCesantias = Datos;
		setTimeout(function () {
			Bloquear_NominaStrConceptoIntCesantias();
		}, 1400);
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'NominaStrConceptoPrima',
		Titulo: 'Prima',
		ValidarVacio: true,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtPrm_Nomina_StrConceptoPrima = Datos;
		setTimeout(function () {
			Bloquear_NominaStrConceptoPrima();
		}, 1400);
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'NominaStrConceptoVacaciones',
		Titulo: 'Vacaciones',
		ValidarVacio: true,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtPrm_Nomina_StrConceptoVacaciones = Datos;
		setTimeout(function () {
			Bloquear_NominaStrConceptoVacaciones();
		}, 1400);
	});

	SrvComboTabla.ObtenerFiltro({
		Nombre: 'NominaStrConceptoVacacionesCom',
		Titulo: 'Vacaciones C.',
		ValidarVacio: true,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtPrm_Nomina_StrConceptoVacacionesCom = Datos;
		setTimeout(function () {
			Bloquear_NominaStrConceptoVacacionesCom();
		}, 1400);
	});

	SrvParametrosGenerales.Obtener().then(function (data) {

		if (data.Datos != null) {
			CargarCampos(data);
		}

		function CargarCampos(data) {

			var datos = data.Datos;

			//Campos Pestaña General
			$("#TxtPrm_General_IntModoGral").dxRadioGroup({
				tabIndex: opcion_permiso + 100,
				items: datos_modo_contable,
				layout: "vertical",
				displayExpr: "Descripcion",
				valueExpr: "Codigo",
				disabled: true,
				value: datos_modo_contable[SeleccionarItem(datos_modo_contable, datos.IntModoGral)].Codigo,
				onValueChanged: function (data) {
					Datos_IntModoGral = data.value;
				},
				onContentReady: function (data) {
					Datos_IntModoGral = datos_modo_contable[SeleccionarItem(datos_modo_contable, datos.IntModoGral)].Codigo;
				},
				onKeyDown: function (data) {
					if (data.event.keyCode == "13") {
						CambiarTab("Admin");
					}
				},
			});

			//Campos Pestaña Administrativo
			if (sessionStorage.getItem("AplicacionCodigo") == 23) {

				$("#tabs_parametros_Admin").show();

				$("#TxtPrm_AdminGeneral_StrFormatoValor").dxTextBox({
					tabIndex: opcion_permiso + 1001,
					mode: "text",
					width: "70%",
					disabled: true,
					value: datos.StrFormatoValor,
					onValueChanged: function (data) {
						Datos_StrFormatoValor = data.value;
					},
					onContentReady: function (data) {
						Datos_StrFormatoValor = datos.StrFormatoValor;
					},
				});

				$("#TxtPrm_AdminGeneral_StrFormatoValorD").dxTextBox({
					tabIndex: opcion_permiso + 1002,
					mode: "text",
					width: "70%",
					disabled: true,
					value: datos.StrFormatoValorD,
					onValueChanged: function (data) {
						Datos_StrFormatoValorD = data.value;
					},
					onContentReady: function (data) {
						Datos_StrFormatoValorD = datos.StrFormatoValorD;
					}
				});

				$("#TxtPrm_AdminGeneral_StrFormatoPrecio").dxTextBox({
					tabIndex: opcion_permiso + 1003,
					mode: "text",
					width: "70%",
					disabled: true,
					value: datos.StrFormatoPrecio,
					onValueChanged: function (data) {
						Datos_StrFormatoPrecio = data.value;
					},
					onContentReady: function (data) {
						Datos_StrFormatoPrecio = datos.StrFormatoPrecio;
					}
				});

				$("#TxtPrm_AdminGeneral_StrFormatoCantidad").dxTextBox({
					tabIndex: opcion_permiso + 1004,
					mode: "text",
					width: "70%",
					disabled: true,
					value: datos.StrFormatoCantidad,
					onValueChanged: function (data) {
						Datos_StrFormatoCantidad = data.value;
					},
					onContentReady: function (data) {
						Datos_StrFormatoCantidad = datos.StrFormatoCantidad;
					}
				});

				$("#TxtPrm_AdminGeneral_StrFormatoPorcentaje").dxTextBox({
					tabIndex: opcion_permiso + 1005,
					mode: "text",
					width: "70%",
					disabled: true,
					value: datos.StrFormatoPorcentaje,
					onValueChanged: function (data) {
						Datos_StrFormatoPorcentaje = data.value;
					},
					onContentReady: function (data) {
						Datos_StrFormatoPorcentaje = datos.StrFormatoPorcentaje;
					}
				});

				$("#TxtPrm_AdminGeneral_IntDecimalesAdm").dxNumberBox({
					tabIndex: opcion_permiso + 1006,
					showSpinButtons: true,
					width: "70%",
					disabled: true,
					value: datos.IntDecimalesAdm,
					onValueChanged: function (data) {
						Datos_IntDecimalesAdm = data.value;
					},
					onContentReady: function (data) {
						Datos_IntDecimalesAdm = datos.IntDecimalesAdm;
					}
				});

				$("#TxtPrm_AdminGeneral_IntDecimalesAdmD").dxNumberBox({
					tabIndex: opcion_permiso + 1007,
					showSpinButtons: true,
					width: "70%",
					disabled: true,
					value: datos.IntDecimalesAdmD,
					onValueChanged: function (data) {
						Datos_IntDecimalesAdmD = data.value;
					},
					onContentReady: function (data) {
						Datos_IntDecimalesAdmD = datos.IntDecimalesAdmD;
					}
				});

				$("#TxtPrm_AdminGeneral_IntDecimalesPrecio").dxNumberBox({
					tabIndex: opcion_permiso + 1008,
					showSpinButtons: true,
					width: "70%",
					disabled: true,
					value: datos.IntDecimalesPrecio,
					onValueChanged: function (data) {
						Datos_IntDecimalesPrecio = data.value;
					},
					onContentReady: function (data) {
						Datos_IntDecimalesPrecio = datos.IntDecimalesPrecio;
					}
				});

				$("#TxtPrm_AdminGeneral_IntDecimalesCan").dxNumberBox({
					tabIndex: opcion_permiso + 1009,
					showSpinButtons: true,
					width: "70%",
					disabled: true,
					value: datos.IntDecimalesCan,
					onValueChanged: function (data) {
						Datos_IntDecimalesCan = data.value;
					},
					onContentReady: function (data) {
						Datos_IntDecimalesCan = datos.IntDecimalesCan;
					}
				});

				$("#TxtPrm_AdminGeneral_IntDecimalesPorcentaje").dxNumberBox({
					tabIndex: opcion_permiso + 1010,
					showSpinButtons: true,
					width: "70%",
					disabled: true,
					value: datos.IntDecimalesPorcentaje,
					onValueChanged: function (data) {
						Datos_IntDecimalesPorcentaje = data.value;
					},
					onContentReady: function (data) {
						Datos_IntDecimalesPorcentaje = datos.IntDecimalesPorcentaje;
					},
					onKeyDown: function (data) {
						if (data.event.keyCode == "13") {
							CambiarTab("Contable");
						}
					},
				});
			}

			//Campos Pestaña Contable
			if (sessionStorage.getItem("AplicacionCodigo") == 24) {

				$("#tabs_parametros_Contable").show();

				$("#TxtPrm_Contable_IntInterfazLinea").dxCheckBox({
					tabIndex: opcion_permiso + 1011,
					text: 'Contabilización en Línea',
					value: datos.IntInterfazLinea,
					disabled: true,
					onValueChanged: function (data) {
						if (data.value == true)
							data.value = 1;
						else
							data.value = 0;
						Datos_IntInterfazLinea = data.value;
					},
					onContentReady: function (data) {
						Datos_IntInterfazLinea = datos.IntInterfazLinea;
					}
				});

				$("#TxtPrm_Contable_IntConCuadra").dxCheckBox({
					tabIndex: opcion_permiso + 1012,
					text: 'Cuadra Documentos',
					value: datos.IntConCuadra,
					disabled: true,
					onValueChanged: function (data) {
						if (data.value == true)
							data.value = 1;
						else
							data.value = 0;
						Datos_IntConCuadra = data.value;
					},
					onContentReady: function (data) {
						Datos_IntConCuadra = datos.IntConCuadra;
					}
				});

				$("#TxtPrm_Contable_IntDescuadreInterfaz").dxCheckBox({
					tabIndex: opcion_permiso + 1013,
					text: 'Descuadre Interfaz',
					value: datos.IntDescuadreInterfaz,
					disabled: true,
					onValueChanged: function (data) {
						if (data.value == true)
							data.value = 1;
						else
							data.value = 0;
						Datos_IntDescuadreInterfaz = data.value;
					},
					onContentReady: function (data) {
						Datos_IntDescuadreInterfaz = datos.IntDescuadreInterfaz;
					}
				});

				$("#TxtPrm_Contable_IntDecimalesCon").dxNumberBox({
					tabIndex: opcion_permiso + 1014,
					showSpinButtons: true,
					width: "70%",
					disabled: true,
					value: datos.IntDecimalesCon,
					onValueChanged: function (data) {
						Datos_IntDecimalesCon = data.value;
					},
					onContentReady: function (data) {
						Datos_IntDecimalesCon = datos.IntDecimalesCon;
					}
				});

				$("#TxtPrm_Contable_StrFormatoValorContable").dxTextBox({
					tabIndex: opcion_permiso + 1015,
					mode: "text",
					width: "70%",
					disabled: true,
					value: datos.StrFormatoValorContable,
					onValueChanged: function (data) {
						Datos_StrFormatoValorContable = data.value;
					},
					onContentReady: function (data) {
						Datos_StrFormatoValorContable = datos.StrFormatoValorContable;
					}
				});

				SrvFormatosNet.ConsultarSinPermiso("*", "4").then(function (data) {
					Actualiza_Maestro_ContableIntFormatoDocumentoCon(data);
					Bloquear_ContableIntFormatoDocumentoCon();
					Set_ContableIntFormatoDocumentoCon(datos.IntFormatoDocumentoCon);
				});

			}

			//Campos Pestaña Nómina
			if (sessionStorage.getItem("AplicacionCodigo") == 25) {

				$("#tabs_parametros_Nomina").show();

				//Campos Pestaña Nómina/General
				$("#TxtPrm_Nomina_IntInTerValo").dxRadioGroup({
					tabIndex: opcion_permiso + 1016,
					items: datos_intervalo_nomina,
					layout: "vertical",
					displayExpr: "Descripcion",
					valueExpr: "Codigo",
					disabled: true,
					value: datos_intervalo_nomina[SeleccionarItem(datos_intervalo_nomina, datos.IntInTerValo)].Codigo,
					onValueChanged: function (data) {
						Datos_IntInTerValo = data.value;
					},
					onContentReady: function (data) {
						Datos_IntInTerValo = datos_intervalo_nomina[SeleccionarItem(datos_intervalo_nomina, datos.IntInTerValo)].Codigo;
					},
					onKeyDown: function (data) {
						if (data.event.keyCode == "13") {
							CambiarTab("Admin");
						}
					},
				});

				$("#TxtPrm_Nomina_IntPeriodosNom").dxNumberBox({
					tabIndex: opcion_permiso + 1017,
					showSpinButtons: true,
					width: "40%",
					disabled: true,
					value: datos.IntPeriodosNom,
					onValueChanged: function (data) {
						Datos_IntPeriodosNom = data.value;
					},
					onContentReady: function (data) {
						Datos_IntPeriodosNom = datos.IntPeriodosNom;
					}
				});

				$("#TxtPrm_Nomina_StrFormatoCantidadN").dxTextBox({
					tabIndex: opcion_permiso + 1018,
					mode: "text",
					width: "40%",
					disabled: true,
					value: datos.StrFormatoCantidadN,
					onValueChanged: function (data) {
						Datos_StrFormatoCantidadN = data.value;
					},
					onContentReady: function (data) {
						Datos_StrFormatoCantidadN = datos.StrFormatoCantidadN;
					}
				});

				$("#TxtPrm_Nomina_StrFormatoValorN").dxTextBox({
					tabIndex: opcion_permiso + 1019,
					mode: "text",
					width: "40%",
					disabled: true,
					value: datos.StrFormatoValorN,
					onValueChanged: function (data) {
						Datos_StrFormatoValorN = data.value;
					},
					onContentReady: function (data) {
						Datos_StrFormatoValorN = datos.StrFormatoValorN;
					}
				});

				$("#TxtPrm_Nomina_IntDecimalesNom").dxNumberBox({
					tabIndex: opcion_permiso + 1020,
					showSpinButtons: true,
					width: "40%",
					disabled: true,
					value: datos.IntDecimalesNom,
					onValueChanged: function (data) {
						Datos_IntDecimalesNom = data.value;
					},
					onContentReady: function (data) {
						Datos_IntDecimalesNom = datos.IntDecimalesNom;
					}
				});

				SrvFormatosNet.ConsultarSinPermiso("*", "5").then(function (data) {
					Actualiza_Maestro_NominaIntFormatoDocumentoNom(data);
					Bloquear_NominaIntFormatoDocumentoNom();
					Set_NominaIntFormatoDocumentoNom(datos.IntFormatoDocumentoNom);
				});

				//Campos Pestaña Nómina/Conceptos
				SrvConceptosNom.ObtenerSinPermiso().then(function (data) {

					Actualiza_Maestro_NominaStrConceptoBasico(data);
					Bloquear_NominaStrConceptoBasico();
					Set_NominaStrConceptoBasico(datos.StrConceptoBasico);

					Actualiza_Maestro_NominaStrConceptoBasicoTurno(data);
					Bloquear_NominaStrConceptoBasicoTurno();
					Set_NominaStrConceptoBasicoTurno(datos.StrConceptoBasicoTurno);

					Actualiza_Maestro_NominaStrCHorasOD(data);
					Bloquear_NominaStrCHorasOD();
					Set_NominaStrCHorasOD(datos.StrCHorasOd);

					Actualiza_Maestro_NominaStrCHorasON(data);
					Bloquear_NominaStrCHorasON();
					Set_NominaStrCHorasON(datos.StrCHorasON);

					Actualiza_Maestro_NominaStrCHorasFD(data);
					Bloquear_NominaStrCHorasFD();
					Set_NominaStrCHorasFD(datos.StrCHorasFD);

					Actualiza_Maestro_NominaStrCHorasFN(data);
					Bloquear_NominaStrCHorasFN();
					Set_NominaStrCHorasFN(datos.StrCHorasFN);

					Actualiza_Maestro_NominaStrCHorasED(data);
					Bloquear_NominaStrCHorasED();
					Set_NominaStrCHorasED(datos.StrCHorasED);

					Actualiza_Maestro_NominaStrCHorasEN(data);
					Bloquear_NominaStrCHorasEN();
					Set_NominaStrCHorasEN(datos.StrCHorasEN);

					Actualiza_Maestro_NominaStrCHorasEFD(data);
					Bloquear_NominaStrCHorasEFD();
					Set_NominaStrCHorasEFD(datos.StrCHorasEFD);

					Actualiza_Maestro_NominaStrCHorasEFN(data);
					Bloquear_NominaStrCHorasEFN();
					Set_NominaStrCHorasEFN(datos.StrCHorasEFN);

					Actualiza_Maestro_NominaStrConceptoCesantias(data);
					Bloquear_NominaStrConceptoCesantias();
					Set_NominaStrConceptoCesantias(datos.StrConceptoCesantias);

					Actualiza_Maestro_NominaStrConceptoIntCesantias(data);
					Bloquear_NominaStrConceptoIntCesantias();
					Set_NominaStrConceptoIntCesantias(datos.StrConceptoIntCesantias);

					Actualiza_Maestro_NominaStrConceptoPrima(data);
					Bloquear_NominaStrConceptoPrima();
					Set_NominaStrConceptoPrima(datos.StrConceptoPrima);

					Actualiza_Maestro_NominaStrConceptoVacaciones(data);
					Bloquear_NominaStrConceptoVacaciones();
					Set_NominaStrConceptoVacaciones(datos.StrConceptoVacaciones);

					Actualiza_Maestro_NominaStrConceptoVacacionesCom(data);
					Bloquear_NominaStrConceptoVacacionesCom();
					Set_NominaStrConceptoVacacionesCom(datos.StrConceptoVacacionesCom);
				});
			}

			//Validar Permiso de Edición para Habilitar Campos y Botón

			//BOTONES FORMULARIO
			$("#BtnGuardar").dxButton({
				tabIndex: opcion_permiso + 1011,
				icon: 'save',
				text: "Guardar",
				type: "default",
				visible: false,
				//validationGroup: GrupoValidarParametrosGenerales,
				onClick: function (e) {
					GuardarParametros();
					/*var result = e.validationGroup.validate();
					if (result.isValid) {
						GuardarParametros();
					}*/
				}
			});

			$("#BtnEditar").dxButton({
				tabIndex: 1000,
				icon: 'edit',
				text: "Editar",
				type: "default",
				visible: data.Editar,
				onClick: function (e) {
					var result = e.validationGroup.validate();
					if (result.isValid) {
						HabilitarCampos();
					}
				}
			});
		}

		function HabilitarCampos() {

			//Campos Pestaña General
			$("#TxtPrm_General_IntModoGral").dxRadioGroup({ disabled: false });

			//Campos Pestaña Administrativo
			$("#TxtPrm_AdminGeneral_StrFormatoValor").dxTextBox({ disabled: false });
			$("#TxtPrm_AdminGeneral_StrFormatoValorD").dxTextBox({ disabled: false });
			$("#TxtPrm_AdminGeneral_StrFormatoPrecio").dxTextBox({ disabled: false });
			$("#TxtPrm_AdminGeneral_StrFormatoCantidad").dxTextBox({ disabled: false });
			$("#TxtPrm_AdminGeneral_StrFormatoPorcentaje").dxTextBox({ disabled: false });
			$("#TxtPrm_AdminGeneral_IntDecimalesAdm").dxNumberBox({ disabled: false });
			$("#TxtPrm_AdminGeneral_IntDecimalesAdmD").dxNumberBox({ disabled: false });
			$("#TxtPrm_AdminGeneral_IntDecimalesPrecio").dxNumberBox({ disabled: false });
			$("#TxtPrm_AdminGeneral_IntDecimalesCan").dxNumberBox({ disabled: false });
			$("#TxtPrm_AdminGeneral_IntDecimalesPorcentaje").dxNumberBox({ disabled: false });

			//Campos Pestaña Contable
			$("#TxtPrm_Contable_IntInterfazLinea").dxCheckBox({ disabled: false });
			$("#TxtPrm_Contable_IntConCuadra").dxCheckBox({ disabled: false });
			$("#TxtPrm_Contable_IntDescuadreInterfaz").dxCheckBox({ disabled: false });
			$("#TxtPrm_Contable_IntDecimalesCon").dxNumberBox({ disabled: false });
			$("#TxtPrm_Contable_StrFormatoValorContable").dxTextBox({ disabled: false });
			Desbloquear_ContableIntFormatoDocumentoCon();

			//Campos Pestaña Nómina/General
			$("#TxtPrm_Nomina_IntInTerValo").dxRadioGroup({ disabled: false });
			$("#TxtPrm_Nomina_IntPeriodosNom").dxNumberBox({ disabled: false });
			$("#TxtPrm_Nomina_StrFormatoCantidadN").dxTextBox({ disabled: false });
			$("#TxtPrm_Nomina_StrFormatoValorN").dxTextBox({ disabled: false });
			$("#TxtPrm_Nomina_IntDecimalesNom").dxNumberBox({ disabled: false });
			Desbloquear_NominaIntFormatoDocumentoNom();

			//Campos Pestaña Nómina/Conceptos
			Desbloquear_NominaStrConceptoBasico();
			Desbloquear_NominaStrConceptoBasicoTurno();
			Desbloquear_NominaStrCHorasOD();
			Desbloquear_NominaStrCHorasON();
			Desbloquear_NominaStrCHorasFD();
			Desbloquear_NominaStrCHorasFN();
			Desbloquear_NominaStrCHorasED();
			Desbloquear_NominaStrCHorasEN();
			Desbloquear_NominaStrCHorasEFD();
			Desbloquear_NominaStrCHorasEFN();
			Desbloquear_NominaStrConceptoCesantias();
			Desbloquear_NominaStrConceptoIntCesantias();
			Desbloquear_NominaStrConceptoPrima();
			Desbloquear_NominaStrConceptoVacaciones();
			Desbloquear_NominaStrConceptoVacacionesCom();

			$("#BtnGuardar").dxButton({ visible: true });
			$("#BtnEditar").dxButton({ visible: false });
		}

		function InhabilitarCampos(datos) {

			//Campos Pestaña General
			$("#TxtPrm_General_IntModoGral").dxRadioGroup({ disabled: true });

			//Campos Pestaña Administrativo
			$("#TxtPrm_AdminGeneral_StrFormatoValor").dxTextBox({ disabled: true });
			$("#TxtPrm_AdminGeneral_StrFormatoValorD").dxTextBox({ disabled: true });
			$("#TxtPrm_AdminGeneral_StrFormatoPrecio").dxTextBox({ disabled: true });
			$("#TxtPrm_AdminGeneral_StrFormatoCantidad").dxTextBox({ disabled: true });
			$("#TxtPrm_AdminGeneral_StrFormatoPorcentaje").dxTextBox({ disabled: true });
			$("#TxtPrm_AdminGeneral_IntDecimalesAdm").dxNumberBox({ disabled: true });
			$("#TxtPrm_AdminGeneral_IntDecimalesAdmD").dxNumberBox({ disabled: true });
			$("#TxtPrm_AdminGeneral_IntDecimalesPrecio").dxNumberBox({ disabled: true });
			$("#TxtPrm_AdminGeneral_IntDecimalesCan").dxNumberBox({ disabled: true });
			$("#TxtPrm_AdminGeneral_IntDecimalesPorcentaje").dxNumberBox({ disabled: true });

			//Campos Pestaña Contable
			$("#TxtPrm_Contable_IntInterfazLinea").dxCheckBox({ disabled: true });
			$("#TxtPrm_Contable_IntConCuadra").dxCheckBox({ disabled: true });
			$("#TxtPrm_Contable_IntDescuadreInterfaz").dxCheckBox({ disabled: true });
			$("#TxtPrm_Contable_IntDecimalesCon").dxNumberBox({ disabled: true });
			$("#TxtPrm_Contable_StrFormatoValorContable").dxTextBox({ disabled: true });
			Bloquear_ContableIntFormatoDocumentoCon();

			//Campos Pestaña Nómina/General
			$("#TxtPrm_Nomina_IntInTerValo").dxRadioGroup({ disabled: true });
			$("#TxtPrm_Nomina_IntPeriodosNom").dxNumberBox({ disabled: true });
			$("#TxtPrm_Nomina_StrFormatoCantidadN").dxTextBox({ disabled: true });
			$("#TxtPrm_Nomina_StrFormatoValorN").dxTextBox({ disabled: true });
			$("#TxtPrm_Nomina_IntDecimalesNom").dxNumberBox({ disabled: true });
			Bloquear_NominaIntFormatoDocumentoNom();

			//Campos Pestaña Nómina/Conceptos
			Bloquear_NominaStrConceptoBasico();
			Bloquear_NominaStrConceptoBasicoTurno();
			Bloquear_NominaStrCHorasOD();
			Bloquear_NominaStrCHorasON();
			Bloquear_NominaStrCHorasFD();
			Bloquear_NominaStrCHorasFN();
			Bloquear_NominaStrCHorasED();
			Bloquear_NominaStrCHorasEN();
			Bloquear_NominaStrCHorasEFD();
			Bloquear_NominaStrCHorasEFN();
			Bloquear_NominaStrConceptoCesantias();
			Bloquear_NominaStrConceptoIntCesantias();
			Bloquear_NominaStrConceptoPrima();
			Bloquear_NominaStrConceptoVacaciones();
			Bloquear_NominaStrConceptoVacacionesCom();

			$("#BtnGuardar").dxButton({ visible: false });
			$("#BtnEditar").dxButton({ visible: (datos != null) ? datos.Editar : false });
		}

		function GuardarParametros() {

			var datos = ({
				//General
				IntModoGral: Datos_IntModoGral,

				//Administrativo
				StrFormatoValor: Datos_StrFormatoValor,
				StrFormatoValorD: Datos_StrFormatoValorD,
				StrFormatoPrecio: Datos_StrFormatoPrecio,
				StrFormatoCantidad: Datos_StrFormatoCantidad,
				StrFormatoPorcentaje: Datos_StrFormatoPorcentaje,
				IntDecimalesAdm: Datos_IntDecimalesAdm,
				IntDecimalesAdmD: Datos_IntDecimalesAdmD,
				IntDecimalesPrecio: Datos_IntDecimalesPrecio,
				IntDecimalesCan: Datos_IntDecimalesCan,
				IntDecimalesPorcentaje: Datos_IntDecimalesPorcentaje,

				//Contable
				IntInterfazLinea: Datos_IntInterfazLinea,
				IntConCuadra: Datos_IntConCuadra,
				IntDescuadreInterfaz: Datos_IntDescuadreInterfaz,
				IntDecimalesCon: Datos_IntDecimalesCon,
				StrFormatoValorContable: Datos_StrFormatoValorContable,
				IntFormatoDocumentoCon: txt_hgi_ContableIntFormatoDocumentoCon,

				//Nómina/Generales
				IntInTervalo: Datos_IntInTerValo,
				IntPeriodosNom: Datos_IntPeriodosNom,
				StrFormatoCantidadN: Datos_StrFormatoCantidadN,
				StrFormatoValorN: Datos_StrFormatoValorN,
				IntDecimalesNom: Datos_IntDecimalesNom,
				IntFormatoDocumentoNom: txt_hgi_NominaIntFormatoDocumentoNom,

				//Nómina/Conceptos
				StrConceptoBasico: txt_hgi_NominaStrConceptoBasico,
				StrConceptoBasicoTurno: txt_hgi_NominaStrConceptoBasicoTurno,
				StrCHorasOD: txt_hgi_NominaStrCHorasOD,
				StrCHorasON: txt_hgi_NominaStrCHorasON,
				StrCHorasFD: txt_hgi_NominaStrCHorasFD,
				StrCHorasFN: txt_hgi_NominaStrCHorasFN,
				StrCHorasED: txt_hgi_NominaStrCHorasED,
				StrCHorasEN: txt_hgi_NominaStrCHorasEN,
				StrCHorasEFD: txt_hgi_NominaStrCHorasEFD,
				StrCHorasEFN: txt_hgi_NominaStrCHorasEFN,
				StrConceptoCesantias: txt_hgi_NominaStrConceptoCesantias,
				StrConceptoIntCesantias: txt_hgi_NominaStrConceptoIntCesantias,
				StrConceptoPrima: txt_hgi_NominaStrConceptoPrima,
				StrConceptoVacaciones: txt_hgi_NominaStrConceptoVacaciones,
				StrConceptoVacacionesCom: txt_hgi_NominaStrConceptoVacacionesCom,

			});
			console.log(datos);
			SrvParametrosGenerales.Editar(datos).then(function (data) {
				CargarCampos(data);
				InhabilitarCampos(data);

				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
				try {
					//Se actualizan los parametros generales configurados en la session del usuario.
					$rootScope.ActualizarParametrosGeneralesConfig();
				} catch (e) {

				}
			}, function (response) {
				$('#txtIntIdTransaccion').focus();
			});
		}

		function CambiarTab(Tab) {
			$("#tabs_parametros_General").removeClass("active");
			$("#tabs_parametros_content_General").removeClass("active");

			$("#tabs_parametros_Admin").removeClass("active");
			$("#tabs_parametros_content_Admin").removeClass("active");

			$("#tabs_parametros_Contable").removeClass("active");
			$("#tabs_parametros_content_Contable").removeClass("active");

			$("#tabs_parametros_Nomina").removeClass("active");
			$("#tabs_parametros_content_Nomina").removeClass("active");

			$("#tabs_parametros_" + Tab).addClass("active");
			$("#tabs_parametros_content_" + Tab).addClass("active");
			$("#tabs_parametros_" + Tab).click();
		}

	}, function (response) {
	});


	/* CORREOS*/

	// Obtener la grid
	$("#ParametrosGeneralesCorreos").dxDataGrid({
		dataSource: {
			store: AlmacenCorreos,
			reshapeOnPush: true
		},
		"export": {
			enabled: true,
			fileName: "Correos",
			id: "BtnExportar",
			allowExportSelectedData: false, texts: {
				exportAll: "Exportar a Excel"
			}
		},
		rowAlternationEnabled: true,
		showRowLines: true,
		showColumnLines: true,
		showBorders: true,
		focusedRowEnabled: true,
		keyExpr: "IdSeguridad",
		filterRow: {
			visible: true,
			applyFilter: "auto"
		},
		headerFilter: {
			visible: true
		},
		paging: {
			pageSize: 10
		},
		pager: {
			showPageSizeSelector: true,
			allowedPageSizes: [10, 15, 20],
			showInfo: true
		},
		onToolbarPreparing: function (e) {
			var dataGrid = e.component;

			e.toolbarOptions.items.unshift({

				location: "after",
				widget: "dxButton",
				options: {
					icon: "refresh", elementAttr: {
						title: "Actualizar"
					},
					onClick: function () {
						Obtener();
					}
				}
			})
		},

		columns: [

		{
			caption: "Tipo",
			dataField: "StrtipoCorreo",
			dataType: "string",

		}, {

			caption: "Email Remite",
			dataField: "StrMailEnvio",
			dataType: "string",

		}, {

			caption: "Nombre Remite",
			dataField: "StrMailEnvioNombre",
			dataType: "string",

		}, {

			caption: "Cuenta",
			dataField: "StrCuentaEnvio",
			dataType: "string",

		}, {

			caption: "Email CCO",
			dataField: "StrMailEnvioCCO",
			dataType: "string",

		}]
	});


	//Obtener la información de la grid

	function Obtener() {
		Correos_Storage = [];

		SrvCorreos.Obtener().then(function (response) {

			//AlmacenCorreos = new DevExpress.data.ArrayStore({
			//    key: "IdSeguridad",
			//    data: response
			//});

			//Cargar Grid Correos
			$("#ParametrosGeneralesCorreos").dxDataGrid({
				dataSource: response,
				editing: {
					mode: "row",
					allowUpdating: true,
					allowAdding: true,
					allowDeleting: true,

					"texts": {
						addRow: "Agregar",
						cancelAllChanges: "Descartar",
						cancelRowChanges: "Cancelar",
						confirmDeleteMessage: "¿Desea eliminar el registro?",
						deleteRow: "Eliminar",
						editRow: "Editar",
						saveAllChanges: "Guardar",
						saveRowChanges: "Guardar",
						undeleteRow: "Recuperar",
						validationCancelChanges: "Cancelar"

					},

				},
				"export": {
					enabled: true,
					fileName: "Correos",
					id: "BtnExportar",
					allowExportSelectedData: false, texts: {
						exportAll: "Exportar a Excel"
					}
				},
				rowAlternationEnabled: true,
				showRowLines: true,
				showColumnLines: true,
				showBorders: true,
				focusedRowEnabled: true,
				keyExpr: "IdSeguridad",
				filterRow: {
					visible: true,
					applyFilter: "auto"
				},
				headerFilter: {
					visible: true
				},
				paging: {
					pageSize: 10
				},
				pager: {
					showPageSizeSelector: true,
					allowedPageSizes: [10, 15, 20],
					showInfo: true
				},

				// Insertar
				onRowInserting: function (e) {
					console.log("Insertando " + e.data.StrtipoCorreo);

					var ObjCorreos = ({

						IdSeguridad: e.data.IdSeguridad,
						StrtipoCorreo: e.data.StrtipoCorreo,
						StrMailEnvio: e.data.StrMailEnvio,
						StrMailEnvioNombre: e.data.StrMailEnvioNombre,
						StrCuentaEnvio: e.data.StrCuentaEnvio,
						StrMailEnvioCCO: e.data.StrMailEnvioCCO,

					});

					SrvCorreos.Guardar(ObjCorreos).then(function (data) {

						var nuevoCorreos = [
						{

							IdSeguridad: e.data.IdSeguridad,
							StrMailEnvio: e.data.StrMailEnvio,
							StrMailEnvioNombre: e.data.StrMailEnvioNombre,
							StrCuentaEnvio: e.data.StrCuentaEnvio,
							StrMailEnvioCCO: e.data.StrMailEnvioCCO,

						}];

					});
				},

				//Actualizar
				onRowUpdating: function (e) {
					console.log("Actualizando " + e.newData.StrtipoCorreo);

					var ObjCorreosActualizar = ({


						StrMailEnvio: (e.newData.StrMailEnvio == undefined) ? e.oldData.StrMailEnvio : e.newData.StrMailEnvio,
						StrMailEnvioNombre: (e.newData.StrMailEnvioNombre == undefined) ? e.oldData.StrMailEnvioNombre : e.newData.StrMailEnvioNombre,
						StrCuentaEnvio: (e.newData.StrCuentaEnvio == undefined) ? e.oldData.StrCuentaEnvio : e.newData.StrCuentaEnvio,
						StrMailEnvioCCO: (e.newData.StrMailEnvioCCO == undefined) ? e.oldData.StrMailEnvioCCO : e.newData.StrMailEnvioCCO,


					})


					SrvCorreos.Editar(e.key, ObjCorreosActualizar).then(function (data) {

						var CorreosActualizado =

						{

							StrMailEnvio: e.newData.StrMailEnvio,
							StrMailEnvioNombre: e.newData.StrMailEnvioNombre,
							StrCuentaEnvio: e.newData.StrCuentaEnvio,
							StrMailEnvioCCO: e.newData.StrMailEnvioCCO,
						}
					})
				},

				//Eliminar
				onRowRemoved: function (e) {
					SrvCorreos.Eliminar(e.data.IdSeguridad).then(function (Data) {
						AlmacenCorreos.push([{
							type: "remove",
							key: Data.IdSeguridad

						}]);

					})

				},

				onToolbarPreparing: function (e) {
					var dataGrid = e.component;

					e.toolbarOptions.items.unshift({

						location: "after",
						widget: "dxButton",
						options: {
							icon: "refresh", elementAttr: {
								title: "Actualizar"
							},
							onClick: function () {
								Obtener();
							}
						}
					})
				},

				columns: [

				{
					caption: "Tipo",
					dataField: "StrtipoCorreo",
					dataType: "string",

				}, {

					caption: "Email Remite",
					dataField: "StrMailEnvio",
					dataType: "string",

				}, {

					caption: "Nombre Remite",
					dataField: "StrMailEnvioNombre",
					dataType: "string",

				}, {

					caption: "Cuenta",
					dataField: "StrCuentaEnvio",
					dataType: "string",

				}, {

					caption: "Email CCO",
					dataField: "StrMailEnvioCCO",
					dataType: "string",

				}]
			});


		});

	}


	/*PESTAÑA PLANTILLAS*/
	Maestro_PlantillasCorreo_Obtener();

	function Maestro_PlantillasCorreo_Obtener() {
		PlantillasCorreo_Storage = [];
		AlmacenPlantillasCorreo = new DevExpress.data.ArrayStore({
			key: "IdSeguridad",
			data: PlantillasCorreo_Storage
		});
		SrvPlantillasCorreo.ConsultarTodo().then(function (response) {

			SrvDatosFijos.ConsultarPlantillaCorreo().then(function (data) {
				Tipos_Planilla_Correos = data;
				$rootScope.ConsultarPlantillasCorreo(response);
			});

		});
	}

	$rootScope.CargarPlantillasCorreo = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				PlantillasCorreo_Storage = d;
				AlmacenPlantillasCorreo.push([{ type: "insert", data: PlantillasCorreo_Storage }]);
			});
		}
	}

	$rootScope.ConsultarPlantillasCorreo = function (data) {
		Agregar = data.Ingresar;
		Editar = data.Editar;
		Eliminar = data.Eliminar;

		data = data.Datos;
		PlantillasCorreo = data;
		$rootScope.CargarPlantillasCorreo(PlantillasCorreo);

		$("#gridParametrosGeneralesPlantillas").dxDataGrid({
			dataSource: {
				store: AlmacenPlantillasCorreo,
				reshapeOnPush: true
			},
			editing: {
				mode: "row",
				allowUpdating: Editar,
				allowAdding: Agregar,
				allowDeleting: Eliminar,
				"texts": {
					addRow: "Agregar",
					cancelAllChanges: "Descartar",
					cancelRowChanges: "Cancelar",
					confirmDeleteMessage: "¿Desea eliminar el registro?",
					deleteRow: "Eliminar",
					editRow: "Editar",
					saveAllChanges: "Guardar",
					saveRowChanges: "Guardar",
					undeleteRow: "Recuperar",
					validationCancelChanges: "Cancelar"
				},
			},			
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			keyExpr: "IdSeguridad",
			filterRow: {
				visible: true,
				applyFilter: "auto"
			},
			headerFilter: {
				visible: true
			},
			paging: {
				pageSize: 10
			},
			pager: {
				showPageSizeSelector: true,
				allowedPageSizes: [10, 15, 20],
				showInfo: true
			},
			// Insertar
			onRowInserting: function (e) {
				console.log(e.data);
				var ObjCorreos = ({
					IdSeguridad: e.data.IdSeguridad,
					IntTipoPlantilla: e.data.IntTipoPlantilla,
					StrTitulo: e.data.StrTitulo,
					StrMensaje: e.data.StrMensaje,
				});
				SrvPlantillasCorreo.Guardar(ObjCorreos).then(function (data) {
					var nuevoCorreos = [{
						IdSeguridad: e.data.IdSeguridad,
						IntTipoPlantilla: e.data.IntTipoPlantilla,
						StrTitulo: e.data.StrTitulo,
						StrMensaje: e.data.StrMensaje,
					}];
				});
			},
			//Actualizar
			onRowUpdating: function (e) {
				console.log(e);
				var ObjCorreosActualizar = ({
					IdSeguridad: (e.newData.IdSeguridad == undefined) ? e.oldData.IdSeguridad : e.newData.IdSeguridad,
					IntTipoPlantilla: (e.newData.IntTipoPlantilla == undefined) ? e.oldData.IntTipoPlantilla : e.newData.IntTipoPlantilla,
					StrTitulo: (e.newData.StrTitulo == undefined) ? e.oldData.StrTitulo : e.newData.StrTitulo,
					StrMensaje: (e.newData.StrMensaje == undefined) ? e.oldData.StrMensaje : e.newData.StrMensaje,
				});
				SrvPlantillasCorreo.Editar(ObjCorreosActualizar).then(function (data) {
					var CorreosActualizado = {
						IdSeguridad: e.newData.IdSeguridad,
						IntTipoPlantilla: e.newData.IntTipoPlantilla,
						StrTitulo: e.newData.StrTitulo,
						StrMensaje: e.newData.StrMensaje,
					}
				});
			},
			//Eliminar
			onRowRemoved: function (e) {
				SrvPlantillasCorreo.Eliminar(e.data.IdSeguridad).then(function (Data) {
					AlmacenCorreos.push([{
						type: "remove",
						key: Data.IdSeguridad
					}]);
				})
			},
			onToolbarPreparing: function (e) {
				var dataGrid = e.component;

				e.toolbarOptions.items.unshift({

					location: "after",
					widget: "dxButton",
					options: {
						icon: "refresh", elementAttr: {
							title: "Actualizar"
						},
						onClick: function () {
							Maestro_PlantillasCorreo_Obtener();
						}
					}
				})
			},
			columns: [
			{
				caption: "Plantilla",
				dataField: "IntTipoPlantilla",
				lookup: {
					dataSource: Tipos_Planilla_Correos,
					displayExpr: "Descripcion",
					valueExpr: "Codigo"
				},
			},
			{
				caption: "Título",
				dataField: "StrTitulo",
				dataType: "string",
			},
			{
				caption: "Mensaje",
				dataField: "StrMensaje",
				dataType: "string",
			},
			]
		});

	}

});

var datos_modo_contable = [
{ Codigo: 0, Descripcion: 'Solo PCGA', },
{ Codigo: 1, Descripcion: 'Solo NIIF', },
{ Codigo: 2, Descripcion: 'Mixto', },
];

var datos_intervalo_nomina = [
{ Codigo: 0, Descripcion: 'Semanal', },
{ Codigo: 1, Descripcion: 'Decadal', },
{ Codigo: 2, Descripcion: 'Catorcenal', },
{ Codigo: 3, Descripcion: 'Quincenal', },
{ Codigo: 4, Descripcion: 'Mensual', },
];