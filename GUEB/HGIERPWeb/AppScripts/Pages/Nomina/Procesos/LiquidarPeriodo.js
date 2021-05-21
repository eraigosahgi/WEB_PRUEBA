LiquidarPeriodo_Storage = [];
AlmacenLiquidarPeriodo = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: LiquidarPeriodo_Storage
});

var CodigoLiquidarPeriodoGlobal;

Proceso = "Liquidar";


//Controlador de gestión del LiquidarPeriodo
app.controller('GestionLiquidarPeriodoController', function GestionLiquidarPeriodoController($scope, $rootScope, $location, SrvComboTabla, SrvLiquidarPeriodo) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Proceso de Liquidación de Nómina");
    $('#lblRutaPagina').text("Liquidación");


    var GrupoValidarLiquidarPeriodoGestion = "ValidarGestionLiquidarPeriodo";
    $("#summary_LiquidarPeriodo").dxValidationSummary(
	{
	    validationGroup: GrupoValidarLiquidarPeriodoGestion
	});


    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Banco',
        Nombre: 'Banco',
        urlapi: 'api/Bancos/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 0,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarLiquidarPeriodoGestion,
    }).then(function (Datos) {
        $scope.txtMaestroLiquidarPeriodo_Banco = Datos;
        setTimeout(function () {
            $("#txt_filtro_Banco").focus();
        }, 1000);
    });


    SrvComboTabla.ObtenerFiltro({
        Nombre: 'FormaPago',
        urlapi: '/api/FormasPago/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 1,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarLiquidarPeriodoGestion,
    }).then(function (Datos) {
        $scope.txtMaestroLiquidarPeriodo_FormaDePago = Datos;
    });


    SrvComboTabla.ObtenerFiltro({
        Nombre: 'Empleado',
        urlapi: '/api/Empleados/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 2,
        LargoCodigo: 3,
        LargoTexto: 9,
        EsFiltro: true
    }
	).then(function (Datos) {
	    $scope.txtMaestroLiquidarPeriodo_Empleado = Datos;
	});


    //Botón guardar
    $("#BtnLiquidarPeriodo").dxButton({
        tabIndex: 3,
        text: "Liquidar",
        type: "default",
        validationGroup: GrupoValidarLiquidarPeriodoGestion,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                LiquidarPeriodo();
            }
        }

    });

    $("#BtnEliminaLiquidacion").dxButton({
        tabIndex: 4,
        text: "Elimina Liquidación",
        icon: "close",
        validationGroup: GrupoValidarLiquidarPeriodoGestion,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                LoadSwalConfirm('error', 'Eliminar', '¿Está seguro de eliminar la liquidación del periodo?' + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarPeriodo);
            }
        }

    });


    $rootScope.EliminarPeriodo = function (Periodo) {
        SrvLiquidarPeriodo.Eliminar(txt_hgi_Banco, txt_hgi_FormaPago, txt_hgi_Empleado).then(function (dato) {
            AlmacenLiquidarPeriodo.push([{
                type: "remove",
                key: Periodo
            }]);
        });
    }

    function LiquidarPeriodo() {
        //Nuevo
        if (Proceso == "Liquidar") {
    
            var ObjLiquidarPeriodo = ({

                banco: txt_hgi_Banco,
                forma_pago: txt_hgi_FormaPago,
                empleado: txt_hgi_Empleado,
                //IdSeguridad: CodigoLiquidarPeriodoGlobal


            });

            SrvLiquidarPeriodo.LiquidarPeriodo(txt_hgi_Banco, txt_hgi_FormaPago, txt_hgi_Empleado).then(function (data) {

                //var LiquidarPeriodo = [{

                //    banco: data.banco,
                //    forma_pago: data.forma_pago,
                //    empleado: data.empleado,
                //    //IdSeguridad: data.IdSeguridad

                //}];


                //CodigoLiquidarPeriodoGlobal = data.IdSeguridad;
                //$rootScope.CargarLiquidarPeriodo(LiquidarPeriodo);


                LoadSwalBasic('success', 'Notificación', 'Se liquidó correctamente.', 'btn btn-success', 'Aceptar');

            }, function (response) {
                //$('#txtLiquidarPeriodo_Id').focus();
            });
        }


    }


    Proceso = "Liquidar";
    $('.validation-summary-errors').remove();




});

