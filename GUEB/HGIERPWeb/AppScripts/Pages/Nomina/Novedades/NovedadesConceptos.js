var Novedades = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var estadoPeriodo = 1; // 1 = Cerrado / 0 = Abierto

NovedadesConceptos_Storage = [];
AlmacenNovedadesConceptos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: NovedadesConceptos_Storage
});

var txt_hgi_NovedadesC_Empleados;
var txt_hgi_NovedadesC_Conceptos;

//Controlador de Consulta de Grid
app.controller('ConsultaNovedadesConceptosController', function ($scope, $rootScope, $location, $routeParams, SrvNovedadesP, SrvListaGenerica, SrvComboTabla, SrvConceptosNom, SrvEmpleados, SrvCalendario) {

    // Obtener datos del usuario
    var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    // Consultar periodo
    SrvCalendario.ConsultarEstado(datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd, datos_usuario[0].IntEmpresaAd).then(function (data) {
        // Obtener estado periodo
        estadoPeriodo = data.Datos.IntCerrado;
    });

    var Datos_Novedades_Conceptos_Tipo = 0;
    var Lista_Empleados = [];

    SrvEmpleados.Obtener().then(function (response) {
        Lista_Empleados = response.Datos;
    });

    CargarListaLookup("/api/ConceptosNom/ConsultarNew?valida_permiso=false", "TxtNovedadesC_Conceptos", "", "StrIdConcepto", "StrDescripcion", 253021201);
    $("#TxtNovedadesC_Conceptos").dxLookup({
        label: "Concepto",
        tabIndex: 253021201,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_NovedadesC_Conceptos = e.value;
            Maestro_Novedades_Conceptos_Obtener();
        },
    });

    var NovedadesConceptos_tipo = [
		{ Codigo: 0, Descripcion: 'Del Periodo', },
		{ Codigo: 1, Descripcion: 'General', },

    ];

    $("#RBNovedadesConceptosTipo").dxRadioGroup({
        //tabIndex: opcion_permiso + 1019,
        items: NovedadesConceptos_tipo,
        layout: "horizontal",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        value: 0,
        onValueChanged: function (data) {
            Datos_Novedades_Conceptos_Tipo = data.value;
            Maestro_Novedades_Conceptos_Obtener();
        },
    });

    function Maestro_Novedades_Conceptos_Obtener() {
        NovedadesConceptos_Storage = [];
        $("#gridNovedadesConceptos").dxDataGrid({});
        AlmacenNovedadesConceptos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: NovedadesConceptos_Storage,
            onPush: function (changes) {
                $("#gridNovedadesConceptos").dxDataGrid("instance").refresh();
            },
        });

        SrvNovedadesP.ObtenerPorConcepto(txt_hgi_NovedadesC_Conceptos, Datos_Novedades_Conceptos_Tipo).then(function (response) {
            $rootScope.consultarNovedadesConceptos(response);
        });
    }

    $scope.CodigoNovedadC;
    //Consultar Novedades
    $rootScope.consultarNovedadesConceptos = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        NovedadesConceptos = data;
        $rootScope.CargarNovedadConceptoesConceptos(NovedadesConceptos);

        $("#gridNovedadesConceptos").dxDataGrid({
            dataSource: {
                store: AlmacenNovedadesConceptos,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Novedades",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IdSeguridad"],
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

                e.toolbarOptions.items.unshift(
                    {
                        location: "after",
                        widget: "dxButton",
                        title: "Actualizar",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" }, elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                Maestro_Novedades_Conceptos_Obtener();
                            }
                        }
                    },
				    {
				        location: "after",
				        widget: "dxButton",
				        visible: (estadoPeriodo == 1) ? false : Agregar,
				        title: "Agregar",
				        options: {
				            icon: "add", elementAttr: { title: "Nuevo" },
				            onClick: function () {
				                NovedadesConceptosIrAGestion();
				                $rootScope.nuevaNovedadConcepto();
				            }
				        }
				    }
                )
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoNovedadCGlobal = e.row.key;
                } catch (e) {
                    $("#gridNovedadesConceptos").dxDataGrid("instance").refresh();
                }
            },
            onCellPrepared: function (options) {
                var fieldData = options.value,
					fieldHtml = "";
                try {

                    if (options.column.dataField == "IntValor") {
                        if (fieldData != undefined) {
                            var resultado = FormatoHgi.monto(fieldData, ptro_gen_IntDecimalesNom);
                            options.cellElement.html(resultado);
                        }
                    }
                } catch (err) { }
            },
            columns: [
			{
			    caption: "Gestión",
			    visible: (estadoPeriodo == 1) ? false : true,
			    width: 70,
			    cellTemplate: function (container, options) {

			        Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
			        Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";

			        $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
					.append(
                        $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                            elementAttr: { title: "Editar" },
                            onClick: function () {
                                NovedadesConceptosIrAGestion();
                                var data = $rootScope.convertir_novedadesc_a_formulario(options.data);

                                $rootScope.editarNovedadConcepto(data);
                            }
                        }).removeClass("dx-button dx-button-normal dx-widget")
					).append(
                        $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
                            elementAttr: { title: "Eliminar" },
                            onClick: function () {
                                LoadSwalConfirm('error', 'Eliminar', '¿Desea eliminar el registro?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarNovedad, options.data.IdSeguridad);
                            }
                        }).removeClass("dx-button dx-button-normal dx-widget")
					).append($("")).appendTo(container);
			    }
			},
			{
			    caption: "Empleado",
			    dataField: "StrEmpleado",
			    dataType: "string",
			},
			{
			    caption: "Nombre",
			    dataField: "StrEmpleado",
			    lookup: {
			        dataSource: Lista_Empleados,
			        valueExpr: "StrIdEmpleado",
			        displayExpr: "StrNombre"
			    },
			},
			{
			    caption: "Contrato",
			    dataField: "IntContrato",
			    inputAttr: {
			        style: "width: 100%; text-align:right;",
			    },
			},
			{
			    dataField: "IntDocumento",
			    caption: "Documento",
			    inputAttr: {
			        style: "width: 100%; text-align:right;",
			    },
			},
			{
			    caption: "Cantidad",
			    dataField: "IntHoras",
			    inputAttr: {
			        style: "width: 100%; text-align:right;",
			    },
			},
			{
			    caption: "Valor",
			    dataField: "IntValor",
			    format: {
			        type: "fixedPoint",
			        precision: ptro_gen_IntDecimalesNom
			    },
			    inputAttr: {
			        style: "width: 100%; text-align:right;",
			    },
			},
			{
			    caption: "Fecha Inicial",
			    dataField: "DatFechaInicial",
			    dataType: "date",
			    format: "yyyy-MM-dd",
			},
			{
			    caption: "Fecha Final",
			    dataField: "DatFechaFinal",
			    dataType: "date",
			    format: "yyyy-MM-dd",
			},
            ]
        });
    }

    //Carga los Datos al array
    $rootScope.CargarNovedadConceptoesConceptos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                NovedadesConceptos_Storage = d;
                AlmacenNovedadesConceptos.push([{ type: "insert", data: NovedadesConceptos_Storage }]);
            });
        }
    }

    setTimeout(function () {
        $('#txt_filtro_Novedades_Conceptos').focus();
    }, 500);

});

