Vendedores_Storage = [];
AlmacenVendedores = new DevExpress.data.ArrayStore({
    key: "StrIdVendedor",

    data: Vendedores_Storage
});



//Controlador de Consulta de Grid
app.controller('ConsultaVendedoresController', function ConsultaVendedoresController($scope, $rootScope, $location, SrvVendedores, SrvComboTabla) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Vendedores");
    $('#lblRutaPagina').text("Vendedores");


    ObtenerVendedores();

    function ObtenerVendedores() {
        Vendedores_Storage = [];

        SrvVendedores.Obtener().then(function (response) {

            Eliminar = response.Eliminar;
            Agregar = response.Ingresar;
            Editar = response.Editar
            AlmacenVendedores = new DevExpress.data.ArrayStore({
                key: "StrIdVendedor",
                data: response.Datos
            });

            //Cargar Grid gridVendedores
            $("#gridVendedores").dxDataGrid({
                dataSource: {
                    store: AlmacenVendedores,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "Vendedores",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "StrIdVendedor",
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
                    $("#gridVendedores").dxDataGrid({
                        onToolbarPreparing: function (e) {
                            e.toolbarOptions.items.unshift({

                                location: "after",
                                widget: "dxButton",
                                options: {
                                    icon: "refresh", elementAttr: { title: "Actualizar" },
                                    onClick: function () {
                                        ObtenerVendedores();
                                    }
                                }
                            },
                                {
                                    location: "after",
                                    widget: "dxButton",
                                    visible: Agregar, options: {
                                        icon: "add", elementAttr: { title: "Nuevo" },
                                        onClick: function () {
                                            VendedoresIrAGestion();
                                            $rootScope.nuevoVendedores();
                                        }
                                    }
                                })
                        }
                    });
                },

                onFocusedRowChanged: function (e) {
                    try {
                        CodigoVendedoresGlobal = e.row.key;
                    } catch (e) {
                        $("#gridVendedores").dxDataGrid("instance").refresh();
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
                                        VendedoresIrAGestion();
                                        var data =
                                        {
                                            StrIdVendedor: options.data.StrIdVendedor,
                                            StrNombre: options.data.StrNombre,
                                            StrCargo: options.data.StrCargo,
                                            StrCedula: options.data.StrCedula,
                                            StrSupervisor: options.data.StrSupervisor,
                                            IntListaPrecios: options.data.IntListaPrecios,
                                            StrReferencia: options.data.StrReferencia,
                                            StrPwd: options.data.StrPwd,
                                            IntEstado: options.data.IntEstado,
                                            StrVendDato1: options.data.StrVendDato1,
                                            StrSucursal: options.data.StrSucursal,
                                            IdSeguridad: options.data.IdSeguridad


                                        };
                                        $rootScope.editarVendedores(data);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                        .append(
                                $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
                                    elementAttr: { title: "Eliminar" },
                                    onClick: function () {
                                        LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro ' + options.data.StrIdVendedor + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarVendedores, options.data.StrIdVendedor);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                            .append($(""))
                            .appendTo(container);
                    }



                },

                {
                    dataField: "StrIdVendedor",
                    caption: "Codigo",
                    dataType: "string",
                    width: "20%",
                },
                {
                    caption: "Nombre",
                    dataField: "StrNombre",
                    dataType: "string",

                }, {

                    caption: "Estado",
                    dataField: "IntEstado",
                    dataType: "int",
                    lookup: {
                        dataSource: lista_estados,
                        displayExpr: "descripcion",
                        valueExpr: "codigo"
                    }



                }, {

                    caption: "Sucursal",
                    dataField: "StrSucursal",
                    dataType: "string",


                }

                ]

            });


        });

    }

    function CargarVendedores(data) {
        if (data != "") {
            data.forEach(function (d) {
                Documentos = d;
                AlmacenVendedores.push([{ type: "insert", data: Documentos }]);
            });
        }
    }
    ////**************************************************************************



    $scope.CodigoVendedores;
    //Consultar Vendedores
    $rootScope.consultarVendedores = function (data) {
        Vendedores = data;
        $rootScope.cargarVendedores(Vendedores);
        $("#gridVendedores").dxDataGrid({
            dataSource: {
                store: AlmacenVendedores,
                reshapeOnPush: true
            }
        });
        $("#gridVendedores").dxDataGrid("instance").refresh();

    }
    //Eliminar Vendedores
    $rootScope.EliminarVendedores = function (Vendedores) {
        SrvVendedores.Eliminar(Vendedores).then(function (dato) {
            AlmacenVendedores.push([{
                type: "remove",
                key: Vendedores
            }]);

            $("#gridVendedores").dxDataGrid("instance").refresh();
        });
    }

    //Boton actualizar
    $("#BtnActualizarVendedor").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            ObtenerVendedores();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarVendedores = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Vendedores_Storage = d;
                AlmacenVendedores.push([{ type: "insert", data: Vendedores_Storage }]);
            });
        }
    }

    var lista_estados = [{ codigo: "0", descripcion: "Inactivo" }, { codigo: "1", descripcion: "Activo" }];

});

