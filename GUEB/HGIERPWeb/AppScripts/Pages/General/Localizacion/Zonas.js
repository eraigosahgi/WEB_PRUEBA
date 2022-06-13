Zonas_Storage = [];
AlmacenZonas = new DevExpress.data.ArrayStore({
    key: "StrIdZona",

    data: Zonas_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaZonasController', function ConsultaZonasController($scope, $rootScope, $location, SrvZonas) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Zonas");
    $('#lblRutaPagina').text("Zonas");

    ObtenerZonas();

    function ObtenerZonas() {
        Zonas_Storage = [];

        SrvZonas.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenZonas = new DevExpress.data.ArrayStore({
                key: "StrIdZona",
                data: response.Datos
            });

            //Cargar Grid
            $("#gridZonas").dxDataGrid({
                dataSource: {
                    store: AlmacenZonas,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "Zonas",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "StrIdZona",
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
                    $("#gridZonas").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerZonas();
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
                                            ZonasIrAGestion();
                                            $rootScope.nuevoZona();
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
                                ObtenerZonas();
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
                                ZonasIrAGestion();
                                $rootScope.nuevoZona();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoZonaGlobal = e.row.key;
                    } catch (e) {
                        $("#gridZonas").dxDataGrid("instance").refresh();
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
                                        ZonasIrAGestion();
                                        var data =
                                        {
                                            StrIdZona: options.data.StrIdZona,
                                            StrDescripcion: options.data.StrDescripcion,

                                        };
                                        $rootScope.editarZona(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdZona + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarZona, options.data.StrIdZona);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }
                },

                {
                    dataField: "StrIdZona",
                    caption: "Codigo",
                    dataType: "string",
                    width: "20%",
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

    function CargarZonas(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenZonas.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoZona;
    //Consultar Zonas
    $rootScope.consultarZonas = function (data) {
        Zonas = data;
        $rootScope.cargarZonas(Zonas);
        $("#gridZonas").dxDataGrid({
            dataSource: {
                store: AlmacenZonas,
                reshapeOnPush: true
            }
        });
        $("#gridZonas").dxDataGrid("instance").refresh();

    }
    //Eliminar Zona
    $rootScope.EliminarZona = function (Zona) {
        SrvZonas.Eliminar(Zona).then(function (data) {
            AlmacenZonas.push([{
                type: "remove",
                key: Zona
            }]);

            $("#gridZonas").dxDataGrid("instance").refresh();
        });
    }
    //Boton actualizar
    $("#BtnActualizarZona").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerZonas();
        }
    });
    //Carga los Datos al array
    $rootScope.cargarZonas = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Zonas_Storage = d;
                AlmacenZonas.push([{ type: "insert", data: Zonas_Storage }]);
            });
        }
    }

});

//Controlador de gestión de el Zona
app.controller('GestionZonasController', function GestionZonasController($scope, $rootScope, $location, SrvZonas) {
    var Datos_Zona_StrIdZona;
    var Datos_Zona_StrDescripcion;

    var ValidarGestionZonas = "ValidarGestionZonas";
    $("#summary_Zonas").dxValidationSummary(
	{
	    validationGroup: ValidarGestionZonas
	});

    $("#txtZona_Codigo").dxTextBox({
        tabIndex: 23101320,
        accessKey: "StrIdZona",
        onValueChanged: function (data) {
            Datos_Zona_StrIdZona = data.value;
        }
		, onFocusOut: function (data) {
		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenZonas, "StrIdZona", "StrDescripcion", data.component._changedValue);
		    }
		}

    }).dxValidator({
        validationGroup: ValidarGestionZonas,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el código de el Zona"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código de el Zona no puede ser mayor a 50 caracteres"
        }]
    });

    $("#txtZona_Codigo").focus();
    $("#txtZona_Descripcion").dxTextBox({
        tabIndex: 23101321,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_Zona_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionZonas,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción de el Zona"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción de el Zona no puede ser mayor a 50 caracteres"
        }]
    });



    //Botón guardar
    $("#BtnActualizarZona").dxButton({
        tabIndex: 23101322,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionZonas,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarZona();
            }
        }
    });

    // Botón Cancelar
    $("#BtnCancelarZona").dxButton({
        tabIndex: 4,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlGridZonas").show();
            $("#PnlGestionZonas").hide();
        }
    });

    //Guardar Zona
    function GuardarZona() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjZona = ({
                StrIdZona: Datos_Zona_StrIdZona,
                StrDescripcion: Datos_Zona_StrDescripcion,

            });

            SrvZonas.Guardar(ObjZona).then(function (data) {


                var NuevoZona = [
								{
								    StrIdZona: Datos_Zona_StrIdZona,
								    StrDescripcion: Datos_Zona_StrDescripcion,

								}];
                CodigoZonaGlobal = data.Datos.StrIdZona;
                $rootScope.cargarZonas(NuevoZona);
                FocoRegistro(data.Datos.StrIdZona);
                $("#gridZonas").dxDataGrid("instance").refresh();
                $("#gridZonas").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_Zonas');
                $("#PnlGridZonas").show();
                $("#PnlGestionZonas").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtZona_Codigo').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjZona = ({
                StrIdZona: Datos_Zona_StrIdZona,
                StrDescripcion: Datos_Zona_StrDescripcion,

            });

            SrvZonas.Editar(ObjZona, CodigoZonaGlobal).then(function (data) {

                var ZonaActualizado =


								{
								    StrIdZona: Datos_Zona_StrIdZona,
								    StrDescripcion: Datos_Zona_StrDescripcion,

								}



                //Si solo cambio datos de el Zona, entonces solo hacemos update
                AlmacenZonas.push([{
                    type: "update",
                    key: data.Datos.StrIdZona,
                    data: ZonaActualizado
                }]);

                limpiarZona();
                FocoRegistro(data.Datos.StrIdZona);
                $("#gridZonas").dxDataGrid("instance").refresh();
                $("#gridZonas").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_Zonas');
                $("#PnlGridZonas").show();
                $("#PnlGestionZonas").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtZona_Codigo').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridZonas").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoZona = function () {
        limpiarZona();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdZona"]').attr('id', 'txtZona_Codigofocus');
        setTimeout(function () {
            $('#txtZona_Codigofocus').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarZona = function (data) {
        CodigoZonaGlobal = data.Zona;
        $("#txtZona_Codigo").dxTextBox({ value: data.StrIdZona });
        $("#txtZona_Descripcion").dxTextBox({ value: data.StrDescripcion })
        Proceso = "Editar";
        //Deshabilitamos el control de cogido
        $("#txtZona_Codigo").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);
    }

    //Limpia la pantalla para crear nuevo registro
    limpiarZona = function () {
        $("#txtZona_Codigo").dxTextBox({ disabled: false });
        $("#txtZona_Codigo").dxTextBox({ value: "" });
        $("#txtZona_Descripcion").dxTextBox({ value: "" });
        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }



    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoZonaGlobal != undefined && CodigoZonaGlobal != "") {
                AlmacenZonas.byKey(CodigoZonaGlobal)
					.done(function (data) {
					    //abrirModal('modal_Zonas');
					    $("#PnlGridZonas").hide();
					    $("#PnlGestionZonas").show();
					    $rootScope.editarZona(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }

    });



});

//Gestionar consulta y edición
function ZonasIrAConsulta() {
    $("#PnlGridZonas").show();
    $("#PnlGestionZonas").hide();
}

function ZonasIrAGestion() {
    $("#PnlGridZonas").hide();
    $("#PnlGestionZonas").show();
}
