UsuariosPerfil_Storage = [];
AlmacenUsuariosPerfil = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: UsuariosPerfil_Storage
});


var
CodigoUsuariosPerfilGlobal,
Datos_UsuariosPerfil_Perfil_Usuarios,
Datos_UsuariosPerfil_Perfil,
Datos_UsuariosPerfil_Usuario;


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

            $("#txtUsuariosPerfil_Perfil").dxLookup({ value: "" });
            $("#txtUsuariosPerfil_Usuario").dxLookup({ value: "" });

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


    // Perfil
    CargarListaLookup("/api/Perfiles/ConsultarNew?valida_permiso=false", "txtUsuariosPerfil_Perfil", "", "IdPerfil", "Descripcion", 1);
    $("#txtUsuariosPerfil_Perfil").dxLookup({
        label: "Perfil",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_UsuariosPerfil_Perfil = e.value;

            if (Datos_UsuariosPerfil_Perfil == '' || Datos_UsuariosPerfil_Perfil == null) {
                LimpiarUsuariosPerfil();
            } else {
                ObtenerUsuariosPerfil(Datos_UsuariosPerfil_Perfil);
            }
        },
    });

    // Usuario
    CargarListaLookup("/api/Usuarios/ConsultarNew?valida_permiso=false", "txtUsuariosPerfil_Usuario", "", "StrIdUsuario", "StrNombre", 1);
    $("#txtUsuariosPerfil_Usuario").dxLookup({
        label: "Usuario",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_UsuariosPerfil_Usuario = e.value;

            if (Datos_UsuariosPerfil_Usuario == '' || Datos_UsuariosPerfil_Usuario == null) {
                LimpiarUsuariosPerfil();
            } else {
                ObtenerUsuariosPerfil(Datos_UsuariosPerfil_Usuario);
            }
        },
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
                                ObtenerUsuariosPerfil(Datos_UsuariosPerfil_Usuario);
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
                                ObtenerUsuariosPerfil(Datos_UsuariosPerfil_Perfil);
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

            SrvUsuariosPerfil.ObtenerUsuario(Datos_UsuariosPerfil_Usuario).then(function (response) {

                //AlmacenUsuariosPerfil = new DevExpress.data.ArrayStore({
                //    key: "IdSeguridad",
                //    data: response
                //});
                if (Datos_UsuariosPerfil_Usuario == undefined || Datos_UsuariosPerfil_Usuario == 0) {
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

                                Usuario: Datos_UsuariosPerfil_Usuario,
                                Perfil: e.data.Perfil,
                                Activado: e.data.Activado,
                                IdSeguridad: e.data.IdSeguridad

                            });

                            var dataSource = $("#gridUsuariosPerfil").dxDataGrid("instance").option("dataSource");

                            var existe_perfil = dataSource.some(function (perfil) {
                                return perfil.Perfil === e.data.Perfil;
                            });

                            if (!existe_perfil) {

                                SrvUsuariosPerfil.GuardarPerfil(ObjUsuariosPerfil).then(function (data) {

                                    ObtenerUsuariosPerfil(codigo);

                                    var nuevoUsuariosPerfil = [{
                                        Usuario: Datos_UsuariosPerfil_Usuario,
                                        Perfil: e.data.Perfil,
                                        Activado: e.data.Activado,
                                        IdSeguridad: e.data.IdSeguridad
                                    }];

                                    LoadSwalBasic('success', 'Notificación', 'Perfil almacenado correctamente.', 'btn btn-success', 'Aceptar');

                                });
                            } else {
                                e.cancel = true;
                                LoadSwalBasic('warning', 'Notificación', 'El perfil ya se encuentra asociado a este usuario.', 'btn btn-warning', 'Aceptar');
                                return;
                            }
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

                            Usuario: Datos_UsuariosPerfil_Usuario,
                            Perfil: (e.newData.Perfil == undefined) ? e.oldData.Perfil : e.newData.Perfil,
                            Activado: (e.newData.Activado == undefined) ? e.oldData.Activado : e.newData.Activado,
                            IdSeguridad: (e.newData.IdSeguridad == undefined) ? e.oldData.IdSeguridad : e.newData.IdSeguridad,

                        })

                        var dataSource = $("#gridUsuariosPerfil").dxDataGrid("instance").option("dataSource");

                        var existe_perfil = dataSource.some(function (perfil) {
                            return perfil.Perfil === e.newData.Perfil;
                        });

                        if (!existe_perfil) {

                            SrvUsuariosPerfil.Editar(e.key, ObjUsuariosPerfilActualizar).then(function (data) {

                                var UsuariosPerfilActualizado = {
                                    Usuario: Datos_UsuariosPerfil_Usuario,
                                    Perfil: e.newData.Perfil,
                                    Activado: e.newData.Activado,
                                    IdSeguridad: e.newData.IdSeguridad,
                                }

                                LoadSwalBasic('success', 'Notificación', 'Perfil actualizado correctamente.', 'btn btn-success', 'Aceptar');
                            })
                        } else {
                            e.cancel = true;
                            LoadSwalBasic('warning', 'Notificación', 'El perfil ya se encuentra asociado a este usuario.', 'btn btn-warning', 'Aceptar');
                            return;
                        }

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
                                displayExpr: function (item) {
                                    return item.Codigo + ' - ' + item.Descripcion;
                                },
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
            SrvUsuariosPerfil.ObtenerPerfil(Datos_UsuariosPerfil_Perfil).then(function (response) {

                //AlmacenUsuariosPerfil = new DevExpress.data.ArrayStore({
                //    key: "IdSeguridad",
                //    data: response
                //});

                if (Datos_UsuariosPerfil_Perfil == undefined || Datos_UsuariosPerfil_Perfil == 0) {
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

                            Perfil: Datos_UsuariosPerfil_Perfil,
                            Usuario: e.data.Usuario,
                            Activado: e.data.Activado,
                            IdSeguridad: e.data.IdSeguridad

                        });

                        var dataSource = $("#gridUsuariosPerfil").dxDataGrid("instance").option("dataSource");

                        var existe_usuario = dataSource.some(function (usuario) {
                            return usuario.Usuario === e.data.Usuario;
                        });

                        if (!existe_usuario) {
                            SrvUsuariosPerfil.Guardar(ObjUsuariosPerfil).then(function (data) {
                                //$("#gridUsuariosPerfil").dxDataGrid("instance").refresh();
                                ObtenerUsuariosPerfil(codigo);

                                var nuevoUsuariosPerfil = [{
                                    Perfil: Datos_UsuariosPerfil_Perfil,
                                    Usuario: e.data.Usuario,
                                    Activado: e.data.Activado,
                                    IdSeguridad: e.data.IdSeguridad
                                }];

                                LoadSwalBasic('success', 'Notificación', 'Usuario almacenado correctamente.', 'btn btn-success', 'Aceptar');

                            });
                        } else {
                            e.cancel = true;
                            LoadSwalBasic('warning', 'Notificación', 'El usuario ya se encuentra asociado a este perfil.', 'btn btn-warning', 'Aceptar');
                            return;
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

                            Perfil: Datos_UsuariosPerfil_Perfil,
                            Usuario: (e.newData.Usuario == undefined) ? e.oldData.Usuario : e.newData.Usuario,
                            Activado: (e.newData.Activado == undefined) ? e.oldData.Activado : e.newData.Activado,
                            IdSeguridad: (e.newData.IdSeguridad == undefined) ? e.oldData.IdSeguridad : e.newData.IdSeguridad,

                        })

                        var dataSource = $("#gridUsuariosPerfil").dxDataGrid("instance").option("dataSource");

                        var existe_usuario = dataSource.some(function (usuario) {
                            return usuario.Usuario === e.newData.Usuario;
                        });

                        if (!existe_usuario) {
                            SrvUsuariosPerfil.Editar(e.key, ObjUsuariosPerfilActualizar).then(function (data) {

                                var UsuariosPerfilActualizado =
                                       {
                                           Perfil: e.newData.Perfil,
                                           Usuario: e.newData.Usuario,
                                           Activado: e.newData.Activado,
                                           IdSeguridad: e.newData.IdSeguridad,
                                       }

                                LoadSwalBasic('success', 'Notificación', 'Usuario actualizado correctamente.', 'btn btn-success', 'Aceptar');
                            })
                        } else {
                            e.cancel = true;
                            LoadSwalBasic('warning', 'Notificación', 'El usuario ya se encuentra asociado a este perfil.', 'btn btn-warning', 'Aceptar');
                            return;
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
                            dataField: 'Usuario',
                            caption: 'Usuario',
                            dataType: 'string',
                            validationRules: [{ type: "required", message: 'Es obligatorio seleccionar el usuario.', }],
                            lookup: {
                                dataSource: lista_usuarios,
                                valueExpr: "Codigo",
                                displayExpr: function (item) {
                                    return item.Codigo + ' - ' + item.Descripcion;
                                },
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
});

var perfil_usuario = ["Perfil", "Usuario"];