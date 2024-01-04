//DevExpress.localization.locale(navigator.language);

var Formato = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoFormatoGlobal;

Formatos_Storage = [];
AlmacenFormato = new DevExpress.data.ArrayStore({
	key: "IdSeguridad",
	data: Formatos_Storage
});

app.controller('ConsultaFormatosController', function ConsultaFormatosController($scope, $rootScope, $location, SrvFormatosNet) {


	//$("#BtnVerFormato").dxButton({
	//	text: "Ver Doc.Contable",
	//	type: "normal",
	//	onClick: function () {
	//		$.ajax({
	//			url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
	//			headers:
	//			{
	//				'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
	//			},
	//			success: function (datos) {
	//				OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportViewer.aspx", {
	//					auth: JSON.stringify(datos),
	//					id_seguridad: '2fef1794-0ef8-40c3-a42d-611887d5ffbe',
	//					tipo_documento: 1,
	//					codigo_transaccion: '03',
	//					numero_documento: 990008274
	//				});
	//			}
	//		});
	//	}
	//});

	Maestro_Formatos_Obtener();

	function Maestro_Formatos_Obtener() {
		Formatos_Storage = [];
		AlmacenFormatos = new DevExpress.data.ArrayStore({
			key: "IdSeguridad",
			data: Formatos_Storage
		});
		SrvFormatosNet.ConsultarTodo().then(function (response) {
			$rootScope.consultarFormatos(response);
		});
	}

	$scope.CodigoFormato;

	//Consultar Formatos
	$rootScope.consultarFormatos = function (data) {

		Agregar = data.Ingresar;
		Editar = data.Editar;
		Eliminar = data.Eliminar;

		data = data.Datos;
		Formatos = data;
		$rootScope.cargarFormatos(Formatos);
		$("#gridFormatos").dxDataGrid({
			dataSource: {
				store: AlmacenFormatos,
				reshapeOnPush: true
			},
			"export": {
				enabled: true,
				fileName: "Formatos",
				id: "BtnExportar",
				allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			keyExpr: "IdSeguridad",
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
							Maestro_Formatos_Obtener();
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
							$("#PnlGridFormatos").hide();
							$("#PnlGestionFormatos").show();
							$rootScope.nuevoFormato();
						}
					}
				})
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoFormatoGlobal = e.row.key;
				} catch (e) {
					$("#gridFormatos").dxDataGrid("instance").refresh();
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

					$("<div>")
					.append(
							$("<a style='display: inline-block; text-decoration: none;  text-decoration: none; margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-file' ></a>&nbsp;&nbsp; ").dxButton({
								elementAttr: { title: "Editar Diseño" },
								onClick: function () {
									$rootScope.OpenReportDesigner(options.data.IdSeguridad);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append(
							$("<a style='display: inline-block; text-decoration: none;  text-decoration: none; margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								elementAttr: { title: "Editar" },
								onClick: function () {
									$("#PnlGridFormatos").hide();
									$("#PnlGestionFormatos").show();
									$rootScope.editarFormato(options.data);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								elementAttr: { title: "Eliminar" },
								onClick: function () {
									//Eliminar
									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdFormato + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarFormato, options.data.IdSeguridad);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
				}
			},
			{
				caption: "Código",
				dataField: "IntIdFormato",
				dataType: "string"
			}, {
				caption: "Descripción",
				dataField: "StrNombre",
				dataType: "string"
			}]
		});
		$("#gridFormatos").dxDataGrid("instance").refresh();

	}

	//Eliminar Formato
	$rootScope.EliminarFormato = function (IdSeguridad) {
		SrvFormatosNet.Eliminar(IdSeguridad).then(function (data) {
			AlmacenFormatos.push([{
				type: "remove",
				key: IdSeguridad
			}]);

			$("#gridFormatos").dxDataGrid("instance").refresh();
		});
	}

	//Boton actualizar
	$("#BtnActualizarFormato").dxButton({
		icon: "refresh", elementAttr: { title: "Actualizar" },
		onClick: function (e) {
			Maestro_Formatos_Obtener();
		}
	});

	//Carga los Datos al array
	$rootScope.cargarFormatos = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				Formatos_Storage = d;
				AlmacenFormatos.push([{ type: "insert", data: Formatos_Storage }]);
			});
		}
	}


});

