TiposTerceros_Storage = [];
AlmacenTiposTerceros = new DevExpress.data.ArrayStore({
    key: "IntIdTipoTercero",

    data: TiposTerceros_Storage
});
//Controlador de Consulta de Grid
app.controller('ConsultaTiposTercerosController', function ConsultaTiposTercerosController($scope, $rootScope, $location, SrvTiposTerceros) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Tipos de Terceros");
    $('#lblRutaPagina').text("TiposTerceros");

    ObtenerTiposTerceros();

    function ObtenerTiposTerceros() {
        TiposTerceros_Storage = [];

        SrvTiposTerceros.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenTiposTerceros = new DevExpress.data.ArrayStore({
                key: "IntIdTipoTercero",
                data: response.Datos
            });

            //Cargar Grid gridTiposTerceros
            $("#gridTiposTerceros").dxDataGrid({
                dataSource: {
                    store: AlmacenTiposTerceros,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "TiposTerceros",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "IntIdTipoTercero",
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
                    $("#gridTiposTerceros").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerTiposTerceros();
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
                                            TiposTercerosIrAGestion();
                                            $rootScope.nuevoTiposTerceros();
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
                                ObtenerTiposTerceros();
                            }
                        }
                    },
                    {
                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "add", elementAttr: { title: "Nuevo" },
                            onClick: function () {
                                TiposTercerosIrAGestion();
                                $rootscope.nuevoTiposTerceros();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoTiposTercerosGlobal = e.row.key;
                    } catch (e) {
                        $("#gridTiposTerceros").dxDataGrid("instance").refresh();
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
                                        TiposTercerosIrAGestion();
                                        var data =
                                        {
                                            IntIdTipoTercero: options.data.IntIdTipoTercero,
                                            StrDescripcion: options.data.StrDescripcion,
                                            IntPrecio: options.data.IntPrecio,
                                            IntDiasBloqueoCartera: options.data.IntDiasBloqueoCartera,
                                            IdSeguridad: options.data.IdSeguridad

                                        };
                                        $rootScope.editarTiposTerceros(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.IntIdTipoTercero + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTiposTerceros, options.data.IntIdTipoTercero);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }
                },

                {
                    dataField: "IntIdTipoTercero",
                    caption: "Codigo",
                    dataType: "string",
                    width: "20%",
                },
                {
                    caption: "Descripción",
                    dataField: "StrDescripcion",
                    dataType: "string"
                }, 
                {
                    caption: "Lista Precio",
                    dataField: "IntPrecio",
                    dataType: "int"
                }

                ]

            });


        });

    }

    function CargarTiposTerceros(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenTiposTerceros.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoTiposTerceros;
    //Consultar TiposTerceros
    $rootScope.consultarTiposTerceros = function (data) {
        TiposTerceros = data;
        $rootScope.cargarTiposTerceros(TiposTerceros);
        $("#gridTiposTerceros").dxDataGrid({
            dataSource: {
                store: AlmacenTiposTerceros,
                reshapeOnPush: true
            }
        });
        $("#gridTiposTerceros").dxDataGrid("instance").refresh();

    }
    //Eliminar TiposTerceros
    $rootScope.EliminarTiposTerceros = function (TiposTerceros) {
        SrvTiposTerceros.Eliminar(TiposTerceros).then(function (dato) {
            AlmacenTiposTerceros.push([{
                type: "remove",
                key: TiposTerceros
            }]);

            $("#gridTiposTerceros").dxDataGrid("instance").refresh();
        });
    }

    //Boton actualizar
    $("#BtnActualizarTipoTerceros").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerTiposTerceros();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarTiposTerceros = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                TiposTerceros_Storage = d;
                AlmacenTiposTerceros.push([{ type: "insert", data: TiposTerceros_Storage }]);
            });
        }
    }

});

