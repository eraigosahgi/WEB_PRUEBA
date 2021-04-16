//Controlador de gestión de el formulario Liquidar Periodo
app.controller('GestionLiquidarPeriodoController', function GestionLiquidarPeriodoController($scope, $rootScope, $location, SrvComboTabla) {


    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Proceso de Liquidación de Nómina");
    $('#lblRutaPagina').text("Liquidación");

    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Banco',
        Nombre: 'Banco',
        urlapi: '/api/Bancos/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 0,
        LargoCodigo: 3,
        LargoTexto: 9,
    }).then(function (Datos) {
        $scope.txtMaestroLiquidarPeriodo_Banco = Datos;
        setTimeout(function () {
            $("#txt_filtro_Banco").focus();
        }, 1000);
    });

    SrvComboTabla.ObtenerFiltro({
        Nombre: 'FormaPago',
        Titulo: 'FormaPago',
        urlapi: '/api/FormasPago/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 1,
        LargoCodigo: 3,
        LargoTexto: 9,
    }).then(function (Datos) {
        $scope.txtMaestroLiquidarPeriodo_FormaDePago = Datos;
    });

    SrvComboTabla.ObtenerFiltro({
        Nombre: 'Empleado',
        Titulo: 'Empleado',
        urlapi: '/api/Empleados/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 2,
        LargoCodigo: 3,
        LargoTexto: 9,
    }).then(function (Datos) {
        $scope.txtMaestroLiquidarPeriodo_Empleado = Datos;
    });

    //Botón Liquidar
    $("#BtnLiquidarPeriodo").dxButton({
        tabIndex: 3,
        text: "Liquidar",
        type: "default"
    });


    $("#BtnEliminaLiquidación").dxButton({
        tabIndex: 4,
        icon: "close",
        text: "Elimina Liquidación",
        type: "normal"
    });


});
