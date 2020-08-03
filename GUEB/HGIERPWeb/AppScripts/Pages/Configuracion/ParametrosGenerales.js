var GrupoValidarParametrosGenerales = "GrupoValidarParametrosGenerales";

app.controller('ParametrosGeneralesController', function ParametrosGeneralesController($scope, $rootScope, $location, SrvParametrosGenerales) {

	//Campos Pestaña General
	var Datos_IntModoGral;

	//Campos Pestaña Administrativo
	var Datos_StrFormatoValor, Datos_StrFormatoValorD, Datos_StrFormatoPrecio, Datos_StrFormatoCantidad, Datos_StrFormatoPorcentaje, Datos_IntDecimalesAdm, Datos_IntDecimalesAdmD,
	Datos_IntDecimalesPrecio, Datos_IntDecimalesCan, Datos_IntDecimalesPorcentaje;
	function SeleccionarItem(miArray, ID) {
		for (var i = 0; i < miArray.length; i += 1) {
			if (ID == miArray[i].Codigo) {
				return i;
			}
		}
	}
	SrvParametrosGenerales.Obtener().then(function (data) {

		if (data.Datos != null) {
			CargarCampos(data);
		}

		function CargarCampos(data) {

			var datos = data.Datos;

			//Campos Pestaña General
			$("#TxtPrm_General_IntModoGral").dxRadioGroup({
				tabIndex: 10000,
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
			});

			//Campos Pestaña Administrativo
			$("#TxtPrm_AdminGeneral_StrFormatoValor").dxTextBox({
				tabIndex: 1000,
				mode: "text",
				width: "100%",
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
				tabIndex: 1000,
				mode: "text",
				width: "100%",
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
				tabIndex: 1000,
				mode: "text",
				width: "100%",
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
				tabIndex: 1000,
				mode: "text",
				width: "100%",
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
				tabIndex: 1000,
				mode: "text",
				width: "100%",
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
				tabIndex: opcion_permiso + 1016,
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
				tabIndex: opcion_permiso + 1016,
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
				tabIndex: opcion_permiso + 1016,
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
				tabIndex: opcion_permiso + 1016,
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
				tabIndex: opcion_permiso + 1016,
				showSpinButtons: true,
				width: "70%",
				disabled: true,
				value: datos.IntDecimalesPorcentaje,
				onValueChanged: function (data) {
					Datos_IntDecimalesPorcentaje = data.value;
				},
				onContentReady: function (data) {
					Datos_IntDecimalesPorcentaje = datos.IntDecimalesPorcentaje;
				}
			});

			//Validar Permiso de Edición para Habilitar Campos y Botón

			//BOTONES FORMULARIO
			$("#BtnGuardar").dxButton({
				tabIndex: 10000,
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
				tabIndex: 10000,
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

			$("#BtnGuardar").dxButton({ visible: true });
			$("#BtnEditar").dxButton({ visible: false });
		}

		function InhabilitarCampos(datos) {
			console.log(datos);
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

			$("#BtnGuardar").dxButton({ visible: false });
			$("#BtnEditar").dxButton({ visible: datos.Datos.Editar });
		}

		function GuardarParametros() {

			var datos = ({
				IntModoGral: Datos_IntModoGral,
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
			});

			SrvParametrosGenerales.Editar(datos).then(function (data) {
				CargarCampos(data);
				InhabilitarCampos(data);

				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
			}, function (response) {
				$('#txtIntIdTransaccion').focus();
			});
		}

	}, function (response) {
	});




});

var datos_modo_contable = [
{ Codigo: 0, Descripcion: 'Solo PCGA', },
{ Codigo: 1, Descripcion: 'Solo NIIF', },
{ Codigo: 2, Descripcion: 'Mixto', },
];