TarifasCree_Storage = [];
AlmacenTarifasCree = new DevExpress.data.ArrayStore({
    key: "IntIdTarifaCree",

    data: TarifasCree_Storage
});
//Controlador de Consulta de Grid
app.controller('ConsultaTarifasCreeController', function ConsultaTarifasCreeController($scope, $rootScope, $location, SrvTarifasCree) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Tarifas Cree");
    $('#lblRutaPagina').text("TarifasCree");

    ObtenerTarifasCree();

    function ObtenerTarifasCree() {
        TarifasCree_Storage = [];

        SrvTarifasCree.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenTarifasCree = new DevExpress.data.ArrayStore({
                key: "IntIdTarifaCree",
                data: response.Datos
            });

            //Cargar Grid gridTarifasCree
            $("#gridTarifasCree").dxDataGrid({
                dataSource: {
                    store: AlmacenTarifasCree,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "TarifasCree",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "IntIdTarifaCree",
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
                    $("#gridTarifasCree").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerTarifasCree();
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
                                            TarifasCreeIrAGestion();
                                            $rootScope.nuevoTarifaCree();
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
                                ObtenerTarifasCree();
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
                                TarifasCreeIrAGestion();
                                $rootscope.nuevoTarifaCree();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoTarifasCreeGlobal = e.row.key;
                    } catch (e) {
                        $("#gridTarifasCree").dxDataGrid("instance").refresh();
                    }
                },
                columns: [
                {
                    caption: "Gestión",
                    width: "auto",
                    cellTemplate: function (container, options) {

                        //Agregar = options.data.Ingresar;

                        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
                        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

                        $("<div>")
                            .append(
                                $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {
                                        TarifasCreeIrAGestion();
                                        var data =
                                        {
                                            IntIdTarifaCree: options.data.IntIdTarifaCree,
                                            StrDescripcion: options.data.StrDescripcion,
                                            IntPorTar: options.data.IntPorTar,
                                            IdSeguridad: options.data.IdSeguridad

                                        };
                                        $rootScope.editarTarifasCree(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.IntIdTarifaCree + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTarifaCree, options.data.IntIdTarifaCree);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }
                },

                {
                    dataField: "IntIdTarifaCree",
                    caption: "Codigo",
                    dataType: "string",
                    width: "20%",
                },
                {
                    caption: "Descripción",
                    dataField: "StrDescripcion",
                    dataType: "string"
                }, {
                    caption: "Tarifa",
                    dataField: "IntPorTar",
                    format: {
                        type: "percent",
                        precision: ptro_gen_porcentaje_decimales,
                    },
                }

                ]

            });


        });

    }

    function CargarTarifasCree(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenTarifasCree.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoTarifasCree;
    //Consultar TarifasCree
    $rootScope.consultarTarifasCree = function (data) {
        TarifasCree = data;
        $rootScope.cargarTarifasCree(TarifasCree);
        $("#gridTarifasCree").dxDataGrid({
            dataSource: {
                store: AlmacenTarifasCree,
                reshapeOnPush: true
            }
        });
        $("#gridTarifasCree").dxDataGrid("instance").refresh();

    }
    //Eliminar TarifasCree
    $rootScope.EliminarTarifaCree = function (TarifasCree) {
        SrvTarifasCree.Eliminar(TarifasCree).then(function (dato) {
            AlmacenTarifasCree.push([{
                type: "remove",
                key: TarifasCree
            }]);

            $("#gridTarifasCree").dxDataGrid("instance").refresh();
        });
    }

    //Boton actualizar
    $("#BtnGuardarTarifaCree").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerTarifasCree();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarTarifasCree = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                TarifasCree_Storage = d;
                AlmacenTarifasCree.push([{ type: "insert", data: TarifasCree_Storage }]);
            });
        }
    }

});

