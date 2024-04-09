var Casos = [];
var CasosTercero = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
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
app.controller('AgregarCasosController', function GestionEventosController($scope, $rootScope, $location, SrvListaGenerica, SrvCasos, SrvTerceros) {

    //var Datos_Eventos_IntIdEvento;

    Proceso = "Nuevo";

    var ValidarGestionEventos = "ValidarGestionEventos";
    $("#validacion_Eventos").dxValidationSummary(
	{
	    validationGroup: ValidarGestionEventos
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
                $("#Casos_Tercero").dxLookup({
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarGestionEventos,
                    validationRules: [{
                        type: "required",
                        message: "Campo requerido."
                    }]
                });

                // Limpiar Referencia
                $('#Casos_Referencia').dxLookup({ value: null }).dxValidator({ validationRules: [] });

                // Limpiar grid casos tercero
                $("#gridCasosTercero").dxDataGrid("instance").option("dataSource", null);

                // Enfocar Tercero
                Casos_Tercero.focus();
            } else {
                // Obtener tercero
                SrvTerceros.ObtenerIdentificacion(txt_hgi_Casos_Tercero).then(function (resp) {
                    // Obtener teléfono del tercero
                    let telTercero = resp[0].StrTelefono;
                    console.log("Teléfono del tercero: " + telTercero);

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

                //// Consultar lista de casos del tercero
                //SrvCasos.ObtenerPorTercero(txt_hgi_Casos_Tercero).then(function (resp) {
                //    // Cargar grid con casos obtenidos del tercero
                //    $rootScope.cargarGridCasosTercero(resp);
                //});
                // Cargar lista de casos del tercero
                Casos_CargarGridCasosTercero(txt_hgi_Casos_Tercero);

                // Enfocar Referencia
                Casos_Referencia.focus();
            }
        },
    }).dxLookup('instance');

    // Referencia
    CargarListaLookup("api/Referencias/ObtenerLista?valida_permiso=false", "Casos_Referencia", "Referencias", "StrIdReferencia", "StrDescripcion", codpermiso_Casos);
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
                $("#Casos_Referencia").dxLookup({
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarGestionEventos,
                    validationRules: [{
                        type: "required",
                        message: "Campo requerido."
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
                $("#Casos_Referencia").dxLookup({
                    validationMessagePosition: 'right'
                }).dxValidator({
                    validationGroup: ValidarGestionEventos,
                    validationRules: [{
                        type: "required",
                        message: "Campo requerido."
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

                // Crear objeto con datos del nuevo Contacto
                const ObjNuevoContacto = ({
                    StrNombres: nombreNuevoContacto,
                    StrApellidos: apellidosNuevoContacto,
                    StrTercero: txt_hgi_Casos_Tercero,
                });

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

    /*    
    //Editar
    $rootScope.editarEventos = function (data) {
        CodigoEventosGlobal = data.IdSeguridad;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Eventos_IntIdEvento(data.IntIdEvento, true);
        Set_Eventos_IntEmpresa(data.IntEmpresa, true);
        Set_Eventos_IntTransaccion(data.IntTransaccion, true);
        Set_Eventos_IntDocumento(data.IntDocumento, true);
        Set_Eventos_DatFecha(data.DatFecha, true);
        Set_Eventos_StrTercero(data.StrTercero, true);
        Set_Eventos_Oportunidad(data.Oportunidad, true);
        Set_Eventos_StrSolicito(data.StrSolicito, true);
        Set_Eventos_StrRecibio(data.StrRecibio, true);
        Set_Eventos_StrAtendio(data.StrAtendio, true);
        Set_Eventos_StrUsuarioAsignado(data.StrUsuarioAsignado, true);
        Set_Eventos_StrUsuarioCerro(data.StrUsuarioCerro, true);
        Set_Eventos_DatFechaSol(data.DatFechaSol, true);
        Set_Eventos_StrReferencia(data.StrReferencia, true);
        Set_Eventos_StrTipoEventoI(data.StrTipoEventoI, true);
        Set_Eventos_StrDescripcion(data.StrDescripcion, true);
        Set_Eventos_StrDiagnostico(data.StrDiagnostico, true);
        Set_Eventos_DatFechaDiagnostico(data.DatFechaDiagnostico, true);
        Set_Eventos_DatFechaCerro(data.DatFechaCerro, true);
        Set_Eventos_DatFechaUltAct(data.DatFechaUltAct, true);
        Set_Eventos_DatFechaProy(data.DatFechaProy, true);
        Set_Eventos_DatFecha2(data.DatFecha2, true);
        Set_Eventos_DatFecha3(data.DatFecha3, true);
        Set_Eventos_DatFecha4(data.DatFecha4, true);
        Set_Eventos_StrSolucion(data.StrSolucion, true);
        Set_Eventos_StrCausa(data.StrCausa, true);
        Set_Eventos_StrArea(data.StrArea, true);
        Set_Eventos_StrTiempo(data.StrTiempo, true);
        Set_Eventos_IntValor(data.IntValor, true);
        Set_Eventos_IntActualizado(data.IntActualizado, true);
        Set_Eventos_IntPrioridad(data.IntPrioridad, true);
        Set_Eventos_StrTipoEvento(data.StrTipoEvento, true);
        Set_Eventos_IntNivel(data.IntNivel, true);
        Set_Eventos_IntEstado(data.IntEstado, true);
        Set_Eventos_StrVersion(data.StrVersion, true);
        Set_Eventos_IntReqAccion(data.IntReqAccion, true);
        Set_Eventos_IntAccion(data.IntAccion, true);
        Set_Eventos_IntSatisfaccion(data.IntSatisfaccion, true);
        Set_Eventos_IntEnvioEmail(data.IntEnvioEmail, true);
        Set_Eventos_IntEventoOrigen(data.IntEventoOrigen, true);
        Set_Eventos_DatFechaInicio(data.DatFechaInicio, true);
        Set_Eventos_StrParametro4(data.StrParametro4, true);
        Set_Eventos_IntPorAvance(data.IntPorAvance, true);


        Proceso = "Editar";

        //MODIFICAR "CONTROLADOR_CAMPO" por el campo siguiente que debe tener el focus al editar
        $('input[accesskey="CONTROLADOR_CAMPO"]').attr('id', 'CONTROLADOR_CAMPO');
        $('#CONTROLADOR_CAMPO').focus();

    }

    */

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
        validationGroup: ValidarGestionEventos,
        onClick: function (e) {
            //// Validar campo vacío
            //if (Datos_Eventos_IntIdEvento == '' || Datos_Eventos_IntIdEvento == null) {
            //    $('#txtEventos_IntIdEvento').dxTextBox({}).dxValidator({
            //        validationGroup: ValidarGestionEventos,
            //        validationRules: [
            //            {
            //                type: 'required',
            //                message: 'Tercero requerido(a)'
            //            },
            //        ]
            //    });
            //}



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
                }];

                // CodigoEventosGlobal = data.IdSeguridad;
                
                // Agregar registro a la grid
                $rootScope.cargarGridCasosTercero(NuevaEventos);

                // Enfocar registro nuevo
                Casos_EnfocarRegistro(data.IdSeguridad);
                ////$("#gridEventos").dxDataGrid("instance").refresh();
                ////$("#gridEventos").dxDataGrid("instance").focus();

                //CasosIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
			    //$('#Eventos_IdSeguridad').focus();
			});
        }

        ////Editar
        //if (Proceso == "Editar") {

        //    var ObjCasos = ({
        //        IntIdEvento: Datos_Eventos_IntIdEvento,
        //        IntEmpresa: Datos_Eventos_IntEmpresa,
        //        IntTransaccion: Datos_Eventos_IntTransaccion,
        //        IntDocumento: Datos_Eventos_IntDocumento,
        //        DatFecha: Datos_Eventos_DatFecha,
        //        StrTercero: Datos_Eventos_StrTercero,
        //        Oportunidad: Datos_Eventos_Oportunidad,
        //        StrSolicito: Datos_Eventos_StrSolicito,
        //        StrRecibio: Datos_Eventos_StrRecibio,
        //        StrAtendio: Datos_Eventos_StrAtendio,
        //        StrUsuarioAsignado: Datos_Eventos_StrUsuarioAsignado,
        //        StrUsuarioCerro: Datos_Eventos_StrUsuarioCerro,
        //        DatFechaSol: Datos_Eventos_DatFechaSol,
        //        StrReferencia: Datos_Eventos_StrReferencia,
        //        StrTipoEventoI: Datos_Eventos_StrTipoEventoI,
        //        StrDescripcion: Datos_Eventos_StrDescripcion,
        //        StrDiagnostico: Datos_Eventos_StrDiagnostico,
        //        DatFechaDiagnostico: Datos_Eventos_DatFechaDiagnostico,
        //        DatFechaCerro: Datos_Eventos_DatFechaCerro,
        //        DatFechaUltAct: Datos_Eventos_DatFechaUltAct,
        //        DatFechaProy: Datos_Eventos_DatFechaProy,
        //        DatFecha2: Datos_Eventos_DatFecha2,
        //        DatFecha3: Datos_Eventos_DatFecha3,
        //        DatFecha4: Datos_Eventos_DatFecha4,
        //        StrSolucion: Datos_Eventos_StrSolucion,
        //        StrCausa: Datos_Eventos_StrCausa,
        //        StrArea: Datos_Eventos_StrArea,
        //        StrTiempo: Datos_Eventos_StrTiempo,
        //        IntValor: Datos_Eventos_IntValor,
        //        IntActualizado: Datos_Eventos_IntActualizado,
        //        IntPrioridad: Datos_Eventos_IntPrioridad,
        //        StrTipoEvento: Datos_Eventos_StrTipoEvento,
        //        IntNivel: Datos_Eventos_IntNivel,
        //        IntEstado: Datos_Eventos_IntEstado,
        //        StrVersion: Datos_Eventos_StrVersion,
        //        IntReqAccion: Datos_Eventos_IntReqAccion,
        //        IntAccion: Datos_Eventos_IntAccion,
        //        IntSatisfaccion: Datos_Eventos_IntSatisfaccion,
        //        IntEnvioEmail: Datos_Eventos_IntEnvioEmail,
        //        IntEventoOrigen: Datos_Eventos_IntEventoOrigen,
        //        DatFechaInicio: Datos_Eventos_DatFechaInicio,
        //        StrParametro4: Datos_Eventos_StrParametro4,
        //        IntPorAvance: Datos_Eventos_IntPorAvance,

        //    });

        //    SrvEventos.Editar(ObjCasos, CodigoEventosGlobal).then(function (data) {
        //        //data = data.Datos;
        //        //var EventosActualizada = {
        //        //    IntIdEvento: data.IntIdEvento,
        //        //    IntEmpresa: data.IntEmpresa,
        //        //    IntTransaccion: data.IntTransaccion,
        //        //    IntDocumento: data.IntDocumento,
        //        //    DatFecha: data.DatFecha,
        //        //    StrTercero: data.StrTercero,
        //        //    Oportunidad: data.Oportunidad,
        //        //    StrSolicito: data.StrSolicito,
        //        //    StrRecibio: data.StrRecibio,
        //        //    StrAtendio: data.StrAtendio,
        //        //    StrUsuarioAsignado: data.StrUsuarioAsignado,
        //        //    StrUsuarioCerro: data.StrUsuarioCerro,
        //        //    DatFechaSol: data.DatFechaSol,
        //        //    StrReferencia: data.StrReferencia,
        //        //    StrTipoEventoI: data.StrTipoEventoI,
        //        //    StrDescripcion: data.StrDescripcion,
        //        //    StrDiagnostico: data.StrDiagnostico,
        //        //    DatFechaDiagnostico: data.DatFechaDiagnostico,
        //        //    DatFechaCerro: data.DatFechaCerro,
        //        //    DatFechaUltAct: data.DatFechaUltAct,
        //        //    DatFechaProy: data.DatFechaProy,
        //        //    DatFecha2: data.DatFecha2,
        //        //    DatFecha3: data.DatFecha3,
        //        //    DatFecha4: data.DatFecha4,
        //        //    StrSolucion: data.StrSolucion,
        //        //    StrCausa: data.StrCausa,
        //        //    StrArea: data.StrArea,
        //        //    StrTiempo: data.StrTiempo,
        //        //    IntValor: data.IntValor,
        //        //    IntActualizado: data.IntActualizado,
        //        //    IntPrioridad: data.IntPrioridad,
        //        //    StrTipoEvento: data.StrTipoEvento,
        //        //    IntNivel: data.IntNivel,
        //        //    IntEstado: data.IntEstado,
        //        //    StrVersion: data.StrVersion,
        //        //    IntReqAccion: data.IntReqAccion,
        //        //    IntAccion: data.IntAccion,
        //        //    IntSatisfaccion: data.IntSatisfaccion,
        //        //    IntEnvioEmail: data.IntEnvioEmail,
        //        //    IntEventoOrigen: data.IntEventoOrigen,
        //        //    DatFechaInicio: data.DatFechaInicio,
        //        //    StrParametro4: data.StrParametro4,
        //        //    IntPorAvance: data.IntPorAvance,
        //        //};

        //        ////Si solo cambio datos de la Eventos, entonces solo hacemos update
        //        //AlmacenEventos.push([{
        //        //    type: "update",
        //        //    key: CodigoEventosGlobal,
        //        //    data: EventosActualizada
        //        //}]);

        //        //CodigoEventosGlobal = data.IdSeguridad;
        //        //limpiarEventos();
        //        //Casos_EnfocarRegistro(data.IdSeguridad);
        //        ////$("#gridEventos").dxDataGrid("instance").refresh();
        //        ////$("#gridEventos").dxDataGrid("instance").focus();
        //        //LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');

        //        //CasosIrAConsulta();

        //    }, function (response) {
        //        //$('#Eventos_IdSeguridad').focus();
        //    });
        //}
    }

    // Enfoca registro en la grid casos de tercero
    function Casos_EnfocarRegistro(registro) {
        setTimeout(function () {
            $("#gridCasosTercero").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //document.addEventListener('keyup', function (evt) {
    //    //Validamos tecla F2 para actualizar
    //    if (evt.key == 'F2' && Editar == "visibility") {
    //        //Validamos si la clave primaria del maestro esta llena
    //        if (CodigoEventosGlobal != undefined && CodigoEventosGlobal != "") {
    //            AlmacenEventos.byKey(CodigoEventosGlobal).done(function (data) {
    //                EventosIrAGestion();
    //                $rootScope.editarEventos(data);
    //            }).fail(function (error) {
    //                console.log(error);
    //            });
    //        }
    //    }
    //});

    // Resetea el formulario agregar casos
    Casos_LimpiarFormulario = function () {
        // Limpiar campos
        $('#Casos_Tercero').dxLookup({ value: null }).dxValidator({ validationRules: [] });
        $('#Casos_Referencia').dxLookup({ value: null }).dxValidator({ validationRules: [] });
        $('#Casos_Tipo').dxLookup({ value: null }).dxValidator({ validationRules: [] });
        $("#Casos_Solicito").dxSelectBox({ items: null, noDataText: 'Para cargar la lista de contactos, seleccione un tercero y la referencia.' });
        $('#Casos_Observacion').dxTextArea({ value: null });

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    // Nuevo caso
    $rootScope.nuevoCaso = function () {
        // Resetear formulario
        Casos_LimpiarFormulario();

        // Definir tipo proceso
        Proceso = "Nuevo";

        // Enfocar tercero
        Casos_Tercero.focus();

        // Cargar lista de casos
        Casos_CargarGridCasosTercero("");
    }

    // Carga grid con lista de casos del tercero
    function Casos_CargarGridCasosTercero(codigo_tercero) {
        // Limpiar grid
        $("#gridCasosTercero").dxDataGrid({});

        CasosTercero_Storage = [];
        AlmacenCasosTercero = new DevExpress.data.ArrayStore({
            key: "IntIdEvento",
            data: CasosTercero_Storage,
            onPush: function (changes) {
                $("#gridCasosTercero").dxDataGrid("instance").refresh();
            },
        });

        // Grid casos de tercero
        $("#gridCasosTercero").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Casos/ConsultarPorTercero?codigo_tercero=' + codigo_tercero,
                //filter("value", ">", 3),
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
                                Casos_CargarGridCasosTercero(txt_hgi_Casos_Tercero);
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
        //Agregar = data.Ingresar;
        //Editar = data.Editar;
        //Eliminar = data.Eliminar;

        //data = data.Datos;
        CasosTercero = data;

        // 
        $rootScope.cargarRegistrosGridCasosTercero(CasosTercero);
        
        $("#gridCasosTercero").dxDataGrid({
            dataSource: {
                store: AlmacenCasosTercero,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            }
        });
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


// Controlador de consulta casos
app.controller('ConsultaCasosController', function ConsultaCasosController($scope, $rootScope, $location, SrvCasos) {

    var Casos_PermisosUsuario;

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
                let txt_hgi_Casos_FiltroTipo = e.value;

                // Validar si el campo está vacío
                if (txt_hgi_Casos_FiltroTipo == undefined || txt_hgi_Casos_FiltroTipo == '') {
                    // Limpiar filtro
                    $("#gridCasos").dxDataGrid("instance").columnOption("StrTipoEvento", "filterValues", null);
                } else {
                    // Filtrar datos grid por Tipo de caso
                    $("#gridCasos").dxDataGrid("instance").columnOption("StrTipoEvento", "filterValues", [txt_hgi_Casos_FiltroTipo]);
                }
            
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
                let txt_hgi_Casos_FiltroEstado = e.value;

                // Validar si el campo está vacío
                if (txt_hgi_Casos_FiltroEstado == undefined || txt_hgi_Casos_FiltroEstado == '') {
                    // Limpiar filtro
                    $("#gridCasos").dxDataGrid("instance").columnOption("IntEstado", "filterValues", null);
                } else {
                    // Filtrar datos grid por Estado
                    $("#gridCasos").dxDataGrid("instance").columnOption("IntEstado", "filterValues", [txt_hgi_Casos_FiltroEstado]);
                }
            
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
                let txt_hgi_Casos_FiltroNivel = e.value;

                // Validar si el campo está vacío
                if (txt_hgi_Casos_FiltroNivel == undefined || txt_hgi_Casos_FiltroNivel == '') {
                    // Limpiar filtro
                    $("#gridCasos").dxDataGrid("instance").columnOption("IntNivel", "filterValues", null);
                } else {
                    // Filtrar datos grid por Nivel
                    $("#gridCasos").dxDataGrid("instance").columnOption("IntNivel", "filterValues", [txt_hgi_Casos_FiltroNivel]);
                }
            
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
                let txt_hgi_Casos_FiltroTercero = e.value;

                // Validar si el campo está vacío
                if (txt_hgi_Casos_FiltroTercero == undefined || txt_hgi_Casos_FiltroTercero == '') {
                    // Limpiar filtro
                    $("#gridCasos").dxDataGrid("instance").columnOption("StrTercero", "filterValues", null);
                } else {
                    // Filtrar datos grid por tercero
                    $("#gridCasos").dxDataGrid("instance").columnOption("StrTercero", "filterValues", [txt_hgi_Casos_FiltroTercero]);
                }
            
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
                let txt_hgi_Casos_FiltroReferencia = e.value;

                // Validar si el campo está vacío
                if (txt_hgi_Casos_FiltroReferencia == undefined || txt_hgi_Casos_FiltroReferencia == '') {
                    // Limpiar filtro
                    $("#gridCasos").dxDataGrid("instance").columnOption("StrReferencia", "filterValues", null);
                } else {
                    // Filtrar datos grid por Tercero
                    $("#gridCasos").dxDataGrid("instance").columnOption("StrReferencia", "filterValues", [txt_hgi_Casos_FiltroReferencia]);
                }
            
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
                let txt_hgi_Casos_FiltroUsuario = e.value;

                // Validar si el campo está vacío
                if (txt_hgi_Casos_FiltroUsuario == undefined || txt_hgi_Casos_FiltroUsuario == '') {
                    // Limpiar filtro
                    $("#gridCasos").dxDataGrid("instance").columnOption("StrUsuarioAsignado", "filterValues", null);
                } else {
                    // Filtrar datos grid por Usuario Asignado
                    $("#gridCasos").dxDataGrid("instance").columnOption("StrUsuarioAsignado", "filterValues", [txt_hgi_Casos_FiltroUsuario]);
                }
            
                // Enfocar filtro Caso
                envia_foco_al_siguiente_campo(codpermiso_Casos + 1);
                //CasosConsulta_FiltroCaso.focus();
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
            min: 1,
            showSpinButtons: true,
            showClearButton: true,
            inputAttr: { 'aria-label': 'Filtrar por caso' },
            onValueChanged: function (e) {
                // Obtener valor campo
                let txt_hgi_Casos_FiltroCaso = e.value;

                // Validar si el campo está vacío
                if (txt_hgi_Casos_FiltroCaso == undefined || txt_hgi_Casos_FiltroCaso == '') {
                    // Limpiar filtro
                    $("#gridCasos").dxDataGrid("instance").columnOption("IntIdEvento", "filterValues", null);
                } else {
                    // Filtrar datos grid por Caso
                    $("#gridCasos").dxDataGrid("instance").columnOption("IntIdEvento", "filterValues", [txt_hgi_Casos_FiltroCaso]);
                }
            },
        });

        // Resetea los filtros tanto de los campos como de la grid
        function CasosConsulta_LimpiarFiltros(){
            $("#CasosConsulta_FiltroTipo").dxLookup({ value: null });
            $("#CasosConsulta_FiltroEstado").dxLookup({ value: null });
            $("#CasosConsulta_FiltroNivel").dxLookup({ value: null });
            $("#CasosConsulta_FiltroTercero").dxLookup({ value: null });
            $("#CasosConsulta_FiltroReferencia").dxLookup({ value: null });
            $("#CasosConsulta_FiltroUsuarioAsignado").dxLookup({ value: null });
            $("#CasosConsulta_FiltroCaso").dxNumberBox({ value: null });
        }

        // Consultar casos
        Maestro_Casos_Obtener();

        function Maestro_Casos_Obtener() {
            // Permisos
            Agregar = Casos_PermisosUsuario.Ingresar;
            Editar = Casos_PermisosUsuario.Editar;
            Eliminar = Casos_PermisosUsuario.Eliminar;

            // Limpiar grid
            $("#gridCasos").dxDataGrid({});

            // Limpiar filtros
            CasosConsulta_LimpiarFiltros();

            Casos_Storage = [];
            AlmacenCasos = new DevExpress.data.ArrayStore({
                key: "IntIdEvento",
                data: Casos_Storage,
                onPush: function (changes) {
                    $("#gridCasos").dxDataGrid("instance").refresh();
                },
            });
        
            // Grid de casos
            const gridCasos = $("#gridCasos").dxDataGrid({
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
                    applyFilter: "auto"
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
				            visible: Agregar,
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
			        //{
			        //    caption: "Gestión",
			        //    width: 51,
			        //    showInColumnChooser: false,
			        //    allowExporting: false,
			        //    cellTemplate: function (container, options) {

			        //        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			        //        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			        //        $("<div>")
				    //		    .append(
				    //			    $("<a style='display: inline-block; text-decoration: none;  margin-right:10px; text-decoration: none; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
				    //			        elementAttr: { title: "Editar" },
				    //			        onClick: function () {
				    //			            CasosIrAGestion();
				    //			            $rootScope.editarCajas(options.data);
				    //			        }
				    //			    }).removeClass("dx-button dx-button-normal dx-widget")
				    //	    )
				    //	    .append(
				    //			    $("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
				    //			        elementAttr: { title: "Eliminar" },
				    //			        elementAttr: { title: "Eliminar" },
				    //			        onClick: function () {
				    //			            //Eliminar
				    //			            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdEvento + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarCajas, options.data.IntIdEvento);
				    //			        }
				    //			    }).removeClass("dx-button dx-button-normal dx-widget")
				    //	    )
				    //		    .append($(""))
				    //		    .appendTo(container);
			        //    }
			        //},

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
    
            //// Consumir servicio
            //SrvCasos.ObtenerTodos().then(function (response) {
            //    // Obtener último consecutivo casos

            //    $rootScope.Casos_ActualizarGrid(response.data);
            //});
        }

        // 
        $scope.CodigoCasos;

        // Actualizar datos grid
        $rootScope.Casos_ActualizarGrid = function (data) {
            //// Permisos
            //Agregar = data.Ingresar;
            //Editar = data.Editar;
            //Eliminar = data.Eliminar;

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

        /*
        //Eliminar Casos
        $rootScope.EliminarCajas = function (Casos) {
            SrvCasos.Eliminar(Casos).then(function (data) {
                AlmacenCasos.push([{
                    type: "remove",
                    key: Casos
                }]);

                DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
            });
        }

        // Botón actualizar
        $("#BtnActualizarCajas").dxButton({
            icon: "refresh", elementAttr: { title: "Actualizar" },
            onClick: function (e) {
                Maestro_Casos_Obtener();
            }
        });
        */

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



/*
//Controlador de gestión de la Cajas
app.controller('GestionCajasController', function GestionCajasController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvCasos) {

    var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
    if (lista_modulos != undefined || lista_modulos != null) {

        for (var i = 0; i < lista_modulos.length; i++) {
            if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                break;
            }
        }
    }

    var Datos_Cajas_StrIdCaja,
        Datos_Cajas_StrDescripcion,
        Datos_Cajas_IntActiva,
        Datos_Cajas_IntEstado,
        Datos_Cajas_IntActivaTope,
        Datos_Cajas_IntValorTope,
        Datos_Cajas_IntBase,
        Datos_Cajas_IntVentas,
        Datos_Cajas_IntRecaudos,
        Datos_Cajas_IntRetiros,
        Datos_Cajas_IntSaldo,
        Datos_Cajas_DatFechaA,
        Datos_Cajas_StrIdUsuarioA,
        Datos_Cajas_DatFechaC,
        Datos_Cajas_StrIdUsuarioC,
        Datos_Cajas_IntEstado2,
        Datos_Cajas_StrIdUsuarioO,
        Datos_Cajas_Intturno,
        Datos_Cajas_DatFechaO,
        Datos_Cajas_IntPermiteCierreSaldo,
        Datos_Cajas_IntTopeRetiro,
        Datos_Cajas_StrPlacaCaja,
        Datos_Cajas_StrUbicacionCaja,
        Datos_Cajas_StrTipoCaja;

	Proceso = "Nuevo";

    var ValidarGestionCajas = "ValidarGestionCajas";
    $("#validacion_Cajas").dxValidationSummary(
	{
	    validationGroup: ValidarGestionCajas
	});
  
    //Consultar Usuarios Caja
    function consultarUsuariosCajas(parametro_filtro) {

        //Grid usuarios caja
        $("#gridUsuariosCaja").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/UsuariosCaja/ConsultarNew',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/UsuariosCaja/Insertar?param_filtro=' + parametro_filtro,
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/UsuariosCaja/ActualizarNew',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/UsuariosCaja/Eliminar',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.data.filter = "['IntIdEvento','" + parametro_filtro + "']"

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
                $("#gridUsuariosCaja").dxDataGrid({ focusedRowKey: "" });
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
                            $("#gridUsuariosCaja").dxDataGrid("instance").refresh();
                        }
                    }
                })
            },
            columns: [
                {
                    caption: 'Usuario',
                    dataField: 'strIdUsuario',
                    setCellValue(rowData, value) {
                        rowData.strIdUsuario = value;
                    },
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdUsuario',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Usuarios/ConsultarNew`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdUsuario',
                        displayExpr: 'StrNombre',
                        searchExpr: ['StrIdUsuario', 'StrNombre'] 
                    },
                    validationRules: [{
                        type: 'required',
                        message: 'Este campo es requerido',
                    }],
                }
            ]
        });
     }
  
    //Consultar Vendedores Caja
    function consultarVendedoresCajas(parametro_filtro2) {

        //Grid vendedores caja
        $("#gridVendedoresCaja").dxDataGrid({
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/VendedoresCaja/ConsultarNew',
                insertUrl: sessionStorage.getItem("RutaServicios") + 'api/VendedoresCaja/Insertar?param_filtro=' + parametro_filtro2,
                updateUrl: sessionStorage.getItem("RutaServicios") + 'api/VendedoresCaja/ActualizarNew',
                deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/VendedoresCaja/Eliminar',
                onBeforeSend: function (method, ajaxOptions) {

                    ajaxOptions.data.filter = "['IntIdEvento','" + parametro_filtro2 + "']"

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
                $("#gridVendedoresCaja").dxDataGrid({ focusedRowKey: "" });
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
                            $("#gridVendedoresCaja").dxDataGrid("instance").refresh();
                        }
                    }
                })
            },
            columns: [
                {
                    caption: 'Vendedor',
                    dataField: 'StrIdVendedor',
                    setCellValue(rowData, value) {
                        rowData.StrIdVendedor = value;
                    },
                    lookup: {
                        dataSource: DevExpress.data.AspNet.createStore({
                            key: 'StrIdVendedor',
                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Vendedores/ObtenerLista`,
                            onBeforeSend(method, ajaxOptions) {
                                ajaxOptions.headers = {
                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                };
                            },
                        }),
                        valueExpr: 'StrIdVendedor',
                        displayExpr: 'StrNombre',
                        searchExpr: ['StrIdVendedor', 'StrNombre']
                    },
                    validationRules: [{
                        type: 'required',
                        message: 'Este campo es requerido',
                    }],
                }
            ]
        });
    }

    // Código
    $('#txtCajas_StrIdCaja').dxTextBox({
        tabIndex: codpermiso_Casos + '0',
        accessKey: 'Cajas_StrIdCaja',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_StrIdCaja = data.value;

            // Validar campo vacío
            if (Datos_Cajas_StrIdCaja == '' || Datos_Cajas_StrIdCaja == null || Datos_Cajas_StrIdCaja.length > 50) {
                $('#txtCajas_StrIdCaja').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido(a)'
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
        },
        //ELIMINAR ESTE EVENDO DE LOS CAMPOS QUE NO LO REQUIERAN
        onFocusOut: function (data) {
            if (Proceso == 'Nuevo') {
                MaestroExiste_v2(AlmacenCasos, 'IntIdEvento', data.component._changedValue, 'Cajas');
            }
        }
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'Código requerido(a)'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Código permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtCajas_StrDescripcion').dxTextBox({
        tabIndex: codpermiso_Casos + '1',
        accessKey: 'Cajas_StrDescripcion',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_StrDescripcion = data.value;

            // Validar campo vacío
            if (Datos_Cajas_StrDescripcion == '' || Datos_Cajas_StrDescripcion == null || Datos_Cajas_StrDescripcion.length > 50) {
                $('#txtCajas_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripcion requerido(a)'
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
        },
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'StrDescripcion requerido(a)'
        },
        {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Descripción permite máximo 50 caracteres."
        }
        ]
    });

    $('#txtCajas_IntActiva').dxCheckBox({
        tabIndex: codpermiso_Casos + '2',
        iconSize: 20,
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntActiva = data.value;
        },
    });

    $('#txtCajas_IntTopeRetiro').dxNumberBox({
        tabIndex: codpermiso_Casos + '3',
        accessKey: 'Cajas_IntTopeRetiro',
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntTopeRetiro = data.value;

            // Validar campo vacío
            if (Datos_Cajas_IntTopeRetiro == '' || Datos_Cajas_IntTopeRetiro == null || Datos_Cajas_IntTopeRetiro > 18.0) {
                $('#txtCajas_IntTopeRetiro').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Tope Retiro requerido(a)'
                    },
                    {
                        type: "numeric",
                        max: 18.0,
                        min: 1,
                        message: "Tope Retiro permite máximo 18 caracteres."
                    }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'Tope Retiro requerido(a)'
        },
        {
            type: "numeric",
            max: 18.0,
            min: 1,
            message: "Tope Retiro permite máximo 18 caracteres."
        }
        ]
    });

    $('#txtCajas_IntValorTope').dxNumberBox({
        tabIndex: codpermiso_Casos + '4',
        accessKey: 'Cajas_IntValorTope',
        format: {
            type: "fixedPoint",
            precision: ptro_gen_valor_decimales
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntValorTope = data.value;

            // Validar campo vacío
            if (Datos_Cajas_IntValorTope == '' || Datos_Cajas_IntValorTope == null) {
                $('#txtCajas_IntValorTope').dxNumberBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Tope Venta requerido(a)'
                    },
                    {
                        type: "numeric",
                        max: 18.0,
                        min: 1,
                        message: "Tope Venta permite máximo 18 caracteres."
                    }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
        {
            type: 'required',
            message: 'Tope Venta requerido(a)'
        },
        {
            type: "numeric",
            max: 18.0,
            min: 1,
            message: "Tope Venta permite máximo 18 caracteres."
        }
        ]
    });

    $('#txtCajas_IntPermiteCierreSaldo').dxCheckBox({
        iconSize: 20,
        tabIndex: codpermiso_Casos + '5',
        accessKey: 'Cajas_IntPermiteCierreSaldo',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntPermiteCierreSaldo = data.value;
        },
    });

    $('#txtCajas_IntEstado').dxSwitch({
        width: 80,
        readOnly: true,
        rtlEnabled: true,
        switchedOnText: 'Abierta',
        switchedOffText: 'Cerrada',
        accessKey: 'Cajas_IntEstado',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_IntEstado = data.value;
        },
    });

    // Placa caja
    $('#txtCajas_StrPlacaCaja').dxTextBox({
        tabIndex: codpermiso_Casos + '6',
        accessKey: 'txtCajas_StrPlacaCaja',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_StrPlacaCaja = data.value;

            // Validar campo vacío
            if (Datos_Cajas_StrPlacaCaja == '' || Datos_Cajas_StrPlacaCaja == null || Datos_Cajas_StrPlacaCaja.length > 50) {
                $('#txtCajas_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            min: 1,
                            message: "Placa caja permite máximo 50 caracteres."
                        }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
            {
                type: "stringLength",
                max: 50,
                min: 1,
                message: "Placa caja permite máximo 50 caracteres."
            }
        ]
    });

    // Ubicación
    $('#txtCajas_StrUbicacionCaja').dxTextBox({
        tabIndex: codpermiso_Casos + '7',
        accessKey: 'txtCajas_StrUbicacionCaja',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_StrUbicacionCaja = data.value;

            // Validar campo vacío
            if (Datos_Cajas_StrUbicacionCaja == '' || Datos_Cajas_StrUbicacionCaja == null || Datos_Cajas_StrUbicacionCaja.length > 50) {
                $('#txtCajas_StrUbicacionCaja').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            min: 1,
                            message: "Ubicación permite máximo 50 caracteres."
                        }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
            {
                type: "stringLength",
                max: 50,
                min: 1,
                message: "Ubicación permite máximo 50 caracteres."
            }
        ]
    });

    // Tipo caja
    $('#txtCajas_StrTipoCaja').dxTextBox({
        tabIndex: codpermiso_Casos + '8',
        accessKey: 'txtCajas_StrTipoCaja',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Cajas_StrTipoCaja = data.value;

            // Validar campo vacío
            if (Datos_Cajas_StrTipoCaja == '' || Datos_Cajas_StrTipoCaja == null || Datos_Cajas_StrTipoCaja.length > 50) {
                $('#txtCajas_StrTipoCaja').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            min: 1,
                            message: "Tipo caja permite máximo 50 caracteres."
                        }
                    ]
                });
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionCajas,
        validationRules: [
            {
                type: "stringLength",
                max: 50,
                min: 1,
                message: "Tipo caja permite máximo 50 caracteres."
            }
        ]
    });

    // Botón Guardar
    $("#BtnGuardarCajas").dxButton({
        tabIndex: codpermiso_Casos + '9',
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: ValidarGestionCajas,
        onClick: function (e) {
            // Validar campo vacío
            if (Datos_Cajas_StrIdCaja == '' || Datos_Cajas_StrIdCaja == null) {
                $('#txtCajas_StrIdCaja').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Código requerido'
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
            if (Datos_Cajas_StrDescripcion == '' || Datos_Cajas_StrDescripcion == null) {
                $('#txtCajas_StrDescripcion').dxTextBox({}).dxValidator({
                    validationGroup: ValidarGestionCajas,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: 'Descripción requerida'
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

            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarCajas();
            }
        }
    });
    
    // Botón Cancelar
    $("#BtnCancelarCajas").dxButton({
        tabIndex: -1,
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            CasosIrAConsulta();
        }
    });

    // Guardar Cajas
    function GuardarCajas() {
        //Nuevo
        if (Proceso == "Nuevo") {

            if (Datos_Cajas_IntActiva == true) {
                Datos_Cajas_IntActiva = 1;
            } else {
                Datos_Cajas_IntActiva = 0;
            }

            if (Datos_Cajas_IntPermiteCierreSaldo == true) {
                Datos_Cajas_IntPermiteCierreSaldo = 1;
            } else {
                Datos_Cajas_IntPermiteCierreSaldo = 0;
            }

            if(Datos_Cajas_IntEstado == true){
                Datos_Cajas_IntEstado = 1;
            } else {
                Datos_Cajas_IntEstado = 0;
            }

            var ObjCajas = ({
                IntIdEvento: Datos_Cajas_StrIdCaja,
                StrDescripcion: Datos_Cajas_StrDescripcion,
                IntActiva: Datos_Cajas_IntActiva,
                IntEstado: Datos_Cajas_IntEstado,
                IntActivaTope: Datos_Cajas_IntActivaTope,
                IntValorTope: Datos_Cajas_IntValorTope,
                IntBase: Datos_Cajas_IntBase,
                IntVentas: Datos_Cajas_IntVentas,
                IntRecaudos: Datos_Cajas_IntRecaudos,
                IntRetiros: Datos_Cajas_IntRetiros,
                IntSaldo: Datos_Cajas_IntSaldo,
                DatFechaA: Datos_Cajas_DatFechaA,
                StrIdUsuarioA: Datos_Cajas_StrIdUsuarioA,
                DatFechaC: Datos_Cajas_DatFechaC,
                StrIdUsuarioC: Datos_Cajas_StrIdUsuarioC,
                IntEstado2: Datos_Cajas_IntEstado2,
                StrIdUsuarioO: Datos_Cajas_StrIdUsuarioO,
                Intturno: Datos_Cajas_Intturno,
                DatFechaO: Datos_Cajas_DatFechaO,
                IntPermiteCierreSaldo: Datos_Cajas_IntPermiteCierreSaldo,
                IntTopeRetiro: Datos_Cajas_IntTopeRetiro,
                StrPlacaCaja: Datos_Cajas_StrPlacaCaja,
                StrUbicacionCaja: Datos_Cajas_StrUbicacionCaja,
                StrTipoCaja: Datos_Cajas_StrTipoCaja,
            });

            SrvCasos.Guardar(ObjCajas).then(function (data) {
                data = data.Datos;
                var NuevaCajas = [{
                    IntIdEvento: data.IntIdEvento,
                    StrDescripcion: data.StrDescripcion,
                    IntActiva: data.IntActiva,
                    IntEstado: data.IntEstado,
                    IntActivaTope: data.IntActivaTope,
                    IntValorTope: data.IntValorTope,
                    IntBase: data.IntBase,
                    IntVentas: data.IntVentas,
                    IntRecaudos: data.IntRecaudos,
                    IntRetiros: data.IntRetiros,
                    IntSaldo: data.IntSaldo,
                    DatFechaA: data.DatFechaA,
                    StrIdUsuarioA: data.StrIdUsuarioA,
                    DatFechaC: data.DatFechaC,
                    StrIdUsuarioC: data.StrIdUsuarioC,
                    IntEstado2: data.IntEstado2,
                    StrIdUsuarioO: data.StrIdUsuarioO,
                    Intturno: data.Intturno,
                    DatFechaO: data.DatFechaO,
                    IntPermiteCierreSaldo: data.IntPermiteCierreSaldo,
                    IntTopeRetiro: data.IntTopeRetiro,
                    StrPlacaCaja: data.StrPlacaCaja,
                    StrUbicacionCaja: data.StrUbicacionCaja,
                    StrTipoCaja: data.StrTipoCaja,
                }];

                CodigoCasosGlobal = data.IntIdEvento;
                $rootScope.Casos_AgregarRegistrosGrid(NuevaCajas);
                Casos_EnfocarRegistro(data.IntIdEvento);
                //$("#gridCasos").dxDataGrid("instance").refresh();
                //$("#gridCasos").dxDataGrid("instance").focus();

                DevExpress.ui.notify("Registro almacenado correctamente.", 'success', 3000);

                if ($rootScope.Edicion >= 1) {
                    $rootScope.editarCajas(data);
                } else {
                    CasosIrAConsulta();
                }
            },
            function (response) {
			    $('#Cajas_StrIdCaja').focus();
			});
        }

        //Editar
        if (Proceso == "Editar") {

            if (Datos_Cajas_IntActiva == true) {
                Datos_Cajas_IntActiva = 1;
            } else {
                Datos_Cajas_IntActiva = 0;
            }

            if (Datos_Cajas_IntPermiteCierreSaldo == true) {
                Datos_Cajas_IntPermiteCierreSaldo = 1;
            } else {
                Datos_Cajas_IntPermiteCierreSaldo = 0;
            }

            if (Datos_Cajas_IntEstado == true) {
                Datos_Cajas_IntEstado = 1;
            } else {
                Datos_Cajas_IntEstado = 0;
            }

            var ObjCajas = ({
                IntIdEvento: Datos_Cajas_StrIdCaja,
                StrDescripcion: Datos_Cajas_StrDescripcion,
                IntActiva: Datos_Cajas_IntActiva,
                IntEstado: Datos_Cajas_IntEstado,
                IntActivaTope: Datos_Cajas_IntActivaTope,
                IntValorTope: Datos_Cajas_IntValorTope,
                IntBase: Datos_Cajas_IntBase,
                IntVentas: Datos_Cajas_IntVentas,
                IntRecaudos: Datos_Cajas_IntRecaudos,
                IntRetiros: Datos_Cajas_IntRetiros,
                IntSaldo: Datos_Cajas_IntSaldo,
                DatFechaA: Datos_Cajas_DatFechaA,
                StrIdUsuarioA: Datos_Cajas_StrIdUsuarioA,
                DatFechaC: Datos_Cajas_DatFechaC,
                StrIdUsuarioC: Datos_Cajas_StrIdUsuarioC,
                IntEstado2: Datos_Cajas_IntEstado2,
                StrIdUsuarioO: Datos_Cajas_StrIdUsuarioO,
                Intturno: Datos_Cajas_Intturno,
                DatFechaO: Datos_Cajas_DatFechaO,
                IntPermiteCierreSaldo: Datos_Cajas_IntPermiteCierreSaldo,
                IntTopeRetiro: Datos_Cajas_IntTopeRetiro,
                StrPlacaCaja: Datos_Cajas_StrPlacaCaja,
                StrUbicacionCaja: Datos_Cajas_StrUbicacionCaja,
                StrTipoCaja: Datos_Cajas_StrTipoCaja,
            });

            SrvCasos.Editar(ObjCajas, CodigoCasosGlobal).then(function (data) {
                data = data.Datos;
                var CajasActualizada = {
                    IntIdEvento: data.IntIdEvento,
                    StrDescripcion: data.StrDescripcion,
                    IntActiva: data.IntActiva,
                    IntEstado: data.IntEstado,
                    IntActivaTope: data.IntActivaTope,
                    IntValorTope: data.IntValorTope,
                    IntBase: data.IntBase,
                    IntVentas: data.IntVentas,
                    IntRecaudos: data.IntRecaudos,
                    IntRetiros: data.IntRetiros,
                    IntSaldo: data.IntSaldo,
                    DatFechaA: data.DatFechaA,
                    StrIdUsuarioA: data.StrIdUsuarioA,
                    DatFechaC: data.DatFechaC,
                    StrIdUsuarioC: data.StrIdUsuarioC,
                    IntEstado2: data.IntEstado2,
                    StrIdUsuarioO: data.StrIdUsuarioO,
                    Intturno: data.Intturno,
                    DatFechaO: data.DatFechaO,
                    IntPermiteCierreSaldo: data.IntPermiteCierreSaldo,
                    IntTopeRetiro: data.IntTopeRetiro,
                    StrPlacaCaja: data.StrPlacaCaja,
                    StrUbicacionCaja: data.StrUbicacionCaja,
                    StrTipoCaja: data.StrTipoCaja,
                };

                //Si solo cambio datos de la Cajas, entonces solo hacemos update
                AlmacenCasos.push([{
                    type: "update",
                    key: CodigoCasosGlobal,
                    data: CajasActualizada
                }]);

                CodigoCasosGlobal = data.IntIdEvento;
                limpiarCajas();
                Casos_EnfocarRegistro(data.IntIdEvento);
                //$("#gridCasos").dxDataGrid("instance").refresh();
                //$("#gridCasos").dxDataGrid("instance").focus();
                DevExpress.ui.notify("Registro almacenado correctamente.", 'success', 3000);

                CasosIrAConsulta();
            }, function (response) {
                $('#Cajas_StrIdCaja').focus();
            });
        }
    }

    function Casos_EnfocarRegistro(registro) {
        setTimeout(function () {
            $("#gridCasos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    //Editar
    $rootScope.editarCajas = function (data) {
        CodigoCasosGlobal = data.IntIdEvento;
        //MODIFICAR EL SEGUNDO PARAMETRO SEGUN SEA EL CASO (BLOQUEO)
        Set_Cajas_StrIdCaja(data.IntIdEvento, true);
        Set_Cajas_StrDescripcion(data.StrDescripcion, false);
        Set_Cajas_IntActiva(data.IntActiva, false);
        Set_Cajas_IntEstado(data.IntEstado, false);
        Set_Cajas_IntActivaTope(data.IntActivaTope, true);
        Set_Cajas_IntValorTope(data.IntValorTope, false);
        Set_Cajas_IntBase(data.IntBase, true);
        Set_Cajas_IntVentas(data.IntVentas, true);
        Set_Cajas_IntRecaudos(data.IntRecaudos, true);
        Set_Cajas_IntRetiros(data.IntRetiros, true);
        Set_Cajas_IntSaldo(data.IntSaldo, true);
        Set_Cajas_DatFechaA(data.DatFechaA, true);
        Set_Cajas_StrIdUsuarioA(data.StrIdUsuarioA, true);
        Set_Cajas_DatFechaC(data.DatFechaC, true);
        Set_Cajas_StrIdUsuarioC(data.StrIdUsuarioC, true);
        Set_Cajas_IntEstado2(data.IntEstado2, true);
        Set_Cajas_StrIdUsuarioO(data.StrIdUsuarioO, true);
        Set_Cajas_Intturno(data.Intturno, true);
        Set_Cajas_DatFechaO(data.DatFechaO, true);
        Set_Cajas_IntPermiteCierreSaldo(data.IntPermiteCierreSaldo, false);
        Set_Cajas_IntTopeRetiro(data.IntTopeRetiro, false);
        Set_Cajas_StrPlacaCaja(data.StrPlacaCaja, false);
        Set_Cajas_StrUbicacionCaja(data.StrUbicacionCaja, false);
        Set_Cajas_StrTipoCaja(data.StrTipoCaja, false);

        Proceso = "Editar";

        $('input[accesskey="Cajas_StrDescripcion"]').attr('id', 'Cajas_StrDescripcion');
        setTimeout(function () {
            $('#Cajas_StrDescripcion').focus();
        }, 300);

        consultarUsuariosCajas(data.IntIdEvento);
        consultarVendedoresCajas(data.IntIdEvento);

        if ($rootScope.Edicion >= 1) {

            $("#contenedor_tabs_cajas").show();

            $("#tabs_Cajas_Usuarios").click();
            $("#tabs_Cajas_Usuarios").show();
            $("#tabs_Cajas_Usuarios").addClass("active");

            $("#tabs_Cajas_Vendedores").show();
            $("#tabs_Cajas_Vendedores").removeClass("active");

            $("#tabs_Cajas_InfoPOSE").show();
            $("#tabs_Cajas_InfoPOSE").removeClass("active");
        } else {

            $("#contenedor_tabs_cajas").hide();

            $("#tabs_Cajas_Vendedores").hide();
            $("#tabs_Cajas_Vendedores").removeClass("active");

            $("#tabs_Cajas_Usuarios").hide();
            $("#tabs_Cajas_Usuarios").removeClass("active");

            $("#tabs_Cajas_InfoPOSE").hide();
            $("#tabs_Cajas_InfoPOSE").removeClass("active");
        }
    }

    // Función para limpiar el formulario de Cajas
    limpiarCajas = function () {
        //AGREGAR EL PARAMETRO FALSE SI SE DESEA DESBLOQUEAR
        Set_Cajas_StrIdCaja('', false);
        Set_Cajas_StrDescripcion('', false);
        Set_Cajas_IntActiva('', false);
        Set_Cajas_IntEstado('', false);
        Set_Cajas_IntActivaTope('', false);
        Set_Cajas_IntValorTope('', false);
        Set_Cajas_IntBase('', false);
        Set_Cajas_IntVentas('', false);
        Set_Cajas_IntRecaudos('', false);
        Set_Cajas_IntRetiros('', false);
        Set_Cajas_IntSaldo('', false);
        Set_Cajas_DatFechaA('', false);
        Set_Cajas_StrIdUsuarioA('', false);
        Set_Cajas_DatFechaC('', false);
        Set_Cajas_StrIdUsuarioC('', false);
        Set_Cajas_IntEstado2('', false);
        Set_Cajas_StrIdUsuarioO('', false);
        Set_Cajas_Intturno('', false);
        Set_Cajas_DatFechaO('', false);
        Set_Cajas_IntPermiteCierreSaldo('', false);
        Set_Cajas_IntTopeRetiro('', false);
        Set_Cajas_StrPlacaCaja('', false);
        Set_Cajas_StrUbicacionCaja('', false);
        Set_Cajas_StrTipoCaja('', false);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();   
    }

    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoCasosGlobal != undefined && CodigoCasosGlobal != "") {
                AlmacenCasos.byKey(CodigoCasosGlobal).done(function (data) {
                    CasosIrAGestion();
                    $rootScope.editarCajas(data);
                }).fail(function (error) {
                    console.log(error);
                });
            }
        }
    });
});
*/

/*
// Funciones para asignar valores a los campos
function Set_Cajas_StrIdCaja(StrIdCaja_Cajas, deshabilitado) {
    $('#txtCajas_StrIdCaja').dxTextBox({ value: StrIdCaja_Cajas, disabled: deshabilitado }).dxValidator({ validationRules: [] });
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

