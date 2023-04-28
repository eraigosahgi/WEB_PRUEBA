
//DevExpress.localization.locale(navigator.language);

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

// Inicializar variables
var txt_hgi_usuario_id,
	txt_hgi_usuario_nombre,
	txt_hgi_usuario_mail,
	txt_hgi_usuario_clave,
	txt_hgi_usuario_activo,
	txt_hgi_usuario_Proceso = "Nuevo",
	txt_hgi_usuario_IdSeguridad

// Controlador para listar Usuarios
app.controller('ConsultaUsuariosController', function ConsultaUsuariosController($scope, $rootScope, $location, SrvUsuarios, SrvComboTabla) {

    MaestroUsuarios_Obtener();

    function MaestroUsuarios_Obtener() {
        Usuarios_Storage = [];

        SrvUsuarios.Obtener().then(function (response) {

            Agregar = response.Ingresar;
            Editar = response.Editar;
            Eliminar = response.Eliminar;
            AlmacenUsuarios = new DevExpress.data.ArrayStore({
                key: "IdSeguridad",
                data: response.Datos,
                onPush: function (changes) {
                    $("#gridUsuarios").dxDataGrid("instance").refresh();
                },
            });

            // Cargar lista de Usuarios
            $("#gridUsuarios").dxDataGrid({
                dataSource: {
                    store: AlmacenUsuarios,
                    reshapeOnPush: true,
                    pushAggregationTimeout: 100,
                },
                "export": {
                    enabled: true,
                    fileName: "Usuarios",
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
                    title: "Selector de columnas"
                },
                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;
                    e.toolbarOptions.items.unshift({
                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                MaestroUsuarios_Obtener();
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
                                UsuariosIrAGestion();
                                $rootScope.nuevaUsuario();
                            }
                        }
                    })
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

                            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
                            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

                            $("<div>").append(
                                $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {
                                        UsuariosIrAGestion();
                                        $rootScope.editarUsuario(options.data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            ).append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el usuario ' + options.data.StrIdUsuario + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarUsuario, options.data.IdSeguridad);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            ).append($("")).appendTo(container);
                        }
                    },
                    {
                        dataField: "StrIdUsuario",
                        caption: "Código",
                        dataType: "string",
                        width: "20%",
                    },
                    {
                        caption: "Nombre",
                        dataField: "StrNombre",
                        dataType: "string",
                        width: "50%",
                    },
                    {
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
        });
    }
    $scope.CodigoUsuario;

    //Eliminar Usuario
    $rootScope.EliminarUsuario = function (Usuario) {
        SrvUsuarios.Eliminar(Usuario).then(function (data) {
            AlmacenUsuarios.push([{
                type: "remove",
                key: Usuario
            }]);
        });
    }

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

// Controlador para gestionar Usuarios
app.controller('GestionUsuariosController', function GestionUsuariosController($scope, $rootScope, $location, SrvUsuarios, SrvComboTabla, SrvListaGenerica) {

    // Resumen validaciones
    var ValidarGestionUsuarios = "ValidarGestionUsuarios";
    $("#summary_Usuarios").dxValidationSummary({
	    validationGroup: ValidarGestionUsuarios
	});

    // Código
    $("#txtUsuario_Id").dxTextBox({
        tabIndex: 10511000,
        accesskey: "IdSeguridad",
        inputAttr: {
            id: "Usuario_Id",
        },
        onValueChanged: function (data) {
            txt_hgi_usuario_id = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionUsuarios,
        validationRules: [{
            type: "required",
            message: "Debe indicar el código del Usuario."
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código del Usuario no puede ser mayor a 50 caracteres"
        }]
    });

    // Nombre
    $("#txtGestion_Usuario_Nombre").dxTextBox({
        tabIndex: 10511001,
        accessKey: "StrNombre",
        inputAttr: {
            id: "Gestion_Usuario_Nombre",
        },
        onValueChanged: function (data) {
            txt_hgi_usuario_nombre = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionUsuarios,
        validationRules: [{
            type: "required",
            message: "Debe indicar nombre del Usuario."
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El nombre del usuario no puede ser mayor a 50 caracteres"
        }]
    });

    // Vendedor
    SrvListaGenerica.ObtenerFiltro({
        Titulo: "Vendedor",
        Nombre: 'Vendedor',
        urlapi: '/api/Vendedores/ObtenerLista?valida_permiso=false',
        ValidarVacio: true,
        index: 10511002,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdVendedor",
        Campo_Descripcion: "StrNombre",
        //Grupo_Validacion: GrupoValidarTransaccionGestion
    }).then(function (Datos) {
        $scope.TxtUsuarios_Vendedor = Datos;
    });

    // Correo
    $("#txtUsuario_Correo").dxTextBox({
        tabIndex: 10511003,
        onValueChanged: function (data) {
            txt_hgi_usuario_mail = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionUsuarios,
        validationRules: [
		    {
		        type: "required",
		        message: "El correo es obligatorio"
		    },
		    {
		        type: "email",
		        message: "Dirección de correo inválida"
		    },
            {
		        type: "stringLength",
		        max: 50,
		        min: 0,
		        message: "El correo no puede ser mayor a 50 caracteres"
		    }
        ]
    });

    // Clave
    $("#txtUsuario_Clave").dxTextBox({
        tabIndex: 10511004,
        mode: "password",
        placeholder: "Contraseña",
        onValueChanged: function (data) {
            txt_hgi_usuario_clave = data.value;
        },
        inputAttr: {
            id: "txtUsuario_Clave_cursor_",
        },
        onKeyUp: function (data) {
            var datos = $('#txtUsuario_Clave_cursor_').val();
            if (datos.includes('+')) {
                $('#txtUsuario_Clave_cursor_').val("");
                DevExpress.ui.notify("El caracter '+' no esta permitido", 'error', 6000);
            }
            if (datos.includes('&')) {
                $('#txtUsuario_Clave_cursor_').val("");
                DevExpress.ui.notify("El caracter '&' no esta permitido", 'error', 6000);
            }
        }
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

    // Activo
    $("#txtUsuario_Activo").dxCheckBox({
        tabIndex: 10511005,
        onValueChanged: function (data) {
            txt_hgi_usuario_activo = data.value;
        }
    });

    //Botón guardar
    $("#BtnGuardarUsuario").dxButton({
        tabIndex: 10511006,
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
                StrVendedor: txt_hgi_Vendedor,
                StrMail: txt_hgi_usuario_mail,
                StrClave: txt_hgi_usuario_clave,
                IntEstadoUsuario: (txt_hgi_usuario_activo) ? 1 : 0,
            });

            SrvUsuarios.Guardar(ObjUsuarios).then(function (data) {
                data = data.Datos;
                var NuevaUsuario = [{
                    IdSeguridad: data.IdSeguridad,
                    StrIdUsuario: data.StrIdUsuario,
                    StrNombre: data.StrNombre,
                    StrVendedor: data.StrVendedor,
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

                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');

                // Cerrar formulario de gestión y abrir grid con lista Usuarios
                UsuariosIrAConsulta();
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
                StrVendedor: txt_hgi_Vendedor,
                StrMail: txt_hgi_usuario_mail,
                StrClave: txt_hgi_usuario_clave,
                IntEstadoUsuario: (txt_hgi_usuario_activo) ? 1 : 0,
            });

            SrvUsuarios.Editar(ObjUsuarios, CodigoUsuarioGlobal).then(function (data) {
                data = data.Datos;
                var UsuarioActualizada = {
                    IdSeguridad: data.IdSeguridad,
                    StrIdUsuario: data.StrIdUsuario,
                    StrVendedor: data.StrVendedor,
                    StrNombre: data.StrNombre,
                    StrMail: data.StrMail,
                    StrClave: data.StrClave,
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

                // Mostrar aviso
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');

                // Cerrar formulario de gestión y abrir grid con lista Usuarios
                UsuariosIrAConsulta();
            }, function (response) {
                $('#txtStrIdUsuario').focus();
            });
        }

    }

    // Enfocar registro grid
    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridUsuarios").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaUsuario = function () {
        $("#txtUsuario_Id").dxTextBox({ disabled: false, value: "" });
        $("#txtGestion_Usuario_Nombre").dxTextBox({ value: "" });
        Set_Vendedor("");
        $("#txtUsuario_Correo").dxTextBox({ value: "" });
        $("#txtUsuario_Clave").dxTextBox({ value: "" });
        $("#txtUsuario_Activo").dxCheckBox({ value: "" });
        txt_hgi_usuario_Proceso = "Nuevo";
        $('input[accesskey="StrIdUsuario"]').attr('id', 'txtStrIdUsuario');
        setTimeout(function () {
            $('#Usuario_Id').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarUsuario = function (data) {
        txt_hgi_usuario_IdSeguridad = data.IdSeguridad;
        $("#txtUsuario_Id").dxTextBox({ disabled: true, value: data.StrIdUsuario });
        $("#txtGestion_Usuario_Nombre").dxTextBox({ value: data.StrNombre });
        Set_Vendedor(data.StrVendedor);
        $("#txtUsuario_Correo").dxTextBox({ value: data.StrMail });
        $("#txtUsuario_Clave").dxTextBox({ value: data.StrClave });
        $("#txtUsuario_Activo").dxCheckBox({ value: data.IntEstadoUsuario });
        txt_hgi_usuario_Proceso = "Editar";
        $('input[accesskey="StrIdUsuario"]').attr('id', 'txtStrIdUsuario');
        setTimeout(function () {
            $("#Gestion_Usuario_Nombre").focus();
        }, 500);
    }

    // Limpiar formulario de gestión de usuarios
    limpiarUsuario = function () {
        $("#txtUsuario_Id").dxTextBox({ value: "" });
        $("#txtUsuario_Descripcion").dxTextBox({ value: "" });
        $("#txtUsuario_Codigo_DIAN").dxTextBox({ value: "" });
        Set_Vendedor("");
        txt_hgi_usuario_Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    // Botón Cerrar
    $("#BtnCancelarUsuario").dxButton({
        tabIndex: 10511007,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            UsuariosIrAConsulta();
        }
    });

    // 
    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoUsuarioGlobal != undefined && CodigoUsuarioGlobal != "") {
                AlmacenUsuarios.byKey(CodigoUsuarioGlobal)
					.done(function (data) {
					    UsuariosIrAGestion();
					    $rootScope.editarUsuario(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }
    });

});

// Mostrar/ocultar grid/formulario de gestión Usuarios.
function UsuariosIrAConsulta() {
    $("#PnlGridUsuarios").show();
    $("#PnlGestionUsuarios").hide();
}

function UsuariosIrAGestion() {
    $("#PnlGridUsuarios").hide();
    $("#PnlGestionUsuarios").show();
}