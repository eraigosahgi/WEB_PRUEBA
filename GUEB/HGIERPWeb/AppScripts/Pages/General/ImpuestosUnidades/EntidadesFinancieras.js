EntidadesFinancieras_Storage = [];
AlmacenEntidadesFinancieras = new DevExpress.data.ArrayStore({
    key: "StrIdEntidad",

    data: EntidadesFinancieras_Storage
});
//Controlador de Consulta de Grid
app.controller('ConsultaEntidadesFinancierasController', function ConsultaEntidadesFinancierasController($scope, $rootScope, $location, SrvEntidadesFinancieras) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Entidades Financieras");
    $('#lblRutaPagina').text("EntidadesFinancieras");

    ObtenerEntidadesFinancieras();

    function ObtenerEntidadesFinancieras() {
        EntidadesFinancieras_Storage = [];

        SrvEntidadesFinancieras.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenEntidadesFinancieras = new DevExpress.data.ArrayStore({
                key: "StrIdEntidad",
                data: response.Datos
            });

            //Cargar Grid gridEntidadesFinancieras
            $("#gridEntidadesFinancieras").dxDataGrid({
                dataSource: {
                    store: AlmacenEntidadesFinancieras,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "EntidadesFinancieras",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "StrIdEntidad",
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
                    $("#gridEntidadesFinancieras").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerEntidadesFinancieras();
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
                                            EntidadesFinancierasIrAGestion();
                                            $rootScope.nuevoEntidadFinanciera();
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
                                ObtenerEntidadesFinancieras();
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
                                EntidadesFinancierasIrAGestion();
                                $rootscope.nuevoEntidadFinanciera();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoEntidadesFinancierasGlobal = e.row.key;
                    } catch (e) {
                        $("#gridEntidadesFinancieras").dxDataGrid("instance").refresh();
                    }
                },
                columns: [
                {
                    caption: "Gestión",
                    width: "auto",
                    cellTemplate: function (container, options) {

                        

                        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
                        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

                        $("<div>")
                            .append(
                                $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {
                                        EntidadesFinancierasIrAGestion();
                                        var data =
                                        {
                                            StrIdEntidad: options.data.StrIdEntidad,
                                            StrDescripcion: options.data.StrDescripcion,
                                            StrCodigoAch: options.data.StrCodigoAch,
                                            StrCodigoAch1: options.data.StrCodigoAch1,
                                            IdSeguridad: options.data.IdSeguridad

                                        };
                                        $rootScope.editarEntidadesFinancieras(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdEntidad + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarEntidadFinanciera, options.data.StrIdEntidad);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }
                },

                {
                    dataField: "StrIdEntidad",
                    caption: "Codigo",
                    dataType: "string",
                    width: "50%",
                },
                {
                    caption: "Descripción",
                    dataField: "StrDescripcion",
                    dataType: "string"
                }

                ]

            });


        });

    }

    function CargarEntidadesFinancieras(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenEntidadesFinancieras.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoEntidadesFinancieras;
    //Consultar EntidadesFinancieras
    $rootScope.consultarEntidadesFinancieras = function (data) {
        EntidadesFinancieras = data;
        $rootScope.cargarEntidadesFinancieras(EntidadesFinancieras);
        $("#gridEntidadesFinancieras").dxDataGrid({
            dataSource: {
                store: AlmacenEntidadesFinancieras,
                reshapeOnPush: true
            }
        });
        $("#gridEntidadesFinancieras").dxDataGrid("instance").refresh();

    }
    //Eliminar EntidadesFinancieras
    $rootScope.EliminarEntidadFinanciera = function (EntidadesFinancieras) {
        SrvEntidadesFinancieras.Eliminar(EntidadesFinancieras).then(function (dato) {
            AlmacenEntidadesFinancieras.push([{
                type: "remove",
                key: EntidadesFinancieras
            }]);

            $("#gridEntidadesFinancieras").dxDataGrid("instance").refresh();
        });
    }

    //Boton actualizar
    $("#BtnActualizarEntidadFinanciera").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerEntidadesFinancieras();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarEntidadesFinancieras = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                EntidadesFinancieras_Storage = d;
                AlmacenEntidadesFinancieras.push([{ type: "insert", data: EntidadesFinancieras_Storage }]);
            });
        }
    }

});

