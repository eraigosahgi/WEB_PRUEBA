var Casos = [];
var CasosTercero = [];
var Casos_PermisosUsuario_Agregar = false;
var Casos_PermisosUsuario_Editar = false;
var Casos_PermisosUsuario_Eliminar = false;
var CodigoCasosGlobal;
var codpermiso_Casos = 27107120;

let txt_hgi_Casos_Tercero,
    txt_hgi_Casos_Referencia,
    txt_hgi_Casos_Tipo,
    txt_hgi_Casos_Solicito,
    txt_hgi_Casos_Observacion;

Casos_Storage = [];
AlmacenCasos = new DevExpress.data.ArrayStore({
    key: "IntIdEvento",
    data: Casos_Storage
});

CasosTercero_Storage = [];
AlmacenCasosTercero = new DevExpress.data.ArrayStore({
    key: "IntIdEvento",
    data: CasosTercero_Storage
});

// Controlador para agregar nuevos casos
app.controller('AgregarCasosController', function AgregarCasosController($scope, $rootScope, $location, SrvListaGenerica, SrvCasos, SrvTerceros) {

    Proceso = "Nuevo";
    nuevoCaso = false;

    var ValidarAgregarCasos = "ValidarAgregarCasos";
    $("#AgregarCasos_ResumenValidacion").dxValidationSummary(
	{
	    validationGroup: ValidarAgregarCasos
	});    

    // Obtener datos del usuario actual
    let usuarioActual = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    // Tercero
    CargarListaLookup("api/Terceros/Obtener?valida_permiso=false", "Casos_Tercero", "Terceros", "StrIdTercero", "StrNombre", codpermiso_Casos);
    const Casos_Tercero = $("#Casos_Tercero").dxLookup({
        tabIndex: codpermiso_Casos + 1,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            txt_hgi_Casos_Tercero = e.value;

            // Validar si el campo está vacío
            if (txt_hgi_Casos_Tercero == undefined || txt_hgi_Casos_Tercero == '') {
                // Agregar validación
                $("#Casos_Tercero").dxLookup({}).dxValidator({
                    validationGroup: ValidarAgregarCasos,
                    validationRules: [{
                        type: "required",
                        message: "El tercero es requerido."
                    }]
                });

                // Limpiar Referencia
                $('#Casos_Referencia').dxLookup({ value: null }).dxValidator({ validationRules: [] });

                if(!nuevoCaso){
                    // Limpiar grid casos tercero
                    $("#gridCasosTercero").dxDataGrid("instance").option("dataSource", null);
                }                

                // Enfocar Tercero
                Casos_Tercero.focus();
            } else {
                // Consultar estado cartera tercero
                SrvTerceros.ValidarEstadoCartera(txt_hgi_Casos_Tercero).then(function (resp) {
                    // Obtener estado cartera
                    let terceroConCarteraVencida = resp;

                    // Si el tercero tiene la cartera vencidad mostrar mensaje
                    if (terceroConCarteraVencida) {
                        LoadSwalBasic('info', 'Notificación', "Tercero con cartera vencida.", 'btn btn-info', 'Aceptar');            

                        return;
                    }
                }, function (resp) {
                    console.log(resp);
                });

                // Obtener tercero
                SrvTerceros.ObtenerIdentificacion(txt_hgi_Casos_Tercero).then(function (resp) {
                    // Obtener teléfono del tercero
                    let telTercero = resp[0].StrTelefono;

                    // Validar si el tercero tiene número de tel
                    if(!telTercero){
                        // Actualizar etiqueta
                        $('#Casos_Tercero').dxLookup({ 
                            fieldTemplate: function (data) {
                                try {
                                    return data['StrNombre'];
                                } catch (e) { }
                            },
                        });

                        return;
                    }

                    // Actualizar etiqueta
                    $('#Casos_Tercero').dxLookup({ 
                        fieldTemplate: function (data) {
                            try {
                                return data['StrNombre'] + " - " + "Tel: " + telTercero;
                            } catch (e) { }
                        },
                    });
                }, function (resp) {
                    console.log(resp);
                });

                // Validar si la Referencia está vacía
                if (txt_hgi_Casos_Referencia != null) {
                    // Consultar lista de contactos del tercero
                    SrvCasos.ContactosReferencia(txt_hgi_Casos_Tercero, txt_hgi_Casos_Referencia).then(function (response) {
                        // Actualizar lista Solicitó
                        Casos_Solicito.option('items', response);
                    });
                }
                
                // Cargar lista de casos del tercero
                Casos_CargarGridCasosTercero(txt_hgi_Casos_Tercero, false);                    

                // Enfocar Referencia
                Casos_Referencia.focus();
            }
        },
    }).dxValidator({
        validationGroup: ValidarAgregarCasos,
        validationRules: [
            {
                type: "required",
                message: "El tercero es requerido."
            },
        ]
    }).dxLookup('instance');

    // Referencia
    CargarListaLookup("api/Referencias/ObtenerListaCasoNuevo?valida_permiso=false", "Casos_Referencia", "Referencias", "StrIdReferencia", "StrDescripcion", codpermiso_Casos);
    const Casos_Referencia = $("#Casos_Referencia").dxLookup({
        tabIndex: codpermiso_Casos + 2,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            txt_hgi_Casos_Referencia = e.value;

            // Validar si el campo está vacío
            if (txt_hgi_Casos_Referencia == undefined || txt_hgi_Casos_Referencia == '') {
                // Agregar validación
                $("#Casos_Referencia").dxLookup({}).dxValidator({
                    validationGroup: ValidarAgregarCasos,
                    validationRules: [{
                        type: "required",
                        message: 'La referencia es requerida.'
                    }]
                });

                // Enfocar Referencia
                Casos_Referencia.focus();
            } else {
                // Validar si el tercero está vacío
                if (txt_hgi_Casos_Tercero == null) {
                    // Enfocar Tercero
                    Casos_Tercero.focus();

                    return;
                }                

                // Consultar lista de contactos del tercero
                SrvCasos.ContactosReferencia(txt_hgi_Casos_Tercero, txt_hgi_Casos_Referencia).then(function (response) {
                    // Actualizar lista Solicitó
                    Casos_Solicito.option('items', response.data);

                    // Si no se obtuvieron contactos, cambiar texto de la lista
                    if(response.data.length == 0){
                        $("#Casos_Solicito").dxSelectBox({ noDataText: 'No se encontrarón contactos para el tercero y la referencia seleccionada.' });
                    }
                });

                // Filtrar datos grid por referencia
                $("#gridCasosTercero").dxDataGrid("instance").columnOption("StrReferencia", "filterValues", [txt_hgi_Casos_Referencia]);

                // Enfocar Tipo
                Casos_Tipo.focus();
            }
        },
    }).dxValidator({
        validationGroup: ValidarAgregarCasos,
        validationRules: [
            {
                type: 'required',
                message: 'La referencia es requerida.'
            },
        ]
    }).dxLookup('instance');

    // Tipo
    CargarListaLookup("api/TiposEvento/ObtenerLista?valida_permiso=false", "Casos_Tipo", "Tipos", "StrIdTipo", "StrDescripcion", codpermiso_Casos);
    const Casos_Tipo = $("#Casos_Tipo").dxLookup({
        tabIndex: codpermiso_Casos + 3,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            txt_hgi_Casos_Tipo = e.value;

            // Validar si el campo está vacío
            if (txt_hgi_Casos_Tipo == undefined || txt_hgi_Casos_Tipo == '') {
                // Agregar validación
                $("#Casos_Tipo").dxLookup({}).dxValidator({
                    validationGroup: ValidarAgregarCasos,
                    validationRules: [{
                        type: "required",
                        message: 'El tipo es requerido.'
                    }]
                });

                // Enfocar Tipo
                Casos_Tipo.focus();
            } else {
                // Filtrar datos grid por tipo de caso
                $("#gridCasosTercero").dxDataGrid("instance").columnOption("StrTipoEvento", "filterValues", [txt_hgi_Casos_Tipo]);

                // Enfocar Solicitó
                Casos_Solicito.focus();
            }
        },
    }).dxValidator({
        validationGroup: ValidarAgregarCasos,
        validationRules: [
            {
                type: 'required',
                message: 'El tipo es requerido.'
            },
        ]
    }).dxLookup('instance');

    // Solicitó
    const Casos_Solicito = $("#Casos_Solicito").dxSelectBox({
        tabIndex: codpermiso_Casos + 4,
        //displayExpr: 'StrNombres',
        displayExpr: function (item) {
            if (!item) {
                return '';
            }

            return `${item.StrNombres} ${item.StrApellidos}`;
        },
        inputAttr: { 'aria-label': 'Contactos' },
        //valueExpr: 'StrTercero',
        valueExpr: function (item) {
            if (!item) {
                return '';
            }

            return `${item.StrNombres} ${item.StrApellidos}`;
        },
        noDataText: 'Para cargar la lista de contactos, seleccione un tercero y la referencia.',
        placeholder: 'Seleccionar contacto',
        searchEnabled: true,
        acceptCustomValue: true,
        onCustomItemCreating(args) {
            // Obtener texto ingresado
            const txtSolicito = args.text;

            // Validar si texto ingresado está vacío
            if(txtSolicito == null || txtSolicito == ""){ return; }

            // Crear objeto del nuevo Contacto
            var ObjNuevoContacto = ({
                StrNombres: '',
                StrApellidos: '',
                StrTercero: '',
            });  

            const { component } = args;
            const currentItems = component.option('items');
            const isItemInDataSource = currentItems.some((item) => item === txtSolicito);
            if (!isItemInDataSource) {
                // Obtener texto ingresado
                let nuevoContacto = txtSolicito.split(' ');

                // Obtener nombre
                let nombreNuevoContacto = nuevoContacto[0];
                
                // Obtener apellidos
                let apellidosNuevoContacto = nuevoContacto[1] ? nuevoContacto[1] : '';

                // Actualizar datos contacto
                ObjNuevoContacto.StrNombres = nombreNuevoContacto;
                ObjNuevoContacto.StrApellidos = apellidosNuevoContacto;
                ObjNuevoContacto.StrTercero = txt_hgi_Casos_Tercero;

                // Agregar contacto a la lista
                currentItems.unshift(ObjNuevoContacto);

                // 
                component.option('items', currentItems);
            }

            // Seleccionar contacto ingresado
            args.customItem = ObjNuevoContacto;
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            txt_hgi_Casos_Solicito = e.value;

            // Validar si el campo está vacío
            if (txt_hgi_Casos_Solicito == undefined || txt_hgi_Casos_Solicito == '') {
                // Enfocar Solicitó
                Casos_Solicito.focus();
            } else {
                //// Filtrar datos grid por tipo de caso
                //$("#gridCasosTercero").dxDataGrid("instance").columnOption("StrTipoEvento", "filterValues", [txt_hgi_Casos_Solicito]);

                // Enfocar Observación
                Casos_Observacion.focus();
            }
        },
    }).dxSelectBox('instance');

    // Observación
    const Casos_Observacion = $("#Casos_Observacion").dxTextArea({
        tabIndex: codpermiso_Casos + 5,
        height: 110,
        inputAttr: { 'aria-label': 'Observaciones' },
        onValueChanged(data) {
            // Obtener valor campo
            txt_hgi_Casos_Observacion = data.value;
        },
    }).dxTextArea('instance');

    // Botón Cerrar
    $("#Casos_BtnCerrar").dxButton({
        tabIndex: '-1',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            // Refrescar cambios grid casos
            $("#gridCasos").dxDataGrid("instance").refresh();            

            // Mostrar lista de casos
            CasosIrAConsulta();
        }
    });

    // Botón Guardar
    $("#Casos_BtnGuardar").dxButton({
        tabIndex: codpermiso_Casos + 6,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarAgregarCasos,
        onClick: function (e) {
            /*
             * Validar campos vacío
             */
            // Tercero
            if (txt_hgi_Casos_Tercero === '' || txt_hgi_Casos_Tercero == null) {
                // Agregar validación
                $("#Casos_Tercero").dxLookup({}).dxValidator({
                    validationGroup: ValidarAgregarCasos,
                    validationRules: [{
                        type: "required",
                        message: "El tercero es requerido."
                    }]
                });
            }
            // Referencia
            if (txt_hgi_Casos_Referencia === '' || txt_hgi_Casos_Referencia == null) {
                // Agregar validación
                $("#Casos_Referencia").dxLookup({}).dxValidator({
                    validationGroup: ValidarAgregarCasos,
                    validationRules: [{
                        type: "required",
                        message: 'La referencia es requerida.'
                    }]
                });
            }
            // Tipo
            if (txt_hgi_Casos_Tipo === '' || txt_hgi_Casos_Tipo == null) {
                // Agregar validación
                $("#Casos_Tipo").dxLookup({}).dxValidator({
                    validationGroup: ValidarAgregarCasos,
                    validationRules: [{
                        type: "required",
                        message: "El tipo es requerido."
                    }]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                Casos_Guardar();
            }
        }
    });

    // Guardar Casos
    function Casos_Guardar() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjCasos = ({
                IntIdEvento: 0,
                IntEmpresa: usuarioActual[0].IntEmpresaAd,
                IntTransaccion: "0",
                IntDocumento: 0,
                DatFecha: null,
                StrTercero: txt_hgi_Casos_Tercero,
                Oportunidad: "0",
                StrSolicito: txt_hgi_Casos_Solicito,
                StrRecibio: usuarioActual[0].StrIdUsuario, // Enviar desde aquí u Ootener usuario actual desde la API
                StrAtendio: usuarioActual[0].StrIdUsuario, // Enviar desde aquí u Ootener usuario actual desde la API
                StrUsuarioAsignado: "",
                StrUsuarioCerro: null,
                DatFechaSol: null,
                StrReferencia: txt_hgi_Casos_Referencia,
                StrTipoEventoI: null, // Para que sirve? Se debe enviar?
                StrDescripcion: txt_hgi_Casos_Observacion,
                StrDiagnostico: "0",
                DatFechaDiagnostico: null,
                DatFechaCerro: null,
                DatFechaUltAct: null,
                DatFechaProy: null,
                DatFecha2: null,
                DatFecha3: null,
                DatFecha4: null,
                StrSolucion: "",
                StrCausa: "0",
                StrArea: "0",
                StrTiempo: null,
                IntValor: 0,
                IntActualizado: 0,
                IntPrioridad: 0,
                StrTipoEvento: txt_hgi_Casos_Tipo,
                IntNivel: 1,
                IntEstado: "0",
                StrVersion: 0,
                IntReqAccion: 0,
                IntAccion: null,
                IntSatisfaccion: 0,
                IntEnvioEmail: 0,
                IntEventoOrigen: 0, // Origen desde donde se generó el caso. Por el momento se enviará quedamo hasta que se valide de donde obtener el valor.
                DatFechaInicio: null,
                StrParametro4: 0,
                IntPorAvance: null,
            });

            SrvCasos.Guardar(ObjCasos).then(function (resp) {
                data = resp.Datos;
                var NuevaEventos = [{
                    IntIdEvento: data.IntIdEvento,
                    IntEmpresa: data.IntEmpresa,
                    IntTransaccion: data.IntTransaccion,
                    IntDocumento: data.IntDocumento,
                    DatFecha: data.DatFecha,
                    StrTercero: data.StrTercero,
                    Oportunidad: data.Oportunidad,
                    StrSolicito: data.StrSolicito,
                    StrRecibio: data.StrRecibio,
                    StrAtendio: data.StrAtendio,
                    StrUsuarioAsignado: data.StrUsuarioAsignado,
                    StrUsuarioCerro: data.StrUsuarioCerro,
                    DatFechaSol: data.DatFechaSol,
                    StrReferencia: data.StrReferencia,
                    StrTipoEventoI: data.StrTipoEventoI,
                    StrDescripcion: data.StrDescripcion,
                    StrDiagnostico: data.StrDiagnostico,
                    DatFechaDiagnostico: data.DatFechaDiagnostico,
                    DatFechaCerro: data.DatFechaCerro,
                    DatFechaUltAct: data.DatFechaUltAct,
                    DatFechaProy: data.DatFechaProy,
                    DatFecha2: data.DatFecha2,
                    DatFecha3: data.DatFecha3,
                    DatFecha4: data.DatFecha4,
                    StrSolucion: data.StrSolucion,
                    StrCausa: data.StrCausa,
                    StrArea: data.StrArea,
                    StrTiempo: data.StrTiempo,
                    IntValor: data.IntValor,
                    IntActualizado: data.IntActualizado,
                    IntPrioridad: data.IntPrioridad,
                    StrTipoEvento: data.StrTipoEvento,
                    IntNivel: data.IntNivel,
                    IntEstado: data.IntEstado,
                    StrVersion: data.StrVersion,
                    IntReqAccion: data.IntReqAccion,
                    IntAccion: data.IntAccion,
                    IntSatisfaccion: data.IntSatisfaccion,
                    IntEnvioEmail: data.IntEnvioEmail,
                    IntEventoOrigen: data.IntEventoOrigen,
                    DatFechaInicio: data.DatFechaInicio,
                    StrParametro4: data.StrParametro4,
                    IntPorAvance: data.IntPorAvance,
                    IdSeguridad: data.IdSeguridad,
                }];

                CodigoCasosGlobal = data.IdSeguridad;

                //CasosIrAConsulta();
                LoadSwalBasic('success', 'Notificación', "Caso #" + data.IntIdEvento + " creado exitosamente.", 'btn btn-success', 'Aceptar');

                nuevoCaso = true;

                // Resetear formulario
                Casos_LimpiarFormularioNuevo();
                
                // Limpiar filtros grid casos terceros
                $("#gridCasosTercero").dxDataGrid("instance").columnOption("StrReferencia", "filterValues", null);
                $("#gridCasosTercero").dxDataGrid("instance").columnOption("StrTipoEvento", "filterValues", null);

                // Agregar registro a la grid
                $rootScope.cargarGridCasosTercero(NuevaEventos);

                // Enfocar registro nuevo
                AgregarCasos_EnfocarRegistro(CodigoCasosGlobal);                
            }, function (response) {
                //$('#Eventos_IdSeguridad').focus();
            });
        }
    }

    // Enfoca registro en la grid casos de tercero
    function AgregarCasos_EnfocarRegistro(registro) {
        setTimeout(function () {
            $("#gridCasosTercero").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //document.addEventListener('keyup', function (evt) {
    //    //Validamos tecla F2 para actualizar
    //    if (evt.key == 'F2' && Casos_PermisosUsuario_Editar == "visibility") {
    //        //Validamos si la clave primaria del maestro esta llena
    //        if (CodigoCasosGlobal != undefined && CodigoCasosGlobal != "") {
    //            AlmacenEventos.byKey(CodigoCasosGlobal).done(function (data) {
    //                EventosIrAGestion();
    //                $rootScope.editarCaso(data);
    //            }).fail(function (error) {
    //                console.log(error);
    //            });
    //        }
    //    }
    //});

    // Resetea el formulario agregar casos
    Casos_LimpiarFormularioNuevo = function () {
        // Limpiar campos
        $('#Casos_Tercero').dxLookup({ value: null }).dxValidator({ validationRules: [] });
        $('#Casos_Referencia').dxLookup({ value: null }).dxValidator({ validationRules: [] });
        $('#Casos_Tipo').dxLookup({ value: null }).dxValidator({ validationRules: [] });
        $("#Casos_Solicito").dxSelectBox({ value: null, items: null, noDataText: 'Para cargar la lista de contactos, seleccione un tercero y la referencia.' });        

        // Limpiar lista de contactos
        $("#Casos_Solicito").dxSelectBox({ dataSource: null });
        $("#Casos_Solicito").dxSelectBox('instance').option('items', null);

        $('#Casos_Observacion').dxTextArea({ value: null });

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    // Nuevo caso
    $rootScope.nuevoCaso = function () {
        // Resetear formulario
        Casos_LimpiarFormularioNuevo();

        // Definir tipo proceso
        Proceso = "Nuevo";

        // Enfocar tercero
        Casos_Tercero.focus();

        // Cargar lista de casos
        Casos_CargarGridCasosTercero(null, true);
    }

    // Carga grid con lista de casos del tercero
    function Casos_CargarGridCasosTercero(codigo_tercero, gridInactiva) {      
        // Limpiar grid
        $("#gridCasosTercero").dxDataGrid({});

        //CasosTercero_Storage = [];
        //AlmacenCasosTercero = new DevExpress.data.ArrayStore({
        //    key: "IdSeguridad",
        //    data: CasosTercero_Storage,
        //    onPush: function (changes) {
        //        $("#gridCasosTercero").dxDataGrid("instance").refresh();
        //    },
        //});

        // Grid casos de tercero
        $("#gridCasosTercero").dxDataGrid({
            disabled: gridInactiva,
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Casos/ConsultarPorTercero?codigo_tercero=' + codigo_tercero,
                //filter("value", ">", 3),
                onBeforeSend: function (method, ajaxOptions) {
                    ajaxOptions.data.sort = "[{ 'selector': 'IntIdEvento', 'desc': true }]";
                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            //"export": {
            //    enabled: true,
            //    fileName: "Casos",
            //    id: "BtnExportar",
            //    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            //},
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            //key: ["IntIdEvento"],
            remoteOperations: {
                paging: true,
                filtering: true,
                sorting: true,
            },
            key: "IdSeguridad",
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
            //onCellPrepared: function (options) {
            //    var fieldData = options.value,
            //        fieldHtml = "";
            //    try {
            //        if (options.column.dataField == "IntValorTope" || options.column.dataField == "IntTopeRetiro") {
            //            if (fieldData != undefined) {
            //                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
            //                options.cellElement.html(resultado);
            //            }
            //        }
            //    } catch (err) {}
            //},
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift(
                    {
                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                Casos_CargarGridCasosTercero(txt_hgi_Casos_Tercero, false);
                            }
                        }
                    }
                )
            },
            //onFocusedRowChanged: function (e) {
            //    try {
            //        CodigoCasosGlobal = e.row.key;
            //    } catch (e) {
            //        $("#gridCasos").dxDataGrid("instance").refresh();
            //    }
            //},
            //selection: {
            //    mode: 'single',
            //},
            //onSelectionChanged(e) {
            //    e.component.collapseAll(-1);
            //    e.component.expandRow(e.currentSelectedRowKeys[0]);
            //},
            //onContentReady(e) {
            //    if (!e.component.getSelectedRowKeys().length) { e.component.selectRowsByIndexes(0); }
            //},
            columns: [
                {
                    caption: 'Caso',
                    dataField: 'IntIdEvento',
                    dataType: 'number',
                    width: 100,
                    minWidth: 20,
                    alignment: 'center',
                },
                {
                    caption: 'Fecha',
                    dataField: 'DatFecha',
                    dataType: 'datetime',
                    format: "yyyy-MM-dd hh:mm a",
                },
                {
                    caption: 'Tipo',
                    dataField: 'StrTipoEvento',
                    dataType: 'string',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdTipo',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/TiposEvento/ObtenerLista?valida_permiso=false`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdTipo',
                        displayExpr: 'StrDescripcion',
                    }
                },
                {
                    caption: 'Referencia',
                    dataField: 'StrReferencia',
                    dataType: 'sttring',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdReferencia',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Referencias/ObtenerLista?valida_permiso=false`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdReferencia',
                        displayExpr: 'StrDescripcion',
                    }
                },
                {
                    caption: 'Estado',
                    dataField: 'IntEstado',
                    dataType: 'string',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IntIdEstado',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Estados/ObtenerLista?valida_permiso=false`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'IntIdEstado',
                        displayExpr: 'StrDescripcion',
                    }
                },
                {
                    caption: 'Usuario',
                    dataField: 'StrSolicito',
                    dataType: 'sttring',
                },
                {
                    caption: 'Detalle',
                    dataField: 'StrDescripcion',
                    dataType: 'sttring',
                },
                //{
                //    caption: 'Tercero',
                //    dataField: 'StrTercero',
                //    dataType: 'string',
                //    lookup: {
                //        dataSource: DevExpress.data.AspNet.createStore({
                //            key: 'StrIdTercero',
                //            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Terceros/Obtener?valida_permiso=false`,
                //            loadParams: { select: "['StrIdTercero', 'StrNombre']" },
                //            onBeforeSend(method, ajaxOptions) {
                //                ajaxOptions.headers = {
                //                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                //                };
                //            },
                //        }),
                //        searchMode: "contains",
                //        searchExpr: ['StrIdTercero', 'StrNombre'],
                //        valueExpr: 'StrIdTercero',
                //        displayExpr: function (item) {
                //            if (!item) {
                //                return '';
                //            }
                //            return `${item.StrIdTercero} - ${item.StrNombre}`;
                //        },
                //    },
                //},
                {
                    caption: 'Recibió',
                    dataField: 'StrRecibio',
                    dataType: 'string',
                    visible: false,
                },                
                {
                    caption: 'Tiempo transcurrido',
                    dataField: 'StrTiempo',
                    visible: false,
                    calculateDisplayValue: function (rowData) {
                        // Obtener fechas del caso
                        let fechaFinCaso = rowData.DatFechaCerro ? rowData.DatFechaCerro : new Date();

                        // Calcular tiempo transcurrido
                        let diffTime = Math.abs(new Date(rowData.DatFecha).valueOf() - new Date(fechaFinCaso).valueOf());
                        let days = diffTime / (24 * 60 * 60 * 1000);
                        let hours = (days % 1) * 24;
                        let minutes = (hours % 1) * 60;
                        let secs = (minutes % 1) * 60;
                        [days, hours, minutes, secs] = [Math.floor(days), Math.floor(hours), Math.floor(minutes), Math.floor(secs)]

                        let totalHoras = diffTime / 3600000;

                        return Math.floor(totalHoras) + ":" + minutes + ":" + secs;
                    }
                },
                {
                    caption: 'Atendió',
                    dataField: 'StrAtendio',
                    dataType: 'string',
                    visible: false,
                },
                {
                    caption: 'Fecha de atención',
                    dataField: 'DatFechaSol',
                    dataType: 'date',
                    visible: false
                },
                {
                    caption: 'Última actualización',
                    dataField: 'DatFechaUltAct',
                    dataType: 'datetime',
                    format: "yyyy-MM-dd hh:mm a",
                    visible: false,
                },
                {
                    caption: 'Fecha proyectada',
                    dataField: 'DatFechaProy',
                    dataType: 'date',
                    format: "yyyy-MM-dd",
                    visible: false
                },
                {
                    caption: 'Segunda fecha proyectada',
                    dataField: 'DatFecha2',
                    dataType: 'date',
                    format: "yyyy-MM-dd",
                    visible: false
                },
                {
                    caption: 'Fecha de cierre',
                    dataField: 'DatFechaCerro',
                    dataType: 'date',
                    format: "yyyy-MM-dd",
                    visible: false
                },
                //{
                //    caption: 'StrSolicito',
                //    dataField: 'StrSolicito'
                //},                              
                //{
                //    caption: 'IntEmpresa',
                //    dataField: 'IntEmpresa'
                //},
                //{
                //    caption: 'IntTransaccion',
                //    dataField: 'IntTransaccion'
                //},
                //{
                //    caption: 'IntDocumento',
                //    dataField: 'IntDocumento'
                //},
                //{
                //    caption: 'Oportunidad',
                //    dataField: 'Oportunidad'
                //},                
                //{
                //    caption: 'StrUsuarioAsignado',
                //    dataField: 'StrUsuarioAsignado'
                //},
                //{
                //    caption: 'StrUsuarioCerro',
                //    dataField: 'StrUsuarioCerro'
                //},
                //{
                //    caption: 'StrReferencia',
                //    dataField: 'StrReferencia'
                //},                
                //{
                //    caption: 'StrDescripcion',
                //    dataField: 'StrDescripcion'
                //},
                //{
                //    caption: 'StrDiagnostico',
                //    dataField: 'StrDiagnostico'
                //},
                //{
                //    caption: 'DatFechaDiagnostico',
                //    dataField: 'DatFechaDiagnostico'
                //},                
                //{
                //    caption: 'DatFecha3',
                //    dataField: 'DatFecha3'
                //},
                //{
                //    caption: 'DatFecha4',
                //    dataField: 'DatFecha4'
                //},
                //{
                //    caption: 'StrSolucion',
                //    dataField: 'StrSolucion'
                //},
                //{
                //    caption: 'StrCausa',
                //    dataField: 'StrCausa'
                //},
                //{
                //    caption: 'StrArea',
                //    dataField: 'StrArea'
                //},
                //{
                //    caption: 'IntValor',
                //    dataField: 'IntValor'
                //},
                //{
                //    caption: 'IntActualizado',
                //    dataField: 'IntActualizado'
                //},                                
                //{
                //    caption: 'StrVersion',
                //    dataField: 'StrVersion'
                //},
                //{
                //    caption: 'IntReqAccion',
                //    dataField: 'IntReqAccion'
                //},
                //{
                //    caption: 'IntAccion',
                //    dataField: 'IntAccion'
                //},
                //{
                //    caption: 'IntSatisfaccion',
                //    dataField: 'IntSatisfaccion'
                //},
                //{
                //    caption: 'IntEnvioEmail',
                //    dataField: 'IntEnvioEmail'
                //},
                //{
                //    caption: 'IntEventoOrigen',
                //    dataField: 'IntEventoOrigen'
                //},
                //{
                //    caption: 'DatFechaInicio',
                //    dataField: 'DatFechaInicio'
                //},
                //{
                //    caption: 'StrParametro4',
                //    dataField: 'StrParametro4'
                //},
                //{
                //    caption: 'IntPorAvance',
                //    dataField: 'IntPorAvance'
                //},
            ],
            //masterDetail: {
            //    enabled: false,
            //    template(container, options) {
            //        // Obtener info caso
            //        const currentCasoData = options.data;

            //        container.append($(`<div class="infoCaso"><p class="solicitaCaso" style="line-height: 15px;"><b>Solicita:</b> ${currentCasoData.StrSolicito}</p><p class="sintomaCaso" style="line-height: 15px;"><b>Síntoma:</b> ${currentCasoData.StrDescripcion}</p><p class="solucionCaso" style="line-height: 15px;"><b>Solución:</b> ${currentCasoData.StrSolucion}</p></div>`));
            //    },
            //},
        });

        //// Consultar lista de casos del tercero
        //SrvCasos.ObtenerPorTercero(txt_hgi_Casos_Tercero).then(function (resp) {
        //    // Cargar grid con casos obtenidos del tercero
        //    $rootScope.cargarGridCasosTercero(resp);
        //});
    }

    // Cargar grid casos tercero
    $rootScope.cargarGridCasosTercero = function (data) {
        //// Permisos
        //Casos_PermisosUsuario_Agregar = data.Ingresar;
        //Casos_PermisosUsuario_Editar = data.Editar;
        //Casos_PermisosUsuario_Eliminar = data.Eliminar;

        //data = data.Datos;
        CasosTercero = data;

        // 
        $rootScope.cargarRegistrosGridCasosTercero(CasosTercero);
        
        //CasosTercero_Storage = [];
        //AlmacenCasosTercero = new DevExpress.data.ArrayStore({
        //    key: "IdSeguridad",
        //    data: CasosTercero_Storage,
        //    onPush: function (changes) {
        //        $("#gridCasosTercero").dxDataGrid("instance").refresh();
        //    },
        //});

        //$("#gridCasosTercero").dxDataGrid("instance").refresh();
    }

    // Cargar registrar en la grid de casos del tercero
    $rootScope.cargarRegistrosGridCasosTercero = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                CasosTercero_Storage = d;
                AlmacenCasosTercero.push([{ type: "insert", data: CasosTercero_Storage }]);
            });
        }
    }
});

