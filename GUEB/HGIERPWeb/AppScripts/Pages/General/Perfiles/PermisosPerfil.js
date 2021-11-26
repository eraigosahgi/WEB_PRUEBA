PermisosPerfil_Storage = [];
AlmacenPermisosPerfil = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: PermisosPerfil_Storage
});


var
CodigoPermisosPerfilGlobal


app.controller('PermisosPerfilConsultaController', function PermisosPerfilConsultaController($scope, $rootScope, $location, SrvComboTabla, SrvPermisosPerfil) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Permisos X Perfil");
    $('#lblRutaPagina').text("Permisos X Perfil");


    var GrupoValidarPermisosPerfil = "ValidarGestionPermisosPerfil";
    $("#summary_PermisosPerfil").dxValidationSummary(
	{
	    validationGroup: GrupoValidarPermisosPerfil
	});


    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Perfil',
        Nombre: 'Perfil',
        urlapi: '/api/Perfiles/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 1,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarPermisosPerfil,
    }).then(function (Datos) {
        $scope.PermisosPerfil_Perfil = Datos;
        setTimeout(function (e) {
            $("#txt_filtro_Perfil").focus();
        }, 100);
    });



    $("#BtnGuardarPermisosPerfil").dxButton({
        tabIndex: 1,
        text: "Guardar",
        type: "success",
    });












});









