//DevExpress.localization.locale(navigator.language);


var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoGestionTercerosGlobal;
var codpermiso_GestionTerceros = 2710222;
var CalculaCartera;

var Datos_GestionTerceros_Tercero = "";
var Datos_GestionTerceros_Tercero_Nombre = "";
var Datos_GestionTerceros_Facturas = 1;
var Datos_GestionTerceros_TrazaEmail = 0;

var Datos_GestionTerceros_FechaINew = Date.now(),
    Datos_GestionTerceros_HoraINew = Date.now(),
    Datos_GestionTerceros_FechaFNew = Date.now(),
    Datos_GestionTerceros_HoraFNew = Date.now(),
    Datos_GestionTerceros_RecordarNew = false,
    Datos_GestionTerceros_AllDayNew = false,
    Datos_GestionTerceros_TerceroNew,
    Datos_GestionTerceros_DependenciaNew = '0',
    Datos_GestionTerceros_OportunidadNew = '0',
    Datos_GestionTerceros_ActividadNew = '0',
    Datos_GestionTerceros_Parametro3CrmNew = '0',
    Datos_GestionTerceros_ClasificarNew = '0',
    Datos_GestionTerceros_EstadoNew = '0',
    Datos_GestionTerceros_RecursoNew,
    Datos_GestionTerceros_ObservacionesNew = "";


var hora_inicio = Date.now(),
    hora_fin = Date.now();


// Grid 1 Documentos 
GestionTerceros_Storage = [];
AlmacenGestionTerceros = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: GestionTerceros_Storage
});

// Grid 1 Cartera
CarteraTerceros_Storage = [];
AlmacenCarteraTerceros = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: CarteraTerceros_Storage
});

//Grid 1 Email 
EmailTerceros_Storage = [];
AlmacenEmailTerceros = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: EmailTerceros_Storage
});

// Grid 2 Gestion 
Gestion_Tercero_Gestion_Storage = [];
AlmacenGestion_Tercero_Gestion = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Gestion_Tercero_Gestion_Storage
});

// Grid 2 Productos 
Gestion_Tercero_Productos_Storage = [];
AlmacenGestion_Tercero_Productos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Gestion_Tercero_Productos_Storage
});

// Grid 2 Pagos 
Gestion_Tercero_Pagos_Storage = [];
AlmacenGestion_Tercero_Pagos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Gestion_Tercero_Pagos_Storage
});

//Controlador para gestión de terceros

