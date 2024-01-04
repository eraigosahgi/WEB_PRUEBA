
//DevExpress.localization.locale(navigator.language);

var ActividadesEconomicas = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoActividadEconomicaGlobal;

ActividadesEconomicas_Storage = [];
AlmacenActividadesEconomicas = new DevExpress.data.ArrayStore({
	key: "StrIdActividadEco",
	data: ActividadesEconomicas_Storage
});

app.controller('ConsultaActividadesEconomicasController', function ConsultaActividadesEconomicasController($scope, $rootScope, $location, SrvActividadesEconomicas) {

	Maestro_ActividadesEconomicas_Obtener();

	function Maestro_ActividadesEconomicas_Obtener() {

		$("#gridActividadesEconomicas").dxDataGrid({});
		ActividadesEconomicas_Storage = [];
		AlmacenActividadesEconomicas = new DevExpress.data.ArrayStore({
			key: "StrIdActividadEco",
			data: ActividadesEconomicas_Storage,
			onPush: function (changes) {
				$("#gridActividadesEconomicas").dxDataGrid("instance").refresh();
			},
		});
		SrvActividadesEconomicas.Obtener().then(function (response) {
			$rootScope.consultarActividadesEconomicas(response);
		});
	}

	$scope.CodigoActividadEconomica;
	//Consultar ActividadesEconomicas
	$rootScope.consultarActividadesEconomicas = function (data) {

		Agregar = data.Ingresar;
		Editar = data.Editar;
		Eliminar = data.Eliminar;

		data = data.Datos;
		ActividadesEconomicas = data;
		$rootScope.cargarActividadesEconomicas(ActividadesEconomicas);
		$("#gridActividadesEconomicas").dxDataGrid({
			dataSource: {
				store: AlmacenActividadesEconomicas,
				reshapeOnPush: true,
				pushAggregationTimeout: 100,
			},
			"export": {
				enabled: true,
				fileName: "ActividadesEconomicas",
				id: "BtnExportar",
				allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			key: ["StrIdActividadEco"],
			filterRow: {
				visible: true,
				applyFilter: "auto"
			},
			headerFilter: {
				visible: true
			},
			paging: {
				pageSize: 20
			},
			pager: {
				showPageSizeSelector: true,
				allowedPageSizes: [15, 20, 25],
				showInfo: true
			},
			columnChooser: {
				enabled: true,
				mode: "select",
				title: "Selector de columnas"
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
							Maestro_ActividadesEconomicas_Obtener();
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
							ActividadEcoIrAGestion();
							$rootScope.nuevaActividadEconomica();
						}
					}
				})
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoActividadEconomicaGlobal = e.row.key;
				} catch (e) {
					$("#gridActividadesEconomicas").dxDataGrid("instance").refresh();
				}
			},
			columns: [
			{
				caption: "Gestión",
				width: "auto",
				showInColumnChooser: false,
				cellTemplate: function (container, options) {

					Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
					Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

					$("<div>")
						.append(
							$("<a style='display: inline-block; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								elementAttr: { title: "Editar" },
								onClick: function () {
									ActividadEcoIrAGestion();
									$rootScope.editarActividadEconomica(options.data);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								elementAttr: { title: "Eliminar" },
								elementAttr: { title: "Eliminar" },
								onClick: function () {
									//Eliminar
									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdActividadEco + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarActividadEconomica, options.data.StrIdActividadEco);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
				}
			},
			{
				caption: "Actividad Económica",
				dataField: "StrIdActividadEco",
				dataType: "string"
			}, {
				caption: "Descripción",
				dataField: "StrDescripcion",
				dataType: "string"
			}, {
                caption: "Tarifa Cree",
                dataField: "IntTarifaCree",
                dataType: "int",
                lookup: {
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IntIdTarifaCree',
                        loadUrl: sessionStorage.getItem("RutaServicios") + '/api/TarifasCree/ConsultarNew?valida_permiso=false',
                        loadParams: { select: "['IntIdTarifaCree','StrDescripcion']" },
                        onBeforeSend: function (method, ajaxOptions) {
                            ajaxOptions.headers = {
                                'Authorization': 'Bearer ' + sessionStorage.getItem("Token")
                            };
                        }
                    }),
                    valueExpr: 'IntIdTarifaCree',
                    displayExpr: 'StrDescripcion'
                }
            }]
		});
	}

	//Eliminar ActividadEconomica
	$rootScope.EliminarActividadEconomica = function (ActividadEconomica) {
		SrvActividadesEconomicas.Eliminar(ActividadEconomica).then(function (data) {
			AlmacenActividadesEconomicas.push([{
				type: "remove",
				key: ActividadEconomica
			}]);
		});
	}
	//Boton actualizar
	$("#BtnActualizarActividadEconomica").dxButton({
		icon: "refresh", elementAttr: { title: "Actualizar" },
		onClick: function (e) {
			Maestro_ActividadesEconomicas_Obtener();
		}
	});
	//Carga los Datos al array
	$rootScope.cargarActividadesEconomicas = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				ActividadesEconomicas_Storage = d;
				AlmacenActividadesEconomicas.push([{ type: "insert", data: ActividadesEconomicas_Storage }]);
			});
		}
		//$("#gridActividadesEconomicas").dxDataGrid("instance").refresh();
	}

});

