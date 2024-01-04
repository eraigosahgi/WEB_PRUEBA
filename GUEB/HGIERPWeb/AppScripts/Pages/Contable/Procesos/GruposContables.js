var GruposContables = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoGrupoContableGlobal;

GruposContables_Storage = [];
AlmacenGruposContables = new DevExpress.data.ArrayStore({
	key: "IntIdConGrupo",
	data: GruposContables_Storage
});

// Controlador para listar los grupos contables
app.controller('ConsultaGrupoContableController', function ConsultaGrupoContableController($scope, $rootScope, $location, SrvGruposContables) {

	Maestro_GruposContables_Obtener();

	function Maestro_GruposContables_Obtener() {
	    GruposContables_Storage = [];

        SrvGruposContables.Obtener().then(function (response) {

            Agregar = response.Ingresar;
		    Editar = response.Editar;
		    Eliminar = response.Eliminar;
		    AlmacenGruposContables = new DevExpress.data.ArrayStore({
			    key: "IntIdConGrupo",
			    data: response.Datos,
			    onPush: function (changes) {
			        $("#gridGruposContables").dxDataGrid("instance").refresh();
			    },
		    });
		
            // Cargar grid Lista de grupos contables
			$("#gridGruposContables").dxDataGrid({
			    dataSource: {
				    store: AlmacenGruposContables,
				    reshapeOnPush: true,
				    pushAggregationTimeout: 100,
			    },
			    "export": {
				    enabled: true,
				    fileName: "Grupos contables",
				    id: "BtnExportar",
				    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel"}
			    },
			    rowAlternationEnabled: true,
			    showRowLines: true,
			    showColumnLines: true,
			    showBorders: true,
			    focusedRowEnabled: true,
			    keyExpr: "IntIdConGrupo",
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
							    Maestro_GruposContables_Obtener();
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
						        GruposContablesIrAGestion();
							    $rootScope.nuevaGrupoContable();
						    }
					    }
				    })
			    },
			    onFocusedRowChanged: function (e) {
				    try {
					    CodigoGrupoContableGlobal = e.row.key;
				    } catch (e) {
					    $("#gridGruposContables").dxDataGrid("instance").refresh();
				    }
			    },
			    columns: [
			        {
				        caption: "Gestión",
				        width: "auto",
                        showInColumnChooser: false,
				        cellTemplate: function (container, options) {

					        //Agregar = options.data.Permiso.Ingresar;

					        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
					        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

					        $("<div>").append(
						        $("<a style='display: inline-block; text-decoration: none;  text-decoration: none; margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({ elementAttr: { title: "Editar" },
						            onClick: function () {
						                GruposContablesIrAGestion();
						                $rootScope.editarGrupoContable(options.data);
						            }
						        }).removeClass("dx-button dx-button-normal dx-widget")
					        ).append(
						        $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({ elementAttr: { title: "Eliminar" },
							        onClick: function () {
								        //Eliminar
								        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdConGrupo + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarGrupoContable, options.data.IdSeguridad);
							        }
						        }).removeClass("dx-button dx-button-normal dx-widget")
					        ).append($("")).appendTo(container);
				        }
			        },
			        {
				        caption: "Código",
				        dataField: "IntIdConGrupo",
				        dataType: "number",
				        sortOrder: 'asc',
                        width: 'auto',
			        },
                    {
				        caption: "Descripción",
				        dataField: "StrDescripcion",
				        dataType: "string"
                    },
			    ]
		    });
		});
	}

	//Eliminar GrupoContable
	$rootScope.EliminarGrupoContable = function (GrupoContable) {
		SrvGruposContables.Eliminar(GrupoContable).then(function (data) {
			AlmacenGruposContables.push([{
				type: "remove",
				key: data.Datos.IntIdConGrupo
			}]);
		});
	}

	//Boton actualizar
	$("#BtnActualizarGrupoContable").dxButton({
		icon: "refresh", elementAttr: { title: "Actualizar" },
		onClick: function (e) {
			Maestro_GruposContables_Obtener();
		}
	});

	//Carga los Datos al array
	$rootScope.cargarGruposContables = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				GruposContables_Storage = d;
				AlmacenGruposContables.push([{ type: "insert", data: GruposContables_Storage }]);
			});
		}
	}

});

