
app.controller('UsuariosPermisosController', function UsuariosPermisosController($scope, $rootScope, $location, SrvComboTabla, SrvUsuarios, SrvOpcionesPorUsuario) {

	$('#lbltituloPagina').text("Permisos x Usuario");
	$('#lblRutaPagina').text("Permisos x Usuario");




	//Carga inicial General******************************************************************************************
	///Transacción
	SrvComboTabla.ObtenerFiltro({
		Titulo: "Usuario",
		Nombre: 'UsuariosPermisos_Usuario',
		urlapi: '/api/Usuarios/Consultar?valida_permiso=false',
		ValidarVacio: true,
		index: 0,
		LargoCodigo: 3,
		LargoTexto: 9,
		Nombre_Function: "",
		Grupo_Validacion: ""
	}).then(function (Datos) {
		$scope.UsuariosPermisos_Usuario = Datos;
		setTimeout(function () {
			$("#txt_filtro_UsuariosPermisos_Usuario").focus();
		}, 1000);

	});



	SrvOpcionesPorUsuario.Obtener("jflores").then(function (Datos) {
		console.log(Datos);


		//$("#treeListOpcionesPermisos").dxDataGrid({
		//	keyExpr: "Codigo",
		//	parentIdExpr: "Dependencia",
		//	showRowLines: false,
		//	columnAutoWidth: true,
		//	useSubmitBehavior: false,
		//	autoExpandAll: true,
		//	cacheEnabled: true,
		//	rootValue: 1,
		//	expandedRowKeys: [1],
		//	showRowLines: true,
		//	showBorders: true,
		//	columnAutoWidth: true,
		//	dataSource: [{
		//		Codigo: 101,
		//		Dependencia: 1,
		//		Descripcion: "Archivos",
		//		Activado: true,
		//		Editar: true,
		//		Ingresar: true,
		//		Anular: false,
		//		Imprimir: false,
		//		Gestion: false,
		//		Servicios: false,
		//		Eliminar: true
		//	},
		//	{
		//		Codigo: 102,
		//		Dependencia: 101,
		//		Descripcion: "Productos",
		//		Activado: true,
		//		Editar: true,
		//		Ingresar: true,
		//		Anular: false,
		//		Imprimir: false,
		//		Gestion: false,
		//		Servicios: false,
		//		Eliminar: true
		//	},
		//	{
		//		Codigo: 103,
		//		Dependencia: 101,
		//		Descripcion: "Lineas",
		//		Activado: true,
		//		Editar: true,
		//		Ingresar: true,
		//		Anular: false,
		//		Imprimir: false,
		//		Gestion: false,
		//		Servicios: false,
		//		Eliminar: true
		//	}],
		//	columns: [
		//        {
		//        	dataField: "Descripcion",
		//        	caption: "Descripción",
		//        }]
		//});

		GenerarTreeListPermisos(employees);
	});




	function GenerarTreeListPermisos(data) {

		$("#treeListOpcionesPermisos").dxTreeList({
			dataSource: data,
			rootValue: -1,
			keyExpr: "ID",
			parentIdExpr: "Head_ID",
			columns: [{
				dataField: "Title",
				caption: "Position"
			}, "Full_Name", "City", "State", "Mobile_Phone", {
				dataField: "Hire_Date",
				dataType: "date"
			}],
			expandedRowKeys: [1],
			showRowLines: true,
			showBorders: true,
			columnAutoWidth: true
		});
	}







	var employees = [
	{
		"ID": "1",
		"Head_ID": "-1",
		"Full_Name": "John Heart",
		"Prefix": "Mr.",
		"Title": "CEO",
		"City": "Los Angeles",
		"State": "California",
		"Email": "jheart@dx-email.com",
		"Skype": "jheart_DX_skype",
		"Mobile_Phone": "(213) 555-9392",
		"Birth_Date": "1964-03-16",
		"Hire_Date": "1995-01-15"
	}, {
		"ID": "2",
		"Head_ID": "1",
		"Full_Name": "Samantha Bright",
		"Prefix": "Dr.",
		"Title": "COO",
		"City": "Los Angeles",
		"State": "California",
		"Email": "samanthab@dx-email.com",
		"Skype": "samanthab_DX_skype",
		"Mobile_Phone": "(213) 555-2858",
		"Birth_Date": "1966-05-02",
		"Hire_Date": "2004-05-24"
	}, {
		"ID": "3",
		"Head_ID": "1",
		"Full_Name": "Arthur Miller",
		"Prefix": "Mr.",
		"Title": "CTO",
		"City": "Denver",
		"State": "Colorado",
		"Email": "arthurm@dx-email.com",
		"Skype": "arthurm_DX_skype",
		"Mobile_Phone": "(310) 555-8583",
		"Birth_Date": "1972-07-11",
		"Hire_Date": "2007-12-18"
	}];








	//Construye el TreeList
	function GenerarTreeList(data) {
		//$("#treeListOpcionesPermisos").dxTreeList({
		$("#treeListOpcionesPermisos").dxDataGrid({
			dataSource: data,
			keyExpr: "Codigo",
			parentIdExpr: "Dependencia",
			showRowLines: false,
			columnAutoWidth: true,
			useSubmitBehavior: false,
			autoExpandAll: true,
			cacheEnabled: true,
			rootValue: 1,
			expandedRowKeys: [1],
			showRowLines: true,
			showBorders: true,
			columnAutoWidth: true,
			columns: [
                {
                	dataField: "Descripcion",
                	caption: "Descripción",
                },
    //    {
    //    	caption: "Consultar",
    //    	cssClass: "col-xs-3 col-md-1",
    //    	cellTemplate: function (container, options) {
    //    		$("<div  id='Consultar_" + options.data.Codigo + "'>")
    //                .append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
    //                	value: PermisosActuales(options.data.Codigo, 1),
    //                	name: 'IConsultar_' + options.data.Codigo,
    //                	onValueChanged: function (e) {
    //                		ValidarConsultar("IConsultar_" + options.data.Codigo, "IConsultar", "Consultar");
    //                		if (e.value) {
    //                			OpcionesUsuario.push(IncluirItemArray(options.data.Codigo, 1, e.value))
    //                		}
    //                		IncluirItem(e, 1, options.data.Codigo);

    //                	}
    //                }).removeClass("dx-button dx-button-normal dx-widget")
    //                .append($(""))
    //              .appendTo(container);
    //    	}
    //    },
    //{
    //	caption: "Crear",
    //	cssClass: "col-xs-3 col-md-1",
    //	cellTemplate: function (container, options) {
    //		$("<div  id='Crear_" + options.data.Codigo + "'>")
    //            .append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
    //            	value: PermisosActuales(options.data.Codigo, 2),
    //            	name: 'ICrear_' + options.data.Codigo,
    //            	onValueChanged: function (e) {
    //            		ValidarConsultar("ICrear_" + options.data.Codigo, "ICrear", "Crear");
    //            		if (e.value) {
    //            			OpcionesUsuario.push(IncluirItemArray(options.data.Codigo, 2, e.value))
    //            		}
    //            		IncluirItem(e, 2, options.data.Codigo);
    //            	}
    //            }).removeClass("dx-button dx-button-normal dx-widget")
    //            .append($(""))
    //          .appendTo(container);
    //	}
    //},
    //                {
    //                	caption: "Editar",
    //                	cssClass: "col-xs-3 col-md-1",
    //                	cellTemplate: function (container, options) {
    //                		$("<div  id='Editar_" + options.data.Codigo + "'>")
    //                            .append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
    //                            	value: PermisosActuales(options.data.Codigo, 3),
    //                            	name: 'IEditar_' + options.data.Codigo,
    //                            	onValueChanged: function (e) {
    //                            		ValidarConsultar("IEditar_" + options.data.Codigo, "IEditar", "Editar");
    //                            		if (e.value) {
    //                            			OpcionesUsuario.push(IncluirItemArray(options.data.Codigo, 3, e.value))
    //                            		}
    //                            		IncluirItem(e, 3, options.data.Codigo);
    //                            	}
    //                            }).removeClass("dx-button dx-button-normal dx-widget")
    //                            .append($(""))
    //                          .appendTo(container);
    //                	}
    //                },
    //    {
    //    	caption: "Eliminar",
    //    	cssClass: "col-xs-3 col-md-1",
    //    	cellTemplate: function (container, options) {
    //    		$("<div  id='Eliminar_" + options.data.Codigo + "'>")
    //        .append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
    //        	value: PermisosActuales(options.data.Codigo, 4),
    //        	name: 'IEliminar_' + options.data.Codigo,
    //        	onValueChanged: function (e) {
    //        		ValidarConsultar("IEliminar_" + options.data.Codigo, "IEliminar", "Eliminar");
    //        		if (e.value) {
    //        			OpcionesUsuario.push(IncluirItemArray(options.data.Codigo, 4, e.value))
    //        		}
    //        		IncluirItem(e, 4, options.data.Codigo);
    //        	}
    //        }).removeClass("dx-button dx-button-normal dx-widget")
    //        .append($(""))
    //      .appendTo(container);
    //    	}
    //    },
    //{
    //	caption: "Anular",
    //	cssClass: "col-xs-3 col-md-1",
    //	cellTemplate: function (container, options) {
    //		$("<div  id='Anular_" + options.data.Codigo + "'>")
    //            .append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
    //            	value: PermisosActuales(options.data.Codigo, 5),
    //            	name: 'IAnular_' + options.data.Codigo,
    //            	onValueChanged: function (e) {
    //            		ValidarConsultar("IAnular_" + options.data.Codigo, "IAnular", "Anular");
    //            		if (e.value) {
    //            			OpcionesUsuario.push(IncluirItemArray(options.data.Codigo, 5, e.value))
    //            		}
    //            		IncluirItem(e, 5, options.data.Codigo);
    //            	}
    //            }).removeClass("dx-button dx-button-normal dx-widget")
    //            .append($(""))
    //          .appendTo(container);
    //	}
    //},
    //{
    //	caption: "Gestión",
    //	cssClass: "col-xs-3 col-md-1",
    //	cellTemplate: function (container, options) {
    //		$("<div  id='Gestion_" + options.data.Codigo + "'>")
    //    .append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
    //    	value: PermisosActuales(options.data.Codigo, 6),
    //    	name: 'IGestion_' + options.data.Codigo,
    //    	onValueChanged: function (e) {
    //    		ValidarConsultar("IGestion_" + options.data.Codigo, "IGestion", "Gestion");
    //    		if (e.value) {
    //    			OpcionesUsuario.push(IncluirItemArray(options.data.Codigo, 6, e.value))
    //    		}
    //    		IncluirItem(e, 6, options.data.Codigo);
    //    	}
    //    }).removeClass("dx-button dx-button-normal dx-widget")
    //    .append($(""))
    //  .appendTo(container);
    //	}
    //}
			],
		});


	}





	function ValidarConsultar(Nombre, chkOculto, chkVisible) {
		var menu = 50;
		if (ValidacionHP == false) {
			var optActual = $("input[name='" + Nombre + "']").val();

			//if (Nombre == "IConsultar_13") {
			//	if (optActual == "false") {
			//		OpcionesUsuario = [];
			//	}
			//}
			try {
				ValidacionHP = true;
				//Valido si estoy desmarcando la opción
				if (optActual == "false" || optActual == 0) {
					var chkopcion = Nombre.replace(chkOculto, chkVisible);
					//Recorro y borro todos mis hijos
					for (var i = 1; i < menu; i++) {

						$("#" + chkopcion + i).dxCheckBox({ value: 0 });
						var hijo = chkopcion + i;
						//Valido si tengo mas hijos
						for (var j = 1; j < menu; j++) {
							$("#" + hijo + j).dxCheckBox({ value: 0 });
						}
					}

					///Valido si desmarco a mi padre  
					//Padre
					var padre = chkopcion.substr(0, chkopcion.length - 1);
					padre = padre.replace(chkVisible, chkOculto)
					var otroHijoMarcado = false;
					for (var i = 1; i < menu; i++) {
						var otroHijo = $("input[name='" + padre + i + "']").val();
						if (otroHijo == "true" || otroHijo == 1) {
							otroHijoMarcado = true;
							break;
						}
					}

					if (!otroHijoMarcado) {
						padre = padre.replace(chkOculto, chkVisible);
						$("#" + padre).dxCheckBox({ value: 0 });
					}
					////////////////////////Fin validación padre

					otroHijoMarcado = false;
					////////////////////////////Entra validacion padre de mi padre
					///Valido si desmarco a mi padre  
					//Padre de mi padre
					var padre = padre.substr(0, padre.length - 1);
					padre = padre.replace(chkVisible, chkOculto)
					var otroHijoMarcado = false;
					for (var i = 1; i < menu; i++) {
						var otroHijo = $("input[name='" + padre + i + "']").val();
						if (otroHijo == "true" || otroHijo == 1) {
							otroHijoMarcado = true;
							break;
						}
					}

					if (!otroHijoMarcado) {
						padre = padre.replace(chkOculto, chkVisible);
						$("#" + padre).dxCheckBox({ value: 0 });
					}
					////////////////////////////////////////Finvalidacion padre de mi padre
					ValidacionHP = false;





					////////////////////////////Entra validacion padre de mi padre
					///Valido si desmarco a mi padre  
					//Padre de mi padre
					var padre = padre.substr(0, padre.length - 1);
					padre = padre.replace(chkVisible, chkOculto)
					var otroHijoMarcado = false;
					for (var i = 1; i < menu; i++) {
						var otroHijo = $("input[name='" + padre + i + "']").val();
						if (otroHijo == "true" || otroHijo == 1) {
							otroHijoMarcado = true;
							break;
						}
					}

					if (!otroHijoMarcado) {
						padre = padre.replace(chkOculto, chkVisible);
						$("#" + padre).dxCheckBox({ value: 0 });
					}
					////////////////////////////////////////Finvalidacion padre de mi padre










				} else {
					ValidacionHP = true;
					var chkopcion = Nombre.replace(chkOculto, chkVisible);
					//Debo Marcar al padre ya que estoy marcando al Hijo                                        


					//Marco todos los Hijos
					for (var i = 1; i < menu; i++) {
						$("#" + chkopcion + i).dxCheckBox({ value: 1 });
						var hijo = chkopcion + i;
						//Valido si tengo mas hijos
						for (var j = 1; j < menu; j++) {
							$("#" + hijo + j).dxCheckBox({ value: 1 });
						}
					}
					//Marco a Mi padre
					var padre = chkopcion.substr(0, chkopcion.length - 1);
					$("#" + padre).dxCheckBox({ value: 1 });

					//Marco al padre de mi padre
					var padrePadre = padre.substr(0, padre.length - 1);
					$("#" + padrePadre).dxCheckBox({ value: 1 });

					var padrePadrePadre = padrePadre.substr(0, padrePadre.length - 1);
					$("#" + padrePadrePadre).dxCheckBox({ value: 1 });

					ValidacionHP = false;
				}

			} catch (err) {

			}
		}
	}



});