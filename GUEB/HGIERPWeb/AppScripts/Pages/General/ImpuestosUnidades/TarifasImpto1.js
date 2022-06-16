
//DevExpress.localization.locale(navigator.language);

var TarifasImpto1 = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoTarifaImpto1Global;

TarifasImpto1_Storage = [];
AlmacenTarifasImpto1 = new DevExpress.data.ArrayStore({
	key: "IntIdCodigo",
	data: TarifasImpto1_Storage
});

app.controller('ConsultaTarifasImpto1Controller', function ConsultaTarifasImpto1Controller($scope, $rootScope, $location, SrvTarifasImpto1) {

	//Se definen titulos para la pagina y su ubicación
	$('#lbltituloPagina').text("Maestro de Tarifas de Impuestos 1");
	$('#lblRutaPagina').text("Tarifas de Impuestos 1");

	Maestro_TarifasImpto1_Obtener();

	function Maestro_TarifasImpto1_Obtener() {
		TarifasImpto1_Storage = [];
		AlmacenTarifasImpto1 = new DevExpress.data.ArrayStore({
			key: "IntIdCodigo",
			data: TarifasImpto1_Storage
		});
		SrvTarifasImpto1.Obtener().then(function (response) {
			$rootScope.consultarTarifasImpto1(response);
		});
	}
	$scope.CodigoTarifaImpto1;
	//Consultar
	$rootScope.consultarTarifasImpto1 = function (data) {
		Agregar = data.Ingresar;
		Editar = data.Editar;
		Eliminar = data.Eliminar;

		data = data.Datos;
		TarifasImpto1 = data;
		$rootScope.cargarTarifasImpto1(TarifasImpto1);
		$("#gridTarifasImpto1").dxDataGrid({
			dataSource: {
				store: AlmacenTarifasImpto1,
				reshapeOnPush: true
			},
			"export": {
				enabled: true,
				fileName: "TarifasImpto1",
				id: "BtnExportar",
				allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel"}
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			keyExpr: "IntIdCodigo",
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
			onToolbarPreparing: function (e) {
				var dataGrid = e.component;

				e.toolbarOptions.items.unshift({

					location: "after",
					widget: "dxButton",
					options: {
						icon: "refresh", elementAttr: { title: "Actualizar" },
						onClick: function () {
							Maestro_TarifasImpto1_Obtener();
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
							abrirModal('modal_TarifasImpto1');
							$rootScope.nuevaTarifaImpto1();
						}
					}
				})
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoTarifaImpto1Global = e.row.key;
				} catch (e) {
					$("#gridTarifasImpto1").dxDataGrid("instance").refresh();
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
							$("<a style='display: inline-block; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({ elementAttr: { title: "Editar" },
								onClick: function () {
									abrirModal('modal_TarifasImpto1');
									$rootScope.editarTarifaImpto1(options.data.IntIdCodigo, options.data.StrDescripcion, options.data.intValor);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({ elementAttr: { title: "Eliminar" },
								onClick: function () {
									//Eliminar
									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdCodigo + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTarifaImpto1, options.data.IntIdCodigo);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
				}
			},

			{
				dataField: "IntIdCodigo",
				caption: "Código",
				dataType: "string"
			}, {
				caption: "Descripción",
				dataField: "StrDescripcion",
				dataType: "string"
			}, {
				caption: "Porcentaje",
				dataField: "intValor",
				format: {
					type: "percent",
					precision: ptro_gen_porcentaje_decimales,
				},
			}]
		});
		$("#gridTarifasImpto1").dxDataGrid("instance").refresh();

	}

	//Eliminar
	$rootScope.EliminarTarifaImpto1 = function (objeto) {
		SrvTarifasImpto1.Eliminar(objeto).then(function (data) {
			AlmacenTarifasImpto1.push([{
				type: "remove",
				key: objeto
			}]);

			$("#gridTarifasImpto1").dxDataGrid("instance").refresh();
		});
	}

	//Carga los Datos al array
	$rootScope.cargarTarifasImpto1 = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				TarifasImpto1_Storage = d;
				AlmacenTarifasImpto1.push([{ type: "insert", data: TarifasImpto1_Storage }]);
			});
		}
	}

});


