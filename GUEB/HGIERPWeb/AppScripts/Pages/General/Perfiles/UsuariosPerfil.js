UsuariosPerfil_Storage = [];
AlmacenUsuariosPerfil = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: UsuariosPerfil_Storage
});


var CodigoUsuariosPerfilGlobal;

var

Datos_UsuariosPerfil_Perfil_Usuarios;


app.controller('UsuariosPerfilController', function UsuariosPerfilController($scope, $rootScope, $location, SrvComboTabla, SrvUsuariosPerfil) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Usuarios X Perfil");
    $('#lblRutaPagina').text("UsuariosPerfil");

    var GrupoValidarUsuariosPerfil = "ValidarGestionUsuariosPerfil";
    $("#summary_UsuariosPerfil").dxValidationSummary(
	{
	    validationGroup: GrupoValidarUsuariosPerfil
	});


    $("#txtUsuariosPerfil_Perfil_Usuario").dxRadioGroup({
        tabIndex: 0,
        items: perfil_usuario,
        layout: "horizontal",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_UsuariosPerfil_Perfil_Usuarios = data.value;

        }, onContentReady: function (e) {
            $('#txtUsuariosPerfil_Perfil_Usuario').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    setTimeout(function (e) {
                        $("#txt_filtro_Perfil").focus();
                    }, 300);

                }
            })
        }
    }).dxValidator({
        validationGroup: GrupoValidarUsuariosPerfil,
        validationRules: [{
            type: "required",
            message: "Es obligatorio."

        }]
    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Perfil',
        Nombre: 'Perfil',
        urlapi: 'api/Perfiles/Consultar?valida_permiso=false',
        Nombre_Function: "TeclaEnter_Perfil();",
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



    $("#BtnGuardar_Usuario_Perfil").dxButton({
        text: "Guardar",
        icon: "save",
        type: "default",
    });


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
                 dataType: "string"

             }, {
                 caption: "Activado",
                 dataField: "Activado",
                 dataType: "int"

             }]
        });

    }

    //Obtener la información de la grid Usuarios.

    function ObtenerUsuariosPerfil(txt_hgi_Perfil) {
        UsuariosPerfil_Storage = [];

        SrvUsuariosPerfil.ObtenerUsuario(txt_hgi_Perfil).then(function (response) {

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

                    var ObjUsuariosPerfil = ({


                        Perfil: txt_hgi_Perfil,
                        Usuario: e.data.Usuario,
                        Activado: e.data.Activado


                    });

                    SrvUsuariosPerfil.Guardar(ObjUsuariosPerfil).then(function (data) {

                        var nuevoUsuariosPerfil = [
                    {

                        Perfil: txt_hgi_Perfil,
                        Usuario: e.data.Usuario,
                        Activado: e.data.Activado,
                        IdSeguridad: e.data.IdSeguridad


                    }];
                        LoadSwalBasic('success', 'Notificación', 'Fecha almacenada correctamente.', 'btn btn-success', 'Aceptar');

                    });
                },

                //Actualizar
                onRowUpdating: function (e) {
                    console.log("Actualizando " + e.newData.Perfil);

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
                    LoadSwalBasic('success', 'Notificación', 'Fecha actualizada correctamente.', 'btn btn-success', 'Aceptar');
                },

                //Eliminar
                onRowRemoved: function (e) {
                    SrvUsuariosPerfil.Eliminar(e.data.IdSeguridad).then(function (Data) {
                        AlmacenUsuariosPerfil.push([{
                            type: "remove",
                            key: Data.IdSeguridad

                        }]);
                        LoadSwalBasic('success', 'Notificación', 'Fecha eliminada correctamente.', 'btn btn-success', 'Aceptar');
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
                        validationRules: [{ type: "required", message: 'Es requerido seleccionar el usuario.', }],
                        //lookup: {
                        //    dataSource: Perfiles,
                        //    displayExpr: "Descripcion",
                        //    valueExpr: "Codigo"
                        //},

                    }, {

                        caption: "Activado",
                        dataField: "Activado",
                        width: "20%",


                    }]
            });


        });

    }

















});


//Tecla Enter Bodegas
function TeclaEnter_Perfil() {
    console.log("Prueba Tecla Enter Bodega");
    angular.element('#UsuariosPerfilController').scope().TeclaEnter_PerfilCtrl(Datos_hgi_full_Perfil);
}


var perfil_usuario = [
     { Codigo: 1, Descripcion: 'Perfil', },
     { Codigo: 2, Descripcion: 'Usuario', }
];