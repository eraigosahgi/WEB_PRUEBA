


app.controller('ConsultaUnidadesController', function ConsultaUnidadesController($scope,$rootScope, $http, $location) {


	
	$http.get('http://localhost:54065//api/UnidadesApi').then(function (response) {

		$("#gridUnidades").dxDataGrid({
			dataSource: response.data,
			showBorders: true,
			focusedRowEnabled: true,
			keyExpr: "StrIdUnidad",
			paging: {
				pageSize: 12
			},
			pager: {
				showPageSizeSelector: true,
				allowedPageSizes: [8, 12, 20]
			},
			columns: [
			{
				caption: "",
				cellTemplate: function (container, options) {
					$("<div>")
						.append(
							$("<a class='btn btn-success'>Editar</a> &nbsp;&nbsp;").dxButton({
								onClick: function () {
									
									$rootScope.editarUnidad(options.data.StrIdUnidad, options.data.StrDescripcion, options.data.StrCodigoDIAN);
									//$http.get('/api/Usuario?codigo_usuario=' + options.data.Usuario).then(function (responseEnvio) {

									//	var respuesta = responseEnvio.data;

									//	if (respuesta) {
									//		swal({
									//			title: 'Proceso Éxitoso',
									//			text: 'El e-mail ha sido enviado con éxito.',
									//			type: 'success',
									//			confirmButtonColor: '#66BB6A',
									//			confirmButtonTex: 'Aceptar',
									//			animation: 'pop',
									//			html: true,
									//		});
									//	} else {
									//		swal({
									//			title: 'Error',
									//			text: 'Ocurrió un error en el envío del e-mail.',
									//			type: 'Error',
									//			confirmButtonColor: '#66BB6A',
									//			confirmButtonTex: 'Aceptar',
									//			animation: 'pop',
									//			html: true,
									//		});
									//	}

									//}, function errorCallback(response) {
									//	DevExpress.ui.notify(response.data.ExceptionMessage, 'error', 10000);
									//});
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						//.append($("<a taget=_self class='icon-pencil3' style='margin-right:-20%' title='Editar' href='GestionUsuarios.aspx?IdSeguridad=" + options.data.IdSeguridad + "'>"))
						.append($(""))
						.appendTo(container);
				}
			},

			{
				dataField: "StrIdUnidad",
				caption: "Unidad",
				dataType: "string"
			}, {
				caption: "Descripcion",
				dataField: "StrDescripcion",
				dataType: "string"
			}, {
				caption: "Codigo DIAN",
				dataField: "StrCodigoDIAN",
				dataType: "string"
			}]
		});

	});
});



app.controller('GestionUnidadesController', function GestionUnidadesController($scope,$rootScope, $http, $location) {

	
	var Datos_StrIdUnidad,
		Datos_StrDescripcion,
		Datos_StrCodigoDIAN;

	$("#StrIdUnidad").dxTextBox({
		tabIndex: 0,
		onValueChanged: function (data) {
			Datos_StrIdUnidad = data.value;
		}
	}).dxValidator({
		validationRules: [{
			type: "required",
			message: "Debe Indicar el Código de la unidad"
		}, {
			type: "stringLength",
			max: 6,
			min: 1,
			message: "El código de la unidad no puede ser mayor a 6 caracteres"
		}]
	});

	$("#StrDescripcion").dxTextBox({
		tabIndex: 1,
		onValueChanged: function (data) {
			Datos_StrDescripcion = data.value;
		}
	}).dxValidator({
		validationRules: [{
			type: "required",
			message: "Debe Indicar la descripción de la unidad"
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "La descripción de la unidad no puede ser mayor a 50 caracteres"
		}]
	});

	$("#StrCodigoDIAN").dxTextBox({
		tabIndex: 2,
		onValueChanged: function (data) {
			Datos_StrCodigoDIAN = data.value;
		}
	}).dxValidator({
		validationRules: [{
			type: "stringLength",
			max: 6,
			min: 0,
			message: "La descripción de la unidad no puede ser mayor a 6 caracteres"
		}]
	});



	$("#Guardar").dxButton({
		tabIndex: 3,
		text: "Guardar",
		type: "default",
		onClick: function (e) {
			console.log("Guardar");
		}
	});
	
	$rootScope.editarUnidad = function (unidad,descripcion,codigoDIAN) {	
		$("#StrIdUnidad").dxTextBox({ value: unidad });
		$("#StrDescripcion").dxTextBox({ value: descripcion });
		$("#StrCodigoDIAN").dxTextBox({ value: codigoDIAN });

	}

});