//Controlador de gestión
app.controller('GestionTarifasImpto1Controller', function GestionTarifasImpto1Controller($scope, $rootScope, $location, SrvTarifasImpto1) {


	var Datos_TarifaImpuesto_IntIdCodigo,
		Datos_TarifaImpuesto_StrDescripcion,
		Datos_TarifaImpuesto_intValor,
		Proceso = "Nuevo";

	var ValidarGestionTarifasImpto1 = "ValidarGestionTarifasImpto1";
	$("#summary_TarifasImpto1").dxValidationSummary(
	{
		validationGroup: ValidarGestionTarifasImpto1
	});

	$("#txtTarifaImpto1_Id").dxTextBox({
	    tabIndex: 231014910,
		accessKey: "IntIdCodigo",
		onValueChanged: function (data) {
			Datos_TarifaImpuesto_IntIdCodigo = data.value;
		}
		, onFocusOut: function (data) {
			if (Proceso == "Nuevo") {
				MaestroExiste(AlmacenTarifasImpto1, "IntIdCodigo", "StrDescripcion", data.component._changedValue);
			}
		}
	}).dxValidator({
		validationGroup: ValidarGestionTarifasImpto1,
		validationRules: [{
			type: "required",
			message: "Debe indicar el código"
		}, {
			type: "stringLength",
			max: 6,
			min: 1,
			message: "El código no puede ser mayor a 6 caracteres"
		}]
	});

	$("#txtTarifaImpto1_Descripcion").dxTextBox({
	    tabIndex: 231014911,
		
		onValueChanged: function (data) {
			Datos_TarifaImpuesto_StrDescripcion = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionTarifasImpto1,
		validationRules: [{
			type: "required",
			message: "Debe indicar la descripción"
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "La descripción no puede ser mayor a 50 caracteres"
		}]
	});

	$("#txtTarifaImpto1_Porcentaje").dxNumberBox({
	    tabIndex: 231014912,
		value: 0,
		max: 100,
		min: 0,
		format: {
			type: "percent",
			precision: ptro_gen_porcentaje_decimales,
		},
		onValueChanged: function (data) {
			Datos_TarifaImpuesto_intValor = data.value;
		}
	});

	//Botoón guardar
	$("#BtnGuardarTarifaImpto1").dxButton({
	    tabIndex: 231014913,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionTarifasImpto1,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarTarifaImpto1();
			}
		}

	});

	//Guardar TarifaImpto1
	function GuardarTarifaImpto1() {
		//Nuevo
		if (Proceso == "Nuevo") {

			var ObjTarifasImpto1 = ({
				IntIdCodigo: Datos_TarifaImpuesto_IntIdCodigo,
				StrDescripcion: Datos_TarifaImpuesto_StrDescripcion,
				intValor: Datos_TarifaImpuesto_intValor
			});

			SrvTarifasImpto1.Guardar(ObjTarifasImpto1).then(function (data) {
				data = data.Datos;
				var NuevaTarifaImpto1 = [{
					IntIdCodigo: data.IntIdCodigo,
					StrDescripcion: data.StrDescripcion,
					intValor: data.intValor,
				}];
				CodigoTarifaImpto1Global = data.IntIdCodigo;
				$rootScope.cargarTarifasImpto1(NuevaTarifaImpto1);
				FocoRegistro(data.IntIdCodigo);

				$("#gridTarifasImpto1").dxDataGrid("instance").refresh();
				$("#gridTarifasImpto1").dxDataGrid("instance").focus();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');

				//Cierro la vista modal
				cerrarModal('modal_TarifasImpto1');
			}, function (response) {
				$('#txtIntIdCodigo').focus();
			});
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjTarifasImpto1 = ({
				IntIdCodigo: Datos_TarifaImpuesto_IntIdCodigo,
				StrDescripcion: Datos_TarifaImpuesto_StrDescripcion,
				intValor: Datos_TarifaImpuesto_intValor
			});

			SrvTarifasImpto1.Editar(ObjTarifasImpto1, CodigoTarifaImpto1Global).then(function (data) {
				data = data.Datos;
				var TarifaImpto1Actualizada = {
					IntIdCodigo: data.IntIdCodigo,
					StrDescripcion: data.StrDescripcion,
					intValor: data.intValor,
				};

				//Validamos si cambio la clave primaria del Maestro
				if (data.IntIdCodigo != CodigoTarifaImpto1Global) {

					//Eliminamos la TarifaImpto1
					AlmacenTarifasImpto1.push([{
						type: "remove",
						key: CodigoTarifaImpto1Global
					}]);
					//Se carga nuevamente la TarifaImpto1					
					$rootScope.cargarTarifasImpto1([TarifaImpto1Actualizada]);
				} else {
					//Si solo cambio datos del maestro, entonces solo hacemos update
					AlmacenTarifasImpto1.push([{
						type: "update",
						key: CodigoTarifaImpto1Global,
						data: TarifaImpto1Actualizada
					}]);
				}
				CodigoTarifaImpto1Global = data.IntIdCodigo;
				limpiarTarifaImpto1();
				FocoRegistro(data.IntIdCodigo);

				$("#gridTarifasImpto1").dxDataGrid("instance").refresh();
				$("#gridTarifasImpto1").dxDataGrid("instance").focus();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');

				//Cierro la vista modal				
				cerrarModal('modal_TarifasImpto1');
			}, function (response) {
				$('#txtIntIdCodigo').focus();
			});
		}

	}

	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridTarifasImpto1").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}



	//Nuevo
	$rootScope.nuevaTarifaImpto1 = function () {
		$("#txtTarifaImpto1_Id").dxTextBox({ value: "" });
		$("#txtTarifaImpto1_Descripcion").dxTextBox({ value: "" });
		$("#txtTarifaImpto1_Porcentaje").dxNumberBox({ value: "0" });
		$("#txtTarifaImpto1_Porcentaje2").dxNumberBox({ value: "0" });
		Proceso = "Nuevo";
		$('input[accesskey="IntIdCodigo"]').attr('id', 'txtIntIdCodigo');
		setTimeout(function () {
			$('#txtIntIdCodigo').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarTarifaImpto1 = function (codigo, descripcion, porcentaje, porcentaje2) {
		CodigoTarifaImpto1Global = codigo;
		$("#txtTarifaImpto1_Id").dxTextBox({ value: codigo });
		$("#txtTarifaImpto1_Descripcion").dxTextBox({ value: descripcion });
		$("#txtTarifaImpto1_Porcentaje").dxNumberBox({ value: porcentaje });
		$("#txtTarifaImpto1_Porcentaje2").dxNumberBox({ value: porcentaje2 });
		Proceso = "Editar";
		$('input[accesskey="IntIdCodigo"]').attr('id', 'txtIntIdCodigo');
		setTimeout(function () {
			$('#txtIntIdCodigo').focus();
		}, 100);
	}

	limpiarTarifaImpto1 = function () {
		$("#txtTarifaImpto1_Id").dxTextBox({ value: "" });
		$("#txtTarifaImpto1_Descripcion").dxTextBox({ value: "" });
		$("#txtTarifaImpto1_Porcentaje").dxNumberBox({ value: "0" });
		$("#txtTarifaImpto1_Porcentaje2").dxNumberBox({ value: "0" });
		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
	}

	$("#BtnCancelarTarifaImpto1").dxButton({
		tabIndex: 4,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
		}
	});

	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoTarifaImpto1Global != undefined && CodigoTarifaImpto1Global != "") {
				AlmacenTarifasImpto1.byKey(CodigoTarifaImpto1Global)
					.done(function (data) {
						abrirModal('modal_TarifasImpto1');
						$rootScope.editarTarifaImpto1(CodigoTarifaImpto1Global, data.StrDescripcion, data.intValor);
					})
					.fail(function (error) {
						console.log(error);
					});
			}
		}

		////Validamos tecla Delete para eliminar
		//if (evt.key == 'Delete' && Eliminar == "visibility") {
		//	if (CodigoTarifaImpto1Global != undefined && CodigoTarifaImpto1Global != "") {
		//		var r = confirm("Desea eliminar la unidad '" + CodigoTarifaImpto1Global + "' ?");
		//		if (r == true) {
		//			$rootScope.EliminarTarifaImpto1(CodigoTarifaImpto1Global);
		//		}
		//	}
		//}
	});



});