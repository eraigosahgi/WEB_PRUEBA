Contabilidad_Storage = [];
AlmacenContabilidad = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Contabilidad_Storage
});

var
Datos_Contabilidad_Grupo,
Datos_Contabilidad_Hgi

app.controller('ContabilidadController', function ContabilidadControllers($scope, $rootScope, $location, SrvContabilidad, SrvComboTabla, SrvListaGenerica, SrvTransacciones) {

    var ValidarGestionContabilidad = "ValidarGestionContabilidad";
    $("#summary_Contabilidad").dxValidationSummary({
	    validationGroup: ValidarGestionContabilidad
	});

    // Transacción
    SrvListaGenerica.ObtenerFiltro({
        Nombre: 'Contabilidad_Transaccion',
        Titulo: 'Transacción',
        urlapi: '/api/Transacciones/ObtenerLista?valida_permiso=false',
        index: 1,
        //Grupo_Validacion: ValidarGestionContabilidad,
        LargoCodigo: 3,
        LargoTexto: 9,
        Campo_Codigo: "IntIdTransaccion",
        Campo_Descripcion: "StrDescripcion",
        EsFiltro: true
    }).then(function (Datos) {
        $scope.TxtContabilidad_Transaccion = Datos;
        setTimeout(function () {
            $("#txt_filtro_Contabilidad_Transaccion").focus();
        }, 1000);
    });

    // Grupo
    $("#txtContabilidad_Grupo").dxNumberBox({
        tabIndex: 2,
        value: 1,
        name: "Contabilidad_Grupo",
        onValueChanged: function (data) {
            Datos_Contabilidad_Grupo = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionContabilidad,
        validationRules: [{
            type: "required",
            message: "Es obligatorio el grupo."
        }]
    });


    $("#txtContabilidad_Hgi").dxRadioGroup({
        items: datos_hgi,
        value: datos_hgi[0],
        visible: false,
        layout: "Horizontal",
        tabIndex: 1,
        onValueChanged: function (data) {
            Datos_Contabilidad_Hgi = data.value;
        }
    });


    $("#BtnContabilidad_Generar").dxButton({
        tabIndex: 3,
        text: "Generar",
        icon: "save",
        type: "default",
        validationGroup: ValidarGestionContabilidad,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                {
                    if (txt_hgi_Contabilidad_Transaccion == "") {

                        txt_hgi_Contabilidad_Transaccion = "*";
                    }
                    if (Datos_Contabilidad_Grupo == undefined) {

                        Datos_Contabilidad_Grupo = 1;

                    }

                    SrvContabilidad.Obtener(txt_hgi_Contabilidad_Transaccion, Datos_Contabilidad_Grupo).then(function (data) {
                        LoadSwalBasic('success', 'Notificación', 'Proceso finalizado.', 'btn btn-success', 'Aceptar');

                    });


                }


            }
        }
    });


});


var datos_hgi = ["Hgi"];