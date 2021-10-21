ActivarDocumentos_Storage = [];
AlmacenActivarDocumentos = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: ActivarDocumentos_Storage
});

var CodigoActivarDocumentosGlobal;

var Datos_ActivarDocumentos,

Proceso = "Activar";


//Controlador de gestión del Activar Documentos
app.controller('ActivarDocumentosController', function ActivarDocumentosController($scope, $rootScope, $location, SrvComboTabla, SrvActivarDocumentos) {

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
            Datos_ActivarDocumentos = data.value;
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


    });


    $("#txtActivarDocumentos_DocumentoF").dxTextBox({
        tabIndex: 3,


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
                //ActivarDocumento();
            }
        }

    });

    Proceso = "Activar";
    $('.validation-summary-errors').remove();


    //function ActivarDocumento() {
    //    //Nuevo
    //    if (Proceso == "Activar") {

    //        SrvActivarPeriodo.ActivarPeriodo(txt_hgi_Banco, txt_hgi_FormaPago, txt_hgi_Empleado).then(function (data) {
    //            LoadSwalBasic('success', 'Notificación', 'Proceso Finalizado', 'btn btn-success', 'Aceptar');

    //        }, function (response) {
    //        });
    //    }

    //}


});

var documentos_pagos = [
     { Codigo: 1, Descripcion: 'Documentos', },
     { Codigo: 0, Descripcion: 'Pagos', }
];