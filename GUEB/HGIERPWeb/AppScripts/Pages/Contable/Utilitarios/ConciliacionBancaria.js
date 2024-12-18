
//DevExpress.localization.locale(navigator.language);

var Conciliacion = [];
var AgregarConciliacion = false;
var EditarConciliacion = false;
var EliminarConciliacion = false;
var CodigoConciliacionGlobal;
var codpermiso_Conciliacion = "20642";


//Controlador de gestión de la Conciliacion
app.controller('GestionConciliacionController', function GestionConciliacionController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvExtracto) {

    var aplicativo = JSON.parse(sessionStorage.getItem("AplicacionCodigo"));

    var Datos_Conciliacion_StrBanco = '',
        Datos_Conciliacion_SoloDiferencias,
        Datos_Conciliacion_Recalcula = 1,
        Datos_Conciliacion_Orden = 1;

    var ValidarGestionConciliacion = "ValidarGestionConciliacion";
    $("#validacion_Conciliacion").dxValidationSummary(
	{
	    validationGroup: ValidarGestionConciliacion
	});


    CargarListaLookup("/api/Bancos/ConsultarNew?valida_permiso=false", "txtConciliacion_StrBanco", "Bancos", "StrIdBanco", "StrDescripcion", 1);
    $("#txtConciliacion_StrBanco").dxLookup({
        label: "Banco",
        tabIndex: codpermiso_Conciliacion + '1',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            Datos_Conciliacion_StrBanco = e.value;
        },
        onClosed: function (data) {
            var index = $("#txtConciliacion_StrBanco").dxLookup("instance").option().tabIndex;
            if (Datos_Conciliacion_StrBanco != '' && Datos_Conciliacion_StrBanco != null) {
                envia_foco_al_siguiente_campo(Number(index));
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionConciliacion,
        validationRules: [
            {
                type: 'required',
                message: 'Banco requerido(a)'
            },
        ]
    }).dxLookup('instance');


    $('#txtConciliacion_SoloDiferencias').dxCheckBox({
        value: true,
        text: 'Solo diferencias',
        tabIndex: codpermiso_Conciliacion + '3',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Conciliacion_SoloDiferencias = data.value;
        },
    });

    $('#txtConciliacion_Recalcula').dxCheckBox({
        value: true,
        text: 'Recalcula',
        tabIndex: codpermiso_Conciliacion + '4',
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_Conciliacion_Recalcula = data.value;
        },
    });

    CargarListaLookup("", "txtConciliacion_Orden", "", "Codigo", "Descripcion", 1);
    $("#txtConciliacion_Orden").dxLookup({
        placeholder: "",
        label: "Orden",
        tabIndex: codpermiso_Conciliacion + '2',
        items: listaOrdenConciliacion,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        itemTemplate: function (datos) {
            try {
                return datos["Descripcion"];
            } catch (e) { }
        },
        onValueChanged: function (e) {
            // Obtener valor del campo
            Datos_Conciliacion_Orden = e.value;

        },
        onClosed: function (data) {
            var index = $("#txtConciliacion_Orden").dxLookup("instance").option().tabIndex;
            if (Datos_Conciliacion_Orden != '' && Datos_Conciliacion_Orden != null) {
                envia_foco_al_siguiente_campo(Number(index));
            }
        },
    }).dxValidator({
        validationGroup: ValidarGestionConciliacion,
        validationRules: [
            {
                type: 'required',
                message: 'Orden requerido(a)'
            },
        ]
    }).dxLookup('instance');


    $("#BtnConciliacion_Generar").dxButton({
        tabIndex: codpermiso_Conciliacion + '5',
        icon: "check",
        type: 'success',
        text: "Generar",
        validationGroup: ValidarGestionConciliacion,
        onClick: function (e) {

            $("#txtConciliacion_StrBanco").dxLookup({}).dxValidator({
                validationGroup: ValidarGestionConciliacion,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Banco requerido(a)'
                    },
                ]
            }).dxLookup('instance');


            $("#txtConciliacion_Orden").dxLookup({}).dxValidator({
                validationGroup: ValidarGestionConciliacion,
                validationRules: [
                    {
                        type: 'required',
                        message: 'Orden requerido(a)'
                    },
                ]
            }).dxLookup('instance');

            var result = e.validationGroup.validate();
            if (result.isValid) {
                var datos = {
                    banco: Datos_Conciliacion_StrBanco,
                    orden: Datos_Conciliacion_Orden,
                    diferencias: Datos_Conciliacion_SoloDiferencias,
                    recalcula: Datos_Conciliacion_Recalcula,
                    origen: (aplicativo == 23) ? 1 : 2
                }

                SrvExtracto.Conciliar(datos).then(function (resp) {
                    console.log(resp)
                })
            }
        }
    });
  

});

const listaOrdenConciliacion = [{
    Codigo: "Fecha",
    Descripcion: 'Fecha',
}, {
    Codigo: "Vr Extracto",
    Descripcion: 'Vr Extracto',
}, {
    Codigo: "Vr Mvto",
    Descripcion: 'Vr Mvto',
}, {
    Codigo: "Ninguno",
    Descripcion: 'Ninguno',
}];
