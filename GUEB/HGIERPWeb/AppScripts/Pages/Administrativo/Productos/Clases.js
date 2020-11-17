Clases_Storage = [];
AlmacenClases = new DevExpress.data.ArrayStore({
    key: "StrIdClase",

    data: Clases_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaClasesController', function ConsultaClasesController($scope, $rootScope, $location, SrvClases, SrvComboTabla, SrvConceptosPago) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Clases");
    $('#lblRutaPagina').text("Clases");

    var lista_conceptos;


    SrvConceptosPago.ObtenerSinPermiso().then(function (Datos) {
        lista_conceptos = Datos;
        ObtenerClases();
    });

    function ObtenerClases() {
        Clases_Storage = [];

        SrvClases.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenClases = new DevExpress.data.ArrayStore({
                key: "StrIdClase",
                data: response.Datos
            });

            //Cargar Grid
            $("#gridClases").dxDataGrid({
                dataSource: {
                    store: AlmacenClases,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "Clases",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "StrIdClase",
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
                    $("#gridClases").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerClases();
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
                                            ClasesIrAGestion();
                                            $rootScope.nuevoClase();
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
                                ObtenerClases();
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
                                ClasesIrAGestion();
                                $rootScope.nuevoClase();
                            }
                        }
                    })
                },
                onFocusedRowChanged: function (e) {
                    try {
                        CodigoClaseGlobal = e.row.key;
                    } catch (e) {
                        $("#gridClases").dxDataGrid("instance").refresh();
                    }
                },
                columns: [
                {
                    caption: "Gestión",
                    width: "auto",
                    cellTemplate: function (container, options) {

                        Agregar = options.data.Ingresar;

                        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
                        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

                        $("<div>")
                            .append(
                                $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Editar" },
                                    onClick: function () {
                                        ClasesIrAGestion();
                                        var data =
                                        {
                                            StrIdClase: options.data.StrIdClase,
                                            StrDescripcion: options.data.StrDescripcion,
                                            StrConcepto: options.data.StrConcepto,
                                            StrCuentaNIIF: options.data.StrCuentaNIIF,
                                            StrCuentaPCGA: options.data.StrCuentaPCGA,
                                            IntTipo: options.data.IntTipo,
                                            StrIdBanco: options.data.StrIdBanco,
                                            StrIdBancoTCredito: options.data.StrIdBancoTCredito,
                                            IdSeguridad: options.data.IdSeguridad

                                        };
                                        $rootScope.editarClase(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdClase + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarClase, options.data.StrIdClase);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }
                },

                {
                    dataField: "StrIdClase",
                    caption: "Codigo",
                    dataType: "string",
                    width: "20%",
                },
                {
                    caption: "Descripción",
                    dataField: "StrDescripcion",
                    dataType: "string",
                },
                {
                    caption: "Tipo",
                    dataField: "IntTipo",
                    dataType: "Int",

                },
                {
                    caption: "Concepto",
                    dataField: "StrConcepto",
                    lookup: {
                        dataSource: lista_conceptos,
                        displayExpr: "Descripcion",
                        valueExpr: "Codigo"
                    }
                }
                ]



            });


        });



    }

    function CargarClases(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenClases.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoClase;
    //Consultar Clases
    $rootScope.ConsultarTipoClase = function (data) {
        Clases = data;
        $rootScope.cargarClases(Clases);
        $("#gridClases").dxDataGrid({
            dataSource: {
                store: AlmacenClases,
                reshapeOnPush: true
            }
        });
        $("#gridClases").dxDataGrid("instance").refresh();

    }
    //Eliminar Clase
    $rootScope.EliminarClase = function (Clase) {
        SrvClases.Eliminar(Clase).then(function (data) {
            AlmacenClases.push([{
                type: "remove",
                key: Clase
            }]);

            $("#gridClases").dxDataGrid("instance").refresh();
        });
    }
    //Boton actualizar
    $("#BtnActualizarClase").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerClases();
        }
    });
    //Carga los Datos al array
    $rootScope.cargarClases = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Clases_Storage = d;
                AlmacenClases.push([{ type: "insert", data: Clases_Storage }]);
            });
        }
    }

});

