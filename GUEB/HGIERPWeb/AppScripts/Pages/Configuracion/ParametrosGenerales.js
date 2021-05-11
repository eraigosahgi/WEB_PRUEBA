Correos_Storage = [];
AlmacenCorreos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Correos_Storage
});


var GrupoValidarParametrosGenerales = "GrupoValidarParametrosGenerales";
var opcion_permiso = 10532;
app.controller('ParametrosGeneralesController', function ParametrosGeneralesController($scope, $rootScope, $location, SrvComboTabla, SrvParametrosGenerales, SrvFormatosNet, SrvCorreos) {

    //Campos Pestaña General
    var Datos_IntModoGral;

    //Campos Pestaña Administrativo
    var Datos_StrFormatoValor, Datos_StrFormatoValorD, Datos_StrFormatoPrecio, Datos_StrFormatoCantidad, Datos_StrFormatoPorcentaje, Datos_IntDecimalesAdm, Datos_IntDecimalesAdmD,
	Datos_IntDecimalesPrecio, Datos_IntDecimalesCan, Datos_IntDecimalesPorcentaje;

    //Campos Pestaña Contable
    var Datos_IntInterfazLinea, Datos_IntConCuadra, Datos_IntDescuadreInterfaz, Datos_IntDecimalesCon, Datos_StrFormatoValorContable, Datos_IntFormatoDocumentoCon;


    function SeleccionarItem(miArray, ID) {
        for (var i = 0; i < miArray.length; i += 1) {
            if (ID == miArray[i].Codigo) {
                return i;
            }
        }
    }

    SrvComboTabla.ObtenerFiltro({
        Nombre: 'ContableIntFormatoDocumentoCon',
        Titulo: 'Formato Docs',
        urlapi: '/api/FormatosNet/Consultar?codigo=*&tipo=4&valida_permiso=false',
        ValidarVacio: true,
        LargoCodigo: 3,
        LargoTexto: 9,
    }).then(function (Datos) {
        $scope.TxtPrm_Contable_IntFormatoDocumentoCon = Datos;
        setTimeout(function () {
            Bloquear_ContableIntFormatoDocumentoCon();
        }, 1000);
    });

    SrvParametrosGenerales.Obtener().then(function (data) {

        if (data.Datos != null) {
            CargarCampos(data);
        }

        function CargarCampos(data) {

            var datos = data.Datos;

            //Campos Pestaña General
            $("#TxtPrm_General_IntModoGral").dxRadioGroup({
                tabIndex: opcion_permiso + 1000,
                items: datos_modo_contable,
                layout: "vertical",
                displayExpr: "Descripcion",
                valueExpr: "Codigo",
                disabled: true,
                value: datos_modo_contable[SeleccionarItem(datos_modo_contable, datos.IntModoGral)].Codigo,
                onValueChanged: function (data) {
                    Datos_IntModoGral = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntModoGral = datos_modo_contable[SeleccionarItem(datos_modo_contable, datos.IntModoGral)].Codigo;
                },
                onKeyDown: function (data) {
                    if (data.event.keyCode == "13") {
                        CambiarTab("Admin");
                    }
                },
            });

            //Campos Pestaña Administrativo
            $("#TxtPrm_AdminGeneral_StrFormatoValor").dxTextBox({
                tabIndex: opcion_permiso + 1001,
                mode: "text",
                width: "70%",
                disabled: true,
                value: datos.StrFormatoValor,
                onValueChanged: function (data) {
                    Datos_StrFormatoValor = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrFormatoValor = datos.StrFormatoValor;
                },
            });

            $("#TxtPrm_AdminGeneral_StrFormatoValorD").dxTextBox({
                tabIndex: opcion_permiso + 1002,
                mode: "text",
                width: "70%",
                disabled: true,
                value: datos.StrFormatoValorD,
                onValueChanged: function (data) {
                    Datos_StrFormatoValorD = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrFormatoValorD = datos.StrFormatoValorD;
                }
            });

            $("#TxtPrm_AdminGeneral_StrFormatoPrecio").dxTextBox({
                tabIndex: opcion_permiso + 1003,
                mode: "text",
                width: "70%",
                disabled: true,
                value: datos.StrFormatoPrecio,
                onValueChanged: function (data) {
                    Datos_StrFormatoPrecio = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrFormatoPrecio = datos.StrFormatoPrecio;
                }
            });

            $("#TxtPrm_AdminGeneral_StrFormatoCantidad").dxTextBox({
                tabIndex: opcion_permiso + 1004,
                mode: "text",
                width: "70%",
                disabled: true,
                value: datos.StrFormatoCantidad,
                onValueChanged: function (data) {
                    Datos_StrFormatoCantidad = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrFormatoCantidad = datos.StrFormatoCantidad;
                }
            });

            $("#TxtPrm_AdminGeneral_StrFormatoPorcentaje").dxTextBox({
                tabIndex: opcion_permiso + 1005,
                mode: "text",
                width: "70%",
                disabled: true,
                value: datos.StrFormatoPorcentaje,
                onValueChanged: function (data) {
                    Datos_StrFormatoPorcentaje = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrFormatoPorcentaje = datos.StrFormatoPorcentaje;
                }
            });

            $("#TxtPrm_AdminGeneral_IntDecimalesAdm").dxNumberBox({
                tabIndex: opcion_permiso + 1006,
                showSpinButtons: true,
                width: "70%",
                disabled: true,
                value: datos.IntDecimalesAdm,
                onValueChanged: function (data) {
                    Datos_IntDecimalesAdm = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDecimalesAdm = datos.IntDecimalesAdm;
                }
            });

            $("#TxtPrm_AdminGeneral_IntDecimalesAdmD").dxNumberBox({
                tabIndex: opcion_permiso + 1007,
                showSpinButtons: true,
                width: "70%",
                disabled: true,
                value: datos.IntDecimalesAdmD,
                onValueChanged: function (data) {
                    Datos_IntDecimalesAdmD = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDecimalesAdmD = datos.IntDecimalesAdmD;
                }
            });

            $("#TxtPrm_AdminGeneral_IntDecimalesPrecio").dxNumberBox({
                tabIndex: opcion_permiso + 1008,
                showSpinButtons: true,
                width: "70%",
                disabled: true,
                value: datos.IntDecimalesPrecio,
                onValueChanged: function (data) {
                    Datos_IntDecimalesPrecio = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDecimalesPrecio = datos.IntDecimalesPrecio;
                }
            });

            $("#TxtPrm_AdminGeneral_IntDecimalesCan").dxNumberBox({
                tabIndex: opcion_permiso + 1009,
                showSpinButtons: true,
                width: "70%",
                disabled: true,
                value: datos.IntDecimalesCan,
                onValueChanged: function (data) {
                    Datos_IntDecimalesCan = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDecimalesCan = datos.IntDecimalesCan;
                }
            });

            $("#TxtPrm_AdminGeneral_IntDecimalesPorcentaje").dxNumberBox({
                tabIndex: opcion_permiso + 1010,
                showSpinButtons: true,
                width: "70%",
                disabled: true,
                value: datos.IntDecimalesPorcentaje,
                onValueChanged: function (data) {
                    Datos_IntDecimalesPorcentaje = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDecimalesPorcentaje = datos.IntDecimalesPorcentaje;
                },
                onKeyDown: function (data) {
                    if (data.event.keyCode == "13") {
                        CambiarTab("Contable");
                    }
                },
            });

            //Campos Pestaña Contable
            $("#TxtPrm_Contable_IntInterfazLinea").dxCheckBox({
                tabIndex: opcion_permiso + 1011,
                text: 'Contabilización en Línea',
                value: datos.IntInterfazLinea,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntInterfazLinea = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntInterfazLinea = datos.IntInterfazLinea;
                }
            });

            $("#TxtPrm_Contable_IntConCuadra").dxCheckBox({
                tabIndex: opcion_permiso + 1012,
                text: 'Cuadra Documentos',
                value: datos.IntConCuadra,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntConCuadra = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntConCuadra = datos.IntConCuadra;
                }
            });

            $("#TxtPrm_Contable_IntDescuadreInterfaz").dxCheckBox({
                tabIndex: opcion_permiso + 1013,
                text: 'Descuadre Interfaz',
                value: datos.IntDescuadreInterfaz,
                disabled: true,
                onValueChanged: function (data) {
                    if (data.value == true)
                        data.value = 1;
                    else
                        data.value = 0;
                    Datos_IntDescuadreInterfaz = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDescuadreInterfaz = datos.IntDescuadreInterfaz;
                }
            });

            $("#TxtPrm_Contable_IntDecimalesCon").dxNumberBox({
                tabIndex: opcion_permiso + 1014,
                showSpinButtons: true,
                width: "70%",
                disabled: true,
                value: datos.IntDecimalesCon,
                onValueChanged: function (data) {
                    Datos_IntDecimalesCon = data.value;
                },
                onContentReady: function (data) {
                    Datos_IntDecimalesCon = datos.IntDecimalesCon;
                }
            });

            $("#TxtPrm_Contable_StrFormatoValorContable").dxTextBox({
                tabIndex: opcion_permiso + 1015,
                mode: "text",
                width: "70%",
                disabled: true,
                value: datos.StrFormatoValorContable,
                onValueChanged: function (data) {
                    Datos_StrFormatoValorContable = data.value;
                },
                onContentReady: function (data) {
                    Datos_StrFormatoValorContable = datos.StrFormatoValorContable;
                }
            });

            Bloquear_ContableIntFormatoDocumentoCon();
            Set_ContableIntFormatoDocumentoCon(datos.IntFormatoDocumentoCon);

            //Validar Permiso de Edición para Habilitar Campos y Botón

            //BOTONES FORMULARIO
            $("#BtnGuardar").dxButton({
                tabIndex: opcion_permiso + 1011,
                icon: 'save',
                text: "Guardar",
                type: "default",
                visible: false,
                //validationGroup: GrupoValidarParametrosGenerales,
                onClick: function (e) {
                    GuardarParametros();
                    /*var result = e.validationGroup.validate();
					if (result.isValid) {
						GuardarParametros();
					}*/
                }
            });

            $("#BtnEditar").dxButton({
                tabIndex: 10000,
                icon: 'edit',
                text: "Editar",
                type: "default",
                visible: data.Editar,
                onClick: function (e) {
                    var result = e.validationGroup.validate();
                    if (result.isValid) {
                        HabilitarCampos();
                    }
                }
            });

        }

        function HabilitarCampos() {

            //Campos Pestaña General
            $("#TxtPrm_General_IntModoGral").dxRadioGroup({ disabled: false });

            //Campos Pestaña Administrativo
            $("#TxtPrm_AdminGeneral_StrFormatoValor").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_StrFormatoValorD").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_StrFormatoPrecio").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_StrFormatoCantidad").dxTextBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_StrFormatoPorcentaje").dxTextBox({ disabled: false });

            $("#TxtPrm_AdminGeneral_IntDecimalesAdm").dxNumberBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_IntDecimalesAdmD").dxNumberBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_IntDecimalesPrecio").dxNumberBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_IntDecimalesCan").dxNumberBox({ disabled: false });
            $("#TxtPrm_AdminGeneral_IntDecimalesPorcentaje").dxNumberBox({ disabled: false });

            //Campos Pestaña Contable
            $("#TxtPrm_Contable_IntInterfazLinea").dxCheckBox({ disabled: false });
            $("#TxtPrm_Contable_IntConCuadra").dxCheckBox({ disabled: false });
            $("#TxtPrm_Contable_IntDescuadreInterfaz").dxCheckBox({ disabled: false });
            $("#TxtPrm_Contable_IntDecimalesCon").dxNumberBox({ disabled: false });
            $("#TxtPrm_Contable_StrFormatoValorContable").dxTextBox({ disabled: false });

            $("#BtnGuardar").dxButton({ visible: true });
            $("#BtnEditar").dxButton({ visible: false });

            Desbloquear_ContableIntFormatoDocumentoCon();
        }

        function InhabilitarCampos(datos) {

            //Campos Pestaña General
            $("#TxtPrm_General_IntModoGral").dxRadioGroup({ disabled: true });

            //Campos Pestaña Administrativo
            $("#TxtPrm_AdminGeneral_StrFormatoValor").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_StrFormatoValorD").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_StrFormatoPrecio").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_StrFormatoCantidad").dxTextBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_StrFormatoPorcentaje").dxTextBox({ disabled: true });

            $("#TxtPrm_AdminGeneral_IntDecimalesAdm").dxNumberBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_IntDecimalesAdmD").dxNumberBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_IntDecimalesPrecio").dxNumberBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_IntDecimalesCan").dxNumberBox({ disabled: true });
            $("#TxtPrm_AdminGeneral_IntDecimalesPorcentaje").dxNumberBox({ disabled: true });

            //Campos Pestaña Contable
            $("#TxtPrm_Contable_IntInterfazLinea").dxCheckBox({ disabled: true });
            $("#TxtPrm_Contable_IntConCuadra").dxCheckBox({ disabled: true });
            $("#TxtPrm_Contable_IntDescuadreInterfaz").dxCheckBox({ disabled: true });
            $("#TxtPrm_Contable_IntDecimalesCon").dxNumberBox({ disabled: true });
            $("#TxtPrm_Contable_StrFormatoValorContable").dxTextBox({ disabled: true });

            Bloquear_ContableIntFormatoDocumentoCon();

            $("#BtnGuardar").dxButton({ visible: false });
            $("#BtnEditar").dxButton({ visible: datos.Editar });
        }

        function GuardarParametros() {

            var datos = ({
                IntModoGral: Datos_IntModoGral,
                StrFormatoValor: Datos_StrFormatoValor,
                StrFormatoValorD: Datos_StrFormatoValorD,
                StrFormatoPrecio: Datos_StrFormatoPrecio,
                StrFormatoCantidad: Datos_StrFormatoCantidad,
                StrFormatoPorcentaje: Datos_StrFormatoPorcentaje,
                IntDecimalesAdm: Datos_IntDecimalesAdm,
                IntDecimalesAdmD: Datos_IntDecimalesAdmD,
                IntDecimalesPrecio: Datos_IntDecimalesPrecio,
                IntDecimalesCan: Datos_IntDecimalesCan,
                IntDecimalesPorcentaje: Datos_IntDecimalesPorcentaje,
                IntInterfazLinea: Datos_IntInterfazLinea,
                IntConCuadra: Datos_IntConCuadra,
                IntDescuadreInterfaz: Datos_IntDescuadreInterfaz,
                IntDecimalesCon: Datos_IntDecimalesCon,
                StrFormatoValorContable: Datos_StrFormatoValorContable,
                IntFormatoDocumentoCon: txt_hgi_ContableIntFormatoDocumentoCon,
            });
            console.log(datos);
            SrvParametrosGenerales.Editar(datos).then(function (data) {
                CargarCampos(data);
                InhabilitarCampos(data);

                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                try {
                    //Se actualizan los parametros generales configurados en la session del usuario.
                    $rootScope.ActualizarParametrosGeneralesConfig();
                } catch (e) {

                }
            }, function (response) {
                $('#txtIntIdTransaccion').focus();
            });
        }

        function CambiarTab(Tab) {
            $("#tabs_parametros_General").removeClass("active");
            $("#tabs_parametros_content_General").removeClass("active");

            $("#tabs_parametros_Admin").removeClass("active");
            $("#tabs_parametros_content_Admin").removeClass("active");

            $("#tabs_parametros_Contable").removeClass("active");
            $("#tabs_parametros_content_Contable").removeClass("active");

            $("#tabs_parametros_" + Tab).addClass("active");
            $("#tabs_parametros_content_" + Tab).addClass("active");
            $("#tabs_parametros_" + Tab).click();
        }

    }, function (response) {
    });


    /* CORREOS*/

    // Obtener la grid
    $("#ParametrosGeneralesCorreos").dxDataGrid({
        dataSource: {
            store: AlmacenCorreos,
            reshapeOnPush: true
        },
        "export": {
            enabled: true,
            fileName: "Correos",
            id: "BtnExportar",
            allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
        },
        rowAlternationEnabled: true,
        showRowLines: true,
        showColumnLines: true,
        showBorders: true,
        focusedRowEnabled: true,
        keyExpr: "IdSeguridad",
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
        onToolbarPreparing: function (e) {
            var dataGrid = e.component;

            e.toolbarOptions.items.unshift({

                location: "after",
                widget: "dxButton",
                options: {
                    icon: "refresh", elementAttr: { title: "Actualizar" },
                    onClick: function () {
                        Obtener();
                    }
                }
            })
        },

        columns: [

            {
                caption: "Tipo",
                dataField: "StrtipoCorreo",
                dataType: "string",

            }, {

                caption: "Email Remite",
                dataField: "StrMailEnvio",
                dataType: "string",

            }, {

                caption: "Nombre Remite",
                dataField: "StrMailEnvioNombre",
                dataType: "string",

            }, {

                caption: "Cuenta",
                dataField: "StrCuentaEnvio",
                dataType: "string",

            }, {

                caption: "Email CCO",
                dataField: "StrMailEnvioCCO",
                dataType: "string",

            }]
    });



    //Obtener la información de la grid

    function Obtener() {
        Correos_Storage = [];

        SrvCorreos.Obtener().then(function (response) {

            //AlmacenCorreos = new DevExpress.data.ArrayStore({
            //    key: "IdSeguridad",
            //    data: response
            //});

            //Cargar Grid Correos
            $("#ParametrosGeneralesCorreos").dxDataGrid({
                dataSource: response,
                editing: {
                    mode: "row",
                    allowUpdating: true,
                    allowAdding: true,
                    allowDeleting: true,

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
                    fileName: "Correos",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                keyExpr: "IdSeguridad",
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

                // Insertar
                onRowInserting: function (e) {
                    console.log("Insertando " + e.data.StrtipoCorreo);

                    var ObjCorreos = ({

                        IdSeguridad: e.data.IdSeguridad,
                        StrtipoCorreo: e.data.StrtipoCorreo,
                        StrMailEnvio: e.data.StrMailEnvio,
                        StrMailEnvioNombre: e.data.StrMailEnvioNombre,
                        StrCuentaEnvio: e.data.StrCuentaEnvio,
                        StrMailEnvioCCO: e.data.StrMailEnvioCCO,

                    });

                    SrvCorreos.Guardar(ObjCorreos).then(function (data) {

                        var nuevoCorreos = [
                    {

                        IdSeguridad: e.data.IdSeguridad,
                        StrtipoCorreo: e.data.StrtipoCorreo,
                        StrMailEnvio: e.data.StrMailEnvio,
                        StrMailEnvioNombre: e.data.StrMailEnvioNombre,
                        StrCuentaEnvio: e.data.StrCuentaEnvio,
                        StrMailEnvioCCO: e.data.StrMailEnvioCCO,

                    }];

                    });
                },

                //Actualizar
                onRowUpdating: function (e) {
                    console.log("Actualizando " + e.newData.DatFecha);

                    var ObjCorreosActualizar = ({

                        IdSeguridad: e.newData.IdSeguridad,
                        StrtipoCorreo: e.newData.StrtipoCorreo,
                        StrMailEnvio: e.newData.StrMailEnvio,
                        StrMailEnvioNombre: e.newData.StrMailEnvioNombre,
                        StrCuentaEnvio: e.newData.StrCuentaEnvio,
                        StrMailEnvioCCO: e.newData.StrMailEnvioCCO,
                        DatFecha: e.newData.DatFecha,

                    })


                    SrvCorreos.Editar(e.key, ObjCorreosActualizar).then(function (data) {

                        var CorreosActualizado =

                               {
                                   IdSeguridad: e.newData.IdSeguridad,
                                   StrtipoCorreo: e.newData.StrtipoCorreo,
                                   StrMailEnvio: e.newData.StrMailEnvio,
                                   StrMailEnvioNombre: e.newData.StrMailEnvioNombre,
                                   StrCuentaEnvio: e.newData.StrCuentaEnvio,
                                   StrMailEnvioCCO: e.newData.StrMailEnvioCCO,
                                   DatFecha: e.newData.DatFecha,
                               }
                    })
                },

                //Eliminar
                onRowRemoved: function (e) {
                    SrvCorreos.Eliminar(e.data.IdSeguridad).then(function (Data) {
                        AlmacenCorreos.push([{
                            type: "remove",
                            key: Data.IdSeguridad

                        }]);

                    })

                },

                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({

                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                Obtener();
                            }
                        }
                    })
                },

                columns: [

            {
                caption: "Tipo",
                dataField: "StrtipoCorreo",
                dataType: "string",

            }, {

                caption: "Email Remite",
                dataField: "StrMailEnvio",
                dataType: "string",

            }, {

                caption: "Nombre Remite",
                dataField: "StrMailEnvioNombre",
                dataType: "string",

            }, {

                caption: "Cuenta",
                dataField: "StrCuentaEnvio",
                dataType: "string",

            }, {

                caption: "Email CCO",
                dataField: "StrMailEnvioCCO",
                dataType: "string",

            }]
            });


        });

    }




});

var datos_modo_contable = [
{ Codigo: 0, Descripcion: 'Solo PCGA', },
{ Codigo: 1, Descripcion: 'Solo NIIF', },
{ Codigo: 2, Descripcion: 'Mixto', },
];