
//Controlador Dispersión de Fondos
app.controller('DispersionFondosAdController', function DispersionFondosAdController($scope, $rootScope, $location, SrvDispersionFondos, SrvComboTabla, SrvListaGenerica) {

    // Inicializar variables globables
    let txt_hgi_DispersionFondoAd_Banco,
		txt_hgi_DispersionFondoAd_Transaccion,
		Datos_DispersionFondoAd_MatricularCuentas = 0,
		Datos_DispersionFondoAd_EditarArchivo = 0,
		Datos_DispersionFondoAd_FechaAplica = new Date(),
		Datos_DispersionFondoAd_FechaElaboracion = new Date(),
		Datos_DispersionFondoAd_FechaInicial = new Date(),
		Datos_DispersionFondoAd_FechaFinal = new Date(),
		Datos_DispersionFondoAd_DocInicial = 0,
		Datos_DispersionFondoAd_DocFinal = 0,
		lista_registros_dispersionAd = [];

    var ValidarDispersionFondosAd = "ValidarDispersionFondosAd";
    $("#summary_DispersionFondosAd").dxValidationSummary({
        validationGroup: ValidarDispersionFondosAd
    });

    DispersionFondoAd_Storage = [];
    AlmacenDispersionFondoAd = new DevExpress.data.ArrayStore({
        key: "IntId",
        data: DispersionFondoAd_Storage
    });

    //Banco
    CargarListaLookupGen("/api/Bancos/ConsultarNew/?valida_permiso=false", "DispersionFondoAd_Banco", "Bancos", "StrIdBanco", "StrDescripcion", 1, "", "DispersionFondoAd_Banco", "");
    $("#txt_lista_DispersionFondoAd_Banco").dxLookup({
        label: "Banco",
        tabIndex: 1,
        showClearButton: true,
        clearButtonText: 'Limpiar',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_DispersionFondoAd_Banco = e.value;

            //Carga la información disponible actualmente en tabla
            SrvDispersionFondos.ObtenerTablaActual(1, "*", "*").then(function (response) {
                AlmacenDispersionFondoAd = new DevExpress.data.ArrayStore({
                    key: "IntId",
                    data: response,
                });			
                $rootScope.consultarDispersionFondosAd(response);
            });

            $("#txt_lista_DispersionFondoAd_Banco").dxLookup({}).dxValidator({
                validationGroup: ValidarDispersionFondosAd,
                validationRules: [{
                    type: "required",
                    message: "El banco es requerido."
                }]
            });
        },
    }).dxValidator({
        validationGroup: ValidarDispersionFondosAd,
        validationRules: [{
            type: "required",
            message: "El banco es requerido."
        }]
    });

    //Entidad Financiera
    CargarListaLookupGen("/api/EntidadesFinancieras/ConsultarNew?valida_permiso=false", "DispersionFondoAd_Entidad", "Entidades Financieras", "StrIdEntidad", "StrDescripcion", 2, "", "", "Todos");
    $("#txt_lista_DispersionFondoAd_Entidad").dxLookup({
        label: "Entidad",
        showClearButton: true,
        clearButtonText: 'Todos',
    });

    //Tercero
    CargarListaLookupGen("/api/Terceros/Obtener?valida_permiso=false", "DispersionFondoAd_Tercero", "Terceros", "StrIdTercero", "StrNombre", 3, "", "", "Todos");
    $("#txt_lista_DispersionFondoAd_Tercero").dxLookup({
        label: "Tercero",
        showClearButton: true,
        clearButtonText: 'Todos',
    });

    //Sucursal
    CargarListaLookupGen("/api/Sucursales/ObtenerLista?valida_permiso=false", "DispersionFondoAd_Sucursal", "Sucursales", "StrIdSucursal", "StrDescripcion", 4, "", "", "Todos");
    $("#txt_lista_DispersionFondoAd_Sucursal").dxLookup({
        label: "Sucursal",
        showClearButton: true,
        clearButtonText: 'Todos',
    });

    //Centro de costo
    CargarListaLookupGen("/api/CentrosCostos/ObtenerLista?valida_permiso=false", "DispersionFondoAd_cCosto", "Centros de costo", "StrIdCCosto", "StrDescripcion", 5, "", "", "Todos");
    $("#txt_lista_DispersionFondoAd_cCosto").dxLookup({
        label: "Centro de costo",
        showClearButton: true,
        clearButtonText: 'Todos',
    });

    //Subcentro de costo
    CargarListaLookupGen("/api/SubCentrosCostos/ObtenerLista?valida_permiso=false", "DispersionFondoAd_subcCosto", "Subcentros de costo", "StrIdSubCCosto", "StrDescripcion", 6, "", "", "Todos");
    $("#txt_lista_DispersionFondoAd_subcCosto").dxLookup({
        label: "Subcentro de costo",
        showClearButton: true,
        clearButtonText: 'Todos',
    });

    //Transacción
    CargarListaLookupGen("/api/Transacciones/ObtenerLista", "DispersionFondoAd_Transaccion", "Transacciones", "IntIdTransaccion", "StrDescripcion", 7, "", "DispersionFondoAd_Transaccion");
    $("#txt_lista_DispersionFondoAd_Transaccion").dxLookup({
        label: "Transacción",
        tabIndex: 7,
        showClearButton: true,
        clearButtonText: 'Limpiar',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_DispersionFondoAd_Transaccion = e.value;

            if (txt_hgi_DispersionFondoAd_Transaccion != undefined && txt_hgi_DispersionFondoAd_Transaccion != "" && txt_hgi_DispersionFondoAd_Transaccion != null) {

                SrvDispersionFondos.GetPagoDocI(txt_hgi_DispersionFondoAd_Transaccion, FormatoFecha(Datos_DispersionFondoAd_FechaInicial)).then(function (response) {
                    $("#txt_lista_DispersionFondoAd_DocInicial").dxNumberBox({ value: response });
                });

                SrvDispersionFondos.GetPagoDocF(txt_hgi_DispersionFondoAd_Transaccion, FormatoFecha(Datos_DispersionFondoAd_FechaFinal)).then(function (response) {
                    $("#txt_lista_DispersionFondoAd_DocFinal").dxNumberBox({ value: response });
                });

            }
        },
    }).dxValidator({
        validationGroup: ValidarDispersionFondosAd,
        validationRules: [{
            type: "required",
            message: "La Transacción es requerida."
        }]
    });

    //Parámetro 1
    CargarListaLookupGen("api/DocParametro1/ConsultarNew?valida_permiso=false", "DispersionFondoAd_Parametro1", "Doc Parámetro 1", "StrIdCodigo", "StrDescripcion", 8, "", "", "Todos");
    $("#txt_lista_DispersionFondoAd_Parametro1").dxLookup({
        label: "Parámetro 1",
        showClearButton: true,
        clearButtonText: 'Todos',		
    });

    //Fecha Inicial
    $("#txt_lista_DispersionFondoAd_FechaInicial").dxDateBox({
        label: "Fecha Inicial",
        tabIndex: 9,
        type: "date",
        displayFormat: "yyyy-MM-dd",
        value: Datos_DispersionFondoAd_FechaInicial,
        onValueChanged: function (data) {
            Datos_DispersionFondoAd_FechaInicial = FormatoFecha(new Date(data.value));

            if (txt_hgi_DispersionFondoAd_Transaccion != undefined && txt_hgi_DispersionFondoAd_Transaccion != "" && txt_hgi_DispersionFondoAd_Transaccion != null) {
                SrvDispersionFondos.GetPagoDocI(txt_hgi_DispersionFondoAd_Transaccion, Datos_DispersionFondoAd_FechaInicial).then(function (response) {
                    $("#txt_lista_DispersionFondoAd_DocInicial").dxNumberBox({ value: response });
                });
            } else {

                var indexTrx = $("#txt_lista_DispersionFondoAd_Transaccion").dxLookup("instance").option().tabIndex;

                //Enfocar campo Transacción
                indexTrx = indexTrx - 1;
                envia_foco_al_siguiente_campo(indexTrx);

                $("#txt_lista_DispersionFondoAd_Transaccion").dxValidator("instance").validate();
            }

        }
    });

    //Fecha Final
    $("#txt_lista_DispersionFondoAd_FechaFinal").dxDateBox({
        label: "Fecha Final",
        tabIndex: 10,
        type: "date",
        displayFormat: "yyyy-MM-dd",
        value: Datos_DispersionFondoAd_FechaFinal,
        onValueChanged: function (data) {
            Datos_DispersionFondoAd_FechaFinal = FormatoFecha(new Date(data.value));

            if (txt_hgi_DispersionFondoAd_Transaccion != undefined && txt_hgi_DispersionFondoAd_Transaccion != "" && txt_hgi_DispersionFondoAd_Transaccion != null) {
                SrvDispersionFondos.GetPagoDocF(txt_hgi_DispersionFondoAd_Transaccion, Datos_DispersionFondoAd_FechaFinal).then(function (response) {
                    $("#txt_lista_DispersionFondoAd_DocFinal").dxNumberBox({ value: response });
                });
            } else {

                var indexTrx = $("#txt_lista_DispersionFondoAd_Transaccion").dxLookup("instance").option().tabIndex;

                //Enfocar campo Transacción
                indexTrx = indexTrx - 1;
                envia_foco_al_siguiente_campo(indexTrx);

                $("#txt_lista_DispersionFondoAd_Transaccion").dxValidator("instance").validate();
            }

        }
    });

    //Doc Inicial
    $("#txt_lista_DispersionFondoAd_DocInicial").dxNumberBox({
        label: "Doc Inicial",
        min: 0,
        onValueChanged: function (data) {
            Datos_DispersionFondoAd_DocInicial = data.value;
        }
    });

    //Doc Final
    $("#txt_lista_DispersionFondoAd_DocFinal").dxNumberBox({
        label: "Doc Final",
        mi: 0,
        onValueChanged: function (data) {
            Datos_DispersionFondoAd_DocFinal = data.value;
        }
    });

    $('#txt_file_DispersionFondoAd_ArchivoGeneral').dxFileUploader({
        label: "Archivo",
        multiple: false,
        selectButtonText: 'Seleccionar archivo',
        labelText: 'o arrástrelo aquí',
        uploadUrl: sessionStorage.getItem("RutaServicios") + "/api/DispersionFondos/GestionarAnexo?id_registro=-1&origen=1",
        uploadHeaders: { 'Authorization': 'Bearer ' + sessionStorage.getItem("Token") },
        uploadedMessage: "Archivo cargado exitosamente.",
        onUploaded: function (e) {
            SrvDispersionFondos.ObtenerTablaActual(1, "*", "*").then(function (response) {

                AlmacenDispersionFondoAd = new DevExpress.data.ArrayStore({
                    key: "IntId",
                    data: response,
                });
			
                $rootScope.consultarDispersionFondosAd(response);

            });
        },
    });

    //Botón Eliminar items
    $("#BtnEliminarDispersionFondosAd").dxButton({
        icon: "close",
        text: "Eliminar",
        type: 'danger',
        visible: false,
        onClick: function (e) {
            eliminarItemsAd();
        }
    });

    //Botón Consultar
    $("#BtnConsultarDispersionFondosAd").dxButton({
        icon: "search",
        tabIndex: 10,
        text: "Consultar",
        type: 'default',
        validationGroup: ValidarDispersionFondosAd,
        onClick: function (e) {
            //Obtener index campo Banco
            var indexBanco = $("#txt_lista_DispersionFondoAd_Banco").dxLookup("instance").option().tabIndex;

            var result = e.validationGroup.validate();
            if (result.isValid) {
                // Obtener dispersión de fondos
                ObtenerDispersionFondosAd();
            } else {
                // Enfocar campo Banco
                indexBanco = indexBanco - 1;
                envia_foco_al_siguiente_campo(indexBanco);

                //Mostrar mensaje requerido
                DevExpress.ui.notify("Los campos resaltados son obligatorios.", 'error', 3000);
            }
        }
    });

    //Elaboración
    $("#dispersionFondoAd_FechaElaboracion").dxDateBox({
        label: "Elaboración",
        tabIndex: 12,
        type: "date",
        displayFormat: "yyyy-MM-dd",
        value: Datos_DispersionFondoAd_FechaElaboracion,
        onValueChanged: function (data) {
            Datos_DispersionFondoAd_FechaElaboracion = FormatoFecha(new Date(data.value).toISOString());
        }
    });

    //Aplica
    $("#dispersionFondoAd_FechaAplica").dxDateBox({
        label: "Aplica",
        tabIndex: 13,
        type: "date",
        displayFormat: "yyyy-MM-dd",
        value: Datos_DispersionFondoAd_FechaAplica,
        onValueChanged: function (data) {
            Datos_DispersionFondoAd_FechaAplica = FormatoFecha(new Date(data.value).toISOString());
        }
    });

    //Matricular cuentas
    $("#dispersionFondoAd_MatricularCuentas").dxCheckBox({
        tabIndex: 14,
        //value: false,
        text: 'Matricular cuentas',
        onValueChanged: function (data) {
            Datos_DispersionFondoAd_MatricularCuentas = (data.value) ? 1 : 0;
        }
    });

    //Editar archivo
    $("#dispersionFondoAd_EditarArchivo").dxCheckBox({
        tabIndex: 15,
        //value: false,
        text: 'Editar archivo',
        onValueChanged: function (data) {
            Datos_DispersionFondoAd_EditarArchivo = (data.value) ? 1 : 0;
        }
    });

    //Botón Generar plano
    $("#DispersionFondoAd_BtnGenerarPlano").dxButton({
        tabIndex: 16,
        icon: 'save',
        text: "Generar plano",
        type: "default",
        onClick: function (e) {

            AlmacenDispersionFondoAd.load().done(function(data) {
                if (data && data.length > 0) {
                    generarArchivoPlanoDispersionFondoAd();
                } else {
                    DevExpress.ui.notify("No se encontró información para generar el Archivo Plano.", 'error', 3000);
                }
            });
        }
    });

    //Botón Enviar correos
    $("#DispersionFondoAd_BtnEnviarCorreos").dxButton({
        tabIndex: 17,
        icon: 'email',
        text: "Enviar correos",
        type: "normal",
        onClick: function (e) {
            enviarMailsAd();
        }
    });

    //Botón cerrar modal envios
    $("#btnCerrarDispersionFondoAd_EnvioMails").dxButton({
        text: "Aceptar",
        type: "normal",
        onClick: function (e) {
            cerrarModal('ModalDispersionFondoAd_ResumenEnvioMails');
        }
    });	

    //Función para obtener la dispersión de fondo
    function ObtenerDispersionFondosAd() {

        DispersionFondoAd_Storage = [];
		
        // Objeto para consulta de dispersión de fondo
        objConsultarDispersionFondosAd = {
            'Origen': 1,
            'Banco': txt_hgi_DispersionFondoAd_Banco,
            'Entidad': txt_hgi_DispersionFondoAd_Entidad,
            'Tercero': txt_hgi_DispersionFondoAd_Tercero,
            'Sucursal': txt_hgi_DispersionFondoAd_Sucursal,
            'CCosto': txt_hgi_DispersionFondoAd_cCosto,
            'SubCCosto': txt_hgi_DispersionFondoAd_subcCosto,
            'Transaccion': txt_hgi_DispersionFondoAd_Transaccion,
            'PParametro1': txt_hgi_DispersionFondoAd_Parametro1,

            'PintForPago': '*',
            'DatFechaI': FormatoFecha(Datos_DispersionFondoAd_FechaInicial),
            'FechaF': FormatoFecha(Datos_DispersionFondoAd_FechaFinal),
            'PintDoci': Datos_DispersionFondoAd_DocInicial,
            'PintDocf': Datos_DispersionFondoAd_DocFinal,

            'PGeneral': 0,
            'PVacaciones': 0,
            'PRetirados': 0,
            'PStrNomina': '*',
        };

        SrvDispersionFondos.Obtener(objConsultarDispersionFondosAd).then(function (response) {
            $rootScope.consultarDispersionFondosAd(response);
        });
    }

    //Consultar Dispersión de Fondos
    $rootScope.consultarDispersionFondosAd = function (response) {

        AlmacenDispersionFondoAd = new DevExpress.data.ArrayStore({
            key: "IntId",
            data: response,
        });

        //Grid consignación electrónica
        $("#dispersionFondoAd_GridConsignacionElectronica").dxDataGrid({
            dataSource: {
                store: AlmacenDispersionFondoAd,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            key: ["IntId"],
            keyboardNavigation: {
                enterKeyAction: 'startEdit',
                enterKeyDirection: 'row',
                editOnKeyPress: true,
            },
            editing: {
                mode: "row",
                //mode: 'batch',
                allowUpdating: true,
                allowAdding: true,
                allowDeleting: true,
                useIcons: true,
                newRowPosition: 'pageBottom',
                startEditAction: 'dblClick',
                "texts": {
                    addRow: "Agregar fila",
                    cancelAllChanges: "Descartar cambios",
                    cancelRowChanges: "Cancelar",
                    confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
                    deleteRow: "Eliminar",
                    editRow: "Editar",
                    saveAllChanges: "Guardar todos los cambios",
                    saveRowChanges: "Guardar cambios",
                    undeleteRow: "Recuperar",
                    validationCancelChanges: "Cancelar cambios"
                },
            },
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
                allowedPageSizes: [15, 20, 25],
                showInfo: true
            },
            columnChooser: {
                enabled: true,
                mode: "select",
                title: "Selector de columnas"
            },
            onContentReady: function (e) { },
            onFocusedRowChanged: function (e) {
                try {
                    var CodigoDispersionAd = e.row.key;
                } catch (e) {
                    $("#dispersionFondoAd_GridConsignacionElectronica").dxDataGrid("instance").refresh();
                }
            },
            selection: { 
                mode: "multiple" },
            onSelectionChanged: function (selectedItems) {
                lista_registros_dispersionAd = selectedItems.selectedRowKeys;

                if(lista_registros_dispersionAd.length > 0){
                    $("#BtnEliminarDispersionFondosAd").dxButton({
                        visible: true,
                    });
                }else {
                    $("#BtnEliminarDispersionFondosAd").dxButton({
                        visible: false,
                    });
                }
            },
            columns: [
			//Consecutivo
			{
			    caption: "ID",
			    width: 30,
			    visible: true,
			    allowFiltering: false,
			    allowSorting: false,
			    alignment: 'center',
			    cellTemplate: function (container, options) {
			        if (!options.row.isNewRow) {
			            // Obtener consecutivo
			            consecutivoPago = (options.row.loadIndex + 1);

			            // Mostrar consecutivo
			            $('<span>' + (consecutivoPago) + '</span>').appendTo(container);
			        }
			    },
			    allowEditing: false,
			    cssClass: "centrarTextoVerticalmente"
			},
			{
			    dataField: "IntId",
			    caption: "ID",
			    dataType: "int",
			    visible: false,
			    cssClass: "centrarTextoVerticalmente"
			},
			{
			    dataField: "StrUsuario",
			    caption: "Usuario",
			    dataType: "string",
			    visible: false,
			    cssClass: "centrarTextoVerticalmente"
			},
			{
			    dataField: "StrTercero",
			    caption: "Tercero",
			    dataType: "string",
			    cssClass: "centrarTextoVerticalmente"
			},
			{
			    dataField: "StrNombre",
			    caption: "Nombre",
			    dataType: "string",
			    cssClass: "centrarTextoVerticalmente"
			},
			{
			    dataField: "StrEntidad",
			    caption: "Entidad",
			    dataType: "string",
			    placeholder: "Seleccione una entidad",
			    validationRules: [{ type: "required", message: 'Entidad requerida.', }],
			    lookup: {
			        dataSource: DevExpress.data.AspNet.createStore({
			            key: 'StrIdEntidad',
			            loadUrl: sessionStorage.getItem("RutaServicios") + '/api/EntidadesFinancieras/ConsultarNew/?valida_permiso=false',
			            onBeforeSend: function (method, ajaxOptions) {
			                ajaxOptions.data.sort = '[{"selector":' + "'StrDescripcion'" + ',"desc":false}]'
			                ajaxOptions.headers = {
			                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
			                };
			            }
			        }),
			        displayExpr: "StrDescripcion",
			        valueExpr: "StrIdEntidad"
			    },
			    cssClass: "centrarTextoVerticalmente"
			},
			{
			    dataField: "IntTipoCuenta",
			    caption: "Tipo de cuenta",
			    dataType: "string",
			    placeholder: "Seleccione el tipo de cuenta",
			    validationRules: [{ type: "required", message: 'Tipo de cuenta requerido.', }],
			    lookup: {
			        dataSource: lista_tipos_cuenta_ad,
			        displayExpr: "Descripcion",
			        valueExpr: "Codigo"
			    },
			    cssClass: "centrarTextoVerticalmente"
			},
			{
			    dataField: "StrCuenta",
			    caption: "Número de cuenta",
			    dataType: "string",
			    cssClass: "centrarTextoVerticalmente"
			},
			{
			    dataField: "IntValor",
			    caption: "Valor",
			    dataType: "number",
			    format: "#,##0.00",
			    editorOptions: {
			        format: "#,##0.00",
			    },
			    cssClass: "centrarTextoVerticalmente"
			},
			{
			    dataField: "StrDocumento",
			    caption: "Documento",
			    dataType: "string",
			    cssClass: "centrarTextoVerticalmente"
			},
			{
			    dataField: "StrObservaciones",
			    caption: "Observaciones",
			    dataType: "string",
			    cssClass: "centrarTextoVerticalmente"
			},
			{
			    dataField: "StrTransaccion",
			    caption: "Transacción",
			    dataType: "string",
			    visible: false,
			    cssClass: "centrarTextoVerticalmente"
			},
			{
			    dataField: "IntDocumento",
			    caption: "Documento",
			    dataType: "int",
			    visible: false,
			    cssClass: "centrarTextoVerticalmente"
			},
			{
			    dataField: "IdSeguridad",
			    caption: "ID Seguridad",
			    dataType: "int",
			    visible: false,
			    cssClass: "centrarTextoVerticalmente"
			},
			{
			    dataField: "IntEmpresa",
			    caption: "Empresa",
			    dataType: "int",
			    visible: false,
			    cssClass: "centrarTextoVerticalmente"
			},
			{
			    dataField: "IntOrigen",
			    caption: "Origen",
			    dataType: "int",
			    visible: false,
			    cssClass: "centrarTextoVerticalmente"
			},
			{
			    dataField: "StrArchivo",
			    caption: "Archivo",
			    dataType: "string",
			    cssClass: "centrarTextoVerticalmente"
			},
            ],
            summary: {
                recalculateWhileEditing: true,
                totalItems: [
					{
					    column: 'StrCuenta',
					    summaryType: 'count',
					    alignment: 'right',
					    customizeText(data) {
					        return `${data.value}`;
					    },
					},
					{
					    column: 'IntValor',
					    summaryType: 'sum',
					    //valueFormat: 'currency',
					    //displayFormat: "Total: {0}",
					    customizeText(data) {
					        return `${new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP' }).format(data.value)}`;
					    },
					}
                ],
            },
            // Insertar registro
            onRowInserting: function (e) {
                // Objeto con datos registro a insertar
                objPagoNuevo = {
                    //'IntId': e.data.IntId,
                    'StrUsuario': e.data.StrUsuario,
                    "StrTercero": e.data.StrTercero,
                    "StrNombre": e.data.StrNombre,
                    "StrEntidad": e.data.StrEntidad,
                    "IntTipoCuenta": e.data.IntTipoCuenta,
                    "StrCuenta": e.data.StrCuenta,
                    "IntValor": e.data.IntValor,
                    "StrDocumento": e.data.StrDocumento,
                    "StrObservaciones": e.data.StrObservaciones,
                    "StrTransaccion": e.data.StrTransaccion,
                    "IntDocumento": e.data.IntDocumento,
                    "IntEmpresa": e.data.IntEmpresa,
                    'IntOrigen': 1,
                    "StrArchivo": e.data.StrArchivo,
                }

                // Invocar servicio para agregar pago Dispersión de Fondos
                SrvDispersionFondos.Insertar(objPagoNuevo).then(function (respuesta) {
                    // Armar objeto de respuesta
                    var pagoDispersionFondoAgregado = {
                        IntId: respuesta.IntId,
                        StrUsuario: respuesta.StrUsuario,
                        StrTercero: respuesta.StrTercero,
                        StrNombre: respuesta.StrNombre,
                        StrEntidad: respuesta.StrEntidad,
                        IntTipoCuenta: respuesta.IntTipoCuenta,
                        StrCuenta: respuesta.StrCuenta,
                        IntValor: respuesta.IntValor,
                        StrDocumento: respuesta.StrDocumento,
                        StrObservaciones: respuesta.StrObservaciones,
                        StrTransaccion: respuesta.StrTransaccion,
                        IntDocumento: respuesta.IntDocumento,
                        IntEmpresa: respuesta.IntEmpresa,
                        IntOrigen: respuesta.IntOrigen,
                        StrArchivo: respuesta.StrArchivo,
                    }
                });
            },
            // Actualizar registro
            onRowUpdating: function (e) {
                // Objeto con datos registro a actualizar
                objDatosPago = {
                    'StrUsuario': (e.newData.StrUsuario == undefined) ? e.oldData.StrUsuario : e.newData.StrUsuario,
                    "StrTercero": (e.newData.StrTercero == undefined) ? e.oldData.StrTercero : e.newData.StrTercero,
                    "StrNombre": (e.newData.StrNombre == undefined) ? e.oldData.StrNombre : e.newData.StrNombre,
                    "StrEntidad": (e.newData.StrEntidad == undefined) ? e.oldData.StrEntidad : e.newData.StrEntidad,
                    "IntTipoCuenta": (e.newData.IntTipoCuenta == undefined) ? e.oldData.IntTipoCuenta : e.newData.IntTipoCuenta,
                    "StrCuenta": (e.newData.StrCuenta == undefined) ? e.oldData.StrCuenta : e.newData.StrCuenta,
                    "IntValor": (e.newData.IntValor == undefined) ? e.oldData.IntValor : e.newData.IntValor,
                    "StrDocumento": (e.newData.StrDocumento == undefined) ? e.oldData.StrDocumento : e.newData.StrDocumento,
                    "StrObservaciones": (e.newData.StrObservaciones == undefined) ? e.oldData.StrObservaciones : e.newData.StrObservaciones,
                    "StrTransaccion": (e.newData.StrTransaccion == undefined) ? e.oldData.StrTransaccion : e.newData.StrTransaccion,
                    "IntDocumento": (e.newData.IntDocumento == undefined) ? e.oldData.IntDocumento : e.newData.IntDocumento,
                    "IntEmpresa": (e.newData.IntEmpresa == undefined) ? e.oldData.IntEmpresa : e.newData.IntEmpresa,
                    'IntOrigen':1,
                    "StrTransaccion": (e.newData.StrTransaccion == undefined) ? e.oldData.StrTransaccion : e.newData.StrTransaccion,
                    "StrArchivo": (e.newData.StrArchivo == undefined) ? e.oldData.StrArchivo : e.newData.StrArchivo,
                }

                // Obtener ID pago
                let intIdPago = e.key;

                // Invocar servicio para actualizar pago Dispersión de Fondos
                SrvDispersionFondos.Actualizar(intIdPago, objDatosPago).then(function (respuesta) {

                    var pagoDispersionFondoActualizado = {
                        IntId: respuesta.IntId,
                        IntDocumento: respuesta.IntDocumento,
                        IntOrigen: respuesta.IntOrigen,
                        IntTipoCuenta: respuesta.IntTipoCuenta,
                        IntValor: respuesta.IntValor,
                        StrArchivo: respuesta.StrArchivo,
                        StrDocumento: respuesta.StrDocumento,
                        StrEntidad: respuesta.StrEntidad,
                        StrNombre: respuesta.StrNombre,
                        StrObservaciones: respuesta.StrObservaciones,
                        StrTercero: respuesta.StrTercero,
                        StrTransaccion: respuesta.StrTransaccion,
                        StrUsuario: respuesta.StrUsuario,
                    }
                });
            },
            // Eliminar registro
            onRowRemoved: function (e) {
                // Obtener ID pago
                let intIdPago = e.key;

                // Invocar función para eliminar pago Dispersión de Fondos
                SrvDispersionFondos.Eliminar(intIdPago).then(function (respuesta) {
                    AlmacenDispersionFondoAd.push([{
                        type: "remove",
                        key: respuesta.IntId
                    }]);
                })
            },
        });

        $("#dispersionFondoAd_GridConsignacionElectronica").dxDataGrid("instance").refresh();
    }

    //Cargar datos al grid
    $rootScope.cargarDispersionFondosAd = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                DispersionFondoAd_Storage = d;
                AlmacenDispersionFondoAd.push([{ type: "insert", data: DispersionFondoAd_Storage }]);
            });
        }
    }

    //Enfocar registro grid
    function enfocorRegistroGrid(registro) {
        setTimeout(function () {
            $("#dispersionFondoAd_GridConsignacionElectronica").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    function generarArchivoPlanoDispersionFondoAd() {
        // Objeto con datos para el archivo plano
        objDatosArchivoPlano = {
            'Banco': txt_hgi_DispersionFondoAd_Banco,
            'POrigen': 1,
            'PBanco': txt_hgi_DispersionFondoAd_Entidad,
            'PbolMatricula': Datos_DispersionFondoAd_MatricularCuentas,
            'PEditar': Datos_DispersionFondoAd_EditarArchivo,        
            'PArchivo': '',
            'PFechaElab': FormatoFecha(Datos_DispersionFondoAd_FechaElaboracion),
            'PFechaApl': FormatoFecha(Datos_DispersionFondoAd_FechaAplica),
        }

        // Invocar servicio para generar plano para la Dispersión de Fondos
        SrvDispersionFondos.GenerarArchivoPlano(objDatosArchivoPlano).then(function (url_archivo_plano) {
            //window.open(respuesta);

            // Obtener nombre archivo plano
            const [...parts] = url_archivo_plano.split('/');

            // get the filename
            const nombre_archivo_plano = parts.pop();

            descargar_archivo_plano_ad(url_archivo_plano, nombre_archivo_plano);

            DevExpress.ui.notify("Archivo plano generado exitosamente. Si no empieza la descarga automáticamente en unos segundos, haga click aquí para descargarlo manualmente.", 'success', 3000);
        });
    }

    function enviarMailsAd() {
        // Objeto con datos para el archivo plano
        objenviarMailsAd = {
            'POrigen': 1,
            'PBanco': txt_hgi_DispersionFondoAd_Entidad,
            'PbolMatricula': Datos_DispersionFondoAd_MatricularCuentas,
            'PEditar': Datos_DispersionFondoAd_EditarArchivo,        
            'PArchivo': '',
            'PFechaElab': FormatoFecha(Datos_DispersionFondoAd_FechaElaboracion),
            'PFechaApl': FormatoFecha(Datos_DispersionFondoAd_FechaAplica),
        }

        // Invocar servicio para generar plano para la Dispersión de Fondos
        SrvDispersionFondos.EnvioMails(objenviarMailsAd).then(function (response) {
            abrirModal('ModalDispersionFondoAd_ResumenEnvioMails');

            $("#GridDispersionFondoAd_ResumenEnvioMails").dxDataGrid({
                dataSource: {
                    store: response,
                    reshapeOnPush: true,
                    pushAggregationTimeout: 100,
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                key: ["IdSeguridad"],
                paging: {
                    pageSize: 10
                },
                pager: {
                    showPageSizeSelector: true,
                    allowedPageSizes: [15, 20, 25],
                    showInfo: true
                },
                columns: [{
                    caption: "IdSeguridad",
                    dataField: "IdSeguridad",
                    visible:false,
                },
				{
				    caption: "Mail",
				    dataField: "StrMail",
				    dataType: "string",
				},
				{
				    caption: "Asunto",
				    dataField: "StrAsunto",
				    dataType: "string",
				},
				{
				    caption: "Resultado",
				    dataField: "StrResultado",
				    dataType: "string",
				},
				{
				    caption: "Adjunto",
				    dataField: "StrAdjunto",
				    dataType: "string",
				}
                ]
            });
        });
    }

    function eliminarItemsAd(){

        SrvDispersionFondos.EliminarCodigos(lista_registros_dispersionAd).then(function (response) {
            for (var i = 0; i < response.length; i++) {
                AlmacenDispersionFondoAd.push([{
                    type: "remove",
                    key: response[i].IntId
                }]);
            }

            setTimeout(function () {
                $("#dispersionFondoAd_GridConsignacionElectronica").dxDataGrid("instance").refresh();
            }, 100);
        });

    }


});

// Función para descargar archivo plano
const descargar_archivo_plano_ad = (urlArchivo, nombreArchivo) => {

    // Obtener datos archivo por medio de AJAX
    $.ajax({
        url: urlArchivo, success: function (datos_archivo) {

            // Crear elemento enlace
            const link = document.createElement('a');

            // Configurar atributos enlace
            link.setAttribute('href', 'data:text/plain;charset=utf-8,' + encodeURIComponent(datos_archivo));
            link.setAttribute('download', nombreArchivo || 'archivo_plano.txt');
            link.style.display = 'none';

            // Agregar enlace al DOM
            document.body.appendChild(link);

            // Simular click en el enlace
            link.click();

            // Remover enlace
            document.body.removeChild(link);
        }
    });
}

// Lista desplegable Tipos de cuenta.
var lista_tipos_cuenta_ad = [
    { Codigo: 1, Descripcion: 'Corriente', },
    { Codigo: 2, Descripcion: 'Ahorros', },
    { Codigo: 3, Descripcion: 'Virtual', },
];