//Controlador de gestión 
app.controller('GestionNovedadesConceptosController', function ($scope, $rootScope, $location, SrvListaGenerica, SrvComboTabla, SrvNovedadesP, SrvEmpleados) {

    var Proceso = "Nuevo";

    var ValidarGestionNovedadesC = "ValidarGestionNovedadesC";
    $("#summary_NovedadesConceptos").dxValidationSummary({ validationGroup: ValidarGestionNovedadesC });

    CargarListaLookup("/api/Empleados/ConsultarNew?valida_permiso=false", "TxtNovedadesConceptos_Empleado", "", "StrIdEmpleado", "StrNombre", 253021202);
    $("#TxtNovedadesConceptos_Empleado").dxLookup({
        label: "Empleado",
        tabIndex: 253021202,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_NovedadesC_Empleados = e.value;

            if (txt_hgi_NovedadesC_Empleados != undefined && txt_hgi_NovedadesC_Empleados != "") {
                SrvEmpleados.ObtenerPorEmpleado(txt_hgi_NovedadesC_Empleados).then(function (response) {
                    $("#txtNovedades_Conceptos_Contrato").dxNumberBox({ value: response.Contrato });
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesC,
        validationRules: [{
            type: "required",
            message: "Debe indicar el empleado"
        }]
    });

    $("#txtNovedades_Conceptos_Contrato").dxNumberBox({
        min: 0,
        label: "Contrato",
        tabIndex: 253021203,
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesC,
        validationRules: [{
            type: "required",
            message: "Debe indicar el número de contrato"
        }, {
            type: "stringLength",
            max: 6,
            min: 1,
            message: "El código del contrato no puede ser mayor a 6 caracteres"
        }]
    });

    $("#txtNovedades_Conceptos_Documento").dxNumberBox({
        min: 0,
        label: "Documento",
        tabIndex: 253021204,
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesC,
		validationRules: [{
			type: "required",
			message: "Debe indicar el número de documento"
		}, {
			type: "stringLength",
			max: 6,
			min: 1,
			message: "El código del documento no puede ser mayor a 6 caracteres"
		}]
	});

    $("#txtNovedades_Conceptos_Cantidad").dxNumberBox({
        min: 0,
        label: "Cantidad",
        tabIndex: 253021205,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_IntDecimalesNom
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesC,
        validationRules: [{
            type: "required",
            message: "Debe indicar la cantidad"
        }]
    });

    $("#txtNovedades_Conceptos_Valor").dxNumberBox({
        min: 0,
        label: "Valor",
        tabIndex: 253021206,
        value: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_IntDecimalesNom
        },
        inputAttr: {
            style: "width: 100%; text-align:right;",
        },
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesC,
        validationRules: [{
            type: "required",
            message: "Debe indicar el valor"
        }]
    });

    $("#txtNovedades_Conceptos_FechaInicial").dxDateBox({
        label: "Fecha Inicial",
        value: new Date().toDateString(),
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 253021207,
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesC,
        validationRules: [{
            type: "required",
            message: "Debe la fecha inicial"
        }]
    });

    $("#txtNovedades_Conceptos_FechaFinal").dxDateBox({
        label: "Fecha Final",
        value: new Date().toDateString(),
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 253021208,
    }).dxValidator({
        validationGroup: ValidarGestionNovedadesC,
        validationRules: [{
            type: "required",
            message: "Debe indicar la fecha final"
        }]
    });

    $("#txtNovedades_Conceptos_Observaciones").dxTextArea({
        height: 113,
        label: "Observaciones",
        tabIndex: 253021209,
        value: ""
    }).dxTextArea("instance");

    //Guardar Novedades
    function GuardarNovedadConcepto() {
        //Nuevo
        if (Proceso == "Nuevo") {

            Obj = $rootScope.convertir_novedadesc_a_Servicio();

            SrvNovedadesP.Guardar($("#RBNovedadesConceptosTipo").dxRadioGroup("instance").option().value, Obj).then(function (data) {

                Nuevo = $rootScope.convertir_novedadesc_a_formulario(data.Datos[0]);
                $rootScope.CargarNovedadConcepto(Nuevo);
                FocoRegistro(Nuevo.IdSeguridad);

                NovedadesConceptosIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                //$('#txtStrIdProducto').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            Obj = $rootScope.convertir_novedadesc_a_Servicio();

            SrvNovedadesP.Editar(CodigoNovedadConceptoGlobal, $("#RBNovedadesConceptosTipo").dxRadioGroup("instance").option().value, Obj).then(function (data) {

                var Registro = $rootScope.convertir_novedadesc_a_formulario(data.Datos[0]);

                AlmacenNovedadesConceptos.push([{
                    type: "update",
                    key: Registro.IdSeguridad,
                    data: Registro
                }]);

                limpiarNovedadConcepto();
                FocoRegistro(Registro.IdSeguridad);

                NovedadesConceptosIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtStrIdProducto').focus();
            });
        }
    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridNovedadesConceptos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Nuevo
    $rootScope.nuevaNovedadConcepto = function () {
        limpiarNovedadConcepto();
        Proceso = "Nuevo";

        var index = $("#TxtNovedadesConceptos_Empleado").dxLookup("instance").option().tabIndex - 1;
        envia_foco_al_siguiente_campo(index);
    }

    //Editar
    $rootScope.editarNovedadConcepto = function (data) {
        Proceso = "Editar";

		var index = $("#TxtNovedadesConceptos_Empleado").dxLookup("instance").option().tabIndex - 1;
		envia_foco_al_siguiente_campo(index);

        $("#TxtNovedadesConceptos_Empleado").dxLookup({ value: data.StrEmpleado });
        $("#txtNovedades_Conceptos_Contrato").dxNumberBox({ value: data.IntContrato });
        $("#txtNovedades_Conceptos_Documento").dxNumberBox({ value: data.IntDocumento });
        $("#txtNovedades_Conceptos_Cantidad").dxNumberBox({ value: data.IntHoras });
        $("#txtNovedades_Conceptos_Valor").dxNumberBox({ value: data.IntValor });
        $("#txtNovedades_Conceptos_FechaInicial").dxDateBox({ value: data.DatFechaInicial });
        $("#txtNovedades_Conceptos_FechaFinal").dxDateBox({ value: data.DatFechaFinal });
        $("#txtNovedades_Conceptos_Observaciones").dxTextArea({ value: data.StrObservaciones });
        CodigoNovedadConceptoGlobal = data.IdSeguridad;
    }

    limpiarNovedadConcepto = function () {
        $("#TxtNovedadesConceptos_Empleado").dxLookup({ value: "" }).dxValidator({ validationRules: [] });
        $("#txtNovedades_Conceptos_Contrato").dxNumberBox({ value: null }).dxValidator({ validationRules: [] });
        $("#txtNovedades_Conceptos_Documento").dxNumberBox({ value: null }).dxValidator({ validationRules: [] });
        $("#txtNovedades_Conceptos_Cantidad").dxNumberBox({ value: 0 }).dxValidator({ validationRules: [] });
        $("#txtNovedades_Conceptos_Valor").dxNumberBox({ value: 0 }).dxValidator({ validationRules: [] });
        $("#txtNovedades_Conceptos_FechaInicial").dxDateBox({ value: new Date().toDateString() }).dxValidator({ validationRules: [] });
        $("#txtNovedades_Conceptos_FechaFinal").dxDateBox({ value: new Date().toDateString() }).dxValidator({ validationRules: [] });
        $("#txtNovedades_Conceptos_Observaciones").dxTextArea({ value: "" });

        try {
            Set_NovedadesC_Empleados("");
        } catch (e) {
        }
        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    ///Convertir a Formulario
    $rootScope.convertir_novedadesc_a_formulario = function (data) {

        var datos =
			{
			    IdSeguridad: data.IdSeguridad,
			    StrConcepto: data.StrConcepto,
			    StrEmpleado: data.StrEmpleado,
			    IntContrato: data.IntContrato,
			    IntDocumento: data.IntDocumento,
			    IntValor: data.IntValor,
			    IntHoras: data.IntHoras,
			    DatFechaInicial: data.DatFechaInicial,
			    DatFechaFinal: data.DatFechaFinal,
			    StrObservaciones: data.StrObservaciones
			};
        return datos;
    }

    //Convertir a Servicio para enviarlo a las Apis
    $rootScope.convertir_novedadesc_a_Servicio = function (data) {

        var Obj = ({
            StrEmpleado: txt_hgi_NovedadesC_Empleados,
            StrConcepto: txt_hgi_NovedadesC_Conceptos,
            IntContrato: $("#txtNovedades_Conceptos_Contrato").dxNumberBox("instance").option().value,
            IntDocumento: $("#txtNovedades_Conceptos_Documento").dxNumberBox("instance").option().value,
            IntValor: $("#txtNovedades_Conceptos_Valor").dxNumberBox("instance").option().value,
            IntHoras: $("#txtNovedades_Conceptos_Cantidad").dxNumberBox("instance").option().value,
            DatFechaInicial: new Date($("#txtNovedades_Conceptos_FechaInicial").dxDateBox("instance").option().value).toDateString(),
            DatFechaFinal: new Date($("#txtNovedades_Conceptos_FechaFinal").dxDateBox("instance").option().value).toDateString(),
            StrObservaciones: $("#txtNovedades_Conceptos_Observaciones").dxTextArea("instance").option().value
        });

        return Obj;
    }

    //Eliminar Producto
    $rootScope.EliminarNovedad = function (id) {
        SrvNovedadesP.Eliminar($("#RBNovedadesConceptosTipo").dxRadioGroup("instance").option().value, id).then(function (data) {
            AlmacenNovedadesConceptos.push([{
                type: "remove",
                key: id
            }]);

            $("#gridNovedadesConceptos").dxDataGrid("instance").refresh();
        });
    }

    //Botoón guardar
    $("#BtnGuardarNovedadConcepto").dxButton({
        tabIndex: 253021210,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionNovedadesC,
        onClick: function (e) {

            $("#TxtNovedadesConceptos_Empleado").dxLookup({}).dxValidator({
                validationGroup: ValidarGestionNovedadesC,
                validationRules: [{
                    type: "required",
                    message: "Debe indicar el empleado"
                }]
            });

            $("#txtNovedades_Conceptos_Contrato").dxNumberBox({}).dxValidator({
                validationGroup: ValidarGestionNovedadesC,
                validationRules: [{
                    type: "required",
                    message: "Debe indicar el número de contrato"
                }, {
                    type: "stringLength",
                    max: 6,
                    min: 1,
                    message: "El código del contrato no puede ser mayor a 6 caracteres"
                }]
            });

            $("#txtNovedades_Conceptos_Documento").dxNumberBox({}).dxValidator({
                validationGroup: ValidarGestionNovedadesC,
                validationRules: [{
                    type: "required",
                    message: "Debe indicar el número de documento"
                }, {
                    type: "stringLength",
                    max: 6,
                    min: 1,
                    message: "El código del documento no puede ser mayor a 6 caracteres"
                }]
            });

            $("#txtNovedades_Conceptos_Cantidad").dxNumberBox({}).dxValidator({
                validationGroup: ValidarGestionNovedadesC,
                validationRules: [{
                    type: "required",
                    message: "Debe indicar la cantidad"
                }]
            });

            $("#txtNovedades_Conceptos_Valor").dxNumberBox({}).dxValidator({
                validationGroup: ValidarGestionNovedadesC,
                validationRules: [{
                    type: "required",
                    message: "Debe indicar el valor"
                }]
            });

            $("#txtNovedades_Conceptos_FechaInicial").dxDateBox({}).dxValidator({
                validationGroup: ValidarGestionNovedadesC,
                validationRules: [{
                    type: "required",
                    message: "Debe la fecha inicial"
                }]
            });

            $("#txtNovedades_Conceptos_FechaFinal").dxDateBox({}).dxValidator({
                validationGroup: ValidarGestionNovedadesC,
                validationRules: [{
                    type: "required",
                    message: "Debe indicar la fecha final"
                }]
            });

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarNovedadConcepto();
            }
        }
    });

    $("#BtnCancelarNovedadConcepto").dxButton({
        tabIndex: 253021211,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            NovedadesConceptosIrAConsulta();
        }
    });

    //Inserta el registro nuevo en el almacen
    $rootScope.CargarNovedadConcepto = function (data) {
        if (data != "") {
            try {
                AlmacenNovedadesConceptos.push([{ type: "insert", data: data }]);
            } catch (e) {

            }
        }
    }

});

//Gestionar consulta y edición
function NovedadesConceptosIrAConsulta() {
    $("#PnlGridNovedadesConceptos").show();
    $("#PnlGestionNovedadesConceptos").hide();
}

function NovedadesConceptosIrAGestion() {
    $("#PnlGridNovedadesConceptos").hide();
    $("#PnlGestionNovedadesConceptos").show();
}