// Controlador de consulta de casos
app.controller('ConsultaCasosController', function ConsultaCasosController($scope, $rootScope, $location, SrvCasos) {

    let Casos_PermisosUsuario,
        txt_hgi_Casos_FiltroTipo = null,
        txt_hgi_Casos_FiltroEstado = null,
        txt_hgi_Casos_FiltroNivel = null,
        txt_hgi_Casos_FiltroTercero = null,
        txt_hgi_Casos_FiltroReferencia = null,
        txt_hgi_Casos_FiltroUsuario = null,
        txt_hgi_Casos_FiltroCaso = null;

    var gridCasos = [];

    // Consultar permisos
    SrvCasos.ObtenerPermisos().then(function (permisos) {
        Casos_PermisosUsuario = permisos[0];

        // Validar si usuario tiene permisos para consultar casos
        if (!Casos_PermisosUsuario.Activado) {
            LoadSwalBasic('error', 'Notificación', "Acceso denegado. No tienes permiso para acceder a esta sección del aplicativo.", 'btn btn-danger', 'Aceptar');            

            return;
        }

        // Filtro Tipo
        CargarListaLookup("api/TiposEvento/ObtenerLista?valida_permiso=false", "CasosConsulta_FiltroTipo", "Tipos", "StrIdTipo", "StrDescripcion", codpermiso_Casos);
        const CasosConsulta_FiltroTipo = $("#CasosConsulta_FiltroTipo").dxLookup({
            tabIndex: codpermiso_Casos + 1,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            clearButtonText: 'Todos',
            placeholder: "Todos",
            onValueChanged: function (e) {
                // Obtener valor campo
                txt_hgi_Casos_FiltroTipo = e.value;
            
                // Enfocar filtro Estado
                //CasosConsulta_FiltroEstado.focus();
                envia_foco_al_siguiente_campo(codpermiso_Casos);
            },
            fieldTemplate: function (datos) {
                try {
                    // Mostrar texto Todos si la lista está vacía
                    if (datos == null) {
                        $('#CasosConsulta_FiltroTipo > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('Todos');
                    } else {
                        return datos.StrDescripcion;
                    }
                } catch (e) { }
            },
        }).dxLookup('instance');

        // Filtro Estado
        CargarListaLookup("api/Estados/ObtenerLista?valida_permiso=false", "CasosConsulta_FiltroEstado", "Estados", "IntIdEstado", "StrDescripcion", codpermiso_Casos);
        const CasosConsulta_FiltroEstado = $("#CasosConsulta_FiltroEstado").dxLookup({
            tabIndex: codpermiso_Casos + 2,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            clearButtonText: 'Todos',
            placeholder: "Todos",
            onValueChanged: function (e) {
                // Obtener valor campo
                txt_hgi_Casos_FiltroEstado = e.value;

                // Enfocar filtro Nivel
                //CasosConsulta_FiltroNivel.focus();
                envia_foco_al_siguiente_campo(codpermiso_Casos + 1);
            },
            fieldTemplate: function (datos) {
                try {
                    // Mostrar texto Todos si la lista está vacía
                    if (datos == null) {
                        $('#CasosConsulta_FiltroEstado > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('Todos');
                    } else {
                        return datos.StrDescripcion;
                    }
                } catch (e) { }
            },
        }).dxLookup('instance');

        // Filtro Nivel
        CargarListaLookup("api/NivelEvento/ObtenerLista?valida_permiso=false", "CasosConsulta_FiltroNivel", "Niveles", "IntIdNivel", "StrDescripcion", codpermiso_Casos);
        const CasosConsulta_FiltroNivel = $("#CasosConsulta_FiltroNivel").dxLookup({
            tabIndex: codpermiso_Casos + 3,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            clearButtonText: 'Todos',
            placeholder: "Todos",
            onValueChanged: function (e) {
                // Obtener valor campo
                txt_hgi_Casos_FiltroNivel = e.value;

                // Enfocar filtro Tercero
                //CasosConsulta_FiltroNivel.focus();
                envia_foco_al_siguiente_campo(codpermiso_Casos + 1);
            },
            fieldTemplate: function (datos) {
                try {
                    // Mostrar texto Todos si la lista está vacía
                    if (datos == null) {
                        $('#CasosConsulta_FiltroNivel > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('Todos');
                    } else {
                        return datos.StrDescripcion;
                    }
                } catch (e) { }
            },
        }).dxLookup('instance');

        // Filtro Tercero
        CargarListaLookup("api/Terceros/Obtener?valida_permiso=false", "CasosConsulta_FiltroTercero", "Terceros", "StrIdTercero", "StrNombre", codpermiso_Casos);
        const CasosConsulta_FiltroTercero = $("#CasosConsulta_FiltroTercero").dxLookup({
            tabIndex: codpermiso_Casos + 4,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            clearButtonText: 'Todos',
            placeholder: "Todos",
            onValueChanged: function (e) {
                // Obtener valor campo
                txt_hgi_Casos_FiltroTercero = e.value;

                // Enfocar filtro Referencia
                //CasosConsulta_FiltroTercero.focus();
                envia_foco_al_siguiente_campo(codpermiso_Casos + 1);
            },
            fieldTemplate: function (datos) {
                try {
                    // Mostrar texto Todos si la lista está vacía
                    if (datos == null) {
                        $('#CasosConsulta_FiltroTercero > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('Todos');
                    } else {
                        return datos.StrNombre;
                    }
                } catch (e) { }
            },
        }).dxLookup('instance');
    
        // Filtro Referencia
        CargarListaLookup("api/Referencias/ObtenerLista?valida_permiso=false", "CasosConsulta_FiltroReferencia", "Referencias", "StrIdReferencia", "StrDescripcion", codpermiso_Casos);
        const CasosConsulta_FiltroReferencia = $("#CasosConsulta_FiltroReferencia").dxLookup({
            tabIndex: codpermiso_Casos + 5,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            clearButtonText: 'Todos',
            placeholder: "Todos",
            onValueChanged: function (e) {
                // Obtener valor campo
                txt_hgi_Casos_FiltroReferencia = e.value;

                // Enfocar filtro Asignado
                //CasosConsulta_FiltroTercero.focus();
                envia_foco_al_siguiente_campo(codpermiso_Casos + 1);
            },
            fieldTemplate: function (datos) {
                try {
                    // Mostrar texto Todos si la lista está vacía
                    if (datos == null) {
                        $('#CasosConsulta_FiltroReferencia > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('Todos');
                    } else {
                        return datos.StrDescripcion;
                    }
                } catch (e) { }
            },
        }).dxLookup('instance');

        // Filtro Usuario Asignado
        CargarListaLookup("api/Usuarios/ConsultarNew?valida_permiso=false", "CasosConsulta_FiltroUsuarioAsignado", "Usuarios", "StrIdUsuario", "StrNombre", codpermiso_Casos);
        const CasosConsulta_FiltroUsuarioAsignado = $("#CasosConsulta_FiltroUsuarioAsignado").dxLookup({
            tabIndex: codpermiso_Casos + 6,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            clearButtonText: 'Todos',
            placeholder: "Todos",
            onValueChanged: function (e) {
                // Obtener valor campo
                txt_hgi_Casos_FiltroUsuario = e.value;

                // Enfocar botón Filtrar
                //envia_foco_al_siguiente_campo(codpermiso_Casos + 7);
                CasosConsulta_BtnFiltrar.focus();
            },
            fieldTemplate: function (datos) {
                try {
                    // Mostrar texto Todos si la lista está vacía
                    if (datos == null) {
                        $('#CasosConsulta_FiltroUsuarioAsignado > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('Todos');
                    } else {
                        return datos.StrNombre;
                    }
                } catch (e) { }
            },
        }).dxLookup('instance');              

        // Filtro Caso
        const CasosConsulta_FiltroCaso = $("#CasosConsulta_FiltroCaso").dxNumberBox({
            tabIndex: codpermiso_Casos + 7,
            value: null,
            step: 1,
            min: 1,
            format: '#',
            inputAttr: {
                'aria-label': 'Filtrar por número de caso',
                style: "font-weight: bold; font-size: 14Px;",
            },
            buttons: [
                {
                    name: 'CasosConsulta_FiltroCaso',
                    location: 'after',
                    options: {
                        //text: 'Enter',
                        icon: 'search',
                        //stylingMode: 'text',
                        width: 32,
                        elementAttr: {
                            class: 'CasosConsulta_FiltroCaso_Class',
                            style: "background-color: #ededed; border-color: #ededed; margin-right: 3px;",
                        },
                        onClick() {
                            // Obtener valor del campo
                            txt_hgi_Casos_FiltroCaso = $("#CasosConsulta_FiltroCaso").dxNumberBox("instance").option().value;

                            // Validar si el campo está vacío
                            if (txt_hgi_Casos_FiltroCaso == undefined || txt_hgi_Casos_FiltroCaso === '') {
                                // Limpiar filtro
                                gridCasos.filter([]);
                            } else {
                                // Filtrar datos grid por Caso
                                gridCasos.filter(['IntIdEvento', '=', txt_hgi_Casos_FiltroCaso]);
    
                                // Limpiar campos filtros
                                CasosConsulta_LimpiarFiltros();
                            }
                        },
                    },
                }
            ],
            onKeyDown: function (e) {
                // Obtener evento
                let teclaPresionada = e.event.key;

                // Validar si presionaron la tecla Enter
                if (teclaPresionada == "Enter") {
                    // Obtener valor del campo
                    txt_hgi_Casos_FiltroCaso = e.component._formattedValue;

                    // Validar si el campo está vacío
                    if (txt_hgi_Casos_FiltroCaso == undefined || txt_hgi_Casos_FiltroCaso === '') {
                        // Limpiar filtro
                        gridCasos.filter([]);
                    } else {
                        // Filtrar datos grid por Caso
                        gridCasos.filter(['IntIdEvento', '=', txt_hgi_Casos_FiltroCaso]);
    
                        // Limpiar campos filtros
                        CasosConsulta_LimpiarFiltros();
                    }
                }
            },
            onValueChanged: function (e) {
                // Obtener valor campo
                txt_hgi_Casos_FiltroCaso = e.value;           
            },
        });

        // Botón Filtrar
        const CasosConsulta_BtnFiltrar = $("#CasosConsulta_BtnFiltrar").dxButton({
            tabIndex: codpermiso_Casos + 8,
            icon: "filter",
            width: '100%',
            stylingMode: 'contained',
            text: "Filtrar casos",
            type: 'success',
            onClick: function (e) {
                /**
                 * Filtrar casos
                 */ 
                // Declarar objeto vacío para los filtros
                const filters = [];

                // Agregar filtro por Tipo
                if (txt_hgi_Casos_FiltroTipo) {
                    filters.push([ "StrTipoEvento", "=", txt_hgi_Casos_FiltroTipo ]);
                }

                // Agregar filtro por Estado
                if (txt_hgi_Casos_FiltroEstado) {
                    // Agregar condicional
                    if (filters.length > 0) {
                        filters.push("and");
                    }
                    
                    // Condiciones del campo
                    filters.push([ "IntEstado", "=", txt_hgi_Casos_FiltroEstado ]);
                }

                // Agregar filtro por Nivel
                if (txt_hgi_Casos_FiltroNivel) {
                    // Agregar condicional
                    if (filters.length > 0) {
                        filters.push("and");
                    }
                    
                    // Condiciones del campo
                    filters.push([ "IntNivel", "=", txt_hgi_Casos_FiltroNivel ]);
                }

                // Agregar filtro por Tercero
                if (txt_hgi_Casos_FiltroTercero) {
                    // Agregar condicional
                    if (filters.length > 0) {
                        filters.push("and");
                    }
                    
                    // Condiciones del campo
                    filters.push([ "StrTercero", "=", txt_hgi_Casos_FiltroTercero ]);
                }

                // Agregar filtro por Referencia
                if (txt_hgi_Casos_FiltroReferencia) {
                    // Agregar condicional
                    if (filters.length > 0) {
                        filters.push("and");
                    }
                    
                    // Condiciones del campo
                    filters.push([ "StrReferencia", "=", txt_hgi_Casos_FiltroReferencia ]);
                }

                // Agregar filtro por Asignado a
                if (txt_hgi_Casos_FiltroUsuario) {
                    // Agregar condicional
                    if (filters.length > 0) {
                        filters.push("and");
                    }
                    
                    // Condiciones del campo
                    filters.push([ "StrUsuarioAsignado", "=", txt_hgi_Casos_FiltroUsuario ]);
                }

                // Limpiar campo Caso
                $("#CasosConsulta_FiltroCaso").dxNumberBox({ value: null, });

                // Aplicar filtros
                gridCasos.filter(filters);
            }
        });

        // Resetea los filtros tanto de los campos como de la grid
        function CasosConsulta_LimpiarFiltros(){
            $("#CasosConsulta_FiltroTipo").dxLookup({ value: null });
            $("#CasosConsulta_FiltroEstado").dxLookup({ value: null });
            $("#CasosConsulta_FiltroNivel").dxLookup({ value: null });
            $("#CasosConsulta_FiltroTercero").dxLookup({ value: null });
            $("#CasosConsulta_FiltroReferencia").dxLookup({ value: null });
            $("#CasosConsulta_FiltroUsuarioAsignado").dxLookup({ value: null });            
        }

        // Consultar casos
        Maestro_Casos_Obtener();

        function Maestro_Casos_Obtener() {
            // Permisos
            Casos_PermisosUsuario_Agregar = Casos_PermisosUsuario.Ingresar;
            Casos_PermisosUsuario_Editar = Casos_PermisosUsuario.Editar;
            Casos_PermisosUsuario_Eliminar = Casos_PermisosUsuario.Eliminar;

            // Limpiar grid
            $("#gridCasos").dxDataGrid({});

            // Limpiar filtros
            CasosConsulta_LimpiarFiltros();

            // Limpiar campo Caso
            $("#CasosConsulta_FiltroCaso").dxNumberBox({ value: null });

            Casos_Storage = [];
            AlmacenCasos = new DevExpress.data.ArrayStore({
                key: "IntIdEvento",
                data: Casos_Storage,
                onPush: function (changes) {
                    $("#gridCasos").dxDataGrid("instance").refresh();
                },
            });
        
            // Grid de casos
            gridCasos = $("#gridCasos").dxDataGrid({
                dataSource: DevExpress.data.AspNet.createStore({
                    key: 'IdSeguridad',
                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Casos/Obtener',
                    onBeforeSend: function (method, ajaxOptions) {
                        ajaxOptions.data.sort = "[{ 'selector': 'IntIdEvento', 'desc': false }]";
                        ajaxOptions.headers = {
                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                        };
                    }
                }),
                //"export": {
                //    enabled: true,
                //    fileName: "Casos",
                //    id: "BtnExportar",
                //    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                //},
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                //key: ["IntIdEvento"],
                remoteOperations: true,
                key: "IdSeguridad",
                filterRow: {
                    visible: true,
                    applyFilter: "auto",
                    //applyFilter: "onClick",
                },
                headerFilter: {
                    visible: true
                },
                paging: {
                    enabled: true,
                    pageSize: 20
                },
                pager: {
                    showPageSizeSelector: true,
                    allowedPageSizes: [15, 20, 25],
                    infoText: 'Página {0} de {1} ({2} casos)',
                    showInfo: true
                },
                columnChooser: {
                    enabled: true,
                    mode: "select",
                    title: "Selector de columnas"
                },
                //onCellPrepared: function (options) {
                //    var fieldData = options.value,
                //        fieldHtml = "";
                //    try {
                //        if (options.column.dataField == "IntValorTope" || options.column.dataField == "IntTopeRetiro") {
                //            if (fieldData != undefined) {
                //                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                //                options.cellElement.html(resultado);
                //            }
                //        }
                //    } catch (err) {}
                //},
                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift(
                        {
                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "clear",
                                elementAttr: { title: "Limpiar filtros" },
                                onClick: function () {
                                    // Limpiar filtros
                                    CasosConsulta_LimpiarFiltros();

                                    // Limpiar campo Caso
                                    $("#CasosConsulta_FiltroCaso").dxNumberBox({ value: null });
                                    
                                    // Limpiar filtros grid
                                    gridCasos.clearFilter();

                                    // Enfocar filtro Tipo
                                    envia_foco_al_siguiente_campo(codpermiso_Casos);
                                }
                            }
                        },
                        {
                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "refresh",
                                elementAttr: { title: "Actualizar" },
                                onClick: function () {
                                    Maestro_Casos_Obtener();
                                }
                            }
                        },
				        {
				            location: "after",
				            widget: "dxButton",
				            visible: Casos_PermisosUsuario_Agregar,
				            options: {
				                icon: "add",
				                elementAttr: { title: "Nuevo" },
				                onClick: function () {
				                    // Mostrar formulario para agregar casos
				                    CasosIrAgregar();
                                
				                    // 
				                    $rootScope.nuevoCaso();
				                }
				            }
				        }
                    )
                },
                selection: {
                    mode: 'single',
                },
                onSelectionChanged(e) {
                    e.component.collapseAll(-1);
                    e.component.expandRow(e.currentSelectedRowKeys[0]);
                },
                columns: [
			        {
			            caption: "Gestión",
			            width: 51,
			            showInColumnChooser: false,
			            allowExporting: false,
			            alignment: 'center',
			            cellTemplate: function (container, options) {
			                // Obtener visibilidad del botón según permiso
			                Casos_PermisosUsuario_Editar = (Casos_PermisosUsuario_Editar == true || Casos_PermisosUsuario_Editar == "visible") ? "visible" : "hidden";
			                Casos_PermisosUsuario_Eliminar = (Casos_PermisosUsuario_Eliminar == true || Casos_PermisosUsuario_Eliminar == "visible") ? "visible" : "hidden";

			                $("<div>").append(
				    			$("<a style='display: inline-block; margin-right: 3px; text-decoration: none; visibility:" + Casos_PermisosUsuario_Editar + " ' class='dx-link dx-link-edit dx-icon-edit' ></a>").dxButton({
				    			    hint: 'Editar',
				    			    onClick: function () {
				    			        // Mostrar formulario de gestión de casos
				    			        CasosIrAGestion();
    
				    			        // Cargar datos del caso
				    			        $rootScope.editarCaso(options.data);
				    			    }
				    			}).removeClass("dx-button dx-button-normal dx-widget")
				    	    ).append(
				    			//$("<a style='display: inline-block; text-decoration: none; visibility:" + Casos_PermisosUsuario_Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
				    			//    hint: 'Eliminar',
				    			//    onClick: function () {
				    			//        //Eliminar
				    			//        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el caso número "' + options.data.IntIdEvento + '"?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCaso, options.data.IdSeguridad);
				    			//    }
				    			//}).removeClass("dx-button dx-button-normal dx-widget")
				    	    ).append($("")).appendTo(container);
			            }
			        },

                    //{
                    //    caption: 'IdUsuarioA',
                    //    dataField: 'StrIdUsuarioA',
                    //    dataType: 'boolean',
                    //    showInColumnChooser: false,
                    //},

                    {
                        caption: 'Prioridad',
                        dataField: 'IntPrioridad',
                        width: 100,
                        minWidth: 20,
                        alignment: 'center',
                        cellTemplate: function (container, options) {
                            // Valores por defecto
                            let colorBgPrioridad = "#f1f1f1";
                            let txtColor = "#333";
                            let txtPrioridad = "Prioridad: Ninguna";

                            // Obtener prioridad
                            let prioridadCaso = options.value;

                            // Prioridad alta
                            if (prioridadCaso == 1) {
                                colorBgPrioridad = "red";
                                txtColor = "#fff";
                                txtPrioridad = "Prioridad: Alta";
                            }

                            // Prioridad media
                            if (prioridadCaso == 2) {
                                colorBgPrioridad = "yellow";
                                txtColor = "#383838";
                                txtPrioridad = "Prioridad: Media";
                            }

                            // Prioridad baja
                            if (prioridadCaso == 3) {
                                colorBgPrioridad = "green";
                                txtColor = "#fff";
                                txtPrioridad = "Prioridad: Baja";
                            }

                            // Actualizar título
                            container.context.title = txtPrioridad;

                            $("<div class='d-inline-flex justify-content-center align-items-center'>")
                                .append($("<div title='"+ txtPrioridad + "' style='height: 25px; width: 25px; line-height: 25px; border-radius: 50%; color:" + txtColor + "; background-color:" + colorBgPrioridad + ";'>" + prioridadCaso + "</div>"))
                                .appendTo(container);   
                        },
                    },
                    {
                        caption: 'Caso',
                        dataField: 'IntIdEvento',
                        dataType: 'number',
                    },
                    {
                        caption: 'Tipo',
                        dataField: 'StrTipoEvento',
                        dataType: 'string',
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'StrIdTipo',
                                loadUrl: `${sessionStorage.getItem("RutaServicios")}api/TiposEvento/ObtenerLista?valida_permiso=false`,
                                onBeforeSend(method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                    };
                                },
                            }),
                            valueExpr: 'StrIdTipo',
                            displayExpr: 'StrDescripcion',
                        }
                    },
                    //{
                    //    caption: 'StrTipoEventoI',
                    //    dataField: 'StrTipoEventoI'
                    //},
                    {
                        caption: 'Estado',
                        dataField: 'IntEstado',
                        dataType: 'string',
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'IntIdEstado',
                                loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Estados/ObtenerLista?valida_permiso=false`,
                                onBeforeSend(method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                    };
                                },
                            }),
                            valueExpr: 'IntIdEstado',
                            displayExpr: 'StrDescripcion',
                        }
                    },
                    {
                        caption: 'Nivel',
                        dataField: 'IntNivel',
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'IntIdNivel',
                                loadUrl: `${sessionStorage.getItem("RutaServicios")}api/NivelEvento/ObtenerLista?valida_permiso=false`,
                                onBeforeSend(method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                    };
                                },
                            }),
                            valueExpr: 'IntIdNivel',
                            displayExpr: 'StrDescripcion',
                        }
                    },
                    {
                        caption: 'Tercero',
                        dataField: 'StrTercero',
                        dataType: 'string',
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'StrIdTercero',
                                loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Terceros/Obtener?valida_permiso=false`,
                                loadParams: { select: "['StrIdTercero', 'StrNombre']" },
                                onBeforeSend(method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                    };
                                },
                            }),
                            searchMode: "contains",
                            searchExpr: ['StrIdTercero', 'StrNombre'],
                            valueExpr: 'StrIdTercero',
                            displayExpr: function(item) {
                                if (!item) {
                                    return '';
                                }

                                return `${item.StrIdTercero} - ${item.StrNombre}`;
                            },
                        },
                    },
                    {
                        caption: 'Referencia',
                        dataField: 'StrReferencia',
                        width: 0,
                    },  
                    {
                        caption: 'Recibió',
                        dataField: 'StrRecibio',
                        dataType: 'string',
                    },
                    {
                        caption: 'Fecha',
                        dataField: 'DatFecha',
                        dataType: 'datetime',
                        format: "yyyy-MM-dd hh:mm a",
                    },                
                    {
                        caption: 'Tiempo transcurrido',
                        dataField: 'StrTiempo',
                        calculateDisplayValue: function (rowData) {
                            // Obtener fechas del caso
                            let fechaFinCaso = rowData.DatFechaCerro ? rowData.DatFechaCerro : new Date();

                            // Calcular tiempo transcurrido
                            let diffTime = Math.abs(new Date(rowData.DatFecha).valueOf() - new Date(fechaFinCaso).valueOf());
                            let days = diffTime / (24*60*60*1000);
                            let hours = (days % 1) * 24;
                            let minutes = (hours % 1) * 60;
                            let secs = (minutes % 1) * 60;
                            [days, hours, minutes, secs] = [Math.floor(days), Math.floor(hours), Math.floor(minutes), Math.floor(secs)]

                            let totalHoras = diffTime / 3600000;

                            return Math.floor(totalHoras) + ":" + minutes + ":" + secs;
                        }
                    },
                    {
                        caption: 'Atendió',
                        dataField: 'StrAtendio',
                        dataType: 'string',
                    },
                    {
                        caption: 'Fecha de atención',
                        dataField: 'DatFechaSol',
                        dataType: 'date',
                        visible: false
                    },  
                    {
                        caption: 'Última actualización',
                        dataField: 'DatFechaUltAct',
                        dataType: 'datetime',
                        format: "yyyy-MM-dd hh:mm a",
                    },
                    {
                        caption: 'Fecha proyectada',
                        dataField: 'DatFechaProy',
                        dataType: 'date',
                        format: "yyyy-MM-dd",
                        visible: false
                    },
                    {
                        caption: 'Segunda fecha proyectada',
                        dataField: 'DatFecha2',
                        dataType: 'date',
                        format: "yyyy-MM-dd",
                        visible: false
                    },
                    {
                        caption: 'Fecha de cierre',
                        dataField: 'DatFechaCerro',
                        dataType: 'date',
                        format: "yyyy-MM-dd",
                        visible: false
                    },
                    {
                        caption: 'Usuario asignado',
                        dataField: 'StrUsuarioAsignado',
                        width: 0,
                    },
                    //{
                    //    caption: 'StrSolicito',
                    //    dataField: 'StrSolicito'
                    //},                              
                    //{
                    //    caption: 'IntEmpresa',
                    //    dataField: 'IntEmpresa'
                    //},
                    //{
                    //    caption: 'IntTransaccion',
                    //    dataField: 'IntTransaccion'
                    //},
                    //{
                    //    caption: 'IntDocumento',
                    //    dataField: 'IntDocumento'
                    //},
                    //{
                    //    caption: 'Oportunidad',
                    //    dataField: 'Oportunidad'
                    //},                                
                    //{
                    //    caption: 'StrUsuarioCerro',
                    //    dataField: 'StrUsuarioCerro'
                    //},                              
                    //{
                    //    caption: 'StrDescripcion',
                    //    dataField: 'StrDescripcion'
                    //},
                    //{
                    //    caption: 'StrDiagnostico',
                    //    dataField: 'StrDiagnostico'
                    //},
                    //{
                    //    caption: 'DatFechaDiagnostico',
                    //    dataField: 'DatFechaDiagnostico'
                    //},                
                    //{
                    //    caption: 'DatFecha3',
                    //    dataField: 'DatFecha3'
                    //},
                    //{
                    //    caption: 'DatFecha4',
                    //    dataField: 'DatFecha4'
                    //},
                    //{
                    //    caption: 'StrSolucion',
                    //    dataField: 'StrSolucion'
                    //},
                    //{
                    //    caption: 'StrCausa',
                    //    dataField: 'StrCausa'
                    //},
                    //{
                    //    caption: 'StrArea',
                    //    dataField: 'StrArea'
                    //},
                    //{
                    //    caption: 'IntValor',
                    //    dataField: 'IntValor'
                    //},
                    //{
                    //    caption: 'IntActualizado',
                    //    dataField: 'IntActualizado'
                    //},                                
                    //{
                    //    caption: 'StrVersion',
                    //    dataField: 'StrVersion'
                    //},
                    //{
                    //    caption: 'IntReqAccion',
                    //    dataField: 'IntReqAccion'
                    //},
                    //{
                    //    caption: 'IntAccion',
                    //    dataField: 'IntAccion'
                    //},
                    //{
                    //    caption: 'IntSatisfaccion',
                    //    dataField: 'IntSatisfaccion'
                    //},
                    //{
                    //    caption: 'IntEnvioEmail',
                    //    dataField: 'IntEnvioEmail'
                    //},
                    //{
                    //    caption: 'IntEventoOrigen',
                    //    dataField: 'IntEventoOrigen'
                    //},
                    //{
                    //    caption: 'DatFechaInicio',
                    //    dataField: 'DatFechaInicio'
                    //},
                    //{
                    //    caption: 'StrParametro4',
                    //    dataField: 'StrParametro4'
                    //},
                    //{
                    //    caption: 'IntPorAvance',
                    //    dataField: 'IntPorAvance'
                    //},
                ],
                masterDetail: {
                    enabled: false,
                    template(container, options) {
                        // Obtener info caso
                        const currentCasoData = options.data;
                    
                        container.append($(`<div class="infoCaso"><p class="solicitaCaso" style="line-height: 15px;"><b>Solicita:</b> ${currentCasoData.StrSolicito}</p><p class="sintomaCaso" style="line-height: 15px;"><b>Síntoma:</b> ${currentCasoData.StrDescripcion}</p><p class="solucionCaso" style="line-height: 15px;"><b>Solución:</b> ${currentCasoData.StrSolucion}</p></div>`));
                    },
                },
            }).dxDataGrid('instance');
        }

        // 
        $scope.CodigoCasos;

        // Actualizar datos grid
        $rootScope.Casos_ActualizarGrid = function (data) {
            //// Permisos
            //Casos_PermisosUsuario_Agregar = data.Ingresar;
            //Casos_PermisosUsuario_Editar = data.Editar;
            //Casos_PermisosUsuario_Eliminar = data.Eliminar;

            //data = data.Datos;
            Casos = data;

            // Agregar casos a la grid
            $rootScope.Casos_AgregarRegistrosGrid(Casos);        

            $("#gridCasos").dxDataGrid({
                dataSource: {
                    store: AlmacenCasos,
                    reshapeOnPush: true,
                    pushAggregationTimeout: 100,
                }
            });

            // 
            //$("#gridCasos").dxDataGrid("instance").refresh();
        }

        // Eliminar Casos
        $rootScope.EliminarCaso = function (caso) {
            SrvCasos.Eliminar(caso).then(function (data) {
                AlmacenCasos.push([{
                    type: "remove",
                    key: caso
                }]);

                DevExpress.ui.notify("Registro eliminado con éxito.", 'success', 3000);
            });
        }

        // Carga registros a la grid
        $rootScope.Casos_AgregarRegistrosGrid = function (data) {
            if (data != "") {
                data.forEach(function (d) {
                    Casos_Storage = d;
                    AlmacenCasos.push([{ type: "insert", data: Casos_Storage }]);
                });
            }
            //$("#gridCasos").dxDataGrid("instance").refresh();
        }
    });
});

