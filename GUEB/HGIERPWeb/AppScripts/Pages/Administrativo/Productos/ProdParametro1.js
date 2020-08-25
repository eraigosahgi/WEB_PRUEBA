

ProdParametro1_Storage = [];
AlmacenProdParametro1 = new DevExpress.data.ArrayStore({
    key: "StrIdUnidad",
    data: ProdParametro1_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaProdParametro1Controller', function ConsultaProdParametro1Controller($scope, $rootScope, $location, SrvProdParametro1) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Producto Parametro1");
    $('#lblRutaPagina').text("Producto Parametro1");

    ObtenerProdParametro1();

    function ObtenerProdParametro1() {
        ProdParametro1_Storage = [];

        SrvProdParametro1.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenProdParametro1 = new DevExpress.data.ArrayStore({
                key: "StrIdPParametro1",
                data: response.Datos
            });

            //Cargar Grid
            $("#gridProdParametro1").dxDataGrid({
                dataSource: {
                    store: AlmacenProdParametro1,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "ProdParametro1",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "StrIdPParametro1",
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
                    $("#gridProdParametro1").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerProdParametro1();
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
                                            ProdParametro1IrAGestion();
                                            $rootScope.nuevoProducto();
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
                                ObtenerProdParametro1();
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
                                ProdParametro1IrAGestion();
                                $rootScope.nuevoProducto();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoProductoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridProdParametro1").dxDataGrid("instance").refresh();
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
                                        ProdParametro1IrAGestion();
                                        var data =
                                        {
                                            StrIdPParametro1: options.data.StrIdPParametro1,
                                            StrDescripcion: options.data.StrDescripcion
                                        };
                                        $rootScope.editarProducto(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdPParametro1 + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarProducto, options.data.StrIdPParametro1);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }
                },

                {
                    dataField: "StrIdPParametro1",
                    caption: "Codigo",
                    dataType: "string",
                    width: "20%",
                }, {
                    caption: "Descripción",
                    dataField: "StrDescripcion",
                    dataType: "string"
                }]

            });
         

        });

       

    }

    function CargarProdParametro1(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenProdParametro1.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************









    $scope.CodigoProducto;
    //Consultar ProdParametro1
    $rootScope.consultarProdParametro1 = function (data) {
        ProdParametro1 = data;
        $rootScope.cargarProdParametro1(ProdParametro1);
        $("#gridProdParametro1").dxDataGrid({
            dataSource: {
                store: AlmacenProdParametro1,
                reshapeOnPush: true
            }
        });
        $("#gridProdParametro1").dxDataGrid("instance").refresh();

    }
    //Eliminar Producto
    $rootScope.EliminarProducto = function (Producto) {
        SrvProdParametro1.Eliminar(Producto).then(function (data) {
            AlmacenProdParametro1.push([{
                type: "remove",
                key: Producto
            }]);

            $("#gridProdParametro1").dxDataGrid("instance").refresh();
        });
    }
    //Boton actualizar
    $("#BtnActualizarProducto").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerProdParametro1();
        }
    });
    //Carga los Datos al array
    $rootScope.cargarProdParametro1 = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                ProdParametro1_Storage = d;
                AlmacenProdParametro1.push([{ type: "insert", data: ProdParametro1_Storage }]);
            });
        }
    }

});