//Controlador de gestión del Vendedor
app.controller('GestionVendedoresController', function GestionVendedoresController($scope, $rootScope, $location, SrvVendedores, SrvComboTabla) {
    var

    Datos_Vendedor_StrIdVendedor = "",
    Datos_Vendedor_StrNombre = "",
    Datos_Vendedor_StrCargo = "",
    Datos_Vendedor_StrCedula = "",
    Datos_Vendedor_StrSupervisor = "",
    Datos_Vendedor_IntListaPrecios = "",
    Datos_Vendedor_StrReferencia = "",
    Datos_Vendedor_StrPwd = "",
    Datos_Vendedor_IntEstado = 0;
    Datos_Vendedor_StrVendDato1 = "",
    Datos_Vendedor_StrSucursal = "",
    Datos_Vendedor_IdSeguridad = "";


    var ValidarGestionVendedores = "ValidarGestionVendedores";
    $("#summary_Vendedores").dxValidationSummary(
	{
	    validationGroup: ValidarGestionVendedores
	});


    /*Campos del maestro con sus validaciones*/
    $("#txtVendedor_Codigo").dxTextBox({
        tabIndex: 23101230,
        accessKey: "StrIdVendedor",
        onValueChanged: function (data) {
            Datos_Vendedor_StrIdVendedor = data.value;
        }
		, onFocusOut: function (data) {
		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenVendedores, "StrIdVendedor", "StrNombre", data.component._changedValue);
		    }
		}

    }).dxValidator({
        validationGroup: ValidarGestionVendedores,
        validationRules: [{
            type: "required",
            message: "Debe Indicar el código del Vendedor"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "El código del Vendedor no puede ser mayor a 50 caracteres"
        }]
    });


    $("#txtVendedores_Nombre").dxTextBox({
        tabIndex: 23101231,
        name: "controlNombre",
        onValueChanged: function (data) {
            Datos_Vendedor_StrNombre = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionVendedores,
        validationRules: [{
            type: "required",
            message: "Debe indicar el nombre del Vendedor"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El nombre del Vendedor no puede ser mayor a 50 caracteres"
        }]
    });


    //General//

    SrvComboTabla.ObtenerFiltro({
        Titulo: "Cargo",
        Nombre: 'txtMaestroVendedores_Cargo',
        urlapi: 'api/Cargos/Consultar?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        index: 23101232,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionVendedores"
    }).then(function (Datos) {
        $scope.txtMaestroVendedores_Cargo = Datos;
    });


    SrvComboTabla.ObtenerFiltro({
        Titulo: "ReporteA",
        Nombre: 'txtMaestroVendedores_ReporteA',
        urlapi: 'api/Vendedores/Consultar?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        index: 23101233,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionVendedores"
    }).then(function (Datos) {
        $scope.txtMaestroVendedores_ReporteA = Datos;
    });


    $("#txtVendedores_ListaPr").dxNumberBox({
        tabIndex: 23101234,
        name: "Lista Precios",
        onValueChanged: function (data) {
            Datos_Vendedor_IntListaPrecios = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionVendedores,
        validationRules: [{
            type: "stringLength",
            max: 6,
            min: 0,
            message: "La Lista de Precios no permite más de 6 dígitos."
        }]
    });


    SrvComboTabla.ObtenerFiltro({
        Titulo: "Referencia",
        Nombre: 'txtMaestroVendedores_Referencia',
        urlapi: 'api/Referencias/Consultar?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        index: 23101235,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionVendedores"
    }).then(function (Datos) {
        $scope.txtMaestroVendedores_Referencia = Datos;
    });

    $("#txtVendedores_Dato").dxTextBox({
        tabIndex: 23101236,
        name: "Dato",
        onValueChanged: function (data) {
            Datos_Vendedor_StrVendDato1 = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionVendedores,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El Dato no puede ser mayor a 50 caracteres"
        }]
    });


    SrvComboTabla.ObtenerFiltro({
        Titulo: "Sucursal",
        Nombre: 'txtMaestroVendedores_Sucursal',
        urlapi: 'api/Sucursales/Consultar?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        index: 23101237,
        LargoCodigo: 4,
        LargoTexto: 8,
        Grupo_Validacion: "ValidarGestionVendedores"
    }).then(function (Datos) {
        $scope.txtMaestroVendedores_Sucursal = Datos;
    });


    $("#txtVendedores_Clave").dxTextBox({
        tabIndex: 23101238,
        name: "Clave",
        onValueChanged: function (data) {
            Datos_Vendedor_StrPwd = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionVendedores,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La Clave del Vendedor no puede ser mayor a 50 caracteres"
        }]
    });


    $("#txtVendedores_Activo").dxCheckBox({
        tabIndex: 23101239,
        value: false,
        text: 'Activo',
        onValueChanged: function (data) {

            Datos_Vendedor_IntEstado = (data.value) ? 1 : 0;

        }
    });


    //Botón guardar
    $("#BtnActualizarVendedor").dxButton({
        tabIndex: 231012310,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionVendedores,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarVendedores();
            }
        }
    });

    $("#BtnCancelarVendedor").dxButton({
        //tabIndex: 23101241,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlgridVendedores").show();
            $("#PnlGestionVendedores").hide();
        }
    });



    //Guardar Vendedores
    function GuardarVendedores() {
        //Nuevo
        if (Proceso == "Nuevo") {

            if (Datos_Vendedor_IntListaPrecios ==  "") {

                Datos_Vendedor_IntListaPrecios = 0


            } else {

                $("#txtVendedores_ListaPr").dxNumberBox({ value: Datos_Vendedor_IntListaPrecios });

            }


            var ObjVendedores = ({


                StrIdVendedor: Datos_Vendedor_StrIdVendedor,
                StrNombre: Datos_Vendedor_StrNombre,
                StrCargo: txt_hgi_txtMaestroVendedores_Cargo,
                StrSupervisor: txt_hgi_txtMaestroVendedores_ReporteA,
                IntListaPrecios: Datos_Vendedor_IntListaPrecios,
                StrReferencia: txt_hgi_txtMaestroVendedores_Referencia,
                StrVendDato1: Datos_Vendedor_StrVendDato1,
                StrSucursal: txt_hgi_txtMaestroVendedores_Sucursal,
                StrPwd: Datos_Vendedor_StrPwd,
                IntEstado: Datos_Vendedor_IntEstado,
                IdSeguridad: Datos_Vendedor_IdSeguridad


            });

            SrvVendedores.Guardar(ObjVendedores).then(function (data) {


                var nuevoVendedores = [
                                {
                                    StrIdVendedor: data.Datos.StrIdVendedor,
                                    StrNombre: data.Datos.StrNombre,
                                    StrCargo: data.Datos.StrCargo,
                                    StrSupervisor: data.Datos.StrSupervisor,
                                    IntListaPrecios: data.Datos.IntListaPrecios,
                                    StrReferencia: data.Datos.StrReferencia,
                                    StrVendDato1: data.Datos.StrVendDato1,
                                    StrSucursal: data.Datos.StrSucursal,
                                    StrPwd: data.Datos.StrPwd,
                                    IntEstado: data.Datos.IntEstado,
                                    IdSeguridad: data.Datos.IdSeguridad


                                }];
                CodigoVendedoresGlobal = data.Datos.StrIdVendedor;
                $rootScope.cargarVendedores(nuevoVendedores);
                FocoRegistro(data.Datos.StrIdVendedor);
                $("#gridVendedores").dxDataGrid("instance").refresh();
                $("#gridVendedores").dxDataGrid("instance").focus();

                //Cierro la vista modal
                //cerrarModal('modal_Vendedores');
                $("#PnlgridVendedores").show();
                $("#PnlGestionVendedores").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtVendedor_Codigo').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            if (Datos_Vendedor_IntListaPrecios == "" || Datos_Vendedor_IntListaPrecios == undefined || Datos_Vendedor_IntListaPrecios == null) {

                Datos_Vendedor_IntListaPrecios = 0


            } else {

                $("#txtVendedores_ListaPr").dxNumberBox({ value: Datos_Vendedor_IntListaPrecios });

            }

            var ObjVendedores = ({

                StrIdVendedor: Datos_Vendedor_StrIdVendedor,
                StrNombre: Datos_Vendedor_StrNombre,
                StrCargo: txt_hgi_txtMaestroVendedores_Cargo,
                StrSupervisor: txt_hgi_txtMaestroVendedores_ReporteA,
                IntListaPrecios: Datos_Vendedor_IntListaPrecios,
                StrReferencia: txt_hgi_txtMaestroVendedores_Referencia,
                StrVendDato1: Datos_Vendedor_StrVendDato1,
                StrSucursal: txt_hgi_txtMaestroVendedores_Sucursal,
                StrPwd: Datos_Vendedor_StrPwd,
                IntEstado: Datos_Vendedor_IntEstado,
                IdSeguridad: Datos_Vendedor_IdSeguridad

            });

            SrvVendedores.Editar(ObjVendedores, CodigoVendedoresGlobal).then(function (data) {

                var VendedoresActualizado =


                                {
                                    StrIdVendedor: data.Datos.StrIdVendedor,
                                    StrNombre: data.Datos.StrNombre,
                                    StrCargo: data.Datos.StrCargo,
                                    StrSupervisor: data.Datos.StrSupervisor,
                                    IntListaPrecios: data.Datos.IntListaPrecios,
                                    StrReferencia: data.Datos.StrReferencia,
                                    StrVendDato1: data.Datos.StrVendDato1,
                                    StrSucursal: data.Datos.StrSucursal,
                                    StrPwd: data.Datos.StrPwd,
                                    IntEstado: data.Datos.IntEstado,
                                    IdSeguridad: data.Datos.IdSeguridad
                                }



                //Si solo cambio datos del Vendedor, entonces solo hacemos update
                AlmacenVendedores.push([{
                    type: "update",
                    key: data.Datos.StrIdVendedor,
                    data: VendedoresActualizado
                }]);

                LimpiarVendedores();
                FocoRegistro(data.Datos.StrIdVendedor);
                $("#gridVendedores").dxDataGrid("instance").refresh();
                $("#gridVendedores").dxDataGrid("instance").focus();
                //Cierro la vista modal				
                //cerrarModal('modal_Vendedores');
                $("#PnlgridVendedores").show();
                $("#PnlGestionVendedores").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtVendedor_Codigo').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridVendedores").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevoVendedores = function () {
        LimpiarVendedores();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdVendedor"]').attr('id', 'txtVendedor_Codigofoco');
        setTimeout(function () {
            $('#txtVendedor_Codigofoco').focus();
        }, 500);

    }


    //Editar
    $rootScope.editarVendedores = function (data) {
        CodigoVendedoresGlobal = data.StrIdVendedor;
        $("#txtVendedor_Codigo").dxTextBox({ value: data.StrIdVendedor });
        $("#txtVendedores_Nombre").dxTextBox({ value: data.StrNombre });
        Set_txtMaestroVendedores_Cargo(data.StrCargo);
        Set_txtMaestroVendedores_ReporteA(data.StrSupervisor);
        $("#txtVendedores_ListaPr").dxNumberBox({ value: data.IntListaPrecios });
        Set_txtMaestroVendedores_Referencia(data.StrReferencia),
        $("#txtVendedores_Dato").dxTextBox({ value: data.StrVendDato1 }),
        Set_txtMaestroVendedores_Sucursal(data.StrSucursal),
        $("#txtVendedores_Clave").dxTextBox({ value: data.StrPwd }),
        $("#txtVendedores_Activo").dxCheckBox({ value: data.IntEstado });


        Proceso = "Editar";
        //Deshabilitamos el control de cógido
        $("#txtVendedor_Codigo").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlNombre"]').focus();
        }, 500);



    }

    //Limpia la pantalla para crear nuevo registro
    LimpiarVendedores = function () {

        $("#txtVendedor_Codigo").dxTextBox({ value: "" });
        $("#txtVendedor_Codigo").dxTextBox({ disabled: false });
        $("#txtVendedores_Nombre").dxTextBox({ value: "" });
        Set_txtMaestroVendedores_Cargo("");
        Set_txtMaestroVendedores_ReporteA("");
        $("#txtVendedores_ListaPr").dxNumberBox({ value: "" });
        Set_txtMaestroVendedores_Referencia(""),
        $("#txtVendedores_Dato").dxTextBox({ value: "" }),
        Set_txtMaestroVendedores_Sucursal(""),
        $("#txtVendedores_Clave").dxTextBox({ value: "" });
        $("#txtVendedores_Activo").dxCheckBox({ value: "" });


        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }


    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoVendedoresGlobal != undefined && CodigoVendedoresGlobal != "") {
                AlmacenVendedores.byKey(CodigoVendedoresGlobal)
                    .done(function (data) {
                        //abrirModal('modal_Vendedores');
                        $("#PnlgridVendedores").hide();
                        $("#PnlGestionVendedores").show();
                        $rootScope.editarVendedores(data);
                    })
                    .fail(function (error) {
                        console.log(error);
                    });
            }
        }

    });



});



//Gestionar consulta y edición
function VendedoresIrAConsulta() {
    $("#PnlgridVendedores").show();
    $("#PnlGestionVendedores").hide();
}

function VendedoresIrAGestion() {
    $("#PnlgridVendedores").hide();
    $("#PnlGestionVendedores").show();
}
