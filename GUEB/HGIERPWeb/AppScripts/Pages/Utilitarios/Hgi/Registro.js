var GrupoValidarRegistroHgi = "GrupoValidarRegistroHgi";

app.controller('RegistroHgiController', function RegistroHgiController($scope, $rootScope, $location, SrvComboTabla, SrvLicenciamiento) {

	//Se definen titulos para la pagina y su ubicación
	$('#lbltituloPagina').text("Registro de Aplicativos");
	$('#lblRutaPagina').text("Registro");

	$("#summary_RegistroHgi").dxValidationSummary({ validationGroup: GrupoValidarTerceroGestion });

	SrvComboTabla.ObtenerFiltro({
		Titulo: "Tercero",
		Nombre: "Tercero",
		urlapi: '/api/Terceros/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 1,
		LargoCodigo: 4,
		LargoTexto: 8,
		Campo_Seguridad: "IdSeguridad",
		EsFiltro: true,
		Grupo_Validacion: GrupoValidarRegistroHgi
	}
	).then(function (Datos) {
		$scope.txtIdEmpresa_Registro = Datos;
	});

	$("#BtnActualizarLicencia").dxButton({
		tabIndex: 2,
		icon: 'download',
		text: "Actualizar Licencia",
		type: "default",
		validationGroup: GrupoValidarRegistroHgi,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				ActualizarLicencia();
			}
		}
	});

	function ActualizarLicencia() {
		
		SrvLicenciamiento.ValidacionLicencia(txt_hgi_Tercero, true).then(function (response) {
			LoadSwalBasic('success', 'Notificación', 'Licencia actualizada correctamente.', 'btn btn-success', 'Aceptar');
			Set_Tercero();
		}, function errorCallback(response) {
			$('#wait').hide();
			swal.fire({
				title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
			});
		});

	}

});