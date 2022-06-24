SubCentrosCostos_Storage = [];
AlmacenSubCentrosCostos = new DevExpress.data.ArrayStore({
    key: "StrIdSubCCosto",

    data: SubCentrosCostos_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaSubCentrosCostosController', function ConsultaSubCentrosCostosController($scope, $rootScope, $location, SrvSubCentrosCostos) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de SubCentros de Costos");
    $('#lblRutaPagina').text("SubCentrosCostos");

    ObtenerSubCentrosCostos();

    function ObtenerSubCentrosCostos() {
        SubCentrosCostos_Storage = [];

        SrvSubCentrosCostos.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenSubCentrosCostos = new DevExpress.data.ArrayStore({
                key: "StrIdSubCCosto",
                data: response.Datos
            });

            //Cargar Grid
            $("#gridSubCentrosCostos").dxDataGrid({
                dataSource: {
                    store: AlmacenSubCentrosCostos,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "SubCentrosCostos",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "StrIdSubCCosto",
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
                    $("#gridSubCentrosCostos").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerSubCentrosCostos();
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
                                            SubCentrosCostosIrAGestion();
                                            $rootScope.nuevoSubCentroCosto();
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
                                ObtenerSubCentrosCostos();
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
                                SubCentrosCostosIrAGestion();
                                $rootScope.nuevoSubCentroCosto();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoSubCentroCostoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridSubCentrosCostos").dxDataGrid("instance").refresh();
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
                                        SubCentrosCostosIrAGestion();
                                        var data =
                                        {
                                            StrIdSubCCosto: options.data.StrIdSubCCosto,
                                            StrDescripcion: options.data.StrDescripcion,
                                            IntEstado: options.data.IntEstado,

                                        };
                                        $rootScope.editarSubCentroCosto(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdSubCCosto + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarSubCentroCosto, options.data.StrIdSubCCosto);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }
                },

                {
                    dataField: "StrIdSubCCosto",
                    caption: "Codigo",
                    dataType: "string",
                    width: "50%",
                },
                {
                    dataField: "StrDescripcion",
                    caption: "Descripcion",
                    dataType: "string",
                }
                ]



            });


        });



    }

    function CargarSubCentrosCostos(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenSubCentrosCostos.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoSubCentroCosto;
    //Consultar SubCentrosCostos
    $rootScope.consultarSubCentrosCostos = function (data) {
        SubCentrosCostos = data;
        $rootScope.cargarSubCentrosCostos(SubCentrosCostos);
        $("#gridSubCentrosCostos").dxDataGrid({
            dataSource: {
                store: AlmacenSubCentrosCostos,
                reshapeOnPush: true
            }
        });
        $("#gridSubCentrosCostos").dxDataGrid("instance").refresh();

    }
    //Eliminar SubCentroCosto
    $rootScope.EliminarSubCentroCosto = function (SubCentroCosto) {
        SrvSubCentrosCostos.Eliminar(SubCentroCosto).then(function (data) {
            AlmacenSubCentrosCostos.push([{
                type: "remove",
                key: SubCentroCosto
            }]);

            $("#gridSubCentrosCostos").dxDataGrid("instance").refresh();
        });
    }
    //Boton actualizar
    $("#BtnActualizarSubCentroCosto").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerSubCentrosCostos();
        }
    });
    //Carga los Datos al array
    $rootScope.cargarSubCentrosCostos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                SubCentrosCostos_Storage = d;
                AlmacenSubCentrosCostos.push([{ type: "insert", data: SubCentrosCostos_Storage }]);
            });
        }
    }

});

