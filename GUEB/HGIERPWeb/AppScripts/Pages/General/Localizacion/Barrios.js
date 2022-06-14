Barrios_Storage = [];
AlmacenBarrios = new DevExpress.data.ArrayStore({
    key: "StrIdBarrio",

    data: Barrios_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaBarriosController', function ConsultaBarriosController($scope, $rootScope, $location, SrvBarrios) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Barrios");
    $('#lblRutaPagina').text("Barrios");

    ObtenerBarrios();

    function ObtenerBarrios() {
        Barrios_Storage = [];

        SrvBarrios.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenBarrios = new DevExpress.data.ArrayStore({
                key: "StrIdBarrio",
                data: response.Datos
            });

            //Cargar Grid
            $("#gridBarrios").dxDataGrid({
                dataSource: {
                    store: AlmacenBarrios,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "Barrios",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "StrIdBarrio",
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
                    $("#gridBarrios").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerBarrios();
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
                                            BarriosIrAGestion();
                                            $rootScope.nuevoBarrio();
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
                                ObtenerBarrios();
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
                                BarriosIrAGestion();
                                $rootScope.nuevoBarrio();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoBarrioGlobal = e.row.key;
                    } catch (e) {
                        $("#gridBarrios").dxDataGrid("instance").refresh();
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
                                        BarriosIrAGestion();
                                        var data =
                                        {
                                            StrIdBarrio: options.data.StrIdBarrio,
                                            StrDescripcion: options.data.StrDescripcion,

                                        };
                                        $rootScope.editarBarrio(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdBarrio + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarBarrio, options.data.StrIdBarrio);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }
                },

                {
                    dataField: "StrIdBarrio",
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

    function CargarBarrios(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenBarrios.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoBarrio;
    //Consultar Barrios
    $rootScope.consultarBarrios = function (data) {
        Barrios = data;
        $rootScope.cargarBarrios(Barrios);
        $("#gridBarrios").dxDataGrid({
            dataSource: {
                store: AlmacenBarrios,
                reshapeOnPush: true
            }
        });
        $("#gridBarrios").dxDataGrid("instance").refresh();

    }
    //Eliminar Barrio
    $rootScope.EliminarBarrio = function (Barrio) {
        SrvBarrios.Eliminar(Barrio).then(function (data) {
            AlmacenBarrios.push([{
                type: "remove",
                key: Barrio
            }]);

            $("#gridBarrios").dxDataGrid("instance").refresh();
        });
    }
    //Boton actualizar
    $("#BtnActualizarBarrio").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerBarrios();
        }
    });
    //Carga los Datos al array
    $rootScope.cargarBarrios = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Barrios_Storage = d;
                AlmacenBarrios.push([{ type: "insert", data: Barrios_Storage }]);
            });
        }
    }

});

