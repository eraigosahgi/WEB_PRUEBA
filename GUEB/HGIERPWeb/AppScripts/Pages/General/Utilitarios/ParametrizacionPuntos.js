app.controller('ParametrizacionPuntosController', function ParametrizacionPuntosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvParametrizacionPuntos) {


	var Datos_IntFormapago,
		Datos_IntPuntos,
		Datos_IntValorTotal,
		Datos_IntTipo,
		Datos_IdSeguridad,
		Datos_StrLinea,
		Datos_StrGrupo


	CargarListaLookup("/api/FormasPago/ConsultarNew?valida_permiso=false", "TxtPrmPuntos_FormaPago", "", "IntIdFormaPago", "StrDescripcion", 2640616101);
	$("#TxtPrmPuntos_FormaPago").dxLookup({
		label: "Forma Pago",
		tabIndex: 1,
		dropDownOptions: {
			hideOnOutsideClick: true,
			showTitle: true,
		},
		disabled: true,
		searchEnabled: true,
		onValueChanged: function (e) {
			Datos_IntFormapago = e.value;
		}

	});

	CargarListaLookup("/api/Lineas/ConsultarNew?valida_permiso=false", "TxtPrmPuntos_Linea", "", "StrIdLinea", "StrDescripcion", 2640616102);
	$("#TxtPrmPuntos_Linea").dxLookup({
		label: "Linea",
		tabIndex: 1,
		dropDownOptions: {
			hideOnOutsideClick: true,
			showTitle: true,
		},
		disabled: true,
		searchEnabled: true,
		onValueChanged: function (e) {
			Datos_IntFormapago = e.value;
		},
		fieldTemplate: function (datos) {
			try {
				$('#TxtPrmPuntos_Linea > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('Todos');
			} catch (e) { }
		},

	});

	CargarListaLookup("api/Grupos/Obtener?valida_permiso=false", "TxtPrmPuntos_Grupo", "", "StrIdGrupo", "StrDescripcion", 2640616103);
	$("#TxtPrmPuntos_Grupo").dxLookup({
		label: "Grupo",
		tabIndex: 1,
		dropDownOptions: {
			hideOnOutsideClick: true,
			showTitle: true,
		},
		disabled: true,
		searchEnabled: true,
		onValueChanged: function (e) {
			Datos_IntFormapago = e.value;
		},
		fieldTemplate: function (datos) {
			try {
				$('#TxtPrmPuntos_Grupo > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('Todos');
			} catch (e) { }
		},

	});

	SrvParametrizacionPuntos.ObtenerPrmFormaPago(1).then(function (data) {

		console.log(data);

		Datos_IntFormapago = data.Datos[0].IntFormaPago;
		Datos_IntPuntos = data.Datos[0].IntPuntos;
		Datos_IntValorTotal = data.Datos[0].IntValorTotal;
		Datos_IntTipo = data.Datos[0].IntTipo;
		Datos_IdSeguridad = data.Datos[0].IdSeguridad;


		//BOTONES FORMULARIOs
		$("#BtnGuardarPrmPuntos").dxButton({
			icon: 'save',
			text: "Guardar",
			type: "default",
			visible: false,
			//validationGroup: GrupoValidarParametrosGenerales,
			onClick: function (e) {

				GuardarParametros();

				//$("#ParametrosGeneralesCorreos").dxDataGrid("instance").saveEditData();

				//$("#gridParametrosGeneralesPlantillas").dxDataGrid("instance").saveEditData();

				//$("#Grid_ParametrosGenerales_Pos_Pendientes").dxDataGrid("instance").saveEditData();

				/*var result = e.validationGroup.validate();
				if (result.isValid) {
					GuardarParametros();
				}*/
			}
		});

		$("#BtnEditarPrmPuntos").dxButton({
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

		$("#BtnConsultarPrmPuntos").dxButton({
			text: "Consultar",
			type: "default",
			visible: data.Editar,
			onClick: function (e) {

			}
		});

		$("#TxtPrmPuntos_FormaPago").dxLookup("option", "value", Datos_IntFormapago);
		$("#TxtPrmPuntos_Linea").dxLookup("option", "value", Datos_StrLinea);
		$("#TxtPrmPuntos_Grupo").dxLookup("option", "value", Datos_StrGrupo);

		$("#TxtPrmPuntos_Puntos").dxNumberBox({
			label: "Puntos",
			name: "TxtPrmPuntos_Puntos",
			accessKey: "TxtPrmPuntos_Puntos",
			showSpinButtons: true,
			min: 0,
			tabIndex: 2,
			disabled: true,
			value: Datos_IntPuntos,
			onValueChanged: function (data) {
				Datos_IntPuntos = data.value;
			}, //onKeyDown: function (data) {
			//	if (data.event.key == "Enter") {
			//		TeclaEnterParametrosGenerales("TxtPrmPuntos_ValorPuntos");
			//	}
			//}
		});

		$("#TxtPrmPuntos_ValorPuntos").dxNumberBox({
			label: "Valor de los puntos",
			name: "TxtPrmPuntos_ValorPuntos",
			accessKey: "TxtPrmPuntos_ValorPuntos",
			showSpinButtons: false,
			min: 0,
			tabIndex: 3,
			format: {
				type: "fixedPoint",
				precision: ptro_gen_valor_decimales
			},
			disabled: true,
			value: Datos_IntValorTotal,
			onValueChanged: function (data) {
				Datos_IntValorTotal = data.value;
			}//, onKeyDown: function (data) {
			//	if (data.event.key == "Enter") {
			//		TeclaEnterParametrosGenerales("TxtPrmPuntos_ValorPuntos");
			//	}
			//}
		});


	});


	function HabilitarCampos() {
		$("#TxtPrmPuntos_FormaPago").dxLookup({ disabled: false });
		$("#TxtPrmPuntos_Puntos").dxNumberBox({ disabled: false });
		$("#TxtPrmPuntos_ValorPuntos").dxNumberBox({ disabled: false });
		$("#TxtPrmPuntos_Linea").dxLookup({ disabled: false });
		$("#TxtPrmPuntos_Grupo").dxLookup({ disabled: false });

		$("#BtnGuardarPrmPuntos").dxButton({ visible: true });
		$("#BtnEditarPrmPuntos").dxButton({ visible: false });
	}

	function InhabilitarCampos(datos) {
		$("#TxtPrmPuntos_FormaPago").dxLookup({ disabled: true });
		$("#TxtPrmPuntos_Puntos").dxNumberBox({ disabled: true });
		$("#TxtPrmPuntos_ValorPuntos").dxNumberBox({ disabled: true });
		$("#TxtPrmPuntos_Linea").dxLookup({ disabled: true });
		$("#TxtPrmPuntos_Grupo").dxLookup({ disabled: true });

		$("#BtnGuardarPrmPuntos").dxButton({ visible: false });
		$("#BtnEditarPrmPuntos").dxButton({ visible: (datos != null) ? datos.Editar : false });
	}

	function GuardarParametros() {
		var Datos = ({
			IntFormaPago: Datos_IntFormapago,
			IntPuntos: Datos_IntPuntos,
			IntValorTotal: Datos_IntValorTotal,
			IntTipo: Datos_IntTipo,
			IdSeguridad: Datos_IdSeguridad
		});

		SrvParametrizacionPuntos.ActualizarPrmFormaPago(Datos).then(function (data) {
			InhabilitarCampos(data);
		})
	}
});