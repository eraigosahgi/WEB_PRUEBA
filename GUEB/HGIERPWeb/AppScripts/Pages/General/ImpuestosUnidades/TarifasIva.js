
//DevExpress.localization.locale(navigator.language);

var TarifasIva = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoTarifaIvaGlobal;

TarifasIva_Storage = [];
AlmacenTarifasIva = new DevExpress.data.ArrayStore({
	key: "IntIdIva",
	data: TarifasIva_Storage
});

app.controller('ConsultaTarifasIvaController', function ConsultaTarifasIvaController($scope, $rootScope, $location, SrvTarifasIva) {

	//Se definen titulos para la pagina y su ubicación
	$('#lbltituloPagina').text("Maestro de Tarifas de IVA");
	$('#lblRutaPagina').text("Tarifas de IVA");

	Maestro_TarifasIva_Obtener();

	function Maestro_TarifasIva_Obtener() {
		TarifasIva_Storage = [];
		AlmacenTarifasIva = new DevExpress.data.ArrayStore({
			key: "IntIdIva",
			data: TarifasIva_Storage
		});
		SrvTarifasIva.Obtener().then(function (response) {
			$rootScope.consultarTarifasIva(response);
		});
	}
	$scope.CodigoTarifaIva;
	//Consultar Tarifas de Iva
	$rootScope.consultarTarifasIva = function (data) {

		Agregar = data.Ingresar;
		Editar = data.Editar;
		Eliminar = data.Eliminar;

		data = data.Datos;
		TarifasIva = data;
		$rootScope.cargarTarifasIva(TarifasIva);
		$("#gridTarifasIva").dxDataGrid({
			dataSource: {
				store: AlmacenTarifasIva,
				reshapeOnPush: true
			},
			"export": {
				enabled: true,
				fileName: "TarifasIva",
				id: "BtnExportar",
				allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel"}
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			keyExpr: "IntIdIva",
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
							Maestro_TarifasIva_Obtener();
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
							abrirModal('modal_TarifasIva');
							$rootScope.nuevaTarifaIva();
						}
					}
				})
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoTarifaIvaGlobal = e.row.key;
				} catch (e) {
					$("#gridTarifasIva").dxDataGrid("instance").refresh();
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
									abrirModal('modal_TarifasIva');
									$rootScope.editarTarifaIva(options.data.IntIdIva, options.data.StrDescripcion, options.data.intValor, options.data.intValor2);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({ elementAttr: { title: "Eliminar" },
								onClick: function () {
									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdIva + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTarifaIva, options.data.IntIdIva);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
				}
			},

			{
				dataField: "IntIdIva",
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
			}, {
				caption: "Porcentaje 2",
				dataField: "intValor2",
				format: {
					type: "percent",
					precision: ptro_gen_porcentaje_decimales,
				},
			}]
		});
		$("#gridTarifasIva").dxDataGrid("instance").refresh();

	}

	//Eliminar Tarifa de Iva
	$rootScope.EliminarTarifaIva = function (tarifaIva) {
		SrvTarifasIva.Eliminar(tarifaIva).then(function (data) {
			AlmacenTarifasIva.push([{
				type: "remove",
				key: tarifaIva
			}]);

			$("#gridTarifasIva").dxDataGrid("instance").refresh();
		});
	}

	//Carga los Datos al array
	$rootScope.cargarTarifasIva = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				TarifasIva_Storage = d;
				AlmacenTarifasIva.push([{ type: "insert", data: TarifasIva_Storage }]);
			});
		}
	}

});


