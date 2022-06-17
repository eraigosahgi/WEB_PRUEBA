//DevExpress.localization.locale(navigator.language);

var Calendario = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoCalendarioGlobal;

Calendario_Storage = [];
AlmacenCalendario = new DevExpress.data.ArrayStore({
	key: "IdCalendario",
	data: Calendario_Storage
});

app.controller('ConsultaCalendarioController', function ConsultaCalendarioController($scope, $rootScope, $location, SrvCalendario) {

	var Datos_Calendario_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

	//Se definen titulos para la pagina y su ubicación
	$('#lbltituloPagina').text("Calendario " + Datos_Calendario_usuario[0].IntAnoAd);
	$('#lblRutaPagina').text("Calendario");

	Maestro_Calendario_Obtener();

	function Maestro_Calendario_Obtener() {
		Calendario_Storage = [];
		AlmacenCalendario = new DevExpress.data.ArrayStore({
			key: "IdCalendario",
			data: Calendario_Storage
		});
		SrvCalendario.Consultar(Datos_Calendario_usuario[0].IntAnoAd).then(function (response) {
			$rootScope.consultarCalendario(response);
		});
	}

	$scope.CodigoCalendario;

	//Consultar Calendario
	$rootScope.consultarCalendario = function (data) {

		Agregar = data.Ingresar;
		Editar = data.Editar;
		Eliminar = data.Eliminar;

		data = data.Datos;
		Calendario = data;
		$rootScope.cargarCalendario(Calendario);
		$("#gridCalendario").dxDataGrid({
			dataSource: {
				store: AlmacenCalendario,
				reshapeOnPush: true
			},
			"export": {
				enabled: true,
				fileName: "Calendario",
				id: "BtnExportar",
				allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel"}
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			keyExpr: "IdCalendario",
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
			columnChooser: {
				enabled: true,
				mode: "select",
				title: "Selector de Columnas"
			},
			onContentReady: function (e) {

			},
			onCellPrepared: function (options) {
				var fieldData = options.value,
					fieldHtml = "";
			},
			onToolbarPreparing: function (e) {
				var dataGrid = e.component;

				e.toolbarOptions.items.unshift({

					location: "after",
					widget: "dxButton",
					options: {
						icon: "refresh", elementAttr: { title: "Actualizar" },
						onClick: function () {
							Maestro_Calendario_Obtener();
						}
					}
				},
				{
					location: "after",
					widget: "dxButton",
					visible: Agregar,
					options: {
						icon: "add", elementAttr: { title: "Nuevo" },
						onClick: function () {
							abrirModal('modal_Calendario');
							$rootScope.nuevaCalendario();
						}
					}
				})
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoCalendarioGlobal = e.row.key;
				} catch (e) {
					$("#gridCalendario").dxDataGrid("instance").refresh();
				}
			},
			columns: [
			{
				caption: "Gestión",
				width: "auto",
				cellTemplate: function (container, options) {

					//Agregar = options.data.Permiso.Ingresar;

					Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
					Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

					$("<div>")
						.append(
							$("<a style='display: inline-block; text-decoration: none; margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({ elementAttr: { title: "Editar" },
								onClick: function () {
									abrirModal('modal_Calendario');
									$rootScope.editarCalendario(options.data);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({ elementAttr: { title: "Eliminar" },
								onClick: function () {
									//Eliminar
									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IdCalendario + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCalendario, options.data.IdCalendario);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
				}
			},
			{
				caption: "Año",
				dataField: "IntAno",
				dataType: "string"
			},
			{
				caption: "Periodo",
				dataField: "IntPeriodo",
				dataType: "string"
			},
			{
				caption: "Fecha Inicial",
				dataField: "DatFechaInicial",
				dataType: "date",
				format: "yyyy-MM-dd",
			},
			{
				caption: "Fecha Fin",
				dataField: "DatFechaFinal",
				dataType: "date",
				format: "yyyy-MM-dd",
			}]
		});
		$("#gridCalendario").dxDataGrid("instance").refresh();

	}

	//Eliminar Calendario
	$rootScope.EliminarCalendario = function (Calendario) {
		var datos = Calendario.split("-");
		var anyo = datos[0], periodo = datos[1];

		SrvCalendario.Eliminar(anyo, periodo).then(function (data) {
			AlmacenCalendario.push([{
				type: "remove",
				key: Calendario
			}]);

			$("#gridCalendario").dxDataGrid("instance").refresh();
		});
	}

	//Boton actualizar
	$("#BtnActualizarCalendario").dxButton({
		icon: "refresh", elementAttr: { title: "Actualizar" },
		onClick: function (e) {
			Maestro_Calendario_Obtener();
		}
	});

	//Carga los Datos al array
	$rootScope.cargarCalendario = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				Calendario_Storage = d;
				AlmacenCalendario.push([{ type: "insert", data: Calendario_Storage }]);
			});
		}
	}

});


var Datos_Calendario_DatFechaFinal,
	Datos_Calendario_DatFechaInicial,
	Datos_Calendario_IntAno,
	Datos_Calendario_IntDias,
	Datos_Calendario_IntFestivos,
	Datos_Calendario_IntPeriodo,
	Datos_Calendario_IntTasa;

app.controller('GestionCalendarioController', function GestionCalendarioController($scope, $rootScope, $location, SrvCalendario) {

	var ValidarGestionCalendario = "ValidarGestionCalendario";
	$("#summary_Calendario").dxValidationSummary({ validationGroup: ValidarGestionCalendario });

	$("#txtCalendario_Periodo").dxTextBox({
		tabIndex: 23101520,
		accessKey: "IdCalendario",
		onValueChanged: function (data) {
			Datos_Calendario_IntPeriodo = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionCalendario,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el código."
		}]
	});

	$("#txtCalendario_FechaInicial").dxDateBox({
		tabIndex: 23101521,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			if (data.value != "") {
				Datos_Calendario_DatFechaInicial = new Date(data.value).toDateString();
			}
			$("#txtCalendario_FechaFinal").dxDateBox({ min: Datos_Calendario_DatFechaInicial });
		}
	}).dxValidator({
		validationGroup: ValidarGestionCalendario,
		validationRules: [{
			type: "required",
			message: "Debe Indicar la fecha inicial."
		}]
	});

	$("#txtCalendario_FechaFinal").dxDateBox({
		tabIndex: 23101522,
		width: '100%',
		displayFormat: "yyyy-MM-dd",
		onValueChanged: function (data) {
			if (data.value != "") {
				Datos_Calendario_DatFechaFinal = new Date(data.value).toDateString();
			}
			$("#txtCalendario_FechaInicial").dxDateBox({ max: Datos_Calendario_DatFechaFinal });
		}
	}).dxValidator({
		validationGroup: ValidarGestionCalendario,
		validationRules: [{
			type: "required",
			message: "Debe Indicar la fecha final."
		}]
	});

	$("#txtCalendario_Tasa").dxNumberBox({
		tabIndex: 23101523,
		format: "#0,##%",
		onValueChanged: function (data) {
			Datos_Calendario_IntTasa = data.value;
		}
	});

	$("#txtCalendario_Dias").dxNumberBox({
		//tabIndex: 23101524,
		onValueChanged: function (data) {
			Datos_Calendario_IntDias = data.value;
		}
	});

	$("#txtCalendario_Festivos").dxNumberBox({
		//tabIndex: 23101525,
		onValueChanged: function (data) {
			Datos_Calendario_IntFestivos = data.value;
		}
	});

	$("#txtCalendario_Anyo").dxNumberBox({
		tabIndex: 23101524,
		onValueChanged: function (data) {
			Datos_Calendario_IntAno = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionCalendario,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el año."
		}]
	});

	//Botoón guardar
	$("#BtnGuardarCalendario").dxButton({
		tabIndex: 23101525,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionCalendario,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarCalendario();
			}
		}

	});

	//Botoón cancelar
	$("#BtnCancelarCalendario").dxButton({
	    tabIndex: 23101526,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
		}
	});

	//Guardar Calendario
	function GuardarCalendario() {
		//Nuevo
		if (Proceso == "Nuevo") {

			var ObjCalendario = ({
				DatFechaFinal: Datos_Calendario_DatFechaFinal,
				DatFechaInicial: Datos_Calendario_DatFechaInicial,
				IntAno: Datos_Calendario_IntAno,
				IntDias: Datos_Calendario_IntDias,
				IntFestivos: Datos_Calendario_IntFestivos,
				IntPeriodo: Datos_Calendario_IntPeriodo,
				IntTasa: Datos_Calendario_IntTasa,
			});

			SrvCalendario.Guardar(ObjCalendario).then(function (data) {
				data = data.Datos;
				var NuevaCalendario = [{
					IdCalendario: data.IdCalendario,
					DatFechaFinal: data.DatFechaFinal,
					DatFechaInicial: data.DatFechaInicial,
					IntAno: data.IntAno,
					IntDias: data.IntDias,
					IntFestivos: data.IntFestivos,
					IntPeriodo: data.IntPeriodo,
					IntTasa: data.IntTasa,
				}];

				CodigoCalendarioGlobal = data.IdCalendario;
				$rootScope.cargarCalendario(NuevaCalendario);
				FocoRegistro(data.IdCalendario);

				$("#gridCalendario").dxDataGrid("instance").refresh();
				$("#gridCalendario").dxDataGrid("instance").focus();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');

				//Cierro la vista modal
				cerrarModal('modal_Calendario');
			}, function (response) {
				$('#txtIdCalendario').focus();
			});
		}

		//Editar
		if (Proceso == "Editar") {

			var ObjCalendario = ({
				DatFechaFinal: Datos_Calendario_DatFechaFinal,
				DatFechaInicial: Datos_Calendario_DatFechaInicial,
				IntAno: Datos_Calendario_IntAno,
				IntDias: Datos_Calendario_IntDias,
				IntFestivos: Datos_Calendario_IntFestivos,
				IntPeriodo: Datos_Calendario_IntPeriodo,
				IntTasa: Datos_Calendario_IntTasa,
			});

			SrvCalendario.Editar(ObjCalendario, Datos_Calendario_IntAno, Datos_Calendario_IntPeriodo).then(function (data) {
				data = data.Datos;
				var CalendarioActualizada = {
					IdCalendario: data.IdCalendario,
					DatFechaFinal: data.DatFechaFinal,
					DatFechaInicial: data.DatFechaInicial,
					IntAno: data.IntAno,
					IntDias: data.IntDias,
					IntFestivos: data.IntFestivos,
					IntPeriodo: data.IntPeriodo,
					IntTasa: data.IntTasa,
				};

				//Si solo cambio datos de la Calendario, entonces solo hacemos update
				AlmacenCalendario.push([{
					type: "update",
					key: CodigoCalendarioGlobal,
					data: CalendarioActualizada
				}]);

				CodigoCalendarioGlobal = data.IdCalendario;
				limpiarCalendario();
				FocoRegistro(data.IdCalendario);
				$("#gridCalendario").dxDataGrid("instance").refresh();
				$("#gridCalendario").dxDataGrid("instance").focus();

				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
				//Cierro la vista modal				
				cerrarModal('modal_Calendario');
			}, function (response) {
				$('#txtIdCalendario').focus();
			});
		}

	}

	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridCalendario").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	//Nuevo
	$rootScope.nuevaCalendario = function () {

		limpiarCalendario();

		Proceso = "Nuevo";
		$('input[accesskey="IdCalendario"]').attr('id', 'txtIdCalendario');
		setTimeout(function () {
			$('#txtIdCalendario').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarCalendario = function (data) {
		CodigoCalendarioGlobal = data.IdCalendario;

		$("#txtCalendario_Periodo").dxTextBox({ value: data.IntPeriodo, disabled: true });
		$("#txtCalendario_FechaInicial").dxDateBox({ value: data.DatFechaInicial });
		$("#txtCalendario_FechaFinal").dxDateBox({ value: data.DatFechaFinal });
		$("#txtCalendario_Tasa").dxNumberBox({ value: data.IntTasa });
		$("#txtCalendario_Dias").dxNumberBox({ value: data.IntDias, disabled: true });
		$("#txtCalendario_Festivos").dxNumberBox({ value: data.IntFestivos, disabled: true });
		$("#txtCalendario_Anyo").dxNumberBox({ value: data.IntAno, disabled: true });

		Proceso = "Editar";

		setTimeout(function () {
			$("#txtCalendario_FechaInicial").dxDateBox("instance").focus();
		}, 100);
	}

	//Limpiar formulario
	limpiarCalendario = function () {
		var Datos_Calendario_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

		$("#txtCalendario_Periodo").dxTextBox({ value: "", disabled: false });
		$("#txtCalendario_FechaInicial").dxDateBox({ value: "" });
		$("#txtCalendario_FechaFinal").dxDateBox({ value: "" });
		$("#txtCalendario_Tasa").dxNumberBox({ value: 0 });
		$("#txtCalendario_Dias").dxNumberBox({ value: 0, disabled: true });
		$("#txtCalendario_Festivos").dxNumberBox({ value: 0, disabled: true });
		$("#txtCalendario_Anyo").dxNumberBox({ value: Datos_Calendario_usuario[0].IntAnoAd });

		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
	}

	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoCalendarioGlobal != undefined && CodigoCalendarioGlobal != "") {
				AlmacenCalendario.byKey(CodigoCalendarioGlobal)
					.done(function (data) {
						abrirModal('modal_Calendario');
						$rootScope.editarCalendario(data);
					})
					.fail(function (error) {
						console.log(error);
					});
			}
		}
	});

});