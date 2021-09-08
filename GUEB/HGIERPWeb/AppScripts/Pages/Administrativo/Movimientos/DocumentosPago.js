var Agregar = false;
var Editar = false;
var Eliminar = false;

DocumentosPago_Storage = [];
AlmacenDocumentosPago = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: DocumentosPago_Storage
});

//var
//Datos_DocumentosPago_Bodega,
//Datos_DocumentosPago_Cantidad,
//Datos_DocumentosPago_Fisico,
//Datos_DocumentosPago_Producto,
//Datos_DocumentosPago_Precio1;


app.controller('DocumentosPagoController', function DocumentosPagoController($scope, $rootScope, $location, SrvComboTabla, SrvDocumentosPago, SrvTerceros, SrvTransacciones) {

    $('#lbltituloPagina').text("Documentos de Pago");
    $('#lblRutaPagina').text("DocumentosPago");


    var ValidarGestionDocumentosPago = "ValidarGestionDocumentosPago";
    $("#summary_Documentos_Pago").dxValidationSummary(
	{
	    validationGroup: ValidarGestionDocumentosPago
	});


    //Campos
    SrvComboTabla.ObtenerFiltro({
        Titulo: "Transacción",
        Nombre: 'DocumentosPago_Transaccion',
        urlapi: '/api/Transacciones/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 0,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: ValidarGestionDocumentosPago
    }).then(function (Datos) {
        $scope.TxtDocumentosPago_Transaccion = Datos;
        setTimeout(function () {
            $("#txt_filtro_DocumentosPago_Transaccion").focus();
        }, 500)
    });


    SrvComboTabla.ObtenerFiltro({
        Titulo: "Tercero",
        Nombre: 'DocumentosPago_Tercero',
        urlapi: '/api/Terceros/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 1,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: ValidarGestionDocumentosPago
    }).then(function (Datos) {
        $scope.TxtDocumentosPago_Tercero = Datos;
    })


    $("#TxtDocumentosPago_Fecha").dxDateBox({
        type: "date",
        pickerType: "calendar",
    });


    $("#TxtDocumentosPago_F_Pago").dxDateBox({
        type: "date",
        pickerType: "calendar",
    });




});