//Controlador de gestión
app.controller('GestionTarifasIvaController', function GestionTarifasIvaController($scope, $rootScope, $location, SrvTarifasIva) {


	var Datos_TarifaIva_IntIdIva,
		Datos_TarifaIva_StrDescripcion,
		Datos_TarifaIva_intValor = 0,
		Datos_TarifaIva_intValor2 = 0,
		Proceso = "Nuevo";

	var ValidarGestionTarifasIva = "ValidarGestionTarifasIva";
	$("#summary_TarifasIva").dxValidationSummary(
	{
		validationGroup: ValidarGestionTarifasIva
	});

    $("#txtTarifaIva_Id").dxTextBox({
        name: "controlId",
	    tabIndex: 23101410,
		accessKey: "IntIdIva",
		onValueChanged: function (data) {
			Datos_TarifaIva_IntIdIva = data.value;
		}
			, onFocusOut: function (data) {
				if (Proceso == "Nuevo") {
					MaestroExiste(AlmacenTarifasIva, "IntIdIva", "StrDescripcion", data.component._changedValue);
				}
			}
	}).dxValidator({
		validationGroup: ValidarGestionTarifasIva,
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

    $("#txtTarifaIva_Descripcion").dxTextBox({
        name: "controlDescripcion",
	    tabIndex: 23101411,
		onValueChanged: function (data) {
			Datos_TarifaIva_StrDescripcion = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionTarifasIva,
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

	$("#txtTarifaIva_Porcentaje").dxNumberBox({
	    tabIndex: 23101412,
		value: 0,
		max: 100,
		min: 0,
		format: {
			type: "percent",
			precision: ptro_gen_porcentaje_decimales,
		},
		onValueChanged: function (data) {
			Datos_TarifaIva_intValor = data.value;
		}
	});

	$("#txtTarifaIva_Porcentaje2").dxNumberBox({
	    tabIndex: 23101413,
		value: 0,
		max: 100,
		min: 0,
		format: {
			type: "percent",
			precision: ptro_gen_porcentaje_decimales,
		},
		onValueChanged: function (data) {
			Datos_TarifaIva_intValor2 = data.value;
		}
	});

	//Botoón guardar
	$("#BtnGuardarTarifaIva").dxButton({
	    tabIndex: 23101414,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionTarifasIva,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarTarifaIva();
			}
		}

	});

	//Guardar TarifaIva
	function GuardarTarifaIva() {
		//Nuevo
		if (Proceso == "Nuevo") {

			var ObjTarifasIva = ({
				IntIdIva: Datos_TarifaIva_IntIdIva,
				StrDescripcion: Datos_TarifaIva_StrDescripcion,
				intValor: Datos_TarifaIva_intValor,
				intValor2: Datos_TarifaIva_intValor2
			});

			SrvTarifasIva.Guardar(ObjTarifasIva).then(function (data) {
				data = data.Datos;
				var NuevaTarifaIva = [{
					IntIdIva: data.IntIdIva,
					StrDescripcion: data.StrDescripcion,
					intValor: data.intValor,
					intValor2: data.intValor2,
				}];
				CodigoTarifaIvaGlobal = data.IntIdIva;
				$rootScope.cargarTarifasIva(NuevaTarifaIva);
				FocoRegistro(data.IntIdIva);

				$("#gridTarifasIva").dxDataGrid("instance").refresh();
				$("#gridTarifasIva").dxDataGrid("instance").focus();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');

				//Cierro la vista modal
				cerrarModal('modal_TarifasIva');
			}, function (response) {
				$('#txtIntIdIva').focus();
			});
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjTarifasIva = ({
				IntIdIva: Datos_TarifaIva_IntIdIva,
				StrDescripcion: Datos_TarifaIva_StrDescripcion,
				intValor: Datos_TarifaIva_intValor,
				intValor2: Datos_TarifaIva_intValor2,
			});

			SrvTarifasIva.Editar(ObjTarifasIva, CodigoTarifaIvaGlobal).then(function (data) {
				data = data.Datos;
				var TarifaIvaActualizada = {
					IntIdIva: data.IntIdIva,
					StrDescripcion: data.StrDescripcion,
					intValor: data.intValor,
					intValor2: data.intValor2,
				};

				//Validamos si cambio la clave primaria del Maestro
				if (data.IntIdIva != CodigoTarifaIvaGlobal) {

					//Eliminamos la TarifaIva
					AlmacenTarifasIva.push([{
						type: "remove",
						key: CodigoTarifaIvaGlobal
					}]);
					//Se carga nuevamente la TarifaIva					
					$rootScope.cargarTarifasIva([TarifaIvaActualizada]);
				} else {
					//Si solo cambio datos del maestro, entonces solo hacemos update
					AlmacenTarifasIva.push([{
						type: "update",
						key: CodigoTarifaIvaGlobal,
						data: TarifaIvaActualizada
					}]);
				}
				CodigoTarifaIvaGlobal = data.IntIdIva;
				limpiarTarifaIva();
				FocoRegistro(data.IntIdIva);

				$("#gridTarifasIva").dxDataGrid("instance").refresh();
				$("#gridTarifasIva").dxDataGrid("instance").focus();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');

				//Cierro la vista modal				
				cerrarModal('modal_TarifasIva');
			}, function (response) {
				$('#txtIntIdIva').focus();
			});
		}

	}

	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridTarifasIva").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}



	//Nuevo
	$rootScope.nuevaTarifaIva = function () {
	    $("#txtTarifaIva_Id").dxTextBox({ disabled: false });
		$("#txtTarifaIva_Id").dxTextBox({ value: "" });
		$("#txtTarifaIva_Descripcion").dxTextBox({ value: "" });
		$("#txtTarifaIva_Porcentaje").dxNumberBox({ value: "0" });
		$("#txtTarifaIva_Porcentaje2").dxNumberBox({ value: "0" });
		Proceso = "Nuevo";
		$('input[accesskey="IntIdIva"]').attr('id', 'txtIntIdIva');
		setTimeout(function () {
			$('#txtIntIdIva').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarTarifaIva = function (codigo, descripcion, porcentaje, porcentaje2) {
	    CodigoTarifaIvaGlobal = codigo;
		$("#txtTarifaIva_Id").dxTextBox({ value: codigo });
		$("#txtTarifaIva_Descripcion").dxTextBox({ value: descripcion });
		$("#txtTarifaIva_Porcentaje").dxNumberBox({ value: porcentaje });
		$("#txtTarifaIva_Porcentaje2").dxNumberBox({ value: porcentaje2 });
		Proceso = "Editar";
		$('input[accesskey="IntIdIva"]').attr('id', 'txtIntIdIva');
		//setTimeout(function () {
		//    $('#txtTarifaIva_Descripcion').focus();
		//}, 100);

		setTimeout(function () {
		    //Enviamos el foco a la descripción del registro
		    $('input[name="controlId"]').focus();
		}, 500);

	}

	limpiarTarifaIva = function () {
		$("#txtTarifaIva_Id").dxTextBox({ value: "" });
		$("#txtTarifaIva_Descripcion").dxTextBox({ value: "" });
		$("#txtTarifaIva_Porcentaje").dxNumberBox({ value: "0" });
		$("#txtTarifaIva_Porcentaje2").dxNumberBox({ value: "0" });
		//setTimeout(function () {
		//    $('#txtIntIdIva').focus();
	    //}, 500);


		setTimeout(function () {
		    //Enviamos el foco a la descripción del registro
		    $('input[name="controlId"]').focus();
		}, 500);

		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
	}

	$("#BtnCancelarTarifaIva").dxButton({
	    tabIndex: 23101415,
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
			if (CodigoTarifaIvaGlobal != undefined && CodigoTarifaIvaGlobal != "") {
				AlmacenTarifasIva.byKey(CodigoTarifaIvaGlobal)
					.done(function (data) {
						abrirModal('modal_TarifasIva');
						$rootScope.editarTarifaIva(CodigoTarifaIvaGlobal, data.StrDescripcion, data.intValor, data.intValor2);
					})
					.fail(function (error) {
						console.log(error);
					});
			}
		}

		////Validamos tecla Delete para eliminar
		//if (evt.key == 'Delete' && Eliminar == "visibility") {
		//	if (CodigoTarifaIvaGlobal != undefined && CodigoTarifaIvaGlobal != "") {
		//		var r = confirm("Desea eliminar la unidad '" + CodigoTarifaIvaGlobal + "' ?");
		//		if (r == true) {
		//			$rootScope.EliminarTarifaIva(CodigoTarifaIvaGlobal);
		//		}
		//	}
		//}
	});



});