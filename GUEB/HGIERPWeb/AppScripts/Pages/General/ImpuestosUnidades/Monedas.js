
//DevExpress.localization.locale(navigator.language);

var Monedas = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoMonedaGlobal;

Monedas_Storage = [];
AlmacenMonedas = new DevExpress.data.ArrayStore({
    key: "StrIdMoneda",
    data: Monedas_Storage
});

CambiosMoneda_Storage = [];
AlmacenCambiosMoneda = new DevExpress.data.ArrayStore({
    key: "DatFecha",
    data: CambiosMoneda_Storage
});

var CambioMonedas_NuevaMoneda = {
    "StrMoneda": "0",
    "DatFecha": "",
    "IntCambio": ""
}

var CambioMoneda_Indice = 100;
app.controller('ConsultaMonedasController', function ConsultaMonedasController($scope, $rootScope, $location, SrvComboTabla, SrvMonedas) {

    $rootScope.Maestro_Monedas_Obtener = function () {
        $("#gridMonedas").dxDataGrid({});
        Monedas_Storage = [];
        AlmacenMonedas = new DevExpress.data.ArrayStore({
            key: "StrIdMoneda",
            data: Monedas_Storage,
            onPush: function (changes) {
                $("#gridMonedas").dxDataGrid("instance").refresh();
            },
        });
        SrvMonedas.Obtener().then(function (response) {
            $rootScope.consultarMonedas(response);
        });
    }

    $rootScope.Maestro_Monedas_Obtener();

    $scope.CodigoMoneda;
    //Consultar Monedas
    $rootScope.consultarMonedas = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Monedas = data;
        $rootScope.cargarMonedas(Monedas);
        $("#gridMonedas").dxDataGrid({
            dataSource: {
                store: AlmacenMonedas,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Monedas",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["StrIdMoneda"],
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
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            $rootScope.Maestro_Monedas_Obtener();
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
				            MonedasIrAGestion();
				            $rootScope.nuevaMoneda();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoMonedaGlobal = e.row.key;
                } catch (e) {
                    $("#gridMonedas").dxDataGrid("instance").refresh();
                }
            }, onCellPrepared: function (options) {
                var fieldData = options.value,
					fieldHtml = "";
                try {

                    if (options.column.dataField == "IntCambioMoneda") {
                        if (fieldData != undefined) {
                            var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                            options.cellElement.html(resultado);
                        }
                    }
                } catch (err) {
                }

            },
            columns: [
			{
			    caption: "Gestión",
			    width: "100",
			    cellTemplate: function (container, options) {

			        Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
			        Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";

			        $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                        .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Ver" },
                                    onClick: function () {
                                        MonedasIrAGestion();
                                        $rootScope.editarMoneda(options.data, true);
                                    }
                                }).removeClass("dx-button dx-button-normal dx-widget")
                        )
                    .append(
                                $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							    elementAttr: { title: "Editar" },
							    onClick: function () {
							        MonedasIrAGestion();

							        $rootScope.editarMoneda(options.data);
							        CambioMonedas_NuevaMoneda.StrMoneda = options.data.StrIdMoneda;
							        AlmacenCambiosMoneda.push([{ type: "insert", data: CambioMonedas_NuevaMoneda }]);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
                                $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
							    elementAttr: { title: "Eliminar" },
							    onClick: function () {
							        //Eliminar
							        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdMoneda + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarMoneda, options.data.StrIdMoneda);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					).append($("")).appendTo(container);
			    }
			},
			{
			    caption: "Moneda",
			    dataField: "StrIdMoneda",
			    dataType: "string"
			}, {
			    caption: "Descripción",
			    dataField: "StrDescripcion",
			    dataType: "string"
			}, {
			    caption: "Código ISO",
			    dataField: "StrCodigoMonedaIso",
			    dataType: "string"
			},
			{
			    caption: "Fecha",
			    dataField: "DatCambioMoneda",
			    dataType: "date",
			    format: "yyyy-MM-dd",
			    visible: false
			},
			{
			    caption: "Valor",
			    dataField: "IntCambioMoneda",
			    visible: false
			}]
        });
    }

    //Eliminar Moneda
    $rootScope.EliminarMoneda = function (codigo) {
        SrvMonedas.Eliminar(codigo).then(function (data) {
            AlmacenMonedas.push([{
                type: "remove",
                key: codigo
            }]);
            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    //Boton actualizar
    $("#BtnActualizarMoneda").dxButton({
        icon: "refresh", elementAttr: { title: "Actualizar" },
        onClick: function (e) {
            Maestro_Monedas_Obtener();
        }
    });

    //Carga los Datos al array
    $rootScope.cargarMonedas = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Monedas_Storage = d;
                AlmacenMonedas.push([{ type: "insert", data: Monedas_Storage }]);
            });
        }
    }

});