// Controlador para gestionar los grupos contables
app.controller('GestionGruposContablesController', function GestionGruposContablesController($scope, $rootScope, $location, SrvGruposContables) {

	var Datos_IntIdConGrupo = 0,
		Datos_StrDescripcion = "",
		Proceso = "Nuevo";

	var ValidarGestionGruposContables = "ValidarGestionGruposContables";
	$("#summary_GruposContables").dxValidationSummary({ validationGroup: ValidarGestionGruposContables });

    // Código
	$("#txtGrupoContable_Id").dxTextBox({
		tabIndex: 101431000,
		name: 'txtGrupoContable_Id',
		accessKey: "IntIdConGrupo",
		onValueChanged: function (data) {
			Datos_IntIdConGrupo = parseInt(data.value);
		}
		, onFocusOut: function (data) {

			if (Proceso == "Nuevo") {
				MaestroExiste(AlmacenGruposContables, "IntIdConGrupo", "StrDescripcion", data.component._changedValue);
			}
		}
	}).dxValidator({
		validationGroup: ValidarGestionGruposContables,
		validationRules: [{
			type: "required",
			message: "Ingrese el campo código"
		}, {
			type: "pattern",
			pattern: "^[0-9]+$",
			message: "El código no debe contener letras ni caracteres especiales."
		}]
	});

    // Descripción
	$("#txtGrupoContable_Descripcion").dxTextBox({
		tabIndex: 101431001,
		name: "txtGrupoContable_Descripcion",
		onValueChanged: function (data) {
			Datos_StrDescripcion = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionGruposContables,
		validationRules: [{
			type: "required",
			message: "Ingrese el campo descripción"
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "El campo descripción no permite más 50 caracteres"
		}]
	});

	//Botoón guardar
	$("#BtnGuardarGrupoContable").dxButton({
	    tabIndex: 101431002,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionGruposContables,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarGrupoContable();
			}
		}

	});

	//Guardar GrupoContable
	function GuardarGrupoContable() {
		//Nuevo
		if (Proceso == "Nuevo") {

			var ObjGruposContables = ({
				IntIdConGrupo: Datos_IntIdConGrupo,
				StrDescripcion: Datos_StrDescripcion,
			});

			SrvGruposContables.Guardar(ObjGruposContables).then(function (data) {
				data = data.Datos;
				var NuevoGrupoContable = [{
					IntIdConGrupo: data.IntIdConGrupo,
					StrDescripcion: data.StrDescripcion,
					IdSeguridad: data.IdSeguridad,
				}];

				CodigoGrupoContableGlobal = data.IntIdConGrupo;
				$rootScope.cargarGruposContables(NuevoGrupoContable);
				FocoRegistro(data.IntIdConGrupo);

				$("#gridGruposContables").dxDataGrid("instance").refresh();
				$("#gridGruposContables").dxDataGrid("instance").focus();
				LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');

				// Cerrar formulario de gestión y abrir grid lista grupos contables
				GruposContablesIrAConsulta();
			}, function (response) {
				$('#txtStrIdGrupoContable').focus();
			});
		}

		//Editar
		if (Proceso == "Editar") {

			var ObjGruposContables = ({
				IntIdConGrupo: Datos_IntIdConGrupo,
				StrDescripcion: Datos_StrDescripcion,
				StrIdSeguridad: CodigoGrupoContableGlobal,
			});
			
			SrvGruposContables.Editar(ObjGruposContables).then(function (data) {
				data = data.Datos;
				var GrupoContableActualizada = {
					IntIdConGrupo: data.IntIdConGrupo,
					StrDescripcion: data.StrDescripcion,
					IdSeguridad: data.IdSeguridad,
				};

				AlmacenGruposContables.push([{
					type: "update",
					key: data.IntIdConGrupo,
					data: GrupoContableActualizada
				}]);

				CodigoGrupoContableGlobal = data.IntIdConGrupo;
				limpiarGrupoContable();
				FocoRegistro(data.IntIdConGrupo);

				$("#gridGruposContables").dxDataGrid("instance").refresh();
				$("#gridGruposContables").dxDataGrid("instance").focus();
				LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

			    // Cerrar formulario de gestión y abrir grid lista grupos contables
				GruposContablesIrAConsulta();
			}, function (response) {
				$('#txtStrIdGrupoContable').focus();
			});
		}
	}

	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridGruposContables").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	//Nuevo
	$rootScope.nuevaGrupoContable = function () {
		limpiarGrupoContable();
		Proceso = "Nuevo";

		$('input[accesskey="IntIdConGrupo"]').attr('id', 'txtIntIdConGrupo');

		setTimeout(function () {
			$('input[name="txtGrupoContable_Id"]').focus();
		}, 100);
	}

	//Editar
	$rootScope.editarGrupoContable = function (data) {

		Proceso = "Editar";

		$("#txtGrupoContable_Id").dxTextBox({ value: data.IntIdConGrupo, disabled: true });
		$("#txtGrupoContable_Descripcion").dxTextBox({ value: data.StrDescripcion });

		setTimeout(function () {
			$('input[name="txtGrupoContable_Descripcion"]').focus();
		}, 100);
	}

    // Función para limpiar campos formulario Grupos Contables
	limpiarGrupoContable = function () {

		$("#txtGrupoContable_Id").dxTextBox({ value: "", disabled: false });
		$("#txtGrupoContable_Descripcion").dxTextBox({ value: "" });

		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
	}

    // Botón Cerrar
	$("#BtnCancelarGrupoContable").dxButton({
		tabIndex: 4,
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
		    GruposContablesIrAConsulta();
		}
	});

    // 
	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoGrupoContableGlobal != undefined && CodigoGrupoContableGlobal != "") {
				AlmacenGruposContables.byKey(CodigoGrupoContableGlobal)
					.done(function (data) {
					    GruposContablesIrAGestion();
						$rootScope.editarGrupoContable(data);
					})
					.fail(function (error) {
						console.log(error);
					});
			}
		}
	});

});

// Mostrar/ocultar grid de lista de grupos contables/formulario de gestión.
function GruposContablesIrAConsulta() {
    $("#PnlGridGruposContables").show();
    $("#PnlGestionGrupoContable").hide();
}

function GruposContablesIrAGestion() {
    $("#PnlGridGruposContables").hide();
    $("#PnlGestionGrupoContable").show();
}