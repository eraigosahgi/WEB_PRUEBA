LiquidarPeriodo_Storage = [];
AlmacenLiquidarPeriodo = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: LiquidarPeriodo_Storage
});

var CodigoLiquidarPeriodoGlobal;

ProcesoLP = "Liquidar";

//Controlador de gestión del LiquidarPeriodo
app.controller('GestionLiquidarPeriodoController', function GestionLiquidarPeriodoController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvLiquidarPeriodo) {

    var GrupoValidarLiquidarPeriodoGestion = "ValidarGestionLiquidarPeriodo";
    $("#summary_LiquidarPeriodo").dxValidationSummary({
	    validationGroup: GrupoValidarLiquidarPeriodoGestion
	});

    // Banco
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Banco',
        Nombre: 'Banco',
        urlapi: 'api/Bancos/ConsultarNew?valida_permiso=false',
        ValidarVacio: true,
        index: 0,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "StrIdBanco",
        Campo_Descripcion: "StrDescripcion",
        Grupo_Validacion: GrupoValidarLiquidarPeriodoGestion,
    }).then(function (Datos) {
        $scope.txtMaestroLiquidarPeriodo_Banco = Datos;
        setTimeout(function () {
            $("#txt_filtro_Banco").focus();
        }, 1000);
    });

    // Forma de pago
    SrvListaGenerica.ObtenerFiltro({
        Titulo: 'Forma de pago',
        Nombre: 'txtMaestroLiquidarPeriodo_FormaDePago',
        urlapi: '/api/FormasPago/ConsultarNew?valida_permiso=false',
        ValidarVacio: true,
        index: 1,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "IntIdFormaPago",
        Campo_Descripcion: "StrDescripcion",
        Grupo_Validacion: GrupoValidarLiquidarPeriodoGestion,
    }).then(function (Datos) {
        $scope.txtMaestroLiquidarPeriodo_FormaDePago = Datos;
    });

    // Empleado
    //SrvListaGenerica.ObtenerFiltro({
    //    Titulo: 'Empleado',
    //    Nombre: 'Empleado',
    //    urlapi: '/api/Empleados/ConsultarNew?valida_permiso=false',
    //    ValidarVacio: true,
    //    index: 2,
    //    LargoCodigo: 3,
    //    LargoTexto: 9,
    //    Campo_Codigo: "StrIdEmpleado",
    //    Campo_Descripcion: "StrNombre",
    //    EsFiltro: true
    //}).then(function (Datos) {
	//    $scope.txtMaestroLiquidarPeriodo_Empleado = Datos;
    //});
    CargarListaLookupGen("/api/Empleados/ConsultarNew?valida_permiso=false", "txtMaestroLiquidarPeriodo_Empleado", "Empleado", "StrIdEmpleado", "StrNombre", 2, "", "", "TODOS");
    $("#txt_lista_txtMaestroLiquidarPeriodo_Empleado").dxLookup({ value: '*' });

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
                LoadSwalConfirm('error', 'Eliminar', '¿Está seguro de eliminar la liquidación del periodo?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarPeriodo);
            }
        }
    });

    $rootScope.EliminarPeriodo = function (Periodo) {
        SrvLiquidarPeriodo.Eliminar(txt_hgi_Banco, txt_hgi_txtMaestroLiquidarPeriodo_FormaDePago, '*', '*', '*', txt_hgi_txtMaestroLiquidarPeriodo_Empleado).then(function (dato) {
            AlmacenLiquidarPeriodo.push([{
                type: "remove",
                key: Periodo
            }]);
            LoadSwalBasic('success', 'Notificación', 'Liquidación Eliminada', 'btn btn-success', 'Aceptar');
        });
    }

    // Función para liquidar periodo
    function LiquidarPeriodo() {
        //Nuevo
        if (ProcesoLP == "Liquidar") {
            
            // Validar
            if (txt_hgi_txtMaestroLiquidarPeriodo_Empleado === null || txt_hgi_txtMaestroLiquidarPeriodo_Empleado === "") {
                txt_hgi_txtMaestroLiquidarPeriodo_Empleado = "*";
            }

            SrvLiquidarPeriodo.LiquidarPeriodo(txt_hgi_Banco, txt_hgi_txtMaestroLiquidarPeriodo_FormaDePago, txt_hgi_txtMaestroLiquidarPeriodo_Empleado).then(function (data) {
                LoadSwalBasic('success', 'Notificación', 'Proceso Finalizado', 'btn btn-success', 'Aceptar');
            }, function (response) {});
        }
    }

    ProcesoLP = "Liquidar";
    $('.validation-summary-errors').remove();
});

