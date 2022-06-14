Sucursales_Storage = [];
AlmacenSucursales = new DevExpress.data.ArrayStore({
    key: "StrIdSucursal",

    data: Sucursales_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaSucursalesController', function ConsultaSucursalesController($scope, $rootScope, $location, SrvSucursales) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Sucursales");
    $('#lblRutaPagina').text("Sucursales");

    ObtenerSucursales();

    function ObtenerSucursales() {
        Sucursales_Storage = [];

        SrvSucursales.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenSucursales = new DevExpress.data.ArrayStore({
                key: "StrIdSucursal",
                data: response.Datos
            });

            //Cargar Grid
            $("#gridSucursales").dxDataGrid({
                dataSource: {
                    store: AlmacenSucursales,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "Sucursales",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "StrIdSucursal",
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
                    $("#gridSucursales").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerSucursales();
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
                                            SucursalesIrAGestion();
                                            $rootScope.nuevoSucursal();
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
                                ObtenerSucursales();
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
                                SucursalesIrAGestion();
                                $rootScope.nuevoSucursal();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoSucursalGlobal = e.row.key;
                    } catch (e) {
                        $("#gridSucursales").dxDataGrid("instance").refresh();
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
                                        SucursalesIrAGestion();
                                        var data =
                                        {
                                            StrIdSucursal: options.data.StrIdSucursal,
                                            StrDescripcion: options.data.StrDescripcion,
                                            IntEstado: options.data.IntEstado,

                                        };
                                        $rootScope.editarSucursal(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdSucursal + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarSucursal, options.data.StrIdSucursal);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }
                },

                {
                    dataField: "StrIdSucursal",
                    caption: "Codigo",
                    dataType: "string",
                    width: "20%",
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

    function CargarSucursales(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenSucursales.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoSucursal;
    //Consultar Sucursales
    $rootScope.consultarSucursales = function (data) {
        Sucursales = data;
        $rootScope.cargarSucursales(Sucursales);
        $("#gridSucursales").dxDataGrid({
            dataSource: {
                store: AlmacenSucursales,
                reshapeOnPush: true
            }
        });
        $("#gridSucursales").dxDataGrid("instance").refresh();

    }
    //Eliminar Sucursal
    $rootScope.EliminarSucursal = function (Sucursal) {
        SrvSucursales.Eliminar(Sucursal).then(function (data) {
            AlmacenSucursales.push([{
                type: "remove",
                key: Sucursal
            }]);

            $("#gridSucursales").dxDataGrid("instance").refresh();
        });
    }
    //Boton actualizar
    $("#BtnActualizarSucursal").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerSucursales();
        }
    });
    //Carga los Datos al array
    $rootScope.cargarSucursales = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Sucursales_Storage = d;
                AlmacenSucursales.push([{ type: "insert", data: Sucursales_Storage }]);
            });
        }
    }

});

