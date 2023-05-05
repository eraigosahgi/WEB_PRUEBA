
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
Datos_IntRecargo = 0;

//CAMPOS PESTAÑA BASE ACUMULADOS
var Datos_IntOperacion = 0;

var lista_conceptos_destino = [], lista_conceptos_origen = [], lista_seleccion_destino = [], lista_seleccion_origen = [];

app.controller('ConsultaConceptosNomController', function ConsultaConceptosNomController($scope, $rootScope, $location, SrvComboTabla, SrvConceptosNom, SrvEmpleados) {

    Maestro_ConceptosNom_Obtener();

    function Maestro_ConceptosNom_Obtener() {
        ConceptosNom_Storage = [];
        AlmacenConceptosNom = new DevExpress.data.ArrayStore({
            key: "StrIdConcepto",
            data: ConceptosNom_Storage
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
                reshapeOnPush: true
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
			    width: "auto",
			    cellTemplate: function (container, options) {

			        //Agregar = options.data.Permiso.Ingresar;

			        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			        $("<div>")
						.append(
							$("<a style='display: inline-block; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							    elementAttr: { title: "Editar" },
							    onClick: function () {
							        ConceptosNomIrAGestion();
							        $rootScope.editarConceptoNom(options.data);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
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
app.controller('GestionConceptosNomController', function GestionConceptosNomController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvDatosFijos, SrvConceptosNom, SrvConceptosNomDIAN, SrvNoLiquidables, SrvEmpleados) {

    $("#summary_ConceptosNom").dxValidationSummary({ validationGroup: GrupoValidarConceptoNomGestion });

    /*** BOTONES ***/
    $("#BtnGuardarConceptosNom").dxButton({
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: GrupoValidarConceptoNomGestion,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarConceptoNom();
            }
        }
    });

    $("#BtnCancelarConceptosNom").dxButton({
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            ConceptosNomIrAConsulta();
        }
    });
    /*** BOTONES ***/

    /*** PESTAÑA GENERAL ***/
    // Código
    $("#txtConceptosNom_StrIdConcepto").dxTextBox({
        name: "txtConceptosNom_StrIdConcepto",
        accessKey: "txtConceptosNom_StrIdConcepto",
        tabIndex: 253013500001,
        onValueChanged: function (data) {
            Datos_StrIdConcepto = data.value;
        }, onFocusOut: function (data) {
            if (Proceso == "Nuevo") {
                MaestroExiste(AlmacenConceptosNom, "StrIdConcepto", "StrDescripcion", data.component._changedValue);
            }
        }, onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterConceptoNom("txtConceptosNom_StrIdConcepto");
            }
        }
    }).dxValidator({
        validationGroup: GrupoValidarConceptoNomGestion,
        validationRules: [{
            type: "required",
            message: "El código es requerido."
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El código del Concepto no puede ser mayor a 50 caracteres."
        }]
    });

    // Descripción
    $("#txtConceptosNom_StrDescripcion").dxTextBox({
        name: "txtConceptosNom_StrDescripcion",
        accessKey: "txtConceptosNom_StrDescripcion",
        tabIndex: 253013500002,
        onValueChanged: function (data) {
            Datos_StrDescripcion = data.value;
        }, onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterConceptoNom("txtConceptosNom_StrDescripcion");
            }
        }
    }).dxValidator({
        validationGroup: GrupoValidarConceptoNomGestion,
        validationRules: [{
            type: "required",
            message: "Debe indicar la descripción del Concepto."
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La descripción del Concepto no puede ser mayor a 50 caracteres."
        }]
    });

    // Concepto DIAN
     SrvListaGenerica.ObtenerFiltro({
        Nombre: 'ConceptoNomDIAN',
        Titulo: 'Concepto Nómina DIAN',
        urlapi: '/api/ConceptosNomDIAN/ConsultarNew?operacion=' + txt_hgi_ConceptosNomTipoConcepto + '&valida_permiso=false',
        ValidarVacio: true,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdCodigoDian",
        Campo_Descripcion: "StrDescripcion",
        index: 253013500003,
        Nombre_Function: "TeclaEnterConceptosNomConceptoNomDIAN();",
        Grupo_Validacion: "GrupoValidarConceptoNomGestion"
    }).then(function (Datos) {
        $scope.txtConceptosNom_StrCodigoDian = Datos;
    });

    // Tipo de liquidación
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'ConceptosNomTipoLiquida',
        Titulo: 'Tipo de liquidación',
        urlapi: '/api/DatosFijos/ConsultarTipoLiquidacionNew/',
        ValidarVacio: false,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "Codigo",
        Campo_Descripcion: "Descripcion",
        index: 253013500004,
        Nombre_Function: "TeclaEnterConceptosNomTipoLiquida();",
    }).then(function (Datos) {
        $scope.txtConceptosNom_IntFormaLiquida = Datos;
    });

    // Tipo de concepto
    //SrvListaGenerica.ObtenerFiltro({
    //    Nombre: 'ConceptosNomTipoConcepto',
    //    Titulo: 'Tipo de concepto',
    //    urlapi: '/api/DatosFijos/ConsultarTipoConceptoNew/',
    //    ValidarVacio: false,
    //    LargoCodigo: 3,
    //    LargoTexto: 9,
    //    index: 253013500005,
    //    Campo_Codigo: "Codigo",
    //    Campo_Descripcion: "Descripcion",
    //    Nombre_Function: "TeclaEnterConceptosNomTipoConcepto();",
    //}).then(function (Datos) {
    //    $scope.txtConceptosNom_IntTipoConcepto = Datos;
    //});
    CargarListaLookupGen("/api/DatosFijos/ConsultarTipoConceptoNew/", "ConceptosNomTipoConcepto", "Tipo de concepto", "Codigo", "Descripcion", 253013500005, "", "", "Limpiar");
    $("#txt_lista_ConceptosNomTipoConcepto").dxLookup({
        showClearButton: false,
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_ConceptosNomTipoConcepto = e.value;
            Set_ConceptoNomDIAN("");

            // Recargar lista conceptos según tipo
            $("#txt_lista_ConceptoNomDIAN").dxLookup({
                placeholder: "",
                value: txt_hgi_ConceptoNomDIAN == "" || txt_hgi_ConceptoNomDIAN == undefined ? "" : txt_hgi_ConceptoNomDIAN.toString(),
                dataSource: DevExpress.data.AspNet.createStore({
                    key: "StrIdCodigoDian",
                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/ConceptosNomDIAN/ConsultarNew?operacion=' + txt_hgi_ConceptosNomTipoConcepto + '&valida_permiso=false',
                    loadParams: { select: "[ 'StrIdCodigoDian','StrDescripcion']" },
                    onBeforeSend: function (method, ajaxOptions) {
                        ajaxOptions.headers = {
                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                        };
                    }
                }),
                onValueChanged: function (e) {
                    // A function that is executed after slecct is changed.
                    txt_hgi_ConceptoNomDIAN = e.value;
                },
            });
        },
    });

    // Porcentaje
    $("#txtConceptosNom_IntRecargo").dxNumberBox({
        format: "#0.## %",
        accessKey: "txtConceptosNom_IntRecargo",
        tabIndex: 253013500006,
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
        accessKey: "txtConceptosNom_IntValor",
        tabIndex: 253013500007,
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
        accessKey: "txtConceptosNom_IntBase",
        tabIndex: 253013500008,
        onValueChanged: function (data) {
            Datos_IntBase = data.value;
        }, onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterConceptoNom("txtConceptosNom_IntBase");
            }
        }
    });

    // En periodo
    $("#txtConceptosNom_IntPeriodicidad").dxNumberBox({
        accessKey: "txtConceptosNom_IntPeriodicidad",
        tabIndex: 253013500009,
        onValueChanged: function (data) {
            Datos_IntPeriodicidad = data.value;
        }, onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterConceptoNom("txtConceptosNom_IntPeriodicidad");
            }
        }
    });

    // Estado
    $("#txtConceptosNom_IntEstado").dxCheckBox({
        text: 'Estado',
        accessKey: "txtConceptosNom_IntEstado",
        //tabIndex: 253013500010,
        onValueChanged: function (data) {
            if (data.value == true)
                data.value = 1;
            else
                data.value = 0;
            Datos_IntEstado = data.value;
        }, onContentReady: function (e) {
            $('#txtConceptosNom_IntEstado').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    TeclaEnterConceptoNom("txtConceptosNom_IntEstado");
                }
            });
        }
    });

    // Valor Base
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'ConceptosNomValorBase',
        Titulo: 'Valor Base',
        urlapi: 'api/DatosFijos/ConsultarValorBaseConceptoNomNew',
        ValidarVacio: false,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "Codigo",
        Campo_Descripcion: "Descripcion",
        index: 253013500011,
        Nombre_Function: "TeclaEnterConceptosNomValorBase();",
    }).then(function (Datos) {
        $scope.txtConceptosNom_IntValorBase = Datos;
    });

    // Prioridad
    $("#txtConceptosNom_IntPrioridad").dxNumberBox({
        accessKey: "txtConceptosNom_IntPrioridad",
        showSpinButtons: true,
        tabIndex: 253013500012,
        onValueChanged: function (data) {
            Datos_IntPrioridad = data.value;
        }, onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterConceptoNom("txtConceptosNom_IntPrioridad");
            }
        }
    });

    // Horas
    $("#txtConceptosNom_IntOperacionHoras").dxRadioGroup({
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
                    TeclaEnterConceptoNom("txtConceptosNom_IntOperacionHoras");
                }
            });
        }
    });

    // Resta horas bas
    $("#txtConceptosNom_IntRestaHorasBase").dxCheckBox({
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

    // Periodicidad
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'ConceptosNomPeriodicidad',
        Titulo: 'Periodicidad',
        urlapi: '/api/DatosFijos/ConsultarPeriodicidadNew/',
        ValidarVacio: false,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "Codigo",
        Campo_Descripcion: "Descripcion",
        index: 253013500015,
        Nombre_Function: "TeclaEnterConceptosNomPeriodicidad();",
    }).then(function (Datos) {
        $scope.txtConceptosNom_StrPeriodicidad = Datos;
    });

    // Grupo
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'ConceptosNomGrupoLiquidacion',
        Titulo: 'Grupo',
        urlapi: '/api/DatosFijos/ConsultarGrupoLiquidacionNew/',
        ValidarVacio: false,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "Codigo",
        Campo_Descripcion: "Descripcion",
        index: 253013500016,
        Nombre_Function: "TeclaEnterConceptosNomGrupoLiquidacion();",
    }).then(function (Datos) {
        $scope.txtConceptosNom_IntGrupo = Datos;
    });

    // Ausentismo
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'ConceptosNomAusentismo',
        Titulo: 'Ausentismo',
        urlapi: '/api/DatosFijos/ConsultarTipoAusentismoNew/',
        ValidarVacio: false,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "Codigo",
        Campo_Descripcion: "Descripcion",
        index: 253013500017,
        Nombre_Function: "TeclaEnterConceptosNomAusentismo();",
    }).then(function (Datos) {
        $scope.txtConceptosNom_IntTipoAusentismo = Datos;
    });

    // 
    $("#txtConceptosNom_IntPorcentajeBase").dxNumberBox({
        format: "#0.## %",
        accessKey: "txtConceptosNom_IntPorcentajeBase",
        tabIndex: 253013500018,
        onValueChanged: function (data) {
            Datos_IntPorcentajeBase = data.value;
        }, onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                TeclaEnterConceptoNom("txtConceptosNom_IntPorcentajeBase");
            }
        }
    });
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

            case "txtConceptosNom_StrIdConcepto":
                setTimeout(function () { $('input[accesskey="txtConceptosNom_StrDescripcion"]').focus(); }, intervalo_cambio);
                break;

            case "txtConceptosNom_StrDescripcion":
                setTimeout(function () { $('#txt_lista_ConceptoNomDIAN').focus(); }, intervalo_cambio);
                break;

            case "txt_lista_ConceptoNomDIAN":
                setTimeout(function () { $('#txt_filtro_ConceptosNomTipoLiquida').focus(); }, intervalo_cambio);
                break;

            case "txt_filtro_ConceptosNomTipoLiquida":
                setTimeout(function () { $('#txt_filtro_ConceptosNomTipoConcepto').focus(); }, intervalo_cambio);
                break;

            case "txt_filtro_ConceptosNomTipoConcepto":

                switch (txt_hgi_ConceptosNomTipoLiquida) {
                    case "3": case "4": case "7":
                        {
                            setTimeout(function () { $('input[accesskey="txtConceptosNom_IntRecargo"]').focus(); }, intervalo_cambio);
                            break;
                        }
                    case "10":
                        {
                            setTimeout(function () { $('input[accesskey="txtConceptosNom_IntValor"]').focus(); }, intervalo_cambio);
                            break;
                        }
                    default:
                        {
                            setTimeout(function () { $('input[accesskey="txtConceptosNom_IntPeriodicidad"]').focus(); }, intervalo_cambio);
                            break;
                        }
                }
                break;

            case "txtConceptosNom_IntRecargo":
                setTimeout(function () { $('input[accesskey="txtConceptosNom_IntPeriodicidad"]').focus(); }, intervalo_cambio);
                break;

            case "txtConceptosNom_IntValor":
                setTimeout(function () { $('input[accesskey="txtConceptosNom_IntBase"]').focus(); }, intervalo_cambio);
                break;

            case "txtConceptosNom_IntBase":
                setTimeout(function () { $('input[accesskey="txtConceptosNom_IntPeriodicidad"]').focus(); }, intervalo_cambio);
                break;

            case "txtConceptosNom_IntPeriodicidad":
                setTimeout(function () { $('#txtConceptosNom_IntEstado').focus(); }, intervalo_cambio);
                break;

            case "txtConceptosNom_IntEstado":
                switch (txt_hgi_ConceptosNomTipoLiquida) {
                    case "7":
                        {
                            setTimeout(function () { $('#txt_filtro_ConceptosNomValorBase').focus(); }, intervalo_cambio);
                            break;
                        }
                    default:
                        {
                            setTimeout(function () { $('input[accesskey="txtConceptosNom_IntPrioridad"]').focus(); }, intervalo_cambio);
                            break;
                        }

                }
                break;

            case "txt_filtro_ConceptosNomValorBase":
                switch (txt_hgi_ConceptosNomTipoLiquida) {
                    case "7":
                        {
                            setTimeout(function () { $('input[accesskey="txtConceptosNom_IntPrioridad"]').focus(); }, intervalo_cambio);
                            break;
                        }
                }
                break;

            case "txtConceptosNom_IntPrioridad":
                setTimeout(function () { $('#txtConceptosNom_IntOperacionHoras').focus(); }, intervalo_cambio);
                break;

            case "txtConceptosNom_IntOperacionHoras":
                setTimeout(function () { $('#txtConceptosNom_IntRestaHorasBase').focus(); }, intervalo_cambio);
                break;

            case "txtConceptosNom_IntRestaHorasBase":
                setTimeout(function () { $('#txt_lista_ConceptosNomPeriodicidad').focus(); }, intervalo_cambio);
                break;

            case "txt_lista_ConceptosNomPeriodicidad":
                setTimeout(function () { $('#txt_filtro_ConceptosNomGrupoLiquidacion').focus(); }, intervalo_cambio);
                break;

            case "txt_filtro_ConceptosNomGrupoLiquidacion":
                setTimeout(function () { $('#txt_filtro_ConceptosNomAusentismo').focus(); }, intervalo_cambio);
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
                            CambiarTabConceptos("BaseAcumulados");
                            setTimeout(function () { $('#txtConceptosNom_IntOperacion').focus(); }, intervalo_cambio);
                            break;
                        }
                }
                break;

            case "txtConceptosNom_IntPorcentajeBase":
                switch (txt_hgi_ConceptosNomTipoLiquida) {
                    case "3": case "10":
                        {
                            $("#gridConceptosNom_Origen").dxDataGrid("instance").focus();
                            break;
                        }
                }
                break;

            case "txtConceptosNom_IntOperacion":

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

            SrvConceptosNom.Guardar(ObjConceptoNom).then(function (data) {

                NuevoConceptoNom = $rootScope.convertir_ConceptoNom_a_formulario(data.Datos);

                CodigoConceptoNomGlobal = data.Datos.StrIdConcepto;
                $rootScope.CargarConceptoNom(NuevoConceptoNom);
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

                ObtenerNoLiquidablesConceptoNom();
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
        ObtenerNoLiquidablesConceptoNom();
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

    $rootScope.editarConceptoNom = function (data) {
        CodigoConceptoNomGlobal = data.StrIdConcepto;
        Proceso = "Editar";

        $("#Tab_ConceptosNom_NoLiquidables").show();

        $("#GridConceptosNom_NoLiquidables").dxDataGrid({ visible: true });

        ObtenerNoLiquidables(data.StrIdConcepto);

        //CAMPOS PESTAÑA GENERAL
        $("#txtConceptosNom_StrIdConcepto").dxTextBox({ value: data.StrIdConcepto, disabled: true });
        $("#txtConceptosNom_StrDescripcion").dxTextBox({ value: data.StrDescripcion });
        Set_ConceptosNomTipoLiquida(data.IntFormaLiquida == "" || data.IntFormaLiquida == undefined ? "" : data.IntFormaLiquida.toString());
        $("#txtConceptosNom_IntRecargo").dxNumberBox({ value: data.IntRecargo });
        $("#txtConceptosNom_IntValor").dxNumberBox({ value: data.IntValor });
        $("#txtConceptosNom_IntBase").dxNumberBox({ value: data.IntBase });
        Set_ConceptosNomTipoConcepto(data.IntTipoConcepto == "" || data.IntTipoConcepto == undefined ? "" : data.IntTipoConcepto.toString());
        Set_ConceptoNomDIAN(data.StrCodigoDian);
        $("#txtConceptosNom_IntPeriodicidad").dxNumberBox({ value: data.IntPeriodicidad });
        $("#txtConceptosNom_IntEstado").dxCheckBox({ value: data.IntEstado });
        $("#txtConceptosNom_IntPrioridad").dxNumberBox({ value: data.IntPrioridad });
        $("#txtConceptosNom_IntOperacionHoras").dxRadioGroup({ value: data.IntOperacionHoras });
        Set_ConceptosNomValorBase(data.IntValorBase);
        Set_ConceptosNomPeriodicidad(data.StrPeriodicidad == "" || data.StrPeriodicidad == undefined ? "" : data.StrPeriodicidad.toString());
        Set_ConceptosNomGrupoLiquidacion(data.IntGrupo == "" || data.IntGrupo == undefined ? "" : data.IntGrupo.toString());
        Set_ConceptosNomAusentismo(data.IntTipoAusentismo);
        $("#txtConceptosNom_IntPorcentajeBase").dxNumberBox({ value: data.IntPorcentajeBase });
        $("#txtConceptosNom_IntRestaHorasBase").dxCheckBox({ value: data.IntRestaHorasBase });

        //CAMPOS PESTAÑA BASE ACUMULADOS
        $("#txtConceptosNom_IntOperacion").dxRadioGroup({ value: data.IntOperacion });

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

    ObtenerNoLiquidablesConceptoNom = function () {

        //CAMPOS PESTAÑA GENERAL
        $("#txtConceptosNom_StrIdConcepto").dxTextBox({ value: "", disabled: false });
        $("#txtConceptosNom_StrDescripcion").dxTextBox({ value: "" });
        Set_ConceptoNomDIAN("");
        Set_ConceptosNomTipoLiquida("");
        $("#txtConceptosNom_IntRecargo").dxNumberBox({ value: 0 });
        $("#txtConceptosNom_IntValor").dxNumberBox({ value: 0 });
        $("#txtConceptosNom_IntBase").dxNumberBox({ value: 0 });
        Set_ConceptosNomTipoConcepto("1");
        $("#txtConceptosNom_IntPeriodicidad").dxNumberBox({ value: 0 });
        $("#txtConceptosNom_IntEstado").dxCheckBox({ value: true });
        $("#txtConceptosNom_IntPrioridad").dxNumberBox({ value: 0 });
        $("#txtConceptosNom_IntOperacionHoras").dxRadioGroup({ value: null });
        Set_ConceptosNomValorBase("");
        Set_ConceptosNomPeriodicidad("");
        Set_ConceptosNomGrupoLiquidacion("");
        Set_ConceptosNomAusentismo("");
        $("#txtConceptosNom_IntPorcentajeBase").dxNumberBox({ value: 0 });
        $("#txtConceptosNom_IntRestaHorasBase").dxCheckBox({ value: false });

        //CAMPOS PESTAÑA BASE ACUMULADOS
        $("#txtConceptosNom_IntOperacion").dxRadioGroup({ value: 0 });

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
            StrCodigoDian: txt_hgi_ConceptoNomDIAN,
            IntFormaLiquida: txt_hgi_ConceptosNomTipoLiquida,
            IntTipoConcepto: txt_hgi_ConceptosNomTipoConcepto,
            IntEstado: Datos_IntEstado,
            IntPeriodicidad: Datos_IntPeriodicidad,
            IntPrioridad: Datos_IntPrioridad,
            IntOperacionHoras: Datos_IntOperacionHoras,
            StrPeriodicidad: txt_hgi_ConceptosNomPeriodicidad,
            IntGrupo: txt_hgi_ConceptosNomGrupoLiquidacion,
            IntTipoAusentismo: txt_hgi_ConceptosNomAusentismo,
            IntRestaHorasBase: Datos_IntRestaHorasBase,
            IntValor: Datos_IntValor,
            IntBase: Datos_IntBase,
            IntPorcentajeBase: Datos_IntPorcentajeBase,
            IntRecargo: Datos_IntRecargo,
            IntValorBase: txt_hgi_ConceptosNomValorBase,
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

    ////Tecla enter tipo concepto
    //$scope.TeclaEnterConceptosNomTipoConceptoCtrl = function (tipo) {
    //    //SrvConceptosNomDIAN.ObtenerSinPermiso(tipo).then(function (response) {
    //        //Actualiza_Maestro_ConceptoNomDIAN(response);

    //        if (Proceso == "Editar") {
    //            Set_ConceptoNomDIAN(CodigoConceptoNomDIAN == "" || CodigoConceptoNomDIAN == undefined ? "" : CodigoConceptoNomDIAN.toString());
    //        }

    //        if (txt_hgi_ConceptoNomDIAN != "") {
    //            TeclaEnterConceptoNom("txt_filtro_ConceptosNomTipoConcepto");
    //        }
    //    //});
    //}

    //Tecla enter Tipo Liquidación
    $scope.TeclaEnterConceptosNomTipoLiquidaCtrl = function (tipo_liquidacion) {
        if (tipo_liquidacion != "") {
            HabilitarCampos(tipo_liquidacion);
        }
    }

    //Tecla enter Valor Base
    $scope.TeclaEnterConceptosNomValorBaseCtrl = function () {
        TeclaEnterConceptoNom("txt_filtro_ConceptosNomValorBase");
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

    function ObtenerNoLiquidables(codigo) {
        NoLiquidables_Storage = [];

        SrvNoLiquidables.ObtenerPorCodigo(codigo).then(function (response) {
            $("#GridConceptosNom_NoLiquidables").dxDataGrid({
                dataSource: response,
                editing: {
                    mode: "row",
                    allowUpdating: true,
                    allowAdding: true,
                    allowDeleting: true,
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

/**
 * Funciones para configurar listas campo Conceptos DIAN
 */
// Tipo de concepto
function Set_ConceptosNomTipoConcepto(IntTipoConcepto) {
    $('#txt_lista_ConceptosNomTipoConcepto').dxLookup({ value: IntTipoConcepto });
}