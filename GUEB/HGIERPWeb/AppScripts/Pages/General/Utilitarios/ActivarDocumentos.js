ActivarDocumentos_Storage = [];
AlmacenActivarDocumentos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: ActivarDocumentos_Storage
});

var CodigoActivarDocumentosGlobal;


//Controlador de gestión del Activar Documentos
app.controller('ActivarDocumentosController', function ActivarDocumentosController($scope, $rootScope, $location, SrvComboTabla, SrvActivarDocumentos) {

    var
    Datos_ActivarDocumentos_DocPagos,
    Datos_ActivarDocumentos_DocumentoI,
    Datos_ActivarDocumentos_DocumentoF;

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Activación de Documentos");
    $('#lblRutaPagina').text("Activar");


    var GrupoValidarActivarDocumentos = "ValidarGestionActivarDocumentos";
    $("#summary_ActivarDocumentos").dxValidationSummary(
	{
	    validationGroup: GrupoValidarActivarDocumentos
	});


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
            });
        }
    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Transacción',
        Nombre: 'Transaccion',
        urlapi: 'api/Transacciones/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 1,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarActivarDocumentos,
    }).then(function (Datos) {
        $scope.txtActivarDocumentos_Transaccion = Datos;
    });


    $("#txtActivarDocumentos_DocumentoI").dxTextBox({
        tabIndex: 2,
        onValueChanged: function (data) {
          Datos_ActivarDocumentos_DocumentoI = data.value;
        } ,
        onKeyDown: function (data) {
            if (data.event.key == "Enter") {
                $("#txtActivarDocumentos_DocumentoF").dxTextBox({ value: Datos_ActivarDocumentos_DocumentoI });
            }
        }

    });


    $("#txtActivarDocumentos_DocumentoF").dxTextBox({
        tabIndex: 3,
        name: "documentoF",
        onValueChanged: function (data) {
            Datos_ActivarDocumentos_DocumentoF = data.value;
        }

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