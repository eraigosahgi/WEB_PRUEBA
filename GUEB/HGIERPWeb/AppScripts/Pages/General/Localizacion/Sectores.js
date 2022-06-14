Sectores_Storage = [];
AlmacenSectores = new DevExpress.data.ArrayStore({
    key: "StrIdSector",

    data: Sectores_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaSectoresController', function ConsultaSectoresController($scope, $rootScope, $location, SrvSectores) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Sectores");
    $('#lblRutaPagina').text("Sectores");

    ObtenerSectores();

    function ObtenerSectores() {
        Sectores_Storage = [];

        SrvSectores.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenSectores = new DevExpress.data.ArrayStore({
                key: "StrIdSector",
                data: response.Datos
            });

            //Cargar Grid
            $("#gridSectores").dxDataGrid({
                dataSource: {
                    store: AlmacenSectores,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "Sectores",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "StrIdSector",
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
                    $("#gridSectores").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerSectores();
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
                                            SectoresIrAGestion();
                                            $rootScope.nuevoSector();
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
                                ObtenerSectores();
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
                                SectoresIrAGestion();
                                $rootScope.nuevoSector();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoSectorGlobal = e.row.key;
                    } catch (e) {
                        $("#gridSectores").dxDataGrid("instance").refresh();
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
                                        SectoresIrAGestion();
                                        var data =
                                        {
                                            StrIdSector: options.data.StrIdSector,
                                            StrDescripcion: options.data.StrDescripcion,

                                        };
                                        $rootScope.editarSector(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdSector + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarSector, options.data.StrIdSector);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }
                },

                {
                    dataField: "StrIdSector",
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

    function CargarSectores(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenSectores.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoSector;
    //Consultar Sectores
    $rootScope.consultarSectores = function (data) {
        Sectores = data;
        $rootScope.cargarSectores(Sectores);
        $("#gridSectores").dxDataGrid({
            dataSource: {
                store: AlmacenSectores,
                reshapeOnPush: true
            }
        });
        $("#gridSectores").dxDataGrid("instance").refresh();

    }
    //Eliminar Sector
    $rootScope.EliminarSector = function (Sector) {
        SrvSectores.Eliminar(Sector).then(function (data) {
            AlmacenSectores.push([{
                type: "remove",
                key: Sector
            }]);

            $("#gridSectores").dxDataGrid("instance").refresh();
        });
    }
    //Boton actualizar
    $("#BtnActualizarSector").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerSectores();
        }
    });
    //Carga los Datos al array
    $rootScope.cargarSectores = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Sectores_Storage = d;
                AlmacenSectores.push([{ type: "insert", data: Sectores_Storage }]);
            });
        }
    }

});

//Controlador de gestión de el Sector
app.controller('GestionSectoresController', function GestionSectoresController($scope, $rootScope, $location, SrvSectores) {
    var Datos_Sector_StrIdSector;
    var Datos_Sector_StrDescripcion;

    var ValidarGestionSectores = "ValidarGestionSectores";
    $("#summary_Sectores").dxValidationSummary(
	{
	    validationGroup: ValidarGestionSectores
	});

    $("#txtSector_Codigo").dxTextBox({
        tabIndex: 23101350,
        accessKey: "StrIdSector",
        onValueChanged: function (data) {
            Datos_Sector_StrIdSector = data.value;
        }
		, onFocusOut: function (data) {
		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenSectores, "StrIdSector", "StrDescripcion", data.component._changedValue);
		    }
		}

    }).dxValidator({
        validationGroup: ValidarGestionSectores,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el código de el Sector"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código de el Sector no puede ser mayor a 50 caracteres"
        }]
    });

    $("#txtSector_Codigo").focus();
    $("#txtSector_Descripcion").dxTextBox({
        tabIndex: 23101351,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_Sector_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionSectores,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción de el Sector"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción de el Sector no puede ser mayor a 50 caracteres"
        }]
    });



    //Botón guardar
    $("#BtnActualizarSector").dxButton({
        tabIndex: 23101352,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionSectores,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarSector();
            }
        }
    });

    // Botón Cancelar
    $("#BtnCancelarSector").dxButton({
        tabIndex: 4,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlGridSectores").show();
            $("#PnlGestionSectores").hide();
        }
    });

    //Guardar Sector
    function GuardarSector() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjSector = ({
                StrIdSector: Datos_Sector_StrIdSector,
                StrDescripcion: Datos_Sector_StrDescripcion,

            });

            SrvSectores.Guardar(ObjSector).then(function (data) {


                var NuevoSector = [
								{
								    StrIdSector: Datos_Sector_StrIdSector,
								    StrDescripcion: Datos_Sector_StrDescripcion,

								}];
                CodigoSectorGlobal = data.Datos.StrIdSector;
                $rootScope.cargarSectores(NuevoSector);
                FocoRegistro(data.Datos.StrIdSector);
                $("#gridSectores").dxDataGrid("instance").refresh();
                $("#gridSectores").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_Sectores');
                $("#PnlGridSectores").show();
                $("#PnlGestionSectores").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtSector_Codigo').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjSector = ({
                StrIdSector: Datos_Sector_StrIdSector,
                StrDescripcion: Datos_Sector_StrDescripcion,

            });

            SrvSectores.Editar(ObjSector, CodigoSectorGlobal).then(function (data) {

                var SectorActualizado =


								{
								    StrIdSector: Datos_Sector_StrIdSector,
								    StrDescripcion: Datos_Sector_StrDescripcion,

								}



                //Si solo cambio datos de el Sector, entonces solo hacemos update
                AlmacenSectores.push([{
                    type: "update",
                    key: data.Datos.StrIdSector,
                    data: SectorActualizado
                }]);

                limpiarSector();
                FocoRegistro(data.Datos.StrIdSector);
                $("#gridSectores").dxDataGrid("instance").refresh();
                $("#gridSectores").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_Sectores');
                $("#PnlGridSectores").show();
                $("#PnlGestionSectores").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtSector_Codigo').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridSectores").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoSector = function () {
        limpiarSector();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdSector"]').attr('id', 'txtSector_Codigofocus');
        setTimeout(function () {
            $('#txtSector_Codigofocus').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarSector = function (data) {
        CodigoSectorGlobal = data.Sector;
        $("#txtSector_Codigo").dxTextBox({ value: data.StrIdSector });
        $("#txtSector_Descripcion").dxTextBox({ value: data.StrDescripcion })
        Proceso = "Editar";
        //Deshabilitamos el control de cogido
        $("#txtSector_Codigo").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);
    }

    //Limpia la pantalla para crear nuevo registro
    limpiarSector = function () {
        $("#txtSector_Codigo").dxTextBox({ disabled: false });
        $("#txtSector_Codigo").dxTextBox({ value: "" });
        $("#txtSector_Descripcion").dxTextBox({ value: "" });
        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }



    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoSectorGlobal != undefined && CodigoSectorGlobal != "") {
                AlmacenSectores.byKey(CodigoSectorGlobal)
					.done(function (data) {
					    //abrirModal('modal_Sectores');
					    $("#PnlGridSectores").hide();
					    $("#PnlGestionSectores").show();
					    $rootScope.editarSector(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }

    });



});

//Gestionar consulta y edición
function SectoresIrAConsulta() {
    $("#PnlGridSectores").show();
    $("#PnlGestionSectores").hide();
}

function SectoresIrAGestion() {
    $("#PnlGridSectores").hide();
    $("#PnlGestionSectores").show();
}