app.controller('GestionGestionTercerosController', function GestionGestionTercerosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvGestionTerceros, SrvDocumentos, SrvVinculados, SrvCitas, SrvCorreosEnviados, SrvProcesosGeneralesERP, SrvEmpresas) {

    $('#tabs_gestion_terceros_content_TrazaEmail').hide();

    var ValidarCitasNew = "ValidarCitasNew";

    $("#Validar_Citas_New").dxValidationSummary(
	{
	    validationGroup: ValidarCitasNew
	});

    // Cargar  terceros  
    CargarListaLookup("/api/Terceros/Obtener?valida_permiso=false", "txtGestionTerceros_Tercero", "Terceros", "StrIdTercero", "StrNombre", 1);
    $('#txtGestionTerceros_Tercero').dxLookup({
        label: "Tercero",
        tabIndex: codpermiso_GestionTerceros + 1,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onSelectionChanged: function (e) {
            Datos_GestionTerceros_Tercero_Nombre = e.selectedItem.StrNombre
           
        
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_GestionTerceros_Tercero = data.value;
            
            // Cargar  datos grid 
            Maestro_GestionTerceros_Obtener(Datos_GestionTerceros_Tercero, Datos_GestionTerceros_Facturas)

            Maestro_CarteraTerceros_Obtener(Datos_GestionTerceros_Tercero, Datos_GestionTerceros_Facturas)

            if (Datos_GestionTerceros_TrazaEmail) {
                // Si es true
                EmailTerceros_Storage = [];
                Maestro_EmailTerceros_Obtener(Datos_GestionTerceros_Tercero);
            } else {
                EmailTerceros_Storage = [];
                Maestro_EmailTerceros_Obtener("");
            }
        },
    });

    $("#txtGestionTerceros_Facturas").dxCheckBox({
        tabIndex: codpermiso_GestionTerceros + 2,
        value: true,
        text: 'Factura',
        onValueChanged: function (data) {
            Datos_GestionTerceros_Facturas = (data.value) ? 1 : 0;
            $("#Grid_GestionTercero_Productos").dxDataGrid({
                dataSource: null,
            });

            // Cargar  datos grid algunos dados  si esta activado checkbox si no esta activado  cargar  otros 
            Maestro_GestionTerceros_Obtener(Datos_GestionTerceros_Tercero, Datos_GestionTerceros_Facturas)
        }
    });

    // Boton Traza email
    $("#txtGestionTerceros_TrazaEmail").dxCheckBox({
        tabIndex: codpermiso_GestionTerceros + 3,
        value: false,
        text: 'Traza Email',
        onValueChanged: function (data) {
            Datos_GestionTerceros_TrazaEmail = (data.value) ? 1 : 0;

            if (Datos_GestionTerceros_TrazaEmail == 1) {
                Maestro_EmailTerceros_Obtener(Datos_GestionTerceros_Tercero);
            } else {
                EmailTerceros_Storage = [];
                Maestro_EmailTerceros_Obtener("");
            }
        }
    });



    //  Ocultar CheckBox factura en los tab  CARTERA EMAILS DESDE  EL INCIIO
    $(document).ready(function () {
        const tabVisibility = {
            '#tabs_gestion_terceros_Documentos': true,
            '#tabs_gestion_terceros_Cartera': false,
            '#tabs_gestion_terceros_Emails': false
        };

        $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
            const activeTab = $(e.target).attr('href');
            const visible = tabVisibility[activeTab];
            $("#txtGestionTerceros_Facturas").dxCheckBox("instance").option("visible", visible);
        });
    });


    // Funcion para ocultar y mostrar tab de email
    $('#tabs_gestion_terceros_content_Documentos').click(function () {

        $("#tabs_gestion_terceros_Productos").removeClass("active");
        $("#tabs_gestion_terceros_content_Productos").removeClass("active");

        $("#tabs_gestion_terceros_Pagos").removeClass("active");
        $("#tabs_gestion_terceros_content_Pagos").removeClass("active");

        $("#tabs_gestion_terceros_TrazaEmail").removeClass("active");
        $("#tabs_gestion_terceros_content_TrazaEmail").removeClass("active");

        $("#tabs_gestion_terceros_Gestion").addClass("active");
        $("#tabs_gestion_terceros_content_Gestion").addClass("active");
        $('#tabs_gestion_terceros_Gestion').click();

        $('#tabs_gestion_terceros_content_Gestion').show();
        $('#tabs_gestion_terceros_content_Productos').show();
        $('#tabs_gestion_terceros_content_Pagos').show();
        $('#tabs_gestion_terceros_content_TrazaEmail').hide();
    });

    $('#tabs_gestion_terceros_content_Cartera').click(function () {

        $("#tabs_gestion_terceros_Productos").removeClass("active");
        $("#tabs_gestion_terceros_content_Productos").removeClass("active");

        $("#tabs_gestion_terceros_Pagos").removeClass("active");
        $("#tabs_gestion_terceros_content_Pagos").removeClass("active");

        $("#tabs_gestion_terceros_TrazaEmail").removeClass("active");
        $("#tabs_gestion_terceros_content_TrazaEmail").removeClass("active");

        $("#tabs_gestion_terceros_Gestion").addClass("active");
        $("#tabs_gestion_terceros_content_Gestion").addClass("active");
        $('#tabs_gestion_terceros_Gestion').click();

        $('#tabs_gestion_terceros_content_Gestion').show();
        $('#tabs_gestion_terceros_content_Productos').show();
        $('#tabs_gestion_terceros_content_Pagos').show();
        $('#tabs_gestion_terceros_content_TrazaEmail').hide();

    });
    //Mostrar vacio en data grid emails traza

    $('#tabs_gestion_terceros_content_Emails').click(function () {
     
     
        $("#Grid_GestionTercero_TrazaEmail").dxDataGrid({
            dataSource: [],
            noDataText: "Sin datos disponibles",
            columns: [
                {
                    caption: 'Fecha',
                    dataField: 'FechaEvento',
                    dataType: "date",
                    format: "yyyy-MM-dd hh:mm",
                },
                {
                    caption: 'Evento',
                    dataField: 'TipoEvento',
                },
            ],
        });

        $("#tabs_gestion_terceros_Productos").removeClass("active");
        $("#tabs_gestion_terceros_content_Productos").removeClass("active");

        $("#tabs_gestion_terceros_Pagos").removeClass("active");
        $("#tabs_gestion_terceros_content_Pagos").removeClass("active");

        $("#tabs_gestion_terceros_Gestion").removeClass("active");
        $("#tabs_gestion_terceros_content_Gestion").removeClass("active");

        $("#tabs_gestion_terceros_TrazaEmail").addClass("active");
        $("#tabs_gestion_terceros_content_TrazaEmail").addClass("active");
        $('#tabs_gestion_terceros_TrazaEmail').click();

        $('#tabs_gestion_terceros_content_Gestion').hide();
        $('#tabs_gestion_terceros_content_Productos').hide();
        $('#tabs_gestion_terceros_content_Pagos').hide();
        $('#tabs_gestion_terceros_content_TrazaEmail').show();
        $('#tabs_gestion_terceros_content_TrazaEmail').click();

    });


    /// ********** 
    // funciones  para  recargar cuando cambiamos de tab 
    // funcion para cuando cambie en tab de  documetos y cartera recargue la linea  posicion 0 del data grid 

    $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
        const activeTab = $(e.target).attr('href'); // Obtener el tab activo      
        if (activeTab === '#tabs_gestion_terceros_Documentos') {

            const dataGridDocumentos = $("#Grid_Documentos_Tercero").dxDataGrid("instance");
            if (dataGridDocumentos) {
                const firstRow = dataGridDocumentos.getDataSource().items()[0]; // Obtener la fila 0
                if (firstRow) {
                    // Realiza tus acciones con los datos de la fila 0
                    Maestro_GestionTerceros_Obtener_Gestion(firstRow.IntTransaccion, firstRow.IntDocumento);
                }
            }
        } else if (activeTab === '#tabs_gestion_terceros_Cartera') {
            const dataGridCartera = $("#Grid_Cartera_Tercero").dxDataGrid("instance");
            if (dataGridCartera) {
                const firstRow = dataGridCartera.getDataSource().items()[0]; // Obtener la fila 0
                if (firstRow) {
                    // Realiza tus acciones con los datos de la fila 0
                    Maestro_GestionTerceros_Obtener_Gestion(firstRow.Tr, firstRow.Doc);
                }
            }
        }
    });

    // funcion para cuando cambie en tab de  gestion productos y pagos recargue la linea posicion 0 del data grid de cartera 

    $('a[data-toggle="tab"]').on('shown.bs.tab', function (e) {
        const activeTab = $(e.target).attr('href'); // Tab recién activado
        const previousTab = $(e.relatedTarget).attr('href'); // Tab desde el cual se salió     
        if (previousTab === '#tabs_gestion_terceros_Cartera') {
            // Si venimos desde el tab Cartera
            const carteraGridInstance = $("#Grid_Cartera_Tercero").dxDataGrid("instance");
            if (carteraGridInstance) {
                const firstRow = carteraGridInstance.getDataSource().items()[0];
                if (firstRow) {

                    if (activeTab === '#tabs_gestion_terceros_Gestion') {
                        Maestro_GestionTerceros_Obtener_Gestion(firstRow.Tr, firstRow.Doc);
                    }
                    if (activeTab === '#tabs_gestion_terceros_Productos') {
                        Maestro_GestionTerceros_Obtener_Gestion(firstRow.Tr, firstRow.Doc);
                    }
                    if (activeTab === '#tabs_gestion_terceros_Pagos') {
                        Maestro_GestionTerceros_Obtener_Gestion(firstRow.Tr, firstRow.Doc);
                    }
                }
            }
        }
    });



    $("#BtnGestionTerceroHistorico").dxButton({
        text: "Histórico",
        type: "default",
        stylingMode: "contained",
        onClick: function () {
            abrirModal('modal_GestionTercero_Historico');
            obtenerGestionTercerosHitorico()
        }
    });

    $("#BtnGestionTerceroAceptarModal").dxButton({
        type: "default",
        stylingMode: "contained",
        onClick: function () {
            cerrarModal('modal_GestionTercero_Historico');

        }
    });

    /// Validacion de si escogio tercero cuando presione boton historico
    function validarSeleccionTercero() {
       
        if (!Datos_GestionTerceros_Tercero) {
            DevExpress.ui.notify("Debe seleccionar un tercero antes de continuar.", "warning", 3000);
            cerrarModal('modal_GestionTercero_Historico');
            return  false ; 
        }

        return true;
    }
    



 //   Abrir modaL Historico
    function obtenerGestionTercerosHitorico() {
        if (!validarSeleccionTercero()) {
            return;
        }
        var PTercero = Datos_GestionTerceros_Tercero;
       

        SrvGestionTerceros.ObtenerDatosHistoricos(PTercero).then(function (response) {
            

        // Título dinámico del modal
        var tituloDinamico = Datos_GestionTerceros_Tercero_Nombre || validarSeleccionTercero();
     
        $("#titulo_modal_historico").text(tituloDinamico);

        // Configuración de dxNumberBox en el modal
        $("#txtGestionTerceros_modal_Cartera").dxNumberBox({
            label: "Cartera",
            min: 0,
            value: response.CarteraSaldo,
            readOnly: true,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
        });

        $("#txtGestionTerceros_modal_Ventas").dxNumberBox({
            label: "Ventas",
            min: 0,
            value: response.Ventas,
            readOnly: true,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
        });

        $("#txtGestionTerceros_modal_Pagos").dxNumberBox({
            label: "Pagos",
            min: 0,
            value: response.Pagos,
            readOnly: true,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
        });

        $("#txtGestionTerceros_modal_Mayor").dxNumberBox({
            label: "Mayor",
            min: 0,
            value: response.DiasMoraMayor,
            readOnly: true,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
        });

        $("#txtGestionTerceros_modal_Promedio").dxNumberBox({
            label: "Promedio",
            min: 0,
            value: response.DiasMoraPromedio,
            readOnly: true,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
        });

        $("#txtGestionTerceros_modal_MesPromedio").dxNumberBox({
            min: 111,
            value: response.PagosPromedioMes,
            readOnly: true,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
        });

        $("#txtGestionTerceros_modal_AñoPromedio").dxNumberBox({
            min: 111,
            value: response.PagoPromedioAño,
            readOnly: true,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
        });

        $("#txtGestionTerceros_modal_GeneralPromedio").dxNumberBox({
            min: 111,
            value: response.PagoPromedioGeneral,
            readOnly: true,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
        });

        $("#txtGestionTerceros_modal_MesMayor").dxNumberBox({
            min: 111,
            value: response.PagosMayorMes,
            readOnly: true,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
        });

        $("#txtGestionTerceros_modal_AñoMayor").dxNumberBox({
            min: 111,
            value: response.PagoMayorAño,
            readOnly: true,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
        });

        $("#txtGestionTerceros_modal_GeneralMayor").dxNumberBox({
            min: 111,
            value: response.PagoMayorGeneral,
            readOnly: true,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
        });

        $("#txtGestionTerceros_modal_Total").dxNumberBox({
            label: "Total",
            min: 111,
            value: response.CupocreditoTotal1,
            readOnly: true,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
        });

        $("#txtGestionTerceros_modal_Disponible").dxNumberBox({
            label: "Disponible",
            min: 111,
            value: response.CupoCreditoDisponible,
            readOnly: true,
            format: {
                type: "fixedPoint",
                precision: ptro_gen_valor_decimales
            },
        });
        }).catch(function (error) {
            console.error("Error al consumir el servicio:", error);
        });

        }


    //Carga los Datos al array
    /// ************Cargar primer data grid  tab  Documentos 
    // cargar los datos de data en el ArrayStore

    $rootScope.cargarGestionTerceros = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                GestionTerceros_Storage = d;
                AlmacenGestionTerceros.push([{ type: "insert", data: GestionTerceros_Storage }]);
            });
        }
    }

    // vaciar cuando  abre este  el data grid sin infomacion 
    Maestro_GestionTerceros_Obtener("", 1)
    //  
    // mostrar datos en data grid de tab documentos   Primer grid
    function Maestro_GestionTerceros_Obtener(Tercero, Facturas) {
        $("#Grid_Documentos_Tercero").dxDataGrid({
            loadPanel: {
                enabled: false,
            },
        });

        GestionTerceros_Storage = [];
        AlmacenGestionTerceros = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: GestionTerceros_Storage,
            onPush: function (changes) {
                $("#Grid_Documentos_Tercero").dxDataGrid("instance").refresh();
            },
        });

        SrvGestionTerceros.ObtenerDocumentosTercero(Tercero, Facturas).then(function (response) {

            $rootScope.ConsultarDocumentosGTercero(response)
        });

    }

    $rootScope.ConsultarDocumentosGTercero = function (data) {
        //$('#wait').show();

        data = data.Datos ? data.Datos : [];
        GestionTerceros = data;
        $rootScope.cargarGestionTerceros(GestionTerceros);
        $("#Grid_Documentos_Tercero").dxDataGrid({
            dataSource: {
                store: AlmacenGestionTerceros,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            paging: {
                pageSize: 10,
            },
            pager: {
                visible: true,
                showPageSizeSelector: true,
                allowedPageSizes: [10, 25, 50]
            },
            remoteOperations: true,
            allowColumnReordering: true,
            rowAlternationEnabled: true,
            showBorders: true,
            width: '100%',
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            selection: {
                mode: "single"
            },
            focusedRowEnabled: true,
            columns: [
                {
                    caption: 'Transaccion',
                    dataField: 'IntTransaccion',
                },

              {
                  dataField: 'IntDocumento',
                  caption: 'Documento',
              },
              {
                  dataField: 'IntDocRef',
                  caption: 'Doc Ref',
              },
              {
                  dataField: 'DatFecha',
                  caption: 'Fecha',
                  dataType: "date",
                  format: "yyyy-MM-dd",
              },
              {
                  dataField: 'IntValor',
                  caption: 'Valor',
                  format: {
                      type: "fixedPoint",
                      precision: ptro_gen_valor_decimales
                  },
              },
              {
                  dataField: 'IntIva',
                  caption: 'IVA',
                  format: {
                      type: "fixedPoint",
                      precision: ptro_gen_valor_decimales
                  },
              },
              {
                  dataField: 'IntTotal',
                  caption: 'Total',
                  format: {
                      type: "fixedPoint",
                      precision: ptro_gen_valor_decimales
                  },
              },

            ],
            onContentReady(e) {

            },

            onSelectionChanged(selectedItems) {
                const data = selectedItems.selectedRowsData[0];
                if (data) {
                    Maestro_GestionTerceros_Obtener_Productos(data.IntTransaccion, data.IntDocumento)

                    Maestro_GestionTerceros_Obtener_Pagos(data.IntTransaccion, data.IntDocumento)

                    Maestro_GestionTerceros_Obtener_Gestion(data.IntTransaccion, data.IntDocumento)

                }
            }
        });
    }


    /// ************Cargar primer data grid  tab  Cartera
    // cargar los datos de data en el ArrayStore
    $rootScope.cargarCarteraTerceros = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                CarteraTerceros_Storage = d;
                AlmacenCarteraTerceros.push([{ type: "insert", data: CarteraTerceros_Storage }]);
            });
        }
    }

    // vaciar cuando  abre este  el data grid sin infomacion 
    Maestro_CarteraTerceros_Obtener("", "", "", 1, 1)

    // mostrar datos en data grid de tab cartera   Primer grid
    function Maestro_CarteraTerceros_Obtener(PTercero, PDependencia, PTransaccion, PAplicaA, Porigen) {
        $("#Grid_Cartera_Tercero").dxDataGrid({
            loadPanel: {
                enabled: false,
            },
        });

        CarteraTerceros_Storage = [];
        AlmacenCarteraTerceros = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: CarteraTerceros_Storage,
            onPush: function (changes) {
                $("#Grid_Cartera_Tercero").dxDataGrid("instance").refresh();
            },
        });

        $rootScope.cargarCarteraTerceros = function (data) {
            if (data != "") {
                data.forEach(function (d) {
                    CarteraTerceros_Storage = d;
                    AlmacenCarteraTerceros.push([{ type: "insert", data: CarteraTerceros_Storage }]);
                });
            }
        }

        var PTercero = Datos_GestionTerceros_Tercero;
        var PDependencia = 0;
        var PTransaccion = 0;
        var PAplicaA = 0;
        var Porigen = 1;

        SrvProcesosGeneralesERP.ConsultarCartera(PTercero, PDependencia, PTransaccion, PAplicaA, Porigen).then(function (response) {

            $rootScope.ConsultarCarteraGTercero(response)

        });

    }

    $rootScope.ConsultarCarteraGTercero = function (data) {
        //$('#wait').show();
        SrvEmpresas.ConsultarAutenticadaSinPermiso().then(function (response) {

            CalculaCartera = response.IntCalculaCartera
            CarteraTerceros = data;

            $rootScope.cargarCarteraTerceros(CarteraTerceros);

            //  validacion columnas de Cuota Tipo Grupo
            let CuotaVisble = false;
            let GrupoVisble = false;
            let TextoColCuota = "";
            let GrupoTexto = "";

            CuotaVisble = (CalculaCartera === 1) || (CalculaCartera === 2) || (CalculaCartera === 3);
            GrupoVisble = (CalculaCartera === 2);
            TextoColCuota = (CalculaCartera === 1) ? "Cuota" :
                    (CalculaCartera === 2) ? "Tipo" :
                    (CalculaCartera === 3) ? "Tipo" : "";

            GrupoTexto = (CalculaCartera === 2) ? "Grupo" : "";

            //  cargar primer data  grid  de cartera 
            $("#Grid_Cartera_Tercero").dxDataGrid({
                dataSource: {
                    store: AlmacenCarteraTerceros,
                    reshapeOnPush: true,
                    pushAggregationTimeout: 100,
                },

                paging: {
                    pageSize: 10,
                },
                pager: {
                    visible: true,
                    showPageSizeSelector: true,
                    allowedPageSizes: [10, 25, 50]
                },
                remoteOperations: true,
                allowColumnReordering: true,
                rowAlternationEnabled: true,
                showBorders: true,
                width: '100%',
                filterRow: {
                    visible: true,
                    applyFilter: "auto"
                },
                headerFilter: {
                    visible: true
                },
                selection: {
                    mode: "single"
                },
                focusedRowEnabled: true,
                columns: [
                    {
                        caption: 'Tr',
                        dataField: 'Tr',
                    },
                    {
                        caption: 'Des',
                        dataField: 'Des',
                    },
                    {
                        caption: 'Doc',
                        dataField: 'Doc',
                    },
                    {
                        caption: TextoColCuota,
                        dataField: 'Cuota',
                        visible: CuotaVisble,
                    },
                    {
                        caption: GrupoTexto,
                        dataField: 'Grupo',
                        visible: GrupoVisble,
                    },
                    {
                        caption: 'Tc',
                        dataField: 'Tc',
                    },
                    {
                        caption: 'Doc Ref',
                        dataField: 'DocRef',
                    },
                    {
                        caption: 'Referencia',
                        dataField: 'Referencia',
                    },
                    {
                        caption: 'Fecha',
                        dataField: 'Fecha',
                        dataType: "date",
                        format: "yyyy-MM-dd hh:mm",
                    },
                    {
                        caption: 'Edad',
                        dataField: 'Edad',
                    },
                    {
                        caption: 'Valor',
                        dataField: 'Valor',
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales
                        },
                    }
                ],

                onSelectionChanged(selectedItems) {
                    const data = selectedItems.selectedRowsData[0];
                    if (data) {

                        Maestro_GestionTerceros_Obtener_Gestion(data.Tr, data.Doc)
                        Maestro_GestionTerceros_Obtener_Productos(data.Tr, data.Doc)
                        Maestro_GestionTerceros_Obtener_Pagos(data.Tr, data.Doc)

                    }
                }
            });

        }, function (error) {

            console.error("Error al consultar IntCalculaCartera:", error);
        });
        //data = data.Datos ? data.Datos : [];

    }

    /// ************Cargar segundo data grid  tab  Productos 
    $rootScope.cargarGestionTercerosProductos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Gestion_Tercero_Productos_Storage = d;
                AlmacenGestion_Tercero_Productos.push([{ type: "insert", data: Gestion_Tercero_Productos_Storage }]);
            });
        }
    }

    Maestro_GestionTerceros_Obtener_Productos("", 0)
    /// mostrar datos en data grid de tab Productos segundo data grid 
    function Maestro_GestionTerceros_Obtener_Productos(codigo_transaccion, codigo_documento) {
        $("#Grid_GestionTercero_Productos").dxDataGrid({
            loadPanel: {
                enabled: false,
            },
        });

        Gestion_Tercero_Productos_Storage = [];

        AlmacenGestion_Tercero_Productos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: Gestion_Tercero_Productos_Storage,
            onPush: function (changes) {
                $("#Grid_GestionTercero_Productos").dxDataGrid("instance").refresh();
            },
        });

        SrvDocumentos.ObtenerDetalleDocumento(codigo_transaccion, codigo_documento).then(function (response) {

            $rootScope.Consulta_GestionTerceros_productos(response)
        });
    }

    $rootScope.Consulta_GestionTerceros_productos = function (data) {
        //$('#wait').show();

        //data = data.Datos ? data.Datos : [];

        GestionTercerosProductos = data;
        $rootScope.cargarGestionTercerosProductos(GestionTercerosProductos);

        $("#Grid_GestionTercero_Productos").dxDataGrid({

            dataSource: {
                store: AlmacenGestion_Tercero_Productos,

                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            paging: {
                pageSize: 10,

            },
            pager: {
                visible: true,
                showPageSizeSelector: true,
                allowedPageSizes: [10, 25, 50]
            },
            remoteOperations: true,
            allowColumnReordering: true,
            rowAlternationEnabled: true,
            showBorders: true,
            width: '100%',
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            selection: {
                mode: "single"
            },
            focusedRowEnabled: true,
            columns: [
                 {
                     dataField: 'StrProducto',
                     caption: 'Producto',
                 },
                 {
                     caption: 'Descripción ',
                     dataField: 'StrDescripcion',
                 },
                  {
                      dataField: 'IntCantidadDoc',
                      caption: 'Cantidad',
                      format: {
                          type: 'fixedPoint',
                          precision: ptro_gen_valor_decimales_d
                      }
                  },

                    {
                        dataField: 'IntValorUnitario',
                        caption: 'Valor',
                        format: {
                            type: 'fixedPoint',
                            precision: ptro_gen_valor_decimales_d
                        }
                    },
                {
                    caption: 'Costo',
                    cellTemplate: function (container, options) {
                        if (!options.row.isNewRow) {

                            let consecutivoProducto = (options.data.IntValorCosto / (options.data.IntCantidadDoc + 0.000001));
                            let valorFormateado = DevExpress.localization.formatNumber(consecutivoProducto, {
                                type: 'fixedPoint',
                                precision: ptro_gen_valor_decimales_d
                            });
                            $('<span>' + valorFormateado + '</span>').appendTo(container);
                        }
                    }
                }


            ]

        })

    }


    ///************ Cargar segundo data grid  tab  Pagos 
    $rootScope.cargarGestionTercerosPagos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Gestion_Tercero_Pagos_Storage = d;
                AlmacenGestion_Tercero_Pagos.push([{ type: "insert", data: Gestion_Tercero_Pagos_Storage }]);
            });
        }
    }

    Maestro_GestionTerceros_Obtener_Pagos("", 0)
    function Maestro_GestionTerceros_Obtener_Pagos(codigo_transaccion, codigo_documento) {
        // Desactivar el panel de carga para el grid
        $("#Grid_GestionTercero_Pagos").dxDataGrid({
            loadPanel: {
                enabled: false,
            },
        });

        // Limpiar el array de datos almacenados
        Gestion_Tercero_Pagos_Storage = [];

        // Asegúrate de inicializar correctamente AlmacenGestion_Tercero_Pagos
        AlmacenGestion_Tercero_Pagos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: Gestion_Tercero_Pagos_Storage,
            onPush: function (changes) {
                // Refrescar el grid después de insertar los datos
                $("#Grid_GestionTercero_Pagos").dxDataGrid("instance").refresh();
            },
        });

        // Llamada a la función para consultar pagos
        SrvGestionTerceros.ConsultarPagosGestionTerceros(codigo_transaccion, codigo_documento).then(function (response) {

            // Llamar a la función para procesar la respuesta
            $rootScope.Consulta_GestionTerceros_Pagos(response);
        }).catch(function (error) {
            console.error("Error al consultar pagos:", error);
        });
    }

    $rootScope.Consulta_GestionTerceros_Pagos = function (data) {

        GestionTercerosPagos = data.Datos;

        $rootScope.cargarGestionTercerosPagos(GestionTercerosPagos)
        $("#Grid_GestionTercero_Pagos").dxDataGrid({
            dataSource: {
                store: AlmacenGestion_Tercero_Pagos,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            paging: {
                pageSize: 10,
            },
            pager: {
                visible: true,
                showPageSizeSelector: true,
                allowedPageSizes: [10, 25, 50]
            },
            remoteOperations: true,
            allowColumnReordering: true,
            rowAlternationEnabled: true,
            showBorders: true,
            width: '100%',
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            selection: {
                mode: "single"
            },
            focusedRowEnabled: true,
            columns: [
                 //{
                 //    caption: 'Transacción',
                 //    dataField: 'IntTipoRecibo',
                 //},
                 {
                     caption: 'Transacción ',
                     dataField: 'IntTipoRecibo',
                     lookup: {
                         dataSource: DevExpress.data.AspNet.createStore({
                             key: 'IntIdTransaccion',
                             loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Transacciones/ObtenerLista',
                             onBeforeSend(method, ajaxOptions) {
                                 ajaxOptions.headers = {
                                     'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                 };
                             },
                         }),
                         valueExpr: 'IntIdTransaccion',
                         displayExpr: function (item) {
                             if (!item) {
                                 return '';
                             }

                             return `${item.IntIdTransaccion} - ${item.StrDescripcion}`;
                         },
                     }

                 },
                 {
                     caption: 'Documento',
                     dataField: 'IntRecibo',

                 },
                 {
                     caption: 'Fecha ',
                     dataField: 'DatFecha',
                     dataType: "date",
                     format: "yyyy-MM-dd",

                 },
                  {
                      caption: 'Concepto ',
                      dataField: 'StrConcepto',

                  },
                   {
                       caption: 'Valor ',
                       dataField: 'IntPago',
                       format: {
                           type: 'fixedPoint',
                           precision: ptro_gen_valor_decimales_d
                       }

                   },

            ]
        })
    };


    ///************  consultar Cargar segundo data grid  tab  Gestion 
    $rootScope.ConsultarDocumentosGestion = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Gestion_Tercero_Gestion_Storage = d;
                AlmacenGestion_Tercero_Gestion.push([{ type: "insert", data: Gestion_Tercero_Gestion_Storage }]);
            });
        }
    }

    Maestro_GestionTerceros_Obtener_Gestion("", 0)
    // modal de Gestion
    function Maestro_GestionTerceros_Obtener_Gestion(codigo_transaccion, codigo_documento) {
        // Desactivar el panel de carga para el grid
        $("#Grid_GestionTercero_Gestion").dxDataGrid({
            loadPanel: {
                enabled: false,
            },
        });

        // Limpiar el array de datos almacenados
        Gestion_Tercero_Gestion_Storage = [];

        // Inicializar correctamente AlmacenGestion_Tercero_Gestion
        AlmacenGestion_Tercero_Gestion = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: Gestion_Tercero_Gestion_Storage,
            onPush: function (changes) {
                $("#Grid_GestionTercero_Gestion").dxDataGrid("instance").refresh();
            },
        });


        // Llamada a la función para consultar la gestión
        SrvGestionTerceros.ConsultarDocumentosGestion(codigo_transaccion, codigo_documento).then(function (response) {
            // Llamar a la función para procesar la respuesta
            $rootScope.Consulta_GestionTerceros_Gestion(response);

        }).catch(function (error) {

        });

        $rootScope.Consulta_GestionTerceros_Gestion = function (data) {
            GestiontercerosGestion = data.Datos;

            $rootScope.ConsultarDocumentosGestion(GestiontercerosGestion);
        }

        $("#Grid_GestionTercero_Gestion").dxDataGrid({
            dataSource: {
                store: AlmacenGestion_Tercero_Gestion,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            paging: {
                pageSize: 10,
            },
            pager: {
                visible: true,
                showPageSizeSelector: true,
                allowedPageSizes: [10, 25, 50]
            },
            remoteOperations: true,
            allowColumnReordering: true,
            rowAlternationEnabled: true,
            showBorders: true,
            width: '100%',
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            selection: {
                mode: "single"
            },
            focusedRowEnabled: true,
            editing: {
                mode: "row",
                startEditAction: 'dblClick',
                allowUpdating: (codigo_transaccion == "") ? false : true,
                allowAdding: (codigo_transaccion == "") ? false : true,
                allowDeleting: (codigo_transaccion == "") ? false : true,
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

            // Actualizar Documeto Gestion 
            onRowUpdated: function (e) {
                var datos = e.data;

                var ObjDocumentoGestion = {
                    StrDetalle: datos.StrDetalle,
                    IntTransaccion: datos.IntTransaccion,
                    IntDocumento: datos.IntDocumento,
                    IdSeguridad: datos.IdSeguridad
                };

                SrvGestionTerceros.ActualizarDocumentosGestione(ObjDocumentoGestion).then(function (response) {
                    DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);
                })
            },

            // Insertar Documeto Gestion 
            onRowInserted: function (e) {
                var datos = e.data;
                var ObjDocumentoGestion = ({
                    IntTransaccion: codigo_transaccion,
                    IntDocumento: codigo_documento,
                    StrDetalle: datos.StrDetalle,
                    IntCodigoCita: datos.IntCodigoCita,
                });

                SrvGestionTerceros.InsertarDocumentoGestion(ObjDocumentoGestion).then(function (response) {
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                })


            },

            // Eliminar Documeto Gestion 
            onRowRemoved: function (e) {
                var datos = e.data;
                SrvGestionTerceros.EliminarDocumentoGestion(datos.IdSeguridad).then(function (response) {
                    DevExpress.ui.notify("Registro Eliminado con éxito", 'success', 3000);

                })
            },
            columns: [
                {
                    dataField: 'DatFecha',
                    caption: 'Fecha',
                    dataType: "date",
                    format: "yyyy-MM-dd",
                    allowEditing: false,
                },
                {
                    dataField: 'StrUsuario',
                    caption: 'Usuario',
                    allowEditing: false,
                },

                {
                    dataField: 'StrDetalle',
                    caption: 'Detalle',
                    dataType: 'string',
                    allowEditing: true,
                }, {
                    // Button abrir modal  citas 
                    type: "buttons",
                    buttons: [
                        "edit",
                        "delete",
                        {
                            hint: "Agenda",
                            icon: "fa fa-calendar-plus",
                            onClick: function (e) {
                                abrirModal('modal_GestionTercero_Cita');
                                AbrirFormNew(e.row.data)

                                Datos_GestionTerceros_HoraINew = new Date();
                                Datos_GestionTerceros_HoraFNew = new Date();
                                // sumar 30 minutos a  hora final de cita
                                Datos_GestionTerceros_HoraFNew.setMinutes(Datos_GestionTerceros_HoraFNew.getMinutes() + 30);
                                // Actualizar hora inicial de la  interfaz de agenda (modal)
                                $('#txtCitas_Gestion_Terceros_HoraI').dxDateBox("instance").option("value", Datos_GestionTerceros_HoraINew);
                                $('#txtCitas_Gestion_Terceros_HoraF').dxDateBox("instance").option("value", Datos_GestionTerceros_HoraFNew);

                            }
                        }
                    ]
                }

            ],

            onInitNewRow: function (e) {
                var Usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"))

                e.data = {
                    DatFecha: new Date(),
                    StrUsuario: Usuario[0].StrIdUsuario

                }
            }

        });

        //************************************************************************
        /// Modal Citas  Citas Gestion tercero  


        function limpiarNewForm() {

            //$("#txtCitas_Gestion_Terceros_CargarTercero").dxValidator("instance").reset();
            $('#txtCitas_Gestion_Terceros_CargarTercero').dxLookup({}).dxValidator({ validationRules: [] });

            $('#txtCitas_Gestion_Terceros_Dependencia').dxDropDownBox({}).dxValidator({ validationRules: [] });
            $('#txtCitas_Gestion_Terceros_Oportunidad').dxLookup({}).dxValidator({ validationRules: [] });
            $('#txtCitas_Gestion_Terceros_Actividad').dxLookup({}).dxValidator({ validationRules: [] });
            $('#txtCitas_Gestion_Terceros_Parametro3Crm').dxLookup({}).dxValidator({ validationRules: [] });
            $('#txtCitas_Gestion_Terceros_FechaI').dxDateBox({}).dxValidator({ validationRules: [] });
            $('#txtCitas_Gestion_Terceros_FechaF').dxDateBox({}).dxValidator({ validationRules: [] });
            $('#txtCitas_ClasificarNew').dxLookup({}).dxValidator({ validationRules: [] });
            $('#txtCitas_EstadoNew').dxLookup({}).dxValidator({ validationRules: [] });
            $('#txtCitas_RecursoNew').dxLookup({}).dxValidator({ validationRules: [] });
            $('#txtCitas_Gestion_Terceros_HoraI').dxDateBox({}).dxValidator({ validationRules: [] });
            $('#txtCitas_Gestion_Terceros_HoraF').dxDateBox({}).dxValidator({ validationRules: [] });
            $('#txtCitas_Gestion_Terceros_Observaciones').dxTextArea({}).dxValidator({ validationRules: [] });

        }

        function AbrirFormNew(data) {

            Datos_GestionTerceros_RecursoNew = data.StrUsuario;

            hora_inicio = obtenerHora(data.DatInicio, false);
            hora_fin = obtenerHora(data.DatFinal, false);


            $("#BtnGestionterceroCerrarCita").dxButton({
                icon: "close",
                type: "normal",
                onClick: function (resp) {
                    cerrarModal('modal_GestionTercero_Cita');
                }
            });

            // Botón Guardar
            $("#BtnGuardarCitas_Gestion_Terceros").dxButton({
                icon: "save",
                text: "Guardar",
                type: "success",
                validationGroup: ValidarCitasNew,
                onClick: function (e) {
                    // Verificar si el tercero está seleccionado
                    if (!Datos_GestionTerceros_TerceroNew) {
                        var lookupInstance = $("#txtCitas_Gestion_Terceros_CargarTercero")
                            .dxLookup({})
                            .dxValidator({
                                validationGroup: ValidarCitasNew,
                                validationRules: [{
                                    type: "required",
                                    message: 'Tercero es requerido(a).'
                                }]
                            })
                            .dxValidator("instance");

                        // Validar y detener la ejecución si no es válido
                        var validationResult = lookupInstance.validate();
                        if (!validationResult.isValid) {
                            return;
                        }
                    }

                    // Validar el grupo completo
                    var result = e.validationGroup.validate();
                    if (result.isValid) {
                        // Guardar datos si la validación es exitosa
                        GuardarCita(true, "");
                        cerrarModal('modal_GestionTercero_Cita');
                    }
                }
            });

            // Botón Cancelar
            $(".BtnCancelarCitas").dxButton({
                icon: "close",
                text: "Cancelar",
                type: "normal",
                onClick: function (e) {
                    limpiarNewForm();
                    cerrarModal('modal_GestionTercero_Cita');
                }
            });

            ////  Declarar Valores_Defecto
            var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));
            const usuario_actual = JSON.parse(sessionStorage.getItem("DatosUsuario"));

            if (Valores_Defecto.StrCrmParametro3 != "" && Valores_Defecto.StrCrmParametro3 != null) {
                $('#label_tooltip_param3crm').text(Valores_Defecto.StrCrmParametro3 + ":")
            } else {
                $('#label_tooltip_param3crm').text("Parámetro 3:")
            }
            ///// validar citas
            var ValidarCitasNew = "ValidarCitasNew";

            $("#Validar_Citas_New").dxValidationSummary(
            {
                validationGroup: ValidarCitasNew
            });


            //Tercero
            CargarListaLookupC("api/Terceros/Obtener", "txtCitas_Gestion_Terceros_CargarTercero", "Terceros", "StrIdTercero", "StrNombre", codpermiso_Citas);
            $("#txtCitas_Gestion_Terceros_CargarTercero").dxLookup({
                label: "Tercero",
                value: null,
                placeholder: "",
                tabIndex: codpermiso_Citas + 20,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                onClosed: function (re) {
                    var index = Number($("#txtCitas_Gestion_Terceros_CargarTercero").dxLookup("instance").option().tabIndex);
                    envia_foco_al_siguiente_campo(index)
                },
                onValueChanged: function (res) {
                    // Obtener valor campo
                    Datos_GestionTerceros_TerceroNew = res.value;

                    // Validar si el campo está vacío
                    if (Datos_GestionTerceros_TerceroNew == undefined || Datos_GestionTerceros_TerceroNew == '') {
                        // Agregar validación
                        $("#txtCitas_Gestion_Terceros_CargarTercero").dxLookup({}).dxValidator({
                            validationGroup: ValidarCitasNew,
                            validationRules: [{
                                type: "required",
                                message: 'Tercero es requerido(a).'
                            }]
                        });

                        var lookupInstance = $("#txtCitas_Gestion_Terceros_CargarTercero").dxValidator("instance");
                        lookupInstance.validate();

                        $("#txtCitas_Gestion_Terceros_Dependencia").dxDropDownBox({
                            valueExpr: "IntIdVinculado",
                            displayExpr: "StrNombre",
                            placeholder: "",
                            showClearButton: true,
                            deferRendering: false,
                            dataSource: "",
                            contentTemplate: function (e) {
                                $dataGrid = $("<div>").dxDataGrid({
                                    dataSource: e.component.option("dataSource"),
                                    allowColumnResizing: true,
                                    columns:
                                        [
                                            {
                                                caption: "Codigo",
                                                dataField: "IntIdVinculado",
                                            },
                                            {
                                                caption: "Descripción",
                                                dataField: "StrNombre",

                                            },
                                            {
                                                caption: "Dirección",
                                                dataField: "StrDireccion",

                                            },
                                            {
                                                caption: "Ciudad",
                                                dataField: "StrZona",
                                            },
                                            {
                                                caption: "Bodega",
                                                dataField: "StrBodega",
                                            }
                                        ],
                                    hoverStateEnabled: true,
                                    paging: { enabled: true, pageSize: 10 },
                                    filterRow: { visible: true },
                                    scrolling: { mode: 'virtual' },
                                    selection: { mode: 'single' },
                                    height: '100%',
                                    showBorders: true,
                                });

                                return $dataGrid;
                            }
                        });


                    } else {
                        imagen_de_carga = false;
                        SrvVinculados.ObtenerPorTercero(Datos_GestionTerceros_TerceroNew).then(function (data) {
                            imagen_de_carga = true;

                            var DependenciasTercero = function () {
                                return new DevExpress.data.CustomStore({
                                    loadMode: "raw",
                                    key: "IntIdVinculado",
                                    load: function () {
                                        return JSON.parse(JSON.stringify(data.Datos));
                                    }
                                });
                            };

                            $("#txtCitas_Gestion_Terceros_Dependencia").dxDropDownBox({
                                value: '0',
                                valueExpr: "IntIdVinculado",
                                displayExpr: "StrNombre",
                                placeholder: "",
                                showClearButton: false,
                                deferRendering: false,
                                dataSource: DependenciasTercero(),
                                contentTemplate: function (e) {
                                    var value = e.component.option("value");
                                    $dataGrid = $("<div>").dxDataGrid({
                                        dataSource: e.component.option("dataSource"),
                                        allowColumnResizing: true,
                                        columns:
                                            [
                                                {
                                                    caption: "Codigo",
                                                    dataField: "IntIdVinculado",
                                                },
                                                {
                                                    caption: "Descripción",
                                                    dataField: "StrNombre",

                                                },
                                                {
                                                    caption: "Dirección",
                                                    dataField: "StrDireccion",

                                                },
                                                {
                                                    caption: "Ciudad",
                                                    dataField: "StrZona",
                                                    lookup: {
                                                        dataSource: DevExpress.data.AspNet.createStore({
                                                            key: 'StrIdCiudad',
                                                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Ciudades/ConsultarNew`,
                                                            onBeforeSend(method, ajaxOptions) {
                                                                ajaxOptions.headers = {
                                                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                                                };
                                                            },
                                                        }),
                                                        valueExpr: 'StrIdCiudad',
                                                        displayExpr: 'StrDescripcion',
                                                    }
                                                },
                                                {
                                                    caption: "Bodega",
                                                    dataField: "StrBodega",
                                                    lookup: {
                                                        dataSource: DevExpress.data.AspNet.createStore({
                                                            key: 'IntIdBodega',
                                                            loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Bodegas/ObtenerLista`,
                                                            onBeforeSend(method, ajaxOptions) {
                                                                ajaxOptions.headers = {
                                                                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                                                };
                                                            },
                                                        }),
                                                        valueExpr: 'IntIdBodega',
                                                        displayExpr: 'StrBodega',
                                                    }
                                                }
                                            ],
                                        hoverStateEnabled: false,
                                        paging: { enabled: true, pageSize: 10 },
                                        filterRow: { visible: true },
                                        scrolling: { mode: 'virtual' },
                                        selection: { mode: 'single' },
                                        selectedRowKeys: [value],
                                        height: '100%',
                                        showBorders: true,
                                        onSelectionChanged(selectedItems) {

                                            const keys = selectedItems.selectedRowKeys;
                                            const hasSelection = keys.length;

                                            e.component.option('value', hasSelection ? keys[0] : null);
                                            e.component.close();
                                        },
                                    });

                                    dataGrid = $dataGrid.dxDataGrid('instance');

                                    e.component.on('valueChanged', function (args) {
                                        dataGrid.selectRows(args.value, false);
                                        e.component.close();
                                        Datos_GestionTerceros_DependenciaNew = args.value;
                                        console.log("cambio", args.value)
                                    });

                                    return $dataGrid;
                                }
                            });
                        });
                    }
                },
            }).dxValidator({
                validationGroup: ValidarCitasNew
            });

            //Dependencia
            $("#txtCitas_Gestion_Terceros_Dependencia").dxDropDownBox({
                label: "Dependencia",
                dropDownOptions: { width: 500 },
                tabIndex: codpermiso_Citas + 21,
                valueExpr: "IntIdVinculado",
                displayExpr: "StrNombre",
                placeholder: "",
                showClearButton: true,
                deferRendering: false,
                dataSource: "",
                onClosed: function (re) {
                    var index = Number($("#txtCitas_Gestion_Terceros_Dependencia").dxDropDownBox("instance").option().tabIndex);
                    envia_foco_al_siguiente_campo(index)
                },
                contentTemplate: function (e) {
                    $dataGrid = $("<div>").dxDataGrid({
                        dataSource: e.component.option("dataSource"),
                        allowColumnResizing: true,
                        columns:
                            [
                                {
                                    caption: "Codigo",
                                    dataField: "IntIdVinculado",
                                },
                                {
                                    caption: "Descripción",
                                    dataField: "StrNombre",

                                },
                                {
                                    caption: "Dirección",
                                    dataField: "StrDireccion",

                                },
                                {
                                    caption: "Ciudad",
                                    dataField: "StrZona",

                                },
                                {
                                    caption: "Bodega",
                                    dataField: "StrBodega",
                                }
                            ],
                        hoverStateEnabled: true,
                        paging: { enabled: true, pageSize: 10 },
                        filterRow: { visible: true },
                        scrolling: { mode: 'virtual' },
                        selection: { mode: 'single' },
                        height: '100%',
                        showBorders: true,
                    });

                    return $dataGrid;
                }
            });


            //Oportunidad
            CargarListaLookupC("api/Oportunidades/ConsultarNew?valida_permiso=false", "txtCitas_Gestion_Terceros_Oportunidad", "Oportunidades", "IdOportunidad", "Nombre", codpermiso_Citas);
            $("#txtCitas_Gestion_Terceros_Oportunidad").dxLookup({
                label: "Oportunidad",
                value: '0',
                placeholder: "",
                tabIndex: codpermiso_Citas + 22,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                onClosed: function (re) {
                    var index = Number($("#txtCitas_Gestion_Terceros_Oportunidad").dxLookup("instance").option().tabIndex);
                    envia_foco_al_siguiente_campo(index)
                },
                onValueChanged: function (data) {
                    // Obtener valor campo
                    Datos_GestionTerceros_OportunidadNew = data.value;

                    // Validar si el campo está vacío
                    if (Datos_GestionTerceros_OportunidadNew == undefined || Datos_GestionTerceros_OportunidadNew == '') {
                        // Agregar validación
                        $("#txtCitas_Gestion_Terceros_Oportunidad").dxLookup({}).dxValidator({
                            validationGroup: ValidarCitasNew,
                            validationRules: [{
                                type: "required",
                                message: 'Oportunidad es requerido(a).'
                            }]
                        });

                        var lookupInstance = $("#txtCitas_Gestion_Terceros_Oportunidad").dxValidator("instance");
                        lookupInstance.validate();
                    }
                },
            }).dxValidator({
                validationGroup: ValidarCitasNew
            });

            //Actividad
            CargarListaLookupC("api/Actividades/ConsultarNew?valida_permiso=false", "txtCitas_Gestion_Terceros_Actividad", "Actividades", "StrIdActividad", "StrDescripcion", codpermiso_Citas);
            $("#txtCitas_Gestion_Terceros_Actividad").dxLookup({
                label: "Actividad",
                value: '0',
                placeholder: "",
                tabIndex: codpermiso_Citas + 23,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                onClosed: function (re) {
                    var index = Number($("#txtCitas_Gestion_Terceros_Actividad").dxLookup("instance").option().tabIndex);
                    envia_foco_al_siguiente_campo(index)
                },
                onValueChanged: function (data) {
                    // Obtener valor campo
                    Datos_GestionTerceros_ActividadNew = data.value;

                    // Validar si el campo está vacío
                    if (Datos_GestionTerceros_ActividadNew == undefined || Datos_GestionTerceros_ActividadNew == '') {
                        // Agregar validación
                        $("#txtCitas_Gestion_Terceros_Actividad").dxLookup({}).dxValidator({
                            validationGroup: ValidarCitasNew,
                            validationRules: [{
                                type: "required",
                                message: 'Actividad es requerido(a).'
                            }]
                        });

                        var lookupInstance = $("#txtCitas_Gestion_Terceros_Actividad").dxValidator("instance");
                        lookupInstance.validate();
                    }
                },
            }).dxValidator({
                validationGroup: ValidarCitasNew
            });

            //CRM Parametro 3
            CargarListaLookupC("api/CrmParametro3/ConsultarNew?valida_permiso=false", "txtCitas_Gestion_Terceros_Parametro3Crm", "Parametro 3 Crm", "StrIdParametro", "StrDescripcion", codpermiso_Citas);
            $("#txtCitas_Gestion_Terceros_Parametro3Crm").dxLookup({
                label: (Valores_Defecto.StrCrmParametro3 == "" || Valores_Defecto.StrCrmParametro3 == null) ? "Parámetro 3" : Valores_Defecto.StrCrmParametro3,
                value: '0',
                placeholder: "",
                tabIndex: codpermiso_Citas + 24,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                onClosed: function (re) {
                    var index = Number($("#txtCitas_Gestion_Terceros_Parametro3Crm").dxLookup("instance").option().tabIndex);
                    envia_foco_al_siguiente_campo(index)
                },
                onValueChanged: function (data) {
                    // Obtener valor campo
                    Datos_GestionTerceros_Parametro3CrmNew = data.value;

                    // Validar si el campo está vacío
                    if (Datos_GestionTerceros_Parametro3CrmNew == undefined || Datos_GestionTerceros_Parametro3CrmNew == '') {
                        // Agregar validación
                        $("#txtCitas_Gestion_Terceros_Parametro3Crm").dxLookup({}).dxValidator({
                            validationGroup: ValidarCitasNew,
                            validationRules: [{
                                type: "required",
                                message: 'Parametro 3 CRM es requerido(a).'
                            }]
                        });

                        var lookupInstance = $("#txtCitas_Gestion_Terceros_Parametro3Crm").dxValidator("instance");
                        lookupInstance.validate();
                    }
                },
            }).dxValidator({
                validationGroup: ValidarCitasNew
            });

            //Fecha Inicial
            $('#txtCitas_Gestion_Terceros_FechaI').dxDateBox({
                label: "Fecha Inicio",
                tabIndex: codpermiso_Citas + 25,
                value: Datos_GestionTerceros_FechaINew,
                type: "date",
                displayFormat: "yyyy-MM-dd",
                onClosed: function (re) {
                    var index = Number($("#txtCitas_Gestion_Terceros_FechaI").dxDateBox("instance").option().tabIndex);
                    envia_foco_al_siguiente_campo(index)
                },
                onValueChanged: function (data) {

                    // Obtener valor campo
                    Datos_GestionTerceros_FechaINew = data.value;

                    // Validar si el campo está vacío
                    if (Datos_GestionTerceros_FechaINew == null || Datos_GestionTerceros_FechaINew == '') {
                        // Agregar validación
                        $("#txtCitas_Gestion_Terceros_FechaI").dxDateBox({}).dxValidator({
                            validationGroup: ValidarCitasNew,
                            validationRules: [{
                                type: "required",
                                message: 'Fecha Inicio es requerido(a).'
                            }]
                        });

                        var lookupInstance = $("#txtCitas_Gestion_Terceros_FechaI").dxValidator("instance");
                        lookupInstance.validate();
                    }
                },
            }).dxValidator({
                validationGroup: ValidarCitasNew
            });

            //Fecha Final
            $('#txtCitas_Gestion_Terceros_FechaF').dxDateBox({
                label: "Fecha Fin",
                tabIndex: codpermiso_Citas + 26,
                value: Datos_GestionTerceros_FechaFNew,
                type: "date",
                displayFormat: "yyyy-MM-dd",
                onClosed: function (re) {
                    var index = Number($("#txtCitas_Gestion_Terceros_FechaF").dxDateBox("instance").option().tabIndex);
                    envia_foco_al_siguiente_campo(index)
                },
                onValueChanged: function (data) {

                    // Obtener valor campo
                    Datos_GestionTerceros_FechaFNew = data.value;

                    // Validar si el campo está vacío
                    if (Datos_GestionTerceros_FechaFNew == null || Datos_GestionTerceros_FechaFNew == '') {
                        // Agregar validación
                        $("#txtCitas_Gestion_Terceros_FechaF").dxDateBox({}).dxValidator({
                            validationGroup: ValidarCitasNew,
                            validationRules: [{
                                type: "required",
                                message: 'Fecha Fin es requerido(a).'
                            }]
                        });

                        var lookupInstance = $("#txtCitas_Gestion_Terceros_FechaF").dxValidator("instance");
                        lookupInstance.validate();
                    }
                },
            }).dxValidator({
                validationGroup: ValidarCitasNew
            });

            //Todo el día
            $("#txtCitas_Gestion_Terceros_AllDay").dxCheckBox({
                value: (hora_inicio == "00:00" && hora_fin == "00:00") ? true : false,
                tabIndex: codpermiso_Citas + 30,
                text: 'Todo el día',
                onKeyDown: function (data) {
                    if (data.key == "Enter") {
                        var index = Number($("#txtCitas_Gestion_Terceros_AllDay").dxCheckBox("instance").option().tabIndex);
                        envia_foco_al_siguiente_campo(index)
                    }
                },
                onValueChanged: function (e) {
                    Datos_GestionTerceros_AllDayNew = e.value;

                    var index = Number($("#txtCitas_Gestion_Terceros_AllDay").dxCheckBox("instance").option().tabIndex);
                    envia_foco_al_siguiente_campo(index)

                    if (e.value) {
                        $("#New_HoraI").hide();
                        $("#New_HoraF").hide();

                        //Hora Inicio
                        $('#txtCitas_Gestion_Terceros_HoraI').dxDateBox({
                            visible: false,
                            type: "time",
                        });

                        //Hora Final
                        $('#txtCitas_Gestion_Terceros_HoraF').dxDateBox({
                            visible: false,
                            type: "time",
                        });

                        //Fecha Final
                        $('#txtCitas_Gestion_Terceros_FechaF').dxDateBox({
                            value: new Date(Datos_GestionTerceros_FechaFNew).setDate(new Date(Datos_GestionTerceros_FechaFNew).getDate() + 1),
                            type: "date",
                        });

                    } else {
                        $("#New_HoraI").show();
                        $("#New_HoraF").show();

                        //Hora Inicio
                        $('#txtCitas_Gestion_Terceros_HoraI').dxDateBox({
                            visible: true,
                            value: Datos_GestionTerceros_HoraINew,
                            type: "time",
                            displayFormat: "HH:mm a",
                        });

                        //Hora Final
                        $('#txtCitas_Gestion_Terceros_HoraF').dxDateBox({
                            visible: true,
                            value: Datos_GestionTerceros_HoraFNew,
                            type: "time",
                            displayFormat: "HH:mm a",
                        });

                        //Fecha Final
                        $('#txtCitas_Gestion_Terceros_FechaF').dxDateBox({
                            value: Datos_GestionTerceros_FechaINew,
                            type: "date",
                        });
                    }
                }
            });

        }

        //Recordar
        $("#txtCitas_Gestion_Terceros_Recordar").dxCheckBox({
            value: false,
            tabIndex: codpermiso_Citas + 31,
            text: 'Recordar',
            onKeyDown: function (data) {
                if (data.key == "Enter") {
                    if (Datos_GestionTerceros_AllDayNew) {
                        var index = Number(codpermiso_Citas + 33);
                        envia_foco_al_siguiente_campo(index)
                    } else {
                        var index = Number($("#txtCitas_Gestion_Terceros_Recordar").dxCheckBox("instance").option().tabIndex);
                        envia_foco_al_siguiente_campo(index)
                    }
                }
            },
            onValueChanged: function (e) {
                Datos_GestionTerceros_RecordarNew = e.value;

                if (Datos_GestionTerceros_AllDayNew) {
                    var index = Number(codpermiso_Citas + 33);
                    envia_foco_al_siguiente_campo(index)
                } else {
                    var index = Number($("#txtCitas_Gestion_Terceros_Recordar").dxCheckBox("instance").option().tabIndex);
                    envia_foco_al_siguiente_campo(index)
                }

            }
        });

        //Hora inicial
        $('#txtCitas_Gestion_Terceros_HoraI').dxDateBox({
            label: "Hora Inicio",
            tabIndex: 1,
            value: Datos_GestionTerceros_HoraINew,
            interval: 15,
            type: 'time',
            displayFormat: "HH:mm a",
            onClosed: function (re) {
                var index = Number($("#txtCitas_Gestion_Terceros_HoraI").dxDateBox("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index)
            },
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_GestionTerceros_HoraINew = e.value;

                // Validar si el campo está vacío
                if (Datos_GestionTerceros_HoraINew == undefined || Datos_GestionTerceros_HoraINew == '') {
                    // Agregar validación
                    $("#txtCitas_Gestion_Terceros_HoraI").dxDateBox({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Hora Inicial es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_Gestion_Terceros_HoraI").dxValidator("instance");
                    lookupInstance.validate();
                }
            }
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Hora Final
        $('#txtCitas_Gestion_Terceros_HoraF').dxDateBox({
            label: "Hora Fin",
            tabIndex: 1,
            // sumamos media  hora 
            value: Datos_GestionTerceros_HoraFNew,
            interval: 15,
            type: "time",
            displayFormat: "HH:mm a",
            onClosed: function (re) {
                var index = Number($("#txtCitas_Gestion_Terceros_HoraF").dxDateBox("instance").option().tabIndex);
                envia_foco_al_siguiente_campo(index);
            },
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_GestionTerceros_HoraFNew = e.value;

                // Validar si el campo está vacío
                if (Datos_GestionTerceros_HoraFNew == undefined || Datos_GestionTerceros_HoraFNew == '') {
                    // Agregar validación
                    $("#txtCitas_Gestion_Terceros_HoraF").dxDateBox({}).dxValidator({
                        validationGroup: ValidarCitasNew,
                        validationRules: [{
                            type: "required",
                            message: 'Hora Final es requerido(a).'
                        }]
                    });

                    var lookupInstance = $("#txtCitas_Gestion_Terceros_HoraF").dxValidator("instance");
                    lookupInstance.validate();
                }
            }
        }).dxValidator({
            validationGroup: ValidarCitasNew
        });

        //Observaciones
        $('#txtCitas_Gestion_Terceros_Observaciones').dxTextArea({
            label: "Observaciones",
            tabIndex: (hora_inicio == "00:00" && hora_fin == "00:00") ? (codpermiso_Citas + 32) : (codpermiso_Citas + 34),
            value: '',
            height: 80,
            onValueChanged: function (e) {
                // Obtener valor campo
                Datos_GestionTerceros_ObservacionesNew = e.value;
            },
            onFocusIn: function (e) {
                $("#txtCitas_Gestion_Terceros_Observaciones").dxTextArea({ tabIndex: null });
            },
            onFocusOut: function (e) {
                $("#txtCitas_Gestion_Terceros_Observaciones").dxTextArea({ tabIndex: (hora_inicio == "00:00" && hora_fin == "00:00") ? (codpermiso_Citas + 32) : (codpermiso_Citas + 34) });
            }
        });

        function GuardarCita(nuevo, IdCita) {

            if (nuevo) {

                Datos_GestionTerceros_FechaINew = new Date(Datos_GestionTerceros_FechaINew);
                Datos_GestionTerceros_FechaFNew = new Date(Datos_GestionTerceros_FechaFNew);
                Datos_GestionTerceros_HoraINew = new Date(Datos_GestionTerceros_HoraINew);
                Datos_GestionTerceros_HoraFNew = new Date(Datos_GestionTerceros_HoraFNew);

                var ObjNewCita = ({
                    StrTercero: Datos_GestionTerceros_TerceroNew,
                    StrVinculado: Datos_GestionTerceros_DependenciaNew,
                    Oportunidad: Datos_GestionTerceros_OportunidadNew,
                    StrActividad: Datos_GestionTerceros_ActividadNew,
                    StrParametro1: Datos_GestionTerceros_Parametro3CrmNew,
                    IntClasificacion: Datos_GestionTerceros_ClasificarNew,
                    IntEstado: Datos_GestionTerceros_EstadoNew,
                    StrUsuario: Datos_GestionTerceros_RecursoNew,
                    BitTodoDia: Datos_GestionTerceros_AllDayNew,
                    BitRecordar: Datos_GestionTerceros_RecordarNew,
                    BitAgendar: true,
                    DatInicio: new Date(
                        Datos_GestionTerceros_FechaINew.getFullYear(),
                        Datos_GestionTerceros_FechaINew.getMonth(),
                        Datos_GestionTerceros_FechaINew.getDate(),
                        Datos_GestionTerceros_HoraINew.getHours(),
                        Datos_GestionTerceros_HoraINew.getMinutes()
                    ),
                    DatFinal: new Date(
                        Datos_GestionTerceros_FechaFNew.getFullYear(),
                        Datos_GestionTerceros_FechaFNew.getMonth(),
                        Datos_GestionTerceros_FechaFNew.getDate(),
                        Datos_GestionTerceros_HoraFNew.getHours(),
                        Datos_GestionTerceros_HoraFNew.getMinutes()
                    ),
                    StrObservaciones: Datos_GestionTerceros_ObservacionesNew
                });
                console.log(ObjNewCita)
                imagen_de_carga = false;
                SrvCitas.Guardar(ObjNewCita).then(function (data) {
                    data = data.Datos;
                    limpiarNewForm();

                    //popup_form_new.hide();
                    DevExpress.ui.notify("Se realizo la agenda correctamente.", 'success', 3000);

                });
            }// else {

            //    Datos_GestionTerceros_FechaIAct = new Date(Datos_GestionTerceros_FechaIAct);
            //    Datos_GestionTerceros_FechaFAct = new Date(Datos_GestionTerceros_FechaFAct);
            //    Datos_GestionTerceros_HoraIAct = new Date(Datos_GestionTerceros_HoraIAct);
            //    Datos_GestionTerceros_HoraFAct = new Date(Datos_GestionTerceros_HoraFAct);

            //    var ObjActCita = ({
            //        IdCita: IdCita,
            //        StrTercero: Datos_GestionTerceros_TerceroAct,
            //        StrVinculado: Datos_GestionTerceros_DependenciaAct,
            //        Oportunidad: Datos_GestionTerceros_OportunidadAct,
            //        StrActividad: Datos_GestionTerceros_ActividadAct,
            //        StrParametro1: Datos_GestionTerceros_Parametro3CrmAct,
            //        IntClasificacion: Datos_GestionTerceros_ClasificarAct,
            //        IntEstado: Datos_GestionTerceros_EstadoAct,
            //        StrUsuario: Datos_GestionTerceros_RecursoAct,
            //        BitTodoDia: Datos_GestionTerceros_AllDayAct,
            //        BitRecordar: Datos_GestionTerceros_RecordarAct,
            //        BitAgendar: true,
            //        DatInicio: new Date(
            //            Datos_GestionTerceros_FechaIAct.getFullYear(),
            //            Datos_GestionTerceros_FechaIAct.getMonth(),
            //            Datos_GestionTerceros_FechaIAct.getDate(),
            //            Datos_GestionTerceros_HoraIAct.getHours(),
            //            Datos_GestionTerceros_HoraIAct.getMinutes()
            //        ),
            //        DatFinal: new Date(
            //            Datos_GestionTerceros_FechaFAct.getFullYear(),
            //            Datos_GestionTerceros_FechaFAct.getMonth(),
            //            Datos_GestionTerceros_FechaFAct.getDate(),
            //            Datos_GestionTerceros_HoraFAct.getHours(),
            //            Datos_GestionTerceros_HoraFAct.getMinutes()
            //        ),
            //        StrObservaciones: Datos_GestionTerceros_ObservacionesAct
            //    });

            //    imagen_de_carga = false;
            //}
        }

    }

    ///   ************* Consultar primer data grid tab Emails
    $rootScope.cargarEmailTerceros = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                EmailTerceros_Storage = d;
                AlmacenEmailTerceros.push([{ type: "insert", data: EmailTerceros_Storage }]);
            });
        }
    }

    //  Mostrar datos en data grid de tab Emails Primer grid
    Maestro_EmailTerceros_Obtener("")

    function Maestro_EmailTerceros_Obtener(codigo_Tercero) {
    
        $("#Grid_Emails_Tercero").dxDataGrid({
            loadPanel: {
                enabled: false,
            },
        });

        AlmacenEmailTerceros = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: EmailTerceros_Storage,
            onPush: function (changes) {
                $("#Grid_Emails_Tercero").dxDataGrid("instance").refresh();
            },
        });

        SrvCorreosEnviados.ConsultarTrazaEmail(codigo_Tercero).then(function (response) {
            $rootScope.ConsultarEmailTerceros(response)
        });


   
    }

    $rootScope.ConsultarEmailTerceros = function (data) {
        data = data.Datos ? data.Datos : [];
        EmailTerceros = data;

        $rootScope.cargarEmailTerceros(EmailTerceros);


        $("#Grid_Emails_Tercero").dxDataGrid({
            dataSource: {
                store: AlmacenEmailTerceros,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,

            },
            paging: {
                pageSize: 10,
            },
            pager: {
                visible: true,
                showPageSizeSelector: true,
                allowedPageSizes: [10, 25, 50]
            },
            remoteOperations: true,
            allowColumnReordering: true,
            rowAlternationEnabled: true,
            showBorders: true,
            width: '100%',
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            selection: {
                mode: "single"
            },
            focusedRowEnabled: true,
            columns: [
                 {
                     caption: 'Fecha',
                     dataField: 'DatFecha',
                     dataType: "date",
                     format: "yyyy-MM-dd hh:mm",
                     width: '8%',
                 },
                 {
                     caption: 'Usuario ',
                     dataField: 'StrUsuario',
                     width: '8%',
                 },
                 {
                     caption: 'Mail',
                     dataField: 'StrMail',
                     width: '11%',

                 },
                 {
                     caption: 'Asunto ',
                     dataField: 'StrAsunto',
                     width: '9%',
                 },
                  {
                      caption: 'Adjunto ',
                      dataField: 'StrAdjunto',
                      width: '28%',
                  },
                   {
                       caption: 'Estación ',
                       dataField: 'StrEstacion',
                       width: '8%',
                   },
                   {
                       caption: 'Aplicativo ',
                       dataField: 'IntAplicativo',
                       width: '5%',
                   },
                   {
                       caption: 'Resultado ',
                       dataField: 'StrResultado',
                       width: '11%',
                   },
                  {
                      caption: 'IdServidor ',
                      dataField: 'StrIdServidor',
                      width: '11%',
                  },
            ],
            onSelectionChanged(selectedItems) {
                const data = selectedItems.selectedRowsData[0];

                if (data) {
                    var id_mensaje = data.StrIdServidor;

                    if (!id_mensaje) {
                        console.error("Error: ID del mensaje está vacío o no es válido.");
                        return;
                    }

                    //********************************************* Cargar segundo DataGrid de Traza email

                    $.ajax({
                        url: "https://cloudservices.hginet.co/Api/ObtenerResumenMensaje",
                        type: "POST",
                        data: { id_mensaje: id_mensaje },
                        success: function (response) {

                            $("#tabs_gestion_terceros_TrazaEmail").show();

                            var datos = response.Seguimiento && response.Seguimiento.length > 0
                                ? response.Seguimiento.map(function (item) {
                                    return item;
                                })
                                : [];


                            $("#Grid_GestionTercero_TrazaEmail").dxDataGrid({
                                dataSource: datos,
                                paging: {
                                    pageSize: 10,
                                },
                                pager: {
                                    visible: true,
                                    showPageSizeSelector: true,
                                    allowedPageSizes: [10, 25, 50],
                                },
                                remoteOperations: true,
                                allowColumnReordering: true,
                                rowAlternationEnabled: true,
                                showBorders: true,
                                width: '100%',
                                filterRow: {
                                    visible: true,
                                    applyFilter: "auto",
                                },
                                headerFilter: {
                                    visible: true,
                                },
                                selection: {
                                    mode: "single",
                                },
                                focusedRowEnabled: false,
                                noDataText: "Sin datos",

                                columns: [
                                    {
                                        caption: 'Fecha',
                                        dataField: 'FechaEvento',
                                        dataType: "date",
                                        format: "yyyy-MM-dd hh:mm",
                                    },
                                    {
                                        caption: 'Evento',
                                        dataField: 'TipoEvento',
                                    },
                                ],

                            });
                        },
                        error: function (xhr, status, error) {
                            // Muestra un mensaje de error en el DataGrid
                            $("#Grid_GestionTercero_TrazaEmail").dxDataGrid({
                                dataSource: [],
                                noDataText: "Sin datos",
                                columns: [
                                    {
                                        caption: 'Fecha',
                                        dataField: 'FechaEvento',
                                        dataType: "date",
                                        format: "yyyy-MM-dd hh:mm",
                                    },
                                    {
                                        caption: 'Evento',
                                        dataField: 'TipoEvento',
                                    },
                                ],
                            });
                        },
                    });
                } else {
                    console.log("No hay datos seleccionados");
                }
            }

        })

    }

});