//Controlador de gestión del TarifasCree
app.controller('GestionTarifasCreeController', function GestionTarifasCreeController($scope, $rootScope, $location, SrvTarifasCree) {
    var
        Datos_TarifaCree_IntIdTarifaCree = 0,
        Datos_TarifaCree_StrDescripcion = "",
        Datos_TarifaCree_IntPorTar = 0,
        Datos_TarifaCree_IdSeguridad = "";


    var ValidarGestionTarifasCree = "ValidarGestionTarifasCree";
    $("#summary_TarifasCree").dxValidationSummary(
	{
	    validationGroup: ValidarGestionTarifasCree
	});

    $("#txtTarifaCree_Id").dxNumberBox({
        tabIndex: 231014930,
        accessKey: "IntIdTarifaCree",
        onValueChanged: function (data) {
            Datos_TarifaCree_IntIdTarifaCree = data.value;
        }
		, onFocusOut: function (data) {
		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenTarifasCree, "IntIdTarifaCree", "StrDescripcion", data.component._changedValue);
		    }
		}
    }).dxValidator({
        validationGroup: ValidarGestionTarifasCree,
        validationRules: [{
            type: "required",
            message: "Debe indicar el código"
        }, {
            type: "stringLength",
            max:  50,
            min: 1,
            message: "El código no puede ser mayor a 50 caracteres"
        }]
    });


    $("#txtTarifaCree_Descripcion").dxTextBox({
        tabIndex: 231014931,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_TarifaCree_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionTarifasCree,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción no puede ser mayor a 50 caracteres"
        }]
    });

    $("#txtTarifaCree_PorTar").dxNumberBox({
        tabIndex: 231014932,
        value: 0,
        max: 100,
        min: 0,
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        onValueChanged: function (data) {
            Datos_TarifaCree_IntPorTar = data.value;
        }
    });

    //Botoón guardar
    $("#BtnGuardarTarifaCree").dxButton({
        tabIndex: 231014933,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionTarifasCree,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarTarifasCree();
            }
        }

    });

    $("#BtnCancelarTarifaCree").dxButton({
        tabIndex: 231014934,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlgridTarifasCree").show();
            $("#PnlGestionTarifasCree").hide();
        }
    });


    //Guardar TarifasCree
    function GuardarTarifasCree() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjTarifasCree = ({

                IntIdTarifaCree: Datos_TarifaCree_IntIdTarifaCree,
                StrDescripcion: Datos_TarifaCree_StrDescripcion,
                IntPorTar: Datos_TarifaCree_IntPorTar,
                IdSeguridad: Datos_TarifaCree_IdSeguridad

            });

            SrvTarifasCree.Guardar(ObjTarifasCree).then(function (data) {


                var nuevoTarifaCree = [
                                {
                                    IntIdTarifaCree: Datos_TarifaCree_IntIdTarifaCree,
                                    StrDescripcion: Datos_TarifaCree_StrDescripcion,
                                    IntPorTar: Datos_TarifaCree_IntPorTar,
                                    IdSeguridad: Datos_TarifaCree_IdSeguridad

                                }];
                CodigoTarifasCreeGlobal = data.Datos.IntIdTarifaCree;
                $rootScope.cargarTarifasCree(nuevoTarifaCree);
                FocoRegistro(data.Datos.IntIdTarifaCree);
                $("#gridTarifasCree").dxDataGrid("instance").refresh();
                $("#gridTarifasCree").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_TarifasCree');
                $("#PnlgridTarifasCree").show();
                $("#PnlGestionTarifasCree").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtTarifaCree_Id').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjTarifasCree = ({

                IntIdTarifaCree: Datos_TarifaCree_IntIdTarifaCree,
                StrDescripcion: Datos_TarifaCree_StrDescripcion,
                IntPorTar: Datos_TarifaCree_IntPorTar,
                IdSeguridad: Datos_TarifaCree_IdSeguridad

            });

            SrvTarifasCree.Editar(ObjTarifasCree, CodigoTarifasCreeGlobal).then(function (data) {

                var TarifasCreeActualizado =


                                {
                                    IntIdTarifaCree: Datos_TarifaCree_IntIdTarifaCree,
                                    StrDescripcion: Datos_TarifaCree_StrDescripcion,
                                    IntPorTar: Datos_TarifaCree_IntPorTar,
                                    IdSeguridad: Datos_TarifaCree_IdSeguridad
                                }



                //Si solo cambio datos del TarifasCree, entonces solo hacemos update
                AlmacenTarifasCree.push([{
                    type: "update",
                    key: data.Datos.IntIdTarifaCree,
                    data: TarifasCreeActualizado
                }]);

                LimpiarTarifasCree();
                FocoRegistro(data.Datos.IntIdTarifaCree);
                $("#gridTarifasCree").dxDataGrid("instance").refresh();
                $("#gridTarifasCree").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_TarifasCree');
                $("#PnlgridTarifasCree").show();
                $("#PnlGestionTarifasCree").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtTarifaCree_Id').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridTarifasCree").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoTarifaCree = function () {
        LimpiarTarifasCree();
        Proceso = "Nuevo";
        $('input[accesskey="IntIdTarifaCree"]').attr('id', 'txtTarifaCree_Idfoco');
        setTimeout(function () {
            $('#txtTarifaCree_Idfoco').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarTarifasCree = function (data) {
        CodigoTarifasCreeGlobal = data.IntIdTarifaCree;
        $("#txtTarifaCree_Id").dxNumberBox({ value: data.IntIdTarifaCree });
        $("#txtTarifaCree_Descripcion").dxTextBox({ value: data.StrDescripcion });
        $("#txtTarifaCree_PorTar").dxNumberBox({ value: data.IntPorTar });


        Proceso = "Editar";
        //Deshabilitamos el control de cógido
        $("#txtTarifaCree_Id").dxNumberBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);
    }



    //Limpia la pantalla para crear nuevo registro
    LimpiarTarifasCree = function () {
        $("#txtTarifaCree_Id").dxNumberBox({ value: "" });
        $("#txtTarifaCree_Id").dxNumberBox({ disabled: false });
        $("#txtTarifaCree_Descripcion").dxTextBox({ value: "" });
        $("#txtTarifaCree_PorTar").dxNumberBox({ value: 0})
        


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }


    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoTarifasCreeGlobal != undefined && CodigoTarifasCreeGlobal != "") {
                AlmacenTarifasCree.byKey(CodigoTarifasCreeGlobal)
                    .done(function (data) {
                        //abrirModal('modal_TarifasCree');
                        $("#PnlgridTarifasCree").hide();
                        $("#PnlGestionTarifasCree").show();
                        $rootScope.editarTarifasCree(data);
                    })
                    .fail(function (error) {
                        console.log(error);
                    });
            }
        }

    });



});

//Gestionar consulta y edición
function TarifasCreeIrAConsulta() {
    $("#PnlgridTarifasCree").show();
    $("#PnlGestionTarifasCree").hide();
}

function TarifasCreeIrAGestion() {
    $("#PnlgridTarifasCree").hide();
    $("#PnlGestionTarifasCree").show();
}
