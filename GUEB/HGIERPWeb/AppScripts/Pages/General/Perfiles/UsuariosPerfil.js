UsuariosPerfil_Storage = [];
AlmacenUsuariosPerfil = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: UsuariosPerfil_Storage
});


var
CodigoUsuariosPerfilGlobal,
Datos_UsuariosPerfil_Perfil_Usuarios;


app.controller('UsuariosPerfilController', function UsuariosPerfilController($scope, $rootScope, $location, SrvComboTabla, SrvUsuariosPerfil, SrvUsuarios, SrvPerfiles) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Usuarios X Perfil");
    $('#lblRutaPagina').text("UsuariosPerfil");

    var GrupoValidarUsuariosPerfil = "ValidarGestionUsuariosPerfil";
    $("#summary_UsuariosPerfil").dxValidationSummary(
	{
	    validationGroup: GrupoValidarUsuariosPerfil
	});



    $("#PnlPerfiles_Usuario").hide();


    $("#txtUsuariosPerfil_Perfil_Usuario").dxRadioGroup({
        items: perfil_usuario,
        value: perfil_usuario[0],
        layout: "horizontal",
        tabIndex: 0,
        onValueChanged: function (data) {
            Datos_UsuariosPerfil_Perfil_Usuarios = data.value;


            if (data.value == "Perfil") {

                $("#PnlPerfiles_Perfil").show();

                $("#PnlPerfiles_Usuario").hide();

            }

            if (data.value == "Usuario") {

                $("#PnlPerfiles_Perfil").hide();

                $("#PnlPerfiles_Usuario").show();

            }

        }
    });


    ////////////Campo Perfil para la informaicón de Perfiles ///////

    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Perfil',
        Nombre: 'Perfil',
        urlapi: '/api/Perfiles/Consultar?valida_permiso=false',
        Nombre_Function: "TeclaEnterPerfil();",
        ValidarVacio: true,
        index: 1,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarUsuariosPerfil,
    }).then(function (Datos) {
        $scope.txtUsuariosPerfil_Perfil = Datos;
        setTimeout(function (e) {
            $("#txt_filtro_Perfil").focus();
        }, 100);
    });


    ///////////Campo Perfil para la informaicón de Usuarios ///////
    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Usuario',
        Nombre: 'Usuario',
        urlapi: '/api/Usuarios/Consultar?valida_permiso=false',
        Nombre_Function: "TeclaEnterPerfil();",
        ValidarVacio: true,
        index: 1,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarUsuariosPerfil,
    }).then(function (Datos) {
        $scope.txtUsuariosPerfil_Perfil_Usuario = Datos;
        setTimeout(function (e) {
            $("#txt_filtro_Perfil").focus();
        }, 100);
    });




    //$("#BtnGuardar_Usuario_Perfil").dxButton({
    //    text: "Guardar",
    //    icon: "save",
    //    type: "default",
    //    onClick: function e (){

    //        SrvUsuariosPerfil.ObtenerUsuario(txt_hgi_Perfil);

    //    }
    //});



    //Grid de Usuarios
    LimpiarUsuariosPerfil(true);

    function LimpiarUsuariosPerfil() {
        UsuariosPerfil_Storage = [];

        AlmacenUsuariosPerfil = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: []
        });


        //Cargar Grid UsuariosPerfil
        $("#gridUsuarios").dxDataGrid({
            dataSource: {
                store: AlmacenUsuariosPerfil,
                reshapeOnPush: true
            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({

                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            ObtenerUsuariosPerfil(txt_hgi_Perfil);
                        }
                    }
                })
            },

            columns: [

             {
                 caption: "Usuario",
                 dataField: "Usuario",
                 dataType: "string",

             }, {
                 caption: "Activado",
                 dataField: "Activado",
                 dataType: "int"

             }]
        });

    }

    //var lista_usuarios = [];
    //Tecla Enter Perfil    


    function ObtenerUsuariosPerfil(codigo) {
        UsuariosPerfil_Storage = [];

        if (Datos_UsuariosPerfil_Perfil_Usuarios == "Usuario") {

            SrvUsuariosPerfil.ObtenerUsuario(txt_hgi_Usuario).then(function (response) {

                //SrvUsuarios.Obtener().then(function (usuarios) {

                //    lista_usuarios = usuarios;

                //});

                //AlmacenUsuariosPerfil = new DevExpress.data.ArrayStore({
                //    key: "IdSeguridad",
                //    data: response
                //});

                //Cargar Grid UsuariosPerfil
                $("#gridUsuarios").dxDataGrid({
                    dataSource: response,
                    editing: {
                        mode: "row",
                        allowUpdating: true,
                        allowAdding: true,
                        allowDeleting: true,
                        useIcons: true,
                        "texts": {
                            addRow: "Agregar una fila",
                            cancelAllChanges: "Descartar cambios",
                            cancelRowChanges: "Cancelar",
                            confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
                            deleteRow: "Eliminar",
                            editRow: "Editar",
                            saveAllChanges: "Salvar cambios",
                            saveRowChanges: "Salvar",
                            undeleteRow: "Recuperar",
                            validationCancelChanges: "Cancelar cambios"

                        },

                    },
                    "export": {
                        enabled: true,
                        fileName: "Usuarios X Perfil",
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

                    // Insertar
                    onRowInserting: function (e) {

                        console.log("Insertando " + e.data.Perfil);

                        if (Datos_UsuariosPerfil_Perfil_Usuarios == "Perfil" || Datos_UsuariosPerfil_Perfil_Usuarios == undefined) {

                            var ObjUsuariosPerfil = ({

                                Perfil: txt_hgi_Perfil,
                                Usuario: e.data.Usuario,
                                Activado: e.data.Activado,


                            });

                            SrvUsuariosPerfil.Guardar(ObjUsuariosPerfil).then(function (data) {

                                var nuevoUsuariosPerfil = [
                            {

                                Perfil: txt_hgi_Perfil,
                                Usuario: e.data.Usuario,
                                Activado: e.data.Activado,
                                IdSeguridad: e.data.IdSeguridad


                            }];
                                LoadSwalBasic('success', 'Notificación', 'Usuario almacenado correctamente.', 'btn btn-success', 'Aceptar');

                            });


                        } else if (Datos_UsuariosPerfil_Perfil_Usuarios == "Usuario") {


                            var ObjUsuariosPerfil = ({

                                Perfil: txt_hgi_Usuario,
                                Usuario: e.data.Usuario,
                                Activado: e.data.Activado,


                            });

                            SrvUsuariosPerfil.Guardar(ObjUsuariosPerfil).then(function (data) {

                                var nuevoUsuariosPerfil = [
                            {

                                Perfil: txt_hgi_Usuario,
                                Usuario: e.data.Usuario,
                                Activado: e.data.Activado,
                                IdSeguridad: e.data.IdSeguridad


                            }];
                                LoadSwalBasic('success', 'Notificación', 'Usuario almacenado correctamente.', 'btn btn-success', 'Aceptar');

                            });

                        }


                    },

                    //Actualizar
                    onRowUpdating: function (e) {
                        console.log("Actualizando " + e.newData.Perfil);


                        if (Datos_UsuariosPerfil_Perfil_Usuarios == "Perfil" || Datos_UsuariosPerfil_Perfil_Usuarios == undefined) {

                            var ObjUsuariosPerfilActualizar = ({


                                Perfil: txt_hgi_Perfil,
                                Usuario: (e.newData.Usuario == undefined) ? e.oldData.Usuario : e.newData.Usuario,
                                Activado: (e.newData.Activado == undefined) ? e.oldData.Activado : e.newData.Activado,
                                IdSeguridad: (e.newData.IdSeguridad == undefined) ? e.oldData.IdSeguridad : e.newData.IdSeguridad,

                            })


                            SrvUsuariosPerfil.Editar(ObjUsuariosPerfilActualizar).then(function (data) {

                                var UsuariosPerfilActualizado =

                                       {
                                           Perfil: e.newData.Perfil,
                                           Usuario: e.newData.Usuario,
                                           Activado: e.newData.Activado,
                                           IdSeguridad: e.newData.IdSeguridad,
                                       }
                            })
                            LoadSwalBasic('success', 'Notificación', 'Usuario actualizado correctamente.', 'btn btn-success', 'Aceptar');

                        } else {

                            var ObjUsuariosPerfilActualizar = ({


                                Perfil: txt_hgi_Usuario,
                                Usuario: (e.newData.Usuario == undefined) ? e.oldData.Usuario : e.newData.Usuario,
                                Activado: (e.newData.Activado == undefined) ? e.oldData.Activado : e.newData.Activado,
                                IdSeguridad: (e.newData.IdSeguridad == undefined) ? e.oldData.IdSeguridad : e.newData.IdSeguridad,

                            })


                            SrvUsuariosPerfil.Editar(ObjUsuariosPerfilActualizar).then(function (data) {

                                var UsuariosPerfilActualizado =

                                       {
                                           Perfil: e.newData.Perfil,
                                           Usuario: e.newData.Usuario,
                                           Activado: e.newData.Activado,
                                           IdSeguridad: e.newData.IdSeguridad,
                                       }
                            })
                            LoadSwalBasic('success', 'Notificación', 'Usuario actualizado correctamente.', 'btn btn-success', 'Aceptar');



                        }

                    },

                    //Eliminar
                    onRowRemoved: function (e) {
                        SrvUsuariosPerfil.Eliminar(e.data.IdSeguridad).then(function (Data) {
                            AlmacenUsuariosPerfil.push([{
                                type: "remove",
                                key: Data.IdSeguridad

                            }]);
                            LoadSwalBasic('success', 'Notificación', 'Usuario eliminado correctamente.', 'btn btn-success', 'Aceptar');
                        })

                    },

                    onToolbarPreparing: function (e) {
                        var dataGrid = e.component;

                        e.toolbarOptions.items.unshift({

                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "refresh", elementAttr: { title: "Actualizar" },
                                onClick: function () {
                                    ObtenerUsuariosPerfil(codigo);
                                }
                            }
                        })
                    },

                    columns: [

                        {

                            //caption: "Usuario",
                            //dataField: "Usuario",
                            //dataType: "string",
                            //validationRules: [{ type: "required", message: 'Es requerido seleccionar el usuario.', }],
                            //lookup: {
                            //    dataSource: lista_usuarios,
                            //    valueExpr: "StrIdUsuario",
                            //    displayExpr: "StrNombre"
                            //}


                            dataField: 'Usuario',
                            caption: 'Usuario',
                            dataType: 'string',
                            //lookup: {
                            //    dataSource: lista_usuarios,
                            //    valueExpr: "StrIdUsuario",
                            //    displayExpr: "StrIdUsuario"
                            //},


                        }, {

                            caption: "Activado",
                            dataField: "Activado",
                            width: "20%",
                            text: 1,

                        }]
                });

            });


        } else {

            SrvUsuariosPerfil.ObtenerUsuario(txt_hgi_Perfil).then(function (response) {

                //SrvUsuarios.Obtener().then(function (usuarios) {

                //    lista_usuarios = usuarios;

                //});

                //AlmacenUsuariosPerfil = new DevExpress.data.ArrayStore({
                //    key: "IdSeguridad",
                //    data: response
                //});

                //Cargar Grid UsuariosPerfil
                $("#gridUsuarios").dxDataGrid({
                    dataSource: response,
                    editing: {
                        mode: "row",
                        allowUpdating: true,
                        allowAdding: true,
                        allowDeleting: true,
                        useIcons: true,
                        "texts": {
                            addRow: "Agregar una fila",
                            cancelAllChanges: "Descartar cambios",
                            cancelRowChanges: "Cancelar",
                            confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
                            deleteRow: "Eliminar",
                            editRow: "Editar",
                            saveAllChanges: "Salvar cambios",
                            saveRowChanges: "Salvar",
                            undeleteRow: "Recuperar",
                            validationCancelChanges: "Cancelar cambios"

                        },

                    },
                    "export": {
                        enabled: true,
                        fileName: "Usuarios X Perfil",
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

                    // Insertar
                    onRowInserting: function (e) {

                        console.log("Insertando " + e.data.Perfil);

                        if (Datos_UsuariosPerfil_Perfil_Usuarios == "Perfil" || Datos_UsuariosPerfil_Perfil_Usuarios == undefined) {

                            var ObjUsuariosPerfil = ({

                                Perfil: txt_hgi_Perfil,
                                Usuario: e.data.Usuario,
                                Activado: e.data.Activado,


                            });

                            SrvUsuariosPerfil.Guardar(ObjUsuariosPerfil).then(function (data) {

                                var nuevoUsuariosPerfil = [
                            {

                                Perfil: txt_hgi_Perfil,
                                Usuario: e.data.Usuario,
                                Activado: e.data.Activado,
                                IdSeguridad: e.data.IdSeguridad


                            }];
                                LoadSwalBasic('success', 'Notificación', 'Usuario almacenado correctamente.', 'btn btn-success', 'Aceptar');

                            });


                        } else if (Datos_UsuariosPerfil_Perfil_Usuarios == "Usuario") {


                            var ObjUsuariosPerfil = ({

                                Perfil: txt_hgi_Usuario,
                                Usuario: e.data.Usuario,
                                Activado: e.data.Activado,


                            });

                            SrvUsuariosPerfil.Guardar(ObjUsuariosPerfil).then(function (data) {

                                var nuevoUsuariosPerfil = [
                            {

                                Perfil: txt_hgi_Usuario,
                                Usuario: e.data.Usuario,
                                Activado: e.data.Activado,
                                IdSeguridad: e.data.IdSeguridad


                            }];
                                LoadSwalBasic('success', 'Notificación', 'Usuario almacenado correctamente.', 'btn btn-success', 'Aceptar');

                            });

                        }


                    },

                    //Actualizar
                    onRowUpdating: function (e) {
                        console.log("Actualizando " + e.newData.Perfil);


                        if (Datos_UsuariosPerfil_Perfil_Usuarios == "Perfil" || Datos_UsuariosPerfil_Perfil_Usuarios == undefined) {

                            var ObjUsuariosPerfilActualizar = ({


                                Perfil: txt_hgi_Perfil,
                                Usuario: (e.newData.Usuario == undefined) ? e.oldData.Usuario : e.newData.Usuario,
                                Activado: (e.newData.Activado == undefined) ? e.oldData.Activado : e.newData.Activado,
                                IdSeguridad: (e.newData.IdSeguridad == undefined) ? e.oldData.IdSeguridad : e.newData.IdSeguridad,

                            })


                            SrvUsuariosPerfil.Editar(ObjUsuariosPerfilActualizar).then(function (data) {

                                var UsuariosPerfilActualizado =

                                       {
                                           Perfil: e.newData.Perfil,
                                           Usuario: e.newData.Usuario,
                                           Activado: e.newData.Activado,
                                           IdSeguridad: e.newData.IdSeguridad,
                                       }
                            })
                            LoadSwalBasic('success', 'Notificación', 'Usuario actualizado correctamente.', 'btn btn-success', 'Aceptar');

                        } else {

                            var ObjUsuariosPerfilActualizar = ({


                                Perfil: txt_hgi_Usuario,
                                Usuario: (e.newData.Usuario == undefined) ? e.oldData.Usuario : e.newData.Usuario,
                                Activado: (e.newData.Activado == undefined) ? e.oldData.Activado : e.newData.Activado,
                                IdSeguridad: (e.newData.IdSeguridad == undefined) ? e.oldData.IdSeguridad : e.newData.IdSeguridad,

                            })


                            SrvUsuariosPerfil.Editar(ObjUsuariosPerfilActualizar).then(function (data) {

                                var UsuariosPerfilActualizado =

                                       {
                                           Perfil: e.newData.Perfil,
                                           Usuario: e.newData.Usuario,
                                           Activado: e.newData.Activado,
                                           IdSeguridad: e.newData.IdSeguridad,
                                       }
                            })
                            LoadSwalBasic('success', 'Notificación', 'Usuario actualizado correctamente.', 'btn btn-success', 'Aceptar');



                        }

                    },

                    //Eliminar
                    onRowRemoved: function (e) {
                        SrvUsuariosPerfil.Eliminar(e.data.IdSeguridad).then(function (Data) {
                            AlmacenUsuariosPerfil.push([{
                                type: "remove",
                                key: Data.IdSeguridad

                            }]);
                            LoadSwalBasic('success', 'Notificación', 'Usuario eliminado correctamente.', 'btn btn-success', 'Aceptar');
                        })

                    },

                    onToolbarPreparing: function (e) {
                        var dataGrid = e.component;

                        e.toolbarOptions.items.unshift({

                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "refresh", elementAttr: { title: "Actualizar" },
                                onClick: function () {
                                    ObtenerUsuariosPerfil(codigo);
                                }
                            }
                        })
                    },

                    columns: [

                        {

                            //caption: "Usuario",
                            //dataField: "Usuario",
                            //dataType: "string",
                            //validationRules: [{ type: "required", message: 'Es requerido seleccionar el usuario.', }],
                            //lookup: {
                            //    dataSource: lista_usuarios,
                            //    valueExpr: "StrIdUsuario",
                            //    displayExpr: "StrNombre"
                            //}


                            dataField: 'Usuario',
                            caption: 'Usuario',
                            dataType: 'string',
                            //lookup: {
                            //    dataSource: lista_usuarios,
                            //    valueExpr: "StrIdUsuario",
                            //    displayExpr: "StrIdUsuario"
                            //},


                        }, {

                            caption: "Activado",
                            dataField: "Activado",
                            width: "20%",
                            text: 1,

                        }]
                });

            });
        }




        $scope.TeclaEnterPerfilCTRL = function () {
            //Obtener la información de la grid Usuarios.


        }
    }

});


//Tecla Enter Perfil
function TeclaEnterPerfil() {

    angular.element('#UsuariosPerfilController').scope().TeclaEnterPerfilCTRL(txt_hgi_Perfil);

}

var perfil_usuario = ["Perfil", "Usuario"];