//Controlador de gestión del SubCentro de Costo
app.controller('GestionSubCentrosCostosController', function GestionSubCentrosCostosController($scope, $rootScope, $location, SrvSubCentrosCostos) {
    var Datos_SubCentroCosto_StrIdSubCCosto;
    var Datos_SubCentroCosto_StrDescripcion;
    var Datos_SubCentroCosto_IntEstado,
        Datos_SubCentroCosto_IdSeguridad = "";

    var ValidarGestionSubCentrosCostos = "ValidarGestionSubCentrosCostos";
    $("#summary_SubCentrosCostos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionSubCentrosCostos
	});

    $("#txtSubCentroCosto_Codigo").dxTextBox({
        tabIndex: 23101390,
        accessKey: "StrIdSubCCosto",
        onValueChanged: function (data) {
            Datos_SubCentroCosto_StrIdSubCCosto = data.value;
        }
		, onFocusOut: function (data) {
		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenSubCentrosCostos, "StrIdSubCCosto", "StrDescripcion", data.component._changedValue);
		    }
		}

    }).dxValidator({
        validationGroup: ValidarGestionSubCentrosCostos,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el código de la Centro de Costo"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código de la Centro de Costo no puede ser mayor a 50 caracteres"
        }]
    });

    $("#txtSubCentroCosto_Codigo").focus();
    $("#txtSubCentroCosto_Descripcion").dxTextBox({
        tabIndex: 23101391,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_SubCentroCosto_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionSubCentrosCostos,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción del SubCentro de Costo"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción del SubCentro de Costo no puede ser mayor a 50 caracteres"
        }]
    });


    $("#txtSubCentroCosto_Estado").dxCheckBox({
        tabIndex: 23101392,
        text: 'Activo',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_SubCentroCosto_IntEstado = data.value;
        }
    });


    //Botón guardar
    $("#BtnActualizarSubCentroCosto").dxButton({
        tabIndex: 23101393,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionSubCentrosCostos,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarSubCentroCosto();
            }
        }
    });

    // Botón Cancelar
    $("#BtnCancelarSubCentroCosto").dxButton({
        tabIndex: 23101394,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlGridSubCentrosCostos").show();
            $("#PnlGestionSubCentrosCostos").hide();
        }
    });

    //Guardar SubCentroCosto


    function GuardarSubCentroCosto() {
        SrvSubCentrosCostos.Obtener(CodigoSubCentroCostoGlobal).then(function (data) {

            //Nuevo
            if (Proceso == "Nuevo") {
                var ObjSubCentroCosto = ({
                    StrIdSubCCosto: Datos_SubCentroCosto_StrIdSubCCosto,
                    StrDescripcion: Datos_SubCentroCosto_StrDescripcion,
                    IntEstado: Datos_SubCentroCosto_IntEstado,
                    IdSeguridad: data.Datos.IdSeguridad

                });

                SrvSubCentrosCostos.Guardar(ObjSubCentroCosto).then(function (data) {


                    var NuevoSubCentroCosto = [
                                    {
                                        StrIdSubCCosto: Datos_SubCentroCosto_StrIdSubCCosto,
                                        StrDescripcion: Datos_SubCentroCosto_StrDescripcion,
                                        IntEstado: Datos_SubCentroCosto_IntEstado,
                                        IdSeguridad: data.Datos.IdSeguridad

                                    }];
                    CodigoSubCentroCostoGlobal = data.Datos.StrIdSubCCosto;
                    $rootScope.cargarSubCentrosCostos(NuevoSubCentroCosto);
                    FocoRegistro(data.Datos.StrIdSubCCosto);
                    $("#gridSubCentrosCostos").dxDataGrid("instance").refresh();
                    $("#gridSubCentrosCostos").dxDataGrid("instance").focus();

                    //Cierro la vista modal
                    //cerrarModal('modal_SubCentrosCostos');
                    $("#PnlGridSubCentrosCostos").show();
                    $("#PnlGestionSubCentrosCostos").hide();
                    LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                }, function (response) {
                    $('#txtSubCentroCosto_Codigo').focus();
                });
            }
            //Editar
            if (Proceso == "Editar") {

                var ObjSubCentroCosto = ({
                    StrIdSubCCosto: Datos_SubCentroCosto_StrIdSubCCosto,
                    StrDescripcion: Datos_SubCentroCosto_StrDescripcion,
                    IntEstado: Datos_SubCentroCosto_IntEstado,
                    IdSeguridad: data.Datos.IdSeguridad

                });

                SrvSubCentrosCostos.Editar(ObjSubCentroCosto, CodigoSubCentroCostoGlobal).then(function (data) {

                    var SubCentroCostoActualizado =


                                    {
                                        StrIdSubCCosto: Datos_SubCentroCosto_StrIdSubCCosto,
                                        StrDescripcion: Datos_SubCentroCosto_StrDescripcion,
                                        IntEstado: Datos_SubCentroCosto_IntEstado,
                                        IdSeguridad: data.Datos.IdSeguridad

                                    }



                    //Si solo cambio datos del SubCentro de Costo, entonces solo hacemos update
                    AlmacenSubCentrosCostos.push([{
                        type: "update",
                        key: data.Datos.StrIdSubCCosto,
                        data: SubCentroCostoActualizado
                    }]);

                    limpiarSubCentroCosto();
                    FocoRegistro(data.Datos.StrIdSubCCosto);
                    $("#gridSubCentrosCostos").dxDataGrid("instance").refresh();
                    $("#gridSubCentrosCostos").dxDataGrid("instance").focus();
                    //Cierro la vista modal				
                    //cerrarModal('modal_SubCentrosCostos');
                    $("#PnlGridSubCentrosCostos").show();
                    $("#PnlGestionSubCentrosCostos").hide();
                    LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                }, function (response) {
                    $('#txtSubCentroCosto_Codigo').focus();
                });
            }
        })
    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridSubCentrosCostos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoSubCentroCosto = function () {
        limpiarSubCentroCosto();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdSubCCosto"]').attr('id', 'txtSubCentroCosto_Codigofocus');
        setTimeout(function () {
            $('#txtSubCentroCosto_Codigofocus').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarSubCentroCosto = function (data) {
        CodigoSubCentroCostoGlobal = data.StrIdSubCCosto;
        $("#txtSubCentroCosto_Codigo").dxTextBox({ value: data.StrIdSubCCosto });
        $("#txtSubCentroCosto_Descripcion").dxTextBox({ value: data.StrDescripcion })
        $("#txtSubCentroCosto_Estado").dxCheckBox({ value: data.IntEstado });
        Proceso = "Editar";
        //Deshabilitamos el control de cogido
        $("#txtSubCentroCosto_Codigo").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);
    }

    //Limpia la pantalla para crear nuevo registro
    limpiarSubCentroCosto = function () {
        $("#txtSubCentroCosto_Codigo").dxTextBox({ disabled: false });
        $("#txtSubCentroCosto_Codigo").dxTextBox({ value: "" });
        $("#txtSubCentroCosto_Descripcion").dxTextBox({ value: "" });
        $("#txtSubCentroCosto_Estado").dxCheckBox({ value: false });
        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }



    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoSubCentroCostoGlobal != undefined && CodigoSubCentroCostoGlobal != "") {
                AlmacenSubCentrosCostos.byKey(CodigoSubCentroCostoGlobal)
					.done(function (data) {
					    //abrirModal('modal_SubCentrosCostos');
					    $("#PnlGridSubCentrosCostos").hide();
					    $("#PnlGestionSubCentrosCostos").show();
					    $rootScope.editarSubCentroCosto(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }

    });



});

//Gestionar consulta y edición
function SubCentrosCostosIrAConsulta() {
    $("#PnlGridSubCentrosCostos").show();
    $("#PnlGestionSubCentrosCostos").hide();
}

function SubCentrosCostosIrAGestion() {
    $("#PnlGridSubCentrosCostos").hide();
    $("#PnlGestionSubCentrosCostos").show();
}
