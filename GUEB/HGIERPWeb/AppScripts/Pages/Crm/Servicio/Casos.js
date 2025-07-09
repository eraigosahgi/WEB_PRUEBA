var Casos = [];
var CasosTercero = [];
var Casos_PermisosUsuario_Agregar = false;
var Casos_PermisosUsuario_Editar = false;
var Casos_PermisosUsuario_Eliminar = false;
var CodigoCasosGlobal;
var codpermiso_Casos = 2710212;

var txt_hgi_Casos_Tercero = "",
    txt_hgi_Casos_Referencia = "",
    txt_hgi_Casos_Tipo = "",
    txt_hgi_Casos_Solicito = "",
    txt_hgi_Casos_Observacion = "";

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

var apertura_select = false;

// Controlador para agregar nuevos casos
app.controller('AgregarCasosController', function AgregarCasosController($scope, $rootScope, $location, SrvListaGenerica, SrvCasos, SrvTerceros, SrvReferencias) {

    Proceso = "Nuevo";
    nuevoCaso = false;

    var ValidarAgregarCasos = "ValidarAgregarCasos";
    $("#AgregarCasos_ResumenValidacion").dxValidationSummary(
	{
	    validationGroup: ValidarAgregarCasos
	});

    // Obtener datos del usuario actual
    var usuarioActual = JSON.parse(sessionStorage.getItem("DatosUsuario"));
    var NitEmpresa = JSON.parse(sessionStorage.getItem("NitEmpresa"));
    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));



    // Tercero
    CargarListaLookupC("api/Terceros/Obtener?valida_permiso=false", "Casos_Tercero", "Terceros", "StrIdTercero", "StrNombre", codpermiso_Casos);
    const Casos_Tercero = $("#Casos_Tercero").dxLookup({
        label: "Tercero",
        tabIndex: codpermiso_Casos + 10,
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

                // Limpiar Campo Solicitó
                $("#Casos_Solicito").dxTextBox({ value: "" });
                $('#Casos_Contacto').dxSelectBox({ value: null }).dxValidator({ validationRules: [] });

                if (!nuevoCaso) {
                    // Limpiar grid casos tercero
                    $("#gridCasosTercero").dxDataGrid("instance").option("dataSource", null);
                }

                // Enfocar Tercero
                Casos_Tercero.focus();
            } else {
                // Limpiar Referencia
                $('#Casos_Referencia').dxLookup({ value: null }).dxValidator({ validationRules: [] });

                // Limpiar Campo Solicitó
                $("#Casos_Solicito").dxTextBox({ value: "" });
                $('#Casos_Contacto').dxSelectBox({ value: null }).dxValidator({ validationRules: [] });

                // Consultar estado cartera tercero
                SrvTerceros.ValidarEstadoCartera(txt_hgi_Casos_Tercero).then(function (resp) {
                    // Obtener estado cartera
                    let terceroConCarteraVencida = resp;

                    // Si el tercero tiene la cartera vencidad mostrar mensaje
                    if (terceroConCarteraVencida) {
                        LoadSwalBasic('warning', 'Notificación', "Tercero con cartera vencida.", 'btn btn-warning', 'Aceptar');

                        return;
                    }
                }, function (resp) {
                    console.log(resp);
                });

                //// Obtener tercero
                //SrvTerceros.ObtenerIdentificacion(txt_hgi_Casos_Tercero).then(function (resp) {
                //    // Obtener teléfono del tercero
                //    let telTercero = resp[0].StrTelefono;

                //    // Validar si el tercero tiene número de tel
                //    if (!telTercero) {
                //        // Actualizar etiqueta
                //        $('#Casos_Tercero').dxLookup({
                //            fieldTemplate: function (data) {
                //                try {
                //                    return data['StrNombre'];
                //                } catch (e) { }
                //            },
                //        });

                //        return;
                //    }

                //    // Actualizar etiqueta
                //    $('#Casos_Tercero').dxLookup({
                //        fieldTemplate: function (data) {
                //            try {
                //                return data['StrNombre'] + " - " + "Tel: " + telTercero;
                //            } catch (e) { }
                //        },
                //    });
                //});

                // Validar si la Referencia está vacía
                if (txt_hgi_Casos_Referencia != null) {
                    // Consultar lista de contactos del tercero
                    SrvCasos.ContactosReferencia(txt_hgi_Casos_Tercero, txt_hgi_Casos_Referencia).then(function (response) {
                        // Actualizar lista Solicitó
                        Casos_Contacto.option('items', response);
                    });
                }

                // Cargar lista de casos del tercero
                Casos_CargarGridCasosTercero(txt_hgi_Casos_Tercero, false);

                //Obtiene las referencias del tercero
                ObtenerRefenciasDelTercero(txt_hgi_Casos_Tercero);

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
    function ObtenerRefenciasDelTercero(tercero) {

        $.ajax({
            url: sessionStorage.getItem("RutaServicios") + 'api/Referencias/ObtenerLista?tercero=' + tercero,
            type: 'GET',
            headers:
            {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            success: function (resp) {

                //CargarListaLookupC("api/Referencias/ObtenerLista?valida_permiso=false", "Casos_Referencia", "Referencias", "StrIdReferencia", "StrDescripcion", codpermiso_Casos);
                const Casos_Referencia = $("#Casos_Referencia").dxLookup({
                    tabIndex: codpermiso_Casos + 11,
                    //dataSource: DevExpress.data.AspNet.createStore({
                    //    key: 'StrIdReferencia',
                    //    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Referencias/ObtenerLista?valida_permiso=false',
                    //    //loadParams: { select: "[ 'IdSeguridad','" + codigo + "','" + descripcion + "']" },
                    //    loadParams: { select: "['StrTercero', 'StrIdReferencia','StrDescripcion']" },
                    //    onBeforeSend: function (method, ajaxOptions) {
                    //        ajaxOptions.data.sort = '[{"selector":' + "'StrDescripcion'" + ',"desc":false}]'
                    //        console.log("Consulta");
                    //        ajaxOptions.data.filter = JSON.stringify(['StrTercero', '=', '811021438']);
                    //        ajaxOptions.headers = {
                    //            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    //        };
                    //    }
                    //}),
                    //*****************************************************************		
                    dataSource: resp,
                    searchExpr: ['StrIdReferencia', 'StrDescripcion'],
                    valueExpr: 'StrIdReferencia',
                    displayExpr: 'StrDescripcion',
                    showPopupTitle: false,
                    placeholder: "Seleccionar Referencias",
                    //value: "Seleccionar",
                    useNativeScrolling: true,
                    cancelButtonText: "Cancelar",
                    showClearButton: true,
                    //clearButtonText: (opcionTodos != undefined) ? opcionTodos : 'Limpiar',
                    dropDownOptions: {
                        hideOnOutsideClick: true,
                        showTitle: true,
                    },
                    label: "Referencia",
                    dropDownOptions: {
                        hideOnOutsideClick: true,
                        showTitle: true,
                    },
                    fieldTemplate: function (datos) {
                        try {
                            if (datos != null) {
                                return datos.StrIdReferencia + ' - ' + datos.StrDescripcion;
                            } else {
                                return '';
                            }
                        } catch (e) { }
                    },
                    itemTemplate: function (datos) {
                        try {
                            if (datos != null) {
                                return datos.StrIdReferencia + ' - ' + datos.StrDescripcion;
                            } else {
                                return '';
                            }
                        } catch (e) { }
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

                            // Actualizar lista Solicitó
                            Casos_Contacto.option('items', null);

                            // Enfocar Referencia
                            Casos_Referencia.focus();
                        } else {
                            // Validar si el tercero está vacío
                            if (txt_hgi_Casos_Tercero == null) {
                                // Enfocar Tercero
                                Casos_Tercero.focus();

                                return;
                            }

                            if (Valores_Defecto.IntCasoValidaContrato) {
                                SrvReferencias.ValidaContrato(txt_hgi_Casos_Tercero, txt_hgi_Casos_Referencia).then(function (response) {
                                    if (!response) {
                                        LoadSwalBasic('error', 'Notificación', "Tercero Referencia Invalido.", 'btn btn-danger', 'Aceptar');

                                        // Limpiar Referencia
                                        $('#Casos_Referencia').dxLookup({ value: null }).dxValidator({ validationRules: [] });
                                    }
                                });
                            }

                            // Consultar lista de contactos del tercero
                            SrvCasos.ContactosReferencia(txt_hgi_Casos_Tercero, txt_hgi_Casos_Referencia).then(function (response) {
                                // Actualizar lista Solicitó
                                Casos_Contacto.option('items', response);

                                // Si no se obtuvieron contactos, cambiar texto de la lista
                                if (response.length == 0) {
                                    $("#Casos_Contacto").dxSelectBox({ noDataText: 'No se encontrarón contactos para el tercero y la referencia seleccionada.' });
                                }
                            });

                            // Filtrar datos grid por referencia
                            $("#gridCasosTercero").dxDataGrid("instance").columnOption("StrReferencia", "filterValues", [txt_hgi_Casos_Referencia]);

                            // Limpiar Campo Solicitó
                            $("#Casos_Solicito").dxTextBox({ value: "" });
                            $('#Casos_Contacto').dxSelectBox({ value: null }).dxValidator({ validationRules: [] });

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
            }
        });
    }




    // Tipo
    CargarListaLookupC("api/TiposEvento/ObtenerLista?valida_permiso=false", "Casos_Tipo", "Tipos", "StrIdTipo", "StrDescripcion", codpermiso_Casos);
    const Casos_Tipo = $("#Casos_Tipo").dxLookup({
        tabIndex: codpermiso_Casos + 12,
        label: "Tipo",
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
                Casos_Contacto.focus();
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
    const Casos_Solicito = $("#Casos_Solicito").dxTextBox({
        tabIndex: codpermiso_Casos + 13,
        label: "Solicitó",
        onValueChanged: function (e) {
            txt_hgi_Casos_Solicito = e.value;
            Casos_Observacion.focus();
        },
    }).dxTextBox('instance');

    const Casos_Contacto = $("#Casos_Contacto").dxSelectBox({
        tabIndex: codpermiso_Casos + 14,
        //displayExpr: 'StrNombres',
        displayExpr: function (item) {
            if (!item) {
                return '';
            }

            return `${item}`;
        },
        inputAttr: { 'aria-label': 'Contactos' },
        //valueExpr: 'StrTercero',
        valueExpr: function (item) {
            if (!item) {
                return '';
            }

            return `${item}`;
        },
        noDataText: 'Para cargar la lista de contactos, seleccione un tercero y la referencia.',
        placeholder: 'Seleccionar contacto',
        searchEnabled: true,
        acceptCustomValue: true,
        onValueChanged: function (e) {
            $("#Casos_Solicito").dxTextBox({ value: e.value });
            Casos_Observacion.focus();
            apertura_select = true;
        },
        onKeyDown: function (e) {
            if (e.event.which == 13) {

                var selectBox = e.component;

                if (selectBox.option("opened")) {
                    selectBox.close();
                    Casos_Observacion.focus();
                } else if (!apertura_select) {
                    selectBox.open();

                }
                apertura_select = false;

                e.event.preventDefault();
            }
        },

    }).dxSelectBox('instance');

    // Observación
    const Casos_Observacion = $("#Casos_Observacion").dxTextArea({
        tabIndex: codpermiso_Casos + 15,
        label: "Observación",
        height: 67,
        inputAttr: { 'aria-label': 'Observaciones' },
        onValueChanged(data) {
            // Obtener valor campo
            txt_hgi_Casos_Observacion = data.value;
        },
    }).dxValidator({
        validationGroup: ValidarAgregarCasos,
        validationRules: [
        {
            type: "stringLength",
            max: 1000,
            message: "La observacion no puede ser mayor a 1000 caracteres"
        }
        ]
    }).dxTextArea('instance');

    // Botón Cerrar
    $("#Casos_BtnCerrar").dxButton({
        tabIndex: -1,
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
        tabIndex: codpermiso_Casos + 16,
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
                IntTransaccion: "0",
                IntDocumento: 0,
                StrTercero: txt_hgi_Casos_Tercero,
                Oportunidad: "0",
                StrSolicito: txt_hgi_Casos_Solicito,
                StrUsuarioAsignado: null,
                StrUsuarioCerro: null,
                DatFechaSol: null,
                StrReferencia: txt_hgi_Casos_Referencia,
                StrTipoEventoI: "0", // Para que sirve? Se debe enviar?
                StrDescripcion: txt_hgi_Casos_Observacion ? txt_hgi_Casos_Observacion : "",
                //StrDiagnostico: "0",
                DatFechaDiagnostico: null,
                DatFechaCerro: null,
                DatFechaProy: null,
                DatFecha2: null,
                DatFecha3: null,
                DatFecha4: null,
                StrSolucion: "",
                //StrCausa: "0",
                StrArea: "0",
                StrTiempo: null,
                IntValor: 0,
                IntActualizado: 0,
                IntPrioridad: 0,
                StrTipoEvento: txt_hgi_Casos_Tipo,
                //IntNivel: 1,
                //IntEstado: "0",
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
                //DevExpress.ui.notify("Caso #" + data.IntIdEvento + " creado exitosamente.", 'success', 3000);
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
        $("#Casos_Contacto").dxSelectBox({ value: null, items: null, noDataText: 'Para cargar la lista de contactos, seleccione un tercero y la referencia.' });

        // Limpiar lista de contactos
        $("#Casos_Solicito").dxTextBox({ value: "" });
        $("#Casos_Contacto").dxSelectBox({ dataSource: null });
        $("#Casos_Contacto").dxSelectBox('instance').option('items', null);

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
        Casos_CargarGridCasosTercero(null, false);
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
            remoteOperations: true,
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
                            loadParams: { select: "[ 'StrIdTipo','StrDescripcion']" },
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
                            loadParams: { select: "[ 'StrIdReferencia','StrDescripcion']" },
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
                            loadParams: { select: "[ 'IntIdEstado','StrDescripcion']" },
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
                    caption: 'Solicitó',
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
                    dataType: 'datetime',
                    format: "yyyy-MM-dd hh:mm a",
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
                    dataType: 'datetime',
                    format: "yyyy-MM-dd hh:mm a",
                    visible: false
                },
                {
                    caption: 'Segunda fecha proyectada',
                    dataField: 'DatFecha2',
                    dataType: 'datetime',
                    format: "yyyy-MM-dd hh:mm a",
                    visible: false
                },
                {
                    caption: 'Fecha de cierre',
                    dataField: 'DatFechaCerro',
                    dataType: 'datetime',
                    format: "yyyy-MM-dd hh:mm a",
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
app.controller('ConsultaCasosController', function ConsultaCasosController($scope, $rootScope, $location, SrvCasos, SrvPrioridadesEventos, SrvDocumentos, SrvEstados) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));
    var NitEmpresa = JSON.parse(sessionStorage.getItem("NitEmpresa"));

    var Casos_PermisosUsuario,
        txt_hgi_Casos_FiltroTipo = [].concat(Valores_Defecto.TblTiposEventoDef || []),
        txt_hgi_Casos_FiltroEstado = [].concat(Valores_Defecto.TblEstadosDef || []),
        txt_hgi_Casos_FiltroNivel = [].concat(Number(Valores_Defecto.TblNivelEventoDef) || []),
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
        const CasosConsulta_FiltroTipo = $("#CasosConsulta_FiltroTipo").dxDropDownBox({
            dataSource: {
                store: DevExpress.data.AspNet.createStore({
                    key: "StrIdTipo",
                    loadUrl: sessionStorage.getItem("RutaServicios") + "api/TiposEvento/ObtenerLista?valida_permiso=false",
                    loadParams: { select: "[ 'StrIdTipo','StrDescripcion']" },
                    onBeforeSend: function (method, ajaxOptions) {
                        ajaxOptions.data.sort = '[{"selector":"StrIdTipo","desc":false}]';
                        ajaxOptions.headers = {
                            "Authorization": "Bearer " + sessionStorage.getItem("Token")
                        };
                    },
                }),
                paginate: true,
                pageSize: 20
            },
            label: "Tipo",
            valueExpr: "StrIdTipo",
            displayExpr: "StrDescripcion",
            value: txt_hgi_Casos_FiltroTipo,
            showClearButton: false,
            deferRendering: false,
            fieldTemplate: function (selectedItems, fieldElement) {
                const value = this.option("value");
                let texto = "";

                if (!value || value.length === 0 || value == "*") {
                    texto = "Todos";
                } else if (value.length === 1) {
                    const store = this.getDataSource().store();
                    const id = value[0];
                    store.byKey(id).done(function (item) {
                        texto = item.StrDescripcion;
                        fieldElement.empty();
                        return $("<div>")
                            .addClass("dx-texteditor-input")
                            .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                            .text(texto)
                            .appendTo(fieldElement);
                    });
                } else {
                    texto = "Algunos";
                }

                return $("<div>")
                    .addClass("dx-texteditor-input")
                    .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                    .text(texto);
            },
            contentTemplate: function (e) {
                const $content = $("<div>").css({
                    display: "flex",
                    flexDirection: "column",
                    height: "100%"
                });

                const $list = $("<div>").dxList({
                    dataSource: e.component.getDataSource(),
                    searchEnabled: true,
                    searchExpr: ["StrIdTipo", "StrDescripcion"],
                    searchMode: "contains",
                    selectionMode: "multiple",
                    showSelectionControls: true,
                    selectedItemKeys: e.component.option("value"),
                    pageLoadMode: "scrollBottom",
                    applyValueMode: 'useButtons',
                    height: "100%",
                    onSelectionChanged: function (args) {
                        e._selectedKeys = args.component.option("selectedItemKeys");
                    },
                    itemTemplate: function (datos) {
                        return `${datos.StrIdTipo} - ${datos.StrDescripcion}`;
                    }
                });

                const $botones = $("<div>").css({
                    display: "flex",
                    justifyContent: "center",
                    gap: "10px",
                    padding: "10px",
                    borderTop: "1px solid #ddd"
                });

                const $btnAceptar = $("<div>").dxButton({
                    text: "Aceptar",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                        const store = e.component.getDataSource().store();
                        store.totalCount().done(function (totalCount) {
                            if (selectedKeys.length === totalCount) {
                                e.component.option("value", "*");
                            } else {
                                e.component.option("value", selectedKeys);
                            }

                            e.component.close();
                        });
                    }
                });

                const $btnTodos = $("<div>").dxButton({
                    text: "Todos",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        e.component.option("value", []); 
                        const list = $list.dxList("instance");
                        list.unselectAll();
                        e._selectedKeys = [];
                        e.component.close();
                    }
                });

                $botones.append($btnAceptar).append($btnTodos);

                $content.append($list).append($botones);
                return $content;
            },
            onValueChanged: function (e) {
                txt_hgi_Casos_FiltroTipo = e.value;             
            }
        });

        // Filtro Estado
        const CasosConsulta_FiltroEstado = $("#CasosConsulta_FiltroEstado").dxDropDownBox({
            dataSource: {
                store: DevExpress.data.AspNet.createStore({
                    key: "IntIdEstado",
                    loadUrl: sessionStorage.getItem("RutaServicios") + "api/Estados/ObtenerLista?valida_permiso=false",
                    loadParams: { select: "[ 'IntIdEstado','StrDescripcion']" },
                    onBeforeSend: function (method, ajaxOptions) {
                        ajaxOptions.data.sort = '[{"selector":"IntIdEstado","desc":false}]';
                        ajaxOptions.headers = {
                            "Authorization": "Bearer " + sessionStorage.getItem("Token")
                        };
                    },
                }),
                paginate: true,
                pageSize: 20
            },
            label: "Estado",
            valueExpr: "IntIdEstado",
            displayExpr: "StrDescripcion",
            value: txt_hgi_Casos_FiltroEstado,
            showClearButton: false,
            deferRendering: false,
            fieldTemplate: function (selectedItems, fieldElement) {
                const value = this.option("value");
                let texto = "";

                if (!value || value.length === 0 || value == "*") {
                    texto = "Todos";
                } else if (value.length === 1) {
                    const store = this.getDataSource().store();
                    const id = value[0];
                    store.byKey(id).done(function (item) {
                        texto = item.StrDescripcion;
                        fieldElement.empty();
                        return $("<div>")
                            .addClass("dx-texteditor-input")
                            .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                            .text(texto)
                            .appendTo(fieldElement);
                    });
                } else {
                    texto = "Algunos";
                }

                return $("<div>")
                    .addClass("dx-texteditor-input")
                    .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                    .text(texto);
            },
            contentTemplate: function (e) {
                const $content = $("<div>").css({
                    display: "flex",
                    flexDirection: "column",
                    height: "100%"
                });

                const $list = $("<div>").dxList({
                    dataSource: e.component.getDataSource(),
                    searchEnabled: true,
                    searchExpr: ["IntIdEstado", "StrDescripcion"],
                    searchMode: "contains",
                    selectionMode: "multiple",
                    showSelectionControls: true,
                    selectedItemKeys: e.component.option("value"),
                    pageLoadMode: "scrollBottom",
                    applyValueMode: 'useButtons',
                    height: "100%",
                    onSelectionChanged: function (args) {
                        e._selectedKeys = args.component.option("selectedItemKeys");
                    },
                    itemTemplate: function (datos) {
                        return `${datos.IntIdEstado} - ${datos.StrDescripcion}`;
                    }
                });

                const $botones = $("<div>").css({
                    display: "flex",
                    justifyContent: "center",
                    gap: "10px",
                    padding: "10px",
                    borderTop: "1px solid #ddd"
                });

                const $btnAceptar = $("<div>").dxButton({
                    text: "Aceptar",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                        const store = e.component.getDataSource().store();
                        store.totalCount().done(function (totalCount) {
                            if (selectedKeys.length === totalCount) {
                                e.component.option("value", "*");
                            } else {
                                e.component.option("value", selectedKeys);
                            }

                            e.component.close();
                        });
                    }
                });

                const $btnTodos = $("<div>").dxButton({
                    text: "Todos",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        e.component.option("value", []); 
                        const list = $list.dxList("instance");
                        list.unselectAll();
                        e._selectedKeys = [];
                        e.component.close();
                    }
                });

                $botones.append($btnAceptar).append($btnTodos);

                $content.append($list).append($botones);
                return $content;
            },
            onValueChanged: function (e) {
                txt_hgi_Casos_FiltroEstado = e.value;
            }
        });

        // Filtro Nivel
        const CasosConsulta_FiltroNivel = $("#CasosConsulta_FiltroNivel").dxDropDownBox({
            dataSource: {
                store: DevExpress.data.AspNet.createStore({
                    key: "IntIdNivel",
                    loadUrl: sessionStorage.getItem("RutaServicios") + "api/NivelEvento/ObtenerLista?valida_permiso=false",
                    loadParams: { select: "[ 'IntIdNivel','StrDescripcion']" },
                    onBeforeSend: function (method, ajaxOptions) {
                        ajaxOptions.data.sort = '[{"selector":"IntIdNivel","desc":false}]';
                        ajaxOptions.headers = {
                            "Authorization": "Bearer " + sessionStorage.getItem("Token")
                        };
                    },
                }),
                paginate: true,
                pageSize: 20
            },
            label: "Nivel",
            valueExpr: "IntIdNivel",
            displayExpr: "StrDescripcion",
            value: txt_hgi_Casos_FiltroNivel,
            showClearButton: false,
            deferRendering: false,
            fieldTemplate: function (selectedItems, fieldElement) {
                const value = this.option("value");
                let texto = "";

                if (!value || value.length === 0 || value == "*") {
                    texto = "Todos";
                } else if (value.length === 1) {
                    const store = this.getDataSource().store();
                    const id = value[0];
                    store.byKey(id).done(function (item) {
                        texto = item.StrDescripcion;
                        fieldElement.empty();
                        return $("<div>")
                            .addClass("dx-texteditor-input")
                            .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                            .text(texto)
                            .appendTo(fieldElement);
                    });
                } else {
                    texto = "Algunos";
                }

                return $("<div>")
                    .addClass("dx-texteditor-input")
                    .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                    .text(texto);
            },
            contentTemplate: function (e) {
                const $content = $("<div>").css({
                    display: "flex",
                    flexDirection: "column",
                    height: "100%"
                });

                const $list = $("<div>").dxList({
                    dataSource: e.component.getDataSource(),
                    searchEnabled: true,
                    searchExpr: ["IntIdNivel", "StrDescripcion"],
                    searchMode: "contains",
                    selectionMode: "multiple",
                    showSelectionControls: true,
                    selectedItemKeys: e.component.option("value"),
                    pageLoadMode: "scrollBottom",
                    applyValueMode: 'useButtons',
                    height: "100%",
                    onSelectionChanged: function (args) {
                        e._selectedKeys = args.component.option("selectedItemKeys");
                    },
                    itemTemplate: function (datos) {
                        return `${datos.IntIdNivel} - ${datos.StrDescripcion}`;
                    }
                });

                const $botones = $("<div>").css({
                    display: "flex",
                    justifyContent: "center",
                    gap: "10px",
                    padding: "10px",
                    borderTop: "1px solid #ddd"
                });

                const $btnAceptar = $("<div>").dxButton({
                    text: "Aceptar",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                        const store = e.component.getDataSource().store();
                        store.totalCount().done(function (totalCount) {
                            if (selectedKeys.length === totalCount) {
                                e.component.option("value", "*");
                            } else {
                                e.component.option("value", selectedKeys);
                            }

                            e.component.close();
                        });
                    }
                });

                const $btnTodos = $("<div>").dxButton({
                    text: "Todos",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        e.component.option("value", []); 
                        const list = $list.dxList("instance");
                        list.unselectAll();
                        e._selectedKeys = [];
                        e.component.close();
                    }
                });

                $botones.append($btnAceptar).append($btnTodos);

                $content.append($list).append($botones);
                return $content;
            },
            onValueChanged: function (e) {
                txt_hgi_Casos_FiltroNivel = e.value;
            },
        });

        // Filtro Tercero
        const CasosConsulta_FiltroTercero = $("#CasosConsulta_FiltroTercero").dxDropDownBox({
            dataSource: {
                store: DevExpress.data.AspNet.createStore({
                    key: "StrIdTercero",
                    loadUrl: sessionStorage.getItem("RutaServicios") + "/api/Terceros/Obtener?valida_permiso=false",
                    loadParams: { select: "[ 'StrIdTercero','StrNombre']" },
                    onBeforeSend: function (method, ajaxOptions) {
                        ajaxOptions.data.sort = '[{"selector":"StrIdTercero","desc":false}]';
                        ajaxOptions.headers = {
                            "Authorization": "Bearer " + sessionStorage.getItem("Token")
                        };
                    },
                }),
                paginate: true,
                pageSize: 20
            },
            label: "Tercero",
            valueExpr: "StrIdTercero",
            displayExpr: "StrNombre",
            value: txt_hgi_Casos_FiltroTercero,
            showClearButton: false,
            deferRendering: false,
            fieldTemplate: function (selectedItems, fieldElement) {
                const value = this.option("value");
                let texto = "";

                if (!value || value.length === 0 || value == "*") {
                    texto = "Todos";
                } else if (value.length === 1) {
                    const store = this.getDataSource().store();
                    const id = value[0];
                    store.byKey(id).done(function (item) {
                        texto = item.StrNombre;
                        fieldElement.empty();
                        return $("<div>")
                            .addClass("dx-texteditor-input")
                            .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                            .text(texto)
                            .appendTo(fieldElement);
                    });
                } else {
                    texto = "Algunos";
                }

                return $("<div>")
                    .addClass("dx-texteditor-input")
                    .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                    .text(texto);
            },
            contentTemplate: function (e) {
                const $content = $("<div>").css({
                    display: "flex",
                    flexDirection: "column",
                    height: "100%"
                });

                const $list = $("<div>").dxList({
                    dataSource: e.component.getDataSource(),
                    searchEnabled: true,
                    searchExpr: ["StrIdTercero", "StrNombre"],
                    searchMode: "contains",
                    selectionMode: "multiple",
                    showSelectionControls: true,
                    selectedItemKeys: e.component.option("value"),
                    pageLoadMode: "scrollBottom",
                    applyValueMode: 'useButtons',
                    height: "100%",
                    onSelectionChanged: function (args) {
                        e._selectedKeys = args.component.option("selectedItemKeys");
                    },
                    itemTemplate: function (datos) {
                        return `${datos.StrIdTercero} - ${datos.StrNombre}`;
                    }
                });

                const $botones = $("<div>").css({
                    display: "flex",
                    justifyContent: "center",
                    gap: "10px",
                    padding: "10px",
                    borderTop: "1px solid #ddd"
                });

                const $btnAceptar = $("<div>").dxButton({
                    text: "Aceptar",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                        const store = e.component.getDataSource().store();
                        store.totalCount().done(function (totalCount) {
                            if (selectedKeys.length === totalCount) {
                                e.component.option("value", "*");
                            } else {
                                e.component.option("value", selectedKeys);
                            }

                            e.component.close();
                        });
                    }
                });

                const $btnTodos = $("<div>").dxButton({
                    text: "Todos",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        e.component.option("value", []); 
                        const list = $list.dxList("instance");
                        list.unselectAll();
                        e._selectedKeys = [];
                        e.component.close();
                    }
                });

                $botones.append($btnAceptar).append($btnTodos);

                $content.append($list).append($botones);
                return $content;
            },
            onValueChanged: function (e) {
                txt_hgi_Casos_FiltroTercero = e.value;
            },
        });

        // Filtro Referencia
        const CasosConsulta_FiltroReferencia = $("#CasosConsulta_FiltroReferencia").dxDropDownBox({
            dataSource: {
                store: DevExpress.data.AspNet.createStore({
                    key: "StrIdReferencia",
                    loadUrl: sessionStorage.getItem("RutaServicios") + "api/Referencias/ObtenerLista?valida_permiso=false",
                    loadParams: { select: "[ 'StrIdReferencia','StrDescripcion']" },
                    onBeforeSend: function (method, ajaxOptions) {
                        ajaxOptions.data.sort = '[{"selector":"StrIdReferencia","desc":false}]';
                        ajaxOptions.headers = {
                            "Authorization": "Bearer " + sessionStorage.getItem("Token")
                        };
                    },
                }),
                paginate: true,
                pageSize: 20
            },
            label: "Referencia",
            valueExpr: "StrIdReferencia",
            displayExpr: "StrDescripcion",
            value: txt_hgi_Casos_FiltroReferencia,
            showClearButton: false,
            deferRendering: false,
            fieldTemplate: function (selectedItems, fieldElement) {
                const value = this.option("value");
                let texto = "";

                if (!value || value.length === 0 || value == "*") {
                    texto = "Todos";
                } else if (value.length === 1) {
                    const store = this.getDataSource().store();
                    const id = value[0];
                    store.byKey(id).done(function (item) {
                        texto = item.StrDescripcion;
                        fieldElement.empty();
                        return $("<div>")
                            .addClass("dx-texteditor-input")
                            .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                            .text(texto)
                            .appendTo(fieldElement);
                    });
                } else {
                    texto = "Algunos";
                }

                return $("<div>")
                    .addClass("dx-texteditor-input")
                    .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                    .text(texto);
            },
            contentTemplate: function (e) {
                const $content = $("<div>").css({
                    display: "flex",
                    flexDirection: "column",
                    height: "100%"
                });

                const $list = $("<div>").dxList({
                    dataSource: e.component.getDataSource(),
                    searchEnabled: true,
                    searchExpr: ["StrIdReferencia", "StrDescripcion"],
                    searchMode: "contains",
                    selectionMode: "multiple",
                    showSelectionControls: true,
                    selectedItemKeys: e.component.option("value"),
                    pageLoadMode: "scrollBottom",
                    applyValueMode: 'useButtons',
                    height: "100%",
                    onSelectionChanged: function (args) {
                        e._selectedKeys = args.component.option("selectedItemKeys");
                    },
                    itemTemplate: function (datos) {
                        return `${datos.StrIdReferencia} - ${datos.StrDescripcion}`;
                    }
                });

                const $botones = $("<div>").css({
                    display: "flex",
                    justifyContent: "center",
                    gap: "10px",
                    padding: "10px",
                    borderTop: "1px solid #ddd"
                });

                const $btnAceptar = $("<div>").dxButton({
                    text: "Aceptar",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                        const store = e.component.getDataSource().store();
                        store.totalCount().done(function (totalCount) {
                            if (selectedKeys.length === totalCount) {
                                e.component.option("value", "*");
                            } else {
                                e.component.option("value", selectedKeys);
                            }

                            e.component.close();
                        });
                    }
                });

                const $btnTodos = $("<div>").dxButton({
                    text: "Todos",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        e.component.option("value", []); 
                        const list = $list.dxList("instance");
                        list.unselectAll();
                        e._selectedKeys = [];
                        e.component.close();
                    }
                });

                $botones.append($btnAceptar).append($btnTodos);

                $content.append($list).append($botones);
                return $content;
            },
            onValueChanged: function (e) {
                txt_hgi_Casos_FiltroReferencia = e.value;
            },
        });

        // Filtro Usuario Asignado
        const CasosConsulta_FiltroUsuarioAsignado = $("#CasosConsulta_FiltroUsuarioAsignado").dxDropDownBox({
            dataSource: {
                store: DevExpress.data.AspNet.createStore({
                    key: "StrIdUsuario",
                    loadUrl: sessionStorage.getItem("RutaServicios") + "api/Usuarios/ConsultarActivos?valida_permiso=false",
                    loadParams: { select: "[ 'StrIdUsuario','StrNombre']" },
                    onBeforeSend: function (method, ajaxOptions) {
                        ajaxOptions.data.sort = '[{"selector":"StrIdUsuario","desc":false}]';
                        ajaxOptions.headers = {
                            "Authorization": "Bearer " + sessionStorage.getItem("Token")
                        };
                    },
                }),
                paginate: true,
                pageSize: 20
            },
            label: "Asignado",
            valueExpr: "StrIdUsuario",
            displayExpr: "StrNombre",
            value: txt_hgi_Casos_FiltroUsuario,
            showClearButton: false,
            deferRendering: false,
            fieldTemplate: function (selectedItems, fieldElement) {
                const value = this.option("value");
                let texto = "";

                if (!value || value.length === 0 || value == "*") {
                    texto = "Todos";
                } else if (value.length === 1) {
                    const store = this.getDataSource().store();
                    const id = value[0];
                    store.byKey(id).done(function (item) {
                        texto = item.StrNombre;
                        fieldElement.empty();
                        return $("<div>")
                            .addClass("dx-texteditor-input")
                            .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                            .text(texto)
                            .appendTo(fieldElement);
                    });
                } else {
                    texto = "Algunos";
                }

                return $("<div>")
                    .addClass("dx-texteditor-input")
                    .css({ "padding-left": "6px", "height": "100%", "display": "flex", "align-items": "center" })
                    .text(texto);
            },
            contentTemplate: function (e) {
                const $content = $("<div>").css({
                    display: "flex",
                    flexDirection: "column",
                    height: "100%"
                });

                const $list = $("<div>").dxList({
                    dataSource: e.component.getDataSource(),
                    searchEnabled: true,
                    searchExpr: ["StrIdUsuario", "StrNombre"],
                    searchMode: "contains",
                    selectionMode: "multiple",
                    showSelectionControls: true,
                    selectedItemKeys: e.component.option("value"),
                    pageLoadMode: "scrollBottom",
                    applyValueMode: 'useButtons',
                    height: "100%",
                    onSelectionChanged: function (args) {
                        e._selectedKeys = args.component.option("selectedItemKeys");
                    },
                    itemTemplate: function (datos) {
                        return `${datos.StrIdUsuario} - ${datos.StrNombre}`;
                    }
                });

                const $botones = $("<div>").css({
                    display: "flex",
                    justifyContent: "center",
                    gap: "10px",
                    padding: "10px",
                    borderTop: "1px solid #ddd"
                });

                const $btnAceptar = $("<div>").dxButton({
                    text: "Aceptar",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        const selectedKeys = e._selectedKeys ? e._selectedKeys : [];
                        const store = e.component.getDataSource().store();
                        store.totalCount().done(function (totalCount) {
                            if (selectedKeys.length === totalCount) {
                                e.component.option("value", "*");
                            } else {
                                e.component.option("value", selectedKeys);
                            }

                            e.component.close();
                        });
                    }
                });

                const $btnTodos = $("<div>").dxButton({
                    text: "Todos",
                    type: "normal",
                    stylingMode: "contained",
                    width: 100,
                    onClick: function () {
                        e.component.option("value", []); 
                        const list = $list.dxList("instance");
                        list.unselectAll();
                        e._selectedKeys = [];
                        e.component.close();
                    }
                });

                $botones.append($btnAceptar).append($btnTodos);

                $content.append($list).append($botones);
                return $content;
            },
            onValueChanged: function (e) {
                txt_hgi_Casos_FiltroUsuario = e.value;
            },
        });

        // Filtro Caso
        const CasosConsulta_FiltroCaso = $("#CasosConsulta_FiltroCaso").dxNumberBox({
            tabIndex: codpermiso_Casos + 7,
            label: "Caso",
            value: null,
            step: 1,
            min: 1,
            format: '#',
            inputAttr: {
                'aria-label': 'Filtrar por número de caso',
                style: "font-weight: bold; font-size: 14Px;",
            },
            //buttons: [
            //    {
            //        name: 'CasosConsulta_FiltroCaso',
            //        location: 'after',
            //        options: {
            //            //text: 'Enter',
            //            icon: 'search',
            //            //stylingMode: 'text',
            //            width: 32,
            //            elementAttr: {
            //                class: 'CasosConsulta_FiltroCaso_Class',
            //                style: "background-color: #ededed; border-color: #ededed; margin-right: 3px;",
            //            },
            //            onClick() {
            //                // Obtener valor del campo
            //                txt_hgi_Casos_FiltroCaso = $("#CasosConsulta_FiltroCaso").dxNumberBox("instance").option().value;

            //                // Validar si el campo está vacío
            //                if (txt_hgi_Casos_FiltroCaso == undefined || txt_hgi_Casos_FiltroCaso === '') {
            //                    // Limpiar grid
            //                    Maestro_Casos_Obtener(true, false);
            //                } else {
            //                    Maestro_Casos_Obtener(false, true);
            //                }
            //            },
            //        },
            //    }
            //],
            onKeyDown: function (e) {
                // Obtener evento
                let teclaPresionada = e.event.key;

                // Validar si presionaron la tecla Enter
                if (teclaPresionada == "Enter") {
                    // Obtener valor del campo
                    txt_hgi_Casos_FiltroCaso = e.component._formattedValue;

                    // Validar si el campo está vacío
                    if (txt_hgi_Casos_FiltroCaso == undefined || txt_hgi_Casos_FiltroCaso === '') {
                        // Limpiar grid
                        Maestro_Casos_Obtener(true, false);
                    } else {
                        Maestro_Casos_Obtener(false, true);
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
            //icon: "filter",
            width: '128px',
            stylingMode: 'contained',
            text: "Consultar",
            type: 'success',
            onClick: function (e) {
                if (txt_hgi_Casos_FiltroCaso == null || txt_hgi_Casos_FiltroCaso == '' || txt_hgi_Casos_FiltroCaso == undefined) {
                    //Filtrar casos
                    Maestro_Casos_Obtener(false, false);
                } else {
                    //Filtrar casos
                    Maestro_Casos_Obtener(false, true);
                }
            }
        });

        // Resetea los filtros tanto de los campos como de la grid
        function CasosConsulta_LimpiarFiltros() {
            $("#CasosConsulta_FiltroTipo").dxDropDownBox({ value: null });
            $("#CasosConsulta_FiltroEstado").dxDropDownBox({ value: null });
            $("#CasosConsulta_FiltroNivel").dxDropDownBox({ value: null });
            $("#CasosConsulta_FiltroTercero").dxDropDownBox({ value: null });
            $("#CasosConsulta_FiltroReferencia").dxDropDownBox({ value: null });
            $("#CasosConsulta_FiltroUsuarioAsignado").dxDropDownBox({ value: null });
        }

        // Consultar casos
        Maestro_Casos_Obtener(false, false);

        function Maestro_Casos_Obtener(limpia, solo_caso) {

            // Permisos
            Casos_PermisosUsuario_Agregar = Casos_PermisosUsuario.Ingresar;
            Casos_PermisosUsuario_Editar = Casos_PermisosUsuario.Editar;
            Casos_PermisosUsuario_Eliminar = Casos_PermisosUsuario.Eliminar;


            // Limpiar grid
            $("#gridCasos").dxDataGrid({});

            // Limpiar filtros
            //CasosConsulta_LimpiarFiltros();

            // Limpiar campo Caso
            //$("#CasosConsulta_FiltroCaso").dxNumberBox({ value: null });

            Casos_Storage = [];
            AlmacenCasos = new DevExpress.data.ArrayStore({
                key: "IntIdEvento",
                data: Casos_Storage,
                onPush: function (changes) {
                    $("#gridCasos").dxDataGrid("instance").refresh();
                },
            });

            SrvPrioridadesEventos.ObtenerSinPermiso().then(function (prioridades) {
                var prioridadesData = prioridades.Datos;

                SrvEstados.ObtenerSinPermiso().then(function (estados) {
                    var estadosData = estados.Datos;
                    // Grid de casos
                    gridCasos = $("#gridCasos").dxDataGrid({
                        dataSource: (limpia) ? [] : DevExpress.data.AspNet.createStore({
                            key: 'IdSeguridad',
                            loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Casos/Obtener',
                            loadMethod: "POST",
                            onBeforeSend: function (method, ajaxOptions) {
                                if (ajaxOptions.data.sort == '[{"selector":"IdSeguridad","desc":false}]') {
                                    ajaxOptions.data.sort = "[{ 'selector': 'IntIdEvento', 'desc': false }]";
                                };
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };

                                // Array para almacenar los filtros
                                var filtros = [];

                                if (!solo_caso) {
                                    // Agregar filtro por Tipo
                                    if (txt_hgi_Casos_FiltroTipo && txt_hgi_Casos_FiltroTipo.length > 0) {

                                        if (txt_hgi_Casos_FiltroTipo.length === 1) {
                                            filtros.push(["StrTipoEvento", "=", txt_hgi_Casos_FiltroTipo[0]]);
                                        } else {
                                            const orGroup = [];

                                            txt_hgi_Casos_FiltroTipo.forEach((valor, i) => {
                                                if (i > 0) orGroup.push("or");
                                                orGroup.push(["StrTipoEvento", "=", valor]);
                                            });

                                            filtros.push(orGroup);
                                        }
                                    }

                                    //// Agregar filtro por Estado
                                    if (txt_hgi_Casos_FiltroEstado && txt_hgi_Casos_FiltroEstado.length > 0) {
                                        if (filtros.length > 0) {
                                            filtros.push("and");
                                        }

                                        if (txt_hgi_Casos_FiltroEstado.length === 1) {
                                            filtros.push(["IntEstado", "=", txt_hgi_Casos_FiltroEstado[0]]);
                                        } else {
                                            const orGroup = [];

                                            txt_hgi_Casos_FiltroEstado.forEach((valor, i) => {
                                                if (i > 0) orGroup.push("or");
                                                orGroup.push(["IntEstado", "=", valor]);
                                            });

                                            filtros.push(orGroup);
                                        }
                                    }

                                    // Agregar filtro por Nivel
                                    if (txt_hgi_Casos_FiltroNivel && txt_hgi_Casos_FiltroNivel.length > 0) {
                                        // Agregar condicional
                                        if (filtros.length > 0) {
                                            filtros.push("and");
                                        }

                                        // Condiciones del campo
                                        if (txt_hgi_Casos_FiltroNivel.length === 1) {
                                            filtros.push(["IntNivel", "=", txt_hgi_Casos_FiltroNivel[0]]);
                                        } else {
                                            const orGroup = [];

                                            txt_hgi_Casos_FiltroNivel.forEach((valor, i) => {
                                                if (i > 0) orGroup.push("or");
                                                orGroup.push(["IntNivel", "=", valor]);
                                            });

                                            filtros.push(orGroup);
                                        }
                                    }

                                    // Agregar filtro por Tercero
                                    if (txt_hgi_Casos_FiltroTercero && txt_hgi_Casos_FiltroTercero.length > 0) {
                                        // Agregar condicional
                                        if (filtros.length > 0) {
                                            filtros.push("and");
                                        }

                                        // Condiciones del campo
                                        if (txt_hgi_Casos_FiltroTercero.length === 1) {
                                            filtros.push(["StrTercero", "=", txt_hgi_Casos_FiltroTercero[0]]);
                                        } else {
                                            const orGroup = [];

                                            txt_hgi_Casos_FiltroTercero.forEach((valor, i) => {
                                                if (i > 0) orGroup.push("or");
                                                orGroup.push(["StrTercero", "=", valor]);
                                            });

                                            filtros.push(orGroup);
                                        }
                                    }

                                    // Agregar filtro por Referencia
                                    if (txt_hgi_Casos_FiltroReferencia && txt_hgi_Casos_FiltroReferencia.length > 0) {
                                        // Agregar condicional
                                        if (filtros.length > 0) {
                                            filtros.push("and");
                                        }

                                        // Condiciones del campo
                                        if (txt_hgi_Casos_FiltroReferencia.length === 1) {
                                            filtros.push(["StrReferencia", "=", txt_hgi_Casos_FiltroReferencia[0]]);
                                        } else {
                                            const orGroup = [];

                                            txt_hgi_Casos_FiltroReferencia.forEach((valor, i) => {
                                                if (i > 0) orGroup.push("or");
                                                orGroup.push(["StrReferencia", "=", valor]);
                                            });

                                            filtros.push(orGroup);
                                        }
                                    }

                                    // Agregar filtro por Asignado a
                                    if (txt_hgi_Casos_FiltroUsuario && txt_hgi_Casos_FiltroUsuario.length > 0) {
                                        // Agregar condicional
                                        if (filtros.length > 0) {
                                            filtros.push("and");
                                        }

                                        // Condiciones del campo
                                        if (txt_hgi_Casos_FiltroUsuario.length === 1) {
                                            filtros.push(["StrUsuarioAsignado", "=", txt_hgi_Casos_FiltroUsuario[0]]);
                                        } else {
                                            const orGroup = [];

                                            txt_hgi_Casos_FiltroUsuario.forEach((valor, i) => {
                                                if (i > 0) orGroup.push("or");
                                                orGroup.push(["StrUsuarioAsignado", "=", valor]);
                                            });

                                            filtros.push(orGroup);
                                        }
                                    }
                                } else {
                                    filtros.push(["IntIdEvento", "=", txt_hgi_Casos_FiltroCaso]);
                                }

                                if (filtros.length > 0) {
                                    if (ajaxOptions.data.filter != '' && ajaxOptions.data.filter != undefined) {
                                        filtros.push("and");
                                        filtros.push(JSON.parse(ajaxOptions.data.filter));
                                        ajaxOptions.data.filter = JSON.stringify(filtros);
                                    } else {
                                        ajaxOptions.data.filter = JSON.stringify(filtros);
                                    }

                                }

                            }
                        }),
                        allowColumnResizing: true,
                        rowAlternationEnabled: true,
                        showRowLines: true,
                        showColumnLines: true,
                        showBorders: true,
                        focusedRowEnabled: (limpia) ? false : true,
                        remoteOperations: true,
                        key: "IdSeguridad",
                        filterRow: {
                            visible: true,
                            //applyFilter: "auto",
                        },
                        headerFilter: {
                            visible: true
                        },
                        searchPanel: {
                            visible: true,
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
                            title: "Selector de columnas",
                        },
                        toolbar: {
                            items: [{ name: 'searchPanel', location: 'before' }, { name: 'columnChooserButton', location: 'after' }]
                        },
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
                                            Maestro_Casos_Obtener(false, false);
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
                        onRowClick(e) {
                            const clickedRowKey = e.key;
                            const abierta = e.component.isRowExpanded(clickedRowKey);

                            if (abierta) {
                                e.component.collapseAll(-1);
                            } else {
                                e.component.collapseAll(-1);
                                e.component.expandRow(clickedRowKey);
                            }
                        },
                        //onSelectionChanged(e) {
                        //    e.component.collapseAll(-1);
                        //    e.component.expandRow(e.key);
                        //    //setTimeout(function () {
                        //    //    e.component.expandRow(e.currentSelectedRowKeys[0]);
                        //    //}, 10);

                        //},
                        onOptionChanged: function (e) {
                            if (e.fullName.startsWith("columns") && (e.fullName.endsWith("sortOrder") || e.fullName.endsWith("sortIndex"))) {
                                e.component.pageIndex(0)
                            }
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
                                        $("<a style='display: inline-block; margin-right: 10px; text-decoration: none; visibility:" + Casos_PermisosUsuario_Editar + " ' class='dx-link dx-link-edit dx-icon-edit' ></a>").dxButton({
                                            hint: 'Gestionar',
                                            onClick: function () {

                                                // Cargar datos del caso
                                                $rootScope.editarCaso(options.data);
                                            }
                                        }).removeClass("dx-button dx-button-normal dx-widget")
                                    ).append(
                                        $("<a style='display: inline-block; text-decoration: none; visibility:" + Casos_PermisosUsuario_Editar + " ' class='dx-link dx-link-delete dx-icon-tel'></a>&nbsp;&nbsp;").dxButton({
                                            hint: 'Atender',
                                            onClick: function () {
                                                if (options.data.DatFechaSol == null) {
                                                    SrvCasos.AtenderCaso(options.data.IntIdEvento).then(function (response) {
                                                        DevExpress.ui.notify("Caso #" + options.data.IntIdEvento + " atendido exitosamente.", 'success', 3000);
                                                        //LoadSwalBasic('success', 'Notificación', "Caso #" + options.data.IntIdEvento + " atendido exitosamente.", 'btn btn-success', 'Aceptar');
                                                        $("#gridCasos").dxDataGrid("instance").refresh();
                                                    })
                                                }
                                            }
                                        }).removeClass("dx-button dx-button-normal dx-widget")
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
                                caption: 'Pr',
                                dataField: 'IntPrioridad',
                                width: 60,
                                alignment: 'center',
                                cellTemplate: function (container, options) {

                                    // Obtener prioridad
                                    let prioridadCaso = options.value ? options.value : 0;

                                    var datos = prioridadesData.find(prioridad => prioridad.IntIdCodigo == prioridadCaso);

                                    let colorBgPrioridad = datos.IntColor;

                                    let txtColor = "#383838";
                                    let txtPrioridad = "Prioridad: " + datos.StrDescripcion;

                                    container.context.title = txtPrioridad;

                                    if (Valores_Defecto.IntColorEstado == 2) {
                                        $("<div class='d-inline-flex justify-content-center align-items-center'>")
                                            .append($("<div title='" + txtPrioridad + "' style='height: 20px; width: 20px; text-align: center; line-height: 20px; border-radius: 50%; font-weight: bold; color:" + txtColor + "; background-color:" + colorBgPrioridad + ";'>" + prioridadCaso + "</div>"))
                                            //.append($("<div class='ml-1'>-</div>"))
                                            //.append($("<div class='ml-1'>" + datos.StrDescripcion + "</div>"))
                                            .appendTo(container);

                                    } else {
                                        $("<div class='d-inline-flex justify-content-center align-items-center'>")
                                            .append($("<div>" + prioridadCaso + "</div>"))
                                            .appendTo(container);
                                    }
                                },
                            },
                            {
                                caption: 'Caso',
                                width: 80,
                                dataField: 'IntIdEvento',
                                dataType: 'number',
                                alignment: 'center',
                                showInColumnChooser: false,
                            },
                            {
                                caption: 'Tipo',
                                dataField: 'StrTipoEvento',
                                dataType: 'string',
                                alignment: 'center',
                                lookup: {
                                    dataSource: DevExpress.data.AspNet.createStore({
                                        key: 'StrIdTipo',
                                        loadUrl: `${sessionStorage.getItem("RutaServicios")}api/TiposEvento/ObtenerLista?valida_permiso=false`,
                                        loadParams: { select: "[ 'StrIdTipo','StrDescripcion']" },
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
                                width: 90,
                                alignment: (Valores_Defecto.IntColorEstado == 1) ? 'left' : 'center',
                                cellTemplate: function (container, options) {

                                    // Obtener prioridad
                                    let estadoCaso = options.value ? options.value : 0;

                                    var datos = estadosData.find(estado => estado.IntIdEstado == estadoCaso);

                                    let colorBgEstado = datos.IntColor;
                                    let txtColor = "#383838";
                                    let txtEstado = "Estado: " + datos.StrDescripcion;

                                    container.context.title = txtEstado;
                                    if (Valores_Defecto.IntColorEstado == 1) {
                                        $("<div class='d-inline-flex justify-content-center align-items-center' style='padding-left: 5px;'>")
                                            .append($("<div title='" + txtEstado + "' style='height: 20px; width: 20px; text-align: center; line-height: 20px; border-radius: 50%; font-weight: bold; color:" + txtColor + "; background-color:" + colorBgEstado + ";'>" + estadoCaso + "</div>"))
                                            .append($("<div class='ml-1'>-</div>"))
                                            .append($("<div class='ml-1'>" + datos.StrDescripcion + "</div>"))
                                            .appendTo(container);
                                    } else {
                                        $("<div class='d-inline-flex justify-content-center align-items-center'>")
                                            .append($("<div>" + datos.StrDescripcion + "</div>"))
                                            .appendTo(container);
                                    }

                                },
                            },
                            {
                                caption: 'Nivel',
                                dataField: 'IntNivel',
                                alignment: 'center',
                                width: 80,
                                lookup: {
                                    dataSource: DevExpress.data.AspNet.createStore({
                                        key: 'IntIdNivel',
                                        loadUrl: `${sessionStorage.getItem("RutaServicios")}api/NivelEvento/ObtenerLista?valida_permiso=false`,
                                        loadParams: { select: "[ 'IntIdNivel','StrDescripcion']" },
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
                                caption: 'Transacción',
                                dataField: 'IntTransaccion',
                                alignment: 'center',
                                visible: Valores_Defecto.IntMostrarTransDoc,
                                showInColumnChooser: Valores_Defecto.IntMostrarTransDoc,
                            },
                            {
                                caption: 'Documento',
                                dataField: 'IntDocumento',
                                alignment: 'center',
                                visible: Valores_Defecto.IntMostrarTransDoc,
                                showInColumnChooser: Valores_Defecto.IntMostrarTransDoc,
                            },
                            //{
                            //    caption: 'Fecha Vence',
                            //    visible: Valores_Defecto.IntMostrarFecVen,
                            //    cellTemplate: function (container, options) {
                            //        console.log(options)
                            //        if (Valores_Defecto.IntMostrarFecVen) {
                            //            SrvDocumentos.ObtenerDocTrxSinPermiso(options.data.IntTransaccion, options.data.IntDocumento).then(function (data) {
                            //                var fecha = moment(data.DatVencimiento);
                            //                var fechaFormateada = fecha.format("YYYY-MM-DD hh:mm a")
                            //                $('<span>' + (fechaFormateada) + '</span>').appendTo(container);
                            //            });
                            //        }
                            //    },
                            //},
                            {
                                caption: 'Tercero',
                                dataField: 'StrTercero',
                                dataType: 'string',
                                alignment: 'left',
                                width: 250,
                                allowSearch: false,  //se bloquea para que el search panel no tenga error en la busqueda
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
                                    //searchMode: "contains",
                                    //searchExpr: ['StrIdTercero', 'StrNombre'],
                                    valueExpr: 'StrIdTercero',
                                    displayExpr: function (item) {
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
                                alignment: 'center',
                                visible: false,
                                lookup: {
                                    dataSource: DevExpress.data.AspNet.createStore({
                                        key: 'StrIdReferencia',
                                        loadUrl: sessionStorage.getItem("RutaServicios") + "api/Referencias/ObtenerLista?valida_permiso=false",
                                        loadParams: { select: "[ 'StrIdReferencia','StrDescripcion']" },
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
                                caption: 'Recibió',
                                dataField: 'StrRecibio',
                                alignment: 'center',
                                dataType: 'string',
                                visible: false,
                            },
                            {
                                caption: 'Fecha',
                                dataField: 'DatFecha',
                                dataType: 'datetime',
                                format: "yyyy-MM-dd hh:mm a",
                                alignment: 'center',
                                width: 140,
                            },
                            {
                                caption: 'Tiempo transcurrido',
                                dataField: 'StrTiempo',
                                alignment: 'center',
                                allowSearch: false,  //se bloquea para que el search panel no tenga error en la busqueda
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
                                alignment: 'center',
                            },
                            {
                                caption: 'Fecha de atención',
                                dataField: 'DatFechaSol',
                                dataType: 'datetime',
                                format: "yyyy-MM-dd hh:mm a",
                                alignment: 'center',
                                width: 140,
                            },
                            {
                                caption: 'Última actualización',
                                dataField: 'DatFechaUltAct',
                                dataType: 'datetime',
                                format: "yyyy-MM-dd hh:mm a",
                                alignment: 'center',
                                visible: false,
                            },
                            {
                                caption: Valores_Defecto.StrDesFecha1,
                                dataField: 'DatFechaProy',
                                dataType: 'datetime',
                                format: "yyyy-MM-dd hh:mm a",
                                visible: Valores_Defecto.IntFecha1,
                                showInColumnChooser: Valores_Defecto.IntFecha1,
                                alignment: 'center',
                            },
                            {
                                caption: Valores_Defecto.StrDesFecha2,
                                dataField: 'DatFecha2',
                                dataType: 'datetime',
                                format: "yyyy-MM-dd hh:mm a",
                                visible: Valores_Defecto.IntFecha2,
                                showInColumnChooser: Valores_Defecto.IntFecha2,
                                alignment: 'center',
                            },
                            {
                                caption: Valores_Defecto.StrDesFecha3,
                                dataField: 'DatFecha3',
                                dataType: 'datetime',
                                format: "yyyy-MM-dd hh:mm a",
                                visible: Valores_Defecto.IntFecha3,
                                showInColumnChooser: Valores_Defecto.IntFecha3,
                                alignment: 'center',
                            },
                            {
                                caption: Valores_Defecto.StrDesFecha4,
                                dataField: 'DatFecha4',
                                dataType: 'datetime',
                                format: "yyyy-MM-dd hh:mm a",
                                visible: Valores_Defecto.IntFecha4,
                                showInColumnChooser: Valores_Defecto.IntFecha4,
                                alignment: 'center',
                            },
                            {
                                caption: 'Fecha de cierre',
                                dataField: 'DatFechaCerro',
                                dataType: 'datetime',
                                format: "yyyy-MM-dd hh:mm a",
                                alignment: 'center',
                                visible: false,
                            },
                            {
                                caption: 'Usuario asignado',
                                dataField: 'StrUsuarioAsignado',
                                width: 0,
                                alignment: 'center',
                                visible: false,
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
                            //    caption: 'Oportunidad',
                            //    dataField: 'Oportunidad'
                            //},                                
                            //{
                            //    caption: 'StrUsuarioCerro',
                            //    dataField: 'StrUsuarioCerro'
                            //},                              
                            {
                                caption: 'Síntoma',
                                dataField: 'StrDescripcion',
                                width: 230,
                            },
                            //{
                            //    caption: 'StrDiagnostico',
                            //    dataField: 'StrDiagnostico'
                            //},
                            //{
                            //    caption: 'DatFechaDiagnostico',
                            //    dataField: 'DatFechaDiagnostico'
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
                            {
                                caption: 'IntPorAvance',
                                dataField: 'IntPorAvance',
                                visible: false,
                                showInColumnChooser: false,
                                allowSearch: false,  //se bloquea para que el search panel no tenga error en la busqueda
                            },
                        ],
                        summary: {
                            totalItems: [{
                                column: "IntIdEvento",
                                summaryType: "count",
                                displayFormat: "{0} Casos"
                            }]
                        },
                        masterDetail: {
                            enabled: false,
                            template(container, options) {
                                // Obtener info caso
                                const currentCasoData = options.data;

                                container.append($(`<div class="infoCaso"><p class="solicitaCaso" style="line-height: 15px;"><b>Solicita:</b> ${currentCasoData.StrSolicito}</p><p class="sintomaCaso" style="line-height: 15px;"><b>Síntoma:</b> ${currentCasoData.StrDescripcion}</p><p class="solucionCaso" style="line-height: 15px;"><b>Solución:</b> ${currentCasoData.StrSolucion}</p></div>`));
                            },
                        },
                    }).dxDataGrid('instance');

                });
            });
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
app.controller('GestionCasosController', function GestionCasosController($scope, $rootScope, $location, SrvListaGenerica, SrvCasos, SrvEstados, SrvEmpresas, SrvReferencias, SrvDetalleEventos, SrvPrioridadesEventos, SrvGestionDocumentos, SrvTerceros) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));
    var NitEmpresa = JSON.parse(sessionStorage.getItem("NitEmpresa"));

    //if (NitEmpresa == "811021438" || NitEmpresa == "8897") {
    //    $("#casos_prioridad").removeClass("d-none");
    //} else {
    //    $("#casos_prioridad").addClass("d-none");
    //}

    if (Valores_Defecto.IntFecha1) {
        $("#casosgestion_fecha1").removeClass("d-none");
        //document.querySelector('#dato1IdT').innerText = valorIdlabelT;
    } else {
        $("#casosgestion_fecha1").addClass("d-none");
    }


    if (Valores_Defecto.IntFecha2) {
        $("#casosgestion_fecha2").removeClass("d-none");
    } else {
        $("#casosgestion_fecha2").addClass("d-none");
    }


    if (Valores_Defecto.IntFecha3) {
        $("#casosgestion_fecha3").removeClass("d-none");
    } else {
        $("#casosgestion_fecha3").addClass("d-none");
    }


    if (Valores_Defecto.IntFecha4) {
        $("#casosgestion_fecha4").removeClass("d-none");
    } else {
        $("#casosgestion_fecha4").addClass("d-none");
    }

    var estado_gestion = false;

    // Declarar variables
    var Datos_Casos_IntIdEvento,
        Datos_Eventos_StrTercero = "",
        Datos_Eventos_StrSolicito = "",
        Datos_Eventos_StrDescripcion = "",
        Datos_Eventos_StrDiagnostico = "",
        Datos_Eventos_StrCausa = "",
        Datos_Eventos_StrTipoEvento = "",
        Datos_Eventos_IntEstado,
        Datos_Eventos_IntNivel,
        Datos_Eventos_StrUsuarioAsignado = "",
        Datos_Eventos_StrArea = "",
        Datos_Eventos_StrVersion = "",
        Datos_Eventos_IntPorAvance = 0,
        Datos_Eventos_StrSolucion = "",
        Datos_Eventos_DatFechaInicio,
        Datos_Eventos_DatFechaProy,
        Datos_Eventos_DatFecha2,
        Datos_Eventos_DatFecha3,
        Datos_Eventos_DatFecha4,

        Datos_Eventos_IntReqAccion = 0,
        Datos_Eventos_IntAccion = 0,
        Datos_Eventos_IntSatisfaccion = 0,

        Datos_Eventos_IntEmpresa,
        Datos_Eventos_IntTransaccion,
        Datos_Eventos_IntDocumento,
        Datos_Eventos_DatFecha,
        Datos_Eventos_Oportunidad,
        Datos_Eventos_StrRecibio = "",
        Datos_Eventos_StrAtendio = "",
        Datos_Eventos_StrUsuarioCerro = "",
        Datos_Eventos_DatFechaSol,
        Datos_Eventos_StrReferencia = "",
        Datos_Eventos_StrTipoEventoI = "",
        Datos_Eventos_DatFechaDiagnostico,
        Datos_Eventos_DatFechaCerro,
        Datos_Eventos_DatFechaUltAct,
        Datos_Eventos_StrTiempo = "",
        Datos_Eventos_IntValor,
        Datos_Eventos_IntActualizado,
        Datos_Eventos_IntPrioridad,
        Datos_Eventos_IntEnvioEmail,
        Datos_Eventos_IntEventoOrigen,
        Datos_Eventos_StrParametro4 = "",

        Datos_Eventos_StrActividad = "",
        Datos_Eventos_StrDetalle = "Escalamiento",
        Datos_Eventos_StrUsuarioEmail = "";

    var generalTabLink = document.getElementById('Casos_Tabs_General_link');
    var archivosTabLink = document.getElementById('Casos_Tabs_Archivos_link');
    var casosTabLink = document.getElementById('Casos_Tabs_Casos_link');

    generalTabLink.addEventListener('click', function () {
        $("#BtnGestionCrearCaso").removeClass("d-none");
        $("#CasosGestion_BtnIniciar").removeClass("d-none");
        $("#CasosGestion_BtnFinalizar").removeClass("d-none");
    });

    archivosTabLink.addEventListener('click', function () {
        $("#BtnGestionCrearCaso").addClass("d-none");
        $("#CasosGestion_BtnIniciar").addClass("d-none");
        $("#CasosGestion_BtnFinalizar").addClass("d-none");
    });

    casosTabLink.addEventListener('click', function () {
        $("#BtnGestionCrearCaso").addClass("d-none");
        $("#CasosGestion_BtnIniciar").addClass("d-none");
        $("#CasosGestion_BtnFinalizar").addClass("d-none");
    });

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
        if (empresaActual == null) {
            return;
        }

        // Actualizar etiquetas campos fechas
        // Fecha 1
        if (empresaActual.StrDesFecha1) {
            $("#CasosGestion_Fecha1").dxDateBox("instance").option("label", empresaActual.StrDesFecha1);
        }
        // Fecha 2
        if (empresaActual.StrDesFecha2) {
            $("#CasosGestion_Fecha2").dxDateBox("instance").option("label", empresaActual.StrDesFecha2);
        }
        // Fecha 3
        if (empresaActual.StrDesFecha3) {
            $("#CasosGestion_Fecha3").dxDateBox("instance").option("label", empresaActual.StrDesFecha3);
        }
        // Fecha 4
        if (empresaActual.StrDesFecha4) {
            $("#CasosGestion_Fecha4").dxDateBox("instance").option("label", empresaActual.StrDesFecha4);
        }
    });

    // Número de caso
    const CasosGestion_NumCaso = $("#CasosGestion_Caso").dxNumberBox({
        tabIndex: codpermiso_Casos + 30,
        label: "Número de caso",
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
                        if (Datos_Casos_IntIdEvento === '' || Datos_Casos_IntIdEvento == null) {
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
            if (Datos_Casos_IntIdEvento === '' || Datos_Casos_IntIdEvento == null) {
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
                if (Datos_Casos_IntIdEvento === '' || Datos_Casos_IntIdEvento == null) {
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
    CargarListaLookupC("api/Terceros/Obtener?valida_permiso=false", "CasosGestion_Tercero", "Terceros", "StrIdTercero", "StrNombre", codpermiso_Casos);
    const CasosGestion_Tercero = $("#CasosGestion_Tercero").dxLookup({
        tabIndex: codpermiso_Casos + 31,
        label: "Tercero",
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
            if (Datos_Eventos_StrTercero == '' || Datos_Eventos_StrTercero == null) {
                $('#CasosGestion_Tercero').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Tercero requerido(a)'
                        },
                    ]
                });
            } else {
                ObtenerRefenciasDelTerceroGestionCaso(Datos_Eventos_StrTercero);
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
    let CasosGestion_Solicito = $("#CasosGestion_Solicito").dxTextBox({
        tabIndex: codpermiso_Casos + 32,
        label: "Solicita",
        onValueChanged: function (e) {
            // Actualizar variable
            Datos_Eventos_StrSolicito = e.value;
        },
    }).dxTextBox('instance');

    let CasosGestion_Perfiles = $("#CasosGestion_Perfiles").dxSelectBox({
        tabIndex: codpermiso_Casos + 33,
        label: "Perfiles",
        displayExpr: function (item) {
            if (!item) {
                return '';
            }
            return `${item}`;
        },
        inputAttr: { 'aria-label': 'Contactos' },
        noDataText: 'No se encontraron contactos para el tercero y la referencia actual.',
        searchEnabled: true,
        acceptCustomValue: true,
        onValueChanged: function (e) {
            CasosGestion_Sintoma.focus();
            $("#CasosGestion_Solicito").dxTextBox({ value: e.value });
            apertura_select = true;
        },
        onKeyDown: function (e) {
            if (e.event.which == 13) {

                var selectBox = e.component;

                if (selectBox.option("opened")) {
                    selectBox.close();
                    CasosGestion_Sintoma.focus();
                } else if (!apertura_select) {
                    selectBox.open();

                }
                apertura_select = false;

                e.event.preventDefault();
            }
        },
    }).dxSelectBox('instance');

    // Síntoma
    const CasosGestion_Sintoma = $("#CasosGestion_Sintoma").dxTextArea({
        //tabIndex: codpermiso_Casos + 34,
        label: "Síntoma",
        height: 80,
        maxLength: 1000,
        inputAttr: { 'aria-label': 'Síntoma' },
        onValueChanged(e) {
            // Obtener valor campo
            Datos_Eventos_StrDescripcion = e.value;
        },
    }).dxValidator({
        validationGroup: ValidarGestionCasos,
        validationRules: [
        {
            type: "stringLength",
            max: 1000,
            message: "El sintoma no puede ser mayor a 1000 caracteres"
        }
        ]
    }).dxTextArea('instance');

    // Prioridad
    SrvPrioridadesEventos.ObtenerSinPermiso().then(function (prioridades) {
        CargarListaLookupC("api/PrioridadesEventos/ConsultarNew?valida_permiso=false", "CasosGestion_Prioridad", "Prioridades", "IntIdCodigo", "StrDescripcion", codpermiso_Casos);
        const CasosGestion_Prioridad = $("#CasosGestion_Prioridad").dxLookup({
            label: "Prioridad",
            tabIndex: codpermiso_Casos + 35,
            dropDownOptions: {
                hideOnOutsideClick: true,
                showTitle: true,
            },
            onValueChanged: function (data) {
                // Obtener valor campo
                Datos_Eventos_IntPrioridad = data.value;

                // Validar campo vacío
                if (Datos_Eventos_IntPrioridad == '' || Datos_Eventos_IntPrioridad == null) {
                    $('#CasosGestion_Prioridad').dxLookup({}).dxValidator({
                        validationGroup: ValidarGestionCasos,
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Prioridad requerido(a)'
                            },
                        ]
                    });
                }
            },
            fieldTemplate: function (item) {
                if (!item) {
                    return '';
                }

                try {
                    var prioridadesData = prioridades.Datos;
                    var descripcion = item.StrDescripcion;
                    var txtColor = "#383838";
                    var txtPrioridad = "Prioridad: " + item.StrDescripcion;

                    // Obtener prioridad
                    var prioridadCaso = item.IntIdCodigo ? item.IntIdCodigo : 0;
                    var datos = prioridadesData.find(prioridad => prioridad.IntIdCodigo == prioridadCaso);
                    var colorBgPrioridad = datos.IntColor;

                    return $("<div class='d-inline-flex justify-content-center align-items-center'>")
                    .append($("<div title='" + txtPrioridad + "' style='height: 15px; width: 15px; line-height: 15px; border-radius: 50%; text-align: center; font-weight: bold; color:" + txtColor + "; background-color:" + colorBgPrioridad + ";'>" + prioridadCaso + "</div>"))
                    .append($('<span style="padding-left: 5px;">').text(' - ' + descripcion));
                } catch (e) { }
            },
            itemTemplate: function (template) {

                var prioridadesData = prioridades.Datos;
                var descripcion = template.StrDescripcion;
                var txtColor = "#383838";
                var txtPrioridad = "Prioridad: " + template.StrDescripcion;

                // Obtener prioridad
                var prioridadCaso = template.IntIdCodigo ? template.IntIdCodigo : 0;
                var datos = prioridadesData.find(prioridad => prioridad.IntIdCodigo == prioridadCaso);
                var colorBgPrioridad = datos.IntColor;

                return $("<div class='d-inline-flex justify-content-center align-items-center'>")
                .append($("<div title='" + txtPrioridad + "' style='height: 20px; width: 20px; line-height: 20px; border-radius: 50%; text-align: center; font-weight: bold; color:" + txtColor + "; background-color:" + colorBgPrioridad + ";'>" + prioridadCaso + "</div>"))
                .append($('<span style="padding-left: 5px;">').text(' - ' + descripcion));

            }
        }).dxValidator({
            validationGroup: ValidarGestionCasos,
            validationRules: [
                {
                    type: 'required',
                    message: 'Prioridad requerido(a)'
                },
            ]
        }).dxLookup('instance');
    });

    // Diágnostico
    CargarListaLookupC("api/Diagnosticos/ConsultarNew?valida_permiso=false", "CasosGestion_Diagnostico", "Diágnosticos", "StrIdDiagnostico", "StrDescripcion", codpermiso_Casos);
    const CasosGestion_Diagnostico = $("#CasosGestion_Diagnostico").dxLookup({
        tabIndex: codpermiso_Casos + 36,
        label: "Diagnóstico",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        fieldTemplate: function (item) {
            if (!item) {
                return '';
            }

            try {
                return `${item.StrIdDiagnostico} - ${item.StrDescripcion}`;
            } catch (e) { }
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Eventos_StrDiagnostico = data.value;

            // Validar campo vacío
            if (Datos_Eventos_StrDiagnostico === '' || Datos_Eventos_StrDiagnostico == null) {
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

    // Causa {    ID: 2,    Descripcion: 'Casos',    } //Las causas aqui son de tipo 2
    CargarListaLookupC("api/Causas/ConsultarNew?valida_permiso=false&tipo=2", "CasosGestion_Causa", "Causas", "StrIdCausa", "StrDescripcion", codpermiso_Casos);
    const CasosGestion_Causa = $("#CasosGestion_Causa").dxLookup({
        tabIndex: codpermiso_Casos + 37,
        label: "Causa",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        fieldTemplate: function (item) {
            if (!item) {
                return '';
            }

            try {
                return `${item.StrIdCausa} - ${item.StrDescripcion}`;
            } catch (e) { }
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Eventos_StrCausa = data.value;

            // Validar campo vacío
            if (Datos_Eventos_StrCausa === '' || Datos_Eventos_StrCausa == null) {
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
    CargarListaLookupC("api/TiposEvento/ConsultarNew?valida_permiso=false", "CasosGestion_Tipo", "Tipos", "StrIdTipo", "StrDescripcion", codpermiso_Casos);
    const CasosGestion_Tipo = $("#CasosGestion_Tipo").dxLookup({
        label: "Tipo",
        tabIndex: codpermiso_Casos + 38,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        fieldTemplate: function (item) {
            if (!item) {
                return '';
            }

            try {
                return `${item.StrIdTipo} - ${item.StrDescripcion}`;
            } catch (e) { }
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_StrTipoEvento = e.value;

            // Validar campo vacío
            if (Datos_Eventos_StrTipoEvento === '' || Datos_Eventos_StrTipoEvento == null) {
                $('#CasosGestion_Tipo').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Tipo requerido(a)'
                        },
                    ]
                });
            } else {
                ObtenerActividadesDelTipo(Datos_Eventos_StrTipoEvento);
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
    CargarListaLookupC("api/Estados/ConsultarNew?valida_permiso=false", "CasosGestion_Estado", "Estados", "IntIdEstado", "StrDescripcion", codpermiso_Casos);
    const CasosGestion_Estado = $("#CasosGestion_Estado").dxLookup({
        tabIndex: codpermiso_Casos + 39,
        label: "Estado",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        fieldTemplate: function (item) {
            if (!item) {
                return '';
            }

            try {
                return `${item.IntIdEstado} - ${item.StrDescripcion}`;
            } catch (e) { }
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_IntEstado = e.value;

            // Validar campo vacío
            if (Datos_Eventos_IntEstado === '' || Datos_Eventos_IntEstado == null) {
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

            SrvEstados.ConsultarEstadoCerrado(e.value).then(function (resp) {
                // Obtener datos caso
                let estado = resp.Datos;

                // Validar si el caso está vacío
                if (estado != null) {
                    // Desahbilitar campos si el caso está cerrado
                    if (estado.IntEditar == 0) {

                        SrvDetalleEventos.ObtenerActividadPendiente(Datos_Casos_IntIdEvento).then(function (sin_finalizar) {
                            if (sin_finalizar) {
                                LoadSwalBasic('warning', 'Notificación', "Evento con actividades pendientes", 'btn btn-warning', 'Aceptar');
                                Datos_Eventos_IntEstado = e.previousValue;
                                $("#CasosGestion_Estado").dxLookup({ value: Datos_Eventos_IntEstado });
                            } else {
                                if (e.event != undefined) {
                                    LoadSwalConfirm('warning', 'Notificación', '¿Desea cerrar el caso?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', confirmaCerrarCaso, true, cancelaCarrarCaso, e.previousValue);
                                }
                            }
                        })
                    }
                }
            });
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

    function confirmaCerrarCaso(cierra_caso) {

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
            StrReferencia: Datos_Eventos_StrReferencia,
            StrUsuarioAsignado: Datos_Eventos_StrUsuarioAsignado,
            StrArea: Datos_Eventos_StrArea,
            StrVersion: Datos_Eventos_StrVersion,
            IntPorAvance: Datos_Eventos_IntPorAvance,
            StrSolucion: Datos_Eventos_StrSolucion,
            DatFechaInicio: Datos_Eventos_DatFechaInicio,
            DatFechaProy: Datos_Eventos_DatFechaProy,
            DatFecha2: Datos_Eventos_DatFecha2,
            DatFecha3: Datos_Eventos_DatFecha3,
            DatFecha4: Datos_Eventos_DatFecha4,
            IntReqAccion: Datos_Eventos_IntReqAccion,
            IntAccion: Datos_Eventos_IntAccion,
            IntSatisfaccion: Datos_Eventos_IntSatisfaccion,
            IntPrioridad: Datos_Eventos_IntPrioridad,
        });

        SrvCasos.CerrarCaso(ObjEventos).then(function (data) {
            $('#CasosGestion_Solicito').dxTextBox({ disabled: cierra_caso });
            $('#CasosGestion_Sintoma').dxTextArea({ readOnly: cierra_caso });
            $('#CasosGestion_Prioridad').dxLookup({ disabled: cierra_caso });
            $('#CasosGestion_Diagnostico').dxLookup({ disabled: cierra_caso });
            $('#CasosGestion_Causa').dxLookup({ disabled: cierra_caso });
            $('#CasosGestion_Tipo').dxLookup({ disabled: cierra_caso });
            $('#CasosGestion_Estado').dxLookup({ disabled: cierra_caso });
            $('#CasosGestion_Nivel').dxLookup({ disabled: cierra_caso });
            $('#CasosGestion_Referencia').dxLookup({ disabled: cierra_caso });
            $('#CasosGestion_UsuarioAsignado').dxLookup({ disabled: cierra_caso });
            $('#CasosGestion_Area').dxLookup({ disabled: cierra_caso });
            $('#CasosGestion_Version').dxLookup({ disabled: cierra_caso });
            $('#CasosGestion_StrParametro4').dxLookup({ disabled: cierra_caso });
            $('#CasosGestion_PorcentajeAvance').dxSlider({ disabled: cierra_caso });
            $('#CasosGestion_Solucion').dxTextArea({ readOnly: cierra_caso });
            $('#CasosGestion_FechaInicio').dxDateBox({ disabled: cierra_caso });
            $('#CasosGestion_Fecha1').dxDateBox({ disabled: cierra_caso });
            $('#CasosGestion_Fecha2').dxDateBox({ disabled: cierra_caso });
            $('#CasosGestion_Fecha3').dxDateBox({ disabled: cierra_caso });
            $('#CasosGestion_Fecha4').dxDateBox({ disabled: cierra_caso });
            $('#CasosGestion_ReqAccionCorrectiva').dxCheckBox({ disabled: cierra_caso });
            $('#txtEventos_IntAccion').dxTextBox({ disabled: cierra_caso });
            $('#CasosGestion_Satisfaccion').dxCheckBox({ disabled: cierra_caso });
            $("#CasosGestion_Perfiles").dxSelectBox({ disabled: cierra_caso });
            $("#CasosGestion_Actividad").dxLookup({ disabled: cierra_caso });
            $("#CasosGestion_Detalle").dxTextArea({ readOnly: cierra_caso });
            $("#CasosGestion_EnviarMail").dxLookup({ disabled: cierra_caso });
            $("#CasosGestion_BtnIniciar").dxButton({ disabled: cierra_caso });
            $("#CasosGestion_BtnFinalizar").dxButton({ disabled: cierra_caso });

            $("#gridCasos").dxDataGrid("instance").refresh();
        });

    };

    function cancelaCarrarCaso(valor_anterior) {
        Datos_Eventos_IntEstado = valor_anterior;
        $("#CasosGestion_Estado").dxLookup({ value: Datos_Eventos_IntEstado });
    };

    // Nivel
    CargarListaLookupC("api/NivelEvento/ConsultarNew?valida_permiso=false", "CasosGestion_Nivel", "Niveles", "IntIdNivel", "StrDescripcion", codpermiso_Casos);
    const CasosGestion_Nivel = $("#CasosGestion_Nivel").dxLookup({
        tabIndex: codpermiso_Casos + 40,
        label: "Nivel",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        fieldTemplate: function (item) {
            if (!item) {
                return '';
            }

            try {
                return `${item.IntIdNivel} - ${item.StrDescripcion}`;
            } catch (e) { }
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_IntNivel = e.value;

            // Validar campo vacío
            if (Datos_Eventos_IntNivel === '' || Datos_Eventos_IntNivel == null) {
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
    //CargarListaLookupC("api/Referencias/ObtenerLista?valida_permiso=false", "CasosGestion_Referencia", "Referencias", "StrIdReferencia", "StrDescripcion", codpermiso_Casos);
    function ObtenerRefenciasDelTerceroGestionCaso(tercero) {

        $.ajax({
            url: sessionStorage.getItem("RutaServicios") + 'api/Referencias/ObtenerLista?tercero=' + tercero,
            type: 'GET',
            headers:
            {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            success: function (resp) {
                const CasosGestion_Referencia = $("#CasosGestion_Referencia").dxLookup({
                    dataSource: resp,
                    searchExpr: ['StrIdReferencia', 'StrDescripcion'],
                    valueExpr: 'StrIdReferencia',
                    displayExpr: 'StrDescripcion',
                    showPopupTitle: false,
                    placeholder: "Seleccionar Referencias",
                    tabIndex: codpermiso_Casos + 41,
                    label: "Referencia",
                    dropDownOptions: {
                        hideOnOutsideClick: true,
                        showTitle: true,
                    },
                    fieldTemplate: function (datos) {
                        try {
                            if (datos != null) {
                                return datos.StrIdReferencia + ' - ' + datos.StrDescripcion;
                            } else {
                                return '';
                            }
                        } catch (e) { }
                    },
                    itemTemplate: function (datos) {
                        try {
                            if (datos != null) {
                                return datos.StrIdReferencia + ' - ' + datos.StrDescripcion;
                            } else {
                                return '';
                            }
                        } catch (e) { }
                    },
                    onValueChanged: function (e) {
                        // Obtener valor campo
                        Datos_Eventos_StrReferencia = e.value;

                        // Validar campo vacío
                        if (Datos_Eventos_StrReferencia === '' || Datos_Eventos_StrReferencia == null) {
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

                        // Consultar lista de contactos del tercero
                        SrvCasos.ContactosReferencia(Datos_Eventos_StrTercero, Datos_Eventos_StrReferencia).then(function (response) {
                            let listaContactos = response;

                            // Limpiar campo Solicita                
                            $("#CasosGestion_Perfiles").dxSelectBox({ value: null });

                            // Limpiar lista de contactos
                            $("#CasosGestion_Perfiles").dxSelectBox({ dataSource: null });
                            $("#CasosGestion_Perfiles").dxSelectBox('instance').option('items', null);

                            // Actualizar lista Solicita
                            CasosGestion_Perfiles.option('items', listaContactos);
                        });

                        if (Valores_Defecto.IntCasoValidaContrato) {
                            SrvReferencias.ValidaContrato(Datos_Eventos_StrTercero, Datos_Eventos_StrReferencia).then(function (response) {
                                if (!response) {
                                    LoadSwalBasic('error', 'Notificación', "Tercero Referencia Invalido.", 'btn btn-danger', 'Aceptar');

                                    // Limpiar Referencia
                                    $('#CasosGestion_Referencia').dxLookup({ value: null }).dxValidator({ validationRules: [] });
                                }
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

            }
        })
    };

    // Usuario asignado
    CargarListaLookupC("api/Usuarios/ConsultarActivos?valida_permiso=false", "CasosGestion_UsuarioAsignado", "Usuarios", "StrIdUsuario", "StrNombre", codpermiso_Casos);
    const CasosGestion_UsuarioAsignado = $("#CasosGestion_UsuarioAsignado").dxLookup({
        tabIndex: codpermiso_Casos + 42,
        label: "Asignado a",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        fieldTemplate: function (item) {
            if (!item) {
                return '';
            }

            try {
                return `${item.StrIdUsuario} - ${item.StrNombre}`;
            } catch (e) { }
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_StrUsuarioAsignado = e.value;
        },
    }).dxLookup('instance');

    // Área
    CargarListaLookupC("api/Areas/ConsultarNew?valida_permiso=false", "CasosGestion_Area", "Áreas", "StrIdArea", "StrDescripcion", codpermiso_Casos);
    const CasosGestion_Area = $("#CasosGestion_Area").dxLookup({
        tabIndex: codpermiso_Casos + 43,
        label: "Área",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        fieldTemplate: function (item) {
            if (!item) {
                return '';
            }

            try {
                return `${item.StrIdArea} - ${item.StrDescripcion}`;
            } catch (e) { }
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_StrArea = e.value;

            // Validar campo vacío
            if (Datos_Eventos_StrArea === '' || Datos_Eventos_StrArea == null) {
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
    CargarListaLookupC("api/Versiones/ConsultarNew?valida_permiso=false", "CasosGestion_Version", "Versiones", "StrIdVersion", "StrDescripcion", codpermiso_Casos);
    const CasosGestion_Version = $("#CasosGestion_Version").dxLookup({
        tabIndex: codpermiso_Casos + 44,
        label: "Versión",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        fieldTemplate: function (item) {
            if (!item) {
                return '';
            }

            try {
                return `${item.StrIdVersion} - ${item.StrDescripcion}`;
            } catch (e) { }
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_StrVersion = e.value;

            // Validar campo vacío
            if (Datos_Eventos_StrVersion === '' || Datos_Eventos_StrVersion == null) {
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

    // Parametro 4 CRM
    CargarListaLookupC("api/CrmParametro4/ConsultarNew?valida_permiso=false", "CasosGestion_StrParametro4", "Parametro 4", "StrIdParametro", "StrDescripcion", codpermiso_Casos);
    const CasosGestion_StrParametro4 = $("#CasosGestion_StrParametro4").dxLookup({
        tabIndex: codpermiso_Casos + 45,
        label: (Valores_Defecto.StrCrmParametro4 == "" || Valores_Defecto.StrCrmParametro4 == null) ? "Parámetro 4" : Valores_Defecto.StrCrmParametro4,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        fieldTemplate: function (item) {
            if (!item) {
                return '';
            }

            try {
                return `${item.StrIdParametro} - ${item.StrDescripcion}`;
            } catch (e) { }
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_StrParametro4 = e.value;

            // Validar campo vacío
            if (Datos_Eventos_StrParametro4 === '' || Datos_Eventos_StrParametro4 == null) {
                $('#CasosGestion_StrParametro4').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Parámetro 4 requerido(a)'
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
                message: 'Parámetro 4 requerido(a)'
            },
        ]
    }).dxLookup('instance');

    // Avance
    const CasosGestion_PorcentajeAvance = $('#CasosGestion_PorcentajeAvance').dxSlider({
        min: 0,
        max: 100,
        value: 0,
        text: "Avance",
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
            if (Datos_Eventos_IntPorAvance == 100) {
                $("#CasosGestion_PorcentajeAvance .dx-slider-range.dx-slider-range-visible").css({ "background": "green", "border-color": "green" });
                $("#CasosGestion_PorcentajeAvance .dx-slider-range.dx-slider-range-visible .dx-widget.dx-slider-handle").css("background-color", "green");
            } else {
                $("#CasosGestion_PorcentajeAvance .dx-slider-range.dx-slider-range-visible").css({ "background": "", "border-color": "" });
                $("#CasosGestion_PorcentajeAvance .dx-slider-range.dx-slider-range-visible .dx-widget.dx-slider-handle").css("background-color", "");
            }
        },
    }).dxSlider('instance');

    // Solución
    const CasosGestion_Solucion = $("#CasosGestion_Solucion").dxTextArea({
        //tabIndex: codpermiso_Casos + 46,
        label: "Solución",
        height: 80,
        maxLength: 1000,
        inputAttr: { 'aria-label': 'Solución' },
        onValueChanged(e) {
            // Obtener valor campo
            Datos_Eventos_StrSolucion = e.value;
        },
    }).dxValidator({
        validationGroup: ValidarGestionCasos,
        validationRules: [
        {
            type: "stringLength",
            max: 1000,
            message: "La solución no puede ser mayor a 1000 caracteres"
        }
        ]
    }).dxTextArea('instance');

    // Fecha de inicio
    const CasosGestion_FechaInicio = $("#CasosGestion_FechaInicio").dxDateBox({
        tabIndex: codpermiso_Casos + 47,
        label: "Fecha de inicio",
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
        tabIndex: codpermiso_Casos + 48,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_DatFechaProy = e.value;
        },
    }).dxDateBox('instance');

    // Fecha 2
    const CasosGestion_Fecha2 = $("#CasosGestion_Fecha2").dxDateBox({
        tabIndex: codpermiso_Casos + 49,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_DatFecha2 = e.value;
        },
    }).dxDateBox('instance');

    // Fecha 3
    const CasosGestion_Fecha3 = $("#CasosGestion_Fecha3").dxDateBox({
        tabIndex: codpermiso_Casos + 50,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_DatFecha3 = e.value;
        },
    }).dxDateBox('instance');

    // Fecha 4
    const CasosGestion_Fecha4 = $("#CasosGestion_Fecha4").dxDateBox({
        tabIndex: codpermiso_Casos + 51,
        dataType: "date",
        displayFormat: "yyyy-MM-dd",
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_DatFecha4 = e.value;
        },
    }).dxDateBox('instance');

    // ¿Requiere acción correctiva?
    $('#CasosGestion_ReqAccionCorrectiva').dxCheckBox({
        text: "¿Requiere acción correctiva?",
        tabIndex: codpermiso_Casos + 52,
        hit: 'Indica si el caso requiere una acción correctiva.',
        value: false,
        elementAttr: {
            'aria-label': '¿Requiere acción correctiva?',
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Eventos_IntReqAccion = (data.value == true) ? 1 : 0;
        }
    });

    // Satisfacción
    $('#CasosGestion_Satisfaccion').dxCheckBox({
        text: "Satisfacción",
        tabIndex: codpermiso_Casos + 53,
        hit: 'Indica si el cliente está satisfecha con la solución dada.',
        value: false,
        elementAttr: {
            'aria-label': 'Satisfacción',
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Eventos_IntSatisfaccion = (data.value == true) ? 1 : 0;
        }
    });

    //Cargar Detalle Evento
    function CargarDetalleEvento(Codigo_Evento, limpia) {

        gridDetalleEventos = $("#gridDetalleEventos").dxDataGrid({
            height: '180px',
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/DetalleEventos/ConsultarNew',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.data.filter = "['IntEvento','" + Codigo_Evento + "']"

                    ajaxOptions.data.sort = "[{ 'selector': 'IntId', 'desc': false }]";

                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            remoteOperations: true,
            key: "IdSeguridad",
            filterRow: {
                visible: false,
                applyFilter: "auto",
            },
            headerFilter: {
                visible: true
            },
            onToolbarPreparing: function (e) {

            },
            paging: {
                pageSize: 100
            },
            pager: {
                showPageSizeSelector: false,
                showInfo: false
            },
            selection: {
                mode: 'single',
            },
            onContentReady: function (e) {

                var data = $("#gridDetalleEventos").dxDataGrid("instance").getDataSource()._items;

                if (data.length != 0) {

                    var lastRowIndex = data.length - 1;
                    var lastRowKey = data[lastRowIndex].IdSeguridad;

                    if (!limpia) {
                        if (data.length > 0) {
                            $("#CasosGestion_Actividad").dxLookup({
                                value: data[0].StrActividad
                            });

                            $("#CasosGestion_Detalle").dxTextArea({
                                value: data[0].StrDetalle
                            });
                        }
                    }

                    setTimeout(function () {
                        $("#gridDetalleEventos").dxDataGrid({ focusedRowKey: lastRowKey });
                    }, 100);
                }

                $("#CasosGestion_Detalle_cursor").focus();
            },
            onFocusedRowChanged: function (e) {
                try {
                    if (e.row.data) {
                        $("#CasosGestion_Actividad").dxLookup({
                            value: e.row.data.StrActividad
                        });

                        $("#CasosGestion_Detalle").dxTextArea({
                            value: e.row.data.StrDetalle
                        });
                    }
                } catch (e) {
                    $("#gridCasos").dxDataGrid("instance").refresh();
                }
                $("#CasosGestion_Detalle_cursor").focus();
            },
            onSelectionChanged: function (e) {
                var data = e.selectedRowsData[0];

                if (data) {
                    $("#CasosGestion_Actividad").dxLookup({
                        value: data.StrActividad
                    });

                    $("#CasosGestion_Detalle").dxTextArea({
                        value: data.StrDetalle
                    });
                }
            },
            columns: [
                {
                    caption: "ID",
                    width: 30,
                    visible: true,
                    allowFiltering: false,
                    allowSorting: false,
                    allowEditing: false,
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        if (!options.row.isNewRow) {
                            // Obtener consecutivo
                            var consecutivo = (options.row.loadIndex + 1);

                            // Mostrar consecutivo
                            $('<span>' + (consecutivo) + '</span>').appendTo(container);
                        }
                    },
                },
                {
                    caption: 'Tipo',
                    dataField: 'StrTipoEvento',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdTipo',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/TiposEvento/ObtenerLista?valida_permiso=false`,
                            loadParams: { select: "[ 'StrIdTipo','StrDescripcion']" },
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
                    caption: 'Nivel',
                    dataField: 'IntNivel',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IntIdNivel',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/NivelEvento/ObtenerLista?valida_permiso=false`,
                            loadParams: { select: "[ 'IntIdNivel','StrDescripcion']" },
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
                    caption: 'Estado',
                    dataField: 'IntEstadoEvento',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'IntIdEstado',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Estados/ObtenerLista?valida_permiso=false`,
                            loadParams: { select: "[ 'IntIdEstado','StrDescripcion']" },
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
                    caption: 'Actividad',
                    dataField: 'StrActividad',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdActividad',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Actividades/ConsultarNew?valida_permiso=false`,
                            loadParams: { select: "[ 'StrIdActividad','StrDescripcion']" },
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdActividad',
                        displayExpr: 'StrDescripcion',
                    }
                },
                {
                    caption: 'Fecha',
                    dataField: 'DatFecha',
                    dataType: 'datetime',
                    format: "yyyy-MM-dd hh:mm a",
                    width: 140
                },
                {
                    caption: 'Fecha F',
                    dataField: 'DatFechaF',
                    dataType: 'datetime',
                    format: "yyyy-MM-dd hh:mm a",
                    width: 140
                },
                {
                    caption: 'Usuario',
                    dataField: 'StrAtendio',
                },
                {
                    caption: 'Usuario Email',
                    dataField: 'StrUsuarioEmail',
                    visible: false
                },
            ],
        }).dxDataGrid('instance');

    };

    //Actividad
    //CargarListaLookupC("api/Actividades/ConsultarActCasos?valida_permiso=false", "CasosGestion_Actividad", "Actividades", "StrIdActividad", "StrDescripcion", codpermiso_Casos);
    function ObtenerActividadesDelTipo(tipo) {

        $.ajax({
            url: sessionStorage.getItem("RutaServicios") + 'api/Actividades/ConsultarActividadesPorTipo?tipo=' + tipo,
            type: 'GET',
            headers:
            {
                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
            },
            success: function (resp) {

                //CargarListaLookupC("api/Referencias/ObtenerLista?valida_permiso=false", "Casos_Referencia", "Referencias", "StrIdReferencia", "StrDescripcion", codpermiso_Casos);
                const CasosGestion_Actividad = $("#CasosGestion_Actividad").dxLookup({
                    loadParams: { select: "[ 'StrIdActividad', 'StrDescripcion', 'IntTipo']" },
                    tabIndex: codpermiso_Casos + 55,
                    label: "Actividad",
                    dropDownOptions: {
                        hideOnOutsideClick: true,
                        showTitle: true,
                    },
                    fieldTemplate: function (item) {
                        if (!item) {
                            return '';
                        }

                        try {
                            return `${item.StrIdActividad} - ${item.StrDescripcion}`;
                        } catch (e) { }
                    },
                    onValueChanged: function (e) {
                        // Obtener valor campo
                        Datos_Eventos_StrActividad = e.value;
                    },
                    dataSource: resp,
                    searchExpr: ['StrIdActividad', 'StrDescripcion'],
                    valueExpr: 'StrIdActividad',
                    displayExpr: 'StrDescripcion',
                    showPopupTitle: false,
                    placeholder: "Seleccionar Referencias",
                    //value: "Seleccionar",
                    useNativeScrolling: true,
                    cancelButtonText: "Cancelar",
                    showClearButton: true,
                    //clearButtonText: (opcionTodos != undefined) ? opcionTodos : 'Limpiar',
                    dropDownOptions: {
                        hideOnOutsideClick: true,
                        showTitle: true,
                    },
                    label: "Actividad",
                    dropDownOptions: {
                        hideOnOutsideClick: true,
                        showTitle: true,
                    },
                    fieldTemplate: function (datos) {
                        try {
                            if (datos != null) {
                                return datos.StrIdActividad + ' - ' + datos.StrDescripcion;
                            } else {
                                return '';
                            }
                        } catch (e) { }
                    },
                    itemTemplate: function (datos) {
                        try {
                            if (datos != null) {
                                return datos.StrIdActividad + ' - ' + datos.StrDescripcion;
                            } else {
                                return '';
                            }
                        } catch (e) { }
                    },
                })
            }
        })
    }



    //Detalle
    const CasosGestion_Detalle = $("#CasosGestion_Detalle").dxTextArea({
        //tabIndex: codpermiso_Casos + 56,
        label: "Detalle",
        height: 142,
        inputAttr: {
            id: "CasosGestion_Detalle_cursor",
        },
        maxLength: 1000,
        onValueChanged(e) {
            // Obtener valor campo
            Datos_Eventos_StrDetalle = e.value;
        },
    }).dxValidator({
        validationGroup: ValidarGestionCasos,
        validationRules: [
        {
            type: "stringLength",
            max: 1000,
            message: "El detalle de la actividad no puede ser mayor a 1000 caracteres"
        }
        ]
    }).dxTextArea('instance');

    //Enviar/Mail
    CargarListaLookupC("api/Usuarios/ConsultarActivos", "CasosGestion_EnviarMail", "Usuarios", "StrIdUsuario", "StrNombre", codpermiso_Casos);
    const CasosGestion_EnviarMail = $("#CasosGestion_EnviarMail").dxLookup({
        loadParams: { select: "[ 'StrIdUsuario', 'StrNombre']" },
        //tabIndex: codpermiso_Casos + 57,
        label: "Enviar Mail",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        fieldTemplate: function (item) {
            if (!item) {
                return '';
            }
            try {
                return `${item.StrIdUsuario} - ${item.StrNombre}`;
            } catch (e) { }
        },
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_Eventos_StrUsuarioEmail = e.value;
        },
    });

    //Botón cerrar modal envios
    $("#btnCerrarCasosCrm_ResumenEnvioMails").dxButton({
        text: "Aceptar",
        type: "normal",
        onClick: function (e) {
            cerrarModal('ModalCasosCrm_ResumenEnvioMails');
        }
    });

    // Botón Guardar
    $("#BtnGestionCrearCaso").dxButton({
        tabIndex: -1,
        icon: 'plus',
        text: "Crear Caso",
        type: "default",
        onClick: function (e) {
            LoadSwalConfirm('warning', 'Notificación', '¿Desea crear un caso relacionado?', 'btn btn-success', 'Aceptar', 'btn btn-danger', 'Cancelar', GestionCrearCaso);
        }
    });

    function GestionCrearCaso() {

        var datos_caso = ({

            StrDescripcion: Datos_Eventos_StrDetalle,
            StrTercero: Datos_Eventos_StrTercero,
            StrTipoEvento: Datos_Eventos_StrTipoEvento,
            StrReferencia: Datos_Eventos_StrReferencia,
            StrSolicito: Datos_Eventos_StrSolicito,
            IntTransaccion: "0",
            IntDocumento: 0,
            IntEnvioEmail: 0,
            StrSolucion: "",
            DatFechaProy: null,
            //IntIdEvento: Datos_Casos_IntIdEvento,

            StrArea: "0",
            IntValor: 0,
            IntActualizado: 0,
            IntPrioridad: 0,
            StrVersion: "0",
            IntReqAccion: 0,
            IntSatisfaccion: 0,
            IntEventoOrigen: Datos_Casos_IntIdEvento,
            StrParametro4: "0",
        });

        SrvCasos.Guardar(datos_caso).then(function (data) {
            //DevExpress.ui.notify("Caso #" + data.Datos.IntIdEvento + " creado exitosamente.", 'success', 3000);
            LoadSwalBasic('success', 'Notificación', "Caso #" + data.Datos.IntIdEvento + " creado exitosamente.", 'btn btn-success', 'Aceptar');
            $("#gridCasos").dxDataGrid("instance").refresh();
        });
    }

    // Botón Guardar
    $("#CasosGestion_BtnIniciar").dxButton({
        tabIndex: codpermiso_Casos + 54,
        icon: 'plus',
        text: "Iniciar",
        type: "success",
        validationGroup: ValidarGestionCasos,
        onClick: function (e) {
            /**
            * Validar campos vacíos antes de guardar caso
            */
            // Número de caso
            if (Datos_Casos_IntIdEvento === '' || Datos_Casos_IntIdEvento == null) {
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
            if (Datos_Eventos_StrTercero === '' || Datos_Eventos_StrTercero == null) {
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

            // Prioridad
            if (Datos_Eventos_IntPrioridad === '' || Datos_Eventos_IntPrioridad == null) {
                $('#CasosGestion_Prioridad').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Prioridad requerido(a)'
                        },
                    ]
                });
            }

            // Diágnostico
            if (Datos_Eventos_StrDiagnostico === '' || Datos_Eventos_StrDiagnostico == null) {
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
            if (Datos_Eventos_StrCausa === '' || Datos_Eventos_StrCausa == null) {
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
            if (Datos_Eventos_StrTipoEvento === '' || Datos_Eventos_StrTipoEvento == null) {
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
            if (Datos_Eventos_IntEstado === '' || Datos_Eventos_IntEstado == null) {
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
            if (Datos_Eventos_IntNivel === '' || Datos_Eventos_IntNivel == null) {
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
            if (Datos_Eventos_StrReferencia === '' || Datos_Eventos_StrReferencia == null) {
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

            // Área
            if (Datos_Eventos_StrArea === '' || Datos_Eventos_StrArea == null) {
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
            if (Datos_Eventos_StrVersion === '' || Datos_Eventos_StrVersion == null) {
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

            // Parametro 4
            if (Datos_Eventos_StrParametro4 === '' || Datos_Eventos_StrParametro4 == null) {
                $('#CasosGestion_StrParametro4').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Parámetro 4 requerido(a)'
                        },
                    ]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {
                var ObjDetalleActividad = ({
                    IntEvento: Datos_Casos_IntIdEvento,
                    IntTransaccion: 0,
                    IntDocumento: 0,
                    IntEstadoEvento: Datos_Eventos_IntEstado,
                    IntNivel: Datos_Eventos_IntNivel,
                    StrTipoEvento: Datos_Eventos_StrTipoEvento,
                });

                imagen_de_carga = false;
                SrvDetalleEventos.Guardar(ObjDetalleActividad, false).then(function (data) {
                    imagen_de_carga = true;
                    estado_gestion = false;
                    CargarDetalleEvento(Datos_Casos_IntIdEvento, true)

                    $("#CasosGestion_Actividad").dxLookup({
                        value: Valores_Defecto.TblActividadDef
                    });

                    $("#CasosGestion_Detalle").dxTextArea({
                        value: ""
                    });


                    envia_foco_al_siguiente_campo(2710266);

                });
            }

            $("#CasosGestion_Detalle_cursor").focus();
        }
    });


    // Botón Finalizar
    $("#CasosGestion_BtnFinalizar").dxButton({
        tabIndex: codpermiso_Casos + 57,
        icon: 'save',
        text: "Actualizar / Finalizar",
        type: "default",
        validationGroup: ValidarGestionCasos,
        onClick: function (e) {
            /**
             * Validar campos vacíos antes de guardar caso
             */
            // Número de caso
            if (Datos_Casos_IntIdEvento === '' || Datos_Casos_IntIdEvento == null) {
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
            if (Datos_Eventos_StrTercero === '' || Datos_Eventos_StrTercero == null) {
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

            // Prioridad
            if (Datos_Eventos_IntPrioridad === '' || Datos_Eventos_IntPrioridad == null) {
                $('#CasosGestion_Prioridad').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Prioridad requerido(a)'
                        },
                    ]
                });
            }

            // Diágnostico
            if (Datos_Eventos_StrDiagnostico === '' || Datos_Eventos_StrDiagnostico == null) {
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
            if (Datos_Eventos_StrCausa === '' || Datos_Eventos_StrCausa == null) {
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
            if (Datos_Eventos_StrTipoEvento === '' || Datos_Eventos_StrTipoEvento == null) {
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
            if (Datos_Eventos_IntEstado === '' || Datos_Eventos_IntEstado == null) {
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
            if (Datos_Eventos_IntNivel === '' || Datos_Eventos_IntNivel == null) {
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
            if (Datos_Eventos_StrReferencia === '' || Datos_Eventos_StrReferencia == null) {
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

            // Área
            if (Datos_Eventos_StrArea === '' || Datos_Eventos_StrArea == null) {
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
            if (Datos_Eventos_StrVersion === '' || Datos_Eventos_StrVersion == null) {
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

            // Parametro 4
            if (Datos_Eventos_StrParametro4 === '' || Datos_Eventos_StrParametro4 == null) {
                $('#CasosGestion_StrParametro4').dxLookup({}).dxValidator({
                    validationGroup: ValidarGestionCasos,
                    validationRules: [
                        {
                            type: 'required',
                            message: 'Parámetro 4 requerido(a)'
                        },
                    ]
                });
            }

            var result = e.validationGroup.validate();
            if (result.isValid) {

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
                    StrReferencia: Datos_Eventos_StrReferencia,
                    StrUsuarioAsignado: Datos_Eventos_StrUsuarioAsignado,
                    StrArea: Datos_Eventos_StrArea,
                    StrVersion: Datos_Eventos_StrVersion,
                    StrParametro4: Datos_Eventos_StrParametro4,
                    IntPorAvance: Datos_Eventos_IntPorAvance,
                    StrSolucion: Datos_Eventos_StrSolucion,
                    DatFechaInicio: Datos_Eventos_DatFechaInicio,
                    DatFechaProy: Datos_Eventos_DatFechaProy,
                    DatFecha2: Datos_Eventos_DatFecha2,
                    DatFecha3: Datos_Eventos_DatFecha3,
                    DatFecha4: Datos_Eventos_DatFecha4,
                    IntReqAccion: Datos_Eventos_IntReqAccion,
                    IntAccion: Datos_Eventos_IntAccion,
                    IntSatisfaccion: Datos_Eventos_IntSatisfaccion,
                    IntPrioridad: Datos_Eventos_IntPrioridad,
                    Datos_Eventos_StrDetalle: Datos_Eventos_StrDetalle,
                    Datos_Eventos_StrActividad: Datos_Eventos_StrActividad,
                    Datos_Eventos_StrUsuarioEmail: Datos_Eventos_StrUsuarioEmail,
                });

                imagen_de_carga = false;
                SrvCasos.Editar(ObjEventos, CodigoCasosGlobal).then(function (data) {

                    if (data.Datos_Envio.length > 0) {
                        abrirModal('ModalCasosCrm_ResumenEnvioMails');

                        $('#CasosGestion_EnviarMail').dxLookup({ value: '' });

                        $("#GridModalCasosCrm_ResumenEnvioMails").dxDataGrid({
                            dataSource: {
                                store: data.Datos_Envio,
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
                                visible: false,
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
                    }

                    $("#gridCasos").dxDataGrid("instance").refresh();
                    data = data.Datos;
                    imagen_de_carga = true;

                    CargarDetalleEvento(Datos_Casos_IntIdEvento, true)
                    $("#gridCasos").dxDataGrid("instance").refresh();

                    //SrvDetalleEventos.ObtenerActividadPendiente(Datos_Casos_IntIdEvento).then(function (activo) {
                    //    if (activo) {
                    //        var ObjDetalleActividad_Actualizar = ({
                    //            IntEvento: data.IntIdEvento,
                    //            IntTransaccion: data.IntTransaccion,
                    //            IntDocumento: data.IntDocumento,
                    //            IntEstadoEvento: data.IntEstado,
                    //            IntNivel: data.IntNivel,
                    //            StrTipoEvento: data.StrTipoEvento,
                    //            StrDetalle: Datos_Eventos_StrDetalle,
                    //            StrActividad: Datos_Eventos_StrActividad
                    //        });
                    //        imagen_de_carga = false;
                    //        SrvDetalleEventos.Editar(ObjDetalleActividad_Actualizar).then(function (data) {
                    //            imagen_de_carga = true;
                    //            CargarDetalleEvento(Datos_Casos_IntIdEvento, true)
                    //            $("#gridCasos").dxDataGrid("instance").refresh();
                    //        });

                    //    } else {
                    //        var ObjDetalleActividad = ({
                    //            IntEvento: data.IntIdEvento,
                    //            IntTransaccion: data.IntTransaccion,
                    //            IntDocumento: data.IntDocumento,
                    //            IntEstadoEvento: data.IntEstado,
                    //            IntNivel: data.IntNivel,
                    //            StrTipoEvento: data.StrTipoEvento,
                    //            StrDetalle: "Escalamiento"
                    //        });
                    //        imagen_de_carga = false;
                    //        SrvDetalleEventos.Guardar(ObjDetalleActividad, true).then(function (data) {
                    //            imagen_de_carga = true;
                    //            CargarDetalleEvento(Datos_Casos_IntIdEvento, true)
                    //            $("#gridCasos").dxDataGrid("instance").refresh();
                    //        });
                    //    }
                    //});

                });
            }
        }
    });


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

        // Obtener tercero
        SrvTerceros.ObtenerIdentificacion(data.StrTercero).then(function (resp) {
            // Obtener teléfono del tercero
            let telTercero = resp[0].StrTelefono;
            $("#CasosGestion_Solicito").dxTextBox({ hint: telTercero });
        });

        $("#CasosGestion_Detalle").dxTextArea({ value: '' });
        // Obtener estado sin permiso de edición = cerrado
        SrvEstados.ConsultarEstadoCerrado(data.IntEstado).then(function (resp) {

            // Mostrar formulario de gestión de casos
            CasosIrAGestion();

            // Obtener datos caso
            let estado = resp.Datos;

            // Declarar variable por defecto
            let casoEstaCerrado = false;

            // Validar si el caso está vacío
            if (estado != null) {
                // Desahbilitar campos si el caso está cerrado
                if (estado.IntEditar == 0) {
                    casoEstaCerrado = true;
                } else {
                    // Enfocar filtro Estado
                    envia_foco_al_siguiente_campo(2710245);
                }
            }

            // Consultar lista de contactos del tercero
            SrvCasos.ContactosReferencia(data.StrTercero, data.StrReferencia).then(function (response) {
                let listaContactos = response;

                // Limpiar campo Solicita                
                $("#CasosGestion_Perfiles").dxSelectBox({ value: null });

                // Limpiar lista de contactos
                $("#CasosGestion_Perfiles").dxSelectBox({ dataSource: null });
                $("#CasosGestion_Perfiles").dxSelectBox('instance').option('items', null);

                // Actualizar lista Solicita
                CasosGestion_Perfiles.option('items', listaContactos);
            });

            CodigoCasosGlobal = data.IdSeguridad;
            Set_Eventos_IntIdEvento(data.IntIdEvento, false);
            Set_Eventos_StrTercero(data.StrTercero, true);                      // Se carga deshabilitado porque no se debe cambiar el Tercero del caso después de creado.
            Set_Eventos_StrSolicito(data.StrSolicito, casoEstaCerrado);
            Set_Eventos_StrDescripcion(data.StrDescripcion, casoEstaCerrado);
            Set_Eventos_IntPrioridad(data.IntPrioridad, casoEstaCerrado);
            Set_Eventos_StrDiagnostico(data.StrDiagnostico, casoEstaCerrado);
            Set_Eventos_StrCausa(data.StrCausa, casoEstaCerrado);
            Set_Eventos_StrTipoEvento(data.StrTipoEvento, casoEstaCerrado);
            Set_Eventos_IntEstado(data.IntEstado, casoEstaCerrado);
            Set_Eventos_IntNivel(data.IntNivel, casoEstaCerrado);
            Set_Eventos_StrReferencia(data.StrReferencia, casoEstaCerrado);
            Datos_Eventos_StrReferencia = data.StrReferencia;
            Set_Eventos_StrUsuarioAsignado(data.StrUsuarioAsignado, casoEstaCerrado);
            Set_Eventos_StrArea(data.StrArea, casoEstaCerrado);
            Set_Eventos_StrVersion(data.StrVersion, casoEstaCerrado);
            Set_Eventos_StrParametro4(data.StrParametro4, casoEstaCerrado);
            Set_Eventos_IntPorAvance(data.IntPorAvance, casoEstaCerrado);
            Set_Eventos_StrSolucion(data.StrSolucion, casoEstaCerrado);
            Set_Eventos_DatFechaInicio(data.DatFechaInicio, casoEstaCerrado);
            Set_Eventos_DatFechaProy(data.DatFechaProy, casoEstaCerrado);
            Set_Eventos_DatFecha2(data.DatFecha2, casoEstaCerrado);
            Set_Eventos_DatFecha3(data.DatFecha3, casoEstaCerrado);
            Set_Eventos_DatFecha4(data.DatFecha4, casoEstaCerrado);

            Set_Eventos_IntReqAccion(data.IntReqAccion, casoEstaCerrado);
            Set_Eventos_IntAccion(data.IntAccion, casoEstaCerrado);
            Set_Eventos_IntSatisfaccion(data.IntSatisfaccion, casoEstaCerrado);

            CargarDetalleEvento(Datos_Casos_IntIdEvento, false);
            CargarEventosArchivos(Datos_Casos_IntIdEvento, data.StrTercero);
            CargarEventosRelacionados(Datos_Casos_IntIdEvento);


            $("#CasosGestion_Perfiles").dxSelectBox({ disabled: casoEstaCerrado });

            $("#CasosGestion_Actividad").dxLookup({ disabled: casoEstaCerrado });

            $("#CasosGestion_Detalle").dxTextArea({ readOnly: casoEstaCerrado });

            $("#CasosGestion_EnviarMail").dxLookup({ disabled: casoEstaCerrado });

            $("#CasosGestion_BtnIniciar").dxButton({ disabled: casoEstaCerrado });

            $("#CasosGestion_BtnFinalizar").dxButton({ disabled: casoEstaCerrado });

            Proceso = "Editar";

        });
    }

    // Consultar caso por medio del código
    $rootScope.consultarCaso = function (codigo_caso) {
        // Obtener casos
        SrvCasos.ObtenerPorCodigo(codigo_caso).then(function (caso) {
            // Mostrar mensaje si no se obtuvieron datos
            if (caso == null) {
                LoadSwalBasic('error', 'Notificación', "Lo sentimos, no encontramos el caso #" + codigo_caso + ".", 'btn btn-danger', 'Aceptar');

                return;
            }

            CargarDetalleEvento(codigo_caso, false);

            // Actualizar formulario de gestión con los datos del caso
            $rootScope.editarCaso(caso.Datos);
        });
    }

    // Función para limpiar el formulario de gestión de casos
    Casos_LimpiarFormularioGestion = function () {
        Set_Eventos_IntIdEvento(null, false);
        Set_Eventos_StrTercero("", false);
        Set_Eventos_StrSolicito("", false);
        Set_Eventos_StrDescripcion("", false);
        Set_Eventos_IntPrioridad(null, false);
        Set_Eventos_StrDiagnostico("", false);
        Set_Eventos_StrCausa("", false);
        Set_Eventos_StrTipoEvento("", false);
        Set_Eventos_IntEstado(null, false);
        Set_Eventos_IntNivel(null, false);
        Set_Eventos_StrReferencia("", false);
        Set_Eventos_StrUsuarioAsignado("", false);
        Set_Eventos_StrArea("", false);
        Set_Eventos_StrVersion("", false);
        Set_Eventos_StrParametro4("", false);
        Set_Eventos_IntPorAvance(null, false);
        Set_Eventos_StrSolucion("", false);
        Set_Eventos_DatFechaInicio(null, false);
        Set_Eventos_DatFechaProy(null, false);
        Set_Eventos_DatFecha2(null, false);
        Set_Eventos_DatFecha3(null, false);
        Set_Eventos_DatFecha4(null, false);

        Set_Eventos_IntReqAccion(null, false);
        Set_Eventos_IntAccion(null, false);
        Set_Eventos_IntSatisfaccion(null, false);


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
        Set_Eventos_IntEnvioEmail('', false);
        Set_Eventos_IntEventoOrigen('', false);        
        Set_Eventos_StrParametro4('', false);        
        */

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    //Cargar Eventos Archivos
    function CargarEventosArchivos(Codigo_Evento, Evento_Tercero) {

        gridEventosArchivos = $("#gridEventos_Archivos").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/GestionDocumentos/ConsultarNew?evento=' + Codigo_Evento + '&tercero=' + Evento_Tercero,
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/GestionDocumentos/InsertarNew?evento=' + Codigo_Evento + '&tercero=' + Evento_Tercero,
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/GestionDocumentos/ActualizarNew?evento=' + Codigo_Evento + '&tercero=' + Evento_Tercero,
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/GestionDocumentos/EliminarNew?evento=' + Codigo_Evento + '&tercero=' + Evento_Tercero,
                onBeforeSend(method, ajaxOptions) {
                    ajaxOptions.headers = { 'Authorization': 'Bearer ' + sessionStorage.getItem("Token") }
                },
            }),
            editing: {
                refreshMode: 'reshape',
                mode: 'popup',
                useIcons: true,
                allowUpdating: true,
                allowAdding: true,
                allowDeleting: true,
                popup: {
                    width: 360,
                    height: 382,
                },
                form: {
                    items: [
                    {
                        itemType: 'group',
                        colCount: 1,
                        colSpan: 2,
                        items: [
                            {
                                dataField: 'StrDocumento',
                                validationRules: [{ type: 'required' }],
                            },
                            {
                                dataField: 'DatFecha',
                                validationRules: [{ type: 'required' }],
                            },
                            {
                                dataField: 'StrTipoDoc',
                                validationRules: [{ type: 'required' }],
                            },
                            {
                                dataField: 'StrClaseDoc',
                                validationRules: [{ type: 'required' }],
                            },
                            {
                                dataField: 'StrArchivo',
                                editorType: 'dxFileUploader',
                                validationRules: [{
                                    type: 'required',
                                    validationMessagePosition: 'right'
                                }],
                                label: {
                                    visible: false
                                },
                            },
                            {
                                dataField: 'IdSeguridad',
                                cssClass: 'hidden-field'
                            },
                        ],
                    }],
                },
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: false,
            remoteOperations: true,
            allowColumnResizing: true,
            key: "IdSeguridad",
            filterRow: {
                visible: false,
                applyFilter: "auto",
            },
            headerFilter: {
                visible: true
            },
            onEditorPreparing: function (e) {
                if (e.parentType === 'dataRow' && e.dataField === "IdSeguridad") {
                    if (!e.row.isNewRow) {
                        SrvGestionDocumentos.ObtenerSeguridad(e.value).then(function (resp) {
                            setTimeout(function () {
                                var imageData = new Uint8Array([]);
                                var blob = new Blob([imageData], { type: resp.tipoArchivo });
                                var simulatedFile = new File([blob], resp.StrArchivo);

                                $('#file_uploader').dxFileUploader('instance').option('value', [simulatedFile]);
                            }, 500);
                        })


                    }
                }

            },
            onRowInserting: function (e) {
                var file = $('#file_uploader').dxFileUploader('instance').option().value;
                e.data.NombreArchivo = file[0].name;
            },
            onRowUpdating: function (e) {
                var file = $('#file_uploader').dxFileUploader('instance').option().value;
                e.newData.NombreArchivo = file[0].name;
                e.newData = $.extend({}, e.oldData, e.newData);
            },
            // Insertar
            onRowInserted: function (e) {
                DevExpress.ui.notify("Registro guardado", 'success', 3000);
            },
            //Actualizar
            onRowUpdated: function (e) {
                DevExpress.ui.notify("Registro actualizado", 'success', 3000);
            },
            //Eliminar
            onRowRemoved: function (e) {
                DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
            },
            onInitNewRow: function (e) {
                e.data.DatFecha = new Date();
            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            $("#gridEventos_Archivos").dxDataGrid("instance").refresh();
                        }
                    }
                })
            },
            paging: {
                pageSize: 20
            },
            pager: {
                showPageSizeSelector: false,
                showInfo: false
            },
            selection: {
                mode: 'single',
            },
            columns: [
                {
                    caption: 'Descripción',
                    dataField: 'StrDocumento',
                    width: '20%'
                },
                {
                    caption: 'Fecha',
                    dataField: 'DatFecha',
                    dataType: 'date',
                    format: "yyyy-MM-dd",
                    width: '10%'
                },
                {
                    caption: 'Tipo',
                    dataField: 'StrTipoDoc',
                    width: '10%',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdTipoDoc',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/TiposDoc/ConsultarNew?valida_permiso=false`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdTipoDoc',
                        displayExpr: 'StrDescripcion',
                    }
                },
                {
                    caption: 'Clase',
                    dataField: 'StrClaseDoc',
                    width: '10%',
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdClaseDoc',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/ClasesDoc/ConsultarNew?valida_permiso=false`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdClaseDoc',
                        displayExpr: 'StrDescripcion',
                    }
                },
                {
                    caption: 'Archivo',
                    dataField: 'StrArchivo',
                    width: '50%',
                    cellTemplate(container, options) {

                        $('<div><a href="' + options.value + '" target="_blank" title="Haz clic para ver el archivo">' + options.data.StrArchivo + '</a>')
                            .appendTo(container);
                    },
                    editCellTemplate: function (cellElement, cellInfo) {

                        return $('<div id="file_uploader"></div>').dxFileUploader({
                            multiple: false,
                            accept: '*',
                            labelText: '',
                            accessKey: "StrArchivo",
                            uploadMode: 'form',
                            maxFileSize: 2000000,
                            uploadedMessage: "Archivo cargado exitosamente.",
                            invalidFileExtensionMessage: "Tipo de archivo no permitido.",
                            invalidMaxFileSizeMessage: "El archivo supera el máximo peso permitido.",
                            validationRules: [{
                                type: 'required',
                                validationMessagePosition: 'right'
                            }],
                            onValueChanged: function (e) {

                                var files = e.value;

                                if (files.length > 0) {
                                    nombre_archivo = files[0].name;
                                    var reader = new FileReader();

                                    reader.onloadend = function () {
                                        cellInfo.setValue(reader.result);
                                    }

                                    reader.readAsDataURL(files[0]);
                                }
                            },
                        }).appendTo(cellElement);
                    }
                },
                {
                    caption: 'IdSeguridad',
                    dataField: 'IdSeguridad',
                    visible: false
                },
            ],
        }).dxDataGrid('instance');
    };

    //Cargar Eventos Relacionados
    function CargarEventosRelacionados(Codigo_Evento) {

        gridEventosRelacionados = $("#gridEventos_Relacionados").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/EventosRelacionados/ConsultarNew',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/EventosRelacionados/InsertarNew?evento_ppal=' + Codigo_Evento,
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/EventosRelacionados/ActualizarNew',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/EventosRelacionados/Eliminar',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.data.filter = "['IntEventoPPal','" + Codigo_Evento + "']"

                    ajaxOptions.headers = {
                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                    };
                }
            }),
            editing: {
                mode: "row",
                startEditAction: 'dblClick',
                allowUpdating: true,
                allowAdding: true,
                allowDeleting: true,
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
            remoteOperations: true,
            key: "IdSeguridad",
            filterRow: {
                visible: false,
                applyFilter: "auto",
            },
            headerFilter: {
                visible: true
            },
            // Insertar
            onRowInserted: function (e) {
                DevExpress.ui.notify("Registro guardado", 'success', 3000);
            },

            //Actualizar
            onRowUpdated: function (e) {
                DevExpress.ui.notify("Registro actualizado", 'success', 3000);
            },

            //Eliminar
            onRowRemoved: function (e) {
                DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
            },

            onEditorPreparing(e) {
                if (e.parentType === 'dataRow' && e.dataField === "IntEventoRalacionado") {
                    $('#gridEventos_Relacionados').dxDataGrid('instance').columnOption('IntEventoRalacionado', 'validationRules', [{ type: 'required', message: 'Este campo es requerido' }]);
                }
            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            $("#gridEventos_Relacionados").dxDataGrid("instance").refresh();
                        }
                    }
                })
            },
            paging: {
                pageSize: 20
            },
            pager: {
                showPageSizeSelector: false,
                showInfo: false
            },
            selection: {
                mode: 'single',
            },
            columns: [
                {
                    caption: 'Caso',
                    width: '10%',
                    dataField: 'IntEventoRalacionado',
                },
                {
                    caption: 'Sintoma',
                    width: '90%',
                    readOnly: true,
                    cellTemplate: function (container, options) {
                        if (!options.row.isNewRow) {
                            SrvCasos.ObtenerPorCodigo(options.data.IntEventoRalacionado).then(function (resp) {
                                var sintoma = resp.Datos.StrDescripcion
                                // Mostrar sintoma
                                $('<span>' + (sintoma) + '</span>').appendTo(container);
                            });
                        }
                    },
                },
            ],
        }).dxDataGrid('instance');
    };

    // Botón Cancelar
    $("#CasosGestion_BtnCerrar").dxButton({
        tabIndex: codpermiso_Casos + '44',
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            // Mostrar grid con lista de casos
            CasosIrAConsulta();
        }
    });

});

/**
* Funciones para actualizar los valores de los campos del formulario
*/
// Número del caso
function Set_Eventos_IntIdEvento(IntIdEvento_Eventos, deshabilitado) {
    $('#CasosGestion_Caso').dxNumberBox({ value: IntIdEvento_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
// Tercero
function Set_Eventos_StrTercero(StrTercero_Eventos, deshabilitado) {
    $('#CasosGestion_Tercero').dxLookup({ value: StrTercero_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
// Solicita
//function Set_Eventos_StrSolicito(StrSolicito_Eventos, deshabilitado) {
//    $('#CasosGestion_Perfiles').dxSelectBox({ value: StrSolicito_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
//}

function Set_Eventos_StrSolicito(StrSolicito_Eventos, deshabilitado) {
    $('#CasosGestion_Solicito').dxTextBox({ value: StrSolicito_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

// Síntoma
function Set_Eventos_StrDescripcion(StrDescripcion_Eventos, deshabilitado) {
    $('#CasosGestion_Sintoma').dxTextArea({ value: StrDescripcion_Eventos, readOnly: deshabilitado }).dxValidator({ validationRules: [] });
}
// Prioridad
function Set_Eventos_IntPrioridad(IntPrioridad_Eventos, deshabilitado) {
    $('#CasosGestion_Prioridad').dxLookup({ value: IntPrioridad_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
// Diágnostico
function Set_Eventos_StrDiagnostico(StrDiagnostico_Eventos, deshabilitado) {
    $('#CasosGestion_Diagnostico').dxLookup({ value: StrDiagnostico_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
// Causa
function Set_Eventos_StrCausa(StrCausa_Eventos, deshabilitado) {
    $('#CasosGestion_Causa').dxLookup({ value: StrCausa_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
// Tipo
function Set_Eventos_StrTipoEvento(StrTipoEvento_Eventos, deshabilitado) {
    $('#CasosGestion_Tipo').dxLookup({ value: StrTipoEvento_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
// Estado
function Set_Eventos_IntEstado(IntEstado_Eventos, deshabilitado) {
    $('#CasosGestion_Estado').dxLookup({ value: IntEstado_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
// Nivel
function Set_Eventos_IntNivel(IntNivel_Eventos, deshabilitado) {
    $('#CasosGestion_Nivel').dxLookup({ value: IntNivel_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
// Referencia
function Set_Eventos_StrReferencia(StrReferencia_Eventos, deshabilitado) {
    $('#CasosGestion_Referencia').dxLookup({ value: StrReferencia_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
// Asignado
function Set_Eventos_StrUsuarioAsignado(StrUsuarioAsignado_Eventos, deshabilitado) {
    $('#CasosGestion_UsuarioAsignado').dxLookup({ value: StrUsuarioAsignado_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
// Área
function Set_Eventos_StrArea(StrArea_Eventos, deshabilitado) {
    $('#CasosGestion_Area').dxLookup({ value: StrArea_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
// Versión
function Set_Eventos_StrVersion(StrVersion_Eventos, deshabilitado) {
    $('#CasosGestion_Version').dxLookup({ value: StrVersion_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
// Avance
function Set_Eventos_IntPorAvance(IntPorAvance_Eventos, deshabilitado) {
    $('#CasosGestion_PorcentajeAvance').dxSlider({ value: IntPorAvance_Eventos, disabled: deshabilitado });
}
// Solución
function Set_Eventos_StrSolucion(StrSolucion_Eventos, deshabilitado) {
    $('#CasosGestion_Solucion').dxTextArea({ value: StrSolucion_Eventos, readOnly: deshabilitado }).dxValidator({ validationRules: [] });
}
// Fecha de inicio
function Set_Eventos_DatFechaInicio(DatFechaInicio_Eventos, deshabilitado) {
    $('#CasosGestion_FechaInicio').dxDateBox({ value: DatFechaInicio_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
// Fecha 1
function Set_Eventos_DatFechaProy(DatFechaProy_Eventos, deshabilitado) {
    $('#CasosGestion_Fecha1').dxDateBox({ value: DatFechaProy_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
// Fecha 2
function Set_Eventos_DatFecha2(DatFecha2_Eventos, deshabilitado) {
    $('#CasosGestion_Fecha2').dxDateBox({ value: DatFecha2_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
// Fecha 3
function Set_Eventos_DatFecha3(DatFecha3_Eventos, deshabilitado) {
    $('#CasosGestion_Fecha3').dxDateBox({ value: DatFecha3_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
// Fecha 4
function Set_Eventos_DatFecha4(DatFecha4_Eventos, deshabilitado) {
    $('#CasosGestion_Fecha4').dxDateBox({ value: DatFecha4_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
// ¿Requiere acción correctiva?
function Set_Eventos_IntReqAccion(IntReqAccion_Eventos, deshabilitado) {
    $('#CasosGestion_ReqAccionCorrectiva').dxCheckBox({ value: IntReqAccion_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}


function Set_Eventos_IntAccion(IntAccion_Eventos, deshabilitado) {
    $('#txtEventos_IntAccion').dxTextBox({ value: IntAccion_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Eventos_IntSatisfaccion(IntSatisfaccion_Eventos, deshabilitado) {
    $('#CasosGestion_Satisfaccion').dxCheckBox({ value: IntSatisfaccion_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}

function Set_Eventos_StrParametro4(StrParametro4_Eventos, deshabilitado) {
    $('#CasosGestion_StrParametro4').dxLookup({ value: StrParametro4_Eventos, disabled: deshabilitado }).dxValidator({ validationRules: [] });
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

function Set_Eventos_IntEnvioEmail(IntEnvioEmail_Eventos, deshabilitado){
    $('#txtEventos_IntEnvioEmail').dxTextBox({value: IntEnvioEmail_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
}

function Set_Eventos_IntEventoOrigen(IntEventoOrigen_Eventos, deshabilitado){
    $('#txtEventos_IntEventoOrigen').dxTextBox({value: IntEventoOrigen_Eventos, disabled: deshabilitado}).dxValidator({ validationRules: [] });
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

    $("#Casos_Tabs_General_link").addClass("active");
    $("#Casos_Tabs_General_link").click();

    //$("#Casos_Tabs_Archivos_link").hide();
    $("#Casos_Tabs_Archivos_link").removeClass("active");

    //$("#Casos_Tabs_Casos_link").hide();
    $("#Casos_Tabs_Casos_link").removeClass("active");

    $("#BtnGestionCrearCaso").removeClass("d-none");
    $("#CasosGestion_BtnIniciar").removeClass("d-none");
    $("#CasosGestion_BtnFinalizar").removeClass("d-none");
}