app.controller('GestionFormatosController', function GestionFormatosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvFormatosNet, SrvTransacciones, SrvComprobantes, SrvEmpleados) {

	var Datos_IntIdFormato,
	Datos_StrNombre,
	Datos_ByteFormatoWeb,
	Datos_DocumentoPrueba,
	Datos_ImprimeAnexo;

	var ValidarGestionFormatos = "ValidarGestionFormatos";
	$("#summary_Formatos").dxValidationSummary({ validationGroup: ValidarGestionFormatos });

    // Código
	$("#txtFormato_Id").dxTextBox({
		tabIndex: 1,
		accessKey: "IntIdFormato",
		onValueChanged: function (data) {
			Datos_IntIdFormato = data.value;
		}
		, onFocusOut: function (data) {

			if (Proceso == "Nuevo") {
				MaestroExiste(AlmacenFormato, "StrIdUnidad", "StrNombre", data.component._changedValue);
			}
		}

	}).dxValidator({
		validationGroup: ValidarGestionFormatos,
		validationRules: [{
			type: "required",
			message: "Ingrese el campo código"
		}, {
			type: "pattern",
			pattern: "^[0-9]+$",
			message: "El código no debe contener letras ni caracteres especiales."
		}]
	});

    // Tipo de formato
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Tipo de formato',
		Nombre: 'TipoFormato',
		urlapi: '/api/DatosFijos/TipoFormatoNew/',
		ValidarVacio: true,
		index: 2,
		LargoCodigo: 3,
		LargoTexto: 9,
		Campo_Codigo: "Codigo",
		Campo_Descripcion: "Descripcion",
		Nombre_Function: "CargarCamposPrueba();",
		Grupo_Validacion: "ValidarGestionFormatos"
	}).then(function (Datos) {
		$scope.TxtFormato_TipoFormato = Datos;
	});

    // Descripción
	$("#txtFormato_Descripcion").dxTextBox({
		tabIndex: 3,
		onValueChanged: function (data) {
			Datos_StrNombre = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionFormatos,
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

    // Imprime anexo
	$("#txtFormatosNet_ImprimeAnexo").dxCheckBox({
		tabIndex: 4,
		text: 'Imprime anexo',
		value: false,
		visible: false,
		onValueChanged: function (data) {
			if (data.value == true) {
				Set_TipoAnexoFormato(2);
				$("#DivTipoAnexoFormato").show();
			}
			else {
				$("#DivTipoAnexoFormato").hide();
			}

			Datos_ImprimeAnexo = data.value;
		}
	});

    // Tipo de anexo
    SrvListaGenerica.ObtenerFiltro({
		Titulo: 'Tipo de anexo',
		Nombre: 'TipoAnexoFormato',
		urlapi: '/api/DatosFijos/TipoAnexoFormatoNew/',
		ValidarVacio: true,
		index: 5,
		LargoCodigo: 3,
		LargoTexto: 9,
		Campo_Codigo: "Codigo",
		Campo_Descripcion: "Descripcion",
	}).then(function (Datos) {
		$scope.txtFormatosNet_TipoAnexo = Datos;
		$("#DivTipoAnexoFormato").hide();
	});

    // 
	SrvComboTabla.ObtenerFiltro({
		index: 6,
		Nombre: 'DatoPrueba',
		ValidarVacio: false,
		LargoCodigo: 3,
		LargoTexto: 9,
	}).then(function (Datos) {
		$scope.TxtFormato_TransaccionPrueba = Datos;
	});

	$("#txtFormato_DocumentoPrueba").dxTextBox({
		onValueChanged: function (data) {
			Datos_DocumentoPrueba = data.value;
		}
	});

	$("#PnlFormato_TransaccionPrueba").hide();
	$("#PnlFormato_DocumentoPrueba").hide();
	$("#BtnEliminarFormatoImportado").hide();

	//Botoón guardar
	$("#BtnGuardarFormato").dxButton({
		tabIndex: 4,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionFormatos,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {

				var input = document.getElementById("InputImportarFormato");
				var fReader = new FileReader();

				if (input.files[0] != undefined) {

					fReader.readAsDataURL(input.files[0]);

					var contenido_archivo;
					fReader.onloadend = function (event) {
						contenido_archivo = event.target.result;
						contenido_archivo = contenido_archivo.replace('data:text/xml;base64,', '')
						Datos_ByteFormatoWeb = contenido_archivo;
						GuardarFormato();
					}
				} else
					GuardarFormato();

			}
		}
	});

	$("#BtnCancelarFormato").dxButton({
		icon: "close",
		text: "Cerrar",
		type: "normal",
		onClick: function (e) {
			$("#PnlGridFormatos").show();
			$("#PnlGestionFormatos").hide();
		}
	});

	$("#BtnImportarFormato").dxButton({
	    icon: "arrowup",
		text: "Importar",
		type: "normal",
		onClick: function (e) {
			$('#InputImportarFormato').trigger('click');
		}
	});

	$("#BtnExportarFormato").dxButton({
	    icon: "arrowdown",
		text: "Exportar",
		type: "normal",
		onClick: function (e) {
			DownloadXmlFormato();
		}
	});

	$("#BtnEditarFormato").dxButton({
		icon: "edit",
		text: "Diseñar",
		type: "normal",
		validationGroup: ValidarGestionFormatos,
		onClick: function (e) {

			swal.fire({
				type: 'info',
				title: 'Notificación',
				text: 'Debe almacenar la información para continuar con el diseño del formato.',
				buttonsStyling: false,
				confirmButtonClass: 'btn btn-info',
				confirmButtonText: 'Guardar',
				cancelButtonClass: 'btn btn-light',
				cancelButtonText: 'Continuar sin Guardar',
				showCancelButton: true,
			}).then(function (result) {
				if (result.value) {
					var result = e.validationGroup.validate();
					if (result.isValid) {
						GuardarFormato(true);
					}
				} else {
					$rootScope.OpenReportDesigner(CodigoFormatoGlobal);
				}
			});


		}
	});

	//Guardar Formato
	function GuardarFormato(cargar_report_designer) {

		//Nuevo
		if (Proceso == "Nuevo") {

			var ObjFormatos = ({
				IntIdFormato: Datos_IntIdFormato,
				StrNombre: Datos_StrNombre,
				IntTipo: txt_hgi_TipoFormato,
				StrMarcaAgua: Datos_ByteFormatoWeb,
				BitImprimeCartera: Datos_ImprimeAnexo,
				IntTipoCartera: txt_hgi_TipoAnexoFormato
			});

			SrvFormatosNet.Guardar(ObjFormatos).then(function (data) {
				data = data.Datos;
				var nuevoFormato = [{
					IntIdFormato: data.IntIdFormato,
					StrNombre: data.StrNombre,
					IntTipo: data.IntTipo,

					IdSeguridad: data.IdSeguridad
				}];

				CodigoFormatoGlobal = data.IdSeguridad;
				$rootScope.cargarFormatos(nuevoFormato);
				FocoRegistro(data.IdSeguridad);

				$("#gridFormatos").dxDataGrid("instance").refresh();
				$("#gridFormatos").dxDataGrid("instance").focus();

				$("#PnlGridFormatos").show();
				$("#PnlGestionFormatos").hide();


				LoadSwalConfirm('success', 'Proceso',
				'Registro almacenado correctamente. ¿Desea editar el diseño del formato?',
				'btn btn-success',
				'Aceptar',
				'btn btn-light',
				'Cancelar',
				$rootScope.OpenReportDesigner, CodigoFormatoGlobal);


			}, function (response) {
				$('#txtStrIdFormato').focus();
			});
		}
		//Editar
		if (Proceso == "Editar") {

			var ObjFormatos = ({
				IntIdFormato: Datos_IntIdFormato,
				StrNombre: Datos_StrNombre,
				IntTipo: txt_hgi_TipoFormato,
				IdSeguridad: CodigoFormatoGlobal,
				StrMarcaAgua: Datos_ByteFormatoWeb,
				BitImprimeCartera: Datos_ImprimeAnexo,
				IntTipoCartera: txt_hgi_TipoAnexoFormato
			});

			SrvFormatosNet.Editar(ObjFormatos).then(function (data) {
				data = data.Datos;
				var FormatoActualizada = {
					IntIdFormato: data.IntIdFormato,
					StrNombre: data.StrNombre,
					IntTipo: data.IntTipo,
					IdSeguridad: data.IdSeguridad,
					BitImprimeCartera: data.BitImprimeCartera,
					IntTipoCartera: data.IntTipoCartera
				};

				AlmacenFormatos.push([{
					type: "update",
					key: CodigoFormatoGlobal,
					data: FormatoActualizada
				}]);

				CodigoFormatoGlobal = data.IdSeguridad;

				if (cargar_report_designer == true) {
					$rootScope.OpenReportDesigner(CodigoFormatoGlobal);
				} else {
					limpiarFormato();
					FocoRegistro(data.IntIdFormato);

					$("#PnlGridFormatos").show();
					$("#PnlGestionFormatos").hide();

					LoadSwalConfirm('success', 'Proceso',
					'Registro almacenado correctamente. ¿Desea editar el diseño del formato?',
					'btn btn-success',
					'Aceptar',
					'btn btn-light',
					'Cancelar',
					$rootScope.OpenReportDesigner, CodigoFormatoGlobal);
				}

			}, function (response) {
				$('#txtStrIdFormato').focus();
			});
		}

	}

	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridFormatos").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}

	//Nuevo
	$rootScope.nuevoFormato = function () {
		limpiarFormato();
		Proceso = "Nuevo";
		$('input[accesskey="IntIdFormato"]').attr('id', 'txtIntIdFormato');
		setTimeout(function () {
			$('#txtIntIdFormato').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarFormato = function (data) {

		CodigoFormatoGlobal = data.IdSeguridad;
		//Datos_ByteFormatoWeb = data.ByteFormatoWeb;

		$("#txtFormato_Id").dxTextBox({ value: data.IntIdFormato, disabled: true });
		$("#txtFormato_Descripcion").dxTextBox({ value: data.StrNombre });
		Set_TipoFormato(data.IntTipo != null ? data.IntTipo.toString() : null);
		$("#txtFormatosNet_ImprimeAnexo").dxCheckBox({ value: data.BitImprimeCartera });

		if (data.BitImprimeCartera == true) {
			Set_TipoAnexoFormato(data.IntTipoCartera);
			$("#DivTipoAnexoFormato").show();
		}
		else {
			Set_TipoAnexoFormato(null);
			$("#DivTipoAnexoFormato").hide();
		}

		Proceso = "Editar";
		$('input[accesskey="IntIdFormato"]').attr('id', 'txtIntIdFormato');
		setTimeout(function () {
			$('#txtIntIdFormato').focus();
		}, 100);
	}

	limpiarFormato = function () {

		$("#txtFormato_Id").dxTextBox({ value: "", disabled: false });
		$("#txtFormato_Descripcion").dxTextBox({ value: "" });
		Set_TipoFormato(null);
		$("#txtFormatosNet_ImprimeAnexo").dxCheckBox({ value: false });
		Set_TipoAnexoFormato(null);
		$("#DivTipoAnexoFormato").hide();

		Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
	}

	document.addEventListener('keyup', function (evt) {
		//Validamos tecla F2 para actualizar
		if (evt.key == 'F2' && Editar == "visibility") {
			//Validamos si la clave primaria del maestro esta llena
			if (CodigoFormatoGlobal != undefined && CodigoFormatoGlobal != "") {
				AlmacenFormatos.byKey(CodigoFormatoGlobal)
					.done(function (data) {
						$("#PnlGridFormatos").hide();
						$("#PnlGestionFormatos").show();
						$rootScope.editarFormato(data);
					})
					.fail(function (error) {
						console.log(error);
					});
			}
		}
	});

	$scope.TeclaEnterTipoFormato = function (Codigo) {

		$("#PnlFormato_TransaccionPrueba").hide();
		$("#PnlFormato_DocumentoPrueba").hide();

		if (Codigo == 1) {
			$("#txtFormatosNet_ImprimeAnexo").dxCheckBox({ visible: true });
		} else {
			$("#txtFormatosNet_ImprimeAnexo").dxCheckBox({ visible: false });
		}

		if (Codigo == 1 || Codigo == 2 || Codigo == 3 || Codigo == 18) {
			$("#PnlFormato_TransaccionPrueba").show();
			$("#PnlFormato_DocumentoPrueba").show();

			$scope.Formato_LblTransaccionPrueba = "Transacción";
			$scope.Formato_LblDocumentoPrueba = "Documento";

			SrvTransacciones.ObtenerSinPermiso().then(function (data) {
				Datos_hgi_DatoPrueba = data;

				$('#txt_lista_DatoPrueba').dxSelectBox({
					dataSource: data

				});

				Actualiza_Maestro_DatoPrueba(Datos_hgi_DatoPrueba);

			});
		}

		else if (Codigo == 4) {
			$("#PnlFormato_TransaccionPrueba").show();
			$("#PnlFormato_DocumentoPrueba").show();

			$scope.Formato_LblTransaccionPrueba = "Comprobante";
			$scope.Formato_LblDocumentoPrueba = "Documento";

			SrvComprobantes.ObtenerSinPermiso().then(function (data) {

				Datos_hgi_DatoPrueba = data;
				$('#txt_lista_DatoPrueba').dxSelectBox({
					dataSource: data
				});

				Actualiza_Maestro_DatoPrueba(Datos_hgi_DatoPrueba);
			});
		}

		else if (Codigo == 5 || Codigo == 10 || Codigo == 11 || Codigo == 13 || Codigo == 14 || Codigo == 16 || Codigo == 17) {
			$("#PnlFormato_TransaccionPrueba").show();
			$scope.Formato_LblTransaccionPrueba = "Empleado";

			SrvEmpleados.ObtenerSinPermiso().then(function (data) {

				Datos_hgi_DatoPrueba = data;
				$('#txt_lista_DatoPrueba').dxSelectBox({
					dataSource: data
				});

				Actualiza_Maestro_DatoPrueba(Datos_hgi_DatoPrueba);
			});
		}

	}

	$rootScope.OpenReportDesigner = function (IdSeguridad) {
		$.ajax({
			url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
			headers:
			{
				'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
			},
			success: function (datos) {
				OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportDesignerWeb.aspx", {
					auth: JSON.stringify(datos),
					datos_formato: IdSeguridad,
					url_retorno: window.location,
					trx_prueba: txt_hgi_DatoPrueba,
					doc_prueba: Datos_DocumentoPrueba,
				});
			}
		});

	}

	function DownloadXmlFormato() {


		if (CodigoFormatoGlobal == undefined) {
			LoadSwalBasic('warning', 'Notificación', 'No se encontró un formato para exportar.', 'btn btn-warning', 'Aceptar');
		} else {
			SrvFormatosNet.ConsultarFormatoXml(CodigoFormatoGlobal).then(function (data) {

				var nombre_archivo = "Prueba " + CodigoFormatoGlobal + ".xml";

				var pom = document.createElement('a');
				pom.setAttribute('href', 'data:text/plain;charset=utf-8,' + encodeURIComponent(data));
				pom.setAttribute('download', nombre_archivo);

				if (document.createEvent) {
					var event = document.createEvent('MouseEvents');
					event.initEvent('click', true, true);
					pom.dispatchEvent(event);
				}
				else {
					pom.click();
				}
			}, function errorCallback(response) {
				$('#wait').hide();
				LoadSwalBasic('warning', 'Notificación', response, 'btn btn-warning', 'Aceptar');
			});
		}



	}

});

function CargarCamposPrueba() {
	angular.element('#GestionFormatosController').scope().TeclaEnterTipoFormato(txt_hgi_TipoFormato);
}