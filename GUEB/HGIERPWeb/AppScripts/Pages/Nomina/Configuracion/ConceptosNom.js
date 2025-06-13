
var ConceptosNom = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoConceptoNomGlobal, CodigoConceptoNomDIAN;

var GrupoValidarConceptoNomGestion = "GrupoValidarConceptoNomGestion";

ConceptosNom_Storage = [];
AlmacenConceptosNom = new DevExpress.data.ArrayStore({
    key: "StrIdConcepto",
    data: ConceptosNom_Storage
});

NoLiquidables_Storage = [];
AlmacenNoLiquidables = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: NoLiquidables_Storage
});

//CAMPOS PESTAÑA GENERAL
var
Datos_StrIdConcepto = "",
Datos_StrDescripcion = "",
Datos_StrIdCodigoDian = "",
Datos_IntFormaLiquida = 0,
Datos_StrGrupoUGPP = "",
Datos_IntTipoConcepto = 1,
Datos_IntPeriodicidad = 0,
Datos_IntPrioridad = 0,
Datos_IntEstado = 1,
Datos_IntOperacionHoras = 0,
Datos_StrCodigoDian = "",
Datos_StrPeriodicidad = "",
Datos_IntGrupo = 1,
Datos_IntTipoAusentismo = 0,
Datos_IntRestaHorasBase = 0,
Datos_IntValor = 0,
Datos_IntBase = 0,
Datos_IntPorcentajeBase = 1,
Datos_IntValorBase = 0,
Datos_IntRecargo = 0;

//CAMPOS PESTAÑA BASE ACUMULADOS
var Datos_IntOperacion = 0;

var lista_conceptos_destino = [], lista_conceptos_origen = [], lista_seleccion_destino = [], lista_seleccion_origen = [];

let esCargaInicial = true;

app.controller('ConsultaConceptosNomController', function ConsultaConceptosNomController($scope, $rootScope, $location, SrvComboTabla, SrvConceptosNom, SrvEmpleados) {

    var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
    if (lista_modulos != undefined || lista_modulos != null) {

        for (var i = 0; i < lista_modulos.length; i++) {
            if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                break;
            }
        }
    }

    Maestro_ConceptosNom_Obtener();

    function Maestro_ConceptosNom_Obtener() {

        $("#gridConceptosNom").dxDataGrid({});
        ConceptosNom_Storage = [];
        AlmacenConceptosNom = new DevExpress.data.ArrayStore({
            key: "StrIdConcepto",
            data: ConceptosNom_Storage,
            onPush: function (changes) {
                $("#gridConceptosNom").dxDataGrid("instance").refresh();
            },
        });

        SrvConceptosNom.Obtener().then(function (response) {
            $rootScope.consultarConceptosNom(response);
        });
    }

    $scope.CodigoConceptoNom;

    //Consultar ConceptosNom
    $rootScope.consultarConceptosNom = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        ConceptosNom = data;
        $rootScope.cargarConceptosNom(ConceptosNom);

        $("#gridConceptosNom").dxDataGrid({
            dataSource: {
                store: AlmacenConceptosNom,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "ConceptosNom",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "StrIdConcepto",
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
                title: "Selector de Columnas"
            },
            onContentReady: function (e) {
            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift(
				{
				    location: 'after',
				    widget: 'dxButton',
				    options:
						{
						    icon: 'sortup',
						    text: 'Cargar',

						    onClick: function () {
						        SrvConceptosNom.CargarDefecto().then(function (data) {
						            Maestro_ConceptosNom_Obtener();
						        });
						    }
						},
				}, {

				    location: "after",
				    widget: "dxButton",
				    options: {
				        icon: "refresh", elementAttr: { title: "Actualizar" },
				        onClick: function () {
				            Maestro_ConceptosNom_Obtener();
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
				            ConceptosNomIrAGestion();
				            $rootScope.NuevoConceptoNom();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoConceptoNomGlobal = e.row.key;
                } catch (e) {
                    $("#gridConceptosNom").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			{
			    caption: "Gestión",
			    width: 100,
			    cellTemplate: function (container, options) {

			        Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
			        Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";

			        $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
				    .append(
                        $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                            elementAttr: { title: "Ver" },
                            onClick: function () {
                                esCargaInicial = true;
                                ConceptosNomIrAGestion();
                                $rootScope.editarConceptoNom(options.data, true);
                            }
                        }).removeClass("dx-button dx-button-normal dx-widget")
                    )
                    .append(
                        $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                            elementAttr: { title: "Editar" },
                            onClick: function () {
                                esCargaInicial = true;
                                ConceptosNomIrAGestion();
                                $("#txt_lista_ConceptosNomTipoConcepto").dxLookup("instance").option("value", null);
                                setTimeout(function () {
                                    $rootScope.editarConceptoNom(options.data);
                                }, 100);
                            }
                        }).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
                        $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
                            elementAttr: { title: "Eliminar" },
                            onClick: function () {
                                LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdConcepto + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarConceptoNom, options.data.IdSeguridad);
                            }
                        }).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append($(""))
					.appendTo(container);
			    }
			},
			{
			    dataField: "StrIdConcepto",
			    caption: "Código",
			    dataType: "string"
			},
			{
			    caption: "Descripción",
			    dataField: "StrDescripcion",
			    dataType: "string"
			},
			{
			    caption: "Tipo de liquidación",
			    dataField: "IntFormaLiquidaDescripcion",
			    dataType: "string"
			},
			{
			    caption: "Tipo",
			    dataField: "IntTipoConceptoDescripcion",
			    dataType: "string"
			},
            ]
        });

        $("#gridConceptosNom").dxDataGrid("instance").refresh();

    }

    //Eliminar ConceptoNom
    $rootScope.EliminarConceptoNom = function (ConceptoNom) {
        SrvConceptosNom.Eliminar(ConceptoNom).then(function (data) {
            AlmacenConceptosNom.push([{
                type: "remove",
                key: data.Datos.StrIdConcepto
            }]);

            $("#gridConceptosNom").dxDataGrid("instance").refresh();
        });
    }

    //Carga los Datos al array
    $rootScope.cargarConceptosNom = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                ConceptosNom_Storage = d;
                AlmacenConceptosNom.push([{ type: "insert", data: ConceptosNom_Storage }]);
            });
        }
    }
});

var txt_hgi_ConceptosNomTipoConcepto = 1;
var txt_hgi_ConceptosNomTipoLiquida = 0;


