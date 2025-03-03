ActivarDocumentos_Storage = [];
AlmacenActivarDocumentos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: ActivarDocumentos_Storage
});

var CodigoActivarDocumentosGlobal;

var
Datos_ActivarDocumentos_DocPagos = 1,
Datos_ActivarDocumentos_Transaccion,
Datos_ActivarDocumentos_DocumentoI,
Datos_ActivarDocumentos_DocumentoF;

//Controlador de gestión del Activar Documentos
app.controller('ActivarDocumentosController', function ActivarDocumentosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvActivarDocumentos) {

    var GrupoValidarActivarDocumentos = "ValidarGestionActivarDocumentos";
    $("#summary_ActivarDocumentos").dxValidationSummary({
	    validationGroup: GrupoValidarActivarDocumentos
	});

    // Documentos / Pagos
    $("#txtActivarDocumentos_Documentos_Pagos").dxRadioGroup({
        value: Datos_ActivarDocumentos_DocPagos,
        tabIndex: 0,
        items: documentos_pagos,
        layout: "horizontal",
        displayExpr: "Descripcion",
        valueExpr: "Codigo",
        onValueChanged: function (data) {
            Datos_ActivarDocumentos_DocPagos = data.value;
        }, onContentReady: function (e) {
            $('#txtActivarDocumentos_Documentos_Pagos').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    setTimeout(function (e) {
                        $("#txt_filtro_Transaccion").focus();
                    }, 300);

                }
            })
        }
    });

    // Transacción
    CargarListaLookup("api/Transacciones/ObtenerLista?valida_permiso=false", "txtActivarDocumentos_Transaccion", "Transacción", "IntIdTransaccion", "StrDescripcion", 1);
    $("#txtActivarDocumentos_Transaccion").dxLookup({
        label: "Transacción",
        tabIndex: 1,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {

            Datos_ActivarDocumentos_Transaccion = e.value;

            if (Datos_ActivarDocumentos_Transaccion == undefined || Datos_ActivarDocumentos_Transaccion == '') {
                $('#txtActivarDocumentos_Transaccion').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarActivarDocumentos,
                    validationRules: [{
                        type: "required",
                        message: "Debe indicar la transacción"
                    }]
                });
            } 
        },
    }).dxValidator({
        validationGroup: GrupoValidarActivarDocumentos,
        validationRules: [{
            type: "required",
            message: "Debe indicar la transacción"
        }]
    });

    // Documento I.
    $("#txtActivarDocumentos_DocumentoI").dxTextBox({
        label: "Documento I",
        tabIndex: 2,
        Nombre: "Documento_I",
        onValueChanged: function (data) {
            Datos_ActivarDocumentos_DocumentoI = data.value

            if (Datos_ActivarDocumentos_DocumentoI == '' || Datos_ActivarDocumentos_DocumentoI == null || Datos_ActivarDocumentos_DocumentoI.length > 50) {
                $('#txtActivarDocumentos_DocumentoI').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarActivarDocumentos,
                    validationRules: [{
                        type: "required",
                        message: "Debe indicar el código inicial"
                    }, {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Código inicial no puede ser mayor a 50 caracteres"
                    }]
                });
            }
        }
    }).dxValidator({
        validationGroup: GrupoValidarActivarDocumentos,
        validationRules: [{
            type: "required",
            message: "Debe indicar el código inicial"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Código inicial no puede ser mayor a 50 caracteres"
        }]
    });

    // Documento F.
    $("#txtActivarDocumentos_DocumentoF").dxTextBox({
        label: "Documento F",
        tabIndex: 3,
        name: "documentoF",
        onValueChanged: function (data) {
            Datos_ActivarDocumentos_DocumentoF = data.value;

            if (Datos_ActivarDocumentos_DocumentoF == '' || Datos_ActivarDocumentos_DocumentoF == null || Datos_ActivarDocumentos_DocumentoF.length > 50) {
                $('#txtActivarDocumentos_DocumentoF').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarActivarDocumentos,
                    validationRules: [{
                        type: "required",
                        message: "Debe indicar el código final"
                    }, {
                        type: "stringLength",
                        max: 50,
                        min: 1,
                        message: "Código final no puede ser mayor a 50 caracteres"
                    }]
                });
            }
        },
        onFocusIn: function (data) {
            $("#txtActivarDocumentos_DocumentoF").dxTextBox({ value: Datos_ActivarDocumentos_DocumentoI });
        },

    }).dxValidator({
        validationGroup: GrupoValidarActivarDocumentos,
        validationRules: [{
            type: "required",
            message: "Debe indicar el código final"
        }, {
            type: "stringLength",
            max: 50,
            min: 1,
            message: "Código final no puede ser mayor a 50 caracteres"
        }]
    });

    //Botón guardar
    $("#BtnActivarDocumentos_Aceptar").dxButton({
        tabIndex: 4,
        icon: "save",
        text: "Aceptar",
        type: "default",
        validationGroup: GrupoValidarActivarDocumentos,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                ActivarDocumento();
            }
        }

    });

    Proceso = "Activar";
    $('.validation-summary-errors').remove();

    function ActivarDocumento() {
        //Nuevo
        if (Proceso == "Activar") {

            SrvActivarDocumentos.Activar(Datos_ActivarDocumentos_DocPagos, Datos_ActivarDocumentos_Transaccion, Datos_ActivarDocumentos_DocumentoI, Datos_ActivarDocumentos_DocumentoF).then(function (data) {
                LoadSwalBasic('success', 'Notificación', 'Proceso Finalizado', 'btn btn-success', 'Aceptar');

            }, function (response) {
            });
        }

    }

});

var documentos_pagos = [
     { Codigo: 1, Descripcion: 'Documentos', },
     { Codigo: 2, Descripcion: 'Pagos', }
];