var Agregar = false;
var Editar = false;
var Eliminar = false;

DocumentosPago_Storage = [];
AlmacenDocumentosPago = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: DocumentosPago_Storage
});

var
Datos_DocumentosPago_Fecha,
Datos_DocumentosPago_F_Pago,
Datos_DocumentosPago_Banco,
Datos_DocumentosPago_Pago,
Datos_DocumentosPago_Diferencia,
Datos_DocumentosPago_Observaciones;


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

    $("#TxtDocumentosPago_Documento").dxNumberBox({
        tabIndex: 1,
        name: "Documento",
        onValueChanged: function (data) {
            Datos_DocumentosPago_Banco = data.value;
        },
        //onKeyDown: function (data) {
        //    if (data.event.key == "Enter") {
        //        SrvTomaFisica.ObtenerBodega(txt_hgi_TomaFisica_Bodega, datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd).then(function (response) {
        //            ObtenerBodega(response.Datos);
        //        });
        //    }
        //}

    });


    SrvComboTabla.ObtenerFiltro({
        Titulo: "Tercero",
        Nombre: 'DocumentosPago_Tercero',
        urlapi: '/api/Terceros/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 2,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: ValidarGestionDocumentosPago
    }).then(function (Datos) {
        $scope.TxtDocumentosPago_Tercero = Datos;
    })



    $("#TxtDocumentosPago_Fecha").dxDateBox({
        type: "date",
        tabIndex: 3,
        pickerType: "calendar",
        onValueChanged: function (data) {
            Datos_DocumentosPago_Fecha = data.value;
        }
    });


    $("#TxtDocumentosPago_F_Pago").dxDateBox({
        type: "date",
        tabIndex: 4,
        pickerType: "calendar",
        onValueChanged: function (data) {
            Datos_DocumentosPago_F_Pago = data.value;
        }
    });



    $("#BtnGrabar").dxButton({
        icon: "save",
        text: "Grabar",
        type: "success",
        tabIndex: 5,
        validationGroup: ValidarGestionDocumentosPago,
        //onClick: function (e) {
        //    var result = e.validationGroup.validate();
        //    if (result.isValid) {
        //        GuardarEncabezado();
        //    } else {
        //        abrirModal("modal_Documento_validacion");
        //    }
        //},

    });


    $("#BtnCerrar").dxButton({
        tabIndex: 14,
        icon: "close",
        text: "Cerrar",
        //onClick: function (e) {
        //    $("#PnlgridBancos").show();
        //    $("#PnlGestionBancos").hide();
        //}
    })


    $("#BtnAnular").dxButton({
        tabIndex: 14,
        icon: "cut",
        text: "Anular",
        type: "danger",
        //onClick: function (e) {
        //    $("#PnlgridBancos").show();
        //    $("#PnlGestionBancos").hide();
        //}
    })


    $("#BtnImprimir").dxButton({
        tabIndex: 14,
        icon: "print",
        text: "Imprimir",
        type: "default",
        //onClick: function (e) {
        //    $("#PnlgridBancos").show();
        //    $("#PnlGestionBancos").hide();
        //}
    })



    /*Campos después de las grids*/

    SrvComboTabla.ObtenerFiltro({
        Titulo: "Concepto",
        Nombre: 'DocumentosPago_Concepto',
        urlapi: '/api/ConceptosPago/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 6,
        LargoCodigo: 12,
        LargoTexto: 0,
        Ocultar_Lista: true,
        Grupo_Validacion: "ValidarGestionDocumentosPago"
    }
).then(function (Datos) {
    $scope.TxtDocumentosPago_Concepto = Datos;
});


    SrvComboTabla.ObtenerFiltro({
        Titulo: "Cuenta",
        Nombre: 'DocumentosPago_Cuenta',
        urlapi: '/api/PlanContable/ConsultarPCGA?cuenta_movimiento=true&valida_permiso=false',
        //urlapi2:'/api/PlanContable/ConsultarNIIF?cuenta_movimiento=true&valida_permiso=false',
        ValidarVacio: true,
        index: 7,
        LargoCodigo: 12,
        LargoTexto: 0,
        Ocultar_Lista: true,
        Grupo_Validacion: "ValidarGestionDocumentosPago",
    }
).then(function (Datos) {
    $scope.TxtDocumentosPago_Cuenta = Datos;
});


    SrvComboTabla.ObtenerFiltro({
        Titulo: "Tercero",
        Nombre: 'DocumentosPago_Terceros',
        urlapi: '/api/Terceros/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 8,
        LargoCodigo: 12,
        LargoTexto: 0,
        Ocultar_Lista: true,
        Grupo_Validacion: "ValidarGestionDocumentosPago"
    }
	).then(function (Datos) {
	    $scope.TxtDocumentosPago_Terceros = Datos;
	});


    $("#TxtDocumentosPago_Banco").dxNumberBox({
        tabIndex: 11,
        name: "Banco",
        format: "#,##0.00",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_DocumentosPago_Banco = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionDocumentosPago,
        validationRules: [{
            type: "stringLength",
            max: 50,
            message: "El banco no puede ser mayor a 50 caracteres"
        }]
    });


    $("#TxtDocumentosPago_Pago").dxNumberBox({
        tabIndex: 9,
        name: "Pago",
        format: "#,##0.00",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_DocumentosPago_Pago = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionDocumentosPago,
        validationRules: [{
            type: "stringLength",
            max: 50,
            message: "El pago no puede ser mayor a 50 caracteres"
        }]
    });

    $("#TxtDocumentosPago_Diferencia").dxNumberBox({
        tabIndex: 10,
        name: "Diferencia",
        format: "#,##0.00",
        inputAttr: {
            style: "text-align:right;",
        },
        onValueChanged: function (data) {
            Datos_DocumentosPago_Diferencia = data.value;
        }
    });

    $("#TxtDocumentosPago_Observaciones").dxTextArea({
        tabIndex: 12,
        placeholder: 'Observaciones',
        name: "DocumentosPago_Observaciones",
        onValueChanged: function (data) {
            Datos_DocumentosPago_Observaciones = data.value;
        }
    }).dxValidator({
        validationGroup: ValidarGestionDocumentosPago,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "No está permitido caracteres mayor a 50. "
        }]
    });




    /*GRIDS*/

    //Cargar Grid Movimiento Bancario
    $("#gridMovimiento_Bancario").dxDataGrid({
        dataSource: {
            store: DocumentosPago_Storage,
            reshapeOnPush: true
        },
        onToolbarPreparing: function (e) {
            var dataGrid = e.component;

            e.toolbarOptions.items.unshift({

                location: "after",
                // widget: "dxButton",
                //options: {
                //    //icon: "refresh", elementAttr: { title: "Actualizar" },
                //    //onClick: function () {
                //    //    ObtenerSaldos(idBanco);
                //    //}
                //}
            })
        },


        columns: [


        {
            caption: "Forma Pago",
        },
        {

            //dataField: "Banco",
            caption: "Banco",
        },
        {
            caption: "Doc Ref",

        },
        {
            caption: "Valor",
            //dataField: "SaldoI",
        },
        {
            caption: "Naturaleza",
            //dataField: "SaldoF",
        }

        ]
    });


    //Cargar Grid Cartera
    $("#gridCartera").dxDataGrid({
        dataSource: {
            store: DocumentosPago_Storage,
            reshapeOnPush: true
        },
        onToolbarPreparing: function (e) {
            var dataGrid = e.component;

            e.toolbarOptions.items.unshift({

                location: "after",
                // widget: "dxButton",
                //options: {
                //    //icon: "refresh", elementAttr: { title: "Actualizar" },
                //    //onClick: function () {
                //    //    ObtenerSaldos(idBanco);
                //    //}
                //}
            })
        },


        columns: [


        {
            //dataField: "StridSeguridad",
            caption: "Transacción",

        },
        {
            caption: "Des",
            //dataField: "Ano",
        },
        {
            caption: "Doc",
            //dataField: "Periodo",
        },
        {
            caption: "Doc Ref",
            //dataField: "SaldoI",
        },
        {
            //dataField: "SaldoF",
            caption: "Inmueble",

        }, {
            caption: "Referencia",
            //dataField: "SaldoF",

        }, {
            caption: "Fecha",
            //dataField: "SaldoF",

        }, {
            caption: "Edad",
            //dataField: "SaldoF",

        }, {
            caption: "Valor",
            //dataField: "SaldoF",
        }


        ]
    });

    //Cargar Grid Documentos Pago
    $("#gridDocumentos_Pago").dxDataGrid({
        dataSource: {
            store: DocumentosPago_Storage,
            reshapeOnPush: true
        },
        onToolbarPreparing: function (e) {
            var dataGrid = e.component;

            e.toolbarOptions.items.unshift({

                location: "after",
                // widget: "dxButton",
                //options: {
                //    //icon: "refresh", elementAttr: { title: "Actualizar" },
                //    //onClick: function () {
                //    //    ObtenerSaldos(idBanco);
                //    //}
                //}
            })
        },


        columns: [


        {
            //dataField: "StridSeguridad",
            caption: "Transacción",
        },
        {
            caption: "Número de Documento",
            //dataField: "Ano",
        },
        {
            caption: "Concepto de Pago",
            //dataField: "Periodo",
        },
        {
            caption: "Naturaleza",
            //dataField: "SaldoI",
        },
        {
            caption: "Doc Ref",
            //dataField: "SaldoF",

        }, {
            caption: "Valor",
            //dataField: "SaldoF",
        }

        ]
    });



});