app.controller('GestionConceptosNomController', function GestionConceptosNomController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvDatosFijos, SrvConceptosNom, SrvConceptosNomDIAN, SrvNoLiquidables, SrvEmpleados) {

    $("#summary_ConceptosNom").dxValidationSummary({ validationGroup: GrupoValidarConceptoNomGestion });

    /*** BOTONES ***/
    $("#BtnGuardarConceptosNom").dxButton({
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: GrupoValidarConceptoNomGestion,
        onClick: function (e) {

            $("#txtConceptosNom_StrIdConcepto").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarConceptoNomGestion,
                validationRules: [
                {
                    type: 'required',
                    message: 'Código requerido.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: "Código no puede ser mayor a 50 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "Código no permite caracteres especiales."
                }]
            });

            $("#txtConceptosNom_StrDescripcion").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarConceptoNomGestion,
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

            $("#txtConceptosNom_StrCodigoDian").dxLookup({}).dxValidator({
                validationGroup: GrupoValidarConceptoNomGestion,
                validationRules: [{
                    type: "required",
                    message: "Concepto DIAN requerido."
                }]
            });


            var result = e.validationGroup.validate();
            if (result.isValid) {
                esCargaInicial = true;
                GuardarConceptoNom();
            }
        }
    });

    $("#BtnCancelarConceptosNom").dxButton({
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            esCargaInicial = true;
            ConceptosNomIrAConsulta();
        }
    });
    /*** BOTONES ***/

    /*** PESTAÑA GENERAL ***/
    // Código
    $("#txtConceptosNom_StrIdConcepto").dxTextBox({
        label: "Código",
        name: "txtConceptosNom_StrIdConcepto",
        accessKey: "txtConceptosNom_StrIdConcepto",
        tabIndex: 3013501,
        onValueChanged: function (data) {
            Datos_StrIdConcepto = data.value;

            $("#txtConceptosNom_StrIdConcepto").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarConceptoNomGestion,
                validationRules: [
                {
                    type: 'required',
                    message: 'Código requerido.'
                }, {
                    type: 'stringLength',
                    max: 50,
                    min: 1,
                    message: "Código no puede ser mayor a 50 caracteres."
                }, {
                    type: "pattern",
                    pattern: "^[a-zA-Z0-9]+$",
                    message: "Código no permite caracteres especiales."
                }]
            });
        }, 
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterConceptoNom("txtConceptosNom_StrIdConcepto");
            }
        }
    }).dxValidator({
        validationGroup: GrupoValidarConceptoNomGestion,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido.'
        }, {
            type: 'stringLength',
            max: 50,
            min: 1,
            message: "Código no puede ser mayor a 50 caracteres."
        }, {
            type: "pattern",
            pattern: "^[a-zA-Z0-9]+$",
            message: "Código no permite caracteres especiales."
        }]
    });

    // Descripción
    $("#txtConceptosNom_StrDescripcion").dxTextBox({
        label: "Descripción",
        name: "txtConceptosNom_StrDescripcion",
        accessKey: "txtConceptosNom_StrDescripcion",
        tabIndex: 3013502,
        onValueChanged: function (data) {
            Datos_StrDescripcion = data.value;

            $("#txtConceptosNom_StrDescripcion").dxTextBox({}).dxValidator({
                validationGroup: GrupoValidarConceptoNomGestion,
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
        },
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                envia_foco_al_siguiente_campo(3013502);
            }
        }
    }).dxValidator({
        validationGroup: GrupoValidarConceptoNomGestion,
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

    // Concepto DIAN
    CargarListaLookup("/api/ConceptosNomDIAN/ConsultarNew?operacion=" + txt_hgi_ConceptosNomTipoConcepto + "&valida_permiso=false", "txtConceptosNom_StrCodigoDian", "", "StrIdCodigoDian", "StrDescripcion", 3013503);
    $("#txtConceptosNom_StrCodigoDian").dxLookup({
        tabIndex: 3013503,
        label: "Concepto DIAN",
        placeholder: '',
        searchEnabled: true,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_StrIdCodigoDian = data.value;

            TeclaEnterConceptosNomConceptoNomDIAN();

            $('#txtConceptosNom_StrCodigoDian').dxValidator("instance").option("validationRules", [{
                type: "required",
                message: "Concepto DIAN requerido."
            }])

        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(3013503);
        },
    }).dxValidator({
        validationGroup: GrupoValidarConceptoNomGestion,
        validationRules: [{
            type: "required",
            message: "Concepto DIAN requerido."
        }]
    });

    // Tipo de liquidación
    if ($rootScope.Edicion <= 1) {
        CargarListaLookup("/api/DatosFijos/ConsultarTipoLiquidacionNew/", "txtConceptosNom_IntFormaLiquida", "", "Codigo", "Descripcion", 3013504);
    } else {
        CargarListaLookupC("/api/DatosFijos/ConsultarTipoLiquidacionAll/", "txtConceptosNom_IntFormaLiquida", "", "Codigo", "Descripcion", 3013504);
    }
    $("#txtConceptosNom_IntFormaLiquida").dxLookup({
        tabIndex: 3013504,
        label: "Formulación",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            txt_hgi_ConceptosNomTipoLiquida = data.value;
            TeclaEnterConceptosNomTipoLiquida();
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(3013504);
        },
    });

    // Tipo de concepto
    CargarListaLookup("/api/DatosFijos/ConsultarTipoConceptoNew/", "txt_lista_ConceptosNomTipoConcepto", "Tipo de concepto", "Codigo", "Descripcion", 3013505);
    $("#txt_lista_ConceptosNomTipoConcepto").dxLookup({
        tabIndex: 3013505,
        label: "Tipo de concepto",
        showClearButton: false,
        onValueChanged: function (e) {
            txt_hgi_ConceptosNomTipoConcepto = e.value;

            if (!esCargaInicial && e.previousValue !== e.value && e.previousValue != null) {
                $("#txtConceptosNom_StrCodigoDian").dxLookup("instance").option("value", null);
            }

            // Recargar lista conceptos según tipo
            if (txt_hgi_ConceptosNomTipoConcepto != null) {
                $("#txtConceptosNom_StrCodigoDian").dxLookup("instance").option({
                    placeholder: "",
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: "StrIdCodigoDian",
                        loadUrl: sessionStorage.getItem("RutaServicios") + '/api/ConceptosNomDIAN/ConsultarNew?operacion=' + txt_hgi_ConceptosNomTipoConcepto + '&valida_permiso=false',
                        loadParams: { select: "[ 'StrIdCodigoDian','StrDescripcion']" },
                        onBeforeSend: function (method, ajaxOptions) {
                            ajaxOptions.headers = {
                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                            };
                        }
                    })
                });
            }

            esCargaInicial = false;
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(3013505);
        },
    });

    // En periodo
    $("#txtConceptosNom_IntPeriodicidad").dxNumberBox({
        label: "En periodo",
        accessKey: "txtConceptosNom_IntPeriodicidad",
        tabIndex: 3013506,
        onValueChanged: function (data) {
            Datos_IntPeriodicidad = data.value;
        }
    });

    // Prioridad
    $("#txtConceptosNom_IntPrioridad").dxNumberBox({
        label: "Prioridad",
        accessKey: "txtConceptosNom_IntPrioridad",
        showSpinButtons: true,
        tabIndex: 3013507,
        onValueChanged: function (data) {
            Datos_IntPrioridad = data.value;
        },
    });

    // Periodicidad
    CargarListaLookup("/api/DatosFijos/ConsultarPeriodicidadNew/", "txtConceptosNom_StrPeriodicidad", "", "Codigo", "Descripcion", 3013508);
    $("#txtConceptosNom_StrPeriodicidad").dxLookup({
        tabIndex: 3013508,
        label: "Periodicidad",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_StrPeriodicidad = data.value;

            TeclaEnterConceptosNomPeriodicidad();
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(3013508);
        },
    });

    // Grupo
    CargarListaLookup("/api/DatosFijos/ConsultarGrupoLiquidacionNew/", "txtConceptosNom_IntGrupo", "", "Codigo", "Descripcion", 3013509);
    $("#txtConceptosNom_IntGrupo").dxLookup({
        tabIndex: 3013509,
        label: "Grupo",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_IntGrupo = data.value;

            TeclaEnterConceptosNomGrupoLiquidacion();
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(3013509);
        },
    });

    // Ausentismo
    CargarListaLookup("/api/DatosFijos/ConsultarTipoAusentismoNew/", "txtConceptosNom_IntTipoAusentismo", "", "Codigo", "Descripcion", 3013510);
    $("#txtConceptosNom_IntTipoAusentismo").dxLookup({
        tabIndex: 3013510,
        label: "Ausentismo",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_IntTipoAusentismo = data.value;

            TeclaEnterConceptosNomAusentismo();
        },
        onClosed: function (data) {
            TeclaEnterConceptosNomAusentismo();
        },
    });

    // 
    $("#txtConceptosNom_IntPorcentajeBase").dxNumberBox({
        label: "Porcentaje base",
        format: "#0.## %",
        accessKey: "txtConceptosNom_IntPorcentajeBase",
        tabIndex: -1,
        onValueChanged: function (data) {
            Datos_IntPorcentajeBase = data.value;
        }, onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterConceptoNom("txtConceptosNom_IntPorcentajeBase");
            }
        }
    });

    // Estado
    $("#txtConceptosNom_IntEstado").dxCheckBox({
        text: 'Estado',
        accessKey: "txtConceptosNom_IntEstado",
        tabIndex: 3013511,
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_IntEstado = data.value;
        }, onContentReady: function (e) {
            $('#txtConceptosNom_IntEstado').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    envia_foco_al_siguiente_campo(3013511);
                }
            });
        }
    });

    // Horas
    $("#txtConceptosNom_IntOperacionHoras").dxRadioGroup({
        tabIndex: 3013512,
        items: datos_operaciones,
        layout: "horizontal",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        accessKey: "txtConceptosNom_IntOperacionHoras",
        onValueChanged: function (data) {
            Datos_IntOperacionHoras = data.value;
        }, onContentReady: function (e) {
            $('#txtConceptosNom_IntOperacionHoras').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    envia_foco_al_siguiente_campo(3013512);
                }
            });
        }
    });

    // Resta horas bas
    $("#txtConceptosNom_IntRestaHorasBase").dxCheckBox({
        tabIndex: 3013513,
        text: 'Resta horas base',
        accessKey: "txtConceptosNom_IntRestaHorasBase",
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_IntRestaHorasBase = data.value;
        }, onContentReady: function (e) {
            $('#txtConceptosNom_IntRestaHorasBase').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterConceptoNom("txtConceptosNom_IntRestaHorasBase");
                }
            });
        }
    });


    //*** Opcionales ***
    // Porcentaje
    $("#txtConceptosNom_IntRecargo").dxNumberBox({
        label: "Porcentaje",
        format: "#0.## %",
        accessKey: "txtConceptosNom_IntRecargo",
        tabIndex: 3013550,
        onValueChanged: function (data) {
            Datos_IntRecargo = data.value;
        }, onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterConceptoNom("txtConceptosNom_IntRecargo");
            }
        }
    });

    // Valor
    $("#txtConceptosNom_IntValor").dxNumberBox({
        label: "Valor",
        accessKey: "txtConceptosNom_IntValor",
        tabIndex: 3013551,
        onValueChanged: function (data) {
            Datos_IntValor = data.value;
        }, onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterConceptoNom("txtConceptosNom_IntValor");
            }
        }
    });

    // Base
    $("#txtConceptosNom_IntBase").dxNumberBox({
        label: "Base",
        accessKey: "txtConceptosNom_IntBase",
        tabIndex: 3013552,
        onValueChanged: function (data) {
            Datos_IntBase = data.value;
        }, onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterConceptoNom("txtConceptosNom_IntBase");
            }
        }
    });


    // Valor Base
    CargarListaLookup("api/DatosFijos/ConsultarValorBaseConceptoNomNew", "txtConceptosNom_IntValorBase", "", "Codigo", "Descripcion", 3013553);
    $("#txtConceptosNom_IntValorBase").dxLookup({
        tabIndex: 3013553,
        label: "Valor Base",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            Datos_IntValorBase = data.value;
            TeclaEnterConceptosNomValorBase();
        },
        onClosed: function (data) {
            envia_foco_al_siguiente_campo(3013553);
        },
    });


    //*** Opcionales ***

    /*** PESTAÑA GENERAL ***/

    /*** PESTAÑA BASE ACUMULADOS ***/
    $("#txtConceptosNom_IntOperacion").dxRadioGroup({
        items: datos_operaciones,
        layout: "horizontal",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        accessKey: "txtConceptosNom_IntOperacion",
        onValueChanged: function (data) {
            Datos_IntOperacion = data.value;
        }, onContentReady: function (e) {
            $('#txtConceptosNom_IntOperacion').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterConceptoNom("txtConceptosNom_IntOperacion");
                }
            });
        }
    });
    /*** PESTAÑA BASE ACUMULADOS ***/

    //Función para validar cual es el siguiente campo
    function TeclaEnterConceptoNom(campo) {
        var intervalo_cambio = 100;

        switch (campo) {

            case "txtConceptosNom_IntRecargo":
                setTimeout(function () { $('input[accesskey="txtConceptosNom_IntPeriodicidad"]').focus(); }, intervalo_cambio);
                break;

            case "txtConceptosNom_IntValor":
                setTimeout(function () { $('input[accesskey="txtConceptosNom_IntBase"]').focus(); }, intervalo_cambio);
                break;

            case "txtConceptosNom_IntBase":
                setTimeout(function () { $('input[accesskey="txtConceptosNom_IntPeriodicidad"]').focus(); }, intervalo_cambio);
                break;

            case "txtConceptosNom_IntRestaHorasBase":
                CambiarTabConceptos("BaseAcumulados");
                setTimeout(function () { $('#txtConceptosNom_IntOperacion').focus(); }, intervalo_cambio);
                break;


            case "txt_filtro_ConceptosNomAusentismo":
                switch (txt_hgi_ConceptosNomTipoLiquida) {

                    case "3": case "10":
                        {
                            setTimeout(function () { $('input[accesskey="txtConceptosNom_IntPorcentajeBase"]').focus(); }, intervalo_cambio);
                            break;
                        }
                    default:
                        {
                            envia_foco_al_siguiente_campo(3013510);
                            break;
                        }
                }
                break;

            case "txtConceptosNom_IntPorcentajeBase":
                envia_foco_al_siguiente_campo(3013510);
                break;

            case "txtConceptosNom_IntOperacion":
                BtnGuardarConceptosNom
                setTimeout(function () { $("#BtnGuardarConceptosNom").focus(); }, intervalo_cambio);
                break;
                break;

            default:
                break;

        }
    }

    function CambiarTabConceptos(Tab) {

        $("#Tab_ConceptosNom_General").removeClass("active");
        $("#Tab_ConceptosNom_Content_General").removeClass("active");

        $("#Tab_ConceptosNom_BaseAcumulados").removeClass("active");
        $("#Tab_ConceptosNom_Content_BaseAcumulados").removeClass("active");

        $("#Tab_ConceptosNom_NoLiquidables").removeClass("active");
        $("#Tab_ConceptosNom_Content_NoLiquidables").removeClass("active");

        $("#Tab_ConceptosNom_" + Tab).addClass("active");
        $("#Tab_ConceptosNom_Content_" + Tab).addClass("active");
        $("#Tab_ConceptosNom_" + Tab).click();
    }

    function GuardarConceptoNom() {
        //Nuevo
        if (Proceso == "Nuevo") {

            ObjConceptoNom = $rootScope.convertir_ConceptoNom_a_Servicio();


            var existe_conceptonom = MaestroExiste(AlmacenConceptosNom, "StrIdConcepto", "StrDescripcion", Datos_StrIdConcepto);

            if (!existe_conceptonom) {
                SrvConceptosNom.Guardar(ObjConceptoNom).then(function (data) {

                    NuevoConceptoNom = $rootScope.convertir_ConceptoNom_a_formulario(data.Datos);
                    
                    console.log(data.Datos)
                    console.log(NuevoConceptoNom)

                    CodigoConceptoNomGlobal = data.Datos.StrIdConcepto;
                    $rootScope.CargarConceptoNom(NuevoConceptoNom);
                    //$rootScope.cargarConceptosNom([data.Datos]);
                    FocoRegistro(data.Datos.StrIdConcepto);

                    $("#gridConceptosNom").dxDataGrid("instance").refresh();
                    $("#gridConceptosNom").dxDataGrid("instance").focus();

                    $("#PnlGridConceptosNom").show();
                    $("#PnlGestionConceptosNom").hide();
                    LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                }, function (response) {
                    $('#txtConceptosNom_StrIdConcepto').focus();
                });
            }
        }
        //Editar
        if (Proceso == "Editar") {

            ObjConceptoNom = $rootScope.convertir_ConceptoNom_a_Servicio();

            SrvConceptosNom.Editar(ObjConceptoNom).then(function (data) {

                ConceptoNomActualizado = $rootScope.convertir_ConceptoNom_a_formulario(data.Datos);

                //Si solo cambio datos del ConceptoNom, entonces solo hacemos update
                AlmacenConceptosNom.push([{
                    type: "update",
                    key: data.Datos.StrIdConcepto,
                    data: ConceptoNomActualizado
                }]);

                ObtenerNoLiquidablesConceptoNom(false);
                FocoRegistro(data.Datos.StrIdConcepto);
                $("#gridConceptosNom").dxDataGrid("instance").refresh();
                $("#gridConceptosNom").dxDataGrid("instance").focus();

                $("#PnlGridConceptosNom").show();
                $("#PnlGestionConceptosNom").hide();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtConceptosNom_StrIdConcepto').focus();
            });
        }
    }

    $rootScope.CargarConceptoNom = function (data) {
        if (data != "") {
            try {
                AlmacenConceptosNom.push([{ type: "insert", data: data }]);
            } catch (e) {

            }
        }
    }

    $rootScope.NuevoConceptoNom = function () {
        ObtenerNoLiquidablesConceptoNom(true);
        HabilitarCampos();
        Proceso = "Nuevo";
        $("#GridConceptosNom_NoLiquidables").dxDataGrid({ visible: false });
        $("#Tab_ConceptosNom_NoLiquidables").hide();
        CambiarTabConceptos("General");
        $('input[accesskey="txtConceptosNom_StrIdConcepto"]').attr('id', 'txtConceptosNom_StrIdConcepto');
        setTimeout(function () {
            $('input[name="txtConceptosNom_StrIdConcepto"]').focus();
        }, 500);
    }

    $rootScope.editarConceptoNom = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoConceptoNomGlobal = data.StrIdConcepto;
        Proceso = "Editar";

        $("#Tab_ConceptosNom_NoLiquidables").show();

        $("#GridConceptosNom_NoLiquidables").dxDataGrid({ visible: true });

        ObtenerNoLiquidables(data.StrIdConcepto, solo_ver);

        //CAMPOS PESTAÑA GENERAL
        $("#txtConceptosNom_StrIdConcepto").dxTextBox({ value: data.StrIdConcepto, disabled: true });
        $("#txtConceptosNom_StrDescripcion").dxTextBox({ value: data.StrDescripcion, disabled: solo_ver });
        $("#txtConceptosNom_StrCodigoDian").dxLookup({ value: data.StrCodigoDian, disabled: solo_ver });
        $("#txtConceptosNom_IntFormaLiquida").dxLookup({ value: (data.IntFormaLiquida == "" || data.IntFormaLiquida == undefined ? "" : data.IntFormaLiquida.toString()), disabled: solo_ver });
        $("#txtConceptosNom_IntRecargo").dxNumberBox({ value: data.IntRecargo, disabled: solo_ver });
        $("#txtConceptosNom_IntValor").dxNumberBox({ value: data.IntValor, disabled: solo_ver });
        $("#txtConceptosNom_IntBase").dxNumberBox({ value: data.IntBase, disabled: solo_ver });
        $('#txt_lista_ConceptosNomTipoConcepto').dxLookup({ value: (data.IntTipoConcepto == "" || data.IntTipoConcepto == undefined ? "" : data.IntTipoConcepto.toString()), disabled: solo_ver });
        $("#txtConceptosNom_IntPeriodicidad").dxNumberBox({ value: data.IntPeriodicidad, disabled: solo_ver });
        $("#txtConceptosNom_IntEstado").dxCheckBox({ value: data.IntEstado, disabled: solo_ver });
        $("#txtConceptosNom_IntPrioridad").dxNumberBox({ value: data.IntPrioridad, disabled: solo_ver });
        $("#txtConceptosNom_IntOperacionHoras").dxRadioGroup({ value: data.IntOperacionHoras, disabled: solo_ver });
        $("#txtConceptosNom_IntValorBase").dxLookup({ value: data.IntValorBase, disabled: solo_ver });
        $("#txtConceptosNom_StrPeriodicidad").dxLookup({ value: (data.StrPeriodicidad == "" || data.StrPeriodicidad == undefined ? "" : data.StrPeriodicidad.toString()), disabled: solo_ver });
        $("#txtConceptosNom_IntGrupo").dxLookup({ value: (data.IntGrupo == "" || data.IntGrupo == undefined ? "" : data.IntGrupo.toString()), disabled: solo_ver });
        $("#txtConceptosNom_IntTipoAusentismo").dxLookup({ value: data.IntTipoAusentismo, disabled: solo_ver });
        $("#txtConceptosNom_IntPorcentajeBase").dxNumberBox({ value: data.IntPorcentajeBase, disabled: solo_ver });
        $("#txtConceptosNom_IntRestaHorasBase").dxCheckBox({ value: data.IntRestaHorasBase, disabled: solo_ver });

        //CAMPOS PESTAÑA BASE ACUMULADOS
        $("#txtConceptosNom_IntOperacion").dxRadioGroup({ value: data.IntOperacion, disabled: solo_ver });

        $("#BtnGuardarConceptosNom").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="txtConceptosNom_StrDescripcion"]').focus();
            CambiarTabConceptos("General");
        }, 500);
    }

    function HabilitarCampos(tipo_liquidacion) {

        //Porcentaje
        $("#PnltxtConceptosNom_IntRecargo").hide();
        $("#txtConceptosNom_IntRecargo").dxNumberBox({ visible: false });

        //Valor
        $("#PnltxtConceptosNom_IntValor").hide();
        $("#txtConceptosNom_IntValor").dxNumberBox({ visible: false });

        //Base
        $("#PnltxtConceptosNom_IntBase").hide();
        $("#txtConceptosNom_IntBase").dxNumberBox({ visible: false });

        //Valor Base
        $("#PnltxtConceptosNom_IntValorBase").hide();

        //BtnAgregarCon.Visible = false;
        //BtnAgregarTodos.Visible = false;
        //BtnQuitarCon.Visible = false;
        //BtnQuitarTodos.Visible = false;

        switch (tipo_liquidacion) {
            case "1": { break; }
            case "2": case "14": case "23":
                {
                    //Valor
                    $("#PnltxtConceptosNom_IntValor").show();
                    $("#txtConceptosNom_IntValor").dxNumberBox({ visible: true });

                    //Base
                    $("#PnltxtConceptosNom_IntBase").show();
                    $("#txtConceptosNom_IntBase").dxNumberBox({ visible: true });

                    break;
                }
            case "3": case "21": case "24":
                {
                    //Porcentaje
                    $("#PnltxtConceptosNom_IntRecargo").show();
                    $("#txtConceptosNom_IntRecargo").dxNumberBox({ visible: true });

                    break;
                }
            case "4":
                {
                    //Porcentaje
                    $("#PnltxtConceptosNom_IntRecargo").show();
                    $("#txtConceptosNom_IntRecargo").dxNumberBox({ visible: true });

                    break;
                }
            case "5": { break; }
            case "6": case "13":
                {
                    //Porcentaje
                    $("#PnltxtConceptosNom_IntRecargo").show();
                    $("#txtConceptosNom_IntRecargo").dxNumberBox({ visible: true });

                    //Base
                    $("#PnltxtConceptosNom_IntBase").show();
                    $("#txtConceptosNom_IntBase").dxNumberBox({ visible: true });

                    break;
                }
            case "7": case "12": case "16": case "20":
                {
                    //Porcentaje
                    $("#PnltxtConceptosNom_IntRecargo").show();
                    $("#txtConceptosNom_IntRecargo").dxNumberBox({ visible: true });

                    break;
                }
            case "8":
                {
                    //Valor
                    $("#PnltxtConceptosNom_IntValor").show();
                    $("#txtConceptosNom_IntValor").dxNumberBox({ visible: true });

                    //Porcentaje
                    $("#PnltxtConceptosNom_IntRecargo").show();
                    $("#txtConceptosNom_IntRecargo").dxNumberBox({ visible: true });

                    break;
                }
            case "10": case "17":
                {
                    //Valor
                    $("#PnltxtConceptosNom_IntValor").show();
                    $("#txtConceptosNom_IntValor").dxNumberBox({ visible: true });

                    //Base
                    $("#PnltxtConceptosNom_IntBase").show();
                    $("#txtConceptosNom_IntBase").dxNumberBox({ visible: true });

                    break;
                }
            case "22":
                {
                    //Base
                    $("#PnltxtConceptosNom_IntBase").show();
                    $("#txtConceptosNom_IntBase").dxNumberBox({ visible: true });

                    //Porcentaje
                    $("#PnltxtConceptosNom_IntRecargo").show();
                    $("#txtConceptosNom_IntRecargo").dxNumberBox({ visible: true });

                    break;
                }
        }

        switch (tipo_liquidacion) {
            case "2": case "3": case "6": case "9": case "10": case "17": case "21": case "22": case "23": case "24":
                {
                    SrvConceptosNom.ObtenerListas(Datos_StrIdConcepto).then(function (response) {
                        //Listas Conceptos Liquidación					
                        $("#PnlgridConceptosNom").show();

                        BotonesListaLiquidacion();

                        lista_conceptos_destino = response[0], lista_conceptos_origen = response[1];

                        $("#gridConceptosNom_Origen").dxDataGrid({
                            dataSource: lista_conceptos_origen, visible: true, showBorders: true, height: 440,
                            selection: {
                                mode: "multiple"
                            },
                            scrolling: {
                                mode: "virtual"
                            },
                            columns: [{
                                dataField: "DescripcionConcepto",
                                dataType: "string"
                            }],
                            onSelectionChanged: function (selectedEstado) {
                                var data = selectedEstado.selectedRowsData;
                                lista_seleccion_origen = data;
                            }
                        });

                        $("#gridConceptosNom_Destino").dxDataGrid({
                            dataSource: lista_conceptos_destino, visible: true, showBorders: true, height: 440,
                            selection: {
                                mode: "multiple"
                            },
                            scrolling: {
                                mode: "virtual"
                            },
                            columns: [{
                                dataField: "DescripcionConcepto",
                                dataType: "string"
                            }],
                            onSelectionChanged: function (selectedEstado) {
                                var data = selectedEstado.selectedRowsData;
                                lista_seleccion_destino = data;
                            }
                        });
                    });

                    // Porcentaje Base
                    $("#PnltxtConceptosNom_IntPorcentajeBase").show();
                    $("#txtConceptosNom_IntPorcentajeBase").dxNumberBox({ visible: true });

                    $("#BtnConceptosNom_AddItem").dxButton({ visible: true });
                    $("#BtnConceptosNom_AddAll").dxButton({ visible: true });
                    $("#BtnConceptosNom_RemoveItem").dxButton({ visible: true });
                    $("#BtnConceptosNom_RemoveAll").dxButton({ visible: true });

                    break;
                }
            default:
                {
                    //Listas Conceptos Liquidación

                    lista_conceptos_destino = [], lista_conceptos_origen = [], lista_seleccion_destino = [], lista_seleccion_origen = [];

                    $("#PnlgridConceptosNom").hide();
                    $("#gridConceptosNom_Origen").dxDataGrid({ visible: false });
                    $("#gridConceptosNom_Destino").dxDataGrid({ visible: false });

                    $("#BtnConceptosNom_AddItem").dxButton({ visible: false });
                    $("#BtnConceptosNom_AddAll").dxButton({ visible: false });
                    $("#BtnConceptosNom_RemoveItem").dxButton({ visible: false });
                    $("#BtnConceptosNom_RemoveAll").dxButton({ visible: false });

                    // Porcentaje Base
                    $("#PnltxtConceptosNom_IntPorcentajeBase").hide();
                    $("#txtConceptosNom_IntPorcentajeBase").dxNumberBox({ visible: false });

                    break;
                }
        }

        switch (tipo_liquidacion) {
            case "7": case "16":
                {
                    //Valor Base
                    $("#PnltxtConceptosNom_IntValorBase").show();
                }
                break;

            case "18": { break; }
        }

        /*switch (IntTipoLiquidacion1) {
			case 7:
			case 16:
				{
					{
						var withBlock = CboValorBase;
						withBlock.Properties.DisplayMember = "Descripcion";
						withBlock.Properties.ValueMember = "Codigo";

						withBlock.Inicializa1();
					}
					CboValorBase.Visible = true;
					LblValorBase.Visible = true;
					break;
				}

			default:
				{
					break;
				}
		}*/

    }

    function BotonesListaLiquidacion() {

        $("#BtnConceptosNom_AddItem").dxButton({
            icon: "chevronright",
            onClick: function (e) {
                ClickBtnConceptosNom_AddItem();
            }
        });

        $("#BtnConceptosNom_AddAll").dxButton({
            icon: "increaseindent",
            onClick: function (e) {
                ClickBtnConceptosNom_AddAll();
            }
        });

        $("#BtnConceptosNom_RemoveItem").dxButton({
            icon: "chevronprev",
            onClick: function (e) {
                ClickBtnConceptosNom_RemoveItem();
            }
        });

        $("#BtnConceptosNom_RemoveAll").dxButton({
            icon: "decreaseindent",
            onClick: function (e) {
                ClickBtnConceptosNom_RemoveAll();
            }
        });
    }

    function ClickBtnConceptosNom_AddItem() {
        //copia de lista_seleccion_origen en lista_conceptos_destino

        for (var i = 0; i < lista_seleccion_origen.length; i++) {
            lista_conceptos_destino.push(lista_seleccion_origen[i]);

            //remover lista_seleccion_origen de lista_conceptos_origen
            for (var e = 0; e < lista_conceptos_origen.length; e++) {

                if (lista_seleccion_origen[i].CodigoConcepto == lista_conceptos_origen[e].CodigoConcepto)
                    lista_conceptos_origen.splice(e, 1);
            }
        }

        $("#gridConceptosNom_Origen").dxDataGrid({
            dataSource: lista_conceptos_origen
        });

        $("#gridConceptosNom_Destino").dxDataGrid({
            dataSource: lista_conceptos_destino
        });
    }

    function ClickBtnConceptosNom_AddAll() {
        //copia de lista_conceptos_origen en lista_conceptos_destino

        for (var i = 0; i < lista_conceptos_origen.length; i++) {
            lista_conceptos_destino.push(lista_conceptos_origen[i]);
        }

        //elimina todo de lista_conceptos_origen
        lista_conceptos_origen = [];

        $("#gridConceptosNom_Origen").dxDataGrid({
            dataSource: lista_conceptos_origen
        });

        $("#gridConceptosNom_Destino").dxDataGrid({
            dataSource: lista_conceptos_destino
        });
    }

    function ClickBtnConceptosNom_RemoveItem() {
        //copia de lista_seleccion_destino en lista_conceptos_origen

        for (var i = 0; i < lista_seleccion_destino.length; i++) {
            lista_conceptos_origen.push(lista_seleccion_destino[i]);

            //remover lista_seleccion_destino de lista_conceptos_destino
            for (var e = 0; e < lista_conceptos_destino.length; e++) {

                if (lista_seleccion_destino[i].CodigoConcepto == lista_conceptos_destino[e].CodigoConcepto)
                    lista_conceptos_destino.splice(e, 1);
            }
        }

        $("#gridConceptosNom_Origen").dxDataGrid({
            dataSource: lista_conceptos_origen
        });

        $("#gridConceptosNom_Destino").dxDataGrid({
            dataSource: lista_conceptos_destino
        });
    }

    function ClickBtnConceptosNom_RemoveAll() {
        //copia de lista_conceptos_destino en lista_conceptos_origen
        for (var i = 0; i < lista_conceptos_destino.length; i++) {
            lista_conceptos_origen.push(lista_conceptos_destino[i]);
        }

        //elimina todo de lista_conceptos_destino
        lista_conceptos_destino = [];

        $("#gridConceptosNom_Origen").dxDataGrid({
            dataSource: lista_conceptos_origen
        });


        $("#gridConceptosNom_Destino").dxDataGrid({
            dataSource: lista_conceptos_destino
        });
    }

    ObtenerNoLiquidablesConceptoNom = function (nuevo) {

        //CAMPOS PESTAÑA GENERAL
        $("#txtConceptosNom_StrIdConcepto").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtConceptosNom_StrDescripcion").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtConceptosNom_StrCodigoDian").dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtConceptosNom_IntFormaLiquida").dxLookup({ value: "", disabled: false });
        $("#txtConceptosNom_IntRecargo").dxNumberBox({ value: 0, disabled: false });
        $("#txtConceptosNom_IntValor").dxNumberBox({ value: 0, disabled: false });
        $("#txtConceptosNom_IntBase").dxNumberBox({ value: 0, disabled: false });
        $('#txt_lista_ConceptosNomTipoConcepto').dxLookup({ value: (nuevo ? "1" : ""), disabled: false });
        $("#txtConceptosNom_IntPeriodicidad").dxNumberBox({ value: 0, disabled: false });
        $("#txtConceptosNom_IntEstado").dxCheckBox({ value: true, disabled: false });
        $("#txtConceptosNom_IntPrioridad").dxNumberBox({ value: 0, disabled: false });
        $("#txtConceptosNom_IntOperacionHoras").dxRadioGroup({ value: null, disabled: false });
        $("#txtConceptosNom_IntValorBase").dxLookup({ value: "", disabled: false });
        $("#txtConceptosNom_StrPeriodicidad").dxLookup({ value: "", disabled: false });
        $("#txtConceptosNom_IntGrupo").dxLookup({ value: "", disabled: false });
        $("#txtConceptosNom_IntTipoAusentismo").dxLookup({ value: "", disabled: false });
        $("#txtConceptosNom_IntPorcentajeBase").dxNumberBox({ value: 0, disabled: false });
        $("#txtConceptosNom_IntRestaHorasBase").dxCheckBox({ value: false, disabled: false });

        //CAMPOS PESTAÑA BASE ACUMULADOS
        $("#txtConceptosNom_IntOperacion").dxRadioGroup({ value: 0 });

        $("#BtnGuardarConceptosNom").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

        Proceso = "Nuevo";

        $('.validation-summary-errors').remove();
    }

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoConceptoNomGlobal != undefined && CodigoConceptoNomGlobal != "") {
                AlmacenConceptosNom.byKey(CodigoConceptoNomGlobal)
					.done(function (data) {
					    ConceptosNomIrAGestion();
					    $rootScope.editarConceptoNom(data);
					})
					.fail(function (error) {
					    console.log(error);
					});
            }
        }

    });

    //Convertir a Servicio para enviarlo a las Apis
    $rootScope.convertir_ConceptoNom_a_Servicio = function (data) {

        var conceptos_liq = [];

        for (var i = 0; i < lista_conceptos_destino.length; i++) {

            var item = {
                StrConceptoPPal: lista_conceptos_destino[i].CodigoConceptoPpal,
                StrConceptoLiq: lista_conceptos_destino[i].CodigoConcepto,
            };

            conceptos_liq.push(item);
        }

        var ObjConceptoNom = ({
            //CAMPOS PESTAÑA GENERAL
            StrIdConcepto: Datos_StrIdConcepto,
            StrDescripcion: Datos_StrDescripcion,
            StrCodigoDian: Datos_StrIdCodigoDian,
            IntFormaLiquida: txt_hgi_ConceptosNomTipoLiquida,
            IntTipoConcepto: txt_hgi_ConceptosNomTipoConcepto,
            IntEstado: Datos_IntEstado,
            IntPeriodicidad: Datos_IntPeriodicidad,
            IntPrioridad: Datos_IntPrioridad,
            IntOperacionHoras: Datos_IntOperacionHoras,
            StrPeriodicidad: Datos_StrPeriodicidad,
            IntGrupo: Datos_IntGrupo,
            IntTipoAusentismo: Datos_IntTipoAusentismo,
            IntRestaHorasBase: Datos_IntRestaHorasBase,
            IntValor: Datos_IntValor,
            IntBase: Datos_IntBase,
            IntPorcentajeBase: Datos_IntPorcentajeBase,
            IntRecargo: Datos_IntRecargo,
            IntValorBase: Datos_IntValorBase,
            TblLiqConceptos: conceptos_liq,

            //CAMPOS PESTAÑA BASE ACUMULADOS
            IntOperacion: Datos_IntOperacion,
        });
        return ObjConceptoNom;
    }

    ///Convertir a Formulario
    $rootScope.convertir_ConceptoNom_a_formulario = function (data) {

        var ObjConceptoNom = {
            IdSeguridad: data.IdSeguridad,
            IntBase: data.IntBase,
            IntControlSaldo: data.IntControlSaldo,
            IntCtaCte: data.IntCtaCte,
            IntEstado: data.IntEstado,
            IntFormaLiquidaDescripcion: data.IntFormaLiquidaDescripcion,
            IntFormaLiquida: data.IntFormaLiquida,
            IntGrupo: data.IntGrupo,
            IntHaceBase1: data.IntHaceBase1,
            IntHaceBase10: data.IntHaceBase10,
            IntHaceBase11: data.IntHaceBase11,
            IntHaceBase2: data.IntHaceBase2,
            IntHaceBase3: data.IntHaceBase3,
            IntHaceBase4: data.IntHaceBase4,
            IntHaceBase5: data.IntHaceBase5,
            IntHaceBase6: data.IntHaceBase6,
            IntHaceBase7: data.IntHaceBase7,
            IntHaceBase8: data.IntHaceBase8,
            IntHaceBase9: data.IntHaceBase9,
            IntHaceBaseFestivos: data.IntHaceBaseFestivos,
            IntHaceBaseH1: data.IntHaceBaseH1,
            IntHaceBaseH10: data.IntHaceBaseH10,
            IntHaceBaseH11: data.IntHaceBaseH11,
            IntHaceBaseH2: data.IntHaceBaseH2,
            IntHaceBaseH3: data.IntHaceBaseH3,
            IntHaceBaseH4: data.IntHaceBaseH4,
            IntHaceBaseH5: data.IntHaceBaseH5,
            IntHaceBaseH6: data.IntHaceBaseH6,
            IntHaceBaseH7: data.IntHaceBaseH7,
            IntHaceBaseH8: data.IntHaceBaseH8,
            IntHaceBaseH9: data.IntHaceBaseH9,
            IntHaceBaseOtrosIBC: data.IntHaceBaseOtrosIBC,
            IntLiquidaPorEmpleado: data.IntLiquidaPorEmpleado,
            IntOperacion: data.IntOperacion,
            IntOperacionHoras: data.IntOperacionHoras,
            IntPeriodicidad: data.IntPeriodicidad,
            IntPorBaseParaFiscales: data.IntPorBaseParaFiscales,
            IntPorcentajeBase: data.IntPorcentajeBase,
            IntPrioridad: data.IntPrioridad,
            IntRecargo: data.IntRecargo,
            IntRecargoFestivo: data.IntRecargoFestivo,
            IntRestaHorasBase: data.IntRestaHorasBase,
            IntTipoAusentismo: data.IntTipoAusentismo,
            IntTipoConcepto: data.IntTipoConcepto,
            IntTipoConceptoDescripcion: data.IntTipoConceptoDescripcion,
            IntValor: data.IntValor,
            IntValorBase: data.IntValorBase,
            StrBeneficiarioPago: data.StrBeneficiarioPago,
            StrConceptoDed: data.StrConceptoDed,
            StrDescripcion: data.StrDescripcion,
            StrDescripcionPago: data.StrDescripcionPago,
            StrGrupoUGPP: data.StrGrupoUGPP,
            StrIdConcepto: data.StrIdConcepto,
            StrPeriodicidad: data.StrPeriodicidad,
            StrUnidad: data.StrUnidad,
            StrCodigoDian: data.StrCodigoDian,
        };

        return ObjConceptoNom;
    }

    //Tecla enter Concepto Nom DIAN
    $scope.TeclaEnterConceptosNomConceptoNomDIANCtrl = function () {
        TeclaEnterConceptoNom("txt_lista_ConceptoNomDIAN");
    }


    //Tecla enter Tipo Liquidación
    $scope.TeclaEnterConceptosNomTipoLiquidaCtrl = function (tipo_liquidacion) {
        if (tipo_liquidacion != "") {
            HabilitarCampos(tipo_liquidacion);
        }
    }

    //Tecla enter Valor Base
    $scope.TeclaEnterConceptosNomValorBaseCtrl = function () {
        TeclaEnterConceptoNom("txtConceptosNom_IntValorBase");
    }

    //Tecla enter periodicidad
    $scope.TeclaEnterConceptosNomPeriodicidadCtrl = function () {
        TeclaEnterConceptoNom("txt_lista_ConceptosNomPeriodicidad");
    }

    //Tecla enter grupo
    $scope.TeclaEnterConceptosNomGrupoLiquidacionCtrl = function () {
        TeclaEnterConceptoNom("txt_filtro_ConceptosNomGrupoLiquidacion");
    }

    //Tecla enter Ausentismo
    $scope.TeclaEnterConceptosNomAusentismoCtrl = function () {
        TeclaEnterConceptoNom("txt_filtro_ConceptosNomAusentismo");
    }

    //Grid No Liquidables.
    var lista_empleados = [];

    SrvEmpleados.ObtenerCodigo_Descripcion().then(function (empleados) {
        lista_empleados = empleados;

    });

    ObtenerNoLiquidables(true);

    function ObtenerNoLiquidables(codigo, solo_ver) {
        NoLiquidables_Storage = [];

        SrvNoLiquidables.ObtenerPorCodigo(codigo).then(function (response) {
            $("#GridConceptosNom_NoLiquidables").dxDataGrid({
                dataSource: response,
                editing: {
                    mode: "row",
                    allowUpdating: !solo_ver,
                    allowAdding: !solo_ver,
                    allowDeleting: !solo_ver,
                    useIcons: true,
                    "texts": {
                        addRow: "Agregar una fila",
                        cancelAllChanges: "Descartar cambios",
                        cancelRowChanges: "Cancelar",
                        confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
                        deleteRow: "Eliminar",
                        editRow: "Editar",
                        saveAllChanges: "Salvar cambios",
                        saveRowChanges: "Salvar",
                        undeleteRow: "Recuperar",
                        validationCancelChanges: "Cancelar cambios"
                    },
                },
                "export": {
                    enabled: true,
                    fileName: "No Liquidables",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                allowColumnResizing: true,
                keyExpr: "IdSeguridad",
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
                // Insertar
                onRowInserting: function (e) {
                    var ObjEmpleado = ({
                        StrRegimen: "*",
                        StrCargo: "*",
                        StrSucursal: "*",
                        StrCCosto: "*",
                        StrSubCCosto: "*",
                        StrEmpleado: e.data.StrEmpleado,
                        StrConcepto: Datos_StrIdConcepto,
                    });

                    SrvNoLiquidables.Guardar(ObjEmpleado).then(function (data) {
                        var nuevoEmpleado = [{
                            StrRegimen: e.data.StrRegimen,
                            StrCargo: e.data.StrCargo,
                            StrSucursal: e.data.StrSucursal,
                            StrCCosto: e.data.StrCCosto,
                            StrSubCCosto: e.data.StrSubCCosto,
                            StrEmpleado: e.data.StrEmpleado,
                            StrConcepto: Datos_StrIdConcepto,

                        }];
                    });
                },
                //Actualizar
                onRowUpdating: function (e) {
                    var ObjEmpleadoActualizar = ({
                        StrRegimen: "*",
                        StrCargo: "*",
                        StrSucursal: "*",
                        StrCCosto: "*",
                        StrSubCCosto: "*",
                        StrEmpleado: (e.newData.StrEmpleado == undefined) ? e.oldData.StrEmpleado : e.newData.StrEmpleado,
                        StrConcepto: Datos_StrIdConcepto,
                    })

                    SrvNoLiquidables.Editar(e.key, ObjEmpleadoActualizar).then(function (data) {
                        var EmpleadoActualizado =
                            {
                                StrRegimen: e.newData.StrRegime,
                                StrCargo: e.newData.StrCargo,
                                StrSucursal: e.newData.StrSucursal,
                                StrCCosto: e.newData.StrCCosto,
                                StrSubCCosto: e.newData.StrSubCCosto,
                                StrEmpleado: e.newData.StrEmpleado,
                                StrConcepto: e.newData.StrConcepto,
                            }
                    })
                },
                //Eliminar
                onRowRemoved: function (e) {
                    SrvNoLiquidables.Eliminar(e.data.IdSeguridad).then(function (Data) {
                        AlmacenNoLiquidables.push([{
                            type: "remove",
                            key: Data.IdSeguridad
                        }]);
                    })
                },
                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({

                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                ObtenerNoLiquidables(codigo);
                            }
                        }
                    })
                },
                columns: [
                    {
                        visible: false,
                        caption: "Regimen",
                        dataField: "StrRegimen",
                        dataType: "string"
                    },
                    {

                        visible: false,
                        caption: "Cargo",
                        dataField: "StrCargo",
                        dataType: "string"

                    },
                    {
                        visible: false,
                        caption: "Sucursal",
                        dataField: "StrSucursal",
                        dataType: "string"
                    },
                    {
                        visible: false,
                        caption: "CCosto",
                        dataField: "StrCCosto",
                        dataType: "string"
                    },
                    {
                        visible: false,
                        caption: "SubCCosto",
                        dataField: "StrSubCCosto",
                        dataType: "string"
                    },
                    //{
                    //    visible: false,
                    //    caption: "SubCCosto",
                    //    dataField: "StrSubCCosto",
                    //    dataType: "string"
                    //},
                    {
                        caption: "Empleado",
                        dataField: "StrEmpleado",
                        dataType: "string",
                        placeholder: "Seleccione un empleado",
                        validationRules: [{ type: "required", message: 'Es requerido seleccionar el empleado.', }],
                        lookup: {
                            dataSource: lista_empleados,
                            valueExpr: "Codigo",
                            displayExpr: "Descripcion",
                        },
                    }
                ]
            });
        });
    }
});


