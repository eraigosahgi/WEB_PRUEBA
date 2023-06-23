
var GrupoValidarRegistroGestion = "GrupoValidarRegistroGestion";

////var app_registro = angular.module("app_registro", ["ngRoute", "AppSrvComboTabla", "AppSrvUnidades", "AppSrvTarifasIva", "AppSrvTarifasImpto1", "AppSrvMonedas", "AppSrvUsuarios", "AppSrvDocumentos", "AppSrvProductos", "AppSrvTransacciones", "AppSrvRegistros", "AppSrvConceptosNotasDIAN", "AppSrvConceptosDocAdicionalDIAN", "AppSrvTerceros", "AppSrvDatosFijos", "AppSrvOpcionesPorUsuario", "AppSrvRegimenTrib", "AppSrvTarifasRetenciones", "AppSrvFormasPago", "AppSrvFEResolucion", "AppSrvPSConfiguraciones", "AppSrvCalendario", "AppSrvDocumentosElectronicos", "AppSrvCiudades", "AppSrvActividadesEconomicas", "AppSrvAyuda", "AppSrvFormatosNet", "AppSrvComprobantes", "AppSrvLicenciamiento", "AppSrvConceptosPago", "AppSrvTiposTerceros", "AppSrvEntidadesFinancieras", "AppSrvTarifasCree", "AppSrvBancos", "AppSrvVendedores", "AppSrvTurnos", "AppSrvEmpleadosContratos", "AppSrvNetos", "AppSrvCalendarioNom", "AppSrvFestivos"]);

//var app_registro = angular.module("app_registro", ["AppSrvComboTabla"]);


