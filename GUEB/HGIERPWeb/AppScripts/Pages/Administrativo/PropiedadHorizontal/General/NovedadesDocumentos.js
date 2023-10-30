
//DevExpress.localization.locale(navigator.language);

var NovedadesDocumentos = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoNovedadesDocumentosGlobal;

NovedadesDocumentos_Storage = [];
AlmacenNovedadesDocumentos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: NovedadesDocumentos_Storage
});

app.controller('ConsultaNovedadesDocumentosController', function ConsultaNovedadesDocumentosController($scope, $rootScope, $location, SrvNovedadesDocumentos, SrvListaGenerica) {

    //Novedades
    CargarListaLookup('', "txtNovedadesDocumentos_Novedades", "Novedades", "Codigo", "Descripcion", 1);
    $('#txtNovedadesDocumentos_Novedades').dxLookup({
        items: novedadesDocumentos,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        value: 0,
        onValueChanged: function (e) {

            txt_hgi_Novedades_Documentos = e.value;
            var index = $("#txtNovedadesDocumentos_Novedades").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Novedades_Documentos === '' || txt_hgi_Novedades_Documentos === null) {
                envia_foco_al_siguiente_campo(0);
                Maestro_NovedadesDocumentos_Obtener("0");
            } else {
                Maestro_NovedadesDocumentos_Obtener(txt_hgi_Novedades_Documentos);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);

        },
    });

    Maestro_NovedadesDocumentos_Obtener("0");

    function Maestro_NovedadesDocumentos_Obtener(origen) {

        if(origen === '' || origen === null){
            $("#gridNovedadesDocumentos").dxDataGrid({ disabled: true });
        } else {
            $("#gridNovedadesDocumentos").dxDataGrid({ disabled: false });
        }

        
        NovedadesDocumentos_Storage = [];
        AlmacenNovedadesDocumentos = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: NovedadesDocumentos_Storage,
            onPush: function (changes) {
                $("#gridNovedadesDocumentos").dxDataGrid("instance").refresh();
            },
        });
        SrvNovedadesDocumentos.ObtenerNovedadesDocumentos(origen).then(function (response) {
            $rootScope.consultarNovedadesDocumentos(response);
        });
    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridNovedadesDocumentos").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    $scope.CodigoNovedadesDocumentos;
    //Consultar NovedadesDocumentos
    $rootScope.consultarNovedadesDocumentos = function (data) {

        NovedadesDocumentos = data.Datos;
        $rootScope.cargarNovedadesDocumentos(NovedadesDocumentos);
        
        $("#gridNovedadesDocumentos").dxDataGrid({
            dataSource: {
                store: AlmacenNovedadesDocumentos,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            sorting: {
                mode: 'multiple',
            },
            columnWidth: 150,
            scrolling: {
                columnRenderingMode: 'virtual', 
            },
            editing: {
                mode: "row",
                //confirmDelete: false,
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
                fileName: "NovedadesDocumentos",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            allowColumnResizing: true,
            filterRow: {
                visible: true,
                //applyFilter: "auto"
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

            onEditorPreparing: function (e) {
                //Se desactiva el campo StrIdUsuario si no es una nueva fila
                if (e.parentType === 'dataRow' && e.dataField === 'IntEmpresa') {
                    if (!e.row.isNewRow)
                        e.editorOptions.disabled = true;
                }
            },

            //Insertar
            onRowInserting: function (e) {

                var ObjNovedadesDocumentos = ({
                
                    IntEmpresa: e.data.IntEmpresa,
                    Tipo: e.data.Tipo,
                    StrTercero: e.data.StrTercero,
                    StrVendedor: e.data.StrVendedor,
                    StrVendedorExterno: e.data.StrVendedorExterno,
                    StrDoc: e.data.StrDoc,
                    StrProducto: e.data.StrProducto,
                    StrDescripcion: e.data.StrDescripcion,
                    StrLote: e.data.StrLote,
                    StrSerie: e.data.StrSerie,
                    StrSerie1: e.data.StrSerie1,
                    StrDocumentoRef: e.data.StrDocumentoRef,
                    IntOrigen: e.data.IntOrigen,
                    IntCantidad: e.data.IntCantidad,
                    IntFactor: e.data.IntFactor,
                    IntValorUnitario: e.data.IntValorUnitario,
                    IntDescuento: e.data.IntDescuento,
                    IntSubTotal: e.data.IntSubTotal,
                    StrMoneda: e.data.StrMoneda,
                    IntBase: e.data.IntBase,
                    IntEdad: e.data.IntEdad,
                    DatFecha: e.data.DatFecha,
                    DatFechaI: e.data.DatFechaI,
                    DatFechaf: e.data.DatFechaf,
                    StrVinculado: e.data.StrVinculado
                
                });

                SrvNovedadesDocumentos.Guardar(ObjNovedadesDocumentos).then(function (data) {
                    var nuevoNovedadesDocumentos = [{
                        IntEmpresa: data.Datos.IntEmpresa,
                        Tipo: data.Datos.Tipo,
                        StrTercero: data.Datos.StrTercero,
                        StrVendedor: data.Datos.StrVendedor,
                        StrVendedorExterno: data.Datos.StrVendedorExterno,
                        StrDoc: data.Datos.StrDoc,
                        StrProducto: data.Datos.StrProducto,
                        StrDescripcion: data.Datos.StrDescripcion,
                        StrLote: data.Datos.StrLote,
                        StrSerie: data.Datos.StrSerie,
                        StrSerie1: data.Datos.StrSerie1,
                        StrDocumentoRef: data.Datos.StrDocumentoRef,
                        IntOrigen: data.Datos.IntOrigen,
                        IntCantidad: data.Datos.IntCantidad,
                        IntFactor: data.Datos.IntFactor,
                        IntValorUnitario: data.Datos.IntValorUnitario,
                        IntDescuento: data.Datos.IntDescuento,
                        IntSubTotal: data.Datos.IntSubTotal,
                        StrMoneda: data.Datos.StrMoneda,
                        IntBase: data.Datos.IntBase,
                        IntEdad: data.Datos.IntEdad,
                        DatFecha: data.Datos.DatFecha,
                        DatFechaI: data.Datos.DatFechaI,
                        DatFechaf: data.Datos.DatFechaf,
                        StrVinculado: data.Datos.StrVinculado,
                        IdSeguridad: data.Datos.IdSeguridad

                    }];

                    Maestro_NovedadesDocumentos_Obtener(txt_hgi_Novedades_Documentos)
                    FocoRegistro(data.Datos.IdSeguridad);
                    LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                }).catch(Maestro_NovedadesDocumentos_Obtener(txt_hgi_Novedades_Documentos));

            },

            //Actualizar
            onRowUpdating: function (e) {

                var ObjNovedadesDocumentos = ({

                    IntEmpresa: (e.newData.IntEmpresa == undefined) ? e.oldData.IntEmpresa : e.newData.IntEmpresa,
                    Tipo: (e.newData.Tipo == undefined) ? e.oldData.Tipo : e.newData.Tipo,
                    StrTercero: (e.newData.StrTercero == undefined) ? e.oldData.StrTercero : e.newData.StrTercero,
                    StrVendedor: (e.newData.StrVendedor == undefined) ? e.oldData.StrVendedor : e.newData.StrVendedor,
                    StrVendedorExterno: (e.newData.StrVendedorExterno == undefined) ? e.oldData.StrVendedorExterno : e.newData.StrVendedor,
                    StrDoc: (e.newData.StrDoc == undefined) ? e.oldData.StrDoc : e.newData.StrDoc,
                    StrProducto: (e.newData.StrProducto == undefined) ? e.oldData.StrProducto : e.newData.StrProducto,
                    StrDescripcion: (e.newData.StrDescripcion == undefined) ? e.oldData.StrDescripcion : e.newData.StrDescripcion,
                    StrLote: (e.newData.StrLote == undefined) ? e.oldData.StrLote : e.newData.StrLote,
                    StrSerie: (e.newData.StrSerie == undefined) ? e.oldData.StrSerie : e.newData.StrSerie,
                    StrSerie1: (e.newData.StrSerie1 == undefined) ? e.oldData.StrSerie1 : e.newData.StrSerie1,
                    StrDocumentoRef: (e.newData.StrDocumentoRef == undefined) ? e.oldData.StrDocumentoRef : e.newData.StrDocumentoRef,
                    IntOrigen: (e.newData.IntOrigen == undefined) ? e.oldData.IntOrigen : e.newData.IntOrigen,
                    IntCantidad: (e.newData.IntCantidad == undefined) ? e.oldData.IntCantidad : e.newData.IntCantidad,
                    IntFactor: (e.newData.IntFactor == undefined) ? e.oldData.IntFactor : e.newData.IntFactor,
                    IntValorUnitario: (e.newData.IntValorUnitario == undefined) ? e.oldData.IntValorUnitario : e.newData.IntValorUnitario,
                    IntDescuento: (e.newData.IntDescuento == undefined) ? e.oldData.IntDescuento : e.newData.IntDescuento,
                    IntSubTotal: (e.newData.IntSubTotal == undefined) ? e.oldData.IntSubTotal : e.newData.IntSubTotal,
                    StrMoneda: (e.newData.StrMoneda == undefined) ? e.oldData.StrMoneda : e.newData.StrMoneda,
                    IntBase: (e.newData.IntBase == undefined) ? e.oldData.IntBase : e.newData.IntBase,
                    IntEdad: (e.newData.IntEdad == undefined) ? e.oldData.IntEdad : e.newData.IntEdad,
                    DatFecha: (e.newData.DatFecha == undefined) ? e.oldData.DatFecha : e.newData.DatFecha,
                    DatFechaI: (e.newData.DatFechaI == undefined) ? e.oldData.DatFechaI : e.newData.DatFechaI,
                    DatFechaf: (e.newData.DatFechaf == undefined) ? e.oldData.DatFechaf : e.newData.DatFechaf,
                    IdSeguridad: e.oldData.IdSeguridad

                });

                SrvNovedadesDocumentos.Editar(ObjNovedadesDocumentos).then(function (data) {

                    var NovedadesDocumentosActualizado = [{
                        IntEmpresa: data.IntEmpresa,
                        Tipo: data.Tipo,
                        StrTercero: data.StrTercero,
                        StrVendedor: data.StrVendedor,
                        StrVendedorExterno: data.StrVendedorExterno,
                        StrDoc: data.StrDoc,
                        StrProducto: data.StrProducto,
                        StrDescripcion: data.StrDescripcion,
                        StrLote: data.StrLote,
                        StrSerie: data.StrSerie,
                        StrSerie1: data.StrSerie1,
                        StrDocumentoRef: data.StrDocumentoRef,
                        IntOrigen: data.IntOrigen,
                        IntCantidad: data.IntCantidad,
                        IntFactor: data.IntFactor,
                        IntValorUnitario: data.IntValorUnitario,
                        IntDescuento: data.IntDescuento,
                        IntSubTotal: data.IntSubTotal,
                        StrMoneda: data.StrMoneda,
                        IntBase: data.IntBase,
                        IntEdad: data.IntEdad,
                        DatFecha: data.DatFecha,
                        DatFechaI: data.DatFechaI,
                        DatFechaf: data.DatFechaf,
                        IdSeguridad: data.IdSeguridad

                    }]

                    Maestro_NovedadesDocumentos_Obtener(txt_hgi_Novedades_Documentos)
                    FocoRegistro(data.Datos.IdSeguridad);
                    LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                }).catch(Maestro_NovedadesDocumentos_Obtener(txt_hgi_Novedades_Documentos));

                    
            },

            //Eliminar
            onRowRemoved: function (e) {

                $rootScope.EliminarRegistro(e.data.IdSeguridad)

            },

            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            Maestro_NovedadesDocumentos_Obtener();
                        }
                    }
                })
            },
            columns: [
			    
                {
                    caption: 'Empresa',
                    dataField: 'IntEmpresa',
                    dataType: 'number',
                    validationRules: [
                        { type: "required", message: "Empresa requerida.", },
                        {
                            type: "numeric"
                        }
                    ]
                },
				{
				    caption: 'Tipo',
				    dataField: 'Tipo',
				    dataType: 'number',
				    validationRules: [
                        {
                            type: "numeric"
                        }
				    ]
				},
                {
                    caption: 'Tercero',
                    dataField: 'StrTercero',
                    dataType: 'string',
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            message: "Tercero no puede ser mayor a 50 caracteres."
                        }
                    ]
                },
                {
                    caption: 'Vendedor',
                    dataField: 'StrVendedor',
                    dataType: 'string',
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            message: "Vendedor no puede ser mayor a 50 caracteres."
                        }
                    ]
                },
                {
                    caption: 'Vendedor externo',
                    dataField: 'StrVendedorExterno',
                    dataType: 'string',
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            message: "VendedorExterno no puede ser mayor a 50 caracteres."
                        }
                    ]
                },
                {
                    caption: 'Local',
                    dataField: 'StrDoc',
                    dataType: 'string',
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            message: "Local no puede ser mayor a 50 caracteres."
                        }
                    ]
                },
                {
                    caption: 'Producto',
                    dataField: 'StrProducto',
                    dataType: 'string',
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            message: "Producto no puede ser mayor a 50 caracteres."
                        }
                    ]
                },
                {
                    caption: 'Descripcion',
                    dataField: 'StrDescripcion',
                    dataType: 'string',
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 255,
                            message: "La descripcion no puede ser mayor a 255 caracteres."
                        }
                    ]

                },
                {
                    caption: 'Lote',
                    dataField: 'StrLote',
                    dataType: 'string',
                    validationRules: [
                        {
                            type: 'stringLength',
                            max: 50,
                            message: "Lote no puede ser mayor a 50 caracteres."
                        }
                    ]
                },
                {
                    caption: 'Serie',
                    dataField: 'StrSerie',
                    dataType: 'string',
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            message: "Serie no puede ser mayor a 50 caracteres."
                        }
                    ]
                },
                {
                    caption: 'Serie1',
                    dataField: 'StrSerie1',
                    dataType: 'string',
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            message: "Serie1 no puede ser mayor a 50 caracteres."
                        }
                    ]
                },
                {
                    caption: 'Documento Referencia',
                    dataField: 'StrDocumentoRef',
                    dataType: 'string',
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            message: "DocumentoRef no puede ser mayor a 50 caracteres."
                        }
                    ]
                },
                {
                    caption: 'Origen',
                    dataField: 'IntOrigen',
                    dataType: 'number',
                    validationRules: [
                        {
                            type: "numeric"
                        }
                    ]
                },
                {
                    caption: 'Cantidad',
                    dataField: 'IntCantidad',
                    dataType: 'number',
                    validationRules: [
                        {
                            type: "numeric",
                            max: 17.5,
                            message: "Cantidad no puede ser mayor a 17.5 caracteres."
                        }
                    ]
                },
                {
                    caption: 'Factor',
                    dataField: 'IntFactor',
                    dataType: 'number',
                    validationRules: [
                        {
                            type: "numeric",
                            max: 17.5,
                            message: "Factor no puede ser mayor a 17.5 caracteres."
                        }
                    ]
                },
                {
                    caption: 'Valor',
                    dataField: 'IntValorUnitario',
                    dataType: 'number',
                    validationRules: [
                        {
                            type: "numeric",
                            max: 17.5,
                            message: "Valor no puede ser mayor a 17.5 caracteres."
                        }
                    ]
                },
                {
                    caption: 'Descuento',
                    dataField: 'IntDescuento',
                    dataType: 'number',
                    validationRules: [
                        {
                            type: "numeric",
                            max: 17.5,
                            message: "Descuento no puede ser mayor a 17.5 caracteres."
                        }
                    ]
                },
                {
                    caption: 'Total',
                    dataField: 'IntSubTotal',
                    dataType: 'number',
                    validationRules: [
                        {
                            type: "numeric",
                            max: 17.5,
                            message: "Total no puede ser mayor a 17.5 caracteres."
                        }
                    ]
                },
                {
                    caption: 'Moneda',
                    dataField: 'StrMoneda',
                    dataType: 'string',
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            message: "Moneda no puede ser mayor a 50 caracteres."
                        }
                    ]
                },
                {
                    caption: 'Base',
                    dataField: 'IntBase',
                    dataType: 'number',
                    validationRules: [
                        {
                            type: "numeric",
                            max: 17.5,
                            message: "Base no puede ser mayor a 17.5 caracteres."
                        }
                    ]
                },
                {
                    caption: 'Edad',
                    dataField: 'IntEdad',
                    dataType: 'number',
                    validationRules: [
                        {
                            type: "numeric"
                        }
                    ]
                },
                {
                    caption: 'Fecha',
                    dataField: 'DatFecha',
                    format: "yyyy-MM-dd",
                    dataType: 'date',
                    sortOrder: 'desc',
                    validationRules: [
                        //{
                        //    type: 'async',
                        //    message: 'Fecha no pertenece al periodo',
                        //    validationCallback(params) {
                        //        var date = new Date(params.value);
                        //        return SrvNovedadesDocumentos.ValidarPeriodo(date.toJSON())
                        //        //.then(function (res) {
                        //        //    console.log(res)
                        //        //})
                        //    },
                        //}
                    ]
                },
                {
                    caption: 'Fecha Inicial',
                    dataField: 'DatFechaI',
                    format: "yyyy-MM-dd",
                    dataType: 'date',
                    sortOrder: 'desc',
                    validationRules: [
                        //{
                        //    type: 'async',
                        //    message: 'Fecha no pertenece al periodo',
                        //    validationCallback(params) {
                        //        var date = new Date(params.value);
                        //        return SrvNovedadesDocumentos.ValidarPeriodo(date.toJSON())
                        //        //.then(function (res) {
                        //        //    console.log(res)
                        //        //})
                        //    },
                        //}
                    ]
                },
                {
                    caption: 'Fecha Final',
                    dataField: 'DatFechaf',
                    format: "yyyy-MM-dd",
                    dataType: 'date',
                    sortOrder: 'desc',
                    validationRules: [
                        //{
                        //    type: 'async',
                        //    message: 'Fecha no pertenece al periodo',
                        //    validationCallback(params) {
                        //        var date = new Date(params.value);
                        //        return SrvNovedadesDocumentos.ValidarPeriodo(date.toJSON())
                        //        //.then(function (res) {
                        //        //    console.log(res)
                        //        //})
                        //    },
                        //}
                    ]
                },
                {
                    caption: 'Vinculado',
                    dataField: 'StrVinculado',
                    visible: false
                },
                {
                    caption: 'Cantidad Agrupada',
                    dataField: 'IntCantidadAgrupada',
                    visible: false

                },
                {
                    caption: 'Observaciones',
                    dataField: 'StrObservaciones',
                    visible: false

                },
                {
                    caption: 'Iva',
                    dataField: 'IntIva',
                    visible: false

                },

            ]
        });
    }

    //Eliminar Registro
    $rootScope.EliminarRegistro = function (NovedadesDocumentos) {
        SrvNovedadesDocumentos.Eliminar(NovedadesDocumentos).then(function (data) {
            AlmacenNovedadesDocumentos.push([{
                type: "remove",
                key: NovedadesDocumentos
            }]);

            $("#gridNovedadesDocumentos").dxDataGrid("instance").refresh();
            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    //Carga los Datos al array
    $rootScope.cargarNovedadesDocumentos = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                NovedadesDocumentos_Storage = d;
                AlmacenNovedadesDocumentos.push([{ type: "insert", data: NovedadesDocumentos_Storage }]);
            });
        }
        //$("#gridNovedadesDocumentos").dxDataGrid("instance").refresh();
    }
});

const novedadesDocumentos = [{
    Codigo: 0,
    Descripcion: 'General',
}, {
    Codigo: 1,
    Descripcion: 'PH',
}, {
    Codigo: 2,
    Descripcion: 'Pedidos',
}, {
    Codigo: 3,
    Descripcion: 'Ordenes de compra',
}, { 
    Codigo: 4,
    Descripcion: 'Contratos',
}];