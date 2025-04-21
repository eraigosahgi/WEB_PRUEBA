
//DevExpress.localization.locale(navigator.language);

var Conciliacion = [];
var AgregarConciliacion = false;
var EditarConciliacion = false;
var EliminarConciliacion = false;
var CodigoConciliacionGlobal;
var codpermiso_Conciliacion = "20642";

window.jsPDF = window.jspdf.jsPDF;

//Controlador de gestión de la Conciliacion
app.controller('GestionConciliacionController', function GestionConciliacionController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvExtracto) {

    var aplicativo = JSON.parse(sessionStorage.getItem("AplicacionCodigo"));
    var DatosUsuario = JSON.parse(sessionStorage.getItem("DatosUsuario"))[0];
    var ListadoEmpresas = JSON.parse(sessionStorage.getItem("ListadoEmpresas"));
    var empresa_actual;

    if (ListadoEmpresas != undefined || ListadoEmpresas != null) {
        for (var i = 0; i < ListadoEmpresas.length; i++) {
            if (ListadoEmpresas[i].IntIdEmpresa == DatosUsuario.IntEmpresaAd) {
                empresa_actual = ListadoEmpresas[i];
                break;
            }
        }
    }

    var Datos_Conciliacion_StrBanco = '',
        Datos_Conciliacion_SoloDiferencias,
        Datos_Conciliacion_Recalcula = 1,
        Datos_Conciliacion_Orden = 1;

    var ValidarGestionConciliacion = "ValidarGestionConciliacion";
    $("#validacion_Conciliacion").dxValidationSummary(
	{
	    validationGroup: ValidarGestionConciliacion
	});


    CargarListaLookup("/api/Bancos/ConsultarNew?valida_permiso=false", "txtConciliacion_StrBanco", "Bancos", "StrIdBanco", "StrDescripcion", 1);
    $("#txtConciliacion_StrBanco").dxLookup({
        label: "Banco",
        tabIndex: codpermiso_Conciliacion + '1',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            Datos_Conciliacion_StrBanco = e.value;

            LimpiarGridConciliacion()
        },
        onClosed: function (data) {
            var index = $("#txtConciliacion_StrBanco").dxLookup("instance").option().tabIndex;
            if (Datos_Conciliacion_StrBanco != '' && Datos_Conciliacion_StrBanco != null) {
                envia_foco_al_siguiente_campo(Number(index));
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionConciliacion,
        validationRules: [
            {
                type: 'required',
                message: 'Banco requerido(a)'
            },
        ]
    }).dxLookup('instance');


    $('#txtConciliacion_SoloDiferencias').dxCheckBox({
        value: true,
        text: 'Solo diferencias',
        tabIndex: codpermiso_Conciliacion + '3',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Conciliacion_SoloDiferencias = data.value;
        },
    });

    $('#txtConciliacion_Recalcula').dxCheckBox({
        value: true,
        text: 'Recalcula',
        tabIndex: codpermiso_Conciliacion + '4',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Conciliacion_Recalcula = data.value;
        },
    });

    CargarListaLookup("", "txtConciliacion_Orden", "", "Codigo", "Descripcion", 1);
    $("#txtConciliacion_Orden").dxLookup({
        placeholder: "",
        label: "Orden",
        tabIndex: codpermiso_Conciliacion + '2',
        items: listaOrdenConciliacion,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        itemTemplate: function (datos) {
            try {
                return datos["Descripcion"];
            } catch (e) { }
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            Datos_Conciliacion_Orden = e.value;

        },
        onClosed: function (data) {
            var index = $("#txtConciliacion_Orden").dxLookup("instance").option().tabIndex;
            if (Datos_Conciliacion_Orden != '' && Datos_Conciliacion_Orden != null) {
                envia_foco_al_siguiente_campo(Number(index));
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionConciliacion,
        validationRules: [
            {
                type: 'required',
                message: 'Orden requerido(a)'
            },
        ]
    }).dxLookup('instance');


    $("#BtnConciliacion_Generar").dxButton({
        tabIndex: codpermiso_Conciliacion + '5',
        icon: "check",
        type: 'success',
        text: "Generar",
        validationGroup: ValidarGestionConciliacion,
        onClick: function (e) {

            $("#txtConciliacion_StrBanco").dxLookup({}).dxValidator({
                validationGroup: ValidarGestionConciliacion,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Banco requerido(a)'
                    },
                ]
            }).dxLookup('instance');


            $("#txtConciliacion_Orden").dxLookup({}).dxValidator({
                validationGroup: ValidarGestionConciliacion,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Orden requerido(a)'
                    },
                ]
            }).dxLookup('instance');

            var result = e.validationGroup.validate();
            if (result.isValid) {
                var datos = {
                    banco: Datos_Conciliacion_StrBanco,
                    orden: Datos_Conciliacion_Orden,
                    diferencias: Datos_Conciliacion_SoloDiferencias,
                    recalcula: Datos_Conciliacion_Recalcula,
                    origen: (aplicativo == 23) ? 1 : 2
                }

                SrvExtracto.Conciliar(datos).then(function (resp) {
                    $("#gridConciliacion").dxDataGrid({
                        dataSource: resp.datos,
                        export: {
                            enabled: true,
                            formats: ['pdf'],
                        },
                        onExporting(e) {
                            const doc = new jsPDF('landscape');
                            const pageWidth = doc.internal.pageSize.getWidth();
                            const empresa = empresa_actual.StrEmpresa;
                            const nit = empresa_actual.StrNit;
                            const titulo = "CONCILIACIÓN BANCARIA";
                            const banco = "Banco: " + Datos_Conciliacion_StrBanco + " - " + $("[id*='txtConciliacion_StrBanco']").find(".dx-lookup-field").text().trim();
                            const periodo = "Periodo " + DatosUsuario.IntPeriodoAd + " de " + DatosUsuario.IntAnoAd;

                            const now = new Date();
                            const fechaFormateada = now.toISOString().slice(0, 10);
                            const horaFormateada = now.toLocaleTimeString('es-CO');

                            doc.setFontSize(12);
                            doc.setFont(undefined, 'bold');
                            doc.text(empresa, pageWidth / 2, 18, { align: 'center' });

                            doc.setFontSize(10);
                            doc.setFont(undefined, 'normal');
                            doc.text(nit, pageWidth / 2, 24, { align: 'center' });

                            doc.setFont(undefined, 'bold');
                            doc.text(titulo, pageWidth / 2, 30, { align: 'center' });

                            doc.setFont(undefined, 'normal');
                            doc.text(banco, 14, 42);
                            doc.text(periodo, 14, 50);

                            doc.text(fechaFormateada, pageWidth - 14, 42, { align: 'right' });
                            doc.text(horaFormateada, pageWidth - 14, 50, { align: 'right' });

                            DevExpress.pdfExporter.exportDataGrid({
                                jsPDFDocument: doc,
                                component: e.component,
                                topLeft: { x: 1, y: 46 }
                            }).then(() => {
                                doc.save("Conciliacion.pdf");
                            });


                        },
                        allowColumnReordering: true,
                        allowColumnResizing: true,
                        columnAutoWidth: true,
                        rowAlternationEnabled: true,
                        showRowLines: true,
                        showColumnLines: true,
                        showBorders: true,
                        columnChooser: {
                            enabled: true,
                            allowSearch: true,
                            mode: "select",
                            title: "Selector de columnas"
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
                            allowedPageSizes: [10, 20, 50],
                            showInfo: true
                        },
                        onCellPrepared: function (options) {
                            var fieldData = options.value,
                            fieldHtml = "";
                            try {

                                if (options.column.dataField == "IntExtracto" || options.column.dataField == "IntValor" || options.column.dataField == "IntDiferencia") {
                                    if (fieldData != undefined) {
                                        var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                        options.cellElement.html(resultado);
                                    }
                                }
                            } catch (error) {
                            }

                        },
                        columns: [
					        {
					            caption: "Dcto E",
					            dataField: "StrDocumentoE",
					        },
					        {
					            caption: "Dcto Mov",
					            dataField: "StrDocumentoM",
					        },
					        {
					            caption: "Fecha",
					            dataField: "DatFecha",
					            dataType: "date",
					            format: "yyyy-MM-dd",
					        },
					        {
					            caption: "Tipo",
					            dataField: "IntTipoRecibo",
					        },
					        {
					            caption: "Doc",
					            dataField: "IntRecibo",
					        },
					        {
					            caption: "Forma Cruce",
					            dataField: "StrDetalle",
					        },
					        {
					            caption: "Valor Extracto",
					            dataField: "IntExtracto",
					            format: {
					                type: "fixedPoint",
					                precision: ptro_gen_valor_decimales,
					            },
					        },
					        {
					            caption: "Valor Movimiento",
					            dataField: "IntValor",
					            format: {
					                type: "fixedPoint",
					                precision: ptro_gen_valor_decimales,
					            },
					        },
					        {
					            caption: "Diferencia",
					            dataField: "IntDiferencia",
					            format: {
					                type: "fixedPoint",
					                precision: ptro_gen_valor_decimales,
					            },
					        },
					        {
					            caption: "Detalle",
					            dataField: "StrDescripcion",
					            visible: false
					        }
                        ]
                    });
                })
            }
        }
    });

    LimpiarGridConciliacion();

    function LimpiarGridConciliacion() {

        $("#gridConciliacion").dxDataGrid({
            dataSource: "",
            showBorders: true,
            columns: [
					{
					    caption: "Dcto E",
					    dataField: "StrDocumentoE",
					},
					{
					    caption: "Dcto Mov",
					    dataField: "StrDocumentoM",
					},
					{
					    caption: "Fecha",
					    dataField: "DatFecha",
					    dataType: "date",
					    format: "yyyy-MM-dd",
					},
					{
					    caption: "Tipo",
					    dataField: "IntTipoRecibo",
					},
					{
					    caption: "Doc",
					    dataField: "IntRecibo",
					},
					{
					    caption: "Forma Cruce",
					    dataField: "StrDetalle",
					},
					{
					    caption: "Valor Extracto",
					    dataField: "IntExtracto",
					},
					{
					    caption: "Valor Movimiento",
					    dataField: "IntValor",
					},
					{
					    caption: "Diferencia",
					    dataField: "IntDiferencia",
					},
					{
					    caption: "Detalle",
					    dataField: "StrDescripcion",
					    visible: false
					}

            ]
        });

    }

});

const listaOrdenConciliacion = [{
    Codigo: "Fecha",
    Descripcion: 'Fecha',
}, {
    Codigo: "Vr Extracto",
    Descripcion: 'Vr Extracto',
}, {
    Codigo: "Vr Mvto",
    Descripcion: 'Vr Mvto',
}, {
    Codigo: "Ninguno",
    Descripcion: 'Ninguno',
}];
