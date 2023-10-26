
//DevExpress.localization.locale(navigator.language);

var LocalesApertura = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoLocalesAperturaGlobal;

app.controller('ConsultaLocalesAperturaController', function ConsultaLocalesAperturaController($scope, $rootScope, $location, SrvLocalesApertura, SrvListaGenerica, SrvLocales) {

    // Cargar lista locales
    var listaLookupLocales = CargarListaLookup("/api/Locales/ConsultarNew?valida_permiso=false", "Filtro_PH_Local", "Locales", "StrIdLocal", "StrDescripcion", 1);
    var listaDocumentoLocales = $("#Filtro_PH_Local").dxLookup({
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // A function that is executed after slecct is changed.
            txt_hgi_Horario_Local = e.value;
            var index = $("#Filtro_PH_Local").dxLookup("instance").option().tabIndex;

            if (txt_hgi_Horario_Local == undefined || txt_hgi_Horario_Local == '') {
                // Enfocar Local
                envia_foco_al_siguiente_campo(0);
                Maestro_LocalesApertura_Obtener("");
            } else {
                Maestro_LocalesApertura_Obtener(txt_hgi_Horario_Local);
            }

            // Enfocar siguiente campo			
            envia_foco_al_siguiente_campo(index);
        },
    });

    Maestro_LocalesApertura_Obtener("");

    function Maestro_LocalesApertura_Obtener(local) {
        if (local == undefined || local == '') {
            $("#gridLocalesApertura").dxDataGrid({ disabled: true });
        } else {
            $("#gridLocalesApertura").dxDataGrid({ disabled: false });
        }

        LocalesApertura_Storage = [];
        AlmacenLocalesApertura = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: LocalesApertura_Storage,
            onPush: function (changes) {
                $("#gridLocalesApertura").dxDataGrid("instance").refresh();
            },
        });
        SrvLocalesApertura.ObtenerLocalHorarios(local).then(function (response) {
            $rootScope.consultarLocalesApertura(response);
        });
    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridLocalesApertura").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }

    $scope.CodigoLocalesApertura;
    //Consultar LocalesApertura
    $rootScope.consultarLocalesApertura = function (data) {

        LocalesApertura = data.Datos;
        $rootScope.cargarLocalesApertura(LocalesApertura);

        $("#gridLocalesApertura").dxDataGrid({
            dataSource: {
                store: AlmacenLocalesApertura,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            sorting: {
                mode: 'multiple',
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
                fileName: "LocalesApertura",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            allowColumnResizing: true,
            //keyExpr: "IdSeguridad",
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

            // Insertar
            onRowInserting: function (e) {

                if (e.data.NoAbrio == null) {
                    e.data.NoAbrio = 0
                }
                if (e.data.NoCApertura == null) {
                    e.data.NoCApertura = 0
                }
                if (e.data.NoCCierre == null) {
                    e.data.NoCCierre = 0
                }

                var ObjLocalesApertura = ({
                    Local: txt_hgi_Horario_Local,
                    Fecha: e.data.Fecha,
                    NoAbrio: e.data.NoAbrio,
                    NoCApertura: e.data.NoCApertura,
                    NoCCierre: e.data.NoCCierre,
                    HoraAp: e.data.HoraAp,
                    Funcionario: e.data.Funcionario,
                    Observaciones: e.data.Observaciones,
                });

                SrvLocalesApertura.Guardar(ObjLocalesApertura).then(function (data) {
                    var nuevoLocalesApertura = [{
                        Local: txt_hgi_Horario_Local,
                        Fecha: data.Datos.Fecha,
                        NoAbrio: data.Datos.NoAbrio,
                        NoCApertura: data.Datos.NoCApertura,
                        NoCCierre: data.Datos.NoCCierre,
                        HoraAp: data.Datos.HoraAp,
                        Funcionario: data.Datos.Funcionario,
                        Observaciones: data.Datos.Observaciones,
                        IdSeguridad: data.Datos.IdSeguridad
                    }];

                    //$rootScope.cargarLocalesApertura(nuevoLocalesApertura);
                    //AlmacenLocalesApertura.push([{ type: "insert", data: nuevoLocalesApertura }]);
                    //$("#gridLocalesApertura").dxDataGrid("instance").refresh()
                    Maestro_LocalesApertura_Obtener(txt_hgi_Horario_Local)
                    FocoRegistro(data.Datos.IdSeguridad);
                    LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                }).catch(Maestro_LocalesApertura_Obtener(txt_hgi_Horario_Local));
            },

            //Actualizar
            onRowUpdating: function (e) {

                    var ObjLocalesApertura = ({
                        Local: txt_hgi_Horario_Local,
                        Fecha: (e.newData.Fecha == undefined) ? e.oldData.Fecha : e.newData.Fecha,
                        NoAbrio: (e.newData.NoAbrio == undefined) ? e.oldData.NoAbrio : e.newData.NoAbrio,
                        NoCApertura: (e.newData.NoCApertura == undefined) ? e.oldData.NoCApertura : e.newData.NoCApertura,
                        NoCCierre: (e.newData.NoCCierre == undefined) ? e.oldData.NoCCierre : e.newData.NoCCierre,
                        HoraAp: (e.newData.HoraAp == undefined) ? e.oldData.HoraAp : e.newData.HoraAp,
                        Funcionario: (e.newData.Funcionario == undefined) ? e.oldData.Funcionario : e.newData.Funcionario,
                        Observaciones: (e.newData.Observaciones == undefined) ? e.oldData.Observaciones : e.newData.Observaciones,
                        IdSeguridad: e.oldData.IdSeguridad
                    });

                    SrvLocalesApertura.Editar(ObjLocalesApertura).then(function (data) {
                        var LocalesAperturaActualizado = [{
                            Local: txt_hgi_Horario_Local,
                            Fecha: data.Fecha,
                            NoAbrio: data.FechaNoAbrio,
                            NoCApertura: data.NoCApertura,
                            NoCCierre: data.NoCCierre,
                            HoraAp: data.HoraAp,
                            Funcionario: data.Funcionario,
                            Observaciones: data.Observaciones,
                            IdSeguridad: data.IdSeguridad
                        }]

                        Maestro_LocalesApertura_Obtener(txt_hgi_Horario_Local)
                        FocoRegistro(data.Datos.IdSeguridad);
                        LoadSwalBasic('success', 'Notificación', 'Registro actualizado correctamente.', 'btn btn-success', 'Aceptar');
                    }).catch(Maestro_LocalesApertura_Obtener(txt_hgi_Horario_Local));          
            },

            //Eliminar
            onRowRemoved: function (e) {
                $rootScope.EliminarRegistro(e.data.IdSeguridad)
                //LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + e.data.Fecha + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarRegistro, e.data.IdSeguridad, Maestro_LocalesApertura_Obtener, txt_hgi_Horario_Local);
            },

            onToolbarPreparing: function (e) {
                var dataGrid = e.component;
                e.toolbarOptions.items.unshift({
                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            Maestro_LocalesApertura_Obtener(txt_hgi_Horario_Local);
                        }
                    }
                })
            },

            onEditorPreparing: function (e) {
                if (e.dataField === "Fecha" && e.parentType === "dataRow") {

                    //e.validationRules.unshift(
                    //    {
                    //        type: 'async',
                    //        //reevaluate: true,
                    //        //message: 'Fecha no pertenece al periodo',
                    //        message: 'Fecha no permitida',
                    //        validationCallback(params) {
                    //            var date = new Date(params.value);
                    //            return SrvLocalesApertura.ValidarPeriodo(date.toJSON())
                    //        },
                    //    })

                    e.editorOptions.onValueChanged = function (args) {
                        e.setValue(args.value);

                        return SrvLocalesApertura.ValidarPeriodo(args.value.toJSON());
                    }
                }
            },

            columns: [
                {
                    caption: 'Fecha',
                    dataField: 'Fecha',
                    format: "yyyy-MM-dd",
                    dataType: "date",
                    sortOrder: 'desc',
                    validationRules: [
                        { type: "required", message: 'Fecha requerida.' }
                    ]
                    //editCellTemplate: LocalesApertura_Fecha
                    //validationRules: [
                    //    { type: "required", message: 'Fecha requerida.' },
                    //    //{
                    //    //    type: 'async',
                    //    //    //reevaluate: true,
                    //    //    //message: 'Fecha no pertenece al periodo',
                    //    //    message: 'Fecha no permitida',
                    //    //    validationCallback(params) {
                    //    //        var date = new Date(params.value);
                    //    //        return SrvLocalesApertura.ValidarPeriodo(date.toJSON());
                    //    //        //.then(function (res) {
                    //    //        //    console.log(res)
                    //    //        //})

                    //    //    },
                    //    //},
                    //],
                },
                {
                    caption: 'NoAbrio',
                    dataField: 'NoAbrio',
                    dataType: "boolean",
                    value: 0,
                },
                {
                    caption: 'NoCApertura',
                    dataField: 'NoCApertura',
                    dataType: "boolean",
                    value: 0,
                },
                {
                    caption: 'NoCCierre',
                    dataField: 'NoCCierre',
                    dataType: "boolean",
                    value: 0,
                },
                {
                    caption: 'HoraAp',
                    dataField: 'HoraAp',
                    dataType: "string",
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            message: "HoraAp no puede ser mayor a 50 caracteres"
                        }
                    ]
                },
                {
                    caption: 'Funcionario',
                    dataField: 'Funcionario',
                    dataType: "string",
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 50,
                            message: "Funcionario no puede ser mayor a 50 caracteres"
                        }
                    ]
                },
                {
                    caption: 'Observaciones',
                    dataField: 'Observaciones',
                    dataType: "string",
                    validationRules: [
                        {
                            type: "stringLength",
                            max: 1000,
                            message: "Observaciones no puede ser mayor a 1000 caracteres"
                        }
                    ]
                },
                //{
                //    type: 'buttons',
                //    buttons: [
                //    {
                //        itemType: "button",
                //        alignment: "left",
                //        icon: "trash",
                //        hint: 'Eliminar',
                //        onClick: function (e) {
                //            LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + e.row.data.Fecha + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarRegistro, e.row.data.IdSeguridad);
                //        }
                //    }],
                //    //Se ocultan en la opcion de seleccion de columnas a mostrar
                //    showInColumnChooser: false,
                //},

            ]
        });
    }

    //Eliminar registro
    $rootScope.EliminarRegistro = function (Horario) {
        SrvLocalesApertura.Eliminar(Horario).then(function (data) {
            AlmacenLocalesApertura.push([{
                type: "remove",
                key: Horario
            }]);

            $("#gridLocalesApertura").dxDataGrid("instance").refresh();
            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    //Carga los Datos al array
    $rootScope.cargarLocalesApertura = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                LocalesApertura_Storage = d;
                AlmacenLocalesApertura.push([{ type: "insert", data: LocalesApertura_Storage }]);
            });
        }
    }

    //function LocalesApertura_Fecha(cellElement, cellInfo) {


    //    return $("<div id='LocalesApertura_Fecha'>").dxDateBox({
    //        type:"date",
    //        displayFormat: "yyyy-MM-dd",
    //        value: cellInfo.value,
    //        onValueChanged: function (data) {
    //            // Obtener valor campo
    //            var Dato = cellInfo.setValue(data.value);

    //            $("#LocalesApertura_Fecha").dxDateBox({}).dxValidator({
    //                validationRules: [
    //                    {
    //                        type: "required",
    //                        message: "Fecha es requerida"
    //                    },
    //                    {
    //                        type: 'async',
    //                        message: 'Fecha no permitida',
    //                        validationCallback(params) {
    //                            var date = new Date(params.value);
    //                            return SrvLocalesApertura.ValidarPeriodo(date.toJSON());
    //                        },
    //                    },
    //                ]
    //            });

    //            // Validar campo vacío
    //            if (!Dato) {
    //                $("#LocalesApertura_Fecha").dxDateBox({}).dxValidator({
    //                    validationRules: [
    //                        {
    //                            type: "required",
    //                            message: "Descripción requerido(a)"
    //                        },
    //                    ]
    //                });
    //            }
    //        }
    //    }).dxValidator({
    //        validationRules: [
    //            {
    //                type: "required",
    //                message: "Descripción requerido(a)"
    //            },
    //            {
    //                type: 'async',
    //                message: 'Fecha no permitida',
    //                validationCallback(params) {
    //                    var date = new Date(params.value);
    //                    return SrvLocalesApertura.ValidarPeriodo(date.toJSON());
    //                },
    //            },
    //        ]
    //    });
    //}

});






