Bodegas_Storage = [];
AlmacenBodegas = new DevExpress.data.ArrayStore({
    key: "IntIdBodega",

    data: Bodegas_Storage
});
//Cotrolador de Consulta de Grid
app.controller('ConsultaBodegasController', function ConsultaBodegasController($scope, $rootScope, $location, SrvBodegas, SrvDatosFijos, SrvComboTabla) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Bodegas");
    $('#lblRutaPagina').text("Bodegas");

    Maestro_Bodegas_Obtener();

    function Maestro_Bodegas_Obtener() {
        Bodegas_Storage = [];

        AlmacenBodegas = new DevExpress.data.ArrayStore({
            key: "IntIdBodega",
            data: Bodegas_Storage
        });
        SrvBodegas.Obtener().then(function (response) {
            $rootScope.consultarBodegas(response);



        });
    }
    $scope.CodigoBodega;
    //Consultar Bodegas
    $rootScope.consultarBodegas = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Bodegas = data;
        $rootScope.cargarBodegas(Bodegas);
        $("#gridBodegas").dxDataGrid({
            dataSource: {
                store: AlmacenBodegas,
                reshapeOnPush: true
            },
            "export": {
                enabled: true,
                fileName: "Bodegas",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "IntIdBodega",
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

            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({

                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            Maestro_Bodegas_Obtener();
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
				            BodegaIrAGestion();
				            $rootScope.nuevaBodega();


				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoBodegaGlobal = e.row.key;
                } catch (e) {
                    $("#gridBodegas").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			{
			    caption: "Gestión",
			    width: "auto",
			    cellTemplate: function (container, options) {

			        //Agregar = options.data.Permiso.Ingresar;

			        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			        $("<div>")
						.append(
							$("<a style='display: inline-block; text-decoration: none; margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							    elementAttr: { title: "Editar" },
							    onClick: function () {
							        BodegaIrAGestion();
							        $rootScope.editarBodega(options.data);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							    elementAttr: { title: "Eliminar" },
							    onClick: function () {
							        //Eliminar
							        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdBodega + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarBodega, options.data.IntIdBodega);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
			    }
			},

			{
			    dataField: "IntIdBodega",
			    caption: "Bodega",
			    dataType: "string",

			}, {

			    caption: "Descripción",
			    dataField: "StrBodega",
			    dataType: "string",

			}]
        });
        $("#gridBodegas").dxDataGrid("instance").refresh();

    }
    //Eliminar Bodega
    $rootScope.EliminarBodega = function (Bodega) {
        SrvBodegas.Eliminar(Bodega).then(function (data) {
            AlmacenBodegas.push([{
                type: "remove",
                key: Bodega
            }]);

            $("#gridBodegas").dxDataGrid("instance").refresh();
        });
    }
    //Boton actualizar
    $("#BtnActualizarBodega").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Bodegas_Obtener();
        }
    });
    //Carga los Datos al array
    $rootScope.cargarBodegas = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Bodegas_Storage = d;
                AlmacenBodegas.push([{ type: "insert", data: Bodegas_Storage }]);
            });
        }
    }

});