//Controlador de gestión del TiposTerceros
app.controller('GestionTiposTercerosController', function GestionTiposTercerosController($scope, $rootScope, $location, SrvTiposTerceros, SrvComboTabla, SrvDatosFijos) {
    var
        Datos_TipoTercero_IntIdTipoTercero = 0,
        Datos_TipoTercero_StrDescripcion = "",
        Datos_TipoTercero_IntPrecio = 0,
        Datos_TipoTercero_IntDiasBloqueoCartera = 0,
        Datos_TipoTercero_IdSeguridad;


    var ValidarGestionTiposTerceros = "ValidarGestionTiposTerceros";
    $("#summary_TiposTerceros").dxValidationSummary(
	{
	    validationGroup: ValidarGestionTiposTerceros
	});


    /*Campos del maestro con sus validaciones*/
    $("#txtIntIdTipoTercero").dxTextBox({
        tabIndex: 23101210,
        //index: 101431000,
        accessKey: "IntIdTipoTercero",
        onValueChanged: function (data) {
            Datos_TipoTercero_IntIdTipoTercero = data.value;
        }
		, onFocusOut: function (data) {
		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenTiposTerceros, "IntIdTipoTercero", "StrDescripcion", data.component._changedValue);
		    }
		}

    }).dxValidator({
        validationGroup: ValidarGestionTiposTerceros,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el código del Tipo de Terceros"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código del Tipo de Terceros no puede ser mayor a 50 caracteres"
        }]
    });


    $("#txtTipoTerceros_Descripcion").dxTextBox({
        tabIndex: 23101211,
        //index: 101431001,
        name: "Descripcion",
        onValueChanged: function (data) {
            Datos_TipoTercero_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionTiposTerceros,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción del Tipo de Terceros"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción del Tipo de Terceros no puede ser mayor a 50 caracteres"
        }]
    });


    SrvDatosFijos.ConsultarTiposTerceros().then(function (Datos) {
        Datos_TipoTercero_IntPrecio = Datos;
        $("#txtTipoTerceros_Tipo").dxSelectBox({
            tabIndex: 23101212,
            //index: 101431002,
            dataSource: Datos,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            searchEnabled: true,
            onValueChanged: function (data) {
                Datos_TipoTercero_IntPrecio = data.value;

            }
        });

    });


    $("#txtTipoTerceros_Dias").dxNumberBox({
        tabIndex: 23101213,
        //index: 101431003,
        format: {
            name: "Valor",
            type: "decimal",
        },
        inputAttr: {
            style: "text-align: right;",
        },
        onValueChanged: function (data) {
            Datos_TipoTercero_IntDiasBloqueoCartera = data.value;
        }
    });



    //Botón guardar
    $("#BtnActualizarTipoTerceros").dxButton({
        tabIndex: 23101214,
        //index: 1014310014,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionTiposTerceros,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarTiposTerceros();
            }
        }
    });

    $("#BtnCancelarTipoTerceros").dxButton({
        tabIndex: 23101215,
        //index: 1014310015,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlgridTiposTerceros").show();
            $("#PnlGestionTiposTerceros").hide();
        }
    });

    //Guardar TiposTerceros
    function GuardarTiposTerceros() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjTiposTerceros = ({

                IntIdTipoTercero: Datos_TipoTercero_IntIdTipoTercero,
                StrDescripcion: Datos_TipoTercero_StrDescripcion,
                IntPrecio: Datos_TipoTercero_IntPrecio,
                IntDiasBloqueoCartera: Datos_TipoTercero_IntDiasBloqueoCartera,
                IdSeguridad: Datos_TipoTercero_IdSeguridad

            });

            SrvTiposTerceros.Guardar(ObjTiposTerceros).then(function (data) {


                var nuevoTiposTerceros = [
                                {
                                    IntIdTipoTercero: Datos_TipoTercero_IntIdTipoTercero,
                                    StrDescripcion: Datos_TipoTercero_StrDescripcion,
                                    IntPrecio: Datos_TipoTercero_IntPrecio,
                                    IntDiasBloqueoCartera: Datos_TipoTercero_IntDiasBloqueoCartera,
                                    IdSeguridad: Datos_TipoTercero_IdSeguridad

                                }];
                CodigoTiposTercerosGlobal = data.Datos.IntIdTipoTercero;
                $rootScope.cargarTiposTerceros(nuevoTiposTerceros);
                FocoRegistro(data.Datos.IntIdTipoTercero);
                $("#gridTiposTerceros").dxDataGrid("instance").refresh();
                $("#gridTiposTerceros").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_TiposTerceros');
                $("#PnlgridTiposTerceros").show();
                $("#PnlGestionTiposTerceros").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtIntIdTipoTercero').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjTiposTerceros = ({

                IntIdTipoTercero: Datos_TipoTercero_IntIdTipoTercero,
                StrDescripcion: Datos_TipoTercero_StrDescripcion,
                IntPrecio: Datos_TipoTercero_IntPrecio,
                IntDiasBloqueoCartera: Datos_TipoTercero_IntDiasBloqueoCartera,
                IdSeguridad: Datos_TipoTercero_IdSeguridad

            });

            SrvTiposTerceros.Editar(ObjTiposTerceros, CodigoTiposTercerosGlobal).then(function (data) {

                var TiposTercerosActualizado =


                                {
                                    IntIdTipoTercero: Datos_TipoTercero_IntIdTipoTercero,
                                    StrDescripcion: Datos_TipoTercero_StrDescripcion,
                                    IntPrecio: Datos_TipoTercero_IntPrecio,
                                    IntDiasBloqueoCartera: Datos_TipoTercero_IntDiasBloqueoCartera,
                                    IdSeguridad: Datos_TipoTercero_IdSeguridad
                                }



                //Si solo cambio datos del TiposTerceros, entonces solo hacemos update
                AlmacenTiposTerceros.push([{
                    type: "update",
                    key: data.Datos.IntIdTipoTercero,
                    data: TiposTercerosActualizado
                }]);

                LimpiarTiposTerceros();
                FocoRegistro(data.Datos.IntIdTipoTercero);
                $("#gridTiposTerceros").dxDataGrid("instance").refresh();
                $("#gridTiposTerceros").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_TiposTerceros');
                $("#PnlgridTiposTerceros").show();
                $("#PnlGestionTiposTerceros").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtIntIdTipoTercero').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridTiposTerceros").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoTiposTerceros = function () {
        LimpiarTiposTerceros();
        Proceso = "Nuevo";
        $('input[accesskey="IntIdTipoTercero"]').attr('id', 'txtIntIdTipoTercerofoco');
        setTimeout(function () {
            $('#txtIntIdTipoTercerofoco').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarTiposTerceros = function (data) {
        CodigoTiposTercerosGlobal = data.IntIdTipoTercero;
        $("#txtIntIdTipoTercero").dxTextBox({ value: data.IntIdTipoTercero });
        $("#txtTipoTerceros_Descripcion").dxTextBox({ value: data.StrDescripcion });
        $("#txtTipoTerceros_Tipo").dxSelectBox({ value: data.IntPrecio });
        $("#txtTipoTerceros_Dias").dxNumberBox({ value: data.IntDiasBloqueoCartera });



        Proceso = "Editar";
        //Deshabilitamos el control de cógido
        $("#txtIntIdTipoTercero").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="Descripcion"]').focus();
        }, 500);
    }



    //Limpia la pantalla para crear nuevo registro
    LimpiarTiposTerceros = function () {
        $("#txtIntIdTipoTercero").dxTextBox({ value: "" });
        $("#txtIntIdTipoTercero").dxTextBox({ disabled: false });
        $("#txtTipoTerceros_Descripcion").dxTextBox({ value: false });
        $("#txtTipoTerceros_Tipo").dxSelectBox({ value: "" });
        $("#txtTipoTerceros_Dias").dxNumberBox({ value: "" });


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }


    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoTiposTercerosGlobal != undefined && CodigoTiposTercerosGlobal != "") {
                AlmacenTiposTerceros.byKey(CodigoTiposTercerosGlobal)
                    .done(function (data) {
                        //abrirModal('modal_TiposTerceros');
                        $("#PnlgridTiposTerceros").hide();
                        $("#PnlGestionTiposTerceros").show();
                        $rootScope.editarTiposTerceros(data);
                    })
                    .fail(function (error) {
                        console.log(error);
                    });
            }
        }

    });



});




//Gestionar consulta y edición
function TiposTercerosIrAConsulta() {
    $("#PnlgridTiposTerceros").show();
    $("#PnlGestionTiposTerceros").hide();
}

function TiposTercerosIrAGestion() {
    $("#PnlgridTiposTerceros").hide();
    $("#PnlGestionTiposTerceros").show();
}
