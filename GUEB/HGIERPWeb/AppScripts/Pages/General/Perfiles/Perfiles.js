Perfiles_Storage = [];
AlmacenPerfiles = new DevExpress.data.ArrayStore({
    key: "IdPerfil",
    data: Perfiles_Storage
});

//Cotrolador de Consulta de Grid
app.controller('ConsultaPerfilesController', function ConsultaPerfilesController($scope, $rootScope, $location, SrvPerfiles) {

    ObtenerPerfiles();

    function ObtenerPerfiles() {
        Perfiles_Storage = [];

        SrvPerfiles.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenPerfiles = new DevExpress.data.ArrayStore({
                key: "IdPerfil",
                data: response.Datos
            });

            //Cargar Grid
            $("#gridPerfiles").dxDataGrid({
                dataSource: {
                    store: AlmacenPerfiles,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "Perfiles",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "IdPerfil",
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
                    $("#gridPerfiles").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerPerfiles();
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
                                            PerfilesIrAGestion();
                                            $rootScope.nuevoPerfil();
                                        }
                                    }
                                })
                        }
                    });
                },
                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({

                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                ObtenerPerfiles();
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
                                PerfilesIrAGestion();
                                $rootScope.nuevoPerfil();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoPerfilGlobal = e.row.key;
                    } catch (e) {
                        $("#gridPerfiles").dxDataGrid("instance").refresh();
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
                                        PerfilesIrAGestion();
                                        var data =
                                        {
                                            IdPerfil: options.data.IdPerfil,
                                            Descripcion: options.data.Descripcion,
                                        };
                                        $rootScope.editarPerfil(data, true);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                    $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                        elementAttr: { title: "Editar" },
                                        onClick: function () {
                                            PerfilesIrAGestion();
                                            var data =
                                            {
                                                IdPerfil: options.data.IdPerfil,
                                                Descripcion: options.data.Descripcion,
                                            };
                                            $rootScope.editarPerfil(data);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                    $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
                                        elementAttr: { title: "Eliminar" },
                                        onClick: function () {
                                            LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.IdPerfil + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarPerfil, options.data.IdPerfil);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                                .append($(""))
                                .appendTo(container);
                        }
                    },

                    {
                        dataField: "IdPerfil",
                        caption: "Código",
                        dataType: "string",
                        width: "50%",
                    },
                    {
                        caption: "Descripción",
                        dataField: "Descripcion",
                        dataType: "string"
                    }
                ]
            });

        });
    }

    function CargarPerfiles(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenPerfiles.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoPerfil;
    //Consultar Perfiles
    $rootScope.consultarPerfiles = function (data) {
        Perfiles = data;
        $rootScope.cargarPerfiles(Perfiles);
        $("#gridPerfiles").dxDataGrid({
            dataSource: {
                store: AlmacenPerfiles,
                reshapeOnPush: true
            }
        });
        $("#gridPerfiles").dxDataGrid("instance").refresh();

    }
    //Eliminar Perfil
    $rootScope.EliminarPerfil = function (Perfil) {
        SrvPerfiles.Eliminar(Perfil).then(function (data) {
            AlmacenPerfiles.push([{
                type: "remove",
                key: Perfil
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    //Boton actualizar
    $("#BtnActualizarPerfil").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerPerfiles();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarPerfiles = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Perfiles_Storage = d;
                AlmacenPerfiles.push([{ type: "insert", data: Perfiles_Storage }]);
            });
        }
    }
});

//Controlador de gestión del Perfil
app.controller('GestionPerfilesController', function GestionPerfilesController($scope, $rootScope, $location, SrvPerfiles, SrvComboTabla) {

    var Datos_Perfiles_IdPerfil;
    var Datos_Perfiles_Descripcion;

    var ValidarGestionPerfiles = "ValidarGestionPerfiles";
    $("#summary_Perfiles").dxValidationSummary(
	{
	    validationGroup: ValidarGestionPerfiles
	});

    $("#txtIdPerfiles").dxTextBox({
        label: "Código",
        tabIndex: 1,
        accessKey: "IdPerfil",
        onValueChanged: function (data) {
            Datos_Perfiles_IdPerfil = data.value;
            $('#txtIdPerfiles').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionPerfiles,
                validationRules: [
                {
                    type: 'required',
                    message: 'Código requerido.'
                }, {
                    type: 'stringLength',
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
        validationGroup: ValidarGestionPerfiles,
        validationRules: [
        {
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


    $("#txtDescripcion").dxTextBox({
        label: "Descripción",
        tabIndex: 2,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_Perfiles_Descripcion = data.value;
            $("#txtDescripcion").dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionPerfiles,
                validationRules: [
                {
                    type: 'required',
                    message: 'Descripción requerida.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: 'Descripción no puede ser mayor a 50 caracteres.'
                }]
            });
        }
    }).dxValidator({
        validationGroup: ValidarGestionPerfiles,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerida.'
        }, {
            type: 'stringLength',
            max: 50,
            min: 1,
            message: 'Descripción no puede ser mayor a 50 caracteres.'
        }]
    });



    //Botón guardar
    $("#BtnGuardarPerfiles").dxButton({
        tabIndex: 3,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionPerfiles,
        onClick: function (e) {

            $('#txtIdPerfiles').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionPerfiles,
                validationRules: [
                {
                    type: 'required',
                    message: 'Código requerido.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: "Código no puede ser mayor a 50 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "Código no permite caracteres especiales."
                }]
            });

            $("#txtDescripcion").dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionPerfiles,
                validationRules: [
                {
                    type: 'required',
                    message: 'Descripción requerida.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: 'Descripción no puede ser mayor a 50 caracteres.'
                }]
            });

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarPerfil();
            }
        }
    });

    $("#BtnCancelarPerfiles").dxButton({
        tabIndex: 4,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlGridPerfiles").show();
            $("#PnlGestionPerfiles").hide();
        }
    });


    //Guardar Perfil
    function GuardarPerfil() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjPerfil = ({
                IdPerfil: Datos_Perfiles_IdPerfil,
                Descripcion: Datos_Perfiles_Descripcion,
            });

            var existe_perfil = MaestroExiste(AlmacenPerfiles, "IdPerfil", "Descripcion", Datos_Perfiles_IdPerfil);

            if (!existe_perfil) {
                SrvPerfiles.Guardar(ObjPerfil).then(function (data) {
                    var NuevoPerfil = [{
                        IdPerfil: Datos_Perfiles_IdPerfil,
                        Descripcion: Datos_Perfiles_Descripcion,
                    }];
                    CodigoPerfilGlobal = data.Datos.IdPerfil;
                    $rootScope.cargarPerfiles(NuevoPerfil);
                    FocoRegistro(data.Datos.IdPerfil);
                    PerfilesIrAConsulta()
                    DevExpress.ui.notify("Registro almacenado correctamente.", 'success', 3000);
                }, function (response) {
                    $('#txtIdPerfiles').focus();
                });
            }
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjPerfil = ({
                IdPerfil: Datos_Perfiles_IdPerfil,
                Descripcion: Datos_Perfiles_Descripcion,

            });

            SrvPerfiles.Editar(ObjPerfil, CodigoPerfilGlobal).then(function (data) {

                var PerfilActualizado = {
                    IdPerfil: Datos_Perfiles_IdPerfil,
                    Descripcion: Datos_Perfiles_Descripcion,
                }

                //Si solo cambio datos del Perfil, entonces solo hacemos update
                AlmacenPerfiles.push([{
                    type: "update",
                    key: data.Datos.IdPerfil,
                    data: PerfilActualizado
                }]);

                limpiarPerfil();
                FocoRegistro(data.Datos.IdPerfil);

                $("#PnlGridPerfiles").show();
                $("#PnlGestionPerfiles").hide();
                DevExpress.ui.notify("Registro actualizado correctamente.", 'success', 3000);
            }, function (response) {
                $('#txtIdPerfiles').focus();
            });
        }
    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridPerfiles").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoPerfil = function () {
        limpiarPerfil();
        Proceso = "Nuevo";
        $('input[accesskey="IdPerfil"]').attr('id', 'txtIdPerfilesfocus');
        setTimeout(function () {
            $('#txtIdPerfilesfocus').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarPerfil = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoPerfilGlobal = data.Perfil;
        $("#txtIdPerfiles").dxTextBox({ value: data.IdPerfil, disabled: true }).dxValidator({ validationRules: [] });
        $("#txtDescripcion").dxTextBox({ value: data.Descripcion, disabled: solo_ver }).dxValidator({ validationRules: [] });

        Proceso = "Editar";
        //Deshabilitamos el control de cogido
        $("#txtIdPerfiles").dxTextBox({ disabled: true });

        $("#BtnGuardarPerfiles").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);
    }

    //Limpia la pantalla para crear nuevo registro
    limpiarPerfil = function () {
        $("#txtIdPerfiles").dxTextBox({ disabled: false });
        $("#txtIdPerfiles").dxTextBox({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtDescripcion").dxTextBox({ value: "" }).dxValidator({ validationRules: [] });

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnGuardarPerfiles").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }


    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoPerfilGlobal != undefined && CodigoPerfilGlobal != "") {
                AlmacenPerfiles.byKey(CodigoPerfilGlobal)
					.done(function (data) {
					    //abrirModal('modal_Perfiles');
					    $("#PnlGridPerfiles").hide();
					    $("#PnlGestionPerfiles").show();
					    $rootScope.editarPerfil(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }

    });
});

//Gestionar consulta y edición
function PerfilesIrAConsulta() {
    $("#PnlGridPerfiles").show();
    $("#PnlGestionPerfiles").hide();
}

function PerfilesIrAGestion() {
    $("#PnlGridPerfiles").hide();
    $("#PnlGestionPerfiles").show();
}