//Controlador de gestión de la Bodega
app.controller('GestionBodegasController', function GestionBodegasController($scope, $rootScope, $location, SrvBodegas, SrvDatosFijos, SrvComboTabla) {

    var Datos_Bodega_IntIdBodega = 0,
		Datos_Bodega_StrBodega = "",
		Datos_Bodega_StrDireccion = "",
		Datos_Bodega_StrTelefono = "",
		Datos_Bodega_StrResponsable = "",
		Datos_Bodega_IntEstado = 0,
		Datos_Bodega_IntListaPrecio = 0;
    Datos_Bodega_StrTercero = "";


    var ValidarGestionBodegas = "ValidarGestionBodegas";
    $("#summary_Bodegas").dxValidationSummary({ validationGroup: ValidarGestionBodegas });

    $("#txtIdBodega").dxTextBox({
        tabIndex: 23101310,
        accessKey: "IntIdBodega",
        onValueChanged: function (data) {
            Datos_Bodega_IntIdBodega = data.value;
        }
		, onFocusOut: function (data) {

		    if (Proceso == "Nuevo") {
		        MaestroExiste(AlmacenBodegas, "IntIdBodega", "StrBodega", data.component._changedValue);

		    }
		    CampoRequerido();

		},

    });


    function CampoRequerido() {

        if (Proceso == "Editar") {

            $("#txtIdBodega").dxTextBox({
            }).dxValidator({
                validationGroup: ValidarGestionBodegas,
                validationRules: [
                    {
                        type: "required",
                        message: "prueba"
                    },
                  {
                      type: "stringLength",
                      max: 50,
                      min: 1,
                      message: "El código de la Bodega no puede ser mayor a 50 caracteres"
                  }]
            });

        } else if (Proceso == "Nuevo") {

            $("#txtIdBodega").dxTextBox({
            }).dxValidator({
                validationGroup: ValidarGestionBodegas,
                validationRules: [{
                    type: "required",
                    message: "Ingrese el campo código"
                }, {
                    type: "stringLength",
                    max: 50,
                    min: 1,
                    message: "El código de la Bodega no puede ser mayor a 50 caracteres"
                }]
            });

        }

    }


    $("#txtBodega_Descripcion").dxTextBox({
        tabIndex: 23101311,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_Bodega_StrBodega = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionBodegas,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción."
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El código no puede ser mayor a 50 caracteres."
        }]
    });

    $("#txtBodega_Direccion").dxTextBox({
        tabIndex: 23101312,
        name: "Dirección",
        onValueChanged: function (data) {
            Datos_Bodega_StrDireccion = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionBodegas,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La dirección no puede ser mayor a 50 caracteres."
        }]
    });

    $("#txtBodega_Telefono").dxTextBox({
        tabIndex: 23101313,
        name: "Teléfono",
        onValueChanged: function (data) {
            Datos_Bodega_StrTelefono = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionBodegas,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El teléfono no puede ser mayor a 50 caracteres."
        }]
    });

    $("#txtBodega_Responsable").dxTextBox({
        tabIndex: 23101314,
        name: "Responsable",
        onValueChanged: function (data) {
            Datos_Bodega_StrResponsable = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionBodegas,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El responsable no puede ser mayor a 50 caracteres."
        }]
    });

    SrvDatosFijos.ConsultarTiposBodegas().then(function (Datos) {
        $("#txtBodega_ListaPrecios").dxSelectBox({
            tabIndex: 23101315,
            dataSource: Datos,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            searchEnabled: true,
            onValueChanged: function (data) {
                Datos_Bodega_IntListaPrecio = data.value;

            }
        });

    });


    $("#txtBodega_Estado").dxRadioGroup({
        tabIndex: 23101316,
        items: datos_IntEstado,
        layout: "vertical",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_Bodega_IntEstado = data.value;
        },
        onContentReady: function (e) {
            $('#txtBodega_Estado').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    $("#BtnActualizarBodega").focus();
                }
            });
        }
    });

    //Botón guardar
    $("#BtnActualizarBodega").dxButton({
        tabIndex: 23101317,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionBodegas,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarBodega();
            }
        }

    });

    $("#BtnCancelarBodega").dxButton({
        tabIndex: 23101318,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            $("#PnlGridBodegas").show();
            $("#PnlGestionBodegas").hide();
        }
    });

    //Guardar Bodega
    function GuardarBodega() {
        //Nuevo
        if (Proceso == "Nuevo") {
            var ObjBodegas = ({
                IntIdBodega: Datos_Bodega_IntIdBodega,
                StrBodega: Datos_Bodega_StrBodega,
                StrResponsable: Datos_Bodega_StrResponsable,
                StrDireccion: Datos_Bodega_StrDireccion,
                StrTelefono: Datos_Bodega_StrTelefono,
                IntEstado: Datos_Bodega_IntEstado,
                IntListaPrecio: Datos_Bodega_IntListaPrecio,
            });

            SrvBodegas.Guardar(ObjBodegas).then(function (data) {
                data = data.Datos;
                var NuevaBodega = [{
                    IntIdBodega: Datos_Bodega_IntIdBodega,
                    StrBodega: Datos_Bodega_StrBodega,
                    StrResponsable: Datos_Bodega_StrResponsable,
                    StrDireccion: Datos_Bodega_StrDireccion,
                    StrTelefono: Datos_Bodega_StrTelefono,
                    IntEstado: Datos_Bodega_IntEstado,
                    IntListaPrecio: Datos_Bodega_IntListaPrecio,
                }];
                CodigoBodegaGlobal = data.IntIdBodega;
                $rootScope.cargarBodegas(NuevaBodega);
                FocoRegistro(data.IntIdBodega);
                $("#gridBodegas").dxDataGrid("instance").refresh();
                $("#gridBodegas").dxDataGrid("instance").focus();
                $("#PnlGridBodegas").show();
                $("#PnlGestionBodegas").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtIdBodega').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjBodegas = ({
                IntIdBodega: Datos_Bodega_IntIdBodega,
                StrBodega: Datos_Bodega_StrBodega,
                StrResponsable: Datos_Bodega_StrResponsable,
                StrDireccion: Datos_Bodega_StrDireccion,
                StrTelefono: Datos_Bodega_StrTelefono,
                IntEstado: Datos_Bodega_IntEstado,
                IntListaPrecio: Datos_Bodega_IntListaPrecio,
            });

            SrvBodegas.Editar(ObjBodegas, CodigoBodegaGlobal).then(function (data) {
                data = data.Datos;
                var BodegaActualizada = {
                    IntIdBodega: Datos_Bodega_IntIdBodega,
                    StrBodega: Datos_Bodega_StrBodega,
                    StrResponsable: Datos_Bodega_StrResponsable,
                    StrDireccion: Datos_Bodega_StrDireccion,
                    StrTelefono: Datos_Bodega_StrTelefono,
                    IntEstado: Datos_Bodega_IntEstado,
                    IntListaPrecio: Datos_Bodega_IntListaPrecio,
                };

                //Si solo cambio datos de la Bodega, entonces solo hacemos update
                AlmacenBodegas.push([{
                    type: "update",
                    key: CodigoBodegaGlobal,
                    data: BodegaActualizada
                }]);

                CodigoBodegaGlobal = data.IntIdBodega;
                limpiarBodega();
                FocoRegistro(data.IntIdBodega);
                $("#gridBodegas").dxDataGrid("instance").refresh();
                $("#gridBodegas").dxDataGrid("instance").focus();
                $("#PnlGridBodegas").show();
                $("#PnlGestionBodegas").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtBodega_Descripcion').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridBodegas").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaBodega = function () {
        limpiarBodega();
        Proceso = "Nuevo";
        $('input[accesskey="IntIdBodega"]').attr('id', 'txtIdBodegafocus');
        setTimeout(function () {
            $('#txtIdBodegafocus').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarBodega = function (data) {

        CodigoBodegaGlobal = data.IntIdBodega;
        $("#txtIdBodega").dxTextBox({ disabled: true });
        $("#txtIdBodega").dxTextBox({ value: data.IntIdBodega });
        $("#txtBodega_Descripcion").dxTextBox({ value: data.StrBodega });
        $("#txtBodega_Direccion").dxTextBox({ value: data.StrDireccion });
        $("#txtBodega_Telefono").dxTextBox({ value: data.StrTelefono });
        $("#txtBodega_Responsable").dxTextBox({ value: data.StrResponsable });
        $("#txtBodega_ListaPrecios").dxSelectBox({ value: data.IntListaPrecio });
        try {
            $("#txtBodega_Estado").dxRadioGroup({ value: datos_IntEstado[SeleccionarItem(datos_IntEstado, data.IntEstado)].Codigo });
        } catch (e) {

        }

        Proceso = "Editar";

        CampoRequerido();
        //Deshabilitamos el control de cógido
        $("#txtIdBodega").dxTextBox({ disabled: true });
        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);



    }

    limpiarBodega = function () {
        $("#txtIdBodega").dxTextBox({ disabled: false });
        $("#txtIdBodega").dxTextBox({ value: "" });
        $("#txtBodega_Descripcion").dxTextBox({ value: "" });
        $("#txtBodega_Direccion").dxTextBox({ value: "" });
        $("#txtBodega_Telefono").dxTextBox({ value: "" });
        $("#txtBodega_Responsable").dxTextBox({ value: "" });
        $("#txtBodega_ListaPrecios").dxSelectBox({ value: "" });
        $("#txtBodega_Estado").dxRadioGroup({ value: "" });

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }



    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoBodegaGlobal != undefined && CodigoBodegaGlobal != "") {
                AlmacenBodegas.byKey(CodigoBodegaGlobal)
					.done(function (data) {
					    BodegaIrAGestion();
					    $rootScope.editarBodega(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }
    });

});

//Gestionar consulta y edición
var datos_IntEstado = [
{ Codigo: 0, Descripcion: 'Normal', },
{ Codigo: 1, Descripcion: 'Cerrada', },
{ Codigo: 2, Descripcion: 'Inactiva', },
];


//Gestionar consulta y edición
function BodegasIrAConsulta() {
    $("#PnlGridBodegas").show();
    $("#PnlGestionBodegas").hide();
}

function BodegaIrAGestion() {
    $("#PnlGridBodegas").hide();
    $("#PnlGestionBodegas").show();
}