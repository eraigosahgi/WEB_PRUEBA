LiquidarPeriodo_Storage = [];
AlmacenLiquidarPeriodo = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: LiquidarPeriodo_Storage
});

var CodigoLiquidarPeriodoGlobal;

ProcesoLP = "Liquidar";

//Controlador de gestión del LiquidarPeriodo
app.controller('GestionLiquidarPeriodoController', function GestionLiquidarPeriodoController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvLiquidarPeriodo) {

    var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
    if (lista_modulos != undefined || lista_modulos != null) {

        for (var i = 0; i < lista_modulos.length; i++) {
            if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                break;
            }
        }
        setTimeout(function (e) {
            $rootScope.ValidaEdicionAplicativoLiqPeriodo($rootScope.Edicion);
        }, 1000);
    }

    //Validar Edición
    $rootScope.ValidaEdicionAplicativoLiqPeriodo = function (edicion) {
        $scope.Edicion = edicion;
        //Controlar Tab según la edición del aplicativo		
        switch (edicion) {
            case -1: //Happgi Lite	
                $("#txtMaestroLiquidarPeriodo_Banco").dxLookup({ tabIndex: 3031101 });
                $("#txtMaestroLiquidarPeriodo_FormaDePago").dxLookup({ tabIndex: 3031102 });
                $("#txtMaestroLiquidarPeriodo_Empleado").dxLookup({ tabIndex: 3031103 });
                $("#BtnLiquidarPeriodo").dxButton({ tabIndex: 3031104 });
  

                $("#txtMaestroLiquidarPeriodo_Sucursal").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtMaestroLiquidarPeriodo_Ccosto").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtMaestroLiquidarPeriodo_Subccosto").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                break;

            case 1://Happgi Plus
                $("#txtMaestroLiquidarPeriodo_Banco").dxLookup({ tabIndex: 3031101 });
                $("#txtMaestroLiquidarPeriodo_FormaDePago").dxLookup({ tabIndex: 3031102 });
                $("#txtMaestroLiquidarPeriodo_Empleado").dxLookup({ tabIndex: 3031103 });
                $("#BtnLiquidarPeriodo").dxButton({ tabIndex: 3031104 });


                $("#txtMaestroLiquidarPeriodo_Sucursal").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtMaestroLiquidarPeriodo_Ccosto").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtMaestroLiquidarPeriodo_Subccosto").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                break;

            case 3://ERP Web
                $("#txtMaestroLiquidarPeriodo_Banco").dxLookup({ tabIndex: 3031101 });
                $("#txtMaestroLiquidarPeriodo_FormaDePago").dxLookup({ tabIndex: 3031102 });
                $("#txtMaestroLiquidarPeriodo_Empleado").dxLookup({ tabIndex: 3031103 });
                $("#txtMaestroLiquidarPeriodo_Sucursal").dxLookup({ tabIndex: 3031104 });
                $("#txtMaestroLiquidarPeriodo_Ccosto").dxLookup({ tabIndex: 3031105 });
                $("#txtMaestroLiquidarPeriodo_Subccosto").dxLookup({ tabIndex: 3031106 });
                $("#BtnLiquidarPeriodo").dxButton({ tabIndex: 3031107 });
                break;

            default:
                break;
        }

        envia_foco_al_siguiente_campo(3031100);


    }

    var GrupoValidarLiquidarPeriodoGestion = "ValidarGestionLiquidarPeriodo";
    $("#summary_LiquidarPeriodo").dxValidationSummary({
        validationGroup: GrupoValidarLiquidarPeriodoGestion
    });

    var Datos_LiquidarPeriodo_Banco = "";
    var Datos_LiquidarPeriodo_Formapago = "";
    var Datos_LiquidarPeriodo_Empleado = "*";
    var Datos_LiquidarPeriodo_Sucursal = "*";
    var Datos_LiquidarPeriodo_Ccosto = "*";
    var Datos_LiquidarPeriodo_SubCcosto = "*";



    // Banco
    CargarListaLookupC("api/Bancos/ConsultarNew?valida_permiso=false", "txtMaestroLiquidarPeriodo_Banco", "Bancos", "StrIdBanco", "StrDescripcion", 1);
    $("#txtMaestroLiquidarPeriodo_Banco").dxLookup({
        label: "Banco",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_LiquidarPeriodo_Banco = e.value;

            if (Datos_LiquidarPeriodo_Banco == '' || Datos_LiquidarPeriodo_Banco == null) {
                $('#txtMaestroLiquidarPeriodo_Banco').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarLiquidarPeriodoGestion,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar Banco."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarLiquidarPeriodoGestion,
        validationRules: [{
            type: "required",
            message: "Debe seleccionar Banco."
        }]
    });

    // Forma de pago
    CargarListaLookupC("/api/FormasPago/ConsultarNew?valida_permiso=false", "txtMaestroLiquidarPeriodo_FormaDePago", "Formas de Pago", "IntIdFormaPago", "StrDescripcion", 1);
    $("#txtMaestroLiquidarPeriodo_FormaDePago").dxLookup({
        label: "Forma de pago",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_LiquidarPeriodo_Formapago = e.value;

            if (Datos_LiquidarPeriodo_Formapago == '' || Datos_LiquidarPeriodo_Formapago == null) {
                $('#txtMaestroLiquidarPeriodo_FormaDePago').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarLiquidarPeriodoGestion,
                    validationRules: [{
                        type: "required",
                        message: "Debe seleccionar Forma de pago."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarLiquidarPeriodoGestion,
        validationRules: [{
            type: "required",
            message: "Debe seleccionar Forma de pago."
        }]
    });

    CargarListaLookupC("/api/Empleados/ConsultarNew?valida_permiso=false", "txtMaestroLiquidarPeriodo_Empleado", "Empleados", "StrIdEmpleado", "StrNombre", 1);
    $("#txtMaestroLiquidarPeriodo_Empleado").dxLookup({
        value: '*',
        label: "Empleado",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        clearButtonText: 'Todos',
        placeholder: "Todos",
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_LiquidarPeriodo_Empleado = e.value;
        },
        fieldTemplate: function (datos) {
            try {
                // Mostrar texto Todos si la lista está vacía
                if (datos == null) {
                    $('#txtMaestroLiquidarPeriodo_Empleado > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('Todos');
                } else {
                    return datos.StrNombre;
                }
            } catch (e) { }
        },
    }).dxLookup('instance');


    CargarListaLookupC("/api/Sucursales/ConsultarNew?valida_permiso=false", "txtMaestroLiquidarPeriodo_Sucursal", "Sucursales", "StrIdSucursal", "StrDescripcion", 1);
    $("#txtMaestroLiquidarPeriodo_Sucursal").dxLookup({
        value: '*',
        label: "Sucursal",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        clearButtonText: 'Todos',
        placeholder: "Todos",
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_LiquidarPeriodo_Sucursal = e.value;
        },
        fieldTemplate: function (datos) {
            try {
                // Mostrar texto Todos si la lista está vacía
                if (datos == null) {
                    $('#txtMaestroLiquidarPeriodo_Sucursal > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('Todos');
                } else {
                    return datos.StrNombre;
                }
            } catch (e) { }
        },
    }).dxLookup('instance');

    CargarListaLookupC("/api/CentrosCostos/ConsultarNew?valida_permiso=false", "txtMaestroLiquidarPeriodo_Ccosto", "Centros de Costo", "StrIdCCosto", "StrDescripcion", 1);
    $("#txtMaestroLiquidarPeriodo_Ccosto").dxLookup({
        value: '*',
        label: "Centro de Costo",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        clearButtonText: 'Todos',
        placeholder: "Todos",
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_LiquidarPeriodo_Ccosto = e.value;
        },
        fieldTemplate: function (datos) {
            try {
                // Mostrar texto Todos si la lista está vacía
                if (datos == null) {
                    $('#txtMaestroLiquidarPeriodo_Ccosto > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('Todos');
                } else {
                    return datos.StrNombre;
                }
            } catch (e) { }
        },
    }).dxLookup('instance');


    CargarListaLookupC("/api/SubCentrosCostos/ConsultarNew?valida_permiso=false", "txtMaestroLiquidarPeriodo_Subccosto", "Subcentros de Costo", "StrIdSubCCosto", "StrDescripcion", 1);
    $("#txtMaestroLiquidarPeriodo_Subccosto").dxLookup({
        value: '*',
        label: "Subcentro de Costo",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        clearButtonText: 'Todos',
        placeholder: "Todos",
        onValueChanged: function (e) {
            // Obtener valor campo
            Datos_LiquidarPeriodo_SubCcosto = e.value;
        },
        fieldTemplate: function (datos) {
            try {
                // Mostrar texto Todos si la lista está vacía
                if (datos == null) {
                    $('#txtMaestroLiquidarPeriodo_Subccosto > div.dx-lookup-field-wrapper > div.dx-lookup-field').text('Todos');
                } else {
                    return datos.StrNombre;
                }
            } catch (e) { }
        },
    }).dxLookup('instance');


    //Botón guardar
    $("#BtnLiquidarPeriodo").dxButton({
        tabIndex: 1,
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
        tabIndex: 1,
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
        SrvLiquidarPeriodo.Eliminar(Datos_LiquidarPeriodo_Banco, Datos_LiquidarPeriodo_Formapago, Datos_LiquidarPeriodo_Sucursal, Datos_LiquidarPeriodo_Ccosto, Datos_LiquidarPeriodo_SubCcosto, Datos_LiquidarPeriodo_Empleado).then(function (dato) {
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
            if (Datos_LiquidarPeriodo_Empleado === null || Datos_LiquidarPeriodo_Empleado === "") {
                Datos_LiquidarPeriodo_Empleado = "*";
            }

            SrvLiquidarPeriodo.LiquidarPeriodo(Datos_LiquidarPeriodo_Banco, Datos_LiquidarPeriodo_Formapago, Datos_LiquidarPeriodo_Empleado).then(function (data) {
                LoadSwalBasic('success', 'Notificación', 'Proceso Finalizado', 'btn btn-success', 'Aceptar');
            }, function (response) { });
        }
    }

    ProcesoLP = "Liquidar";
    $('.validation-summary-errors').remove();
});