// Controlador de gestión de casos
app.controller('GestionCasosController', function GestionCasosController($scope, $rootScope, $location, SrvListaGenerica, SrvCasos, SrvEmpresas) {

    // Declarar variables
    var Datos_Casos_IntIdEvento,
        Datos_Eventos_StrTercero,
        Datos_Eventos_StrSolicito,
        Datos_Eventos_StrDescripcion,
        Datos_Eventos_StrDiagnostico,
        Datos_Eventos_StrCausa,
        Datos_Eventos_StrTipoEvento,
        Datos_Eventos_IntEstado,
        Datos_Eventos_IntNivel,
        Datos_Eventos_StrUsuarioAsignado,
        Datos_Eventos_StrArea,
        Datos_Eventos_StrVersion,
        Datos_Eventos_StrSolucion,
        Datos_Eventos_DatFechaInicio,
        Datos_Eventos_DatFechaProy,
        Datos_Eventos_DatFecha2,
        Datos_Eventos_DatFecha3,
        Datos_Eventos_DatFecha4,

        Datos_Eventos_IntPorAvance,

Datos_Eventos_IntEmpresa,
Datos_Eventos_IntTransaccion,
Datos_Eventos_IntDocumento,
Datos_Eventos_DatFecha,
Datos_Eventos_Oportunidad,
Datos_Eventos_StrRecibio,
Datos_Eventos_StrAtendio,
Datos_Eventos_StrUsuarioCerro,
Datos_Eventos_DatFechaSol,
Datos_Eventos_StrReferencia,
Datos_Eventos_StrTipoEventoI,
Datos_Eventos_DatFechaDiagnostico,
Datos_Eventos_DatFechaCerro,
Datos_Eventos_DatFechaUltAct,
Datos_Eventos_StrTiempo,
Datos_Eventos_IntValor,
Datos_Eventos_IntActualizado,
Datos_Eventos_IntPrioridad,
Datos_Eventos_IntReqAccion,
Datos_Eventos_IntAccion,
Datos_Eventos_IntSatisfaccion,
Datos_Eventos_IntEnvioEmail,
Datos_Eventos_IntEventoOrigen,
Datos_Eventos_StrParametro4;
    
    // Tipo proceso
    Proceso = "Nuevo";

    var ValidarGestionCasos = "ValidarGestionCasos";
    $("#GestionCasos_ResumenValidacion").dxValidationSummary(
	{
	    validationGroup: ValidarGestionCasos
	});

    // Obtener datos de la empresa actual
    SrvEmpresas.ConsultarAutenticadaSinPermiso().then(function (resp) {
        // Obtener datos empresa
        let empresaActual = resp;

        // Validar si está vacía
        if(empresaActual == null){
            return;
        }

        // Actualizar etiquetas campos fechas
        // Fecha 1
        if(empresaActual.StrDesFecha1){
            $("#CasosGestion_lbFecha1").text( empresaActual.StrDesFecha1 );
        }
        // Fecha 2
        if(empresaActual.StrDesFecha2){
            $("#CasosGestion_lbFecha2").text( empresaActual.StrDesFecha2 );
        }
        // Fecha 3
        if(empresaActual.StrDesFecha3){
            $("#CasosGestion_lbFecha3").text( empresaActual.StrDesFecha3 );
        }
        // Fecha 4
        if(empresaActual.StrDesFecha4){
            $("#CasosGestion_lbFecha4").text( empresaActual.StrDesFecha4 );
        }               
    });

    // Número de caso
    const CasosGestion_NumCaso = $("#CasosGestion_Caso").dxNumberBox({
        tabIndex: codpermiso_Casos + 0,
        value: 0,
        min: 0,
        step: 1,
        inputAttr: {
            'aria-label': 'Número del caso',
            style: "font-weight: bold; font-size: 14Px;",
        },
        buttons: [
            {
                name: 'CasosGestion_Caso',
                location: 'after',
                options: {
                    //text: 'Enter',
                    icon: 'search',
                    //stylingMode: 'text',
                    width: 32,
                    elementAttr: {
                        class: 'CasosGestion_Caso_Class',
                        style: "background-color: #ededed; border-color: #ededed; margin-right: 3px;",
                    },
                    onClick() {
                        // Obtener valor del campo
                        Datos_Casos_IntIdEvento = $("#CasosGestion_Caso").dxNumberBox("instance").option().value;

                        // Validar si el campo está vacío
                        if (Datos_Casos_IntIdEvento === '' || Datos_Casos_IntIdEvento == null){
                            $('#CasosGestion_Caso').dxNumberBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                validationRules: [
                                    {
                                        type: 'required',
                                        message: 'Caso requerido(a)'
                                    },
                                ]
                            });

                            // Enfocar campo Documento
                            CasosGestion_NumCaso.focus();

                            return;
                        }

                        // Consultar caso
                        $rootScope.consultarCaso(parseInt(Datos_Casos_IntIdEvento));
                    },
                },
            }
        ],
        format: '#',
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Casos_IntIdEvento = e.value;

            // Validar campo vacío
            if (Datos_Casos_IntIdEvento === '' || Datos_Casos_IntIdEvento == null){
                $('#CasosGestion_Caso').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Caso requerido(a)'
                        },
                    ]
                });
            }
        },
        onKeyDown: function (e) {
            // Obtener evento
            let teclaPresionada = e.event.key;

            // Validar si presionaron la tecla Enter
            if (teclaPresionada == "Enter") {
                // Obtener valor del campo
                Datos_Casos_IntIdEvento = e.component._formattedValue;

                // Validar si el campo está vacío
                if (Datos_Casos_IntIdEvento === '' || Datos_Casos_IntIdEvento == null){
                    $('#CasosGestion_Caso').dxNumberBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Caso requerido(a)'
                            },
                        ]
                    });

                    // Enfocar campo Documento
                    CasosGestion_NumCaso.focus();

                    return;
                }

                // Consultar caso
                $rootScope.consultarCaso(parseInt(Datos_Casos_IntIdEvento));
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCasos,
        validationRules: [
            {
                type: 'required',
                message: 'Caso requerido(a)'
            },
        ]
    }).dxNumberBox('instance');

    // Tercero
    CargarListaLookup("api/Terceros/Obtener?valida_permiso=false", "CasosGestion_Tercero", "Terceros", "StrIdTercero", "StrNombre", codpermiso_Casos);
    const CasosGestion_Tercero = $("#CasosGestion_Tercero").dxLookup({
        tabIndex: codpermiso_Casos + 1,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        fieldTemplate: function (item) {
            if (!item) {
                return '';
            }

            try {
                return `${item.StrIdTercero} - ${item.StrNombre}`;
            } catch (e) { }
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Eventos_StrTercero = data.value;

            // Validar campo vacío
            if (Datos_Eventos_StrTercero == '' || Datos_Eventos_StrTercero == null){
                $('#CasosGestion_Tercero').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Tercero requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCasos,
        validationRules: [
            {
                type: 'required',
                message: 'Tercero requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Solicita    
    let CasosGestion_Solicito = $("#CasosGestion_Solicito").dxSelectBox({
        tabIndex: codpermiso_Casos + 4,
        displayExpr: function (item) {
            if (!item) {
                return '';
            }

            return `${item.StrNombres} ${item.StrApellidos}`;
        },
        inputAttr: { 'aria-label': 'Contactos' },
        noDataText: 'No se encontraron contactos para el tercero y la referencia actual.',
        placeholder: 'Ingresar nombre de quién solicita el caso.',
        searchEnabled: true,
        acceptCustomValue: true,
        group: 'tipo',
        onCustomItemCreating(args) {
            // Obtener texto ingresado
            const txtSolicito = args.text;

            // Validar si texto ingresado está vacío
            if(txtSolicito == null || txtSolicito == ""){ return; }

            // Crear objeto del nuevo Contacto
            var ObjNuevoContacto = ({
                StrNombres: '',
                StrApellidos: '',
                //tipo: 'Nuevo',
            });

            const { component } = args;
            const currentItems = component.option('items');
            if(currentItems == null) {
                args.customItem = ObjNuevoContacto;

                return;
            };
            const isItemInDataSource = currentItems.some((item) => item === txtSolicito);
            if (!isItemInDataSource) {
                // Obtener texto ingresado
                let nuevoContacto = txtSolicito.split(' ');

                // Obtener nombre
                let nombreNuevoContacto = nuevoContacto[0];
                
                // Obtener apellidos
                let apellidosNuevoContacto = nuevoContacto[1] ? nuevoContacto[1] : '';

                // Actualizar datos contacto
                ObjNuevoContacto.StrNombres = nombreNuevoContacto;
                ObjNuevoContacto.StrApellidos = apellidosNuevoContacto;
                //ObjNuevoContacto.StrTercero = Datos_Eventos_StrTercero;

                // Agregar contacto a la lista
                currentItems.unshift(ObjNuevoContacto);

                // 
                component.option('items', currentItems);
            }

            // Seleccionar contacto ingresado
            args.customItem = ObjNuevoContacto;
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            let solicita = e.value;

            if(solicita == null) {
                Datos_Eventos_StrSolicito = null;

                return;
            }

            // Actualizar variable
            Datos_Eventos_StrSolicito = solicita.StrNombres + " " + solicita.StrApellidos;
        },
    }).dxSelectBox('instance');

    // Síntoma
    const CasosGestion_Sintoma = $("#CasosGestion_Sintoma").dxTextArea({
        tabIndex: codpermiso_Casos + 5,
        height: 80,
        maxLength: 1000,
        inputAttr: { 'aria-label': 'Síntoma' },
        onValueChanged(e) {
            // Obtener valor campo
            Datos_Eventos_StrSolucion = e.value;
        },
    }).dxTextArea('instance');

    // Diágnostico
    CargarListaLookup("api/Diagnosticos/ConsultarNew?valida_permiso=false", "CasosGestion_Diagnostico", "Diágnosticos", "StrIdDiagnostico", "StrDescripcion", codpermiso_Casos);
    const CasosGestion_Diagnostico = $("#CasosGestion_Diagnostico").dxLookup({
        tabIndex: codpermiso_Casos + 1,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        //fieldTemplate: function (item) {
        //    if (!item) {
        //        return '';
        //    }

        //    try {
        //        return `${item.StrIdDiagnostico} - ${item.StrDescripcion}`;
        //    } catch (e) { }
        //},
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Eventos_StrDiagnostico = data.value;

            // Validar campo vacío
            if (Datos_Eventos_StrDiagnostico === '' || Datos_Eventos_StrDiagnostico == null){
                $('#CasosGestion_Diagnostico').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Diágnostico requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCasos,
        validationRules: [
            {
                type: 'required',
                message: 'Diágnostico requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Causa
    CargarListaLookup("api/Causas/ConsultarNew?valida_permiso=false", "CasosGestion_Causa", "Causas", "StrIdCausa", "StrDescripcion", codpermiso_Casos);
    const CasosGestion_Causa = $("#CasosGestion_Causa").dxLookup({
        tabIndex: codpermiso_Casos + 1,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Eventos_StrCausa = data.value;

            // Validar campo vacío
            if (Datos_Eventos_StrCausa === '' || Datos_Eventos_StrCausa == null){
                $('#CasosGestion_Causa').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Causa requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCasos,
        validationRules: [
            {
                type: 'required',
                message: 'Causa requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Tipo
    CargarListaLookup("api/TiposEvento/ConsultarNew?valida_permiso=false", "CasosGestion_Tipo", "Tipos", "StrIdTipo", "StrDescripcion", codpermiso_Casos);
    const CasosGestion_Tipo = $("#CasosGestion_Tipo").dxLookup({
        tabIndex: codpermiso_Casos + 1,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_StrTipoEvento = e.value;

            // Validar campo vacío
            if (Datos_Eventos_StrTipoEvento === '' || Datos_Eventos_StrTipoEvento == null){
                $('#CasosGestion_Tipo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Tipo requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCasos,
        validationRules: [
            {
                type: 'required',
                message: 'Tipo requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Estado
    CargarListaLookup("api/Estados/ConsultarNew?valida_permiso=false", "CasosGestion_Estado", "Estados", "IntIdEstado", "StrDescripcion", codpermiso_Casos);
    const CasosGestion_Estado = $("#CasosGestion_Estado").dxLookup({
        tabIndex: codpermiso_Casos + 1,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_IntEstado = e.value;

            // Validar campo vacío
            if (Datos_Eventos_IntEstado === '' || Datos_Eventos_IntEstado == null){
                $('#CasosGestion_Estado').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Estado requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCasos,
        validationRules: [
            {
                type: 'required',
                message: 'Estado requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Nivel
    CargarListaLookup("api/NivelEvento/ConsultarNew?valida_permiso=false", "CasosGestion_Nivel", "Niveles", "IntIdNivel", "StrDescripcion", codpermiso_Casos);
    const CasosGestion_Nivel = $("#CasosGestion_Nivel").dxLookup({
        tabIndex: codpermiso_Casos + 1,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_IntNivel = e.value;

            // Validar campo vacío
            if (Datos_Eventos_IntNivel === '' || Datos_Eventos_IntNivel == null){
                $('#CasosGestion_Nivel').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Nivel requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCasos,
        validationRules: [
            {
                type: 'required',
                message: 'Nivel requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Referencia
    CargarListaLookup("api/Referencias/ObtenerLista?valida_permiso=false", "CasosGestion_Referencia", "Referencias", "StrIdReferencia", "StrDescripcion", codpermiso_Casos);
    const CasosGestion_Referencia = $("#CasosGestion_Referencia").dxLookup({
        tabIndex: codpermiso_Casos + 1,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_StrReferencia = e.value;

            // Validar campo vacío
            if (Datos_Eventos_StrReferencia === '' || Datos_Eventos_StrReferencia == null){
                $('#CasosGestion_Referencia').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Referencia requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCasos,
        validationRules: [
            {
                type: 'required',
                message: 'Referencia requerido(a)'
            },
        ]
    }).dxLookup('instance');
    
    // Usuario asignado
    CargarListaLookup("api/Usuarios/ConsultarNew?valida_permiso=false", "CasosGestion_UsuarioAsignado", "Usuarios", "StrIdUsuario", "StrNombre", codpermiso_Casos);
    const CasosGestion_UsuarioAsignado = $("#CasosGestion_UsuarioAsignado").dxLookup({
        tabIndex: codpermiso_Casos + 1,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_StrUsuarioAsignado = e.value;

            // Validar campo vacío
            if (Datos_Eventos_StrUsuarioAsignado === '' || Datos_Eventos_StrUsuarioAsignado == null){
                $('#CasosGestion_UsuarioAsignado').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Usuario requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCasos,
        validationRules: [
            {
                type: 'required',
                message: 'Usuario requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Área
    CargarListaLookup("api/Areas/ConsultarNew?valida_permiso=false", "CasosGestion_Area", "Áreas", "StrIdArea", "StrDescripcion", codpermiso_Casos);
    const CasosGestion_Area = $("#CasosGestion_Area").dxLookup({
        tabIndex: codpermiso_Casos + 1,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_StrArea = e.value;

            // Validar campo vacío
            if (Datos_Eventos_StrArea === '' || Datos_Eventos_StrArea == null){
                $('#CasosGestion_Area').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Área requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCasos,
        validationRules: [
            {
                type: 'required',
                message: 'Área requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Versión
    CargarListaLookup("api/Versiones/ConsultarNew?valida_permiso=false", "CasosGestion_Version", "Versiones", "StrIdVersion", "StrDescripcion", codpermiso_Casos);
    const CasosGestion_Version = $("#CasosGestion_Version").dxLookup({
        tabIndex: codpermiso_Casos + 1,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_StrVersion = e.value;

            // Validar campo vacío
            if (Datos_Eventos_StrVersion === '' || Datos_Eventos_StrVersion == null){
                $('#CasosGestion_Version').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Versión requerido(a)'
                        },
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCasos,
        validationRules: [
            {
                type: 'required',
                message: 'Versión requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Solución
    const CasosGestion_Solucion = $("#CasosGestion_Solucion").dxTextArea({
        tabIndex: codpermiso_Casos + 5,
        height: 80,
        maxLength: 1000,
        inputAttr: { 'aria-label': 'Solución' },
        onValueChanged(e) {
            // Obtener valor campo
            Datos_Eventos_StrDescripcion = e.value;
        },
    }).dxTextArea('instance');

    // Fecha de inicio
    const CasosGestion_FechaInicio = $("#CasosGestion_FechaInicio").dxDateBox({
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_DatFechaInicio = e.value;
        },
        //onKeyDown: function (data) {
        //    if (data.event.key == "Enter") {
        //        //TeclaEnterDocumento_PuntoVenta("txtDocumento_Fecha");

        //        // Obtener index del campo anterior
        //        var indexCampo = $("#PuntoDeVenta_txtDocumento_Fecha").dxDateBox("instance").option().tabIndex;

        //        // Enfocar siguiente campo
        //        envia_foco_al_siguiente_campo(indexCampo);
        //    }
        //}
    }).dxDateBox('instance');

    // Fecha 1
    const CasosGestion_Fecha1 = $("#CasosGestion_Fecha1").dxDateBox({
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_DatFechaProy = e.value;
        },
    }).dxDateBox('instance');

    // Fecha 2
    const CasosGestion_Fecha2 = $("#CasosGestion_Fecha2").dxDateBox({
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_DatFecha2 = e.value;
        },
    }).dxDateBox('instance');

    // Fecha 3
    const CasosGestion_Fecha3 = $("#CasosGestion_Fecha3").dxDateBox({
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_DatFecha3 = e.value;
        },
    }).dxDateBox('instance');

    // Fecha 4
    const CasosGestion_Fecha4 = $("#CasosGestion_Fecha4").dxDateBox({
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_DatFecha4 = e.value;
        },
    }).dxDateBox('instance');
 
    // Avance
    const CasosGestion_PorcentajeAvance = $('#CasosGestion_PorcentajeAvance').dxSlider({
        min: 0,
        max: 100,
        value: 0,
        tooltip: {
            enabled: true,
            format(value) {
                return `${value}%`;
            },
            showMode: 'always',
            position: 'bottom',
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_IntPorAvance = e.value;

            // Cambiar color barra de progreso
            if(Datos_Eventos_IntPorAvance == 100) {
                $("#CasosGestion_PorcentajeAvance .dx-slider-range.dx-slider-range-visible").css({"background": "green", "border-color": "green"});
                $("#CasosGestion_PorcentajeAvance .dx-slider-range.dx-slider-range-visible .dx-widget.dx-slider-handle").css("background-color", "green");
            } else {
                $("#CasosGestion_PorcentajeAvance .dx-slider-range.dx-slider-range-visible").css({"background": "", "border-color": ""});
                $("#CasosGestion_PorcentajeAvance .dx-slider-range.dx-slider-range-visible .dx-widget.dx-slider-handle").css("background-color", "");
            }
        },
    }).dxSlider('instance');





    /*
        $('#txtEventos_StrTipoEventoI').dxTextBox({
            tabIndex: codpermiso_Casos + '14',
            accessKey:'Eventos_StrTipoEventoI',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_StrTipoEventoI = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_StrTipoEventoI == '' || Datos_Eventos_StrTipoEventoI == null){
                    $('#txtEventos_StrTipoEventoI').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'StrTipoEventoI requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'StrTipoEventoI', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'StrTipoEventoI requerido(a)'
            },
            ]
        });  
    
        $('#txtEventos_IntEmpresa').dxTextBox({
            tabIndex: codpermiso_Casos + '1',
            accessKey:'Eventos_IntEmpresa',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_IntEmpresa = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_IntEmpresa == '' || Datos_Eventos_IntEmpresa == null){
                    $('#txtEventos_IntEmpresa').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'IntEmpresa requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'IntEmpresa', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'IntEmpresa requerido(a)'
            },
            ]
        });
    
        $('#txtEventos_IntTransaccion').dxTextBox({
            tabIndex: codpermiso_Casos + '2',
            accessKey:'Eventos_IntTransaccion',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_IntTransaccion = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_IntTransaccion == '' || Datos_Eventos_IntTransaccion == null){
                    $('#txtEventos_IntTransaccion').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'IntTransaccion requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'IntTransaccion', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'IntTransaccion requerido(a)'
            },
            ]
        });
    
        $('#txtEventos_IntDocumento').dxTextBox({
            tabIndex: codpermiso_Casos + '3',
            accessKey:'Eventos_IntDocumento',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_IntDocumento = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_IntDocumento == '' || Datos_Eventos_IntDocumento == null){
                    $('#txtEventos_IntDocumento').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'IntDocumento requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'IntDocumento', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'IntDocumento requerido(a)'
            },
            ]
        });
    
        $('#txtEventos_DatFecha').dxTextBox({
            tabIndex: codpermiso_Casos + '4',
            accessKey:'Eventos_DatFecha',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_DatFecha = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_DatFecha == '' || Datos_Eventos_DatFecha == null){
                    $('#txtEventos_DatFecha').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'DatFecha requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'DatFecha', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'DatFecha requerido(a)'
            },
            ]
        });    
    
        $('#txtEventos_Oportunidad').dxTextBox({
            tabIndex: codpermiso_Casos + '6',
            accessKey:'Eventos_Oportunidad',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_Oportunidad = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_Oportunidad == '' || Datos_Eventos_Oportunidad == null){
                    $('#txtEventos_Oportunidad').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'Oportunidad requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'Oportunidad', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'Oportunidad requerido(a)'
            },
            ]
        });    
    
        $('#txtEventos_StrRecibio').dxTextBox({
            tabIndex: codpermiso_Casos + '8',
            accessKey:'Eventos_StrRecibio',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_StrRecibio = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_StrRecibio == '' || Datos_Eventos_StrRecibio == null){
                    $('#txtEventos_StrRecibio').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'StrRecibio requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'StrRecibio', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'StrRecibio requerido(a)'
            },
            ]
        });
    
        $('#txtEventos_StrAtendio').dxTextBox({
            tabIndex: codpermiso_Casos + '9',
            accessKey:'Eventos_StrAtendio',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_StrAtendio = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_StrAtendio == '' || Datos_Eventos_StrAtendio == null){
                    $('#txtEventos_StrAtendio').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'StrAtendio requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'StrAtendio', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'StrAtendio requerido(a)'
            },
            ]
        });    
    
        $('#txtEventos_StrUsuarioCerro').dxTextBox({
            tabIndex: codpermiso_Casos + '11',
            accessKey:'Eventos_StrUsuarioCerro',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_StrUsuarioCerro = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_StrUsuarioCerro == '' || Datos_Eventos_StrUsuarioCerro == null){
                    $('#txtEventos_StrUsuarioCerro').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'StrUsuarioCerro requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'StrUsuarioCerro', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'StrUsuarioCerro requerido(a)'
            },
            ]
        });
    
        $('#txtEventos_DatFechaSol').dxTextBox({
            tabIndex: codpermiso_Casos + '12',
            accessKey:'Eventos_DatFechaSol',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_DatFechaSol = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_DatFechaSol == '' || Datos_Eventos_DatFechaSol == null){
                    $('#txtEventos_DatFechaSol').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'DatFechaSol requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'DatFechaSol', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'DatFechaSol requerido(a)'
            },
            ]
        });           
    
        $('#txtEventos_DatFechaDiagnostico').dxTextBox({
            tabIndex: codpermiso_Casos + '17',
            accessKey:'Eventos_DatFechaDiagnostico',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_DatFechaDiagnostico = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_DatFechaDiagnostico == '' || Datos_Eventos_DatFechaDiagnostico == null){
                    $('#txtEventos_DatFechaDiagnostico').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'DatFechaDiagnostico requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'DatFechaDiagnostico', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'DatFechaDiagnostico requerido(a)'
            },
            ]
        });
    
        $('#txtEventos_DatFechaCerro').dxTextBox({
            tabIndex: codpermiso_Casos + '18',
            accessKey:'Eventos_DatFechaCerro',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_DatFechaCerro = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_DatFechaCerro == '' || Datos_Eventos_DatFechaCerro == null){
                    $('#txtEventos_DatFechaCerro').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'DatFechaCerro requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'DatFechaCerro', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'DatFechaCerro requerido(a)'
            },
            ]
        });
    
        $('#txtEventos_DatFechaUltAct').dxTextBox({
            tabIndex: codpermiso_Casos + '19',
            accessKey:'Eventos_DatFechaUltAct',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_DatFechaUltAct = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_DatFechaUltAct == '' || Datos_Eventos_DatFechaUltAct == null){
                    $('#txtEventos_DatFechaUltAct').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'DatFechaUltAct requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'DatFechaUltAct', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'DatFechaUltAct requerido(a)'
            },
            ]
        });          
    
        $('#txtEventos_StrTiempo').dxTextBox({
            tabIndex: codpermiso_Casos + '27',
            accessKey:'Eventos_StrTiempo',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_StrTiempo = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_StrTiempo == '' || Datos_Eventos_StrTiempo == null){
                    $('#txtEventos_StrTiempo').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'StrTiempo requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'StrTiempo', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'StrTiempo requerido(a)'
            },
            ]
        });
    
        $('#txtEventos_IntValor').dxTextBox({
            tabIndex: codpermiso_Casos + '28',
            accessKey:'Eventos_IntValor',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_IntValor = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_IntValor == '' || Datos_Eventos_IntValor == null){
                    $('#txtEventos_IntValor').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'IntValor requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'IntValor', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'IntValor requerido(a)'
            },
            ]
        });
    
        $('#txtEventos_IntActualizado').dxTextBox({
            tabIndex: codpermiso_Casos + '29',
            accessKey:'Eventos_IntActualizado',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_IntActualizado = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_IntActualizado == '' || Datos_Eventos_IntActualizado == null){
                    $('#txtEventos_IntActualizado').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'IntActualizado requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'IntActualizado', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'IntActualizado requerido(a)'
            },
            ]
        });
    
        $('#txtEventos_IntPrioridad').dxTextBox({
            tabIndex: codpermiso_Casos + '30',
            accessKey:'Eventos_IntPrioridad',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_IntPrioridad = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_IntPrioridad == '' || Datos_Eventos_IntPrioridad == null){
                    $('#txtEventos_IntPrioridad').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'IntPrioridad requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'IntPrioridad', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'IntPrioridad requerido(a)'
            },
            ]
        });             
    
        $('#txtEventos_IntReqAccion').dxTextBox({
            tabIndex: codpermiso_Casos + '35',
            accessKey:'Eventos_IntReqAccion',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_IntReqAccion = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_IntReqAccion == '' || Datos_Eventos_IntReqAccion == null){
                    $('#txtEventos_IntReqAccion').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'IntReqAccion requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'IntReqAccion', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'IntReqAccion requerido(a)'
            },
            ]
        });
    
        $('#txtEventos_IntAccion').dxTextBox({
            tabIndex: codpermiso_Casos + '36',
            accessKey:'Eventos_IntAccion',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_IntAccion = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_IntAccion == '' || Datos_Eventos_IntAccion == null){
                    $('#txtEventos_IntAccion').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'IntAccion requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'IntAccion', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'IntAccion requerido(a)'
            },
            ]
        });
    
        $('#txtEventos_IntSatisfaccion').dxTextBox({
            tabIndex: codpermiso_Casos + '37',
            accessKey:'Eventos_IntSatisfaccion',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_IntSatisfaccion = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_IntSatisfaccion == '' || Datos_Eventos_IntSatisfaccion == null){
                    $('#txtEventos_IntSatisfaccion').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'IntSatisfaccion requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'IntSatisfaccion', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'IntSatisfaccion requerido(a)'
            },
            ]
        });
    
        $('#txtEventos_IntEnvioEmail').dxTextBox({
            tabIndex: codpermiso_Casos + '38',
            accessKey:'Eventos_IntEnvioEmail',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_IntEnvioEmail = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_IntEnvioEmail == '' || Datos_Eventos_IntEnvioEmail == null){
                    $('#txtEventos_IntEnvioEmail').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'IntEnvioEmail requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'IntEnvioEmail', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'IntEnvioEmail requerido(a)'
            },
            ]
        });
    
        $('#txtEventos_IntEventoOrigen').dxTextBox({
            tabIndex: codpermiso_Casos + '39',
            accessKey:'Eventos_IntEventoOrigen',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_IntEventoOrigen = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_IntEventoOrigen == '' || Datos_Eventos_IntEventoOrigen == null){
                    $('#txtEventos_IntEventoOrigen').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'IntEventoOrigen requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'IntEventoOrigen', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'IntEventoOrigen requerido(a)'
            },
            ]
        });    
    
        $('#txtEventos_StrParametro4').dxTextBox({
            tabIndex: codpermiso_Casos + '42',
            accessKey:'Eventos_StrParametro4',
            onValueChanged: function (data){
                // Obtener valor campo
                Datos_Eventos_StrParametro4 = data.value;
    
                // Validar campo vacío
                if (Datos_Eventos_StrParametro4 == '' || Datos_Eventos_StrParametro4 == null){
                    $('#txtEventos_StrParametro4').dxTextBox({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        //VERIFICAR LAS VALIDACIONES DEL CAMPO
                        validationRules: [
                        {
                            type: 'required',
                            message: 'StrParametro4 requerido(a)'
                        },
                        ]
                    });
                }
            },
            //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
            onFocusOut: function (data){
                if (Proceso == 'Nuevo'){
                    MaestroExiste_v2(AlmacenEventos, 'StrParametro4', data.component._changedValue, 'Eventos');
                }
            }
        }).dxValidator({validationGroup: ValidarGestionCasos,
            validationRules: [
            {
                type: 'required',
                message: 'StrParametro4 requerido(a)'
            },
            ]
        });           
    */
    


    // Botón Guardar
    $("#BtnGuardarEventos").dxButton({
        tabIndex: codpermiso_Casos+'43',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCasos,
        onClick: function (e) {
            /**
             * Validar campos vacíos antes de guardar caso
             */
            // Número de caso
            if (Datos_Casos_IntIdEvento === '' || Datos_Casos_IntIdEvento == null){
                $('#CasosGestion_Caso').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Caso requerido(a)'
                        },
                    ]
                });
            }

            // Tercero
            if (Datos_Eventos_StrTercero === '' || Datos_Eventos_StrTercero == null){
                $('#CasosGestion_Tercero').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Tercero requerido(a)'
                        },
                    ]
                });
            }

            // Diágnostico
            if (Datos_Eventos_StrDiagnostico === '' || Datos_Eventos_StrDiagnostico == null){
                $('#CasosGestion_Diagnostico').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Diágnostico requerido(a)'
                        },
                    ]
                });
            }

            // Causa
            if (Datos_Eventos_StrCausa === '' || Datos_Eventos_StrCausa == null){
                $('#CasosGestion_Causa').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Causa requerido(a)'
                        },
                    ]
                });
            }

            // Tipo
            if (Datos_Eventos_StrTipoEvento === '' || Datos_Eventos_StrTipoEvento == null){
                $('#CasosGestion_Tipo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Tipo requerido(a)'
                        },
                    ]
                });
            }

            // Estado
            if (Datos_Eventos_IntEstado === '' || Datos_Eventos_IntEstado == null){
                $('#CasosGestion_Estado').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Estado requerido(a)'
                        },
                    ]
                });
            }

            // Nivel
            if (Datos_Eventos_IntNivel === '' || Datos_Eventos_IntNivel == null){
                $('#CasosGestion_Nivel').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Nivel requerido(a)'
                        },
                    ]
                });
            }

            // Referencia
            if (Datos_Eventos_StrReferencia === '' || Datos_Eventos_StrReferencia == null){
                $('#CasosGestion_Referencia').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Referencia requerido(a)'
                        },
                    ]
                });
            }

            // Asignado
            if (Datos_Eventos_StrUsuarioAsignado === '' || Datos_Eventos_StrUsuarioAsignado == null){
                $('#CasosGestion_UsuarioAsignado').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Usuario requerido(a)'
                        },
                    ]
                });
            }

            // Área
            if (Datos_Eventos_StrArea === '' || Datos_Eventos_StrArea == null){
                $('#CasosGestion_Area').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Área requerido(a)'
                        },
                    ]
                });
            }

            // Versión
            if (Datos_Eventos_StrVersion === '' || Datos_Eventos_StrVersion == null){
                $('#CasosGestion_Version').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Versión requerido(a)'
                        },
                    ]
                });
            }




            /*
                        // Validar campo vacío
                        if (Datos_Eventos_IntEmpresa == '' || Datos_Eventos_IntEmpresa == null){
                            $('#txtEventos_IntEmpresa').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'IntEmpresa requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_IntTransaccion == '' || Datos_Eventos_IntTransaccion == null){
                            $('#txtEventos_IntTransaccion').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'IntTransaccion requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_IntDocumento == '' || Datos_Eventos_IntDocumento == null){
                            $('#txtEventos_IntDocumento').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'IntDocumento requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_DatFecha == '' || Datos_Eventos_DatFecha == null){
                            $('#txtEventos_DatFecha').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'DatFecha requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_Oportunidad == '' || Datos_Eventos_Oportunidad == null){
                            $('#txtEventos_Oportunidad').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'Oportunidad requerido(a)'
                                },
                                ]
                            });
                        }            
            
                        // Validar campo vacío
                        if (Datos_Eventos_StrRecibio == '' || Datos_Eventos_StrRecibio == null){
                            $('#txtEventos_StrRecibio').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'StrRecibio requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_StrAtendio == '' || Datos_Eventos_StrAtendio == null){
                            $('#txtEventos_StrAtendio').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'StrAtendio requerido(a)'
                                },
                                ]
                            });
                        }            
            
                        // Validar campo vacío
                        if (Datos_Eventos_StrUsuarioCerro == '' || Datos_Eventos_StrUsuarioCerro == null){
                            $('#txtEventos_StrUsuarioCerro').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'StrUsuarioCerro requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_DatFechaSol == '' || Datos_Eventos_DatFechaSol == null){
                            $('#txtEventos_DatFechaSol').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'DatFechaSol requerido(a)'
                                },
                                ]
                            });
                        }            
            
                        // Validar campo vacío
                        if (Datos_Eventos_StrTipoEventoI == '' || Datos_Eventos_StrTipoEventoI == null){
                            $('#txtEventos_StrTipoEventoI').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'StrTipoEventoI requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_DatFechaDiagnostico == '' || Datos_Eventos_DatFechaDiagnostico == null){
                            $('#txtEventos_DatFechaDiagnostico').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'DatFechaDiagnostico requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_DatFechaCerro == '' || Datos_Eventos_DatFechaCerro == null){
                            $('#txtEventos_DatFechaCerro').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'DatFechaCerro requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_DatFechaUltAct == '' || Datos_Eventos_DatFechaUltAct == null){
                            $('#txtEventos_DatFechaUltAct').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'DatFechaUltAct requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_StrTiempo == '' || Datos_Eventos_StrTiempo == null){
                            $('#txtEventos_StrTiempo').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'StrTiempo requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_IntValor == '' || Datos_Eventos_IntValor == null){
                            $('#txtEventos_IntValor').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'IntValor requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_IntActualizado == '' || Datos_Eventos_IntActualizado == null){
                            $('#txtEventos_IntActualizado').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'IntActualizado requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_IntPrioridad == '' || Datos_Eventos_IntPrioridad == null){
                            $('#txtEventos_IntPrioridad').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'IntPrioridad requerido(a)'
                                },
                                ]
                            });
                        }            
            
                        // Validar campo vacío
                        if (Datos_Eventos_IntReqAccion == '' || Datos_Eventos_IntReqAccion == null){
                            $('#txtEventos_IntReqAccion').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'IntReqAccion requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_IntAccion == '' || Datos_Eventos_IntAccion == null){
                            $('#txtEventos_IntAccion').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'IntAccion requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_IntSatisfaccion == '' || Datos_Eventos_IntSatisfaccion == null){
                            $('#txtEventos_IntSatisfaccion').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'IntSatisfaccion requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_IntEnvioEmail == '' || Datos_Eventos_IntEnvioEmail == null){
                            $('#txtEventos_IntEnvioEmail').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'IntEnvioEmail requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_IntEventoOrigen == '' || Datos_Eventos_IntEventoOrigen == null){
                            $('#txtEventos_IntEventoOrigen').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'IntEventoOrigen requerido(a)'
                                },
                                ]
                            });
                        }
            
                        // Validar campo vacío
                        if (Datos_Eventos_StrParametro4 == '' || Datos_Eventos_StrParametro4 == null){
                            $('#txtEventos_StrParametro4').dxTextBox({}).dxValidator({
                                validationGroup: ValidarGestionCasos,
                                //VERIFICAR LAS VALIDACIONES DEL CAMPO
                                validationRules: [
                                {
                                    type: 'required',
                                    message: 'StrParametro4 requerido(a)'
                                },
                                ]
                            });
                        }            
            */
			
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarEventos();
            }
        }
    });

    // Guardar Eventos
    function GuardarEventos() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjEventos = ({
                IntIdEvento: Datos_Casos_IntIdEvento,                
                StrTercero: Datos_Eventos_StrTercero,
                StrSolicito: Datos_Eventos_StrSolicito,
                StrDescripcion: Datos_Eventos_StrDescripcion,
                StrDiagnostico: Datos_Eventos_StrDiagnostico,
                StrCausa: Datos_Eventos_StrCausa,
                StrTipoEvento: Datos_Eventos_StrTipoEvento,
                IntEstado: Datos_Eventos_IntEstado,
                IntNivel: Datos_Eventos_IntNivel,
                StrUsuarioAsignado: Datos_Eventos_StrUsuarioAsignado,
                StrArea: Datos_Eventos_StrArea,
                StrVersion: Datos_Eventos_StrVersion,
                StrSolucion: Datos_Eventos_StrSolucion,
                DatFechaInicio: Datos_Eventos_DatFechaInicio,
                DatFechaProy: Datos_Eventos_DatFechaProy,
                DatFecha2: Datos_Eventos_DatFecha2,
                DatFecha3: Datos_Eventos_DatFecha3,
                DatFecha4: Datos_Eventos_DatFecha4,                

                IntPorAvance: Datos_Eventos_IntPorAvance,


                IntEmpresa: Datos_Eventos_IntEmpresa,
                IntTransaccion: Datos_Eventos_IntTransaccion,
                IntDocumento: Datos_Eventos_IntDocumento,
                DatFecha: Datos_Eventos_DatFecha,
                Oportunidad: Datos_Eventos_Oportunidad,
                StrRecibio: Datos_Eventos_StrRecibio,
                StrAtendio: Datos_Eventos_StrAtendio,
                StrUsuarioCerro: Datos_Eventos_StrUsuarioCerro,
                DatFechaSol: Datos_Eventos_DatFechaSol,
                StrReferencia: Datos_Eventos_StrReferencia,
                StrTipoEventoI: Datos_Eventos_StrTipoEventoI,
                DatFechaDiagnostico: Datos_Eventos_DatFechaDiagnostico,
                DatFechaCerro: Datos_Eventos_DatFechaCerro,
                DatFechaUltAct: Datos_Eventos_DatFechaUltAct,
                StrTiempo: Datos_Eventos_StrTiempo,
                IntValor: Datos_Eventos_IntValor,
                IntActualizado: Datos_Eventos_IntActualizado,
                IntPrioridad: Datos_Eventos_IntPrioridad,                
                IntReqAccion: Datos_Eventos_IntReqAccion,
                IntAccion: Datos_Eventos_IntAccion,
                IntSatisfaccion: Datos_Eventos_IntSatisfaccion,
                IntEnvioEmail: Datos_Eventos_IntEnvioEmail,
                IntEventoOrigen: Datos_Eventos_IntEventoOrigen,                
                StrParametro4: Datos_Eventos_StrParametro4,
            });

            SrvEventos.Guardar(ObjEventos).then(function (data) {
                data = data.Datos;
                var NuevaEventos = [{
                    IntIdEvento: data.IntIdEvento,
                    IntEmpresa: data.IntEmpresa,
                    IntTransaccion: data.IntTransaccion,
                    IntDocumento: data.IntDocumento,
                    DatFecha: data.DatFecha,
                    StrTercero: data.StrTercero,
                    Oportunidad: data.Oportunidad,
                    StrSolicito: data.StrSolicito,
                    StrRecibio: data.StrRecibio,
                    StrAtendio: data.StrAtendio,
                    StrUsuarioAsignado: data.StrUsuarioAsignado,
                    StrUsuarioCerro: data.StrUsuarioCerro,
                    DatFechaSol: data.DatFechaSol,
                    StrReferencia: data.StrReferencia,
                    StrTipoEventoI: data.StrTipoEventoI,
                    StrDescripcion: data.StrDescripcion,
                    StrDiagnostico: data.StrDiagnostico,
                    DatFechaDiagnostico: data.DatFechaDiagnostico,
                    DatFechaCerro: data.DatFechaCerro,
                    DatFechaUltAct: data.DatFechaUltAct,
                    DatFechaProy: data.DatFechaProy,
                    DatFecha2: data.DatFecha2,
                    DatFecha3: data.DatFecha3,
                    DatFecha4: data.DatFecha4,
                    StrSolucion: data.StrSolucion,
                    StrCausa: data.StrCausa,
                    StrArea: data.StrArea,
                    StrTiempo: data.StrTiempo,
                    IntValor: data.IntValor,
                    IntActualizado: data.IntActualizado,
                    IntPrioridad: data.IntPrioridad,
                    StrTipoEvento: data.StrTipoEvento,
                    IntNivel: data.IntNivel,
                    IntEstado: data.IntEstado,
                    StrVersion: data.StrVersion,
                    IntReqAccion: data.IntReqAccion,
                    IntAccion: data.IntAccion,
                    IntSatisfaccion: data.IntSatisfaccion,
                    IntEnvioEmail: data.IntEnvioEmail,
                    IntEventoOrigen: data.IntEventoOrigen,
                    DatFechaInicio: data.DatFechaInicio,
                    StrParametro4: data.StrParametro4,
                    IntPorAvance: data.IntPorAvance,

                }];

                CodigoCasosGlobal = data.IdSeguridad;
                $rootScope.cargarEventos(NuevaEventos);
                FocoRegistro(data.IdSeguridad);
                //$("#gridEventos").dxDataGrid("instance").refresh();
                //$("#gridEventos").dxDataGrid("instance").focus();

                EventosIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }
			, function (response) {
			    $('#Eventos_IdSeguridad').focus();
			}
			);
        }

        //Editar
        if (Proceso == "Editar") {

            var ObjEventos = ({
                IntIdEvento: Datos_Casos_IntIdEvento,
                StrTercero: Datos_Eventos_StrTercero,
                StrSolicito: Datos_Eventos_StrSolicito,
                StrDescripcion: Datos_Eventos_StrDescripcion,
                StrDiagnostico: Datos_Eventos_StrDiagnostico,
                StrCausa: Datos_Eventos_StrCausa,
                StrTipoEvento: Datos_Eventos_StrTipoEvento,
                IntEstado: Datos_Eventos_IntEstado,
                IntNivel: Datos_Eventos_IntNivel,
                StrUsuarioAsignado: Datos_Eventos_StrUsuarioAsignado,
                StrArea: Datos_Eventos_StrArea,
                StrVersion: Datos_Eventos_StrVersion,
                StrSolucion: Datos_Eventos_StrSolucion,
                DatFechaInicio: Datos_Eventos_DatFechaInicio,
                DatFechaProy: Datos_Eventos_DatFechaProy,
                DatFecha2: Datos_Eventos_DatFecha2,
                DatFecha3: Datos_Eventos_DatFecha3,
                DatFecha4: Datos_Eventos_DatFecha4,

                IntPorAvance: Datos_Eventos_IntPorAvance,

                IntEmpresa: Datos_Eventos_IntEmpresa,
                IntTransaccion: Datos_Eventos_IntTransaccion,
                IntDocumento: Datos_Eventos_IntDocumento,
                DatFecha: Datos_Eventos_DatFecha,
                Oportunidad: Datos_Eventos_Oportunidad,
                StrRecibio: Datos_Eventos_StrRecibio,
                StrAtendio: Datos_Eventos_StrAtendio,
                StrUsuarioCerro: Datos_Eventos_StrUsuarioCerro,
                DatFechaSol: Datos_Eventos_DatFechaSol,
                StrReferencia: Datos_Eventos_StrReferencia,
                StrTipoEventoI: Datos_Eventos_StrTipoEventoI,
                DatFechaDiagnostico: Datos_Eventos_DatFechaDiagnostico,
                DatFechaCerro: Datos_Eventos_DatFechaCerro,
                DatFechaUltAct: Datos_Eventos_DatFechaUltAct,
                StrTiempo: Datos_Eventos_StrTiempo,
                IntValor: Datos_Eventos_IntValor,
                IntActualizado: Datos_Eventos_IntActualizado,
                IntPrioridad: Datos_Eventos_IntPrioridad,
                IntReqAccion: Datos_Eventos_IntReqAccion,
                IntAccion: Datos_Eventos_IntAccion,
                IntSatisfaccion: Datos_Eventos_IntSatisfaccion,
                IntEnvioEmail: Datos_Eventos_IntEnvioEmail,
                IntEventoOrigen: Datos_Eventos_IntEventoOrigen,                
                StrParametro4: Datos_Eventos_StrParametro4,
            });

            SrvEventos.Editar(ObjEventos, CodigoCasosGlobal).then(function (data) {
                data = data.Datos;
                var EventosActualizada = {
                    IntIdEvento: data.IntIdEvento,
                    IntEmpresa: data.IntEmpresa,
                    IntTransaccion: data.IntTransaccion,
                    IntDocumento: data.IntDocumento,
                    DatFecha: data.DatFecha,
                    StrTercero: data.StrTercero,
                    Oportunidad: data.Oportunidad,
                    StrSolicito: data.StrSolicito,
                    StrRecibio: data.StrRecibio,
                    StrAtendio: data.StrAtendio,
                    StrUsuarioAsignado: data.StrUsuarioAsignado,
                    StrUsuarioCerro: data.StrUsuarioCerro,
                    DatFechaSol: data.DatFechaSol,
                    StrReferencia: data.StrReferencia,
                    StrTipoEventoI: data.StrTipoEventoI,
                    StrDescripcion: data.StrDescripcion,
                    StrDiagnostico: data.StrDiagnostico,
                    DatFechaDiagnostico: data.DatFechaDiagnostico,
                    DatFechaCerro: data.DatFechaCerro,
                    DatFechaUltAct: data.DatFechaUltAct,
                    DatFechaProy: data.DatFechaProy,
                    DatFecha2: data.DatFecha2,
                    DatFecha3: data.DatFecha3,
                    DatFecha4: data.DatFecha4,
                    StrSolucion: data.StrSolucion,
                    StrCausa: data.StrCausa,
                    StrArea: data.StrArea,
                    StrTiempo: data.StrTiempo,
                    IntValor: data.IntValor,
                    IntActualizado: data.IntActualizado,
                    IntPrioridad: data.IntPrioridad,
                    StrTipoEvento: data.StrTipoEvento,
                    IntNivel: data.IntNivel,
                    IntEstado: data.IntEstado,
                    StrVersion: data.StrVersion,
                    IntReqAccion: data.IntReqAccion,
                    IntAccion: data.IntAccion,
                    IntSatisfaccion: data.IntSatisfaccion,
                    IntEnvioEmail: data.IntEnvioEmail,
                    IntEventoOrigen: data.IntEventoOrigen,
                    DatFechaInicio: data.DatFechaInicio,
                    StrParametro4: data.StrParametro4,
                    IntPorAvance: data.IntPorAvance,

                };

                //Si solo cambio datos de la Eventos, entonces solo hacemos update
                AlmacenEventos.push([{
                    type: "update",
                    key: CodigoCasosGlobal,
                    data: EventosActualizada
                }]);

                CodigoCasosGlobal = data.IdSeguridad;
                Casos_LimpiarFormularioGestion();
                FocoRegistro(data.IdSeguridad);
                //$("#gridEventos").dxDataGrid("instance").refresh();
                //$("#gridEventos").dxDataGrid("instance").focus();
                LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

                EventosIrAConsulta();
            }, function (response) {
                $('#Eventos_IdSeguridad').focus();
            });
        }

    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridEventos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    // Nuevo
    $rootScope.nuevaEventos = function () {
        // Limpiar formulario
        Casos_LimpiarFormularioGestion();

        Proceso = "Nuevo";
		
        $('input[accesskey="Eventos_IdSeguridad"]').attr('id', 'Eventos_IdSeguridad');
        $('#Eventos_IdSeguridad').focus();
    }

    // Editar
    $rootScope.editarCaso = function (data) {
        // Consultar lista de contactos del tercero
        SrvCasos.ContactosReferencia(data.StrTercero, data.StrReferencia).then(function (response) {
            let listaContactos = response.data;

            // Limpiar campo Solicita
            //Set_Eventos_StrSolicito(null, false);
            $("#CasosGestion_Solicito").dxSelectBox({ value: null });

            // Limpiar lista de contactos
            //CasosGestion_Solicito.option('items', null);
            $("#CasosGestion_Solicito").dxSelectBox({ dataSource: null });
            $("#CasosGestion_Solicito").dxSelectBox('instance').option('items', null);
            
            // Actualizar lista Solicita
            CasosGestion_Solicito.option('items', listaContactos);            

            //// Si no se obtuvieron contactos, cambiar texto de la lista
            //if(response.data.length == 0){
            //    $("#Casos_Solicito").dxSelectBox({ noDataText: 'No se encontrarón contactos para el tercero y la referencia seleccionada.' });
            //}

            // Obtener nombre completo de quien solicitó el caso
            const StrSolicito = data.StrSolicito;

            // Validar si texto ingresado está vacío
            if(StrSolicito == null || StrSolicito == ""){
                if(listaContactos){
                    // Agrupar contactos
                    const sCasosGestion_Solicito = new DevExpress.data.DataSource({
                        store: {
                            type: 'array',
                            data: listaContactos,
                            key: 'IdSeguridad',
                        },
                        group: 'tipo',
                    });

                    $("#CasosGestion_Solicito").dxSelectBox({
                        dataSource: sCasosGestion_Solicito,
                        grouped: true,
                    });
                }

                return;
            }

            // Crear objeto del nuevo Contacto
            var ObjSolicitoCaso = ({
                StrNombres: '',
                StrApellidos: '',
                tipo: 'Actual',
                //IdSeguridad: '',
            });

            // Crear objeto separado por espacio
            let nuevoContacto = StrSolicito.split(' ');

            // Obtener nombre
            let nombreNuevoContacto = nuevoContacto[0];
            
            // Obtener apellidos
            let apellidosNuevoContacto = nuevoContacto[1] ? nuevoContacto[1] + (nuevoContacto[2] ? ' ' + nuevoContacto[2] : '') : '';

            // Actualizar datos contacto
            ObjSolicitoCaso.StrNombres = nombreNuevoContacto;
            ObjSolicitoCaso.StrApellidos = apellidosNuevoContacto;
            ObjSolicitoCaso.StrTercero = Datos_Eventos_StrTercero;
            //ObjSolicitoCaso.IdSeguridad = response.data[0].IdSeguridad;

            const currentItems = CasosGestion_Solicito.option('items');
            //const isItemInDataSource = currentItems.some((item) => item.IdSeguridad === ObjSolicitoCaso.IdSeguridad);
            
            //if (!isItemInDataSource) {
            //if (!ObjSolicitoCaso.IdSeguridad) {
            // Agregar registro a la lista de objeto
            currentItems.unshift(ObjSolicitoCaso);

            // Actualizar lista
            CasosGestion_Solicito.option('items', currentItems);
            
            //// Seleccionar registro en la lista
            //CasosGestion_Solicito.customItem = ObjSolicitoCaso;
            //}            

            // Agrupar contactos
            const storeCasosGestion_Solicito = new DevExpress.data.DataSource({
                store: {
                    type: 'array',
                    data: currentItems,
                    key: 'IdSeguridad',
                },
                group: 'tipo',
            });

            $("#CasosGestion_Solicito").dxSelectBox({
                dataSource: storeCasosGestion_Solicito,
                grouped: true,
            });

            //$("#CasosGestion_Solicito").dxSelectBox({ value: ({StrNombres: 'Walter', StrApellidos: 'Rodrigues'}) });
            Set_Eventos_StrSolicito(ObjSolicitoCaso, false);
        });

        CodigoCasosGlobal = data.IdSeguridad;
        Set_Eventos_IntIdEvento(data.IntIdEvento, false);        
        Set_Eventos_StrTercero(data.StrTercero, true);                      // Se carga deshabilitado porque no se debe cambiar el Tercero del caso después de creado.
        Set_Eventos_StrDescripcion(data.StrDescripcion, false);
        Set_Eventos_StrDiagnostico(data.StrDiagnostico, false);
        Set_Eventos_StrCausa(data.StrCausa, false);
        Set_Eventos_StrTipoEvento(data.StrTipoEvento, false);
        Set_Eventos_IntEstado(data.IntEstado, false);
        Set_Eventos_IntNivel(data.IntNivel, false);
        Set_Eventos_StrReferencia(data.StrReferencia, false);
        Set_Eventos_StrUsuarioAsignado(data.StrUsuarioAsignado, false);
        Set_Eventos_StrArea(data.StrArea, false);
        Set_Eventos_StrVersion(data.StrVersion, false);
        Set_Eventos_StrSolucion(data.StrSolucion, false);
        Set_Eventos_DatFechaInicio(data.DatFechaInicio, false);
        Set_Eventos_DatFechaProy(data.DatFechaProy, false);
        Set_Eventos_DatFecha2(data.DatFecha2, false);
        Set_Eventos_DatFecha3(data.DatFecha3, false);
        Set_Eventos_DatFecha4(data.DatFecha4, false);

        Set_Eventos_IntPorAvance(data.IntPorAvance, false);


        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        /*
        Set_Eventos_IntEmpresa(data.IntEmpresa, true);
        Set_Eventos_IntTransaccion(data.IntTransaccion, true);
        Set_Eventos_IntDocumento(data.IntDocumento, true);
        Set_Eventos_DatFecha(data.DatFecha, true);
        Set_Eventos_Oportunidad(data.Oportunidad, true);
        Set_Eventos_StrRecibio(data.StrRecibio, true);
        Set_Eventos_StrAtendio(data.StrAtendio, true);
        Set_Eventos_StrUsuarioCerro(data.StrUsuarioCerro, true);
        Set_Eventos_DatFechaSol(data.DatFechaSol, true);
        Set_Eventos_StrTipoEventoI(data.StrTipoEventoI, true);
        Set_Eventos_DatFechaDiagnostico(data.DatFechaDiagnostico, true);
        Set_Eventos_DatFechaCerro(data.DatFechaCerro, true);
        Set_Eventos_DatFechaUltAct(data.DatFechaUltAct, true);
        Set_Eventos_StrTiempo(data.StrTiempo, true);
        Set_Eventos_IntValor(data.IntValor, true);
        Set_Eventos_IntActualizado(data.IntActualizado, true);
        Set_Eventos_IntPrioridad(data.IntPrioridad, true);        
        Set_Eventos_IntReqAccion(data.IntReqAccion, true);
        Set_Eventos_IntAccion(data.IntAccion, true);
        Set_Eventos_IntSatisfaccion(data.IntSatisfaccion, true);
        Set_Eventos_IntEnvioEmail(data.IntEnvioEmail, true);
        Set_Eventos_IntEventoOrigen(data.IntEventoOrigen, true);        
        Set_Eventos_StrParametro4(data.StrParametro4, true);        
        */

        Proceso = "Editar";
      
        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="CONTROLADOR_CAMPO"]').attr('id', 'CONTROLADOR_CAMPO');
        $('#CONTROLADOR_CAMPO').focus();
    }

    // Consultar caso por medio del código
    $rootScope.consultarCaso = function (codigo_caso) {
        // Obtener casos
        SrvCasos.ObtenerPorCodigo(codigo_caso).then(function (caso) {
            // Mostrar mensaje si no se obtuvieron datos
            if(caso == null){
                LoadSwalBasic('error', 'Notificación', "Lo sentimos, no encontramos el caso #" + codigo_caso + ".", 'btn btn-danger', 'Aceptar');
                
                return;
            }

            // Actualizar formulario de gestión con los datos del caso
            $rootScope.editarCaso(caso.Datos);
        });
    }

    // Función para limpiar el formulario de gestión de casos
    Casos_LimpiarFormularioGestion = function () {
        Set_Eventos_IntIdEvento(null, false);
        Set_Eventos_StrTercero(null, false);
        Set_Eventos_StrSolicito(null, false);
        Set_Eventos_StrDescripcion(null, false);
        Set_Eventos_StrDiagnostico(null, false);
        Set_Eventos_StrCausa(null, false);
        Set_Eventos_StrTipoEvento(null, false);
        Set_Eventos_IntEstado(null, false);
        Set_Eventos_IntNivel(null, false);
        Set_Eventos_StrReferencia(null, false);
        Set_Eventos_StrUsuarioAsignado(null, false);
        Set_Eventos_StrArea(null, false);
        Set_Eventos_StrVersion(null, false);
        Set_Eventos_StrSolucion(null, false);
        Set_Eventos_DatFechaInicio(null, false);
        Set_Eventos_DatFechaProy(null, false);
        Set_Eventos_DatFecha2(null, false);
        Set_Eventos_DatFecha3(null, false);
        Set_Eventos_DatFecha4(null, false);   

        Set_Eventos_IntPorAvance(null, false);


        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        /*
        Set_Eventos_IntEmpresa('', false);
        Set_Eventos_IntTransaccion('', false);
        Set_Eventos_IntDocumento('', false);
        Set_Eventos_DatFecha('', false);
        Set_Eventos_Oportunidad('', false);
        Set_Eventos_StrRecibio('', false);
        Set_Eventos_StrAtendio('', false);
        Set_Eventos_StrUsuarioCerro('', false);
        Set_Eventos_DatFechaSol('', false);
        Set_Eventos_StrTipoEventoI('', false);
        Set_Eventos_DatFechaDiagnostico('', false);
        Set_Eventos_DatFechaCerro('', false);
        Set_Eventos_DatFechaUltAct('', false);             
        Set_Eventos_StrTiempo('', false);
        Set_Eventos_IntValor('', false);
        Set_Eventos_IntActualizado('', false);
        Set_Eventos_IntPrioridad('', false);        
        Set_Eventos_IntReqAccion('', false);
        Set_Eventos_IntAccion('', false);
        Set_Eventos_IntSatisfaccion('', false);
        Set_Eventos_IntEnvioEmail('', false);
        Set_Eventos_IntEventoOrigen('', false);        
        Set_Eventos_StrParametro4('', false);        
        */

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    // Botón Cerrar
    $("#CasosGestion_BtnCerrar").dxButton({
        tabIndex: codpermiso_Casos+'44',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            // Mostrar grid con lista de casos
            CasosIrAConsulta();
        }
    });

    //document.addEventListener('keyup', function (evt) {
    //    //Validamos tecla F2 para actualizar
    //    if (evt.key == 'F2' && Editar == "visibility") {
    //        //Validamos si la clave primaria del maestro esta llena
    //        if (CodigoCasosGlobal != undefined && CodigoCasosGlobal != "") {
    //            AlmacenEventos.byKey(CodigoCasosGlobal).done(function (data) {
    //                EventosIrAGestion();
    //                $rootScope.editarCaso(data);
    //            }).fail(function (error) {
    //                console.log(error);
    //            });
    //        }
    //    }
    //});
});

