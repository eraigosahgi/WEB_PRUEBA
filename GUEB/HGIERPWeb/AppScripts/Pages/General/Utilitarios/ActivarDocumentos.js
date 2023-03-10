ActivarDocumentos_Storage = [];
AlmacenActivarDocumentos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: ActivarDocumentos_Storage
});

var CodigoActivarDocumentosGlobal;

var
Datos_ActivarDocumentos_DocPagos,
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
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Transacción',
        Nombre: 'Transaccion',
        urlapi: 'api/Transacciones/ObtenerLista?valida_permiso=false',
        ValidarVacio: true,
        index: 1,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "IntIdTransaccion",
        Campo_Descripcion: "StrDescripcion",
        Grupo_Validacion: GrupoValidarActivarDocumentos,
    }).then(function (Datos) {
        $scope.txtActivarDocumentos_Transaccion = Datos;
    });

    // Documento I.
    $("#txtActivarDocumentos_DocumentoI").dxTextBox({
        tabIndex: 2,
        Nombre: "Documento_I",
        onValueChanged: function (data) {
            Datos_ActivarDocumentos_DocumentoI = data.value;

        }
    });

    // Documento F.
    $("#txtActivarDocumentos_DocumentoF").dxTextBox({
        tabIndex: 3,
        name: "documentoF",
        onValueChanged: function (data) {
            Datos_ActivarDocumentos_DocumentoF = data.value;
        },
        onFocusIn: function (data) {
            $("#txtActivarDocumentos_DocumentoF").dxTextBox({ value: Datos_ActivarDocumentos_DocumentoI });
        },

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

            SrvActivarDocumentos.Activar(Datos_ActivarDocumentos_DocPagos, txt_hgi_Transaccion, Datos_ActivarDocumentos_DocumentoI, Datos_ActivarDocumentos_DocumentoF).then(function (data) {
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