//Controlador de gestión del Clase
app.controller('GestionClasesController', function GestionClasesController($scope, $rootScope, $location, SrvClases, SrvComboTabla, SrvDatosFijos) {
    var Datos_StrIdClase = "";
    var Datos_StrDescripcion = "";
    var Datos_StrConcepto = "";
    var Datos_StrCuentaNIIF = "";
    var Datos_StrCuentaPCGA = "";
    var Datos_IntTipo = 0;
    var Datos_StrIdBanco = "";
    var Datos_StrIdBancoTCredito = "";
    var Datos_IdSeguridad = "";


    var ValidarGestionClases = "ValidarGestionClases";
    $("#summary_Clases").dxValidationSummary(
	{
	    validationGroup: ValidarGestionClases
	});

    $("#txtStrIdClase").dxTextBox({
        tabIndex: 23101130,
        index: 101431000,
        accessKey: "StrIdClase",
        onValueChanged: function (data) {
            Datos_StrIdClase = data.value;
        }
		, onFocusOut: function (data) {
		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenClases, "StrIdClase", "StrDescripcion", data.component._changedValue);
		    }
		}

    }).dxValidator({
        validationGroup: ValidarGestionClases,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el código de la Clase"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código de la Clase no puede ser mayor a 50 caracteres"
        }]
    });


    $("#txtDescripcion").dxTextBox({
        tabIndex: 23101131,
        index: 101431001,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_StrDescripcion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionClases,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción de la Clase"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción de la Clase no puede ser mayor a 50 caracteres"
        }]
    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: "Concepto",
        Nombre: 'txtMaestroClases_Concepto',
        urlapi: '/api/ConceptosPago/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 23101132,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionClases"
    }).then(function (Datos) {
        $scope.txtMaestroClases_Concepto = Datos;
    });
 


    SrvComboTabla.ObtenerFiltro({
        Titulo: "Cuenta NIIF",
        Nombre: 'txtMaestroClases_CuentaNIIF',
        urlapi: '/api/PlanContable/ConsultarNIIF?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        index: 23101133,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionClases"
    }).then(function (Datos) {
        $scope.txtMaestroClases_CuentaNIIF = Datos;
    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: "Cuenta PCGA",
        Nombre: 'txtMaestroClases_CuentaPCGA',
        urlapi: '/api/PlanContable/ConsultarPCGA?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        index: 23101134,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionClases"
    }).then(function (Datos) {
        $scope.txtMaestroClases_CuentaPCGA = Datos;
    });


    SrvComboTabla.ObtenerFiltro({
        Titulo: "Banco",
        Nombre: 'txtMaestroClases_Banco',
        urlapi: 'api/Bancos/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 23101135,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionClases"
    }).then(function (Datos) {
        $scope.txtMaestroClases_Banco = Datos;
    });


    SrvComboTabla.ObtenerFiltro({
        Titulo: "BancoTCredito",
        Nombre: 'txtMaestroClases_BancoTCredito',
        urlapi: '/api/Bancos/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 23101136,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionClases"
    }).then(function (Datos) {
        $scope.txtMaestroClases_BancoTCredito = Datos;
    });



    SrvDatosFijos.ConsultarTipoClase().then(function (Datos) {
       // Datos_IntTipo = Datos;
        $("#txtTipo").dxSelectBox({
            tabIndex: 23101137,
            index: 101431007,
            dataSource: Datos,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            searchEnabled: true,
            onValueChanged: function (data) {
                Datos_IntTipo = data.value;

            }
        });

    });


    //Botón guardar
    $("#BtnActualizarClases").dxButton({
        tabIndex: 23101138,
        index: 101431008,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionClases,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarClase();
            }
        }
    });


    $("#BtnCancelarClases").dxButton({
        tabIndex: 23101139,
        index: 101431009,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlGridClases").show();
            $("#PnlGestionClases").hide();
        }
    });

    //Guardar Clase
    function GuardarClase() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjClase = ({

                StrIdClase: Datos_StrIdClase,
                StrDescripcion: Datos_StrDescripcion,
                StrConcepto: txt_hgi_txtMaestroClases_Concepto,
                StrCuentaNIIF: txt_hgi_txtMaestroClases_CuentaNIIF,
                StrCuentaPCGA: txt_hgi_txtMaestroClases_CuentaPCGA,
                IntTipo: Datos_IntTipo,
                StrIdBanco: txt_hgi_txtMaestroClases_Banco,
                StrIdBancoTCredito: txt_hgi_txtMaestroClases_BancoTCredito,
                IdSeguridad: Datos_IdSeguridad

            });

            SrvClases.Guardar(ObjClase).then(function (data) {


                var nuevoClase = [
								{

								    StrIdClase: Datos_StrIdClase,
								    StrDescripcion: Datos_StrDescripcion,
								    StrConcepto: txt_hgi_txtMaestroClases_Concepto,
								    StrCuentaNIIF: txt_hgi_txtMaestroClases_CuentaNIIF,
								    StrCuentaPCGA: txt_hgi_txtMaestroClases_CuentaPCGA,
								    IntTipo: Datos_IntTipo,
								    StrIdBanco: txt_hgi_txtMaestroClases_Banco,
								    StrIdBancoTCredito: txt_hgi_txtMaestroClases_BancoTCredito,
								    IdSeguridad: Datos_IdSeguridad


								}];
                CodigoClaseGlobal = data.Datos.StrIdClase;
                $rootScope.cargarClases(nuevoClase);
                FocoRegistro(data.Datos.StrIdClase);
                $("#gridClases").dxDataGrid("instance").refresh();
                $("#gridClases").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_Clases');
                $("#PnlGridClases").show();
                $("#PnlGestionClases").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtStrIdClase').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjClase = ({

                StrIdClase: Datos_StrIdClase,
                StrDescripcion: Datos_StrDescripcion,
                StrConcepto: txt_hgi_txtMaestroClases_Concepto,
                StrCuentaNIIF: txt_hgi_txtMaestroClases_CuentaNIIF,
                StrCuentaPCGA: txt_hgi_txtMaestroClases_CuentaPCGA,
                IntTipo: Datos_IntTipo,
                StrIdBanco: txt_hgi_txtMaestroClases_Banco,
                StrIdBancoTCredito: txt_hgi_txtMaestroClases_BancoTCredito,
                IdSeguridad: Datos_IdSeguridad

            });

            SrvClases.Editar(ObjClase, Datos_StrIdClase).then(function (data) {

                var ClaseActualizado =


								{

								    StrIdClase: Datos_StrIdClase,
								    StrDescripcion: Datos_StrDescripcion,
								    StrConcepto: txt_hgi_txtMaestroClases_Concepto,
								    StrCuentaNIIF: txt_hgi_txtMaestroClases_CuentaNIIF,
								    StrCuentaPCGA: txt_hgi_txtMaestroClases_CuentaPCGA,
								    IntTipo: Datos_IntTipo,
								    StrIdBanco: txt_hgi_txtMaestroClases_Banco,
								    StrIdBancoTCredito: txt_hgi_txtMaestroClases_BancoTCredito,
								    IdSeguridad: Datos_IdSeguridad

								}



                //Si solo cambio datos del Clase, entonces solo hacemos update
                AlmacenClases.push([{
                    type: "update",
                    key: data.Datos.StrIdClase,
                    data: ClaseActualizado
                }]);

                limpiarClase();
                FocoRegistro(data.Datos.StrIdClase);
                $("#gridClases").dxDataGrid("instance").refresh();
                $("#gridClases").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_Clases');
                $("#PnlGridClases").show();
                $("#PnlGestionClases").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtStrIdClase').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridClases").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoClase = function () {
        limpiarClase();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdClase"]').attr('id', 'txtStrIdClasefocus');
        setTimeout(function () {
            $('#txtStrIdClasefocus').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarClase = function (data) {
        CodigoClaseGlobal = data.Clase;
        $("#txtStrIdClase").dxTextBox({ value: data.StrIdClase });
        $("#txtDescripcion").dxTextBox({ value: data.StrDescripcion });
        Set_txtMaestroClases_Concepto(data.StrConcepto);
        Set_txtMaestroClases_CuentaNIIF(data.StrCuentaNIIF);
        Set_txtMaestroClases_CuentaPCGA(data.StrCuentaPCGA);
        $("#txtTipo").dxSelectBox({ value: data.IntTipo });
        Set_txtMaestroClases_Banco(data.StrIdBanco);
        Set_txtMaestroClases_BancoTCredito(data.StrIdBancoTCredito);



        Proceso = "Editar";
        //Deshabilitamos el control de cogido
        $("#txtStrIdClase").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);
    }

    //Limpia la pantalla para crear nuevo registro
    limpiarClase = function () {
        $("#txtStrIdClase").dxTextBox({ disabled: false });
        $("#txtStrIdClase").dxTextBox({ value: "" });
        $("#txtDescripcion").dxTextBox({ value: "" });
        Set_txtMaestroClases_Concepto("");
        Set_txtMaestroClases_CuentaNIIF("");
        Set_txtMaestroClases_CuentaPCGA("");
        $("#txtTipo").dxSelectBox({ value: false });
        Set_txtMaestroClases_Banco("");
        Set_txtMaestroClases_BancoTCredito("");


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }



    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoClaseGlobal != undefined && CodigoClaseGlobal != "") {
                AlmacenClases.byKey(CodigoClaseGlobal)
					.done(function (data) {
					    //abrirModal('modal_Clases');
					    $("#PnlGridClases").hide();
					    $("#PnlGestionClases").show();
					    $rootScope.editarClase(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }

    });



});

//Gestionar consulta y edición
function ClasesIrAConsulta() {
    $("#PnlGridClases").show();
    $("#PnlGestionClases").hide();
}

function ClasesIrAGestion() {
    $("#PnlGridClases").hide();
    $("#PnlGestionClases").show();
}