//Controlador de gestión del EntidadesFinancieras
app.controller('GestionEntidadesFinancierasController', function GestionEntidadesFinancierasController($scope, $rootScope, $location, SrvEntidadesFinancieras) {
    var
        Datos_EntidadFinanciera_StrIdEntidad = "",
        Datos_EntidadFinanciera_StrDescripcion = "",
        Datos_EntidadFinanciera_StrCodigoAch = "",
        Datos_EntidadFinanciera_StrCodigoAch1 = "",
        Datos_EntidadFinanciera_IdSeguridad = "";


    var ValidarGestionEntidadesFinancieras = "ValidarGestionEntidadesFinancieras";
    $("#summary_EntidadesFinancieras").dxValidationSummary(
	{
	    validationGroup: ValidarGestionEntidadesFinancieras
	});


    $("#txtIdEntidad").dxTextBox({
        tabIndex: 23101480,
        accessKey: "StrIdEntidad",
        onValueChanged: function (data) {
            Datos_EntidadFinanciera_StrIdEntidad = data.value;
        }
      , onFocusOut: function (data) {
          console.log(Proceso);
          if (Proceso == "Nuevo") {
              MaestroExiste(AlmacenEntidadesFinancieras, "StrIdEntidad", "StrDescripcion", data.component._changedValue);
          }
      }

    }).dxValidator({
        validationGroup: ValidarGestionEntidadesFinancieras,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el código de la Entidad Financiera"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código de la Entidad Financiera no puede ser mayor a 50 caracteres"
        }]
    });


    $("#txtEntidadFinanciera_Descripcion").dxTextBox({
        tabIndex: 23101481,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_EntidadFinanciera_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionEntidadesFinancieras,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción del a Entidad Financiera"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción de la Entidad Financiera no puede ser mayor a 50 caracteres"
        }]
    });

    $("#txtEntidadFinanciera_CodigoAch").dxTextBox({
        tabIndex: 23101482,
        name: "Ach Cenit",
        onValueChanged: function (data) {
            Datos_EntidadFinanciera_StrCodigoAch = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionEntidadesFinancieras,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El Ach Cenit de la Entidades Financieras no puede ser mayor a 50 caracteres"
        }]
    });

    $("#txtEntidadFinanciera_CodigoAch1").dxTextBox({
        tabIndex: 23101483,
        name: "Ach Colombia",
        onValueChanged: function (data) {
            Datos_EntidadFinanciera_StrCodigoAch1 = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionEntidadesFinancieras,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El Ach Colombia de la Entidades Financieras no puede ser mayor a 50 caracteres"
        }]
    });


    ////Botón guardar
    $("#BtnActualizarEntidadFinanciera").dxButton({
        tabIndex: 23101484,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionEntidadesFinancieras,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarEntidadesFinancieras();
            }
        }
    });

    $("#BtnCancelarEntidadFinanciera").dxButton({
        tabIndex: 23101485,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlgridEntidadesFinancieras").show();
            $("#PnlGestionEntidadesFinancieras").hide();
        }
    });


    //Guardar EntidadesFinancieras
    function GuardarEntidadesFinancieras() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjEntidadesFinancieras = ({

                StrIdEntidad: Datos_EntidadFinanciera_StrIdEntidad,
                StrDescripcion: Datos_EntidadFinanciera_StrDescripcion,
                StrCodigoAch: Datos_EntidadFinanciera_StrCodigoAch,
                StrCodigoAch1: Datos_EntidadFinanciera_StrCodigoAch1,
                IdSeguridad: Datos_EntidadFinanciera_IdSeguridad

            });

            SrvEntidadesFinancieras.Guardar(ObjEntidadesFinancieras).then(function (data) {


                var nuevoEntidadFinanciera = [
                                {
                                    StrIdEntidad: Datos_EntidadFinanciera_StrIdEntidad,
                                    StrDescripcion: Datos_EntidadFinanciera_StrDescripcion,
                                    StrCodigoAch: Datos_EntidadFinanciera_StrCodigoAch,
                                    StrCodigoAch1: Datos_EntidadFinanciera_StrCodigoAch1,
                                    IdSeguridad: Datos_EntidadFinanciera_IdSeguridad

                                }];
                CodigoEntidadesFinancierasGlobal = data.Datos.StrIdEntidad;
                $rootScope.cargarEntidadesFinancieras(nuevoEntidadFinanciera);
                FocoRegistro(data.Datos.StrIdEntidad);
                $("#gridEntidadesFinancieras").dxDataGrid("instance").refresh();
                $("#gridEntidadesFinancieras").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_EntidadesFinancieras');
                $("#PnlgridEntidadesFinancieras").show();
                $("#PnlGestionEntidadesFinancieras").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtIdEntidad').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjEntidadesFinancieras = ({

                StrIdEntidad: Datos_EntidadFinanciera_StrIdEntidad,
                StrDescripcion: Datos_EntidadFinanciera_StrDescripcion,
                StrCodigoAch: Datos_EntidadFinanciera_StrCodigoAch,
                StrCodigoAch1: Datos_EntidadFinanciera_StrCodigoAch1,
                IdSeguridad: Datos_EntidadFinanciera_IdSeguridad

            });

            SrvEntidadesFinancieras.Editar(ObjEntidadesFinancieras, CodigoEntidadesFinancierasGlobal).then(function (data) {

                var EntidadesFinancierasActualizado =


                                {
                                    StrIdEntidad: Datos_EntidadFinanciera_StrIdEntidad,
                                    StrDescripcion: Datos_EntidadFinanciera_StrDescripcion,
                                    StrCodigoAch: Datos_EntidadFinanciera_StrCodigoAch,
                                    StrCodigoAch1: Datos_EntidadFinanciera_StrCodigoAch1,
                                    IdSeguridad: Datos_EntidadFinanciera_IdSeguridad
                                }



                //Si solo cambio datos del EntidadesFinancieras, entonces solo hacemos update
                AlmacenEntidadesFinancieras.push([{
                    type: "update",
                    key: data.Datos.StrIdEntidad,
                    data: EntidadesFinancierasActualizado
                }]);

                LimpiarEntidadesFinancieras();
                FocoRegistro(data.Datos.StrIdEntidad);
                $("#gridEntidadesFinancieras").dxDataGrid("instance").refresh();
                $("#gridEntidadesFinancieras").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_EntidadesFinancieras');
                $("#PnlgridEntidadesFinancieras").show();
                $("#PnlGestionEntidadesFinancieras").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtIdEntidad').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridEntidadesFinancieras").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoEntidadFinanciera = function () {
        LimpiarEntidadesFinancieras();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdEntidad"]').attr('id', 'txtIdEntidadfoco');
        setTimeout(function () {
            $('#txtIdEntidadfoco').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarEntidadesFinancieras = function (data) {
        CodigoEntidadesFinancierasGlobal = data.StrIdEntidad;
        $("#txtIdEntidad").dxTextBox({ value: data.StrIdEntidad });
        $("#txtEntidadFinanciera_Descripcion").dxTextBox({ value: data.StrDescripcion });
        $("#txtEntidadFinanciera_CodigoAch").dxTextBox({ value: data.StrCodigoAch });
        $("#txtEntidadFinanciera_CodigoAch1").dxTextBox({ value: data.StrCodigoAch1 });


        Proceso = "Editar";
        //Deshabilitamos el control de cógido
        $("#txtIdEntidad").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);
    }



    //Limpia la pantalla para crear nuevo registro
    LimpiarEntidadesFinancieras = function () {
        $("#txtIdEntidad").dxTextBox({ value: "" });
        $("#txtIdEntidad").dxTextBox({ disabled: false });
        $("#txtEntidadFinanciera_Descripcion").dxTextBox({ value: "" });
        $("#txtEntidadFinanciera_CodigoAch").dxTextBox({ value: "" });
        $("#txtEntidadFinanciera_CodigoAch1").dxTextBox({ value: "" });


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }


    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoEntidadesFinancierasGlobal != undefined && CodigoEntidadesFinancierasGlobal != "") {
                AlmacenEntidadesFinancieras.byKey(CodigoEntidadesFinancierasGlobal)
                    .done(function (data) {
                        //abrirModal('modal_EntidadesFinancieras');
                        $("#PnlgridEntidadesFinancieras").hide();
                        $("#PnlGestionEntidadesFinancieras").show();
                        $rootScope.editarEntidadesFinancieras(data);
                    })
                    .fail(function (error) {
                        console.log(error);
                    });
            }
        }

    });



});

//Gestionar consulta y edición
function EntidadesFinancierasIrAConsulta() {
    $("#PnlgridEntidadesFinancieras").show();
    $("#PnlGestionEntidadesFinancieras").hide();
}

function EntidadesFinancierasIrAGestion() {
    $("#PnlgridEntidadesFinancieras").hide();
    $("#PnlGestionEntidadesFinancieras").show();
}