/**
* Funciones para actualizar los valores de los campos del formulario
*/
// Número del caso
function Set_Eventos_IntIdEvento(IntIdEvento_Eventos, deshabilitado){
    $('#CasosGestion_Caso').dxNumberBox({value: IntIdEvento_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Tercero
function Set_Eventos_StrTercero(StrTercero_Eventos, deshabilitado){
    $('#CasosGestion_Tercero').dxLookup({value: StrTercero_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Solicita
function Set_Eventos_StrSolicito(StrSolicito_Eventos, deshabilitado){
    $('#CasosGestion_Solicito').dxSelectBox({value: StrSolicito_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Síntoma
function Set_Eventos_StrDescripcion(StrDescripcion_Eventos, deshabilitado){
    $('#CasosGestion_Sintoma').dxTextArea({value: StrDescripcion_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Diágnostico
function Set_Eventos_StrDiagnostico(StrDiagnostico_Eventos, deshabilitado){
    $('#CasosGestion_Diagnostico').dxLookup({value: StrDiagnostico_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Causa
function Set_Eventos_StrCausa(StrCausa_Eventos, deshabilitado){
    $('#CasosGestion_Causa').dxLookup({value: StrCausa_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Tipo
function Set_Eventos_StrTipoEvento(StrTipoEvento_Eventos, deshabilitado){
    $('#CasosGestion_Tipo').dxLookup({value: StrTipoEvento_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Estado
function Set_Eventos_IntEstado(IntEstado_Eventos, deshabilitado){
    $('#CasosGestion_Estado').dxLookup({value: IntEstado_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Nivel
function Set_Eventos_IntNivel(IntNivel_Eventos, deshabilitado){
    $('#CasosGestion_Nivel').dxLookup({value: IntNivel_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Referencia
function Set_Eventos_StrReferencia(StrReferencia_Eventos, deshabilitado){
    $('#CasosGestion_Referencia').dxLookup({value: StrReferencia_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Asignado
function Set_Eventos_StrUsuarioAsignado(StrUsuarioAsignado_Eventos, deshabilitado){
    $('#CasosGestion_UsuarioAsignado').dxLookup({value: StrUsuarioAsignado_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Área
function Set_Eventos_StrArea(StrArea_Eventos, deshabilitado){
    $('#CasosGestion_Area').dxLookup({value: StrArea_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Versión
function Set_Eventos_StrVersion(StrVersion_Eventos, deshabilitado){
    $('#CasosGestion_Version').dxLookup({value: StrVersion_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Solución
function Set_Eventos_StrSolucion(StrSolucion_Eventos, deshabilitado){
    $('#CasosGestion_Solucion').dxTextArea({value: StrSolucion_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Fecha de inicio
function Set_Eventos_DatFechaInicio(DatFechaInicio_Eventos, deshabilitado){
    $('#CasosGestion_FechaInicio').dxDateBox({value: DatFechaInicio_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Fecha 1
function Set_Eventos_DatFechaProy(DatFechaProy_Eventos, deshabilitado){
    $('#CasosGestion_Fecha1').dxDateBox({value: DatFechaProy_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Fecha 2
function Set_Eventos_DatFecha2(DatFecha2_Eventos, deshabilitado){
    $('#CasosGestion_Fecha2').dxDateBox({value: DatFecha2_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Fecha 3
function Set_Eventos_DatFecha3(DatFecha3_Eventos, deshabilitado){
    $('#CasosGestion_Fecha3').dxDateBox({value: DatFecha3_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
// Fecha 4
function Set_Eventos_DatFecha4(DatFecha4_Eventos, deshabilitado){
    $('#CasosGestion_Fecha4').dxDateBox({value: DatFecha4_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

// Avance
function Set_Eventos_IntPorAvance(IntPorAvance_Eventos, deshabilitado){
    $('#CasosGestion_PorcentajeAvance').dxSlider({value: IntPorAvance_Eventos, disabled: deshabilitado});
}



/*
function Set_Eventos_IntEmpresa(IntEmpresa_Eventos, deshabilitado){
    $('#txtEventos_IntEmpresa').dxTextBox({value: IntEmpresa_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_IntTransaccion(IntTransaccion_Eventos, deshabilitado){
    $('#txtEventos_IntTransaccion').dxTextBox({value: IntTransaccion_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_IntDocumento(IntDocumento_Eventos, deshabilitado){
    $('#txtEventos_IntDocumento').dxTextBox({value: IntDocumento_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_DatFecha(DatFecha_Eventos, deshabilitado){
    $('#txtEventos_DatFecha').dxTextBox({value: DatFecha_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_Oportunidad(Oportunidad_Eventos, deshabilitado){
    $('#txtEventos_Oportunidad').dxTextBox({value: Oportunidad_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_StrRecibio(StrRecibio_Eventos, deshabilitado){
    $('#txtEventos_StrRecibio').dxTextBox({value: StrRecibio_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_StrAtendio(StrAtendio_Eventos, deshabilitado){
    $('#txtEventos_StrAtendio').dxTextBox({value: StrAtendio_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_StrUsuarioCerro(StrUsuarioCerro_Eventos, deshabilitado){
    $('#txtEventos_StrUsuarioCerro').dxTextBox({value: StrUsuarioCerro_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_DatFechaSol(DatFechaSol_Eventos, deshabilitado){
    $('#txtEventos_DatFechaSol').dxTextBox({value: DatFechaSol_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_StrTipoEventoI(StrTipoEventoI_Eventos, deshabilitado){
    $('#txtEventos_StrTipoEventoI').dxTextBox({value: StrTipoEventoI_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_DatFechaDiagnostico(DatFechaDiagnostico_Eventos, deshabilitado){
    $('#txtEventos_DatFechaDiagnostico').dxTextBox({value: DatFechaDiagnostico_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_DatFechaCerro(DatFechaCerro_Eventos, deshabilitado){
    $('#txtEventos_DatFechaCerro').dxTextBox({value: DatFechaCerro_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_DatFechaUltAct(DatFechaUltAct_Eventos, deshabilitado){
    $('#txtEventos_DatFechaUltAct').dxTextBox({value: DatFechaUltAct_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_StrTiempo(StrTiempo_Eventos, deshabilitado){
    $('#txtEventos_StrTiempo').dxTextBox({value: StrTiempo_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_IntValor(IntValor_Eventos, deshabilitado){
    $('#txtEventos_IntValor').dxTextBox({value: IntValor_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_IntActualizado(IntActualizado_Eventos, deshabilitado){
    $('#txtEventos_IntActualizado').dxTextBox({value: IntActualizado_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_IntPrioridad(IntPrioridad_Eventos, deshabilitado){
    $('#txtEventos_IntPrioridad').dxTextBox({value: IntPrioridad_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_IntReqAccion(IntReqAccion_Eventos, deshabilitado){
    $('#txtEventos_IntReqAccion').dxTextBox({value: IntReqAccion_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_IntAccion(IntAccion_Eventos, deshabilitado){
    $('#txtEventos_IntAccion').dxTextBox({value: IntAccion_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_IntSatisfaccion(IntSatisfaccion_Eventos, deshabilitado){
    $('#txtEventos_IntSatisfaccion').dxTextBox({value: IntSatisfaccion_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_IntEnvioEmail(IntEnvioEmail_Eventos, deshabilitado){
    $('#txtEventos_IntEnvioEmail').dxTextBox({value: IntEnvioEmail_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_IntEventoOrigen(IntEventoOrigen_Eventos, deshabilitado){
    $('#txtEventos_IntEventoOrigen').dxTextBox({value: IntEventoOrigen_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_StrParametro4(StrParametro4_Eventos, deshabilitado){
    $('#txtEventos_StrParametro4').dxTextBox({value: StrParametro4_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}
*/

// Mostrar formulario para agregar caso
function CasosIrAgregar() {
    $("#PnlAgregarCasos").show();
    $("#PnlListaCasos").hide();
    $("#PnlGestionCasos").hide();
}

// Mostrar lista de Casos
function CasosIrAConsulta() {
    $("#PnlAgregarCasos").hide();
    $("#PnlListaCasos").show();
    $("#PnlGestionCasos").hide();
}

// Mostrar formulario de gestión de Caso
function CasosIrAGestion() {
    $("#PnlAgregarCasos").hide();
    $("#PnlListaCasos").hide();
    $("#PnlGestionCasos").show();
}

