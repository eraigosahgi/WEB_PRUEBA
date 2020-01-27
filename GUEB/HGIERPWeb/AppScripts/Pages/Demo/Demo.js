app.controller('DemoController', function DemoController($scope, $rootScope, $location, SrvComboTabla) {

	$('#lbltituloPagina').text("Maestro de Demos");
	$('#lblRutaPagina').text("Demo");


	$scope.Tabs = [
	{ id: "1", des: "Maestro de Unidades", pages: "../../../Views/Pages/General/ImpuestosUnidades/UnidadesConsulta.html" },
	{ id: "2", des: "Maestro de Productos", pages: "../../../Views/Pages/Administrativo/Productos/ProductosConsulta.html" }];


	SrvComboTabla.ObtenerFiltro(
	{		
		Nombre: 'Terceros',
		urlapi: '/api/Terceros/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 0,
		Campo_Seguridad: "IdSeguridad",
		LargoCodigo: 3,
		LargoTexto: 9
	}
		).then(function (Datos) {
			$scope.CboUnidades = Datos;
			setTimeout(function () {
				$("#txt_filtro_Unidades").focus();
			}, 1000);
		});

	$("#simple").dxTextBox({
		value: "",
		tabIndex: 1
	});

	$("#simple2").dxTextBox({
		value: "",
		tabIndex: 2
	});

	SrvComboTabla.ObtenerFiltro(
	{
		Titulo: 'Unidades 2',
		Nombre: 'Empresas',
		urlapi: '/api/Empresas/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 3,
		LargoCodigo: 3,
		LargoTexto: 9
	}
		).then(function (Datos) {
			$scope.CboUnidades2 = Datos;
		});

	$("#simple3").dxTextBox({
		value: "",
		tabIndex: 4,
		onValueChanged: function (data) {
			validarcampoRequerido(data, "Debe seleccionar la unidad");
		}
	});


	var validarcampoRequerido = function (params, mensaje) {

		if (params.value === "" || params.value === undefined) {
			params.component.option({
				validationError: { message: mensaje },
				isValid: false
			});
			return;
		}
		params.component.option("isValid", true);
	}

	//Formulario que envia datos al servidor luego de validar campos requeridos
	//$("#frmDemo").on("submit", function (e) {
	//	alert("Formulario enviado");
	//	e.preventDefault();
	//});
	//Botoón guardar
	$("#Guardar").dxButton({
		tabIndex: 7,
		text: "Guardar",
		type: "default",
		//useSubmitBehavior: true
		onClick: function (e) {
			$scope.addItem({ id: "3", des: "Maestro de Productos", pages: "../../../Views/Pages/Administrativo/Movimientos/Documentos.html" });
		}
	});

	$scope.CerrarTab = function (data) {
		alert(data);
		$scope.$apply();
	};

	$scope.addItem = function (item) {
		$scope.Tabs.push(item);
		$scope.$apply();
	}

	$scope.removeItem = function (index) {
		$scope.Tabs.splice(index, 1);
	}



});


