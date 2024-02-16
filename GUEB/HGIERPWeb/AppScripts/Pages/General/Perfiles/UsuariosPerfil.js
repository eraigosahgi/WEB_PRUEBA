UsuariosPerfil_Storage = [];
AlmacenUsuariosPerfil = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: UsuariosPerfil_Storage
});


var
CodigoUsuariosPerfilGlobal,
Datos_UsuariosPerfil_Perfil_Usuarios;


app.controller('UsuariosPerfilController', function UsuariosPerfilController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvUsuariosPerfil, SrvUsuarios, SrvPerfiles) {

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

            LimpiarUsuariosPerfil();

            Set_Usuario('0');
            Set_Perfil('0');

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
    // Perfil
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Perfil',
        Nombre: 'Perfil',
        urlapi: '/api/Perfiles/ConsultarNew?valida_permiso=false',
        Nombre_Function: "TeclaEnterPerfil();",
        ValidarVacio: true,
        index: 1,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "IdPerfil",
        Campo_Descripcion: "Descripcion",
        Grupo_Validacion: GrupoValidarUsuariosPerfil,
    }).then(function (Datos) {
        $scope.txtUsuariosPerfil_Perfil = Datos;
        setTimeout(function (e) {
            $("#txt_filtro_Perfil").focus();
        }, 100);
    });

    ///////////Campo Perfil para la informaicón de Usuarios ///////
    // Usuario
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Usuario',
        Nombre: 'Usuario',
        urlapi: '/api/Usuarios/ConsultarNew?valida_permiso=false',
        Nombre_Function: "TeclaEnterPerfil();",
        ValidarVacio: true,
        index: 1,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdUsuario",
        Campo_Descripcion: "StrNombre",
        Grupo_Validacion: GrupoValidarUsuariosPerfil,
    }).then(function (Datos) {
        $scope.txtUsuariosPerfil_Usuario = Datos;
        setTimeout(function (e) {
            $("#txt_filtro_Perfil").focus();
        }, 100);
    });

    function LimpiarUsuariosPerfil() {
        UsuariosPerfil_Storage = [];

        AlmacenUsuariosPerfil = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: []
        });


        if (Datos_UsuariosPerfil_Perfil_Usuarios == "Usuario") {

            SrvUsuarios.Obtener().then(function (data) {
                txtUsuariosPerfil_Usuario = data.Datos.StrNombre;

                if (txtUsuariosPerfil_Usuario == undefined) {
                    $("#gridUsuariosPerfil").dxDataGrid({ disabled: true });
                }
            });

            //Cargar Grid por Usuarios
            $("#gridUsuariosPerfil").dxDataGrid({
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
                                ObtenerUsuariosPerfil(txt_hgi_Usuario);
                            }
                        }
                    })
                },

                columns: [

                 {
                     caption: "Perfil",
                     dataField: "Perfil",
                     dataType: "string",

                 }, {
                     caption: "Activado",
                     dataField: "Activado",
                     dataType: "int"

                 }]
            });


        } else {

            SrvPerfiles.Obtener().then(function (data) {
                txtUsuariosPerfil_Perfil = data.Datos.Descripcion;

                if (txtUsuariosPerfil_Perfil == undefined) {
                    $("#gridUsuariosPerfil").dxDataGrid({ disabled: true });
                }
            });

            //Cargar Grid por Perfil
            $("#gridUsuariosPerfil").dxDataGrid({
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


    }


    var lista_usuarios = [];

    var lista_perfil = [];

    SrvPerfiles.ObtenerSinPermiso().then(function (perfiles) {

        lista_perfil = perfiles;
        LimpiarUsuariosPerfil(true);

    });

    SrvUsuarios.ObtenerSinPermiso().then(function (usuarios) {

        lista_usuarios = usuarios;
        LimpiarUsuariosPerfil(true);

    });

    function ObtenerUsuariosPerfil(codigo) {
        UsuariosPerfil_Storage = [];


        if (Datos_UsuariosPerfil_Perfil_Usuarios == "Usuario") {

            //Obtiene la información buscando por el usuario

            SrvUsuariosPerfil.ObtenerUsuario(txt_hgi_Usuario).then(function (response) {

                //AlmacenUsuariosPerfil = new DevExpress.data.ArrayStore({
                //    key: "IdSeguridad",
                //    data: response
                //});
                if (txt_hgi_Usuario == undefined || txt_hgi_Usuario == 0) {
                    $("#gridUsuariosPerfil").dxDataGrid({ disabled: true });
                } else {
                    $("#gridUsuariosPerfil").dxDataGrid({ disabled: false });
                }

                //Cargar Grid UsuariosPerfil
                $("#gridUsuariosPerfil").dxDataGrid({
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


                        if (e.data.Activado == undefined) {

                            e.data.Activado = 1
                        }

                        {

                            var ObjUsuariosPerfil = ({

                                Usuario: txt_hgi_Usuario,
                                Perfil: e.data.Perfil,
                                Activado: e.data.Activado,
                                IdSeguridad: e.data.IdSeguridad

                            });

                            SrvUsuariosPerfil.GuardarPerfil(ObjUsuariosPerfil).then(function (data) {

                                ObtenerUsuariosPerfil(codigo);

                                var nuevoUsuariosPerfil = [
                            {

                                Usuario: txt_hgi_Usuario,
                                Perfil: e.data.Perfil,
                                Activado: e.data.Activado,
                                IdSeguridad: e.data.IdSeguridad


                            }];
                                LoadSwalBasic('success', 'Notificación', 'Perfil almacenado correctamente.', 'btn btn-success', 'Aceptar');

                            });

                        }


                    },

                    //Actualizar
                    onRowUpdating: function (e) {

                        if (e.newData.Activado == true || e.newData.Activado == undefined) {
                            e.newData.Activado = 1;
                        } else {
                            e.newData.Activado = 0;
                        }

                        var ObjUsuariosPerfilActualizar = ({

                            Usuario: txt_hgi_Usuario,
                            Perfil: (e.newData.Perfil == undefined) ? e.oldData.Perfil : e.newData.Perfil,
                            Activado: (e.newData.Activado == undefined) ? e.oldData.Activado : e.newData.Activado,
                            IdSeguridad: (e.newData.IdSeguridad == undefined) ? e.oldData.IdSeguridad : e.newData.IdSeguridad,

                        })


                        SrvUsuariosPerfil.Editar(e.key, ObjUsuariosPerfilActualizar).then(function (data) {

                            var UsuariosPerfilActualizado =

                                   {
                                       Usuario: txt_hgi_Usuario,
                                       Perfil: e.newData.Perfil,
                                       Activado: e.newData.Activado,
                                       IdSeguridad: e.newData.IdSeguridad,

                                   }
                        })
                        LoadSwalBasic('success', 'Notificación', 'Perfil actualizado correctamente.', 'btn btn-success', 'Aceptar');

                    },

                    //Eliminar
                    onRowRemoved: function (e) {
                        SrvUsuariosPerfil.Eliminar(e.data.IdSeguridad).then(function (Data) {
                            AlmacenUsuariosPerfil.push([{
                                type: "remove",
                                key: Data.IdSeguridad

                            }]);
                            LoadSwalBasic('success', 'Notificación', 'Perfil eliminado correctamente.', 'btn btn-success', 'Aceptar');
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

                            dataField: 'Perfil',
                            caption: 'Perfil',
                            dataType: 'string',
                            validationRules: [{ type: "required", message: 'Es obligatorio seleccionar el perfil.', }],
                            lookup: {
                                dataSource: lista_perfil,
                                valueExpr: "Codigo",
                                displayExpr: "Descripcion"
                            },


                        }, {

                            caption: "Activado",
                            dataField: "Activado",
                            dataType: "boolean",
                            width: "20%",
                            value: 1

                        }]
                });

            });


        } else {

            //Obtiene la información buscando por el perfil
            SrvUsuariosPerfil.ObtenerPerfil(txt_hgi_Perfil).then(function (response) {

                //AlmacenUsuariosPerfil = new DevExpress.data.ArrayStore({
                //    key: "IdSeguridad",
                //    data: response
                //});

                if (txt_hgi_Perfil == undefined || txt_hgi_Perfil == 0) {
                    $("#gridUsuariosPerfil").dxDataGrid({ disabled: true });
                } else {
                    $("#gridUsuariosPerfil").dxDataGrid({ disabled: false });
                }

                //Cargar Grid UsuariosPerfil
                $("#gridUsuariosPerfil").dxDataGrid({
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

                        if (e.data.Activado == undefined) {

                            e.data.Activado = 1
                        }

                        var ObjUsuariosPerfil = ({

                            Perfil: txt_hgi_Perfil,
                            Usuario: e.data.Usuario,
                            Activado: e.data.Activado,
                            IdSeguridad: e.data.IdSeguridad

                        });

                        SrvUsuariosPerfil.Guardar(ObjUsuariosPerfil).then(function (data) {
                            //$("#gridUsuariosPerfil").dxDataGrid("instance").refresh();
                            ObtenerUsuariosPerfil(codigo);

                            var nuevoUsuariosPerfil = [{
                                Perfil: txt_hgi_Perfil,
                                Usuario: e.data.Usuario,
                                Activado: e.data.Activado,
                                IdSeguridad: e.data.IdSeguridad
                            }];

                            LoadSwalBasic('success', 'Notificación', 'Usuario almacenado correctamente.', 'btn btn-success', 'Aceptar');

                        });

                    },

                    //Actualizar
                    onRowUpdating: function (e) {

                        if (e.newData.Activado == true || e.newData.Activado == undefined) {
                            e.newData.Activado = 1;
                        } else {
                            e.newData.Activado = 0;
                        }

                        var ObjUsuariosPerfilActualizar = ({

                            Perfil: txt_hgi_Perfil,
                            Usuario: (e.newData.Usuario == undefined) ? e.oldData.Usuario : e.newData.Usuario,
                            Activado: (e.newData.Activado == undefined) ? e.oldData.Activado : e.newData.Activado,
                            IdSeguridad: (e.newData.IdSeguridad == undefined) ? e.oldData.IdSeguridad : e.newData.IdSeguridad,

                        })

                        SrvUsuariosPerfil.Editar(e.key, ObjUsuariosPerfilActualizar).then(function (data) {

                            var UsuariosPerfilActualizado =

                                   {
                                       Perfil: e.newData.Perfil,
                                       Usuario: e.newData.Usuario,
                                       Activado: e.newData.Activado,
                                       IdSeguridad: e.newData.IdSeguridad,
                                   }
                        })
                        LoadSwalBasic('success', 'Notificación', 'Usuario actualizado correctamente.', 'btn btn-success', 'Aceptar');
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


                            dataField: 'Usuario',
                            caption: 'Usuario',
                            dataType: 'string',
                            validationRules: [{ type: "required", message: 'Es obligatorio seleccionar el usuario.', }],
                            lookup: {
                                dataSource: lista_usuarios,
                                valueExpr: "Codigo",
                                displayExpr: "Descripcion"
                            },


                        }, {

                            caption: "Activado",
                            dataField: "Activado",
                            dataType: "boolean",
                            width: "20%",
                            value: 1

                        }]
                });

            });

        }


    }


    $scope.TeclaEnterPerfilCTRL = function (valor) {
        ObtenerUsuariosPerfil(valor);
    }

});


//Tecla Enter Perfil
function TeclaEnterPerfil() {

    angular.element('#UsuariosPerfilController').scope().TeclaEnterPerfilCTRL(txt_hgi_Perfil);
}

var perfil_usuario = ["Perfil", "Usuario"];