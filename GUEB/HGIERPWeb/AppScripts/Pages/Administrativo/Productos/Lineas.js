Lineas_Storage = [];
AlmacenLineas = new DevExpress.data.ArrayStore({
    key: "StrIdLinea",
    data: Lineas_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaLineasController', function ConsultaLineasController($scope, $rootScope, $location, SrvLineas) {

    ObtenerLineas();

    function ObtenerLineas() {
        Lineas_Storage = [];

        SrvLineas.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenLineas = new DevExpress.data.ArrayStore({
                key: "StrIdLinea",
                data: response.Datos,
                onPush: function (changes) {
                    $("#gridLineas").dxDataGrid("instance").refresh();
                },
            });

            //Cargar Grid
            $("#gridLineas").dxDataGrid({
                dataSource: {
                    store: AlmacenLineas,
                    reshapeOnPush: true,
                    pushAggregationTimeout: 100,
                },
                "export": {
                    enabled: true,
                    fileName: "Lineas",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                key: ["StrIdLinea"],
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    pageSize: 20
                },
                pager: {
                    showPageSizeSelector: true,
                    allowedPageSizes: [15, 20, 25],
                    showInfo: true
                },
                columnChooser: {
                    enabled: true,
                    mode: "select",
                    title: "Selector de columnas"
                },
                onContentReady: function (e) {
                    $("#gridLineas").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerLineas();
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
                                        LineasIrAGestion();
                                        $rootScope.nuevoLinea();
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
                                ObtenerLineas();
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
                                LineasIrAGestion();
                                $rootScope.nuevoLinea();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoLineaGlobal = e.row.key;
                    } catch (e) {
                        $("#gridLineas").dxDataGrid("instance").refresh();
                    }
                },
                columns: [
                    {
                        caption: "Gestión",
                        width: 100,
                        showInColumnChooser: false,
                        cellTemplate: function (container, options) {
                            Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
                            Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

                            $("<div style='text-align: center;'>")
                                  .append(
                                    $("<a style='color:#0f0f0f; scale: 1.2; padding: 0px 10px 0px 0px; display: inline-block; text-decoration: none;  margin-right:10px; visibility:visibility'  title='Ver' class='dx-link dx-link-edit dx-icon-info'></a>&nbsp;&nbsp; ").dxButton({
                                        elementAttr: { title: "Ver" },
                                        onClick: function () {
                                            LineasIrAGestion();
                                            var data =
                                            {
                                                StrIdLinea: options.data.StrIdLinea,
                                                StrDescripcion: options.data.StrDescripcion,
                                                IntUVT: options.data.IntUVT
                                            };
                                            $rootScope.editarLinea(data, true);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                                .append(
                                    $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                        elementAttr: { title: "Editar" },
                                        onClick: function () {
                                            LineasIrAGestion();
                                            var data =
                                            {
                                                StrIdLinea: options.data.StrIdLinea,
                                                StrDescripcion: options.data.StrDescripcion,
                                                IntUVT: options.data.IntUVT
                                            };
                                            $rootScope.editarLinea(data);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                            .append(
                                    $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                        elementAttr: { title: "Eliminar" },
                                        onClick: function () {
                                            LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdLinea + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarLinea, options.data.StrIdLinea);
                                        }
                                    }).removeClass("dx-button dx-button-normal dx-widget")
                            )
                                .append($(""))
                                .appendTo(container);
                        }
                    },
                    {
                        dataField: "StrIdLinea",
                        caption: "Código",
                        dataType: "string",
                        width: "50%",
                    },
                    {
                        caption: "Descripción",
                        dataField: "StrDescripcion",
                        dataType: "string"
                    }
                ],
            });
        });
    }

    function CargarLineas(data) {
        if (data != "") {
            data.forEach(function (d) {
                Lineas = d;
                AlmacenLineas.push([{ type: "insert", data: Lineas }]);
            });
        }
    }
    ////**************************************************************************

    $scope.CodigoLinea;
    //Consultar Lineas
    $rootScope.consultarLineas = function (data) {
        Lineas = data;
        $rootScope.cargarLineas(Lineas);
        $("#gridLineas").dxDataGrid({
            dataSource: {
                store: AlmacenLineas,
                reshapeOnPush: true
            }
        });
        $("#gridLineas").dxDataGrid("instance").refresh();
    }
    //Eliminar Linea
    $rootScope.EliminarLinea = function (Linea) {
        SrvLineas.Eliminar(Linea).then(function (data) {
            AlmacenLineas.push([{
                type: "remove",
                key: Linea
            }]);
        });

        //$("#gridLineas").dxDataGrid("instance").refresh();
    }
    //Boton actualizar
    $("#BtnActualizarLinea").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerLineas();
        }
    });
    //Carga los Datos al array
    $rootScope.cargarLineas = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Lineas_Storage = d;
                AlmacenLineas.push([{ type: "insert", data: Lineas_Storage }]);
            });
        }
        //$("#gridLineas").dxDataGrid("instance").refresh();
    }

});

