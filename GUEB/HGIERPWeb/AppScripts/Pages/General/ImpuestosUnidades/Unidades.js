
//DevExpress.localization.locale(navigator.language);

var Unidades = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoUnidadGlobal;

Unidades_Storage = [];
AlmacenUnidades = new DevExpress.data.ArrayStore({
    key: "StrIdUnidad",
    data: Unidades_Storage
});
//var txt_hgi_UnidadCodigoDIAN = "";
app.controller('ConsultaUnidadesController', function ConsultaUnidadesController($scope, $rootScope, $location, SrvComboTabla, SrvUnidades) {

    Maestro_Unidades_Obtener();

    function Maestro_Unidades_Obtener() {
        $("#gridUnidades").dxDataGrid({});
        Unidades_Storage = [];
        AlmacenUnidades = new DevExpress.data.ArrayStore({
            key: "StrIdUnidad",
            data: Unidades_Storage,
            onPush: function (changes) {
                $("#gridUnidades").dxDataGrid("instance").refresh();
            },
        });
        SrvUnidades.Obtener().then(function (response) {
            $rootScope.consultarUnidades(response);
        });
    }
    $scope.CodigoUnidad;
    //Consultar Unidades
    $rootScope.consultarUnidades = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Unidades = data;
        $rootScope.cargarUnidades(Unidades);
        $("#gridUnidades").dxDataGrid({
            dataSource: {
                store: AlmacenUnidades,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Unidades",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdUnidad"],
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
            onContentReady: function (e) { },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    title: "Actualizar",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" }, elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            Maestro_Unidades_Obtener();
                        }
                    }
                },
				{
				    location: "after",
				    widget: "dxButton",
				    visible: Agregar,
				    title: "Agregar",
				    options: {
				        icon: "add", elementAttr: { title: "Nuevo" },
				        onClick: function () {
				            UnidadesIrAGestion();
				            $rootScope.nuevaUnidad();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoUnidadGlobal = e.row.key;
                } catch (e) {
                    $("#gridUnidades").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			{
			    caption: "Gestión",
			    width: 100,
			    showInColumnChooser: false,
			    cellTemplate: function (container, options) {

			        Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
			        Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";

			        $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                        .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                elementAttr: { title: "Ver" },
                                onClick: function () {
                                    UnidadesIrAGestion();
                                    $rootScope.editarUnidad(options.data, true);
                                }
                            }).removeClass("dx-button dx-button-normal dx-widget")
                        )
						.append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							    elementAttr: { title: "Editar" },
							    onClick: function () {
							        UnidadesIrAGestion();
							        $rootScope.editarUnidad(options.data);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
                                $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
							    elementAttr: { title: "Eliminar" },
							    onClick: function () {
							        //Eliminar
							        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdUnidad + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarUnidad, options.data.StrIdUnidad);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					).append($("")).appendTo(container);
			    }
			},
			{
			    caption: "Unidad",
			    dataField: "StrIdUnidad",
			    dataType: "string"
			}, {
			    caption: "Descripción",
			    dataField: "StrDescripcion",
			    dataType: "string"
			}, {
			    caption: "Código DIAN",
			    dataField: "StrCodigoDIAN",
			    dataType: "string"
			}]
        });
    }

    //Eliminar Unidad
    $rootScope.EliminarUnidad = function (unidad) {
        SrvUnidades.Eliminar(unidad).then(function (data) {
            AlmacenUnidades.push([{
                type: "remove",
                key: unidad
            }]);
        });
    }
    //Boton actualizar
    $("#BtnActualizarUnidad").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Unidades_Obtener();
        }
    });
    //Carga los Datos al array
    $rootScope.cargarUnidades = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Unidades_Storage = d;
                AlmacenUnidades.push([{ type: "insert", data: Unidades_Storage }]);
            });
        }
    }

});

