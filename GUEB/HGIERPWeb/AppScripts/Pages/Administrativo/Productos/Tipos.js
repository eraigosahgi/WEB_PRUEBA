Tipos_Storage = [];
AlmacenTipos = new DevExpress.data.ArrayStore({
    key: "StrIdUnidad",

    data: Tipos_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaTiposController', function ConsultaTiposController($scope, $rootScope, $location, SrvTipos, SrvComboTabla) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Tipos");
    $('#lblRutaPagina').text("Tipos");

    ObtenerTipos();

    function ObtenerTipos() {
        Tipos_Storage = [];

        SrvTipos.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenTipos = new DevExpress.data.ArrayStore({
                key: "StrIdTipo",
                data: response.Datos
            });

            //Cargar Grid
            $("#gridTipos").dxDataGrid({
                dataSource: {
                    store: AlmacenTipos,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "Tipos",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "StrIdTipo",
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
                    $("#gridTipos").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerTipos();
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
                                            TiposIrAGestion();
                                            $rootScope.nuevoTipo();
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
                                ObtenerTipos();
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
                                TiposIrAGestion();
                                $rootScope.nuevoTipo();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoTipoGlobal = e.row.key;
                    } catch (e) {
                        $("#gridTipos").dxDataGrid("instance").refresh();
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
                                        TiposIrAGestion();
                                        var data =
                                        {
                                            StrIdTipo: options.data.StrIdTipo,
                                            StrDescripcion: options.data.StrDescripcion,
                                            StrConcepto: options.data.StrConcepto,
                                            StrConceptoAux: options.data.StrConceptoAux,
                                        };
                                        $rootScope.editarTipo(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdTipo + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTipo, options.data.StrIdTipo);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }
                },

                {
                    dataField: "StrIdTipo",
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

    function CargarTipos(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenTipos.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoTipo;
    //Consultar Tipos
    $rootScope.consultarTipos = function (data) {
        Tipos = data;
        $rootScope.cargarTipos(Tipos);
        $("#gridTipos").dxDataGrid({
            dataSource: {
                store: AlmacenTipos,
                reshapeOnPush: true
            }
        });
        $("#gridTipos").dxDataGrid("instance").refresh();

    }
    //Eliminar Tipo
    $rootScope.EliminarTipo = function (Tipo) {
        SrvTipos.Eliminar(Tipo).then(function (data) {
            AlmacenTipos.push([{
                type: "remove",
                key: Tipo
            }]);

            $("#gridTipos").dxDataGrid("instance").refresh();
        });
    }
    //Boton actualizar
    $("#BtnActualizarTipo").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerTipos();
        }
    });
    //Carga los Datos al array
    $rootScope.cargarTipos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Tipos_Storage = d;
                AlmacenTipos.push([{ type: "insert", data: Tipos_Storage }]);
            });
        }
    }

});

