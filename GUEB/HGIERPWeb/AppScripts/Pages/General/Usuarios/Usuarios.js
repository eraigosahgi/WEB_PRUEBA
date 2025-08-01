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
    Datos_Usuarios_Vendedor,
    Datos_Usuarios_Area,
	txt_hgi_usuario_clave,
    Datos_Usuarios_Color,
	txt_hgi_usuario_activo,
    txt_hgi_usuario_MuestraUsuarios,
    Datos_us_IntTipoLecturaTicket,
	txt_hgi_usuario_Proceso = "Nuevo",
	txt_hgi_usuario_IdSeguridad;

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
                        width: 100,
                        showInColumnChooser: false,
                        cellTemplate: function (container, options) {

                            Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
                            Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";

                            $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                            .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Ver" },
                                    onClick: function () {
                                        UsuariosIrAGestion();
                                        $rootScope.editarUsuario(options.data, true);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                             )
                            .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {
                                        UsuariosIrAGestion();
                                        $rootScope.editarUsuario(options.data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            ).append(
                                $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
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
                    {
                        caption: "Otros Usuarios",
                        dataField: "OtrosUsuarios",
                        width: "10%",
                        alignment: "center",
                        visible: false,
                        cellTemplate: function (container, options) {
                            Documento_Indice++;
                            $('<div ></div>').dxCheckBox({
                                value: options.data.OtrosUsuarios,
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

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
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

var CampoTemporalesUsuario = false;
// Controlador para gestionar Usuarios
app.controller('GestionUsuariosController', function GestionUsuariosController($scope, $rootScope, $location, SrvUsuarios, SrvComboTabla, SrvListaGenerica, SrvParametrosGenerales) {


    var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
    if (lista_modulos != undefined || lista_modulos != null) {

        for (var i = 0; i < lista_modulos.length; i++) {
            if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                break;
            }
        }
    }

    SrvParametrosGenerales.Obtener().then(function (data) {
        CampoTemporalesUsuario = data.Datos.IntTempxUsuario;
    });

    // Resumen validaciones
    var ValidarGestionUsuarios = "ValidarGestionUsuarios";
    $("#summary_Usuarios").dxValidationSummary({
        validationGroup: ValidarGestionUsuarios
    });

    // Código
    $("#txtUsuarios_StrIdUsuario").dxTextBox({
        label: "Código",
        tabIndex: 10511000,
        accesskey: "StrIdUsuario",
        inputAttr: {
            id: "StrIdUsuario",
        },
        onValueChanged: function (data) {
            txt_hgi_usuario_id = data.value;

            $('#txtUsuarios_StrIdUsuario').dxTextBox().dxValidator({
                validationGroup: ValidarGestionUsuarios,
                validationRules: [{
                    type: "pattern",
                    pattern: /^[^\u00F1\u00D1]*$/,  // Expresión regular para evitar "ñ" y "Ñ"
                    message: "El código no puede contener la letra 'ñ'."
                }, {
                    type: "required",
                    message: "Código requerido."
                }, {
                    type: "stringLength",
                    max: 50,
                    min: 1,
                    message: "Código no puede ser mayor a 50 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "Código no permite caracteres especiales."
                }]
            });
        },
    }).dxValidator({
        validationGroup: ValidarGestionUsuarios,
        validationRules: [
        {
            type: "pattern",
            pattern: /^[^\u00F1\u00D1]*$/,  // Expresión regular para evitar "ñ" y "Ñ"
            message: "Código no puede contener la letra 'ñ'."
        }, {
            type: "required",
            message: "Código requerido."
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Código no puede ser mayor a 50 caracteres."
        }, {
            type: "pattern",
            pattern: "^[a-zA-Z0-9]+$",
            message: "Código no permite caracteres especiales."
        }]
    });

    // Nombre
    $("#txtUsuarios_StrNombre").dxTextBox({
        label: "Nombre",
        tabIndex: 10511001,
        accessKey: "StrNombre",
        inputAttr: {
            id: "Gestion_Usuario_Nombre",
        },
        onValueChanged: function (data) {
            txt_hgi_usuario_nombre = data.value;

            $("#txtUsuarios_StrNombre").dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionUsuarios,
                validationRules: [{
                    type: "required",
                    message: "Nombre requerido."
                }, {
                    type: "stringLength",
                    max: 50,
                    min: 1,
                    message: "Nombre no puede ser mayor a 50 caracteres."
                }]
            });
        },
    }).dxValidator({
        validationGroup: ValidarGestionUsuarios,
        validationRules: [{
            type: "required",
            message: "Nombre requerido."
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Nombre no puede ser mayor a 50 caracteres."
        }]
    });

    // Correo
    $("#txtUsuarios_StrMail").dxTextBox({
        label: "Correo",
        tabIndex: 10511002,
        onValueChanged: function (data) {
            txt_hgi_usuario_mail = data.value;

            $("#txtUsuarios_StrMail").dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionUsuarios,
                validationRules: [
		            {
		                type: "required",
		                message: "Correo requerido."
		            },
		            {
		                type: "email",
		                message: "Correo no es válido."
		            },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 0,
                        message: "Correo no puede ser mayor a 50 caracteres."
                    }
                ]
            });
        },
    }).dxValidator({
        validationGroup: ValidarGestionUsuarios,
        validationRules: [
		    {
		        type: "required",
		        message: "Correo requerido."
		    },
		    {
		        type: "email",
		        message: "Correo no es válido."
		    },
            {
                type: "stringLength",
                max: 50,
                min: 0,
                message: "Correo no puede ser mayor a 50 caracteres."
            }
        ]
    });

    CargarListaLookup("/api/Vendedores/ObtenerLista?valida_permiso=false", "Usuarios_Vendedor", "", "StrIdVendedor", "StrNombre");
    $("#Usuarios_Vendedor").dxLookup({
        label: "Vendedor",
        accessKey: 'Usuarios_Vendedor',
        tabIndex: 10511003,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            Datos_Usuarios_Vendedor = e.value;
            TeclaEnterUsuarios("Usuarios_Vendedor");

        },
        onClosed: function (e) {
            TeclaEnterUsuarios("Usuarios_Vendedor");
        },
    }).dxValidator({
        validationGroup: ValidarGestionUsuarios
    });

    // Clave
    $("#txtUsuarios_StrClave").dxTextBox({
        label: "Clave",
        tabIndex: 10511004,
        mode: "password",
        placeholder: "Contraseña",
        onValueChanged: function (data) {
            txt_hgi_usuario_clave = data.value;
        },
        onContentReady: function (data) {
            $('#txtUsuarios_StrClave').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterUsuarios("txtUsuarios_StrClave");
                }
            });
        },
        inputAttr: {
            id: "txtUsuarios_StrClave_cursor_",
        },
        onKeyUp: function (data) {
            var datos = $('#txtUsuarios_StrClave_cursor_').val();
            if (datos.includes('+')) {
                $('#txtUsuarios_StrClave_cursor_').val("");
                DevExpress.ui.notify("El caracter '+' no esta permitido", 'error', 6000);
            }
            if (datos.includes('&')) {
                $('#txtUsuarios_StrClave_cursor_').val("");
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
		    message: "Clave no puede ser mayor a 50 caracteres"
		}]
    });

    CargarListaLookup("/api/Areas/ObtenerLista?valida_permiso=false", "Usuarios_Area", "", "StrIdArea", "StrDescripcion");
    $("#Usuarios_Area").dxLookup({
        label: "Área",
        accessKey: 'Usuarios_Area',
        tabIndex: 10511005,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            Datos_Usuarios_Area = e.value;
            TeclaEnterUsuarios("Usuarios_Area");
        },
        onClosed: function (e) {
            TeclaEnterUsuarios("Usuarios_Area");
        },
    }).dxValidator({
        validationGroup: ValidarGestionUsuarios
    });

    $('#txtUsuarios_Color').dxColorBox({
        label: "Color",
        tabIndex: 10511006,
        accessKey: 'Colores_Color',
        editAlphaChannel: true,
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Usuarios_Color = data.value;
        },
    }).dxValidator({
        validationGroup: ValidarGestionUsuarios
    });

    // Activo
    $("#txtUsuario_Activo").dxCheckBox({
        //value: data.Datos.IntEstadoUsuario,
        tabIndex: 10511007,
        text: "Activo",
        onValueChanged: function (data) {
            txt_hgi_usuario_activo = data.value;
        },
        onContentReady: function (data) {
            $('#txtUsuario_Activo').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterUsuarios("txtUsuario_Activo");
                }
            });
        }
    });

    // Muestra Usuarios
    $("#txtUsuario_MuestraUsuarios").dxCheckBox({
        //value: data.Datos.OtrosUsuarios,
        tabIndex: 10511008,
        text: "Muestra Usuarios",
        onValueChanged: function (data) {
            txt_hgi_usuario_MuestraUsuarios = data.value;
        },
        onContentReady: function (data) {
            $('#txtUsuario_MuestraUsuarios').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterUsuarios("txtUsuario_MuestraUsuarios");
                }
            });
        }
    });

    CargarListaLookupC("", "txtUsuarios_IntTipoLecturaTicket", "", "ID", "Descripcion");
    $("#txtUsuarios_IntTipoLecturaTicket").dxLookup({
        label: "Tipo Lectura de Ticket",
        dataSource: new DevExpress.data.ArrayStore({
            key: "ID",
            data: datos_IntTipoLecturaTicket
        }),
        displayExpr: "Descripcion",
        valueExpr: "ID",
        tabIndex: 10511009,
        onValueChanged: function (data) {
            Datos_us_IntTipoLecturaTicket = data.value;
        },
        onClosed: function (data) {
            TeclaEnterUsuarios("txtUsuarios_IntTipoLecturaTicket");
        }
    });

    //Botón guardar
    $("#BtnGuardarUsuario").dxButton({
        tabIndex: 10511010,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionUsuarios,
        onClick: function (e) {

                $('#txtUsuarios_StrIdUsuario').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionUsuarios,
                    validationRules: [{
                        type: "pattern",
                        pattern: /^[^\u00F1\u00D1]*$/,  // Expresión regular para evitar "ñ" y "Ñ"
                        message: "El código no puede contener la letra 'ñ'."
                    }, {
                        type: "required",
                        message: "Código requerido."
                    }, {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Código no puede ser mayor a 50 caracteres."
                    }, {
                        type: "pattern",
                        pattern: "^[a-zA-Z0-9]+$",
                        message: "Código no permite caracteres especiales."
                    }]
                });

                $('#txtUsuarios_StrNombre').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionUsuarios,
                    validationRules: [{
                        type: "required",
                        message: "Nombre requerido."
                    }, {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Nombre no puede ser mayor a 50 caracteres."
                    }]
                });

            // Validar campo vacío
            $('#txtUsuarios_StrMail').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionUsuarios,
                validationRules: [
		            {
		                type: "required",
		                message: "Correo requerido."
		            },
		            {
		                type: "email",
		                message: "Correo no válido."
		            },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 0,
                        message: "Correo no puede ser mayor a 50 caracteres"
                    }
                ]
            });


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
                StrArea: Datos_Usuarios_Area,
                StrVendedor: Datos_Usuarios_Vendedor,
                StrMail: txt_hgi_usuario_mail,
                StrClave: txt_hgi_usuario_clave,
                Color: Datos_Usuarios_Color,
                IntEstadoUsuario: (txt_hgi_usuario_activo) ? 1 : 0,
                OtrosUsuarios: (txt_hgi_usuario_MuestraUsuarios) ? 1 : 0,
                IntTipoLecturaTicket: Datos_us_IntTipoLecturaTicket,
            });

            SrvUsuarios.Guardar(ObjUsuarios).then(function (data) {
                data = data.Datos;

                var NuevaUsuario = [{
                    IdSeguridad: data.IdSeguridad,
                    StrIdUsuario: data.StrIdUsuario,
                    StrNombre: data.StrNombre,
                    StrArea: data.StrArea,
                    StrVendedor: data.StrVendedor,
                    StrClave: data.StrClave,
                    Color: data.Color,
                    StrMail: data.StrMail,
                    IntEstadoUsuario: data.IntEstadoUsuario,
                    OtrosUsuarios: data.OtrosUsuarios,
                    IntTipoLecturaTicket: data.IntTipoLecturaTicket,
                    Permiso: {
                        Agregar: Agregar,
                        Editar: Editar,
                        Eliminar: Eliminar
                    }
                }];

                CodigoUsuarioGlobal = data.StrIdUsuario;
                $rootScope.cargarUsuarios(NuevaUsuario);
                FocoRegistro(data.IdSeguridad);

                //$("#gridUsuarios").dxDataGrid("instance").refresh();
                //$("#gridUsuarios").dxDataGrid("instance").focus();

                DevExpress.ui.notify("Registro almacenado correctamente.", 'success', 3000);
                //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');

                // Cerrar formulario de gestión y abrir grid con lista Usuarios
                //UsuariosIrAConsulta();

                //Habilita pestaña para agregar temporales
                //$rootScope.HabilitarPestañas(NuevaUsuario[0]);
                if ($rootScope.Edicion >= 1 && CampoTemporalesUsuario == true) {
                    $rootScope.editarUsuario(data);
                } else {
                    UsuariosIrAConsulta();
                    setTimeout(() => {
                        $("#gridUsuarios").dxDataGrid("instance").refresh();
                    }, 500);
                }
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
                StrArea: Datos_Usuarios_Area,
                StrVendedor: Datos_Usuarios_Vendedor,
                StrMail: txt_hgi_usuario_mail,
                StrClave: txt_hgi_usuario_clave,
                Color: Datos_Usuarios_Color,
                IntEstadoUsuario: (txt_hgi_usuario_activo) ? 1 : 0,
                OtrosUsuarios: (txt_hgi_usuario_MuestraUsuarios) ? 1 : 0,
                IntTipoLecturaTicket: Datos_us_IntTipoLecturaTicket,
            });

            SrvUsuarios.Editar(ObjUsuarios, CodigoUsuarioGlobal).then(function (data) {
                data = data.Datos;
                var UsuarioActualizada = {
                    IdSeguridad: data.IdSeguridad,
                    StrIdUsuario: data.StrIdUsuario,
                    StrVendedor: data.StrVendedor,
                    StrNombre: data.StrNombre,
                    StrArea: data.StrArea,
                    StrMail: data.StrMail,
                    StrClave: data.StrClave,
                    Color: data.Color,
                    IntEstadoUsuario: data.IntEstadoUsuario,
                    OtrosUsuarios: data.OtrosUsuarios,
                    IntTipoLecturaTicket: data.IntTipoLecturaTicket,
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
                //$("#gridUsuarios").dxDataGrid("instance").refresh();
                //$("#gridUsuarios").dxDataGrid("instance").focus();

                // Mostrar 
                DevExpress.ui.notify("Registro almacenado correctamente.", 'success', 3000);
                ////LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');

                // Cerrar formulario de gestión y abrir grid con lista Usuarios
                UsuariosIrAConsulta();
                setTimeout(() => {
                    $("#gridUsuarios").dxDataGrid("instance").refresh();
                }, 500);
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
        limpiarUsuario();

        txt_hgi_usuario_Proceso = "Nuevo";

        $('input[accesskey="StrIdUsuario"]').attr('id', 'txtStrIdUsuario');
        setTimeout(function () {
            $('#StrIdUsuario').focus();
        }, 500);

        //if ($rootScope.Edicion > 1 && CampoTemporalesUsuario == true) {

        $("#tabs_usuario_General").click();
        $("#tabs_usuario_General").addClass("active");

        $("#tabs_usuario_Temporales").hide();
        $("#tabs_usuario_Temporales").removeClass("active");
        //}
    }

    //Editar
    $rootScope.editarUsuario = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        limpiarSummary();

        if (data.StrIdUsuario.includes("ñ") || data.StrIdUsuario.includes("Ñ")) {
            if (solo_ver) {
                $("#txtUsuario_Activo").dxCheckBox({ value: data.IntEstadoUsuario, disabled: true });
            } else {
                solo_ver = true;
                $("#txtUsuario_Activo").dxCheckBox({ value: data.IntEstadoUsuario, disabled: false });
            }
        } else {
            $("#txtUsuario_Activo").dxCheckBox({ value: data.IntEstadoUsuario, disabled: solo_ver });
        }

        txt_hgi_usuario_IdSeguridad = data.IdSeguridad;
        $("#txtUsuarios_StrIdUsuario").dxTextBox({ value: data.StrIdUsuario, disabled: true }).dxValidator({ validationRules: [] });
        $("#txtUsuarios_StrNombre").dxTextBox({ value: data.StrNombre, disabled: solo_ver }).dxValidator({ validationRules: [] });
        Set_Usuarios_StrArea(data.StrArea, solo_ver);
        Set_Usuarios_StrVendedor(data.StrVendedor, solo_ver);
        $("#txtUsuarios_StrMail").dxTextBox({ value: data.StrMail, disabled: solo_ver }).dxValidator({ validationRules: [] });
        $("#txtUsuarios_StrClave").dxTextBox({ value: data.StrClave, disabled: solo_ver });
        $("#txtUsuarios_Color").dxColorBox({ value: data.Color, disabled: solo_ver });
        $("#txtUsuario_MuestraUsuarios").dxCheckBox({ value: data.OtrosUsuarios, disabled: solo_ver });
        Set_Usuarios_TipoLecturaTicket(data.IntTipoLecturaTicket, solo_ver);
        txt_hgi_usuario_Proceso = "Editar";

        $('input[accesskey="StrIdUsuario"]').attr('id', 'txtStrIdUsuario');
        setTimeout(function () {
            $("#Gestion_Usuario_Nombre").focus();
        }, 500);

        if ($rootScope.Edicion >= 1 && CampoTemporalesUsuario == true) {

            $("#tabs_usuario_General").click();
            $("#tabs_usuario_General").addClass("active");

            $("#tabs_usuario_Temporales").show();
            $("#tabs_usuario_Temporales").removeClass("active");

            ConsultarUsuariosTemporales(data.StrIdUsuario, solo_ver);

        } else {

            $("#tabs_usuario_General").click();
            $("#tabs_usuario_General").addClass("active");

            $("#tabs_usuario_Temporales").hide();
            $("#tabs_usuario_Temporales").removeClass("active");
        }
    }

    // Limpiar formulario de gestión de usuarios
    limpiarUsuario = function () {
        $("#txtUsuarios_StrIdUsuario").dxTextBox({ disabled: false, value: "" }).dxValidator({ validationRules: [] });
        $("#txtUsuarios_StrNombre").dxTextBox({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtUsuarios_StrMail").dxTextBox({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtUsuarios_StrClave").dxTextBox({ value: "" });
        $("#txtUsuarios_Color").dxColorBox({ value: "rgba(255, 255, 255, 1)" });
        $("#txtUsuario_Activo").dxCheckBox({ value: "" });
        $("#txtUsuario_MuestraUsuarios").dxCheckBox({ value: "" });
        Set_Usuarios_TipoLecturaTicket('', false);
        Set_Usuarios_StrArea('', false);
        Set_Usuarios_StrVendedor('', false);
        txt_hgi_usuario_Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    limpiarSummary = function () {
        $("#txtUsuarios_StrIdUsuario").dxTextBox({}).dxValidator({ validationRules: [] });
        $("#txtUsuarios_StrNombre").dxTextBox({}).dxValidator({ validationRules: [] });
        $("#txtUsuarios_StrMail").dxTextBox({}).dxValidator({ validationRules: [] });

        $('.validation-summary-errors').remove();
    }

    // Botón Cerrar
    $("#BtnCancelarUsuario").dxButton({
        tabIndex: 10511011,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            UsuariosIrAConsulta();
            setTimeout(() => {
                $("#gridUsuarios").dxDataGrid("instance").refresh();
            }, 500);
            //$("#gridUsuarios").dxDataGrid("instance").focus();
        }
    });

    function TeclaEnterUsuarios(campo) {
        var intervalo_cambio = 100;
        switch (campo) {

            case "Usuarios_Vendedor":
                envia_foco_al_siguiente_campo(10511003)
                break;

            case "txtUsuarios_StrClave":
                if ($rootScope.Edicion <= 1) {
                    envia_foco_al_siguiente_campo(10511006)
                    break;
                } else {
                    envia_foco_al_siguiente_campo(10511004)
                    break;
                }

            case "Usuarios_Area":
                envia_foco_al_siguiente_campo(10511005)
                break;

            case "txtUsuario_Activo":
                if ($rootScope.Edicion > 1) {
                    setTimeout(function () { $('#txtUsuario_MuestraUsuarios').focus(); }, intervalo_cambio);
                    break;
                } else {
                    setTimeout(function () { $('#BtnGuardarUsuario').focus(); }, intervalo_cambio);
                    break;
                }

            case "txtUsuarios_IntTipoLecturaTicket":
                setTimeout(function () { $('#BtnGuardarUsuario').focus(); }, intervalo_cambio);
                break;
        }

    }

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

    /// PESTAÑA TEMPORALES///
    //Cargar Grid Temporales Usuarios
    function ConsultarUsuariosTemporales(Usuario, solo_ver) {

        $("#gridUsuariosTemporales").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/UsuariosTemporales/ConsultarNew',
                insertUrl: sessionStorage.getItem("RutaServicios") + '/api/UsuariosTemporales/Insertar?Usuario=' + Usuario,
                updateUrl: sessionStorage.getItem("RutaServicios") + '/api/UsuariosTemporales/ActualizarNew',
                deleteUrl: sessionStorage.getItem("RutaServicios") + '/api/UsuariosTemporales/Eliminar',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.data.filter = "['StrUsuario','" + Usuario + "']"

                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            sorting: {
                mode: 'multiple',
            },
            keyboardNavigation: {
                enterKeyAction: 'startEdit',
                enterKeyDirection: 'row',
                editOnKeyPress: true,
            },
            editing: {
                mode: "row",
                startEditAction: 'dblClick',
                allowUpdating: !solo_ver,
                allowAdding: !solo_ver,
                allowDeleting: !solo_ver,
                useIcons: true,
                newRowPosition: 'last',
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
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IdSeguridad"],
            filterRow: {
                visible: true,
                //applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            // Insertar
            onRowInserting: function (e) {
                $("#gridUsuariosTemporales").dxDataGrid({ focusedRowKey: "" });

                DevExpress.ui.notify("Registro guardado", 'success', 3000);
                if (e.data.IntEstado != true) {
                    e.data.IntEstado = 0;
                } else {
                    e.data.IntEstado = 1;
                }

            },

            //Actualizar
            onRowUpdating: function (e) {
                DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                //console.log(e.newData.IntEstado)
                if (e.newData.IntEstado != undefined) {
                    if (e.newData.IntEstado != true) {
                        e.newData.IntEstado = 0;
                    } else {
                        e.newData.IntEstado = 1;
                    }
                }
            },

            //Eliminar
            onRowRemoved: function (e) {
                DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
            },

            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            $("#gridUsuariosTemporales").dxDataGrid("instance").refresh();
                        }
                    }
                })
            },

            columns: [
                {
                    caption: 'IntEmpresa',
                    dataField: 'IntEmpresa',
                    visible: false,
                    showInColumnChooser: false
                },
                {
                    caption: 'StrUsuario',
                    dataField: 'StrUsuario',
                    visible: false,
                    showInColumnChooser: false
                },
                {
                    caption: 'Temporal',
                    dataField: 'StrTemporal',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'temporal',
                            loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Pendientes/ObtenerLista?Usuario=' + Usuario,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'temporal',
                        displayExpr: 'temporal',
                    },
                },
            ]
        });

    }
    /// ************** ///

});

function Set_Usuarios_StrArea(StrArea_Usuarios, deshabilitado) {
    $('#Usuarios_Area').dxLookup({ value: StrArea_Usuarios, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Usuarios_StrVendedor(StrVendedor_Usuarios, deshabilitado) {
    $('#Usuarios_Vendedor').dxLookup({ value: StrVendedor_Usuarios, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Usuarios_TipoLecturaTicket(TipoLecturaTicket_Usuarios, deshabilitado) {
    $('#txtUsuarios_IntTipoLecturaTicket').dxLookup({ value: TipoLecturaTicket_Usuarios, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

var datos_IntTipoLecturaTicket = [
    { ID: 0, Descripcion: "Servicio Balanza" },
    { ID: 1, Descripcion: "Solo Ticket" },
];

// Mostrar/ocultar grid/formulario de gestión Usuarios.
function UsuariosIrAConsulta() {
    $("#PnlGridUsuarios").show();
    $("#PnlGestionUsuarios").hide();
}

function UsuariosIrAGestion() {
    $("#PnlGridUsuarios").hide();
    $("#PnlGestionUsuarios").show();
}