//Controlador de gestión de la unidad
app.controller('GestionUnidadesController', function GestionUnidadesController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvUnidades) {


    var Datos_Unidad_StrIdUnidad,
		Datos_Unidad_StrDescripcion,
		Datos_Unidad_StrCodigoDIAN,
        Datos_IntDivideLecturaTicket,
		Proceso = "Nuevo";

    var ValidarGestionUnidades = "ValidarGestionUnidades";
    $("#summary_unidades").dxValidationSummary({ validationGroup: ValidarGestionUnidades });

    // Código
    $("#txtUnidad_Id").dxTextBox({
        label: "Código",
        tabIndex: 23101470,
        name: "controlCodigo",
        accessKey: "StrIdUnidad",
        onValueChanged: function (data) {
            Datos_Unidad_StrIdUnidad = data.value;
            $('#txtUnidad_Id').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionUnidades,
                validationRules: [
                {
                    type: 'required',
                    message: 'Código requerido.'
                }, {
                    type: 'stringLength',
                    max: 6,
                    min: 1,
                    message: "Código no puede ser mayor a 6 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "Código no permite caracteres especiales."
                }]
            });
        },
    }).dxValidator({
        validationGroup: ValidarGestionUnidades,
        validationRules: [
        {
            type: "required",
            message: "Código requerido."
        }, {
            type: "stringLength",
            max: 6,
            min: 1,
            message: "Código no puede ser mayor a 6 caracteres."
        }, {
            type: "pattern",
            pattern: "^[a-zA-Z0-9]+$",
            message: "Código no permite caracteres especiales."
        }]
    });

    // Descripción
    $("#txtUnidad_Descripcion").dxTextBox({
        label: "Descripción",
        tabIndex: 23101471,
        name: "txtUnidad_Descripcion",
        onValueChanged: function (data) {
            Datos_Unidad_StrDescripcion = data.value;
            $('#txtUnidad_Descripcion').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionUnidades,
                validationRules: [
                {
                    type: 'required',
                    message: 'Descripción requerida.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: 'Descripción no puede ser mayor a 50 caracteres.'
                }]
            });
        }
    }).dxValidator({
        validationGroup: ValidarGestionUnidades,
        validationRules: [
        {
            type: 'required',
            message: 'Descripción requerida.'
        }, {
            type: 'stringLength',
            max: 50,
            min: 1,
            message: 'Descripción no puede ser mayor a 50 caracteres.'
        }]
    });

    //Unidades de Medida DIAN
    CargarListaLookup("api/FEListasApi/ConsultarListaNew?codigo_lista=8", "txtUnidad_Codigo_DIAN", "", "CodigoItem", "DescripcionItem", 23101472);
    $("#txtUnidad_Codigo_DIAN").dxLookup({
        label: "Código DIAN",
        hint: "Código de unidad de medida según estándar DIAN",
        tabIndex: 23101472,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Unidad_StrCodigoDIAN = e.value;
            $('#txtUnidad_Codigo_DIAN').dxLookup({}).dxValidator({
                validationGroup: ValidarGestionUnidades,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Unidades de Medida DIAN requerida.'
                    },
                ]
            });
        },
        onClosed: function (data) {
            TeclaEnterUnidades("txtUnidad_Codigo_DIAN");
        },
    }).dxValidator({
        validationGroup: ValidarGestionUnidades,
        validationRules: [
            {
                type: 'required',
                message: 'Código DIAN requerido.'
            },
        ]
    });

    $("#TxtParametrosGenerales_General_IntDivideLecturaTicket").dxCheckBox({
        text: "Manejo en Kilos",
        tabIndex: 23101473,
        disabled: true,
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_IntDivideLecturaTicket = data.value;
        }
    });

    //Botón guardar
    $("#BtnGuardarUnidad").dxButton({
        tabIndex: 23101474,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionUnidades,
        onClick: function (e) {
            $('#txtUnidad_Id').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionUnidades,
                validationRules: [
                {
                    type: 'required',
                    message: 'Código requerido.'
                }, {
                    type: 'stringLength',
                    max: 6,
                    min: 1,
                    message: "Código no puede ser mayor a 50 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "Código no permite caracteres especiales."
                }]
            });

            $('#txtUnidad_Descripcion').dxTextBox({}).dxValidator({
                validationGroup: ValidarGestionUnidades,
                validationRules: [
                {
                    type: 'required',
                    message: 'Descripción requerida.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: 'Descripción no puede ser mayor a 50 caracteres.'
                }]
            });

            $('#txtUnidad_Codigo_DIAN').dxLookup({}).dxValidator({
                validationGroup: ValidarGestionUnidades,
                validationRules: [
                {
                    type: 'required',
                    message: 'Código DIAN requerido.'
                },
                ]
            });

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarUnidad();
            }
        }
    });

    //Guardar Unidad
    function GuardarUnidad() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjUnidades = ({
                StrIdUnidad: Datos_Unidad_StrIdUnidad,
                StrDescripcion: Datos_Unidad_StrDescripcion,
                StrCodigoDIAN: Datos_Unidad_StrCodigoDIAN,
                IntDivideLecturaTicket: Datos_IntDivideLecturaTicket,
            });

            var existe_unidad = MaestroExiste(AlmacenUnidades, "StrIdUnidad", "StrDescripcion", Datos_Unidad_StrIdUnidad);

            if (!existe_unidad) {
                SrvUnidades.Guardar(ObjUnidades).then(function (data) {
                    data = data.Datos;
                    var NuevaUnidad = [{
                        StrIdUnidad: data.StrIdUnidad,
                        StrDescripcion: data.StrDescripcion,
                        StrCodigoDIAN: data.StrCodigoDIAN,
                        IntDivideLecturaTicket: data.IntDivideLecturaTicket,
                    }];
                    CodigoUnidadGlobal = data.StrIdUnidad;
                    $rootScope.cargarUnidades(NuevaUnidad);
                    FocoRegistro(data.StrIdUnidad);

                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                    UnidadesIrAConsulta();
                }, function (response) {
                    $('#txtStrIdUnidad').focus();
                });
            }
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjUnidades = ({
                StrIdUnidad: Datos_Unidad_StrIdUnidad,
                StrDescripcion: Datos_Unidad_StrDescripcion,
                StrCodigoDIAN: Datos_Unidad_StrCodigoDIAN,
                IntDivideLecturaTicket: Datos_IntDivideLecturaTicket,
            });

            SrvUnidades.Editar(ObjUnidades, CodigoUnidadGlobal).then(function (data) {
                data = data.Datos;
                var UnidadActualizada = {
                    StrIdUnidad: data.StrIdUnidad,
                    StrDescripcion: data.StrDescripcion,
                    StrCodigoDIAN: data.StrCodigoDIAN,
                    IntDivideLecturaTicket: data.IntDivideLecturaTicket,
                };

                //Validamos si cambio la clave primaria del Maestro
                if (data.StrIdUnidad != CodigoUnidadGlobal) {

                    //Eliminamos la Unidad
                    AlmacenUnidades.push([{
                        type: "remove",
                        key: CodigoUnidadGlobal
                    }]);
                    //Se carga nuevamente la Unidad					
                    $rootScope.cargarUnidades([UnidadActualizada]);
                } else {
                    //Si solo cambio datos de la unidad, entonces solo hacemos update
                    AlmacenUnidades.push([{
                        type: "update",
                        key: CodigoUnidadGlobal,
                        data: UnidadActualizada
                    }]);
                }
                CodigoUnidadGlobal = data.StrIdUnidad;
                limpiarUnidad();
                FocoRegistro(data.StrIdUnidad);
                //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

                UnidadesIrAConsulta();
            }, function (response) {
                $('#txtStrIdUnidad').focus();
            });
        }
    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridUnidades").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }



    //Nuevo
    $rootScope.nuevaUnidad = function () {
        limpiarUnidad();

        Proceso = "Nuevo";
        $('input[accesskey="StrIdUnidad"]').attr('id', 'txtStrIdUnidad');
        setTimeout(function () {
            $('#txtStrIdUnidad').focus();
        }, 500);
    }

    //Editar
    $rootScope.editarUnidad = function (data, solo_ver) {

        //try {
        //	if (txt_Error_hgi_UnidadCodigoDIAN != "") {
        //		$("#lbl_unidad_de_Medida_Error_Serial_Factura").text(txt_Error_hgi_UnidadCodigoDIAN);
        //	}
        //} catch (e) {
        //	$("#lbl_unidad_de_Medida_Error_Serial_Factura").text(txt_Error_hgi_UnidadCodigoDIAN);
        //}

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoUnidadGlobal = data.StrIdUnidad;
        $("#txtUnidad_Id").dxTextBox({ value: data.StrIdUnidad, disabled: true });
        $("#txtUnidad_Descripcion").dxTextBox({ value: data.StrDescripcion, disabled: solo_ver });
        $("#TxtParametrosGenerales_General_IntDivideLecturaTicket").dxCheckBox({ value: data.IntDivideLecturaTicket, disabled: solo_ver });

        try {
            $("#txtUnidad_Codigo_DIAN").dxLookup({ value: data.StrCodigoDIAN, disabled: solo_ver });
        } catch (e) {

        }

        Proceso = "Editar";
        $('input[accesskey="StrIdUnidad"]').attr('id', 'txtStrIdUnidad');

        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="txtUnidad_Descripcion"]').focus();
        }, 500);

        $("#BtnGuardarUnidad").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
    }

    limpiarUnidad = function () {
        $("#txtUnidad_Id").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtUnidad_Descripcion").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#TxtParametrosGenerales_General_IntDivideLecturaTicket").dxCheckBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        try {
            $("#txtUnidad_Codigo_DIAN").dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        } catch (e) {

        }
        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#BtnGuardarUnidad").dxButton({
            visible: true
        });
    }

    $("#BtnCancelarUnidad").dxButton({
        tabIndex: 4,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            UnidadesIrAConsulta();
        }
    });

    function TeclaEnterUnidades(campo) {
        var intervalo_cambio = 100;
        switch (campo) {

            case "txtUnidad_Codigo_DIAN":
                if ($rootScope.Edicion > 1) {
                    setTimeout(function () { $('#TxtParametrosGenerales_General_IntDivideLecturaTicket').focus(); }, intervalo_cambio);
                    break;
                } else {
                    setTimeout(function () { $('#BtnGuardarUnidad').focus(); }, intervalo_cambio);
                    break;
                }
        }

    }

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoUnidadGlobal != undefined && CodigoUnidadGlobal != "") {
                AlmacenUnidades.byKey(CodigoUnidadGlobal)
					.done(function (data) {
					    UnidadesIrAGestion();
					    $rootScope.editarUnidad(CodigoUnidadGlobal, data.StrDescripcion, data.StrCodigoDIAN);
					}).fail(function (error) {
					    console.log(error);
					});
            }
        }
    });

});

//Gestionar consulta y edición
function UnidadesIrAConsulta() {
    $("#PnlGridUnidades").show();
    $("#PnlGestionUnidades").hide();
}

function UnidadesIrAGestion() {
    $("#PnlGridUnidades").hide();
    $("#PnlGestionUnidades").show();
}