function TeclaEnterConceptosNomConceptoNomDIAN() {
    angular.element('#GestionConceptosNomController').scope().TeclaEnterConceptosNomConceptoNomDIANCtrl();
}

function TeclaEnterConceptosNomTipoConcepto() {
    angular.element('#GestionConceptosNomController').scope().TeclaEnterConceptosNomTipoConceptoCtrl(txt_hgi_ConceptosNomTipoConcepto);
}

function TeclaEnterConceptosNomTipoLiquida() {
    angular.element('#GestionConceptosNomController').scope().TeclaEnterConceptosNomTipoLiquidaCtrl(txt_hgi_ConceptosNomTipoLiquida);
}

function TeclaEnterConceptosNomValorBase() {
    angular.element('#GestionConceptosNomController').scope().TeclaEnterConceptosNomValorBaseCtrl();
}

function TeclaEnterConceptosNomPeriodicidad() {
    angular.element('#GestionConceptosNomController').scope().TeclaEnterConceptosNomPeriodicidadCtrl();
}

function TeclaEnterConceptosNomGrupoLiquidacion() {
    angular.element('#GestionConceptosNomController').scope().TeclaEnterConceptosNomGrupoLiquidacionCtrl();
}

function TeclaEnterConceptosNomAusentismo() {
    angular.element('#GestionConceptosNomController').scope().TeclaEnterConceptosNomAusentismoCtrl();
}

//Gestionar consulta y edición
function ConceptosNomIrAConsulta() {
    $("#PnlGridConceptosNom").show();
    $("#PnlGestionConceptosNom").hide();
}

function ConceptosNomIrAGestion() {
    $("#PnlGridConceptosNom").hide();
    $("#PnlGestionConceptosNom").show();
}

var datos_operaciones = [
    {
        Codigo: 1, Descripcion: 'Suma',
    },
    {
        Codigo: -1, Descripcion: 'Resta',
    },
    {
        Codigo: 0, Descripcion: 'Ninguna',
    },
];