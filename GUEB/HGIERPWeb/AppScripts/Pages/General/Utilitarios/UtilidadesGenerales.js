
app.controller('UtilidadesGeneralesController', function UtilidadesGeneralesController($scope, $rootScope, $location, SrvOpcionesPorUsuario, SrvUtilidadesGenerales) {

	var opcion_utilidad;

	$('#lbltituloPagina').text("Utilidades Generales");
	$('#lblRutaPagina').text("Generales");

	var GrupoValidar_UtilidadesGenerales = "summary_UtilidadesGenerales";
	$("#summary_UtilidadesGenerales").dxValidationSummary({ validationGroup: GrupoValidar_UtilidadesGenerales });

	SrvUtilidadesGenerales.ObtenerProcesosUtilidad().then(function (response) {

		$('#TxtUtilidadesGenerales_Utilidad').dxSelectBox({
			placeholder: "Seleccione una Utilidad",
			showClearButton: true,
			dataSource: response,
			displayExpr: "Descripcion",
			valueExpr: "Opcion",
			onValueChanged: function (data) {
				opcion_utilidad = data.value;
				console.log(opcion_utilidad);
			}
		}).dxValidator({
			validationGroup: GrupoValidar_UtilidadesGenerales,
			validationRules: [
			{
				type: "required",
				message: "Debe seleccionar una Utilidad para continuar."
			}]
		});
	}, function (response) {
	});


	$("#BtnUtilidadesGenerales_Ejecutar").dxButton({
		icon: "pulldown",
		text: "Ejecutar",
		type: "default",
		validationGroup: GrupoValidar_UtilidadesGenerales,
		onClick: function (e) {

			var result = e.validationGroup.validate();
			if (result.isValid) {

				var mensaje_notificacion = "";

				switch (opcion_utilidad) {
					case "231063110":
					case "264061411":
						mensaje_notificacion = "¿Desea eliminar los espacios finales al código del producto en el detalle de los documentos?";
						break;
					case "23106315":
					case "26406145":
						mensaje_notificacion = "¿Desea crear la Presentación por defecto para los productos?";
						break;
					case "231063111":
					case "264061412":
						mensaje_notificacion = "¿Desea crear el Lote por defecto para los productos?";
						break;
				}

				LoadSwalConfirm('warning', 'Utilidades Generales', mensaje_notificacion, 'btn btn-warning', 'Aceptar', 'btn btn-default', 'Cancelar', $rootScope.EjecutarUtilidad);

			}
		}
	});

	$rootScope.EjecutarUtilidad = function () {

		SrvUtilidadesGenerales.UtilidadesGenerales(opcion_utilidad).then(function (response) {
			LoadSwalBasic('success', 'Utilidades Generales', response, 'btn btn-success', 'Aceptar');
		});
	};

});