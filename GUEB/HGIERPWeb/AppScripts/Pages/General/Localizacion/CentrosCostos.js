CentrosCostos_Storage = [];
AlmacenCentrosCostos = new DevExpress.data.ArrayStore({
    key: "StrIdCCosto",

    data: CentrosCostos_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaCentrosCostosController', function ConsultaCentrosCostosController($scope, $rootScope, $location, SrvCentrosCostos) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Centros de Costos");
    $('#lblRutaPagina').text("CentrosCostos");

    ObtenerCentrosCostos();

    function ObtenerCentrosCostos() {
        CentrosCostos_Storage = [];

        SrvCentrosCostos.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenCentrosCostos = new DevExpress.data.ArrayStore({
                key: "StrIdCCosto",
                data: response.Datos
            });

            //Cargar Grid
            $("#gridCentrosCostos").dxDataGrid({
                dataSource: {
                    store: AlmacenCentrosCostos,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "CentrosCostos",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "StrIdCCosto",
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
                    $("#gridCentrosCostos").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerCentrosCostos();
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
                                            CentrosCostosIrAGestion();
                                            $rootScope.nuevoCentroCosto();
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
                                ObtenerCentrosCostos();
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
                                CentrosCostosIrAGestion();
                                $rootScope.nuevoCentroCosto();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoCentroCostoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridCentrosCostos").dxDataGrid("instance").refresh();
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
                                        CentrosCostosIrAGestion();
                                        var data =
                                        {
                                            StrIdCCosto: options.data.StrIdCCosto,
                                            StrDescripcion: options.data.StrDescripcion,
                                            IntEstado: options.data.IntEstado,

                                        };
                                        $rootScope.editarCentroCosto(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdCCosto + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCentroCosto, options.data.StrIdCCosto);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }
                },

                {
                    dataField: "StrIdCCosto",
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

    function CargarCentrosCostos(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenCentrosCostos.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoCentroCosto;
    //Consultar CentrosCostos
    $rootScope.consultarCentrosCostos = function (data) {
        CentrosCostos = data;
        $rootScope.cargarCentrosCostos(CentrosCostos);
        $("#gridCentrosCostos").dxDataGrid({
            dataSource: {
                store: AlmacenCentrosCostos,
                reshapeOnPush: true
            }
        });
        $("#gridCentrosCostos").dxDataGrid("instance").refresh();

    }
    //Eliminar CentroCosto
    $rootScope.EliminarCentroCosto = function (CentroCosto) {
        SrvCentrosCostos.Eliminar(CentroCosto).then(function (data) {
            AlmacenCentrosCostos.push([{
                type: "remove",
                key: CentroCosto
            }]);

            $("#gridCentrosCostos").dxDataGrid("instance").refresh();
        });
    }
    //Boton actualizar
    $("#BtnActualizarCentroCosto").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerCentrosCostos();
        }
    });
    //Carga los Datos al array
    $rootScope.cargarCentrosCostos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                CentrosCostos_Storage = d;
                AlmacenCentrosCostos.push([{ type: "insert", data: CentrosCostos_Storage }]);
            });
        }
    }

});

