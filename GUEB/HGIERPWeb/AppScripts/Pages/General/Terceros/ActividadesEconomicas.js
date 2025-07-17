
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
				width: 100,
				showInColumnChooser: false,
				cellTemplate: function (container, options) {

				    Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
				    Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";

			            $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                        .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                        elementAttr: { title: "Ver" },
                                        onClick: function () {
                                            ActividadEcoIrAGestion();
                                            var data = {
                                                IntTarifaCree: options.data.IntTarifaCree,
                                                StrIdActividadEco: options.data.StrIdActividadEco,
                                                StrDescripcion: options.data.StrDescripcion
                                            };
                                            $rootScope.editarActividadEconomica(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
						.append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								elementAttr: { title: "Editar" },
								onClick: function () {
									ActividadEcoIrAGestion();
									$rootScope.editarActividadEconomica(options.data);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
                                $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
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
				caption: "Tarifas Aut. Retención",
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
			DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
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
        label: "Código",
		accessKey: "StrIdActividadEco",
		onValueChanged: function (data) {
		    Datos_ActividadEconomica_StrIdActividadEco = data.value;
		    $('#txtActividadEconomica_Id').dxTextBox({}).dxValidator({
		        validationGroup: ValidarGestionActividadesEconomicas,
		        validationRules: [
                {
                    type: 'required',
                    message: 'Código requerido.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: "Código no puede ser mayor a 50 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "Código no permite caracteres especiales."
                }]
		    });
		},
	}).dxValidator({
		validationGroup: ValidarGestionActividadesEconomicas,
		validationRules: [
        {
            type: "required",
            message: "Código requerido."
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Código no puede ser mayor a 50 caracteres."
        }, {
            type: "pattern",
            pattern: "^[a-zA-Z0-9]+$",
            message: "Código no permite caracteres especiales."
        }]
	});

	$("#txtActividadEconomica_Descripcion").dxTextBox({
	    tabIndex: 23101271,
        label: "Descripción",
		name: "controltxtActividadEconomica_Descripcion",
		onValueChanged: function (data) {
			Datos_ActividadEconomica_StrDescripcion = data.value;

            $("#txtActividadEconomica_Descripcion").dxTextBox({}).dxValidator({
		        validationGroup: ValidarGestionActividadesEconomicas,
		        validationRules: [
                {
                    type: 'required',
                    message: 'Descripción requerida.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: 'Descripción no puede ser mayor a 50 caracteres.'
                }]
	        });
		}
	}).dxValidator({
		validationGroup: ValidarGestionActividadesEconomicas,
		validationRules: [
        {
            type: 'required',
            message: 'Descripción requerida.'
        }, {
            type: 'stringLength',
            max: 50,
            min: 1,
            message: 'Descripción no puede ser mayor a 50 caracteres.'
        }]
	});

    CargarListaLookup("/api/TarifasCree/ConsultarNew?valida_permiso=false", "txtActividadEconomica_TarifaCree", "", "IntIdTarifaCree", "StrDescripcion", 23101272);
    $("#txtActividadEconomica_TarifaCree").dxLookup({
		label: "Tarifas Aut. Retención",
        displayExpr: "StrDescripcion",
        accessKey: "txtActividadEconomica_TarifaCree",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_ActividadEconomica_IntTarifaCree = data.value;

            if (Datos_ActividadEconomica_IntTarifaCree == '' || Datos_ActividadEconomica_IntTarifaCree == null) {
                $('#txtActividadEconomica_TarifaCree').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionActividadesEconomicas
                });
            }
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(23101272);
        },
    });

	//Botón guardar
	$("#BtnGuardarActividadEconomica").dxButton({
		tabIndex: 23101273,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionActividadesEconomicas,
		onClick: function (e) {

		    $('#txtActividadEconomica_Id').dxTextBox({}).dxValidator({
		        validationGroup: ValidarGestionActividadesEconomicas,
		        validationRules: [
                {
                    type: 'required',
                    message: 'Código requerido.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: "Código no puede ser mayor a 50 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "Código no permite caracteres especiales."
                }]
		    });

            $("#txtActividadEconomica_Descripcion").dxTextBox({}).dxValidator({
		        validationGroup: ValidarGestionActividadesEconomicas,
		        validationRules: [
                {
                    type: 'required',
                    message: 'Descripción requerida.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: 'Descripción no puede ser mayor a 50 caracteres.'
                }]
	        });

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
			    IntTarifaCree: Datos_ActividadEconomica_IntTarifaCree,
				StrIdActividadEco: Datos_ActividadEconomica_StrIdActividadEco,
				StrDescripcion: Datos_ActividadEconomica_StrDescripcion,
			});
            
            var existe_acteco = MaestroExiste(AlmacenActividadesEconomicas, "StrIdActividadEco", "StrDescripcion", Datos_ActividadEconomica_StrIdActividadEco);

            if (!existe_acteco) {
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
				    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');	
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);
                    
			    }, function (response) {
				    $('#txtStrIdActividadEco').focus();
			    });
            }
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjActividadesEconomicas = ({
			    IntTarifaCree: Datos_ActividadEconomica_IntTarifaCree,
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
				//LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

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
	$rootScope.editarActividadEconomica = function (data, solo_ver) {

	    //Se agrega este proceso para validar si el usuario le dio ver o editar
	    if (solo_ver == undefined) {
	        solo_ver = false;
	    }

		CodigoActividadEconomicaGlobal = data.StrIdActividadEco;

		Set_ActividadesEco_StrIdActividadEco(data.StrIdActividadEco, solo_ver);
		$("#txtActividadEconomica_Descripcion").dxTextBox({ value: data.StrDescripcion, disabled: solo_ver });
		$("#txtActividadEconomica_TarifaCree").dxLookup({ value: data.IntTarifaCree, disabled: solo_ver });

		Proceso = "Editar";
	    //Deshabilitamos el control de cogido
		$("#txtActividadEconomica_Id").dxTextBox({ disabled: true });
		//$('input[accesskey="controltxtActividadEconomica_Descripcion"]').attr('id', 'txtStrIdActividadEco');
		$("#BtnGuardarActividadEconomica").dxButton({
		    visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
		setTimeout(function () {
			$('input[name="controltxtActividadEconomica_Descripcion"]').focus();
		}, 1000);
	}

	limpiarActividadEconomica = function () {

	    Set_ActividadesEco_StrIdActividadEco('', false);
		$("#txtActividadEconomica_Descripcion").dxTextBox({ value: "", disabled: false });
		$("#txtActividadEconomica_TarifaCree").dxLookup({ value: "", disabled: false });

		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
		$("#BtnGuardarActividadEconomica").dxButton({
		    visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
		});
	}

	$("#BtnCancelarActividadEconomica").dxButton({
	    tabIndex: 23101274,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
		    ActividadEcoIrAConsulta();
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

// Funciones para asignar valores a los campos
function Set_ActividadesEco_StrIdActividadEco(StrIdActividadEco_ActividadesEco, deshabilitado) {
    $('#txtActividadEconomica_Id').dxTextBox({ value: StrIdActividadEco_ActividadesEco, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

//Gestionar consulta y edición
function ActividadEcoIrAConsulta() {
	$("#PnlGridActividadesEconomicas").show();
	$("#PnlGestionActividadesEconomicas").hide();
}

function ActividadEcoIrAGestion() {
	$("#PnlGridActividadesEconomicas").hide();
	$("#PnlGestionActividadesEconomicas").show();
}