//Controlador de gestión de la Sucursal
app.controller('GestionSucursalesController', function GestionSucursalesController($scope, $rootScope, $location, SrvSucursales) {
    var Datos_Sucursal_StrIdSucursal;
    var Datos_Sucursal_StrDescripcion;
    var Datos_Sucursal_IntEstado;

    var ValidarGestionSucursales = "ValidarGestionSucursales";
    $("#summary_Sucursales").dxValidationSummary(
	{
	    validationGroup: ValidarGestionSucursales
	});

    $("#txtStrIdSucursal").dxTextBox({
        tabIndex: 23101360,
        accessKey: "StrIdSucursal",
        onValueChanged: function (data) {
            Datos_Sucursal_StrIdSucursal = data.value;
        }
		, onFocusOut: function (data) {
		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenSucursales, "StrIdSucursal", "StrDescripcion", data.component._changedValue);
		    }
		}

    }).dxValidator({
        validationGroup: ValidarGestionSucursales,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el código de la Sucursal"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código de la Sucursal no puede ser mayor a 50 caracteres"
        }]
    });

    $("#txtStrIdSucursal").focus();
    $("#txtSucursales_Descripcion").dxTextBox({
        tabIndex: 23101361,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_Sucursal_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionSucursales,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción de la Sucursal"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción de la Sucursal no puede ser mayor a 50 caracteres"
        }]
    });


    $("#txtSucursales_IntEstado").dxCheckBox({
        tabIndex: 23101362,
        text: 'Activo',
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_Sucursal_IntEstado = data.value;
        }
    });


    //Botón guardar
    $("#BtnActualizarSucursal").dxButton({
        tabIndex: 23101363,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionSucursales,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarSucursal();
            }
        }
    });

    // Botón Cancelar
    $("#BtnCancelarSucursal").dxButton({
        tabIndex: 23101364,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlGridSucursales").show();
            $("#PnlGestionSucursales").hide();
        }
    });

    //Guardar Sucursal
    function GuardarSucursal() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjSucursal = ({
                StrIdSucursal: Datos_Sucursal_StrIdSucursal,
                StrDescripcion: Datos_Sucursal_StrDescripcion,
                IntEstado: Datos_Sucursal_IntEstado,

            });

            SrvSucursales.Guardar(ObjSucursal).then(function (data) {


                var NuevoSucursal = [
								{
								    StrIdSucursal: Datos_Sucursal_StrIdSucursal,
								    StrDescripcion: Datos_Sucursal_StrDescripcion,
								    IntEstado: Datos_Sucursal_IntEstado,

								}];
                CodigoSucursalGlobal = data.Datos.StrIdSucursal;
                $rootScope.cargarSucursales(NuevoSucursal);
                FocoRegistro(data.Datos.StrIdSucursal);
                $("#gridSucursales").dxDataGrid("instance").refresh();
                $("#gridSucursales").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_Sucursales');
                $("#PnlGridSucursales").show();
                $("#PnlGestionSucursales").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtStrIdSucursal').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjSucursal = ({
                StrIdSucursal: Datos_Sucursal_StrIdSucursal,
                StrDescripcion: Datos_Sucursal_StrDescripcion,
                IntEstado: Datos_Sucursal_IntEstado,

            });

            SrvSucursales.Editar(ObjSucursal, CodigoSucursalGlobal).then(function (data) {

                var SucursalActualizado =


								{
								    StrIdSucursal: Datos_Sucursal_StrIdSucursal,
								    StrDescripcion: Datos_Sucursal_StrDescripcion,
								    IntEstado: Datos_Sucursal_IntEstado,

								}



                //Si solo cambio datos de la Sucursal, entonces solo hacemos update
                AlmacenSucursales.push([{
                    type: "update",
                    key: data.Datos.StrIdSucursal,
                    data: SucursalActualizado
                }]);

                limpiarSucursal();
                FocoRegistro(data.Datos.StrIdSucursal);
                $("#gridSucursales").dxDataGrid("instance").refresh();
                $("#gridSucursales").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_Sucursales');
                $("#PnlGridSucursales").show();
                $("#PnlGestionSucursales").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtStrIdSucursal').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridSucursales").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoSucursal = function () {
        limpiarSucursal();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdSucursal"]').attr('id', 'txtStrIdSucursalfocus');
        setTimeout(function () {
            $('#txtStrIdSucursalfocus').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarSucursal = function (data) {
        CodigoSucursalGlobal = data.StrIdSucursal;
        $("#txtStrIdSucursal").dxTextBox({ value: data.StrIdSucursal });
        $("#txtSucursales_Descripcion").dxTextBox({ value: data.StrDescripcion })
        $("#txtSucursales_IntEstado").dxCheckBox({ value: data.IntEstado });
        Proceso = "Editar";
        //Deshabilitamos el control de cogido
        $("#txtStrIdSucursal").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);
    }

    //Limpia la pantalla para crear nuevo registro
    limpiarSucursal = function () {
        $("#txtStrIdSucursal").dxTextBox({ disabled: false });
        $("#txtStrIdSucursal").dxTextBox({ value: "" });
        $("#txtSucursales_Descripcion").dxTextBox({ value: "" });
        $("#txtSucursales_IntEstado").dxCheckBox({ value: false });
        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }



    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoSucursalGlobal != undefined && CodigoSucursalGlobal != "") {
                AlmacenSucursales.byKey(CodigoSucursalGlobal)
					.done(function (data) {
					    //abrirModal('modal_Sucursales');
					    $("#PnlGridSucursales").hide();
					    $("#PnlGestionSucursales").show();
					    $rootScope.editarSucursal(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }

    });



});

//Gestionar consulta y edición
function SucursalesIrAConsulta() {
    $("#PnlGridSucursales").show();
    $("#PnlGestionSucursales").hide();
}

function SucursalesIrAGestion() {
    $("#PnlGridSucursales").hide();
    $("#PnlGestionSucursales").show();
}