app.controller('GestionRegistroController', function GestionRegistroController($scope, $rootScope, $location, SrvComboTabla) {

    $scope.IdRegistro = "";


    $("#summary_Registros").dxValidationSummary(
		{
		    validationGroup: GrupoValidarRegistroGestion
		});


    $("#txtRegistro_Identificacion").dxTextBox({
        tabIndex: 0,
        name: "controltxtRegistro_Identificacion",
        onValueChanged: function (data) {
            Datos_Registro_Identificacion = data.value;
            ConsultarCliente(Datos_Registro_Identificacion);
        }
    }).dxValidator({
        validationGroup: GrupoValidarRegistroGestion,
        validationRules: [{
            type: "required",
            message: "Bebe ingresar la identificación."
        }]
    });

    $('#txtRegistro_Tipo_Id').dxSelectBox({
        tabIndex: 2,
        placeholder: 'Seleccione el tipo de identificación',
        dataSource: tipos_identificacion,
        displayExpr: 'Descripcion',
        valueExpr: 'Codigo',
        readOnly: true,
        searchEnabled: true,
    }).dxValidator({
        validationGroup: GrupoValidarRegistroGestion,
        validationRules: [{
            type: "required",
            message: "Seleccione el tipo de identificación."
        }]

    });

    $("#txtRegistro_DV").dxTextBox({
        tabIndex: 0,
        readOnly: true,
        name: "controltxtRegistro_DV"
    }).dxValidator({
        validationGroup: GrupoValidarRegistroGestion,
        validationRules: [{
            type: "required",
            message: "Bebe ingresar la identificación."
        }]
    });

    $("#txtRegistro_Direccion").dxTextBox({
        tabIndex: 4,
        name: "controltxtRegistro_Direccion",
        readOnly: true,
        onValueChanged: function (data) {
            Datos_Registro_Direccion = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarRegistroGestion,
        validationRules: [{
            type: "required",
            message: "Bebe ingresar la dirección."
        }]

    });



    $("#txtRegistro_Telefono").dxTextBox({
        tabIndex: 5,
        readOnly: true,
        name: "controltxtRegistro_Telefono",
        onValueChanged: function (data) {
            Datos_Registro_StrTelefono = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarRegistroGestion,
        validationRules: [{
            type: "required",
            message: "Bebe ingresar el teléfono."
        }]

    });





    $('#txtRegistro_Tipo_Persona').dxSelectBox({
        tabIndex: 6,
        readOnly: true,
        placeholder: 'Seleccione el tipo de persona',
        dataSource: tipos_persona,
        displayExpr: 'Descripcion',
        valueExpr: 'Codigo',
        searchEnabled: true,
    }).dxValidator({
        validationGroup: GrupoValidarRegistroGestion,
        validationRules: [{
            type: "required",
            message: "Seleccione el tipo de persona."
        }]

    });



    $("#txtRegistro_Razon_Social").dxTextBox({
        tabIndex: 1,
        readOnly: true,
        name: "controltxtRegistro_Razon_Social",
        onValueChanged: function (data) {
            Datos_Registro_Razon_Social = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarRegistroGestion,
        validationRules: [{
            type: "required",
            message: "Bebe ingresar el nombre o razón social."
        }]

    });


    $("#txtRegistro_Email").dxTextBox({
        tabIndex: 3,
        readOnly: true,
        name: "controltxtRegistro_Email",
        onValueChanged: function (data) {
            Datos_Registro_Email = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarRegistroGestion,
        validationRules: [{
            type: "required",
            message: "El Email es requerido."
        }]
    });

    $("#txtRegistro_BasedeDatos").dxTextBox({
        tabIndex: 4,
        name: "controltxtRegistro_BasedeDatos",
        onValueChanged: function (data) {
            Datos_Registro_Basededatos = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarRegistroGestion,
        validationRules: [{
            type: "required",
            message: "Bebe ingresar el nombre de la base de datos."
        }]
    });

    $('#txtRegistro_Edicion').dxSelectBox({
        tabIndex: 6,
        placeholder: 'Seleccione la edición',
        dataSource: tipos_edicion,
        displayExpr: 'Descripcion',
        valueExpr: 'Codigo',
        searchEnabled: true,
        readOnly: true,
    }).dxValidator({
        validationGroup: GrupoValidarRegistroGestion,
        validationRules: [{
            type: "required",
            message: "Seleccione la edición."
        }]

    });

    $("#txtRegistro_EnviarCorreo").dxCheckBox({
        value: true,
    });



    function ConsultarCliente(empresa) {
        $('#wait').show();
        $("#BtnGuardarRegistro").dxButton({ disabled: false });
        $.ajax({
            url: '/Api/Licenciamiento/ValidacionLicencia?identificacion_empresa=' + empresa + '&eliminar_archivo=true',
            type: 'GET',
            success: function (resp) {
                ////
                $('#wait').hide();
                if (resp) {
                    console.log(resp);
                    if (resp.Notificacion.Mensaje != "No se encontró la licencia de uso del producto.") {
                        Limpiar();
                        $("#txtRegistro_Razon_Social").dxTextBox({ value: resp.TerceroNombre });
                        $("#txtRegistro_Tipo_Id").dxSelectBox({ value: resp.TerceroTipoId });
                        $("#txtRegistro_Email").dxTextBox({ value: resp.TerceroEmail });
                        $("#txtRegistro_Direccion").dxTextBox({ value: resp.TerceroDireccion });
                        $("#txtRegistro_Telefono").dxTextBox({ value: resp.TerceroTelefono });
                        $("#txtRegistro_DV").dxTextBox({ value: resp.TerceroDv });

                        ///Validamos si el contrato es de happgi plus
                        if (resp.ProductoCodigo == "1409") {
                            $('#txtRegistro_Edicion').dxSelectBox({ value: "2" });
                        }
                        ///Validamos si el contrato es de happgi lite
                        if (resp.ProductoCodigo == "1419" || resp.ProductoCodigo == "1415" || resp.ProductoCodigo == "1408") {
                            $('#txtRegistro_Edicion').dxSelectBox({ value: "1" });
                        }

                        if (resp.TerceroTipoId == "NI") {
                            $('#txtRegistro_Tipo_Persona').dxSelectBox({ value: "2" });
                        } else {
                            $('#txtRegistro_Tipo_Persona').dxSelectBox({ value: "1" });
                        }

                        try {
                            $("#txtRegistro_BasedeDatos").dxTextBox({ value: resp.TerceroNombre.substring(0, 1) + empresa });
                        } catch (e) {

                        }
                        if (resp.InfoServidor != null) {
                            if (resp.InfoServidor.BaseDatos != "" && resp.InfoServidor.BaseDatos != null && resp.InfoServidor.BaseDatos != undefined) {
                                $("#BtnGuardarRegistro").dxButton({ disabled: true });
                                $("#txtRegistro_BasedeDatos").dxTextBox({ value: resp.InfoServidor.BaseDatos });
                                LoadSwalBasic('error', 'Notificación', 'Cliente ya posse la base de datos ' + resp.InfoServidor.BaseDatos, 'btn btn-danger', 'Aceptar');
                                Limpiar();
                            }
                        }
                    } else {
                        LoadSwalBasic('error', 'Notificación', resp.Notificacion.Mensaje, 'btn btn-danger', 'Aceptar');
                        Limpiar();
                    }
                }


            }, error: function (request, status, error) {
                $('#wait').hide();
                LoadSwalBasic('error', 'Notificación', request.responseJSON, 'btn btn-danger', 'Aceptar');
            }
        });
    }

    function Limpiar() {
        $("#txtRegistro_Razon_Social").dxTextBox({ value: '' });
        $("#txtRegistro_Tipo_Id").dxSelectBox({ value: '' });
        $("#txtRegistro_Email").dxTextBox({ value: '' });
        $("#txtRegistro_Direccion").dxTextBox({ value: '' });
        $("#txtRegistro_Telefono").dxTextBox({ value: '' });
        $("#txtRegistro_DV").dxTextBox({ value: '' });
        $('#txtRegistro_Tipo_Persona').dxSelectBox({ value: '' });
        $("#txtRegistro_BasedeDatos").dxTextBox({ value: '' });
        $('#txtRegistro_Edicion').dxSelectBox({ value: "" });
        $("#BtnGuardarRegistro").dxButton({ disabled: true });
    }

    //Botoón guardar
    $("#BtnGuardarRegistro").dxButton({
        tabIndex: 7,
        disabled: true,
        icon: 'check',
        text: "Crear Cliente",
        type: "default",
        validationGroup: GrupoValidarRegistroGestion,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {


                GuardarRegistro();
            }
        }

    });

    $("#BtnCancelarRegistro").dxButton({
        tabIndex: 10,
        icon: "close",
        text: "Cancelar",
        type: "normal",
        onClick: function (e) {
            Limpiar();
        }
    });

    function GuardarRegistro() {
        //Nuevo
        var ObjRegistro = ({
            StrNit: Datos_Registro_Identificacion,
            StrDV: $('#txtRegistro_DV').dxTextBox("instance").option().value,
            StrEmpresa: Datos_Registro_Razon_Social,
            StrTipoId: $('#txtRegistro_Tipo_Id').dxSelectBox("instance").option().value,
            StrMail: Datos_Registro_Email,
            StrDireccion: Datos_Registro_Direccion,
            StrTelefono: Datos_Registro_StrTelefono,
            IntTipoPersona: $('#txtRegistro_Tipo_Persona').dxSelectBox("instance").option().value
        });

        $("#wait").show();
        var nombre_db = $('#txtRegistro_BasedeDatos').dxTextBox("instance").option().value;
        var enviar_correo = $("#txtRegistro_EnviarCorreo").dxCheckBox("instance").option().value;
        var edicion = $('#txtRegistro_Edicion').dxSelectBox("instance").option().value;

        $.ajax({
            url: sessionStorage.getItem("RutaServicios") + 'Api/CrearClienteNuevo?nombre_db=' + nombre_db + '&edicion=' + edicion + '&enviar_correo=' + enviar_correo,
            type: 'POST',
            data: ObjRegistro,
            success: function (resp) {
                $("#wait").hide();
                LoadSwalBasic('success', 'Notificación', resp, 'btn btn-success', 'Aceptar');
                Limpiar();
            },
            error: function (request, status, error) {
                LoadSwalBasic('error', 'Notificación', request.responseJSON, 'btn btn-danger', 'Aceptar');
            }
        });
    }


    limpiarRegistro = function () {



        $("#txtRegistro_Identificacion").dxTextBox({ value: "" });

        $("#txtRegistro_Direccion").dxTextBox({ value: "" });
        $("#txtRegistro_Telefono").dxTextBox({ value: "" });

        $("#txtRegistro_Razon_Social").dxTextBox({ value: "" });
        $("#txtRegistro_Web").dxTextBox({ value: "" });

        $("#txtRegistro_Email").dxTextBox({ value: "" });

    }

});



var tipos_identificacion = [
  {
      "Codigo": "RC",
      "Descripcion": "RC - Registro Civil"
  },
  {
      "Codigo": "TI",
      "Descripcion": "TI - Tarjeta de Identidad"
  },
  {
      "Codigo": "CC",
      "Descripcion": "CC - Cedula de Ciudadania"
  },
  {
      "Codigo": "TE",
      "Descripcion": "TE - Tarjeta de Extranjería"
  },
  {
      "Codigo": "CE",
      "Descripcion": "CE - Cedula de Extranjería"
  },
  {
      "Codigo": "NI",
      "Descripcion": "NI - Numero de Identificación Tributaria"
  },
  {
      "Codigo": "PA",
      "Descripcion": "PA - Pasaporte"
  },
  {
      "Codigo": "DE",
      "Descripcion": "DE - Tipo de Documento Extranjero"
  },
  {
      "Codigo": "PT",
      "Descripcion": "PT - Permiso por Protección Temporal"
  },
  {
      "Codigo": "PE",
      "Descripcion": "PE - Permiso Especial de permanencia"
  }
]

var tipos_persona = [
  {
      "Codigo": "1",
      "Descripcion": "Natural"
  },
  {
      "Codigo": "2",
      "Descripcion": "Jurídica"
  }
]

var tipos_edicion = [
  {
      "Codigo": "1",
      "Descripcion": "LITE"
  },
  {
      "Codigo": "2",
      "Descripcion": "PLUS"
  }
]