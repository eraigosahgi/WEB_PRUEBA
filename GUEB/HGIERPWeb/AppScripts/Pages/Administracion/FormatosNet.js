//DevExpress.localization.locale(navigator.language);

var Formato = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoFormatoGlobal;

Formatos_Storage = [];
AlmacenFormato = new DevExpress.data.ArrayStore({
	key: "IntIdFormato",
	data: Formatos_Storage
});

app.controller('ConsultaFormatosController', function ConsultaFormatosController($scope, $rootScope, $location, SrvFormatosNet) {

	//Se definen titulos para la pagina y su ubicación
	$('#lbltituloPagina').text("Formatos");
	$('#lblRutaPagina').text("Formatos");

	Maestro_Formatos_Obtener();

	function Maestro_Formatos_Obtener() {
		Formatos_Storage = [];
		AlmacenFormatos = new DevExpress.data.ArrayStore({
			key: "IntIdFormato",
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
				allowExportSelectedData: false
			},
			rowAlternationEnabled: true,
			showRowLines: true,
			showColumnLines: true,
			showBorders: true,
			focusedRowEnabled: true,
			keyExpr: "IntIdFormato",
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
						icon: "refresh",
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
						icon: "add",
						onClick: function () {
							abrirModal('modal_Formatos');
							$rootScope.nuevaFormato();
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
				cellTemplate: function (container, options) {

					//Agregar = options.data.Permiso.Ingresar;

					Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
					Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

					$("<div>")
					.append(
							$("<a style='display: inline-block;  text-decoration: none; margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-file' ></a>&nbsp;&nbsp; ").dxButton({
								onClick: function () {


									$.ajax({
										url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
										headers:
										{
											'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
										},
										success: function (datos) {
											OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/ReportDesignerWeb.aspx", {
												auth: JSON.stringify(datos),
												datos_formato: JSON.stringify(options.data),
											});
										}
									});

								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append(
							$("<a style='display: inline-block;  text-decoration: none; margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								onClick: function () {
									abrirModal('modal_Formatos');
									$rootScope.editarFormato(options.data);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								onClick: function () {
									//Eliminar
									LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdFormato + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarFormato, options.data.IntIdFormato);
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
	$rootScope.EliminarFormato = function (Formato) {
		SrvFormatos.Eliminar(Formato).then(function (data) {
			AlmacenFormatos.push([{
				type: "remove",
				key: Formato
			}]);

			$("#gridFormatos").dxDataGrid("instance").refresh();
		});
	}

	//Boton actualizar
	$("#BtnActualizarFormato").dxButton({
		icon: "refresh",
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


app.controller('GestionFormatosController', function GestionFormatosController($scope, $rootScope, $location, SrvFormatosNet) {
});