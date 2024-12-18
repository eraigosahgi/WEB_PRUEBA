
//DevExpress.localization.locale(navigator.language);

var Extracto = [];
var AgregarExtracto = false;
var EditarExtracto = false;
var EliminarExtracto = false;
var CodigoExtractoGlobal;
var codpermiso_Extracto = "20641";

Extracto_Storage = [];
AlmacenExtracto = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Extracto_Storage
});

//Controlador de gestión de la Extracto
app.controller('GestionExtractoController', function GestionExtractoController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvExtracto) {

    var Datos_Extracto_StrBanco = '',
        Datos_Extracto_Origen,
        Datos_Extracto_Decimales = 0,
        Datos_Extracto_Ruta;

    var ValidarGestionExtracto = "ValidarGestionExtracto";
    $("#validacion_Extracto").dxValidationSummary(
	{
	    validationGroup: ValidarGestionExtracto
	});


    CargarListaLookup("/api/Bancos/ConsultarNew?valida_permiso=false", "txtExtracto_StrBanco", "Bancos", "StrIdBanco", "StrDescripcion", 1);
    $("#txtExtracto_StrBanco").dxLookup({
        label: "Banco",
        tabIndex: codpermiso_Extracto + '1',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            Datos_Extracto_StrBanco = e.value;

            Maestro_Extracto_Obtener(Datos_Extracto_StrBanco)
        },
        onClosed: function (data) {
            var index = $("#txtExtracto_StrBanco").dxLookup("instance").option().tabIndex;
            if (Datos_Extracto_StrBanco != '' && Datos_Extracto_StrBanco != null) {
                envia_foco_al_siguiente_campo(Number(index));
            } 
        },
    }).dxValidator({
        validationGroup: ValidarGestionExtracto,
        validationRules: [
            {
                type: 'required',
                message: 'Banco requerido(a)'
            },
        ]
    }).dxLookup('instance');


    $("#BtnExtracto_Archivo").dxFileUploader({
        multiple: false,
        accept: '*',
        labelText: '',
        tabIndex: codpermiso_Extracto + '4',
        accessKey: "StrArchivo",
        uploadMode: 'form',
        maxFileSize: 10000000,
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

                var reader = new FileReader();
                reader.onloadend = function () {
                    Datos_Extracto_Ruta = reader.result;
                }

                if (files) {
                    reader.readAsDataURL(files[0]);
                }
            }
        },
        onUploaded: function (e) {
            Datos_Extracto_Ruta = e.request.response;
        },
    }).dxValidator({
        validationGroup: ValidarGestionExtracto,
        validationRules: [
            {
                type: 'required',
                message: 'Debe seleccionar un archivo'
            },
        ]
    }).dxFileUploader('instance');


    CargarListaLookup("", "txtExtracto_Origen", "", "Codigo", "Descripcion", 1);
    $('#txtExtracto_Origen').dxLookup({
        placeholder: "",
        label: 'Origen',
        tabIndex: codpermiso_Extracto + '2',
        items: listaOrigenBanco,
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Extracto_Origen = data.value;
        },
        itemTemplate: function (datos) {
            try {
                return datos["Descripcion"];
            } catch (e) { }
        },
        onClosed: function (data) {
            var index = $("#txtExtracto_Origen").dxLookup("instance").option().tabIndex;
            if (Datos_Extracto_Origen != '' && Datos_Extracto_Origen != null) {
                envia_foco_al_siguiente_campo(Number(index));
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionExtracto,
        validationRules: [
            {
                type: 'required',
                message: 'Origen requerido(a)'
            },
        ]
    }).dxLookup('instance');


    $('#txtExtracto_Decimales').dxNumberBox({
        min: 0,
        max: 9,
        label: 'Decimales',
        tabIndex: codpermiso_Extracto + '3',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Extracto_Decimales = data.value;
        },
    });

    $("#BtnExtracto_Importar").dxButton({
        tabIndex: codpermiso_Extracto + '5',
        icon: "check",
        type: 'success',
        text: "Importar",
        validationGroup: ValidarGestionExtracto,
        onClick: function (e) {

            $("#txtExtracto_StrBanco").dxLookup({}).dxValidator({
                validationGroup: ValidarGestionExtracto,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Banco requerido(a)'
                    },
                ]
            }).dxLookup('instance');


            $("#BtnExtracto_Archivo").dxFileUploader({}).dxValidator({
                validationGroup: ValidarGestionExtracto,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Debe seleccionar un archivo'
                    },
                ]
            }).dxFileUploader('instance');


            $('#txtExtracto_Origen').dxLookup({}).dxValidator({
                validationGroup: ValidarGestionExtracto,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Origen requerido(a)'
                    },
                ]
            }).dxLookup('instance');


            var result = e.validationGroup.validate();
            if (result.isValid) {

                var datos = {
                    banco: Datos_Extracto_StrBanco,
                    origen: Datos_Extracto_Origen,
                    ruta: Datos_Extracto_Ruta,
                    decimales: Datos_Extracto_Decimales
                }

                SrvExtracto.Importar(datos).then(function (resp) {
                    Maestro_Extracto_Obtener(Datos_Extracto_StrBanco)
                }).catch(function (error) {
                    Maestro_Extracto_Obtener(Datos_Extracto_StrBanco);
                });
            }
        }
    });

    Maestro_Extracto_Obtener("");

    function Maestro_Extracto_Obtener(banco) {

        $("#gridExtracto").dxDataGrid({});
        Extracto_Storage = [];
        AlmacenExtracto = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: Extracto_Storage,
            onPush: function (changes) {
                $("#gridExtracto").dxDataGrid("instance").refresh();
            },
        });
        SrvExtracto.ObtenerPorBanco(banco).then(function (response) {
            $rootScope.consultarExtracto(response);
        });
    }

    $scope.CodigoExtracto;
    //Consultar Extracto
    $rootScope.consultarExtracto = function (data) {

        if (Datos_Extracto_StrBanco != '' && Datos_Extracto_StrBanco != null) {
            AgregarExtracto = data.Ingresar;
            EditarExtracto = data.Editar;
            EliminarExtracto = data.Eliminar;
        } else {
            AgregarExtracto = false;
            EditarExtracto = false
            EliminarExtracto = false;
        }

        data = data.Datos;
        Extracto = data;
        $rootScope.cargarExtracto(Extracto);
        $("#gridExtracto").dxDataGrid({
            dataSource: {
                store: AlmacenExtracto,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            "export": {
                enabled: true,
                fileName: "Extracto",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            keyboardNavigation: {
                enterKeyAction: 'startEdit',
                enterKeyDirection: 'row',
                editOnKeyPress: true,
            },
            editing: {
                mode: "row",
                startEditAction: 'dblClick',
                allowUpdating: EditarExtracto,
                allowAdding: AgregarExtracto,
                allowDeleting: EliminarExtracto,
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
                            Maestro_Extracto_Obtener(Datos_Extracto_StrBanco);
                        }
                    }
                })
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoExtractoGlobal = e.row.key;
                } catch (e) {
                    $("#gridExtracto").dxDataGrid("instance").refresh();
                }
            },
            onRowUpdated: function (e) {
                var datos = e.data;

                var ObjExtracto = ({
                    DatFecha: datos.DatFecha,
                    StrDocumento: datos.StrDocumento,
                    IntValor: datos.IntValor,
                    StrDetalle: datos.StrDetalle,
                    IdSeguridad: datos.IdSeguridad
                });

                SrvExtracto.Editar(ObjExtracto).then(function (resp) {
                    DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                })
            },
            onRowInserted: function (e) {
                var datos = e.data;

                var ObjExtracto = ({
                    DatFecha: datos.DatFecha,
                    StrDocumento: datos.StrDocumento,
                    IntValor: datos.IntValor,
                    StrDetalle: datos.StrDetalle,
                    StrBanco: Datos_Extracto_StrBanco
                });

                SrvExtracto.Guardar(ObjExtracto).then(function (resp) {
                    DevExpress.ui.notify("Registro guardado", 'success', 3000);
                })
            },
            onRowRemoved: function (e) {
                var datos = e.data;
                $rootScope.EliminarExtracto(datos.IdSeguridad)
            },
            summary: {
                totalItems: [{
                    column: 'IntValor',
                    summaryType: "sum",
                    displayFormat: "{0}",
                    customizeText: function (data) {
                        return FormatoHgi.monto(data.value, ptro_gen_valor_decimales);
                    }
                }],
            },
            columns: [
                {
                    caption: 'Fecha',
                    dataField: 'DatFecha',
                    dataType: "date",
                    format: "yyyy-MM-dd"
                },
                {
                    caption: 'Documento',
                    dataField: 'StrDocumento',
                    dataType: "number",
                },
                {
                    caption: 'Detalle',
                    dataField: 'StrDetalle'
                },
                {
                    caption: 'Valor',
                    dataField: 'IntValor',
                    format: {
                        type: "fixedPoint",
                        precision: ptro_gen_valor_decimales,
                    },
                    editorOptions: {
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_valor_decimales,
                        }
                    },
                    validationRules: [{
                        type: 'required',
                        message: 'Este campo es requerido',
                    }],
                },
            ]
        });
    }

    //Eliminar Extracto
    $rootScope.EliminarExtracto = function (Extracto) {
        SrvExtracto.Eliminar(Extracto).then(function (data) {
            AlmacenExtracto.push([{
                type: "remove",
                key: Extracto
            }]);

            DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
        });
    }

    //Carga los Datos al array
    $rootScope.cargarExtracto = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Extracto_Storage = d;
                AlmacenExtracto.push([{ type: "insert", data: Extracto_Storage }]);
            });
        }
    }

});

const listaOrigenBanco = [{
    Codigo: "Bancolombia",
    Descripcion: 'Bancolombia',
}, {
    Codigo: "BancolombiaLeg",
    Descripcion: 'BancolombiaLeg',
}, {
    Codigo: "BancolombiaMov",
    Descripcion: 'BancolombiaMov',
}, {
    Codigo: "Bogota",
    Descripcion: 'Bogota',
}, {
    Codigo: "Caja Social",
    Descripcion: 'Caja Social',
}, {
    Codigo: "Popular",
    Descripcion: 'Popular',
}, {
    Codigo: "Bbva",
    Descripcion: 'BBVA',
}, {
    Codigo: "Davivienda",
    Descripcion: 'Davivienda',
}, {
    Codigo: "Occidente",
    Descripcion: 'Occidente',
}];

function Set_Extracto_StrBanco(StrBanco_Extracto, deshabilitado) {
    $('#txtExtracto_StrBanco').dxTextBox({ value: StrBanco_Extracto, disabled: deshabilitado }).dxValidator({ validationRules: [] });
}
