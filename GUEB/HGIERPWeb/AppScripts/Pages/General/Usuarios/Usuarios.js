
DevExpress.localization.locale(navigator.language);

var Usuarios = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoUsuarioGlobal;

Usuarios_Storage = [];
AlmacenUsuarios = new DevExpress.data.ArrayStore({
	key: "IdSeguridad",
	data: Usuarios_Storage
});


var txt_hgi_usuario_id,
	txt_hgi_usuario_nombre,
	txt_hgi_usuario_mail,
	txt_hgi_usuario_clave,
	txt_hgi_usuario_activo,
	txt_hgi_usuario_Proceso = "Nuevo",
	txt_hgi_usuario_IdSeguridad

app.controller('ConsultaUsuariosController', function ConsultaUsuariosController($scope, $rootScope, $location, SrvUsuarios) {

	//Se definen titulos para la pagina y su ubicación
	$('#lbltituloPagina').text("Maestro de Usuarios");
	$('#lblRutaPagina').text("Usuarios");

	obtener();

	function obtener() {
		Usuarios_Storage = [];
		AlmacenUsuarios = new DevExpress.data.ArrayStore({
			key: "IdSeguridad",
			data: Usuarios_Storage
		});
		SrvUsuarios.Obtener().then(function (response) {
			$rootScope.consultarUsuarios(response);
		});
	}
	$scope.CodigoUsuario;
	//Consultar Usuarios
	$rootScope.consultarUsuarios = function (data) {
		Usuarios = data;
		console.log(data);
		$rootScope.cargarUsuarios(Usuarios);
		$("#gridUsuarios").dxDataGrid({
			dataSource: {
				store: AlmacenUsuarios,
				reshapeOnPush: true
			},
			"export": {
				enabled: true,
				fileName: "Usuarios",
				id: "BtnExportar",
				allowExportSelectedData: false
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
				if (Agregar) {
					$("#BtnAgregarUsuario").dxButton({
						icon: "plus",
						onClick: function (e) {
							abrirModal('modal_Usuarios');
							$rootScope.nuevaUsuario();
						}
					});
				}
			},
			onFocusedRowChanged: function (e) {
				try {
					CodigoUsuarioGlobal = e.row.key;
				} catch (e) {
					$("#gridUsuarios").dxDataGrid("instance").refresh();
				}
			},
			columns: [
			{
				caption: "Gestión",
				width: "auto",
				cellTemplate: function (container, options) {

					Agregar = options.data.Permiso.Ingresar;

					Editar = (options.data.Permiso.Editar == true || options.data.Permiso.Editar == "visibility") ? "visibility" : "hidden";
					Eliminar = (options.data.Permiso.Eliminar == true || options.data.Permiso.Eliminar == "visibility") ? "visibility" : "hidden";

					$("<div>")
						.append(
							$("<a style='display: inline-block;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
								onClick: function () {
									abrirModal('modal_Usuarios');
									$rootScope.editarUsuario(options.data);
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
								onClick: function () {

									var r = confirm("Desea eliminar la Usuario '" + options.data.StrIdUsuario + "' ?");
									if (r == true) {
										$rootScope.EliminarUsuario(options.data.IdSeguridad);
									}
								}
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
				}
			},

			{
				dataField: "StrIdUsuario",
				caption: "Código",
				dataType: "string",
				width: "20%",
			}, {
				caption: "Nombre",
				dataField: "StrNombre",
				dataType: "string",
				width: "50%",
			}, {
				caption: "Correo",
				dataField: "StrMail",
				dataType: "string",
				width: "20%",
			},
			{
				caption: "Activo",
				dataField: "IntEstadoUsuario",
				width: "10%",
				alignment: "center",
				cellTemplate: function (container, options) {
					Documento_Indice++;
					$('<div ></div>').dxCheckBox({
						value: options.data.IntEstadoUsuario,
						readOnly: true,

					}).appendTo(container);
				}
			},


			]
		});
		$("#gridUsuarios").dxDataGrid("instance").refresh();

	}
	//Eliminar Usuario
	$rootScope.EliminarUsuario = function (Usuario) {
		SrvUsuarios.Eliminar(Usuario).then(function (data) {
			AlmacenUsuarios.push([{
				type: "remove",
				key: Usuario
			}]);

			$("#gridUsuarios").dxDataGrid("instance").refresh();
		});
	}
	//Boton actualizar
	$("#BtnActualizarUsuario").dxButton({
		icon: "refresh",
		onClick: function (e) {
			obtener();
		}
	});
	//Carga los Datos al array
	$rootScope.cargarUsuarios = function (data) {
		if (data != "") {
			data.forEach(function (d) {
				Usuarios_Storage = d;
				AlmacenUsuarios.push([{ type: "insert", data: Usuarios_Storage }]);
			});
		}
	}

});

//Controlador de gestión de la Usuario
app.controller('GestionUsuariosController', function GestionUsuariosController($scope, $rootScope, $location, SrvUsuarios) {



	var ValidarGestionUsuarios = "ValidarGestionUsuarios";
	$("#summary_Usuarios").dxValidationSummary(
	{
		validationGroup: ValidarGestionUsuarios
	});

	$("#txtUsuario_Id").dxTextBox({
		tabIndex: 10511000,
		accesskey: "IdSeguridad",
		onValueChanged: function (data) {
			txt_hgi_usuario_id = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionUsuarios,
		validationRules: [{
			type: "required",
			message: "Debe Indicar el Código de la Usuario"
		}, {
			type: "stringLength",
			max: 50,
			min: 1,
			message: "El código del Usuario no puede ser mayor a 50 caracteres"
		}]
	});

	$("#txtGestion_Usuario_Nombre").dxTextBox({
		tabIndex: 10511001,
		accessKey: "StrNombre",		
		onValueChanged: function (data) {
			txt_hgi_usuario_nombre = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionUsuarios,
		validationRules: [{
			type: "required",
			message: "Debe Indicar la descripción de la Usuario"
		}, {
			type: "stringLength",
			max: 50,
			min: 0,
			message: "El nombre del usuario no puede ser mayor a 50 caracteres"
		}]
	});

	$("#txtUsuario_Correo").dxTextBox({
		tabIndex: 10511002,
		onValueChanged: function (data) {
			txt_hgi_usuario_mail = data.value;
		}
	}).dxValidator({
		validationGroup: ValidarGestionUsuarios,
		validationRules: [{
			type: "stringLength",
			max: 50,
			min: 0,
			message: "El correo no puede ser mayor a 50 caracteres"
		}]
	});

	$("#txtUsuario_Clave").dxTextBox({
		tabIndex: 10511003,
		mode: "password",
		placeholder: "Contraseña",
		onValueChanged: function (data) {
			txt_hgi_usuario_clave = data.value;
		},
	}).dxValidator({
		validationGroup: ValidarGestionUsuarios,
		validationRules: [
		//{
		//	type: "required",
		//	message: "La contraseña es requerida."
		//},
		{
			type: "stringLength",
			max: 50,
			min: 0,
			message: "La clave no puede ser mayor a 50 caracteres"
		}]
	});

	$("#txtUsuario_Activo").dxCheckBox({
		tabIndex: 10511004,
		onValueChanged: function (data) {
			txt_hgi_usuario_activo = data.value;
		}
	});


	//Botoón guardar
	$("#BtnGuardarUsuario").dxButton({
		tabIndex: 10511005,
		icon: 'save',
		text: "Guardar",
		type: "default",
		validationGroup: ValidarGestionUsuarios,
		onClick: function (e) {
			var result = e.validationGroup.validate();
			if (result.isValid) {
				GuardarUsuario();
			}
		}

	});

	//Guardar Usuario
	function GuardarUsuario() {
		//Nuevo
		if (txt_hgi_usuario_Proceso == "Nuevo") {

			var ObjUsuarios = ({
				StrIdUsuario: txt_hgi_usuario_id,
				StrNombre: txt_hgi_usuario_nombre,
				StrMail: txt_hgi_usuario_mail,
				StrClave: txt_hgi_usuario_clave,
				IntEstadoUsuario: (txt_hgi_usuario_activo) ? 1 : 0,
			});

			SrvUsuarios.Guardar(ObjUsuarios).then(function (data) {
				var NuevaUsuario = [{
					IdSeguridad: data.IdSeguridad,
					StrIdUsuario: data.StrIdUsuario,
					StrNombre: data.StrNombre,
					StrMail: data.StrMail,
					IntEstadoUsuario: data.IntEstadoUsuario,
					Permiso: {
						Agregar: Agregar,
						Editar: Editar,
						Eliminar: Eliminar
					}
				}];
				CodigoUsuarioGlobal = data.StrIdUsuario;
				$rootScope.cargarUsuarios(NuevaUsuario);
				FocoRegistro(data.IdSeguridad);
				$("#gridUsuarios").dxDataGrid("instance").refresh();
				$("#gridUsuarios").dxDataGrid("instance").focus();

				//Cierro la vista modal
				cerrarModal('modal_Usuarios');
			}, function (response) {
				$('#txtStrIdUsuario').focus();
			});
		}
		//Editar
		if (txt_hgi_usuario_Proceso == "Editar") {

			var ObjUsuarios = ({
				IdSeguridad: txt_hgi_usuario_IdSeguridad,
				StrIdUsuario: txt_hgi_usuario_id,
				StrNombre: txt_hgi_usuario_nombre,
				StrMail: txt_hgi_usuario_mail,
				StrClave: txt_hgi_usuario_clave,
				IntEstadoUsuario: (txt_hgi_usuario_activo) ? 1 : 0,
			});

			SrvUsuarios.Editar(ObjUsuarios, CodigoUsuarioGlobal).then(function (data) {

				var UsuarioActualizada = {
					IdSeguridad: data.IdSeguridad,
					StrIdUsuario: data.StrIdUsuario,
					StrNombre: data.StrNombre,
					StrMail: data.StrMail,
					IntEstadoUsuario: data.IntEstadoUsuario,
					Permiso: {
						Agregar: Agregar,
						Editar: Editar,
						Eliminar: Eliminar
					}
				};

				//Validamos si cambio la clave primaria del Maestro
				if (data.StrIdUsuario != CodigoUsuarioGlobal) {

					//Eliminamos la Usuario
					AlmacenUsuarios.push([{
						type: "remove",
						key: CodigoUsuarioGlobal
					}]);
					//Se carga nuevamente la Usuario					
					$rootScope.cargarUsuarios([UsuarioActualizada]);
				} else {
					//Si solo cambio datos de la Usuario, entonces solo hacemos update
					AlmacenUsuarios.push([{
						type: "update",
						key: CodigoUsuarioGlobal,
						data: UsuarioActualizada
					}]);
				}
				CodigoUsuarioGlobal = data.StrIdUsuario;
				limpiarUsuario();
				FocoRegistro(data.StrIdUsuario);
				$("#gridUsuarios").dxDataGrid("instance").refresh();
				$("#gridUsuarios").dxDataGrid("instance").focus();
				//Cierro la vista modal				
				cerrarModal('modal_Usuarios');
			}, function (response) {
				$('#txtStrIdUsuario').focus();
			});
		}

	}


	function FocoRegistro(registro) {
		setTimeout(function () {
			$("#gridUsuarios").dxDataGrid({ focusedRowKey: registro });
		}, 500);
	}



	//Nuevo
	$rootScope.nuevaUsuario = function () {
		$("#txtUsuario_Id").dxTextBox({ disabled: false, value: "" });
		$("#txtGestion_Usuario_Nombre").dxTextBox({ value: "" });
		$("#txtUsuario_Correo").dxTextBox({ value: "" });
		$("#txtUsuario_Clave").dxTextBox({ value: "" });
		$("#txtUsuario_Activo").dxCheckBox({ value: "" });
		txt_hgi_usuario_Proceso = "Nuevo";
		$('input[accesskey="StrIdUsuario"]').attr('id', 'txtStrIdUsuario');
		setTimeout(function () {
			$('#txtStrIdUsuario').focus();
		}, 500);
	}

	//Editar
	$rootScope.editarUsuario = function (data) {
		txt_hgi_usuario_IdSeguridad = data.IdSeguridad;
		$("#txtUsuario_Id").dxTextBox({ disabled: true, value: data.StrIdUsuario });
		$("#txtGestion_Usuario_Nombre").dxTextBox({ value: data.StrNombre });
		$("#txtUsuario_Correo").dxTextBox({ value: data.StrMail });
		$("#txtUsuario_Clave").dxTextBox({ value: data.StrClave });
		$("#txtUsuario_Activo").dxCheckBox({ value: data.IntEstadoUsuario });
		txt_hgi_usuario_Proceso = "Editar";
		$('input[accesskey="StrIdUsuario"]').attr('id', 'txtStrIdUsuario');
		setTimeout(function () {
			$("#txtGestion_Usuario_Nombre").focus();
			console.log("SI");
		}, 500);
	}

	limpiarUsuario = function () {
		$("#txtUsuario_Id").dxTextBox({ value: "" });
		$("#txtUsuario_Descripcion").dxTextBox({ value: "" });
		$("#txtUsuario_Codigo_DIAN").dxTextBox({ value: "" });
		txt_hgi_usuario_Proceso = "Nuevo";
		$('.validation-summary-errors').remove();
	}

	$("#BtnCancelarUsuario").dxButton({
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
			if (CodigoUsuarioGlobal != undefined && CodigoUsuarioGlobal != "") {
				AlmacenUsuarios.byKey(CodigoUsuarioGlobal)
					.done(function (data) {
						abrirModal('modal_Usuarios');
						$rootScope.editarUsuario(data);
					})
					.fail(function (error) {
						console.log(error);
					});
			}
		}
		////Validamos tecla Delete para eliminar
		//if (evt.key == 'Delete' && Eliminar == "visibility") {
		//	if (CodigoUsuarioGlobal != undefined && CodigoUsuarioGlobal != "") {
		//		var r = confirm("Desea eliminar la Usuario '" + CodigoUsuarioGlobal + "' ?");
		//		if (r == true) {
		//			$rootScope.EliminarUsuario(CodigoUsuarioGlobal);
		//		}
		//	}
		//}
	});



});