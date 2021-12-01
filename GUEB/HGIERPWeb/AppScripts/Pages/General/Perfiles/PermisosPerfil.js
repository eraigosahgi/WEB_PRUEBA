var PermisosPerfil = [];
var OpcionesPerfil = [];
var ValidacionHP = false;


PermisosPerfil_Storage = [];
AlmacenPermisosPerfil = new DevExpress.data.ArrayStore({
    key: "Codigo",
    data: PermisosPerfil_Storage
});


AlmacenPermisosPerfilActualizados = new DevExpress.data.ArrayStore({
    key: "Codigo",
    data: PermisosPerfil_Storage
});


var
CodigoPermisosPerfilGlobal,
txt_hgi_Permisos_Perfil,
loadPanel;

app.controller('PermisosPerfilConsultaController', function PermisosPerfilConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvPermisosPerfil, SrvOpcionesPorUsuario) {

    $('#lbltituloPagina').text("Permisos X Perfil");
    $('#lblRutaPagina').text("Permisos X Perfil");

    var ValidarGestionPermisosPerfil = "ValidarGestionPermisosPerfil";
    $("#summary_permisos_Perfil").dxValidationSummary({
        validationGroup: ValidarGestionPermisosPerfil
    });

    //Carga inicial General******************************************************************************************
    ///Transacción
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Perfil",
        Nombre: 'Permisos_Perfil',
        urlapi: '/api/Perfiles/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 0,
        LargoCodigo: 3,
        LargoTexto: 9,
        Nombre_Function: "TeclaEnterPermisosPerfil();",
        Grupo_Validacion: "ValidarGestionPermisosPerfil"
    }).then(function (Datos) {
        $scope.PermisosPerfil_Perfil = Datos;
        setTimeout(function () {
            $("#txt_filtro_Permisos_Perfil").focus();
        }, 1000);
    });

    //ConsultarPermisos();
    //Consultar Permisos
    function ConsultarPermisos(Perfil) {
        SrvPermisosPerfil.Obtener(Perfil).then(function (Datos) {

            AlmacenPermisosPerfil = new DevExpress.data.ArrayStore({
                key: "Codigo",
                data: Datos
            });

            GenerarTreeList();
        });
    }



    loadPanel = $(".loadpanel").dxLoadPanel({
        //shadingColor: "rgba(0,0,0,0.4)",
        position: { of: "#treeListOpcionesPermisos" },
        visible: false,
        message: (txt_hgi_Permisos_Perfil == "") ? "Seleccione un Perfil" : "Actualizando Permisos ",
        showIndicator: true,
        showPane: false,
        shading: false,
        closeOnOutsideClick: false,
    }).dxLoadPanel("instance");





    //Construye el TreeList
    function GenerarTreeList() {

        $("#treeListOpcionesPermisos").dxTreeList({
            dataSource: {
                store: AlmacenPermisosPerfil,
                reshapeOnPush: true
            },
            onContentReady: function (e) {
                loadPanel.hide();
            },
            loadPanel: {
                enabled: "auto",
                height: 90,
                indicatorSrc: "",
                shading: false,
                shadingColor: "",
                showIndicator: true,
                showPane: true,
                text: "Actualizando Permisos",
                width: 200
            },
            keyExpr: "Codigo",
            parentIdExpr: "Dependencia",
            columnAutoWidth: true,
            useSubmitBehavior: false,
            rowAlternationEnabled: true,
            cacheEnabled: true,
            rootValue: 0,
            expandedRowKeys: [1],
            showRowLines: true,
            showBorders: true,
            columns: [
				{
				    dataField: "Descripcion",
				    caption: "Descripción",
				    cssClass: "col-md-3",
				},
		{
		    caption: "Consultar",
		    cssClass: "col-xs-3 col-md-1",
		    alignment: "center",
		    cellTemplate: function (container, options) {
		        $("<div  id='Consultar_" + options.data.Codigo + "'>")
					.append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
					    value: options.data.Activado,
					    onValueChanged: function (e) {
					        ValidarOpcion(options.data, options.data.Codigo, e.value, 1);
					    }
					}).removeClass("dx-button dx-button-normal dx-widget")
					.append($(""))
				  .appendTo(container);

		    }
		},

		{
		    caption: "Modificar",
		    cssClass: "col-xs-3 col-md-1",
		    alignment: "center",
		    cellTemplate: function (container, options) {
		        $("<div  id='Editar_" + options.data.Codigo + "'>")
					.append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
					    value: options.data.Editar,
					    onValueChanged: function (e) {
					        ValidarOpcion(options.data, options.data.Codigo, e.value, 2);
					    }
					}).removeClass("dx-button dx-button-normal dx-widget")
					.append($(""))
					.appendTo(container);
		    }
		},

			{
			    caption: "Crear",
			    cssClass: "col-xs-3 col-md-1",
			    alignment: "center",
			    cellTemplate: function (container, options) {
			        $("<div  id='Crear_" + options.data.Codigo + "'>")
						.append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
						    value: options.data.Ingresar,
						    onValueChanged: function (e) {
						        ValidarOpcion(options.data, options.data.Codigo, e.value, 3);
						    }
						}).removeClass("dx-button dx-button-normal dx-widget")
						.append($(""))
						.appendTo(container);
			    }
			},



		{
		    caption: "Eliminar",
		    cssClass: "col-xs-3 col-md-1",
		    alignment: "center",
		    cellTemplate: function (container, options) {
		        $("<div  id='Eliminar_" + options.data.Codigo + "'>")
				.append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
				    value: options.data.Eliminar,
				    onValueChanged: function (e) {
				        ValidarOpcion(options.data, options.data.Codigo, e.value, 4);
				    }
				}).removeClass("dx-button dx-button-normal dx-widget")
				.append($(""))
				.appendTo(container);
		    }
		},
		{
		    caption: "Anular",
		    cssClass: "col-xs-3 col-md-1",
		    alignment: "center",
		    cellTemplate: function (container, options) {
		        $("<div  id='Anular_" + options.data.Codigo + "'>")
				.append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
				    value: options.data.Anular,
				    onValueChanged: function (e) {
				        ValidarOpcion(options.data, options.data.Codigo, e.value, 5);
				    }
				}).removeClass("dx-button dx-button-normal dx-widget")
				.append($(""))
				.appendTo(container);
		    }
		},
		{
		    caption: "Imprimir",
		    cssClass: "col-xs-3 col-md-1",
		    alignment: "center",
		    cellTemplate: function (container, options) {
		        $("<div  id='Imprimir_" + options.data.Codigo + "'>")
				.append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
				    value: options.data.Imprimir,
				    onValueChanged: function (e) {
				        ValidarOpcion(options.data, options.data.Codigo, e.value, 6);
				    }
				}).removeClass("dx-button dx-button-normal dx-widget")
				.append($(""))
				.appendTo(container);
		    }
		},
		{
		    caption: "Gestión",
		    cssClass: "col-xs-3 col-md-1",
		    alignment: "center",
		    cellTemplate: function (container, options) {
		        $("<div  id='Gestion_" + options.data.Codigo + "'>")
				.append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
				    value: options.data.Gestion,
				    onValueChanged: function (e) {
				        ValidarOpcion(options.data, options.data.Codigo, e.value, 7);
				    }
				}).removeClass("dx-button dx-button-normal dx-widget")
				.append($(""))
				.appendTo(container);
		    }
		},
		{
		    caption: "Servicios",
		    cssClass: "col-xs-3 col-md-1",
		    alignment: "center",
		    cellTemplate: function (container, options) {
		        $("<div  id='Servicios_" + options.data.Codigo + "'>")
				.append($("<input type='checkbox' ng-model='fieldView' ng-checked='checked' ng-disabled='checked'>")).dxCheckBox({
				    value: options.data.Servicios,
				    onValueChanged: function (e) {
				        ValidarOpcion(options.data, options.data.Codigo, e.value, 8);
				    }
				}).removeClass("dx-button dx-button-normal dx-widget")
				.append($(""))
				.appendTo(container);
		    }
		}
            ],
        });

    }
    //Validar Opcion seleccionada
    function ValidarOpcion(objeto, opcion, valor, accion) {
        try {

            loadPanel.show();
            var Objeto_actualizado = RectorarOpcion(objeto, valor, accion);

            AlmacenPermisosPerfil.push([{
                type: "update",
                key: Objeto_actualizado.Codigo,
                data: Objeto_actualizado
            }]);
            AlmacenPermisosPerfilActualizados.push([{ type: "remove", key: Objeto_actualizado.Codigo }]);
            AlmacenPermisosPerfilActualizados.push([{ type: "insert", data: Objeto_actualizado }]);
            MarcarOpcionesEnCascadaHijos(opcion, valor, accion);

            //*************************************
            if (valor) {
                MarcarOpcionesEnCascadaPadres(objeto.Dependencia, valor, accion);
            } else {
                DesmarcarOpcionesEnCascadaPadres(objeto.Dependencia, valor, accion);
            }


        } catch (err) {
            loadPanel.hide();
        }

    }
    //Marcar Permisos en cascada
    function MarcarOpcionesEnCascadaHijos(opcion, valor, accion) {
        //*********************************************
        AlmacenPermisosPerfil.load().done(function (result) {

            var dataSource = new DevExpress.data.DataSource({
                store: {
                    type: "array",
                    key: "Codigo",
                    data: result
                },
                pageSize: 10000,

            });
            dataSource.filter("Dependencia", "=", opcion);

            dataSource.load().done(function (result) {
                result.forEach(function callback(item) {
                    var Objeto_actualizado = RectorarOpcion(item, valor, accion);
                    AlmacenPermisosPerfil.push([{
                        type: "update",
                        key: Objeto_actualizado.Codigo,
                        data: Objeto_actualizado
                    }]);

                    AlmacenPermisosPerfilActualizados.push([{ type: "remove", key: Objeto_actualizado.Codigo }]);
                    AlmacenPermisosPerfilActualizados.push([{ type: "insert", data: Objeto_actualizado }]);
                    MarcarOpcionesEnCascadaHijos(Objeto_actualizado.Codigo, valor, accion);
                });
            });
        });

    }

    //Marcar Permisos en cascada
    function MarcarOpcionesEnCascadaPadres(opcion, valor, accion) {
        //*********************************************

        AlmacenPermisosPerfil.load().done(function (result) {

            var dataSource = new DevExpress.data.DataSource({
                store: {
                    type: "array",
                    key: "Codigo",
                    data: result
                },
                pageSize: 10000,

            });
            dataSource.filter("Codigo", "=", opcion);

            dataSource.load().done(function (result) {
                result.forEach(function callback(item) {
                    var Objeto_actualizado = RectorarOpcion(item, valor, accion);
                    AlmacenPermisosPerfil.push([{
                        type: "update",
                        key: Objeto_actualizado.Codigo,
                        data: Objeto_actualizado
                    }]);

                    AlmacenPermisosPerfilActualizados.push([{ type: "remove", key: Objeto_actualizado.Codigo }]);
                    AlmacenPermisosPerfilActualizados.push([{ type: "insert", data: Objeto_actualizado }]);

                    if (valor) {
                        MarcarOpcionesEnCascadaPadres(Objeto_actualizado.Dependencia, valor, accion);
                    }

                });

            });
        });
    }

    //Desmarcar las opciones del padre
    function DesmarcarOpcionesEnCascadaPadres(opcion, valor, accion) {
        //*********************************************

        AlmacenPermisosPerfil.load().done(function (result) {

            var dataSource = new DevExpress.data.DataSource({
                store: {
                    type: "array",
                    key: "Codigo",
                    data: result
                },
                pageSize: 10000,

            });
            dataSource.filter("Codigo", "=", opcion);

            dataSource.load().done(function (result) {
                result.forEach(function callback(item) {



                    AlmacenPermisosPerfil.load().done(function (result) {

                        var dataSource = new DevExpress.data.DataSource({
                            store: {
                                type: "array",
                                key: "Codigo",
                                data: result
                            },
                            pageSize: 10000,

                        });
                        //dataSource.filter("Codigo", "=", opcion);
                        dataSource.filter(["Dependencia", "=", opcion], ["Activado", "=", true]);

                        dataSource.load().done(function (result) {
                            if (result.length > 0) {
                                return true;
                            } else {
                                //Si no tiene padre, entonces desmarcamos al padre
                                var Objeto_actualizado = RectorarOpcion(item, valor, accion);
                                AlmacenPermisosPerfil.push([{
                                    type: "update",
                                    key: Objeto_actualizado.Codigo,
                                    data: Objeto_actualizado
                                }]);

                                AlmacenPermisosPerfilActualizados.push([{ type: "remove", key: Objeto_actualizado.Codigo }]);
                                AlmacenPermisosPerfilActualizados.push([{ type: "insert", data: Objeto_actualizado }]);
                                //Seguimos validando si el padre, del padre, tiene hijos
                                DesmarcarOpcionesEnCascadaPadres(item.Dependencia, valor, accion);
                            }
                        });
                    });

                });

            });
        });
    }

    function RectorarOpcion(objeto, valor, accion) {
        switch (accion) {
            case 1:
                objeto.Activado = valor;
                break;
            case 2:
                objeto.Editar = valor;
                break;
            case 3:
                objeto.Ingresar = valor;
                break;
            case 4:
                objeto.Eliminar = valor;
                break;
            case 5:
                objeto.Anular = valor;
                break;
            case 6:
                objeto.Imprimir = valor;
                break;
            case 7:
                objeto.Gestion = valor;
                break;
            case 8:
                objeto.Servicios = valor;
                break;
        }
        return objeto;
    }

    $scope.TeclaEnterPermisosPerfilCtrl = function (Perfil) {
        AlmacenPermisosPerfilActualizados.clear();
        PermisosPerfil = [];
        OpcionesPerfil = [];
        ValidacionHP = false;

        PermisosPerfil_Storage = [];
        AlmacenPermisosPerfil = new DevExpress.data.ArrayStore({
            key: "Codigo",
            data: PermisosPerfil_Storage
        });

        ConsultarPermisos(Perfil);
    }


    //Botoón guardar
    $("#BtnGuardarPermisosPerfil").dxButton({
        tabIndex: 1,
        text: "Guardar",
        type: "success",
        validationGroup: ValidarGestionPermisosPerfil,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {

                AlmacenPermisosPerfilActualizados.load().done(function (resultado) {

                    resultado.forEach(function callback(Opcion) {
                        var ObjOpcion = ({
                            Aplicacion: Opcion.Aplicacion,
                            Opcion: Opcion.Codigo,
                            Perfil: txt_hgi_Permisos_Perfil,
                            Activado: Opcion.Activado,
                            Editar: Opcion.Editar,
                            Ingresar: Opcion.Ingresar,
                            Eliminar: Opcion.Eliminar,
                            Anular: Opcion.Anular,
                            Imprimir: Opcion.Imprimir,
                            Gestion: Opcion.Gestion,
                            Servicios: Opcion.Servicios,
                        });

                        OpcionesPerfil.push(ObjOpcion);
                    });

                    SrvPermisosPerfil.GestionarOpciones(txt_hgi_Permisos_Perfil, OpcionesPerfil).then(function (Datos) {

                        LoadSwalBasic('success', 'Notificación', 'Permisos almacenados correctamente.', 'btn btn-success', 'Aceptar');
                        AlmacenPermisosPerfilActualizados.clear();
                        PermisosPerfil = [];
                        OpcionesPerfil = [];
                        ValidacionHP = false;

                        PermisosPerfil_Storage = [];
                        AlmacenPermisosPerfil = new DevExpress.data.ArrayStore({
                            key: "Codigo",
                            data: PermisosPerfil_Storage
                        });
                    });
                });
            }
        },

    });

});


function TeclaEnterPermisosPerfil() {
    console.log(txt_hgi_Permisos_Perfil);
    angular.element('#PermisosPerfilConsultaController').scope().TeclaEnterPermisosPerfilCtrl(txt_hgi_Permisos_Perfil);
}