//Controlador de gestión de el Barrio
app.controller('GestionBarriosController', function GestionBarriosController($scope, $rootScope, $location, SrvBarrios) {
    var Datos_Barrio_StrIdBarrio;
    var Datos_Barrio_StrDescripcion;

    var ValidarGestionBarrios = "ValidarGestionBarrios";
    $("#summary_Barrios").dxValidationSummary(
	{
	    validationGroup: ValidarGestionBarrios
	});

    $("#txtBarrio_Codigo").dxTextBox({
        tabIndex: 23101340,
        accessKey: "StrIdBarrio",
        onValueChanged: function (data) {
            Datos_Barrio_StrIdBarrio = data.value;
        }
		, onFocusOut: function (data) {
		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenBarrios, "StrIdBarrio", "StrDescripcion", data.component._changedValue);
		    }
		}

    }).dxValidator({
        validationGroup: ValidarGestionBarrios,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el código de el Barrio"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código de el Barrio no puede ser mayor a 50 caracteres"
        }]
    });

    $("#txtBarrio_Codigo").focus();
    $("#txtBarrio_Descripcion").dxTextBox({
        tabIndex: 23101341,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_Barrio_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionBarrios,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción de el Barrio"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción de el Barrio no puede ser mayor a 50 caracteres"
        }]
    });

 

    //Botón guardar
    $("#BtnActualizarBarrio").dxButton({
        tabIndex: 23101342,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionBarrios,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarBarrio();
            }
        }
    });

    // Botón Cancelar
    $("#BtnCancelarBarrio").dxButton({
        tabIndex: 23101343,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlGridBarrios").show();
            $("#PnlGestionBarrios").hide();
        }
    });

    //Guardar Barrio
    function GuardarBarrio() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjBarrio = ({
                StrIdBarrio: Datos_Barrio_StrIdBarrio,
                StrDescripcion: Datos_Barrio_StrDescripcion,

            });

            SrvBarrios.Guardar(ObjBarrio).then(function (data) {


                var NuevoBarrio = [
								{
								    StrIdBarrio: Datos_Barrio_StrIdBarrio,
								    StrDescripcion: Datos_Barrio_StrDescripcion,

								}];
                CodigoBarrioGlobal = data.Datos.StrIdBarrio;
                $rootScope.cargarBarrios(NuevoBarrio);
                FocoRegistro(data.Datos.StrIdBarrio);
                $("#gridBarrios").dxDataGrid("instance").refresh();
                $("#gridBarrios").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_Barrios');
                $("#PnlGridBarrios").show();
                $("#PnlGestionBarrios").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtBarrio_Codigo').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjBarrio = ({
                StrIdBarrio: Datos_Barrio_StrIdBarrio,
                StrDescripcion: Datos_Barrio_StrDescripcion,
                
            });

            SrvBarrios.Editar(ObjBarrio, CodigoBarrioGlobal).then(function (data) {

                var BarrioActualizado =


								{
								    StrIdBarrio: Datos_Barrio_StrIdBarrio,
								    StrDescripcion: Datos_Barrio_StrDescripcion,

								}



                //Si solo cambio datos de el Barrio, entonces solo hacemos update
                AlmacenBarrios.push([{
                    type: "update",
                    key: data.Datos.StrIdBarrio,
                    data: BarrioActualizado
                }]);

                limpiarBarrio();
                FocoRegistro(data.Datos.StrIdBarrio);
                $("#gridBarrios").dxDataGrid("instance").refresh();
                $("#gridBarrios").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_Barrios');
                $("#PnlGridBarrios").show();
                $("#PnlGestionBarrios").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtBarrio_Codigo').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridBarrios").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoBarrio = function () {
        limpiarBarrio();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdBarrio"]').attr('id', 'txtBarrio_Codigofocus');
        setTimeout(function () {
            $('#txtBarrio_Codigofocus').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarBarrio = function (data) {
        CodigoBarrioGlobal = data.Barrio;
        $("#txtBarrio_Codigo").dxTextBox({ value: data.StrIdBarrio });
        $("#txtBarrio_Descripcion").dxTextBox({ value: data.StrDescripcion })
        Proceso = "Editar";
        //Deshabilitamos el control de cogido
        $("#txtBarrio_Codigo").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);
    }

    //Limpia la pantalla para crear nuevo registro
    limpiarBarrio = function () {
        $("#txtBarrio_Codigo").dxTextBox({ disabled: false });
        $("#txtBarrio_Codigo").dxTextBox({ value: "" });
        $("#txtBarrio_Descripcion").dxTextBox({ value: "" });
        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

   

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoBarrioGlobal != undefined && CodigoBarrioGlobal != "") {
                AlmacenBarrios.byKey(CodigoBarrioGlobal)
					.done(function (data) {
					    //abrirModal('modal_Barrios');
					    $("#PnlGridBarrios").hide();
					    $("#PnlGestionBarrios").show();
					    $rootScope.editarBarrio(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }

    });



});

//Gestionar consulta y edición
function BarriosIrAConsulta() {
    $("#PnlGridBarrios").show();
    $("#PnlGestionBarrios").hide();
}

function BarriosIrAGestion() {
    $("#PnlGridBarrios").hide();
    $("#PnlGestionBarrios").show();
}