//Controlador de gestión de la ActividadEconomica
app.controller('GestionActividadesEconomicasController', function GestionActividadesEconomicasController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvActividadesEconomicas) {

	var Datos_ActividadEconomica_IntTarifaCree,
		Datos_ActividadEconomica_StrIdActividadEco,
		Datos_ActividadEconomica_StrDescripcion,
		Proceso = "Nuevo";

	var ValidarGestionActividadesEconomicas = "ValidarGestionActividadesEconomicas";
	$("#summary_ActividadesEconomicas").dxValidationSummary(
	{
		validationGroup: ValidarGestionActividadesEconomicas
	});

	$("#txtActividadEconomica_Id").dxTextBox({
		tabIndex: 23101270,
		accessKey: "StrIdActividadEco",
		onValueChanged: function (data) {
			Datos_ActividadEconomica_StrIdActividadEco = data.value;
		}, onFocusOut: function (data) {

			if (Proceso == "Nuevo") {
				MaestroExiste(AlmacenActividadesEconomicas, "StrIdActividadEco", "StrDescripcion", data.component._changedValue);
			}
		}
	}).dxValidator({
		validationGroup: ValidarGestionActividadesEconomicas,
		validationRules: [{
			type: "required",
			message: "Debe indicar el código."
		}, {
			type: "stringLength",
			max: 50,
			min: 1,
			message: "El código no puede ser mayor a 50 caracteres."
		}]
	});

	$("#txtActividadEconomica_Descripcion").dxTextBox({
		tabIndex: 23101271,
		name: "controltxtActividadEconomica_Descripcion",
		onValueChanged: function (data) {
			Datos_ActividadEconomica_StrDescripcion = data.value;
		}
	});

    // Tarifa Cree
    SrvListaGenerica.ObtenerFiltro({
		Nombre: 'ActividadEcoTarifaCree',
		Titulo: 'Tarifa Cree',
		urlapi: '/api/TarifasCree/ConsultarNew?valida_permiso=false',
		ValidarVacio: true,
		index: 23101272,
		LargoCodigo: 3,
		LargoTexto: 9,
		Campo_Codigo: "IntIdTarifaCree",
		Campo_Descripcion: "StrDescripcion",
	}).then(function (Datos) {
		$scope.txtActividadEconomica_TarifaCree = Datos;
	});

	//Botón guardar
	$("#BtnGuardarActividadEconomica").dxButton({
		tabIndex: 23101273,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionActividadesEconomicas,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarActividadEconomica();
			}
		}

	});

	//Guardar ActividadEconomica
	function GuardarActividadEconomica() {
		//Nuevo
		if (Proceso == "Nuevo") {

			var ObjActividadesEconomicas = ({
				IntTarifaCree: txt_hgi_ActividadEcoTarifaCree,
				StrIdActividadEco: Datos_ActividadEconomica_StrIdActividadEco,
				StrDescripcion: Datos_ActividadEconomica_StrDescripcion,
			});

			SrvActividadesEconomicas.Guardar(ObjActividadesEconomicas).then(function (data) {
				data = data.Datos;
				var NuevaActividadEconomica = [{
					IntTarifaCree: data.IntTarifaCree,
					StrIdActividadEco: data.StrIdActividadEco,
					StrDescripcion: data.StrDescripcion,
				}];
				CodigoActividadEconomicaGlobal = data.StrIdActividadEco;
				$rootScope.cargarActividadesEconomicas(NuevaActividadEconomica);
				FocoRegistro(data.StrIdActividadEco);
				//$("#gridActividadesEconomicas").dxDataGrid("instance").refresh();
				//$("#gridActividadesEconomicas").dxDataGrid("instance").focus();

				ActividadEcoIrAConsulta();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');			
			}, function (response) {
				$('#txtStrIdActividadEco').focus();
			});
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjActividadesEconomicas = ({
				IntTarifaCree: txt_hgi_ActividadEcoTarifaCree,
				StrIdActividadEco: Datos_ActividadEconomica_StrIdActividadEco,
				StrDescripcion: Datos_ActividadEconomica_StrDescripcion,
			});

			SrvActividadesEconomicas.Editar(ObjActividadesEconomicas, CodigoActividadEconomicaGlobal).then(function (data) {
				data = data.Datos;
				var ActividadEconomicaActualizada = {
					IntTarifaCree: data.IntTarifaCree,
					StrIdActividadEco: data.StrIdActividadEco,
					StrDescripcion: data.StrDescripcion,
				};

				//Si solo cambio datos de la ActividadEconomica, entonces solo hacemos update
				AlmacenActividadesEconomicas.push([{
					type: "update",
					key: CodigoActividadEconomicaGlobal,
					data: ActividadEconomicaActualizada
				}]);

				CodigoActividadEconomicaGlobal = data.StrIdActividadEco;
				limpiarActividadEconomica();
				FocoRegistro(data.StrIdActividadEco);
				//$("#gridActividadesEconomicas").dxDataGrid("instance").refresh();
				//$("#gridActividadesEconomicas").dxDataGrid("instance").focus();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');

				ActividadEcoIrAConsulta();
			}, function (response) {
				$('#txtStrIdActividadEco').focus();
			});
		}

	}

	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridActividadesEconomicas").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	//Nuevo
	$rootScope.nuevaActividadEconomica = function () {

		limpiarActividadEconomica();

		Proceso = "Nuevo";
		$('input[accesskey="StrIdActividadEco"]').attr('id', 'txtStrIdActividadEco');
		setTimeout(function () {
			$('#txtStrIdActividadEco').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarActividadEconomica = function (data) {
		CodigoActividadEconomicaGlobal = data.StrIdActividadEco;

		$("#txtActividadEconomica_Id").dxTextBox({ value: data.StrIdActividadEco, disabled: true });
		$("#txtActividadEconomica_Descripcion").dxTextBox({ value: data.StrDescripcion });
		Set_ActividadEcoTarifaCree(data.IntTarifaCree);

		Proceso = "Editar";
		//$('input[accesskey="controltxtActividadEconomica_Descripcion"]').attr('id', 'txtStrIdActividadEco');

		setTimeout(function () {
			$('input[name="controltxtActividadEconomica_Descripcion"]').focus();
		}, 1000);
	}

	limpiarActividadEconomica = function () {

		$("#txtActividadEconomica_Id").dxTextBox({ value: "", disabled: false });
		$("#txtActividadEconomica_Descripcion").dxTextBox({ value: "" });
		Set_ActividadEcoTarifaCree(null);

		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
	}

	$("#BtnCancelarActividadEconomica").dxButton({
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
			if (CodigoActividadEconomicaGlobal != undefined && CodigoActividadEconomicaGlobal != "") {
				AlmacenActividadesEconomicas.byKey(CodigoActividadEconomicaGlobal).done(function (data) {
					ActividadEcoIrAGestion();
					$rootScope.editarActividadEconomica(data);
				}).fail(function (error) {
					console.log(error);
				});
			}
		}
	});


});

//Gestionar consulta y edición
function ActividadEcoIrAConsulta() {
	$("#PnlGridActividadesEconomicas").show();
	$("#PnlGestionActividadesEconomicas").hide();
}

function ActividadEcoIrAGestion() {
	$("#PnlGridActividadesEconomicas").hide();
	$("#PnlGestionActividadesEconomicas").show();
}