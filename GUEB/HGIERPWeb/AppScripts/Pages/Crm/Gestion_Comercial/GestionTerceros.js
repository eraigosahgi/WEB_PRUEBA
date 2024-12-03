//DevExpress.localization.locale(navigator.language);

var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoGestionTercerosGlobal;
var codpermiso_GestionTerceros = 2710222;

//Controlador para gestión de terceros
app.controller('GestionGestionTercerosController', function GestionGestionTercerosController($scope, $rootScope, $location, SrvComboTabla, SrvListaGenerica, SrvGestionTerceros) {

    CargarListaLookup("/api/Terceros/Obtener?valida_permiso=false", "txtGestionTerceros_Tercero", "Terceros", "StrIdTercero", "StrNombre", 1);
    $('#txtGestionTerceros_Tercero').dxLookup({
        label: "Tercero",
        tabIndex: codpermiso_GestionTerceros + 1,
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (data) {
            // Obtener valor campo
            Datos_GestionTerceros_Tercero = data.value;
        },
    });

});