//Controlador de gestión del Tipo
app.controller('GestionTiposController', function GestionTiposController($scope, $rootScope, $location, SrvTipos, SrvComboTabla) {
    var Datos_Tipo_StrIdTipo;
    var Datos_Tipo_StrDescripcion;
    var Datos_Tipo_StrConcepto;
    var Datos_Tipo_StrConceptoAux;

    var ValidarGestionTipos = "ValidarGestionTipos";
    $("#summary_Tipos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionTipos
	});

    $("#txtIdTipo").dxTextBox({
        tabIndex: 23101140,
        accessKey: "StrIdTipo",
        onValueChanged: function (data) {
            Datos_Tipo_StrIdTipo = data.value;
        }
		, onFocusOut: function (data) {
		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenTipos, "StrIdTipo", "StrDescripcion", data.component._changedValue);
		    }
		}

    }).dxValidator({
        validationGroup: ValidarGestionTipos,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el código del Tipo"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código del Tipo no puede ser mayor a 50 caracteres"
        }]
    });


    $("#txtTipo_Descripcion").dxTextBox({
        tabIndex: 23101141,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_Tipo_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionTipos,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción del Tipo"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción del Tipo no puede ser mayor a 50 caracteres"
        }]
    });


    SrvComboTabla.ObtenerFiltro({
        Titulo: "Concepto",
        Nombre: 'txtMaestroTipo_Concepto',
        urlapi: '/api/ConceptosPago/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 23101142,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionTipo"
    }).then(function (Datos) {
        $scope.txtMaestroTipo_Concepto = Datos;
    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: "Concepto Aux",
        Nombre: 'txtMaestroTipo_ConceptoAux',
        urlapi: '/api/ConceptosPago/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 23101143,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionTipo"
    }).then(function (Datos) {
        $scope.txtMaestroTipo_ConceptoAux = Datos;
    });


    //Botón guardar
    $("#BtnGuardarTipo").dxButton({
        tabIndex: 23101144,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionTipos,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarTipo();
            }
        }
    });

    $("#BtnCancelarTipo").dxButton({
        tabIndex: 23101145,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlGridTipos").show();
            $("#PnlGestionTipos").hide();
        }
    });
   

    //Guardar Tipo
    function GuardarTipo() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjTipo = ({
                StrIdTipo: Datos_Tipo_StrIdTipo,
                StrDescripcion: Datos_Tipo_StrDescripcion,
                StrConcepto: txt_hgi_txtMaestroTipo_Concepto,
                StrConceptoAux: txt_hgi_txtMaestroTipo_ConceptoAux

            });

            SrvTipos.Guardar(ObjTipo).then(function (data) {


                var NuevoTipo = [
								{
								    StrIdTipo: Datos_Tipo_StrIdTipo,
								    StrDescripcion: Datos_Tipo_StrDescripcion,
								    StrConcepto: txt_hgi_txtMaestroTipo_Concepto,
								    StrConceptoAux: txt_hgi_txtMaestroTipo_ConceptoAux

								}];
                CodigoTipoGlobal = data.Datos.StrIdTipo;
                $rootScope.cargarTipos(NuevoTipo);
                FocoRegistro(data.Datos.StrIdTipo);
                $("#gridTipos").dxDataGrid("instance").refresh();
                $("#gridTipos").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_Tipos');
                $("#PnlGridTipos").show();
                $("#PnlGestionTipos").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtStrIdTipo').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjTipo = ({
                StrIdTipo: Datos_Tipo_StrIdTipo,
                StrDescripcion: Datos_Tipo_StrDescripcion,
                StrConcepto: txt_hgi_txtMaestroTipo_Concepto,
                StrConceptoAux: txt_hgi_txtMaestroTipo_ConceptoAux
            });

            SrvTipos.Editar(ObjTipo, CodigoTipoGlobal).then(function (data) {

                var TipoActualizado =


								{
								    StrIdTipo: Datos_Tipo_StrIdTipo,
								    StrDescripcion: Datos_Tipo_StrDescripcion,
								    StrConcepto: txt_hgi_txtMaestroTipo_Concepto,
								    StrConceptoAux: txt_hgi_txtMaestroTipo_ConceptoAux
								}



                //Si solo cambio datos del Tipo, entonces solo hacemos update
                AlmacenTipos.push([{
                    type: "update",
                    key: data.Datos.StrIdTipo,
                    data: TipoActualizado
                }]);

                limpiarTipo();
                FocoRegistro(data.Datos.StrIdTipo);
                $("#gridTipos").dxDataGrid("instance").refresh();
                $("#gridTipos").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_Tipos');
                $("#PnlGridTipos").show();
                $("#PnlGestionTipos").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtStrIdTipo').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridTipos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoTipo = function () {
        limpiarTipo();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdTipo"]').attr('id', 'txtStrIdTipo');
        setTimeout(function () {
            $('#txtStrIdTipo').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarTipo = function (data) {
        CodigoTipoGlobal = data.Tipo;
        $("#txtIdTipo").dxTextBox({ value: data.StrIdTipo });
        $("#txtTipo_Descripcion").dxTextBox({ value: data.StrDescripcion })
        Set_txtMaestroTipo_Concepto(data.StrConcepto);
        Set_txtMaestroTipo_ConceptoAux(data.StrConceptoAux);
        Proceso = "Editar";
        //Deshabilitamos el control de cogido
        $("#txtIdTipo").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);
    }

    //Limpia la pantalla para crear nuevo registro
    limpiarTipo = function () {
        $("#txtIdTipo").dxTextBox({ disabled: false });
        $("#txtIdTipo").dxTextBox({ value: "" });
        $("#txtTipo_Descripcion").dxTextBox({ value: "" });
        Set_txtMaestroTipo_Concepto("");
        Set_txtMaestroTipo_ConceptoAux("");
        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

   

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoTipoGlobal != undefined && CodigoTipoGlobal != "") {
                AlmacenTipos.byKey(CodigoTipoGlobal)
					.done(function (data) {
					    //abrirModal('modal_Tipos');
					    $("#PnlGridTipos").hide();
					    $("#PnlGestionTipos").show();
					    $rootScope.editarTipo(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }

    });



});

//Gestionar consulta y edición
function TiposIrAConsulta() {
    $("#PnlGridTipos").show();
    $("#PnlGestionTipos").hide();
}

function TiposIrAGestion() {
    $("#PnlGridTipos").hide();
    $("#PnlGestionTipos").show();
}
