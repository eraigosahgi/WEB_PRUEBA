// Inicializar variables globables
let Datos_DispersionFondo_IntGeneral = 0, Datos_DispersionFondo_IntVacaciones = 0, Datos_DispersionFondo_IntRetirados = 0, txt_hgi_DispersionFondo_Banco,
    Datos_DispersionFondo_MatricularCuentas = false, Datos_DispersionFondo_EditarArchivo = false, Datos_DispersionFondo_FechaAplica = new Date(),
    Datos_DispersionFondo_FechaElaboracion = new Date();
dispersionFondo_lista_Entidades = [];

// Controlador Dispersión de Fondos
app.controller('DispersionFondosController', function DispersionFondosController($scope, $rootScope, $location, SrvDispersionFondos, SrvComboTabla, SrvListaGenerica) {

    var ValidarDispersionFondos = "ValidarDispersionFondos";
    $("#summary_DispersionFondos").dxValidationSummary({
        validationGroup: ValidarDispersionFondos
    });

    DispersionFondo_Storage = [];
    AlmacenDispersionFondo = new DevExpress.data.ArrayStore({
        key: "IntId",
        data: DispersionFondo_Storage
    });

    // Banco
    CargarListaLookupGen("/api/Bancos/ConsultarNew/?valida_permiso=false", "DispersionFondo_Banco", "Bancos", "StrIdBanco", "StrDescripcion", 1, "", "DispersionFondo_Banco", "");
    $("#txt_lista_DispersionFondo_Banco").dxLookup({
        tabIndex: 1,
        showClearButton: true,
        clearButtonText: 'Limpiar',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.			
            txt_hgi_DispersionFondo_Banco = e.value;
        },
    }).dxValidator({
        validationGroup: ValidarDispersionFondos,
        validationRules: [{
            type: "required",
            message: "El banco es requerido."
        }]
    });

    // Entidad Financiera
    CargarListaLookupGen("/api/EntidadesFinancieras/ConsultarNew/?valida_permiso=false", "DispersionFondo_Entidad", "Entidades Financieras", "StrIdEntidad", "StrDescripcion", 2, "", "", "TODOS");
    $("#txt_lista_DispersionFondo_Entidad").dxLookup({
        showClearButton: true,
        clearButtonText: 'Limpiar',
        //onValueChanged: function (e) {
        //    // A function that is executed after slecct is changed.
        //    //txt_hgi_DispersionFondo_Banco = e.value;
        //},
    });

    // Empleado
    CargarListaLookupGen("/api/Empleados/ConsultarNew/?valida_permiso=false", "DispersionFondo_Empleado", "Empleados", "StrIdEmpleado", "StrNombre", 3, "", "", "TODOS");
    $("#txt_lista_DispersionFondo_Empleado").dxLookup({
        showClearButton: true,
        clearButtonText: 'Limpiar',
        //onValueChanged: function (e) {
        //    // A function that is executed after slecct is changed.
        //    //txt_hgi_DispersionFondo_Banco = e.value;
        //},
    });

    // Sucursal
    CargarListaLookupGen("/api/Sucursales/ObtenerLista/?valida_permiso=false", "DispersionFondo_Sucursal", "Sucursales", "StrIdSucursal", "StrDescripcion", 4, "", "", "TODOS");
    $("#txt_lista_DispersionFondo_Sucursal").dxLookup({
        showClearButton: true,
        clearButtonText: 'Limpiar',
        //onValueChanged: function (e) {
        //    // A function that is executed after slecct is changed.
        //    //txt_hgi_DispersionFondo_Banco = e.value;
        //},
    });

    // Centro de costo
    CargarListaLookupGen("/api/CentrosCostos/ObtenerLista/?valida_permiso=false", "DispersionFondo_cCosto", "Centros de costo", "StrIdCCosto", "StrDescripcion", 5, "", "", "TODOS");
    $("#txt_lista_DispersionFondo_cCosto").dxLookup({
        showClearButton: true,
        clearButtonText: 'Limpiar',
        //onValueChanged: function (e) {
        //    // A function that is executed after slecct is changed.
        //    //txt_hgi_DispersionFondo_Banco = e.value;
        //},
    });

    // Subcentro de costo
    CargarListaLookupGen("/api/SubCentrosCostos/ObtenerLista/?valida_permiso=false", "DispersionFondo_subcCosto", "Subcentros de costo", "StrIdSubCCosto", "StrDescripcion", 6, "", "", "TODOS");
    $("#txt_lista_DispersionFondo_subcCosto").dxLookup({
        showClearButton: true,
        clearButtonText: 'Limpiar',
        //onValueChanged: function (e) {
        //    // A function that is executed after slecct is changed.
        //    //txt_hgi_DispersionFondo_Banco = e.value;
        //},
    });

    // General
    $("#dispersionFondo_General").dxCheckBox({
        tabIndex: 7,
        //value: false,
        text: 'General',
        onValueChanged: function (data) {
            Datos_DispersionFondo_IntGeneral = (data.value) ? 1 : 0;
        }
    });

    // Vacaciones
    $("#dispersionFondo_Vacaciones").dxCheckBox({
        tabIndex: 8,
        //value: false,
        text: 'Vacaciones',
        onValueChanged: function (data) {
            Datos_DispersionFondo_IntVacaciones = (data.value) ? 1 : 0;
        }
    });

    // Retirados
    $("#dispersionFondo_Retirados").dxCheckBox({
        tabIndex: 9,
        //value: false,
        text: 'Retirados',
        onValueChanged: function (data) {
            Datos_DispersionFondo_IntRetirados = (data.value) ? 1 : 0;
        }
    });

    // Botón Consultar
    $("#BtnConsultarDispersionFondos").dxButton({
        icon: "search",
        tabIndex: 10,
        text: "Consultar",
        //type: "normal",
        type: 'default',
        validationGroup: ValidarDispersionFondos,
        onClick: function (e) {
            // Obtener index campo Banco
            var indexBanco = $("#txt_lista_DispersionFondo_Banco").dxLookup("instance").option().tabIndex;

            var result = e.validationGroup.validate();
            if (result.isValid) {
                // Obtener dispersión de fondos
                ObtenerDispersionFondos();
            } else {
                // Enfocar campo Banco
                indexBanco = indexBanco - 1;
                envia_foco_al_siguiente_campo(indexBanco);

                //// Mostrar mensaje requerido
                //$('#resumen_validacion_campos_DispersionFondos p').show();

                DevExpress.ui.notify("Los campos resaltados son obligatorios.", 'error', 3000);
            }
        }
    });

    // Grid consignación electrónica
    $("#dispersionFondo_GridConsignacionElectronica").dxDataGrid({
        dataSource: {
            store: AlmacenDispersionFondo,
            reshapeOnPush: true,
            pushAggregationTimeout: 100,
        },
        //"export": {
        //    enabled: true,
        //    fileName: "ConceptosNom",
        //    id: "BtnExportar",
        //    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
        //},
        tabIndex: 11,
        rowAlternationEnabled: true,
        showRowLines: true,
        showColumnLines: true,
        showBorders: true,
        focusedRowEnabled: true,
        //keyExpr: "IntId",
        noDataText: "Sin consignaciones electrónicas",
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
            allowedPageSizes: [10, 15, 20],
            showInfo: true
        },
        columnChooser: {
            enabled: true,
            mode: "select",
            title: "Selector de columnas"
        },
        onContentReady: function (e) { },
        //onToolbarPreparing: function (e) {
        //    var dataGrid = e.component;
        //    e.toolbarOptions.items.unshift(
        //	    //{
        //	    //    location: 'after',
        //	    //    widget: 'dxButton',
        //	    //    options:
        //		//	    {
        //		//	        icon: 'sortup',
        //		//	        text: 'Cargar',
        //		//	        onClick: function () {
        //		//	            SrvConceptosNom.CargarDefecto().then(function (data) {
        //		//	                Maestro_ConceptosNom_Obtener();
        //		//	            });
        //		//	        }
        //		//	    },
        //	    //},
        //        //{
        //	    //    location: "after",
        //	    //    widget: "dxButton",
        //	    //    options: {
        //	    //        icon: "refresh", elementAttr: { title: "Actualizar" },
        //	    //        onClick: function () {
        //	    //            Maestro_ConceptosNom_Obtener();
        //	    //        }
        //	    //    }
        //	    //},
        //	    //{
        //	    //    location: "after",
        //	    //    widget: "dxButton",
        //	    //    visible: Agregar,
        //	    //    options: {
        //	    //        icon: "add", elementAttr: { title: "Nuevo" },
        //	    //        onClick: function () {
        //	    //            ConceptosNomIrAGestion();
        //	    //            $rootScope.NuevoConceptoNom();
        //	    //        }
        //	    //    }
        //	    //}
        //    )
        //},
        onFocusedRowChanged: function (e) {
            try {
                CodigoConceptoNomGlobal = e.row.key;
            } catch (e) {
                $("#dispersionFondo_GridConsignacionElectronica").dxDataGrid("instance").refresh();
            }
        },
        columns: [
            // Consecutivo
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
                //dataType: "int",
                dataType: "string",
                //width: "10%",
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
    	        //dataType: "int",
    	        placeholder: "Seleccione el tipo de cuenta",
    	        validationRules: [{ type: "required", message: 'Tipo de cuenta requerido.', }],
    	        lookup: {
    	            dataSource: lista_tipos_cuenta,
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
                //format: { 
                //    style: "currency",
                //    currency: "COP",
                //},
                editorOptions: {
                    format: "#,##0.00",
                },
                cssClass: "centrarTextoVerticalmente"
            },
            {
                dataField: "StrDocumento",
                caption: "Documento",
                dataType: "string",
                //visible: false,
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
                'IntOrigen': 2,
                "StrArchivo": e.data.StrArchivo,
            }
            console.log('objDatosPagoInsertar: ', objPagoNuevo);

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

                //enfocorRegistroGrid(respuesta.IntId);
                //$("#dispersionFondo_GridConsignacionElectronica").dxDataGrid("instance").refresh();
                //$("#dispersionFondo_GridConsignacionElectronica").dxDataGrid("instance").focus();

                console.log('pagoDispersionFondoAgregado: ', pagoDispersionFondoAgregado);
            });
        },
        // Actualizar registro
        onRowUpdating: function (e) {
            // Objeto con datos registro a actualizar
            objDatosPago = {
                //'IntId': e.data.IntId,                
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
                'IntOrigen': 2,
                "StrTransaccion": (e.newData.StrTransaccion == undefined) ? e.oldData.StrTransaccion : e.newData.StrTransaccion,
                "StrArchivo": (e.newData.StrArchivo == undefined) ? e.oldData.StrArchivo : e.newData.StrArchivo,
            }
            console.log('objDatosPagoActualizar: ', objDatosPago);

            // Obtener ID pago
            let intIdPago = e.key;

            // Invocar servicio para actualizar pago Dispersión de Fondos
            SrvDispersionFondos.Actualizar(intIdPago, objDatosPago).then(function (respuesta) {
                console.log('respuesta: ', respuesta);

                // 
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

                //enfocorRegistroGrid(respuesta.IntId);

                console.log('pagoDispersionFondoActualizado: ', pagoDispersionFondoActualizado);
            });
        },
        // Eliminar registro
        onRowRemoved: function (e) {
            // Obtener ID pago
            let intIdPago = e.key;

            // Invocar función para eliminar pago Dispersión de Fondos
            SrvDispersionFondos.Eliminar(intIdPago).then(function (respuesta) {
                AlmacenDispersionFondo.push([{
                    type: "remove",
                    key: respuesta.IdSeguridad
                }]);

                //LoadSwalBasic('success', 'Notificación', 'Registro eliminado correctamente.', 'btn btn-success', 'Aceptar');
                //$("#gridEmpleados").dxDataGrid("instance").refresh();
            })
        },
        //// Botón Actualizar
        //onToolbarPreparing: function (e) {
        //    var dataGrid = e.component;
        //    e.toolbarOptions.items.unshift({
        //        location: "after",
        //        widget: "dxButton",
        //        options: {
        //            icon: "refresh", elementAttr: { title: "Actualizar" },
        //            onClick: function () {
        //                ObtenerContratos(Datos_Empleado_Codigo);
        //            }
        //        }
        //    })
        //},
    });

    // Elaboración
    $("#dispersionFondo_FechaElaboracion").dxDateBox({
        tabIndex: 12,
        type: "date",
        displayFormat: "yyyy-MM-dd",
        value: Datos_DispersionFondo_FechaElaboracion,
        onValueChanged: function (data) {
            Datos_DispersionFondo_FechaElaboracion = new Date(data.value).toISOString();
        }
    });

    // Aplica
    $("#dispersionFondo_FechaAplica").dxDateBox({
        tabIndex: 13,
        type: "date",
        displayFormat: "yyyy-MM-dd",
        value: Datos_DispersionFondo_FechaAplica,
        onValueChanged: function (data) {
            Datos_DispersionFondo_FechaAplica = new Date(data.value).toISOString();
        }
    });

    // Matricular cuentas
    $("#dispersionFondo_MatricularCuentas").dxCheckBox({
        tabIndex: 14,
        //value: false,
        text: 'Matricular cuentas',
        onValueChanged: function (data) {
            Datos_DispersionFondo_MatricularCuentas = (data.value) ? 1 : 0;
        }
    });

    // Editar archivo
    $("#dispersionFondo_EditarArchivo").dxCheckBox({
        tabIndex: 15,
        //value: false,
        text: 'Editar archivo',
        onValueChanged: function (data) {
            Datos_DispersionFondo_EditarArchivo = (data.value) ? 1 : 0;
        }
    });

    // Botón Generar plano
    $("#DispersionFondo_BtnGenerarPlano").dxButton({
        tabIndex: 16,
        icon: 'save',
        text: "Generar plano",
        type: "default",
        onClick: function (e) {
            // Ejecutar función para generar el archivo plano
            generarArchivoPlanoDispersionFondo();
        }
    });

    // Botón Enviar correos
    $("#DispersionFondo_BtnEnviarCorreos").dxButton({
        tabIndex: 17,
        icon: 'email',
        text: "Enviar correos",
        type: "normal",
        //validationGroup: GrupoValidarEmpleadoGestion,
        onClick: function (e) {
            //var result = e.validationGroup.validate();
            //if (result.isValid) {
            //    GuardarEmpleado();
            //}
            console.log('Enviar correos');
        }
    });

    // Función para obtener la dispersión de fondo
    function ObtenerDispersionFondos() {

        DispersionFondo_Storage = [];
        AlmacenDispersionFondo = new DevExpress.data.ArrayStore({
            key: "IntId",
            data: DispersionFondo_Storage
        });

        // Objeto para consulta de dispersión de fondo
        objConsultarDispersionFondos = {
            'Origen': 2,
            'Banco': txt_hgi_DispersionFondo_Banco,
            'Entidad': txt_hgi_DispersionFondo_Entidad,
            'Tercero': txt_hgi_DispersionFondo_Empleado,
            'Sucursal': txt_hgi_DispersionFondo_Sucursal,
            'CCosto': txt_hgi_DispersionFondo_cCosto,
            'SubCCosto': txt_hgi_DispersionFondo_subcCosto,
            'Transaccion': '',

            'PintForPago': '*',
            'DatFechaI': '',
            'FechaF': '',
            'PintDoci': '*',
            'PintDocf': '*',

            'PGeneral': Datos_DispersionFondo_IntGeneral,
            'PVacaciones': Datos_DispersionFondo_IntVacaciones,
            'PRetirados': Datos_DispersionFondo_IntRetirados,

            'PStrNomina': '*',
            'PParametro1': '*'
        };

        SrvDispersionFondos.Obtener(objConsultarDispersionFondos).then(function (response) {
            $rootScope.consultarDispersionFondos(response);
        });
    }

    // Consultar Dispersión de Fondos
    $rootScope.consultarDispersionFondos = function (consignacionesElectronicas) {        

        $rootScope.cargarDispersionFondos(consignacionesElectronicas);
        $("#dispersionFondo_GridConsignacionElectronica").dxDataGrid({
            dataSource: {
                store: AlmacenDispersionFondo,
                reshapeOnPush: true
            }
        });

        $("#dispersionFondo_GridConsignacionElectronica").dxDataGrid("instance").refresh();

        //// Obtener y guardar lista Entidades
        /* ////let dataSource_DispersionFondo_Entidad = $("#txt_lista_DispersionFondo_Entidad").data("dxLookup");
        //const dataSource_DispersionFondo_Entidad = $("#txt_lista_DispersionFondo_Entidad").dxLookup("getDataSource");
        //dataSource_DispersionFondo_Entidad.load();

        //let dispersionFondo_lista_Entidades = dataSource_DispersionFondo_Entidad.items();
        //console.log('dispersionFondo_lista_Entidades: ', dispersionFondo_lista_Entidades);

        //$("#dispersionFondo_GridConsignacionElectronica").dxDataGrid('instance').columnOption('StrEntidad', 'lookup.dataSource', dispersionFondo_lista_Entidades);

        //$("#StrEntidad").dxLookup({
        //    dataSource: new DevExpress.data.ArrayStore({
        //        data: dispersionFondo_lista_Entidades,
        //        onLoaded: function () {
        //            // Event handling commands go here
        //            console.log('onLoaded...');
        //        }
        //    }),
        //    displayExpr: "StrDescripcion",
        //    valueExpr: "StrIdEntidad"
        //});
        */
    }

    // Cargar datos al grid
    $rootScope.cargarDispersionFondos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                DispersionFondo_Storage = d;
                AlmacenDispersionFondo.push([{ type: "insert", data: DispersionFondo_Storage }]);
            });
        }
    }

    // Enfocar registro grid
    function enfocorRegistroGrid(registro) {
        setTimeout(function () {
            $("#dispersionFondo_GridConsignacionElectronica").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    ////Boton actualizar
    //$("#BtnActualizarEmpleado").dxButton({
    //    icon: "refresh", elementAttr: { title: "Actualizar" },
    //    onClick: function (e) {
    //        ObtenerEmpleados();
    //    }
    //});

    function generarArchivoPlanoDispersionFondo() {
        // Objeto con datos para el archivo plano
        objDatosArchivoPlano = {
            'Banco': txt_hgi_DispersionFondo_Banco,
            'POrigen': 2,
            'PBanco': txt_hgi_DispersionFondo_Entidad,
            'PbolMatricula': Datos_DispersionFondo_MatricularCuentas,
            'PEditar': Datos_DispersionFondo_EditarArchivo,        
            'PArchivo': '',
            'PFechaElab': Datos_DispersionFondo_FechaElaboracion,
            'PFechaApl': Datos_DispersionFondo_FechaAplica,
        }

        // Invocar servicio para generar plano para la Dispersión de Fondos
        SrvDispersionFondos.GenerarArchivoPlano(objDatosArchivoPlano).then(function (url_archivo_plano) {
            //window.open(respuesta);

            // Obtener nombre archivo plano
            const [...parts] = url_archivo_plano.split('/');

            // get the filename
            const nombre_archivo_plano = parts.pop();

            descargar_archivo_plano(url_archivo_plano, nombre_archivo_plano);

            DevExpress.ui.notify("Archivo plano generado exitosamente. Si no empieza la descarga automáticamente en unos segundos, haga click aquí para descargarlo manualmente.", 'success', 3000);
        });
    }
});

// Función para descargar archivo plano
const descargar_archivo_plano = (urlArchivo, nombreArchivo) => {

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
var lista_tipos_cuenta = [
    { Codigo: 1, Descripcion: 'Ahorros', },
    { Codigo: 0, Descripcion: 'Corriente', },
    { Codigo: 2, Descripcion: 'Virtual', },
];

//[Description("Corriente")]
//Corriente = 0,

//[Description("Ahorros")]
//Ahorros = 1,

//[Description("Virtual")]
//Virtual = 2,