//Controlador de gestión del Linea
app.controller('GestionLineasController', function GestionLineasController($scope, $rootScope, $location, SrvLineas, SrvComboTabla) {
    var Datos_Lineas_UVT;
    var Datos_Lineas_StrIdLinea;
    var Datos_Lineas_StrDescripcion;

    var ValidarGestionLineas = "ValidarGestionLineas";
    $("#summary_Lineas").dxValidationSummary(
	{
	    validationGroup: ValidarGestionLineas
	});

    $("#txtIdLinea").dxTextBox({
        tabIndex: 23101110,
        accessKey: "StrIdLinea",
        onValueChanged: function (data) {
            Datos_Lineas_StrIdLinea = data.value;
        }
		, onFocusOut: function (data) {
		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenLineas, "StrIdLinea", "StrDescripcion", data.component._changedValue);
		    }
		}

    }).dxValidator({
        validationGroup: ValidarGestionLineas,
        validationRules: [{
            type: "required",
            message: "Debe indicar el código de la Línea"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código de la Línea no puede ser mayor a 50 caracteres"
        }]
    });

    $("#txtIdLinea").focus();
    $("#txtLineas_Descripcion").dxTextBox({
        tabIndex: 23101111,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_Lineas_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionLineas,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción de la Línea"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción de la Línea no puede ser mayor a 50 caracteres"
        }]
    });

    $("#txtLineas_UVT").dxNumberBox({
        tabIndex: 23101112,
        onValueChanged: function (data) {
            Datos_Lineas_UVT = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionLineas,
        validationRules: [{
            type: "pattern",
            pattern: /^[^.,]+$/,
            message: "No se permite números decimales"
        }]
    });

    //Botón guardar
    $("#BtnGuardarLinea").dxButton({
        tabIndex: 23101113,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionLineas,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarLinea();
            }
        }
    });

    //Guardar Linea
    function GuardarLinea() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjLinea = ({
                StrIdLinea: Datos_Lineas_StrIdLinea,
                StrDescripcion: Datos_Lineas_StrDescripcion,
                IntUVT: Datos_Lineas_UVT

            });

            SrvLineas.Guardar(ObjLinea).then(function (data) {


                var NuevoLinea = [
								{
								    StrIdLinea: Datos_Lineas_StrIdLinea,
								    StrDescripcion: Datos_Lineas_StrDescripcion,
								    IntUVT: Datos_Lineas_UVT,

								}];
                CodigoLineaGlobal = data.Datos.StrIdLinea;
                $rootScope.cargarLineas(NuevoLinea);
                //$("#gridLineas").dxDataGrid("instance").refresh();
                FocoRegistro(data.Datos.StrIdLinea);
                //$("#gridLineas").dxDataGrid("instance").refresh();
                //$("#gridLineas").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_Lineas');
                $("#PnlGridLineas").show();
                $("#PnlGestionLineas").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtStrIdLinea').focus();
            });
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjLinea = ({
                StrIdLinea: Datos_Lineas_StrIdLinea,
                StrDescripcion: Datos_Lineas_StrDescripcion,
                IntUVT: Datos_Lineas_UVT
            });

            SrvLineas.Editar(ObjLinea, CodigoLineaGlobal).then(function (data) {

                var LineaActualizado =
				{
				    StrIdLinea: Datos_Lineas_StrIdLinea,
				    StrDescripcion: Datos_Lineas_StrDescripcion,
				    IntUVT: Datos_Lineas_UVT,
				}

                //Si solo cambio datos del Linea, entonces solo hacemos update
                AlmacenLineas.push([{
                    type: "update",
                    key: data.Datos.StrIdLinea,
                    data: LineaActualizado
                }]);

                limpiarLinea();


                //$("#gridLineas").dxDataGrid("instance").refresh();
                FocoRegistro(data.Datos.StrIdLinea);
                //$("#gridLineas").dxDataGrid("instance").focus();

                //Cierro la vista modal				
                //cerrarModal('modal_Lineas');
                $("#PnlGridLineas").show();
                $("#PnlGestionLineas").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtStrIdLinea').focus();
            });
        }
    }

    // Enfocar registro agregado
    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridLineas").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoLinea = function () {
        limpiarLinea();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdLinea"]').attr('id', 'txtStrIdLinea');
        setTimeout(function () {
            $('#txtStrIdLinea').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarLinea = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }
        //Se agrega este proceso para validar si el usuario le dio ver o editar

        CodigoLineaGlobal = data.Linea;
        $("#txtIdLinea").dxTextBox({
            value: data.StrIdLinea,
            disabled: solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
        $("#txtLineas_Descripcion").dxTextBox({
            value: data.StrDescripcion,
            disabled: solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        })
        $("#txtLineas_UVT").dxNumberBox({
            value: data.IntUVT,
            disabled: solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
        Proceso = "Editar";
        //Deshabilitamos el control de cogido cuando se edita ya que es la clave primaria
        $("#txtIdLinea").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);

        $("#BtnGuardarLinea").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    //Limpia la pantalla para crear nuevo registro
    limpiarLinea = function () {
        $("#txtIdLinea").dxTextBox({ disabled: false });
        $("#txtIdLinea").dxTextBox({ value: "" });
        $("#txtLineas_Descripcion").dxTextBox({ value: "" });
        $("#txtLineas_UVT").dxNumberBox({ value: "" });
        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    $("#BtnCancelarLinea").dxButton({
        tabIndex: 4,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlGridLineas").show();
            $("#PnlGestionLineas").hide();
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoLineaGlobal != undefined && CodigoLineaGlobal != "") {
                AlmacenLineas.byKey(CodigoLineaGlobal).done(function (data) {
                    //abrirModal('modal_Lineas');
                    $("#PnlGridLineas").hide();
                    $("#PnlGestionLineas").show();
                    $rootScope.editarLinea(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});

//Gestionar consulta y edición
function LineasIrAConsulta() {
    $("#PnlGridLineas").show();
    $("#PnlGestionLineas").hide();
}

function LineasIrAGestion() {
    $("#PnlGridLineas").hide();
    $("#PnlGestionLineas").show();
}