//Controlador de gestión de la CentroCosto
app.controller('GestionCentrosCostosController', function GestionCentrosCostosController($scope, $rootScope, $location, SrvCentrosCostos) {
    var Datos_CentroCosto_StrIdCCosto;
    var Datos_CentroCosto_StrDescripcion;
    var Datos_CentroCosto_IntEstado;

    var ValidarGestionCentrosCostos = "ValidarGestionCentrosCostos";
    $("#summary_CentrosCostos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionCentrosCostos
	});

    $("#txtCentroCosto_Codigo").dxTextBox({
        tabIndex: 23101380,
        accessKey: "StrIdCCosto",
        onValueChanged: function (data) {
            Datos_CentroCosto_StrIdCCosto = data.value;
        }
		, onFocusOut: function (data) {
		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenCentrosCostos, "StrIdCCosto", "StrDescripcion", data.component._changedValue);
		    }
		}

    }).dxValidator({
        validationGroup: ValidarGestionCentrosCostos,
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

    $("#txtCentroCosto_Codigo").focus();
    $("#txtCentroCosto_Descripcion").dxTextBox({
        tabIndex: 23101381,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_CentroCosto_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionCentrosCostos,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción de la CentroCosto"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción de la CentroCosto no puede ser mayor a 50 caracteres"
        }]
    });


    $("#txtCentroCosto_Estado").dxCheckBox({
        tabIndex: 23101382,
        text: 'Activo',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_CentroCosto_IntEstado = data.value;
        }
    });


    //Botón guardar
    $("#BtnActualizarCentroCosto").dxButton({
        tabIndex: 23101383,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCentrosCostos,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarCentroCosto();
            }
        }
    });

    // Botón Cancelar
    $("#BtnCancelarCentroCosto").dxButton({
        tabIndex: 23101384,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlGridCentrosCostos").show();
            $("#PnlGestionCentrosCostos").hide();
        }
    });

    //Guardar CentroCosto
    function GuardarCentroCosto() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjCentroCosto = ({
                StrIdCCosto: Datos_CentroCosto_StrIdCCosto,
                StrDescripcion: Datos_CentroCosto_StrDescripcion,
                IntEstado: Datos_CentroCosto_IntEstado,

            });

            SrvCentrosCostos.Guardar(ObjCentroCosto).then(function (data) {


                var NuevoCentroCosto = [
								{
								    StrIdCCosto: Datos_CentroCosto_StrIdCCosto,
								    StrDescripcion: Datos_CentroCosto_StrDescripcion,
								    IntEstado: Datos_CentroCosto_IntEstado,

								}];
                CodigoCentroCostoGlobal = data.Datos.StrIdCCosto;
                $rootScope.cargarCentrosCostos(NuevoCentroCosto);
                FocoRegistro(data.Datos.StrIdCCosto);
                $("#gridCentrosCostos").dxDataGrid("instance").refresh();
                $("#gridCentrosCostos").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_CentrosCostos');
                $("#PnlGridCentrosCostos").show();
                $("#PnlGestionCentrosCostos").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtCentroCosto_Codigo').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjCentroCosto = ({
                StrIdCCosto: Datos_CentroCosto_StrIdCCosto,
                StrDescripcion: Datos_CentroCosto_StrDescripcion,
                IntEstado: Datos_CentroCosto_IntEstado,

            });

            SrvCentrosCostos.Editar(ObjCentroCosto, CodigoCentroCostoGlobal).then(function (data) {

                var CentroCostoActualizado =


								{
								    StrIdCCosto: Datos_CentroCosto_StrIdCCosto,
								    StrDescripcion: Datos_CentroCosto_StrDescripcion,
								    IntEstado: Datos_CentroCosto_IntEstado,

								}



                //Si solo cambio datos de la CentroCosto, entonces solo hacemos update
                AlmacenCentrosCostos.push([{
                    type: "update",
                    key: data.Datos.StrIdCCosto,
                    data: CentroCostoActualizado
                }]);

                limpiarCentroCosto();
                FocoRegistro(data.Datos.StrIdCCosto);
                $("#gridCentrosCostos").dxDataGrid("instance").refresh();
                $("#gridCentrosCostos").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_CentrosCostos');
                $("#PnlGridCentrosCostos").show();
                $("#PnlGestionCentrosCostos").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtCentroCosto_Codigo').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridCentrosCostos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoCentroCosto = function () {
        limpiarCentroCosto();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdCCosto"]').attr('id', 'txtCentroCosto_Codigofocus');
        setTimeout(function () {
            $('#txtCentroCosto_Codigofocus').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarCentroCosto = function (data) {
        CodigoCentroCostoGlobal = data.StrIdCCosto;
        $("#txtCentroCosto_Codigo").dxTextBox({ value: data.StrIdCCosto });
        $("#txtCentroCosto_Descripcion").dxTextBox({ value: data.StrDescripcion })
        $("#txtCentroCosto_Estado").dxCheckBox({ value: data.IntEstado });
        Proceso = "Editar";
        //Deshabilitamos el control de cogido
        $("#txtCentroCosto_Codigo").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);
    }

    //Limpia la pantalla para crear nuevo registro
    limpiarCentroCosto = function () {
        $("#txtCentroCosto_Codigo").dxTextBox({ disabled: false });
        $("#txtCentroCosto_Codigo").dxTextBox({ value: "" });
        $("#txtCentroCosto_Descripcion").dxTextBox({ value: "" });
        $("#txtCentroCosto_Estado").dxCheckBox({ value: false });
        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }



    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoCentroCostoGlobal != undefined && CodigoCentroCostoGlobal != "") {
                AlmacenCentrosCostos.byKey(CodigoCentroCostoGlobal)
					.done(function (data) {
					    //abrirModal('modal_CentrosCostos');
					    $("#PnlGridCentrosCostos").hide();
					    $("#PnlGestionCentrosCostos").show();
					    $rootScope.editarCentroCosto(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }

    });



});

//Gestionar consulta y edición
function CentrosCostosIrAConsulta() {
    $("#PnlGridCentrosCostos").show();
    $("#PnlGestionCentrosCostos").hide();
}

function CentrosCostosIrAGestion() {
    $("#PnlGridCentrosCostos").hide();
    $("#PnlGestionCentrosCostos").show();
}