//Controlador de gestión del Producto
app.controller('GestionProdParametro1Controller', function GestionProdParametro1Controller($scope, $rootScope, $location, SrvProdParametro1, SrvComboTabla) {

    var ValidarGestionProdParametro1 = "ValidarGestionProdParametro1";
    $("#summary_ProdParametro1").dxValidationSummary(
	{
	    validationGroup: ValidarGestionProdParametro1
	});

    $("#txtIdProducto").dxTextBox({
        tabIndex: 0,
        accessKey: "StrIdPParametro1",
        onValueChanged: function (data) {
            Datos_StrIdPParametro1 = data.value;
        }
		, onFocusOut: function (data) {

		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenProdParametro1, "StrIdPParametro1", "StrDescripcion", data.component._changedValue);
		    }
		}

    }).dxValidator({
        validationGroup: ValidarGestionProdParametro1,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el Código del Producto"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código del Producto no puede ser mayor a 50 caracteres"
        }]
    });

    $("#txtIdProducto").focus();
    $("#txtDescripcion").dxTextBox({
        tabIndex: 1,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionProdParametro1,
        validationRules: [{
            type: "required",
            message: "Debe Indicar la descripción del Producto"
        }, {
            type: "stringLength",
            max: 255,
            min: 0,
            message: "La descripción del Producto no puede ser mayor a 255 caracteres"
        }]
    });


    //Botoón guardar
    $("#BtnGuardarProducto").dxButton({
        tabIndex: 10,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionProdParametro1,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarProducto();
            }
        }
    });

    //Guardar Producto
    function GuardarProducto() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjProducto = ({
                StrIdPParametro1: Datos_StrIdPParametro1,
                StrDescripcion: Datos_StrDescripcion,
                StrUnidad: txt_hgi_Unidad,
                IntIva: txt_hgi_TarifaIva,
                IntRetencion: txt_hgi_TarifasRteFte,
                IntImpuesto1: txt_hgi_TarifaImpto1,
                Strauxiliar: Datos_StrEAN,
                IntPrecio1: Datos_IntPrecioVenta,
                IntImpConsumo: Datos_IntImpConsumo,
                IntAIU: txt_hgi_AIU

            });

            SrvProdParametro1.Guardar(ObjProducto).then(function (data) {


                var NuevoProducto = [
								{
								    StrIdPParametro1: data.Datos.StrIdPParametro1,
								    StrDescripcion: data.Datos.StrDescripcion,
								    StrUnidad: data.Datos.StrUnidad,
								    IntIva: data.Datos.IntIva,
								    IntRetencion: data.Datos.IntRetencion,
								    IntImpuesto1: data.Datos.IntImpuesto1,
								    Strauxiliar: data.Datos.Strauxiliar,
								    IntPrecio1: data.Datos.IntPrecio1,
								    IntImpConsumo: data.Datos.IntImpConsumo,
								    IntAIU: data.Datos.IntAIU,

								}];
                CodigoProductoGlobal = data.Datos.StrIdPParametro1;
                $rootScope.cargarProdParametro1(NuevoProducto);
                FocoRegistro(data.Datos.StrIdPParametro1);
                $("#gridProdParametro1").dxDataGrid("instance").refresh();
                $("#gridProdParametro1").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_ProdParametro1');
                $("#PnlGridProducctos").show();
                $("#PnlGestionProducctos").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtStrIdPParametro1').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjProducto = ({
                StrIdPParametro1: Datos_StrIdPParametro1,
                StrDescripcion: Datos_StrDescripcion,
                StrUnidad: txt_hgi_Unidad,
                IntIva: txt_hgi_TarifaIva,
                IntRetencion: txt_hgi_TarifasRteFte,
                IntImpuesto1: txt_hgi_TarifaImpto1,
                Strauxiliar: Datos_StrEAN,
                IntPrecio1: Datos_IntPrecioVenta,
                IntImpConsumo: Datos_IntImpConsumo,
                IntAIU: txt_hgi_AIU
            });

            SrvProdParametro1.Editar(ObjProducto, CodigoProductoGlobal).then(function (data) {

                var ProductoActualizado =


								{
								    StrIdPParametro1: data.Datos.StrIdPParametro1,
								    StrDescripcion: data.Datos.StrDescripcion,
								    StrUnidad: data.Datos.StrUnidad,
								    IntIva: data.Datos.IntIva,
								    IntRetencion: data.Datos.IntRetencion,
								    IntImpuesto1: data.Datos.IntImpuesto1,
								    Strauxiliar: data.Datos.Strauxiliar,
								    IntPrecio1: data.Datos.IntPrecio1,
								    IntImpConsumo: data.Datos.IntImpConsumo,
								    IntAIU: data.Datos.IntAIU,
								}



                //Si solo cambio datos del Producto, entonces solo hacemos update
                AlmacenProdParametro1.push([{
                    type: "update",
                    key: data.Datos.StrIdPParametro1,
                    data: ProductoActualizado
                }]);

                limpiarProducto();
                FocoRegistro(data.Datos.StrIdPParametro1);
                $("#gridProdParametro1").dxDataGrid("instance").refresh();
                $("#gridProdParametro1").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_ProdParametro1');
                $("#PnlGridProducctos").show();
                $("#PnlGestionProducctos").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtStrIdPParametro1').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridProdParametro1").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoProducto = function () {
        limpiarProducto();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdPParametro1"]').attr('id', 'txtStrIdPParametro1');
        setTimeout(function () {
            $('#txtStrIdPParametro1').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarProducto = function (data) {
        CodigoProductoGlobal = data.Producto;

        $("#txtIdProducto").dxTextBox({ value: data.StrIdPParametro1 });
        $("#txtDescripcion").dxTextBox({ value: data.StrDescripcion });
        Set_Unidad(data.StrUnidad);
        Set_TarifaIva(data.IntIva);
        Set_TarifasRteFte(data.IntRetencion);
        Set_TarifaImpto1(data.IntImpuesto1)
        $("#txtEAN").dxTextBox({ value: data.Strauxiliar });
        $("#txtPrecioVenta").dxNumberBox({ value: data.IntPrecio1 });
        Proceso = "Editar";
        //Deshabilitamos el control de cogido
        $("#txtIdProducto").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);
        $("#txtImpConsumo").dxNumberBox({ value: data.IntImpConsumo });
        Set_AIU(data.IntAIU);
    }

    //Limpia la pantalla para crear nuevo registro
    limpiarProducto = function () {
        $("#txtIdProducto").dxTextBox({ disabled: false });
        $("#txtIdProducto").dxTextBox({ value: "" });
        $("#txtDescripcion").dxTextBox({ value: "" });
        Set_Unidad("");
        Set_TarifaIva("");
        Set_TarifasRteFte("");
        Set_TarifaImpto1("");
        $("#txtEAN").dxTextBox({ value: "" });
        $("#txtPrecioVenta").dxNumberBox({ value: "" });
        $("#txtImpConsumo").dxNumberBox({ value: "" });
        Set_AIU("");
        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarProducto").dxButton({
        tabIndex: 4,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlGridProducctos").show();
            $("#PnlGestionProducctos").hide();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoProductoGlobal != undefined && CodigoProductoGlobal != "") {
                AlmacenProdParametro1.byKey(CodigoProductoGlobal)
					.done(function (data) {
					    //abrirModal('modal_ProdParametro1');
					    $("#PnlGridProducctos").hide();
					    $("#PnlGestionProducctos").show();
					    $rootScope.editarProducto(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }

    });



});