//Controlador de gestión
app.controller('GestionMonedasController', function GestionMonedasController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvMonedas) {

    var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
    if (lista_modulos != undefined || lista_modulos != null) {

        for (var i = 0; i < lista_modulos.length; i++) {
            if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                break;
            }
        }
    }

    var Datos_Moneda_StrIdMoneda,
		Datos_Moneda_StrDescripcion,
		Datos_Moneda_StrCodigoMonedaIso,
		Proceso = "Nuevo";

    var ValidarGestionMonedas = "ValidarGestionMonedas";
    $("#summary_monedas").dxValidationSummary(
	{
	    validationGroup: ValidarGestionMonedas
	});

    // Carga la grid del formulario con los detalles del objeto
    function consultarCambioMonedas(parametro_filtro, solo_ver) {

        //AlmacenCambiosMoneda = new DevExpress.data.ArrayStore({
        //	key: "DatFecha",
        //	data: data,
        //	onPush: function (changes) {
        //	    $("#gridMonedaCambio").dxDataGrid("instance").refresh();
        //	},
        //});

        $("#gridMonedaCambio").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/CambioMonedas/ConsultarNew',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/CambioMonedas/Insertar?param_filtro=' + parametro_filtro,
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/CambioMonedas/ActualizarNew',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/CambioMonedas/Eliminar',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.data.filter = "['StrMoneda','" + parametro_filtro + "']"

                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            sorting: {
                mode: 'multiple',
            },
            keyboardNavigation: {
                enterKeyAction: 'startEdit',
                enterKeyDirection: 'row',
                editOnKeyPress: true,
            },
            editing: {
                mode: "row",
                startEditAction: 'dblClick',
                allowUpdating: !solo_ver,
                allowAdding: !solo_ver,
                allowDeleting: !solo_ver,
                useIcons: true,
                newRowPosition: 'last',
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
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IdSeguridad"],
            filterRow: {
                visible: true,
                //applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },

            // Insertar
            onRowInserting: function (e) {
                $("#gridMonedaCambio").dxDataGrid({ focusedRowKey: "" });
                DevExpress.ui.notify("Registro guardado", 'success', 3000);
            },

            //Actualizar
            onRowUpdating: function (e) {
                DevExpress.ui.notify("Registro actualizado", 'success', 3000);
            },

            //Eliminar
            onRowRemoved: function (e) {
                DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
            },

            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            $("#gridMonedaCambio").dxDataGrid("instance").refresh();
                        }
                    }
                })
            },
            columns: [
                {
                    caption: "Fecha",
                    dataField: "DatFecha",
                    dataType: "date",
                    format: "yyyy-MM-dd",
                    validationRules: [{
                        type: 'required',
                        message: 'Este campo es requerido',
                    }],
                },
			    {
			        caption: "Valor",
			        dataField: "IntCambio",
			        dataType: "number",
			        format: {
			            type: "fixedPoint",
			            precision: ptro_gen_porcentaje_decimales,
			        },
			        editorOptions: {
			            format: {
			                type: "fixedPoint",
			                precision: ptro_gen_porcentaje_decimales,
			            }
			        },
			        validationRules: [{
			            type: 'required',
			            message: 'Este campo es requerido',
			        }],
			    }]
        });
    };

    // Código
    $("#txtMoneda_Id").dxTextBox({
        label: "Código",
        tabIndex: 23101450,
        name: "controlCodigo",
        accessKey: "StrIdMoneda",
        onValueChanged: function (data) {
            Datos_Moneda_StrIdMoneda = data.value;

            // Validar campo vacío
            if (Datos_Moneda_StrIdMoneda == '' || Datos_Moneda_StrIdMoneda == null || Datos_Moneda_StrIdMoneda.length > 50) {
                $('#txtMoneda_Id').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionMonedas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Código permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionMonedas,
        validationRules: [{
            type: 'required',
            message: 'Código requerido.'
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Código permite máximo 50 caracteres."
        }]
    });

    // Descripción
    $("#txtMoneda_Descripcion").dxTextBox({
        label: "Descripción",
        tabIndex: 23101451,
        name: "controlDescripcion",
        onValueChanged: function (data) {
            Datos_Moneda_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Moneda_StrDescripcion == '' || Datos_Moneda_StrDescripcion == null || Datos_Moneda_StrDescripcion.length > 50) {
                $('#txtMoneda_Descripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionMonedas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripcion requerida.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Descripción permite máximo 50 caracteres."
                    }
                    ]
                });
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionMonedas,
        validationRules: [{
            type: 'required',
            message: 'Descripcion requerida.'
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Descripción permite máximo 50 caracteres."
        }]
    });

    //Monedas ISO
    CargarListaLookup("/api/FEListasApi/ConsultarListaNew?codigo_lista=7", "txtMoneda_CodigoFE_ISO", "", "CodigoItem", "DescripcionItem", 23101452);
    $("#txtMoneda_CodigoFE_ISO").dxLookup({
        label: "Código ISO",
        tabIndex: 23101452,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            Datos_Moneda_StrCodigoMonedaIso = e.value;

            // Validar campo vacío
            if (Datos_Moneda_StrCodigoMonedaIso == '' || Datos_Moneda_StrCodigoMonedaIso == null) {
                $('#txtMoneda_CodigoFE_ISO').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionMonedas,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Debe seleccionar Codigo ISO'
                        },
                    ]
                });
            }
        },
        onClosed: function (data) {
            var index = $("#txtMoneda_CodigoFE_ISO").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        },
    }).dxValidator({
        validationGroup: ValidarGestionMonedas,
        validationRules: [
            {
                type: 'required',
                message: 'Debe seleccionar Codigo ISO'
            },
        ]
    });

    //Botón guardar
    $("#BtnGuardarMoneda").dxButton({
        tabIndex: 23101453,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionMonedas,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_Moneda_StrIdMoneda == '' || Datos_Moneda_StrIdMoneda == null) {
                $('#txtMoneda_Id').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionMonedas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Código permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Moneda_StrDescripcion == '' || Datos_Moneda_StrDescripcion == null) {
                $('#txtMoneda_Descripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionMonedas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripcion requerida.'
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Descripción permite máximo 50 caracteres."
                    }
                    ]
                });
            }

            // Validar campo vacío
            if (Datos_Moneda_StrCodigoMonedaIso == '' || Datos_Moneda_StrCodigoMonedaIso == null) {
                $('#txtMoneda_CodigoFE_ISO').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionMonedas,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Debe seleccionar Codigo ISO'
                        },
                    ]
                });
            }
            
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarMoneda();
            }
        }

    });

    //Guardar Moneda
    function GuardarMoneda() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjMonedas = ({
                StrIdMoneda: Datos_Moneda_StrIdMoneda,
                StrDescripcion: Datos_Moneda_StrDescripcion,
                StrCodigoMonedaIso: Datos_Moneda_StrCodigoMonedaIso
            });

            var existe_moneda = MaestroExiste(AlmacenMonedas, "StrIdMoneda", "StrDescripcion", Datos_Moneda_StrIdMoneda);

            if (!existe_moneda) {
                SrvMonedas.Guardar(ObjMonedas).then(function (data) {
                    data = data.Datos;
                    var NuevaMoneda = [{
                        StrIdMoneda: data.StrIdMoneda,
                        StrDescripcion: data.StrDescripcion,
                        StrCodigoMonedaIso: data.StrCodigoMonedaIso,
                    }];
                    CodigoMonedaGlobal = data.StrIdMoneda;
                    $rootScope.cargarMonedas(NuevaMoneda);
                    FocoRegistro(data.StrIdMoneda);

                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                    if ($rootScope.Edicion > 1) {
                        $rootScope.editarMoneda(data);
                    } else {
                        MonedasIrAConsulta();
                    }
                }, function (response) {
                    $('#txtStrIdMoneda').focus();
                });
            }
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjMonedas = ({
                StrIdMoneda: Datos_Moneda_StrIdMoneda,
                StrDescripcion: Datos_Moneda_StrDescripcion,
                StrCodigoMonedaIso: Datos_Moneda_StrCodigoMonedaIso
            });

            SrvMonedas.Editar(ObjMonedas, CodigoMonedaGlobal).then(function (data) {
                data = data.Datos;
                var MonedaActualizada = {
                    StrIdMoneda: data.StrIdMoneda,
                    StrDescripcion: data.StrDescripcion,
                    StrCodigoMonedaIso: data.StrCodigoMonedaIso
                };

                //Validamos si cambió la clave primaria del maestro
                if (data.StrIdMoneda != CodigoMonedaGlobal) {

                    //Eliminar
                    AlmacenMonedas.push([{
                        type: "remove",
                        key: CodigoMonedaGlobal
                    }]);
                    //Se carga nuevamente el registro actualizado			
                    $rootScope.cargarMonedas([MonedaActualizada]);
                } else {
                    //Si cambió datos realiza update
                    AlmacenMonedas.push([{
                        type: "update",
                        key: CodigoMonedaGlobal,
                        data: MonedaActualizada
                    }]);
                }
                CodigoMonedaGlobal = data.StrIdMoneda;
                limpiarMoneda();
                FocoRegistro(data.StrIdMoneda);

                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);
                MonedasIrAConsulta();
            }, function (response) {
                $('#txtStrIdMoneda').focus();
            });
        }

    }


    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridMonedas").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }



    //Nuevo
    $rootScope.nuevaMoneda = function () {
        limpiarMoneda();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdMoneda"]').attr('id', 'txtStrIdMoneda');
        setTimeout(function () {
            $('#txtStrIdMoneda').focus();
        }, 500);

        //$("#contenedor_tabs_monedas").hide();

        //$("#tabs_CambioMonedas_Cambio").hide();
        //$("#tabs_CambioMonedas_Cambio").removeClass("active");
    }
    //Editar
    $rootScope.editarMoneda = function (data, solo_ver) {

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        CodigoMonedaGlobal = data.StrIdMoneda;
        $("#txtMoneda_Id").dxTextBox({ value: data.StrIdMoneda, disabled: true });
        $("#txtMoneda_Descripcion").dxTextBox({ value: data.StrDescripcion, disabled: solo_ver });
        $("#txtMoneda_CodigoFE_ISO").dxLookup({ value: data.StrCodigoMonedaIso, disabled: solo_ver });

        Proceso = "Editar";
        $('input[accesskey="StrIdMoneda"]').attr('id', 'txtStrIdMoneda');

        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlDescripcion"]').focus();
        }, 500);

        consultarCambioMonedas(data.StrIdMoneda, solo_ver);

        $("#contenedor_tabs_monedas").show();

        $("#tabs_CambioMonedas_Cambio").click();
        $("#tabs_CambioMonedas_Cambio").show();
        $("#tabs_CambioMonedas_Cambio").addClass("active");

        $("#BtnGuardarMoneda").dxButton({
            visible: !solo_ver
        });
    }

    limpiarMoneda = function () {
        $("#txtMoneda_Id").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtMoneda_Descripcion").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtMoneda_CodigoFE_ISO").dxLookup({ value: "", disabled: false }).dxValidator({ validationRules: [] });

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();

        $("#contenedor_tabs_monedas").hide();


        $("#BtnGuardarMoneda").dxButton({
            visible: true
        });

    }

    $("#BtnCancelarMoneda").dxButton({
        tabIndex: 4,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
        }
    });

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoMonedaGlobal != undefined && CodigoMonedaGlobal != "") {
                AlmacenMonedas.byKey(CodigoMonedaGlobal).done(function (data) {
                    MonedasIrAGestion();

                    $rootScope.editarMoneda(data);
                    //$rootScope.CargarCambiosMoneda(data.CambiosMoneda);
                    CambioMonedas_NuevaMoneda.StrMoneda = data.StrIdMoneda;
                    AlmacenCambiosMoneda.push([{ type: "insert", data: CambioMonedas_NuevaMoneda }]);
                    $("#tabs_CambioMonedas_Cambio").removeClass("active");
                    $("#tabs_CambioMonedas_content_Cambio").removeClass("active");

                    $("#tabs_CambioMonedas_General").addClass("active");
                    $("#tabs_CambioMonedas_content_General").addClass("active");
                    $('#tabs_CambioMonedas_General').click();

                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });

    //Actualiza el cambio de moneda
    function ActualizarDatos(fecha, datos) {

        var detalle = {
            "StrMoneda": datos.StrMoneda,
            "DatFecha": datos.DatFecha,
            "IntCambio": datos.IntCambio
        }

        SrvMonedas.EditarCambioMoneda(fecha, detalle).then(function (data) {
            $rootScope.Maestro_Monedas_Obtener();
            LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
        }, function (response) {
            //Si falla por alguna razón (Duplicado)			
            $rootScope.Maestro_Monedas_Obtener();
            CambioMonedas_NuevaMoneda.StrMoneda = detalle.StrMoneda;
            $("#gridMonedaCambio").dxDataGrid("instance").refresh();
            AlmacenCambiosMoneda.push([{ type: "insert", data: CambioMonedas_NuevaMoneda }]);
        });
    }

    //Guardar un nuevo registro en cambio de moneda
    function InsertarNuevoCambiodeMoneda(datos) {

        var detalle = {
            "StrMoneda": datos.StrMoneda,
            "DatFecha": datos.DatFecha,
            "IntCambio": datos.IntCambio
        }
        var registro_pendiente = datos.DatFecha;
        SrvMonedas.GuardarCambioMoneda(detalle).then(function (data) {
            $("#gridMonedaCambio").dxDataGrid("instance").refresh();
            CambioMonedas_NuevaMoneda.StrMoneda = data.Datos.StrMoneda;
            AlmacenCambiosMoneda.push([{ type: "insert", data: CambioMonedas_NuevaMoneda }]);
            $rootScope.Maestro_Monedas_Obtener();
            LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
        }, function (response) {
            //Si falla por alguna razón (Duplicado)			
            $rootScope.Maestro_Monedas_Obtener();
            $("#gridMonedaCambio").dxDataGrid("instance").refresh();
            CambioMonedas_NuevaMoneda.StrMoneda = detalle.StrMoneda;
            AlmacenCambiosMoneda.push([{ type: "insert", data: CambioMonedas_NuevaMoneda }]);
        });
    }


    function EliminarCambiodeMoneda(datos) {

        SrvMonedas.EliminarCambioMoneda(datos.DatFecha, datos.StrMoneda).then(function (data) {
            AlmacenCambiosMoneda.push([{
                type: "remove",
                key: data.Datos.DatFecha
            }]);
            $rootScope.Maestro_Monedas_Obtener();
        });
    }





});

//Gestionar consulta y edición
function MonedasIrAConsulta() {
    $("#PnlGridMonedas").show();
    $("#PnlGestionMonedas").hide();
}

function MonedasIrAGestion() {
    $("#PnlGridMonedas").hide();
    $("#PnlGestionMonedas").show();
}

function Cambio_Moneda_Pendiente_Por_Actualizar(index) {
    $("#txtCambio_Moneda_Boton_" + index).show();
    $("#txtCambio_Moneda_Boton_" + index).dxButton({ accessKey: "si" });
}

function Cambio_Moneda_actualizado(index) {
    $("#txtCambio_Moneda_Boton_" + index).hide();
    $("#txtCambio_Moneda_Boton_" + index).dxButton({ accessKey: "no" });
}