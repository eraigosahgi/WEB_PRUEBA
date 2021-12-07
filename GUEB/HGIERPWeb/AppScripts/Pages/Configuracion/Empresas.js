
//DevExpress.localization.locale(navigator.language);

var Empresas = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoEmpresaGlobal;

var GrupoValidarEmpresaGestion = "GrupoValidarEmpresaGestion";

Empresas_Storage = [];
AlmacenEmpresas = new DevExpress.data.ArrayStore({
    key: "IntIdEmpresa",
    data: Empresas_Storage
});

Terceros_Storage = [];
AlmacenTerceros = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Terceros_Storage
});


var Datos_IntIdEmpresa,
	Datos_StrEmpresa,
	Datos_StrEAN,
	Datos_StrFax,
	Datos_StrMail,
	Datos_StrNit,
	Datos_StrSerialCloudServices,
	Datos_StrSerialFacturaE,
	Datos_StrTelefono,
	Datos_StrWeb,
	Proceso = "Nuevo";





app.controller('ConsultaEmpresasController', function ConsultaEmpresasController($scope, $rootScope, $location, SrvEmpresas, SrvTerceros) {

    //Se definen titulos para la pagina y su ubicación
    $('#lbltituloPagina').text("Maestro de Empresas");
    $('#lblRutaPagina').text("Empresas");

    Maestro_Empresas_Obtener();

    function Maestro_Empresas_Obtener() {
        Empresas_Storage = [];
        AlmacenEmpresas = new DevExpress.data.ArrayStore({
            key: "IntIdEmpresa",
            data: Empresas_Storage
        });

        SrvEmpresas.Obtener().then(function (response) {
            $rootScope.consultarEmpresas(response);
            $rootScope.Edicion = response.Edicion;

            $rootScope.ValidaEdicionAplicativoEmpresa($rootScope.Edicion);
        });
    }


    $scope.CodigoEmpresa;
    //Consultar Empresas

    $rootScope.consultarEmpresas = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;
        data = data.Datos;
        Empresas = data;


        $rootScope.cargarEmpresas(Empresas);
        $("#gridEmpresas").dxDataGrid({
            dataSource: {
                store: AlmacenEmpresas,
                reshapeOnPush: true
            },
            "export": {
                enabled: true,
                fileName: "Empresas",
                id: "BtnExportar",
                allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
            },
            rowAlternationEnabled: true,
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            focusedRowEnabled: true,
            keyExpr: "IntIdEmpresa",
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            headerFilter: {
                visible: true
            },
            paging: {
                pageSize: 10
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [10, 15, 20],
                showInfo: true
            },
            columnChooser: {
                enabled: true,
                mode: "select",
                title: "Selector de Columnas"
            },
            onContentReady: function (e) {
            },
            onToolbarPreparing: function (e) {
                var dataGrid = e.component;

                e.toolbarOptions.items.unshift({

                    location: "after",
                    widget: "dxButton",
                    options: {
                        icon: "refresh", elementAttr: { title: "Actualizar" },
                        onClick: function () {
                            Maestro_Empresas_Obtener();
                        }
                    }
                },
				{
				    location: "after",
				    widget: "dxButton",
				    visible: Agregar,
				    options: {
				        icon: "add", elementAttr: { title: "Nuevo" },
				        onClick: function () {
				            EmpresasIrAGestion();
				            $rootScope.nuevaEmpresa();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoEmpresaGlobal = e.row.key;
                } catch (e) {
                    $("#gridEmpresas").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			{
			    caption: "Gestión",
			    width: "auto",
			    cellTemplate: function (container, options) {

			        //Agregar = options.data.Permiso.Ingresar;

			        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			        $("<div>")
						.append(
							$("<a style='display: inline-block; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							    elementAttr: { title: "Editar" },
							    onClick: function () {
							        EmpresasIrAGestion();
							        $rootScope.editarEmpresa(options.data);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							    elementAttr: { title: "Eliminar" },
							    onClick: function () {
							        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.IntIdEmpresa + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarEmpresa, options.data.IntIdEmpresa);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
			    }
			},

			{
			    dataField: "IntIdEmpresa",
			    caption: "Código",
			    dataType: "string"
			}, {
			    caption: "Nombre",
			    dataField: "StrEmpresa",
			    dataType: "string"
			}, {
			    caption: "Nit",
			    dataField: "StrNit",
			    dataType: "string"
			}, {
			    caption: "Serial FE",
			    dataField: "StrSerialFacturaE",
			    dataType: "string"
			}, {
			    caption: "SerialCloud",
			    dataField: "StrSerialCloudServices",
			    dataType: "string"
			}
            ]
        });
        $("#gridEmpresas").dxDataGrid("instance").refresh();

    }





    //Eliminar Empresa
    $rootScope.EliminarEmpresa = function (Empresa) {
        SrvEmpresas.Eliminar(Empresa).then(function (data) {
            AlmacenEmpresas.push([{
                type: "remove",
                key: Empresa
            }]);

            $("#gridEmpresas").dxDataGrid("instance").refresh();
        });
    }

    //Carga los Datos al array
    $rootScope.cargarEmpresas = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Empresas_Storage = d;
                AlmacenEmpresas.push([{ type: "insert", data: Empresas_Storage }]);
            });
        }
    }


});


var Datos_Empresa_Codigo,
	Datos_Descripcion,
	Datos_Identificacion,
	Datos_Dv,
	Datos_Direccion,
	Datos_StrTelefono,
	Datos_Fax,
	Datos_Web,
	Datos_Email,
	Datos_Ean,
	Datos_SerialFE,
	Datos_SerialCloud,
	Datos_Resp05,
	Datos_Resp07,
	Datos_Resp09,
	Datos_Resp13,
	Datos_Resp15,
	Datos_Resp35,
	Datos_Apl1,
	Datos_Apl2,
	Datos_Apl3,
	Datos_Apl4



app.controller('GestionEmpresasController', function GestionEmpresasController($scope, $rootScope, $location, SrvComboTabla, SrvEmpresas, SrvTerceros) {


    $scope.IdEmpresa = "";




    $("#summary_Empresas").dxValidationSummary(
		{
		    validationGroup: GrupoValidarEmpresaGestion
		});

    $scope.Edicion;

    //Validar Edición
    $rootScope.ValidaEdicionAplicativoEmpresa = function (edicion) {

        $scope.Edicion = edicion;
        //Controlar Tab según la edición del aplicativo		
        switch (edicion) {
            case -1: //Happgi Lite	



                break;

            case 1://Happgi Plus
                setTimeout(function () {

                    if (sessionStorage.getItem("AplicacionCodigo") == 25) {

                        $("#txtEmpresa_Resp35").dxCheckBox({ tabIndex: 101511022 });

                        $('#txtEmpresa_Resp35').keydown(function (data) {
                            if (data.keyCode == 13 || data.keyCode == 113) {
                                CambiarTabEmpresas("Tercero");

                            }
                        });


                        $("#BtnGuardarEmpresa").dxButton({ tabIndex: 101511023 });
                    }




                }, 500);
                break;
            case 3:
            default:
        }


    }


    $("#txtEmpresa_Id").dxTextBox({
        tabIndex: 101511001,
        name: "controlTxtEmpresa_Codigo",
        onValueChanged: function (data) {
            Datos_Empresa_Codigo = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarEmpresaGestion,
        validationRules: [{
            type: "required",
            message: "El código es requerido."
        }, {
            //Valida que el campo solo contenga números
            type: "pattern",
            pattern: "^[0-9]+$",
            message: "El código no debe contener letras ni caracteres especiales."
        }]

    });

    $("#txtEmpresa_Descripcion").dxTextBox({
        tabIndex: 101511002,
        name: "controltxtEmpresa_Descripcion",
        onValueChanged: function (data) {
            Datos_Descripcion = data.value;
        }
    });

    SrvComboTabla.ObtenerFiltro({
        Nombre: 'TipoId',
        urlapi: 'api/DatosFijos/TipoIdentificacion/',
        ValidarVacio: true,
        index: 101511003,
        LargoCodigo: 3,
        LargoTexto: 9,
    }).then(function (Datos) {
        $scope.txtEmpresa_Tipo_Id = Datos;
    });



    $("#txtEmpresa_Identificacion").dxTextBox({
        tabIndex: 101511004,
        name: "controltxtEmpresa_Identificacion",
        onValueChanged: function (data) {
            Datos_Identificacion = data.value;
            if (Datos_Identificacion != "" && Datos_Identificacion != undefined) {
                CalcularDV();
            }
        }
    });

    $("#txtEmpresa_Dv").dxTextBox({
        //tabIndex: 101511005,
        disabled: true,
        name: "controltxtEmpresa_Dv",
        onValueChanged: function (data) {
            Datos_Dv = data.value;
        }
    });

    $("#txtEmpresa_Direccion").dxTextBox({
        tabIndex: 101511005,
        name: "controltxtEmpresa_Direccion",
        onValueChanged: function (data) {
            Datos_Direccion = data.value;
        }
    });


    $("#txtEmpresa_Telefono").dxTextBox({
        tabIndex: 101511006,
        name: "controltxtEmpresa_Telefono",
        onValueChanged: function (data) {
            Datos_StrTelefono = data.value;
        }
    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Tipo de Persona',
        Nombre: 'TipoPersona',
        urlapi: '/api/DatosFijos/TipoPersona/',
        ValidarVacio: true,
        index: 101511007,
        LargoCodigo: 3,
        LargoTexto: 9,
    }).then(function (Datos) {
        $scope.txtEmpresa_Tipo_Persona = Datos;
    });

    $("#txtEmpresa_Fax").dxTextBox({
        tabIndex: 101511008,
        name: "controltxtEmpresa_Fax",
        onValueChanged: function (data) {
            Datos_Fax = data.value;
        }
    });



    $("#txtEmpresa_Web").dxTextBox({
        tabIndex: 101511009,
        name: "controltxtEmpresa_Web",
        onValueChanged: function (data) {
            Datos_StrWeb = data.value;
        }
    });

    SrvComboTabla.ObtenerFiltro({
        Nombre: 'Ciudades',
        urlapi: '/api/Ciudades/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 101511010,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarEmpresaGestion
    }).then(function (Datos) {
        $scope.txtEmpresa_Ciudad = Datos;
    });

    $("#txtEmpresa_Email").dxTextBox({
        tabIndex: 101511011,
        name: "controltxtEmpresa_Email",
        onValueChanged: function (data) {
            Datos_Email = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarEmpresaGestion,
        validationRules: [{
            type: "required",
            message: "El Email es requerido."
        }]
    });

    $("#txtEmpresa_Ean").dxTextBox({
        tabIndex: 101511012,
        name: "controltxtEmpresa_Ean",
        onValueChanged: function (data) {
            Datos_Ean = data.value;
        }
    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Actividad Económica',
        Nombre: 'ActividadEconomica',
        urlapi: '/api/ActividadesEconomicas/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 101511013,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarEmpresaGestion
    }).then(function (Datos) {
        $scope.txtEmpresa_Actividad_Economica = Datos;
    });



    $("#txtEmpresa_Serial").dxTextBox({
        tabIndex: 101511014,
        name: "controltxtEmpresa_Serial",
        onValueChanged: function (data) {
            Datos_SerialFE = data.value;
        }
    });

    $("#txtEmpresa_Serial_Cloud").dxTextBox({
        tabIndex: 101511015,
        name: "controltxtEmpresa_Serial_Cloud",
        onValueChanged: function (data) {
            Datos_SerialCloud = data.value;
        }
    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Regimen Ventas',
        Nombre: 'RegimenVentas',
        urlapi: 'api/RegimenVentas/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 101511016,
        LargoCodigo: 3,
        LargoTexto: 9,
    }).then(function (Datos) {
        $scope.txtEmpresa_Regimen_Ventas = Datos;
    });

    $("#txtEmpresa_Resp05").dxCheckBox({
        tabIndex: 101511017,
        value: false,
        text: '05 - Impto. renta y compl. régimen ordinario',
        onValueChanged: function (data) {

            Datos_Resp05 = (data.value) ? 1 : 0;

        }
    });

    $("#txtEmpresa_Resp07").dxCheckBox({
        tabIndex: 101511018,
        value: false,
        text: '07 - Retención en la fuente a título de renta',
        onValueChanged: function (data) {
            Datos_Resp07 = (data.value) ? 1 : 0;
        }
    });

    $("#txtEmpresa_Resp09").dxCheckBox({
        tabIndex: 101511019,
        value: false,
        text: '09 - Retención en la fuente en el IVA',
        onValueChanged: function (data) {
            Datos_Resp09 = (data.value) ? 1 : 0;
        }
    });

    $("#txtEmpresa_Resp13").dxCheckBox({
        tabIndex: 101511020,
        value: false,
        text: '13 - Gran Contribuyente',
        onValueChanged: function (data) {
            Datos_Resp13 = (data.value) ? 1 : 0;
        }
    });

    $("#txtEmpresa_Resp15").dxCheckBox({
        tabIndex: 101511021,
        value: false,
        text: '15 - Auto Retenedor',
        onValueChanged: function (data) {
            Datos_Resp15 = (data.value) ? 1 : 0;
        }
    });

    $("#txtEmpresa_Resp35").dxCheckBox({
        tabIndex: 101511022,
        value: false,
        text: '35 - Impuesto sobre la renta para la equidad CREE',
        onValueChanged: function (data) {
            Datos_Resp35 = (data.value) ? 1 : 0;
        }
    });

    //Botoón guardar
    $("#BtnGuardarEmpresa").dxButton({
        tabIndex: 101511023,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: GrupoValidarEmpresaGestion,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {

                if (sessionStorage.getItem("AplicacionCodigo") == 25) {

                    LimpiarTerceros(false);

                    var ObjTerceros = ({

                        StrIdTercero: Datos_Identificacion,
                        IntDv: Datos_Dv,
                        IntIdentificacion: Datos_Identificacion,
                        StrTelefono: Datos_StrTelefono,
                        StrDireccion: Datos_Direccion,
                        IntTipoPersona: txt_hgi_TipoPersona,
                        StrCiudad: txt_hgi_Ciudades,
                        StrApellido1: txt_tercero_Apellido1,
                        StrApellido2: txt_tercero_Apellido2,
                        StrNombre1: txt_tercero_Nombre1,
                        StrNombre2: txt_tercero_Nombre2,
                        StrNombreComercial: txt_tercero_NombreComercial,
                        StrMailFE: txt_tercero_EmailFE,
                        ////////////////////////////
                        StrTipoId: txt_hgi_TipoId,
                        StrNombre: txt_tercero_Apellido1 + "   " + txt_tercero_Apellido2 + "   " + txt_tercero_Nombre1 + "   " + txt_tercero_Nombre2,
                        IdSeguridad: txt_id_seguridad_tercero


                    });

                    SrvTerceros.Guardar(ObjTerceros).then(function (data) {

                        var nuevoTerceros = [
                    {
                        StrIdTercero: Datos_Identificacion,
                        IntDv: Datos_Dv,
                        IntIdentificacion: Datos_Identificacion,
                        StrTelefono: Datos_StrTelefono,
                        StrDireccion: Datos_Direccion,
                        IntTipoPersona: txt_hgi_TipoPersona,
                        StrCiudad: txt_hgi_Ciudades,
                        StrApellido1: txt_tercero_Apellido1,
                        StrApellido2: txt_tercero_Apellido2,
                        StrNombre1: txt_tercero_Nombre1,
                        StrNombre2: txt_tercero_Nombre2,
                        StrNombreComercial: txt_tercero_NombreComercial,
                        StrMailFE: txt_tercero_EmailFE,
                        ////////////////////////////
                        StrTipoId: txt_hgi_TipoId,
                        StrNombre: txt_tercero_Apellido1 + "   " + txt_tercero_Apellido2 + "   " + txt_tercero_Nombre1 + "   " + txt_tercero_Nombre2,
                        IdSeguridad: txt_id_seguridad_tercero


                    }];
                        LoadSwalBasic('success', 'Notificación', 'Tercero almacenado correctamente.', 'btn btn-success', 'Aceptar');

                    });


                }
                GuardarEmpresa();
            }
        }

    });




    $("#BtnCancelarEmpresa").dxButton({
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            EmpresasIrAConsulta();
        }
    });


    //Solo las pestañas General y Tercero se mostrará para Happgi Plus en el aplicativo de Happgi Nómina

    if (sessionStorage.getItem("AplicacionCodigo") == 23) {

        $("#tabs_empresas_General").hide();
        $("#tabs_empresas_Tercero").hide();
        $("#tabs_empresas_content_Tercero").hide();

    } else if (sessionStorage.getItem("AplicacionCodigo") == 24) {

        $("#tabs_empresas_General").hide();
        $("#tabs_empresas_Tercero").hide();
        $("#tabs_empresas_content_Tercero").hide();

    } else if (sessionStorage.getItem("AplicacionCodigo") == 25) {

        $("#tabs_empresas_General").show();
        $("#tabs_empresas_Tercero").show();
        $("#tabs_empresas_content_Tercero").show();

    }


    function CalcularDV() {
        SrvTerceros.ObtenerDv(Datos_Identificacion).then(function (response) {
            $("#txtEmpresa_Dv").dxTextBox({
                value: response.dv
            });
        });
    }

    function GuardarEmpresa() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjEmpresa = ({
                IntApl1: 0,
                IntApl2: 0,
                IntApl3: 0,
                IntApl4: 0,
                IntAutoRetenedor: Datos_Resp15,
                IntIdEmpresa: Datos_Empresa_Codigo,
                IntGranContribuyente: Datos_Resp13,
                IntRegimen: txt_hgi_RegimenVentas,
                IntResp05: Datos_Resp05,
                IntResp07: Datos_Resp07,
                IntResp09: Datos_Resp09,
                IntResp35: Datos_Resp35,
                IntTipoPersona: txt_hgi_TipoPersona,
                StrActividad: txt_hgi_ActividadEconomica,
                StrCiudad: txt_hgi_Ciudades,
                StrDireccion: Datos_Direccion,
                StrDV: Datos_Dv,
                StrEan: Datos_Ean,
                StrEmpresa: Datos_Descripcion,
                StrFax: Datos_Fax,
                StrMail: Datos_Email,
                StrNit: Datos_Identificacion,
                StrSerialCloudServices: Datos_SerialCloud,
                StrSerialFacturaE: Datos_SerialFE,
                StrTelefono: Datos_StrTelefono,
                StrTipoId: txt_hgi_TipoId,
                StrWeb: Datos_Web,
            });

            SrvEmpresas.Guardar(ObjEmpresa).then(function (data) {

                data = data.Datos;

                var NuevaEmpresa = [{
                    IntIdEmpresa: data.IntIdEmpresa,
                    StrEmpresa: data.StrEmpresa,
                    StrNit: data.StrNit,
                    StrSerialFacturaE: data.StrSerialFacturaE,
                    StrSerialCloudServices: data.StrSerialCloudServices,

                    IntAutoRetenedor: data.IntAutoRetenedor,
                    IntGranContribuyente: data.IntGranContribuyente,
                    IntRegimen: data.IntRegimen,
                    IntResp05: data.IntResp05,
                    IntResp07: data.IntResp07,
                    IntResp09: data.IntResp09,
                    IntResp35: data.IntResp35,
                    IntTipoPersona: data.IntTipoPersona,
                    StrActividad: data.StrActividad,
                    StrCiudad: data.StrCiudad,
                    StrDireccion: data.StrDireccion,
                    StrDV: data.StrDV,
                    StrEan: data.StrEan,
                    StrFax: data.StrFax,
                    StrMail: data.StrMail,
                    StrTelefono: data.StrTelefono,
                    StrTipoId: data.StrTipoId,
                    StrWeb: data.StrWeb,
                    IntApl1: data.IntApl1,
                    IntApl2: data.IntApl2,
                    IntApl3: data.IntApl3,
                    IntApl4: data.IntApl4,
                }];
                CodigoEmpresaGlobal = data.IntIdEmpresa;
                $rootScope.cargarEmpresas(NuevaEmpresa);
                FocoRegistro(data.IntIdEmpresa);




                $("#gridEmpresas").dxDataGrid("instance").refresh();
                $("#gridEmpresas").dxDataGrid("instance").focus();

                EmpresasIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtEmpresa_Id').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjEmpresa = ({
                IntApl1: Datos_Apl1,
                IntApl2: Datos_Apl2,
                IntApl3: Datos_Apl3,
                IntApl4: Datos_Apl4,
                IntAutoRetenedor: Datos_Resp15,
                IntIdEmpresa: Datos_Empresa_Codigo,
                IntGranContribuyente: Datos_Resp13,
                IntRegimen: txt_hgi_RegimenVentas,
                IntResp05: Datos_Resp05,
                IntResp07: Datos_Resp07,
                IntResp09: Datos_Resp09,
                IntResp35: Datos_Resp35,
                IntTipoPersona: txt_hgi_TipoPersona,
                StrActividad: txt_hgi_ActividadEconomica,
                StrCiudad: txt_hgi_Ciudades,
                StrDireccion: Datos_Direccion,
                StrDV: Datos_Dv,
                StrEan: Datos_Ean,
                StrEmpresa: Datos_Descripcion,
                StrFax: Datos_Fax,
                StrMail: Datos_Email,
                StrNit: Datos_Identificacion,
                StrSerialCloudServices: Datos_SerialCloud,
                StrSerialFacturaE: Datos_SerialFE,
                StrTelefono: Datos_StrTelefono,
                StrTipoId: txt_hgi_TipoId,
                StrWeb: Datos_Web,
            });

            SrvEmpresas.Editar(ObjEmpresa).then(function (data) {

                data = data.Datos;

                var EmpresaActualizada = {
                    IntIdEmpresa: data.IntIdEmpresa,
                    StrEmpresa: data.StrEmpresa,
                    StrNit: data.StrNit,
                    StrSerialFacturaE: data.StrSerialFacturaE,
                    StrSerialCloudServices: data.StrSerialCloudServices,

                    IntAutoRetenedor: data.IntAutoRetenedor,
                    IntGranContribuyente: data.IntGranContribuyente,
                    IntRegimen: data.IntRegimen,
                    IntResp05: data.IntResp05,
                    IntResp07: data.IntResp07,
                    IntResp09: data.IntResp09,
                    IntResp35: data.IntResp35,
                    IntTipoPersona: data.IntTipoPersona,
                    StrActividad: data.StrActividad,
                    StrCiudad: data.StrCiudad,
                    StrDireccion: data.StrDireccion,
                    StrDV: data.StrDV,
                    StrEan: data.StrEan,
                    StrFax: data.StrFax,
                    StrMail: data.StrMail,
                    StrTelefono: data.StrTelefono,
                    StrTipoId: data.StrTipoId,
                    StrWeb: data.StrWeb,
                    IntApl1: data.IntApl1,
                    IntApl2: data.IntApl2,
                    IntApl3: data.IntApl3,
                    IntApl4: data.IntApl4,
                };

                //Validamos si cambio la clave primaria del Maestro
                if (data.IntIdEmpresa != CodigoEmpresaGlobal) {

                    //Eliminamos la Unidad
                    AlmacenEmpresas.push([{
                        type: "remove",
                        key: CodigoEmpresaGlobal
                    }]);
                    //Se carga nuevamente la Unidad					
                    $rootScope.cargarEmpresas(EmpresaActualizada);
                } else {
                    //Si solo cambio datos de la unidad, entonces solo hacemos update
                    AlmacenEmpresas.push([{
                        type: "update",
                        key: CodigoEmpresaGlobal,
                        data: EmpresaActualizada
                    }]);
                }
                CodigoEmpresaGlobal = data.IntIdEmpresa;
                limpiarEmpresa();
                FocoRegistro(data.IntIdEmpresa);

                $("#gridEmpresas").dxDataGrid("instance").refresh();
                $("#gridEmpresas").dxDataGrid("instance").focus();

                EmpresasIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                $('#txtEmpresa_Id').focus();
            });
        }
    }

    $rootScope.nuevaEmpresa = function () {
        limpiarEmpresa();
        Proceso = "Nuevo";
        $('#panel_imagen_empresa').hide();
        $('input[accesskey="IntIdEmpresa"]').attr('id', 'txtEmpresa_Id');


        if (sessionStorage.getItem("AplicacionCodigo") == 25) {

            $("#tabs_empresas_General").removeClass("active");
            $("#tabs_empresas_General").addClass("active");


            $("#tabs_empresas_Tercero").removeClass("active");
            $("#tabs_empresas_General").addClass("active");
            $("#tabs_empresas_General").click();

            $("#tabs_empresas_Tercero").hide();

        }


        setTimeout(function () {
            $("input[name=controlTxtEmpresa_Codigo]").parent().focus()
        }, 1000);

    }

    $rootScope.editarEmpresa = function (data) {
        CodigoEmpresaGlobal = data.IntIdEmpresa;
        Datos_Apl1 = data.IntApl1;
        Datos_Apl2 = data.IntApl2;
        Datos_Apl3 = data.IntApl3;
        Datos_Apl4 = data.IntApl4;

        Proceso = "Editar";
        if (sessionStorage.getItem("AplicacionCodigo") == 25) {

            $("#tabs_empresas_General").removeClass("active");
            $("#tabs_empresas_General").addClass("active");


            $("#tabs_empresas_Tercero").removeClass("active");
            $("#tabs_empresas_General").addClass("active");
            $("#tabs_empresas_General").click();

            $("#tabs_empresas_Tercero").show();

            LimpiarTerceros("");
        }


        //Deshabilitamos el control de cogido

        //if (sessionStorage.getItem("AplicacionCodigo") == 25) {

        //$("#txtEmpresa_Id").dxTextBox({ disabled: true, value: data.StrIdTercero });

        //} else {
        $("#txtEmpresa_Id").dxTextBox({ disabled: true, value: data.IntIdEmpresa });
        $scope.IdEmpresa = data.IntIdEmpresa;
        $("#txtEmpresa_Descripcion").dxTextBox({ value: data.StrEmpresa });
        Set_TipoId(data.StrTipoId);
        $("#txtEmpresa_Identificacion").dxTextBox({ value: data.StrNit });
        $("#txtEmpresa_Dv").dxTextBox({ value: data.StrDV });
        $("#txtEmpresa_Direccion").dxTextBox({ value: data.StrDireccion });
        $("#txtEmpresa_Telefono").dxTextBox({ value: data.StrTelefono });
        Set_TipoPersona(data.IntTipoPersona);
        $("#txtEmpresa_Fax").dxTextBox({ value: data.StrFax });
        $("#txtEmpresa_Web").dxTextBox({ value: data.StrWeb });
        Set_Ciudades(data.StrCiudad);
        $("#txtEmpresa_Email").dxTextBox({ value: data.StrMail });
        $("#txtEmpresa_Ean").dxTextBox({ value: data.StrEan });
        Set_ActividadEconomica(data.StrActividad);
        $("#txtEmpresa_Serial").dxTextBox({ value: data.StrSerialFacturaE });
        $("#txtEmpresa_Serial_Cloud").dxTextBox({ value: data.StrSerialCloudServices });
        Set_RegimenVentas(data.IntRegimen);
        $("#txtEmpresa_Resp05").dxCheckBox({ value: data.IntResp05 });
        $("#txtEmpresa_Resp07").dxCheckBox({ value: data.IntResp07 });
        $("#txtEmpresa_Resp09").dxCheckBox({ value: data.IntResp09 });
        $("#txtEmpresa_Resp13").dxCheckBox({ value: data.IntGranContribuyente });
        $("#txtEmpresa_Resp15").dxCheckBox({ value: data.IntAutoRetenedor });
        $("#txtEmpresa_Resp35").dxCheckBox({ value: data.IntResp35 });


        $('#panel_imagen_empresa').show();
        if (data.Logo != undefined && data.Logo != "") {
            $('#imagen_empresa').attr("src", "data:image/png;base64, " + data.Logo);
            $('#imagen_empresa').show();
            $('#imagen_empresa_blanco').hide();
        } else {
            $('#imagen_empresa').hide();
            $('#imagen_empresa_blanco').show();
        }


        $("#logo_empresa").dxFileUploader({
            multiple: false,
            allowedFileExtensions: [".png"],
            uploadMode: "instantly",
            selectButtonText: "Seleccione la imagen de su empresa",
            uploadedMessage: "Imagen actualizada de manera correcta",
            uploadUrl: sessionStorage.getItem("RutaServicios") + "/api/Empresas/SubirLogo?id_empresa=" + CodigoEmpresaGlobal,
            uploadHeaders: { 'Authorization': 'Bearer ' + sessionStorage.getItem("Token") },
            onUploaded: function (e) {



                SrvEmpresas.ConsultarImagen(CodigoEmpresaGlobal).then(function (data) {




                    $('#panel_imagen_empresa').show();
                    $('#imagen_empresa').removeAttr("src");
                    $('#imagen_empresa').attr("src", "data:image/png;base64, " + data.Logo);

                    if (data.Logo != undefined && data.Logo != "") {
                        $('#imagen_empresa').attr("src", "data:image/png;base64, " + data.Logo);
                        $('#imagen_empresa').show();
                        $('#imagen_empresa_blanco').hide();
                    } else {
                        $('#imagen_empresa').hide();
                        $('#imagen_empresa_blanco').show();
                    }



                    SrvEmpresas.Obtener().then(function (data) {
                        AlmacenEmpresas = new DevExpress.data.ArrayStore({
                            key: "IntIdEmpresa",
                            data: data.Datos
                        });
                        $rootScope.consultarEmpresas(data);
                    });



                });
            }
                    ,
            onUploadError: function (e) {
                DevExpress.ui.notify("Error al guardar la imagen, verifique la clave", 'error', 6000);
            }
        });

        $("#logo_empresa").dxFileUploader("instance").reset();


        //}


        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controltxtEmpresa_Descripcion"]').focus();
        }, 500);
    }

    limpiarEmpresa = function () {

        $("#txtEmpresa_Id").dxTextBox({ disabled: false, value: "" });
        $("#txtEmpresa_Descripcion").dxTextBox({ value: "" });
        Set_TipoId("");
        $("#txtEmpresa_Identificacion").dxTextBox({ value: "" });
        $("#txtEmpresa_Dv").dxTextBox({ value: "" });
        $("#txtEmpresa_Direccion").dxTextBox({ value: "" });
        $("#txtEmpresa_Telefono").dxTextBox({ value: "" });
        Set_TipoPersona("");
        $("#txtEmpresa_Fax").dxTextBox({ value: "" });
        $("#txtEmpresa_Web").dxTextBox({ value: "" });
        Set_Ciudades("");
        $("#txtEmpresa_Email").dxTextBox({ value: "" });
        $("#txtEmpresa_Ean").dxTextBox({ value: "" });
        Set_ActividadEconomica("");
        $("#txtEmpresa_Serial").dxTextBox({ value: "" });
        $("#txtEmpresa_Serial_Cloud").dxTextBox({ value: "" });
        Set_RegimenVentas("");
        $("#txtEmpresa_Resp05").dxCheckBox({ value: "" });
        $("#txtEmpresa_Resp07").dxCheckBox({ value: "" });
        $("#txtEmpresa_Resp09").dxCheckBox({ value: "" });
        $("#txtEmpresa_Resp13").dxCheckBox({ value: "" });
        $("#txtEmpresa_Resp15").dxCheckBox({ value: "" });
        $("#txtEmpresa_Resp35").dxCheckBox({ value: "" });

        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $('input[name="controlTxtEmpresa_Codigo"]').focus();
        }, 500);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }

    function FocoRegistro(registro) {
        setTimeout(function () {
            $("#gridEmpresas").dxDataGrid({ focusedRowKey: registro });
        }, 500);
    }


    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoEmpresaGlobal != undefined && CodigoEmpresaGlobal != "") {
                AlmacenEmpresas.byKey(CodigoEmpresaGlobal)
                    .done(function (data) {
                        EmpresasIrAGestion();
                        $rootScope.editarEmpresa(data);
                    })
                    .fail(function (error) {
                        console.log(error);
                    });
            }
        }
    });




    //Grid Terceros para Nómina y Happgi Plus
    if (sessionStorage.getItem("AplicacionCodigo") == 25) {

        //Definir variable para guardar el id de seguridad del tercero

        var
        txt_id_seguridad_tercero = "",
        txt_tercero_Apellido1 = "",
        txt_tercero_Apellido2 = "",
        txt_tercero_Nombre1 = "",
        txt_tercero_Nombre2 = "",
        txt_tercero_NombreComercial = "",
        txt_tercero_EmailFE = "";


        //Grid Terceros
        LimpiarTerceros(true);

        function LimpiarTerceros() {
            Terceros_Storage = [];

            AlmacenTerceros = new DevExpress.data.ArrayStore({
                key: "IdSeguridad",
                data: []
            });

            //Cargar Grid Terceros
            $("#gridEmpresas_Terceros").dxDataGrid({
                dataSource: {
                    store: AlmacenTerceros,
                    reshapeOnPush: true
                },
                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({

                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                ObtenerTerceros(Datos_Identificacion);
                            }
                        }
                    })
                },


                columns: [

            {
                dataField: "StrApellido1",
                caption: "Apellido1",
                dataType: "string",
                validationRules: [{ type: "required", message: 'El primer apellido es obligatorio.', }]

            }, {
                caption: "Apellido2",
                dataField: "StrApellido2",
                dataType: "string"

            }, {
                caption: "Nombre1",
                dataField: "StrNombre1",
                dataType: "string",
                validationRules: [{ type: "required", message: 'El primer nombre es obligatorio.', }]

            }, {
                caption: "Nombre2",
                dataField: "StrNombre2",
                dataType: "string"
            }, {
                caption: "Nombre Comercial",
                dataField: "StrNombreComercial",
                dataType: "string",

            }, {
                caption: "Email FE",
                dataField: "StrMailFE",
                dataType: "string",
                validationRules: [{ type: "required", message: 'El Email FE es obligatorio.' }],

            }]
            });

        }

        // Obtener información
        function ObtenerTerceros(Datos_Identificacion) {

            Terceros_Storage = [];

            SrvTerceros.ObtenerIdentificacion(Datos_Identificacion).then(function (response) {

                AlmacenTerceros = new DevExpress.data.ArrayStore({
                    key: "IdSeguridad",
                    data: response
                });


                try {


                    txt_id_seguridad_tercero = response[0].IdSeguridad;
                    txt_tercero_Apellido1 = response[0].StrApellido1;
                    txt_tercero_Apellido2 = response[0].StrApellido2;
                    txt_tercero_Nombre1 = response[0].StrNombre1;
                    txt_tercero_Nombre2 = response[0].StrNombre2;
                    txt_tercero_NombreComercial = response[0].StrNombreComercial;
                    txt_tercero_EmailFE = response[0].StrMailFE;

                } catch (e) {

                }


                //Cargar Grid Terceros
                $("#gridEmpresas_Terceros").dxDataGrid({
                    dataSource: response,
                    editing: {
                        mode: "row",
                        allowUpdating: true,
                        allowAdding: true,
                        allowDeleting: true,
                        useIcons: true,
                        "texts": {
                            addRow: "Agregar una fila",
                            cancelAllChanges: "Descartar cambios",
                            cancelRowChanges: "Cancelar",
                            confirmDeleteMessage: "¿Está seguro que quiere eliminar este registro?",
                            deleteRow: "Eliminar",
                            editRow: "Editar",
                            saveAllChanges: "Salvar cambios",
                            saveRowChanges: "Salvar",
                            undeleteRow: "Recuperar",
                            validationCancelChanges: "Cancelar cambios"

                        },

                    },
                    "export": {
                        enabled: true,
                        fileName: "Terceros",
                        id: "BtnExportar",
                        allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                    },
                    rowAlternationEnabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                    focusedRowEnabled: true,
                    keyExpr: "IdSeguridad",
                    filterRow: {
                        visible: true,
                        applyFilter: "auto"
                    },
                    headerFilter: {
                        visible: true
                    },
                    paging: {
                        pageSize: 10
                    },
                    pager: {
                        showPageSizeSelector: true,
                        allowedPageSizes: [10, 15, 20],
                        showInfo: true
                    },




                    // Insertar

                    onRowInserting: function (e) {

                        if (e.data.StrNombre2 == undefined) {

                            e.data.StrNombre2 = ""
                        }

                        if (e.data.StrApellido2 == undefined) {

                            e.data.StrApellido2 = ""

                        }

                        var ObjTerceros = ({


                            StrIdTercero: Datos_Identificacion,
                            IntDv: Datos_Dv,
                            IntIdentificacion: Datos_Identificacion,
                            StrTelefono: Datos_StrTelefono,
                            StrDireccion: Datos_Direccion,
                            IntTipoPersona: txt_hgi_TipoPersona,
                            StrCiudad: txt_hgi_Ciudades,
                            StrApellido1: e.data.StrApellido1,
                            StrApellido2: e.data.StrApellido2,
                            StrNombre1: e.data.StrNombre1,
                            StrNombre2: e.data.StrNombre2,
                            StrNombreComercial: e.data.StrNombreComercial,
                            StrMailFE: e.data.StrMailFE,
                            ////////////////////////////
                            StrTipoId: txt_hgi_TipoId,
                            StrNombre: e.data.StrApellido1 + "   " + e.data.StrApellido2 + "   " + e.data.StrNombre1 + "   " + e.data.StrNombre2,


                        });

                        SrvTerceros.Guardar(ObjTerceros).then(function (data) {

                            var nuevoTerceros = [
                        {

                            StrApellido1: e.data.StrApellido1,
                            StrApellido2: e.data.StrApellido2,
                            StrNombre1: e.data.StrNombre1,
                            StrNombre2: e.data.StrNombre2,
                            StrNombreComercial: e.data.StrNombreComercial,
                            StrMailFE: e.data.StrMailFE,
                            ///////////////////////////
                            StrIdTercero: e.data.StrIdTercero,
                            IntDv: e.data.IntDv,
                            IntIdentificacion: e.data.IntIdentificacion,
                            IntTipoPersona: e.IntTipoPersona,
                            StrTipoId: e.data.StrTipoId,
                            IntTipoTercero: e.data.IntTipoTercero,
                            StrNombre: e.data.StrApellido1 + e.data.StrApellido2 + e.data.StrNombre1 + e.data.StrNombre2,
                            StrVendedor: e.data.StrVendedor,
                            StrDireccion: e.data.StrDireccion,
                            StrTelefono: e.data.StrTelefono,
                            StrCelular: e.data.StrCelular,
                            DatFechaIngreso: e.data.DatFechaIngreso,
                            StrFax: e.data.StrFax,
                            StrWeb: e.data.StrWeb,
                            StrCiudad: e.data.StrCiudad,
                            StrMailFE: e.data.StrMailFE,
                            StrActividadEco: e.data.StrActividadEco,
                            StrCodPostal: e.data.StrCodPostal,
                            IntRegimen: e.data.IntRegimen,
                            IntResp05: e.data.IntResp05,
                            IntResp07: e.data.IntResp07,
                            IntResp09: e.data.IntResp09,
                            IntGranContribuyente: e.data.IntGranContribuyente,
                            IntAutoRetenedor: e.data.IntAutoRetenedor,
                            IntResp35: e.data.IntResp35,
                            IntTEstado: e.data.IntTEstado,
                            StrLineaNegocio: e.data.StrLineaNegocio,
                            StrSector: e.data.StrSector,
                            StrSucursal: e.data.StrSucursal,
                            StrBarrio: e.data.StrBarrio,
                            StrEntidad: e.data.StrEntidad,
                            StrCiudadBanco: e.data.StrCiudadBanco,
                            StrCausaRetiro: e.data.StrCausaRetiro,
                            IntTipoCuenta: e.data.IntTipoCuenta,
                            StrCodigoBanco: e.data.StrCodigoBanco,
                            StrCuenta: e.data.StrCuenta,
                            IntDescuento: e.data.IntDescuento,
                            IntPorGenDocAux: e.data.IntPorGenDocAux,
                            StrDireccion2: e.data.StrDireccion2,
                            DatFechaRetiro: e.data.DatFechaRetiro,
                            IntRetenedorIca: e.data.IntRetenedorIca,
                            IntNoManejaBasesReteIva: e.data.IntNoManejaBasesReteIva,
                            IntNoManejaBases: e.data.IntNoManejaBases,
                            IntContratoEstabilidad: e.data.IntContratoEstabilidad,
                            StrOtrosDatos: e.data.StrOtrosDatos,
                            IdSeguridad: e.data.IdSeguridad

                        }];
                            LoadSwalBasic('success', 'Notificación', 'Tercero almacenado correctamente.', 'btn btn-success', 'Aceptar');

                        });

                    },

                    //Actualizar
                    onRowUpdating: function (e) {

                        var ObjTercerosActualizar = ({

                            StrIdTercero: Datos_Identificacion,
                            IntDv: Datos_Dv,
                            IntIdentificacion: Datos_Identificacion,
                            StrTelefono: Datos_StrTelefono,
                            StrDireccion: Datos_Direccion,
                            IntTipoPersona: txt_hgi_TipoPersona,
                            StrCiudad: txt_hgi_Ciudades,
                            /////////////////////////////////////////////////////
                            StrIdTercero: (e.newData.StrIdTercero == undefined) ? e.oldData.StrIdTercero : e.newData.StrIdTercero,
                            StrApellido1: (e.newData.StrApellido1 == undefined) ? e.oldData.StrApellido1 : e.newData.StrApellido1,
                            StrApellido2: (e.newData.StrApellido2 == undefined) ? e.oldData.StrApellido2 : e.newData.StrApellido2,
                            StrNombre1: (e.newData.StrNombre1 == undefined) ? e.oldData.StrNombre1 : e.newData.StrNombre1,
                            StrNombre2: (e.newData.StrNombre2 == undefined) ? e.oldData.StrNombre2 : e.newData.StrNombre2,
                            StrNombreComercial: (e.newData.StrNombreComercial == undefined) ? e.oldData.StrNombreComercial : e.newData.StrNombreComercial,
                            StrMailFE: (e.newData.StrMailFE == undefined) ? e.oldData.StrMailFE : e.newData.StrMailFE,
                            StrTipoId: (e.newData.StrTipoId == undefined) ? e.oldData.StrTipoId : e.newData.StrTipoId,
                            StrNombre: (e.newData.StrNombre == undefined) ? e.oldData.StrNombre : e.newData.StrNombre,
                            ////////////////////////////////////////////////////////////////////////////////////////////
                            //IntTipoPersona: (e.newData.IntTipoPersona == undefined) ? e.oldData.IntTipoPersona : e.newData.IntTipoPersona,
                            StrVendedor: (e.newData.StrVendedor == undefined) ? e.oldData.StrVendedor : e.newData.StrVendedor,
                            IntTipoTercero: (e.newData.IntTipoTercero == undefined) ? e.oldData.IntTipoTercero : e.newData.IntTipoTercero,
                            //StrDireccion: (e.newData.StrDireccion == undefined) ? e.oldData.StrDireccion : e.newData.StrDireccion,
                            //StrTelefono: (e.newData.StrTelefono == undefined) ? e.oldData.StrTelefono : e.newData.StrTelefono,
                            StrCelular: (e.newData.StrCelular == undefined) ? e.oldData.StrCelular : e.newData.StrCelular,
                            DatFechaIngreso: (e.newData.DatFechaIngreso == undefined) ? e.oldData.DatFechaIngreso : e.newData.DatFechaIngreso,
                            StrFax: (e.newData.StrFax == undefined) ? e.oldData.StrFax : e.newData.StrFax,
                            StrWeb: (e.newData.StrWeb == undefined) ? e.oldData.StrWeb : e.newData.StrWeb,
                            //StrCiudad: (e.newData.StrCiudad == undefined) ? e.oldData.StrCiudad : e.newData.StrCiudad,
                            StrActividadEco: (e.newData.StrActividadEco == undefined) ? e.oldData.StrActividadEco : e.newData.StrActividadEco,
                            StrCodPostal: (e.newData.StrCodPostal == undefined) ? e.oldData.StrCodPostal : e.newData.StrCodPostal,
                            IntRegimen: (e.newData.IntRegimen == undefined) ? e.oldData.IntRegimen : e.newData.IntRegimen,
                            IntResp05: (e.newData.IntResp05 == undefined) ? e.oldData.IntResp05 : e.newData.IntResp05,
                            IntResp07: (e.newData.IntResp07 == undefined) ? e.oldData.IntResp07 : e.newData.IntResp07,
                            IntResp09: (e.newData.IntResp09 == undefined) ? e.oldData.IntResp09 : e.newData.IntResp09,
                            IntGranContribuyente: (e.newData.IntGranContribuyente == undefined) ? e.oldData.IntGranContribuyente : e.newData.IntGranContribuyente,
                            IntAutoRetenedor: (e.newData.IntAutoRetenedor == undefined) ? e.oldData.IntAutoRetenedor : e.newData.IntAutoRetenedor,
                            IntResp35: (e.newData.IntResp35 == undefined) ? e.oldData.IntResp35 : e.newData.IntResp35,
                            IntTEstado: (e.newData.IntTEstado == undefined) ? e.oldData.IntTEstado : e.newData.IntTEstado,
                            StrLineaNegocio: (e.newData.StrLineaNegocio == undefined) ? e.oldData.StrLineaNegocio : e.newData.StrLineaNegocio,
                            StrSector: (e.newData.StrSector == undefined) ? e.oldData.StrSector : e.newData.StrSector,
                            StrSucursal: (e.newData.StrSucursal == undefined) ? e.oldData.StrSucursal : e.newData.StrSucursal,
                            StrBarrio: (e.newData.StrBarrio == undefined) ? e.oldData.StrBarrio : e.newData.StrBarrio,
                            StrEntidad: (e.newData.StrEntidad == undefined) ? e.oldData.StrEntidad : e.newData.StrEntidad,
                            StrCiudadBanco: (e.newData.StrCiudadBanco == undefined) ? e.oldData.StrCiudadBanco : e.newData.StrCiudadBanco,
                            StrCausaRetiro: (e.newData.StrCausaRetiro == undefined) ? e.oldData.StrCausaRetiro : e.newData.StrCausaRetiro,
                            IntTipoCuenta: (e.newData.IntTipoCuenta == undefined) ? e.oldData.IntTipoCuenta : e.newData.IntTipoCuenta,
                            StrCodigoBanco: (e.newData.StrCodigoBanco == undefined) ? e.oldData.StrCodigoBanco : e.newData.StrCodigoBanco,
                            StrCuenta: (e.newData.StrCuenta == undefined) ? e.oldData.StrCuenta : e.newData.StrCuenta,
                            IntDescuento: (e.newData.IntDescuento == undefined) ? e.oldData.IntDescuento : e.newData.IntDescuento,
                            IntPorGenDocAux: (e.newData.IntPorGenDocAux == undefined) ? e.oldData.IntPorGenDocAux : e.newData.IntPorGenDocAux,
                            StrDireccion2: (e.newData.StrDireccion2 == undefined) ? e.oldData.StrDireccion2 : e.newData.StrDireccion2,
                            DatFechaRetiro: (e.newData.DatFechaRetiro == undefined) ? e.oldData.DatFechaRetiro : e.newData.DatFechaRetiro,
                            IntRetenedorIca: (e.newData.IntRetenedorIca == undefined) ? e.oldData.IntRetenedorIca : e.newData.IntRetenedorIca,
                            IntNoManejaBasesReteIva: (e.newData.IntNoManejaBasesReteIva == undefined) ? e.oldData.IntNoManejaBasesReteIva : e.newData.IntNoManejaBasesReteIva,
                            IntNoManejaBases: (e.newData.IntNoManejaBases == undefined) ? e.oldData.IntNoManejaBases : e.newData.IntNoManejaBases,
                            IntContratoEstabilidad: (e.newData.undefined == undefined) ? e.oldData.IntContratoEstabilidad : e.newData.IntContratoEstabilidad,
                            StrOtrosDatos: (e.newData.StrOtrosDatos == undefined) ? e.oldData.StrOtrosDatos : e.newData.StrOtrosDatos,
                            IdSeguridad: (e.newData.IdSeguridad == undefined) ? e.oldData.IdSeguridad : e.newData.IdSeguridad,

                        })


                        SrvTerceros.Editar(ObjTercerosActualizar).then(function (data) {

                            var TercerosActualizado =

                                   {
                                       StrIdTercero: e.newData.StrIdTercero,
                                       IntDv: e.newData.IntDv,
                                       IntIdentificacion: e.newData.IntIdentificacion,
                                       StrApellido1: e.newData.StrApellido1,
                                       StrApellido2: e.newData.StrApellido2,
                                       StrNombre1: e.newData.StrNombre1,
                                       StrNombre2: e.newData.StrNombre2,
                                       StrNombreComercial: e.newData.StrNombreComercial,
                                       StrMailFE: e.newData.StrMailFE,
                                       StrTipoId: e.newData.StrTipoId,
                                       IntTipoTercero: e.newData.IntTipoTercero,
                                       StrNombre: e.newData.StrApellido1 + e.newData.StrApellido2 + e.newData.StrNombre1 + e.newData.StrNombre2,
                                       StrVendedor: e.newData.StrVendedor,
                                       StrDireccion: e.newData.StrDireccion,
                                       StrTelefono: e.newData.StrTelefono,
                                       StrCelular: e.newData.StrCelular,
                                       DatFechaIngreso: e.newData.DatFechaIngreso,
                                       IntTipoPersona: e.newData.IntTipoPersona,
                                       StrFax: e.newData.StrFax,
                                       StrWeb: e.newData.StrWeb,
                                       StrCiudad: e.newData.StrCiudad,
                                       StrActividadEco: e.newData.StrActividadEco,
                                       StrCodPostal: e.newData.StrCodPostal,
                                       IntRegimen: e.newData.IntRegimen,
                                       IntResp05: e.newData.IntResp05,
                                       IntResp07: e.newData.IntResp07,
                                       IntResp09: e.newData.IntResp09,
                                       IntGranContribuyente: e.newData.IntGranContribuyente,
                                       IntAutoRetenedor: e.newData.IntAutoRetenedor,
                                       IntResp35: e.newData.IntResp35,
                                       IntTEstado: e.newData.IntTEstado,
                                       StrLineaNegocio: e.newData.StrLineaNegocio,
                                       StrSector: e.newData.StrSector,
                                       StrSucursal: e.newData.StrSucursal,
                                       StrBarrio: e.newData.StrBarrio,
                                       StrEntidad: e.newData.StrEntidad,
                                       StrCiudadBanco: e.newData.StrCiudadBanco,
                                       StrCausaRetiro: e.newData.StrCausaRetiro,
                                       IntTipoCuenta: e.newData.IntTipoCuenta,
                                       StrCodigoBanco: e.newData.StrCodigoBanco,
                                       StrCuenta: e.newData.StrCuenta,
                                       IntDescuento: e.newData.IntDescuento,
                                       IntPorGenDocAux: e.newData.IntPorGenDocAux,
                                       StrDireccion2: e.newData.StrDireccion2,
                                       DatFechaRetiro: e.newData.DatFechaRetiro,
                                       IntRetenedorIca: e.newData.IntRetenedorIca,
                                       IntNoManejaBasesReteIva: e.newData.IntNoManejaBasesReteIva,
                                       IntNoManejaBases: e.newData.IntNoManejaBases,
                                       IntContratoEstabilidad: e.newData.IntContratoEstabilidad,
                                       StrOtrosDatos: e.newData.StrOtrosDatos,
                                       IdSeguridad: e.newData.IdSeguridad,
                                   }
                        })

                    },



                    //Eliminar
                    onRowRemoved: function (e) {
                        SrvTerceros.Eliminar(e.data.IdSeguridad).then(function (Data) {
                            AlmacenTerceros.push([{
                                type: "remove",
                                key: Data.IdSeguridad

                            }]);
                            LoadSwalBasic('success', 'Notificación', 'Tercero eliminado correctamente.', 'btn btn-success', 'Aceptar');
                        })

                    },


                    onToolbarPreparing: function (e) {
                        var dataGrid = e.component;

                        e.toolbarOptions.items.unshift({

                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "refresh", elementAttr: { title: "Actualizar" },
                                onClick: function () {
                                    ObtenerTerceros(Datos_Identificacion);
                                }
                            }
                        })
                    },

                    columns: [

                {
                    dataField: "StrApellido1",
                    caption: "Apellido1",
                    dataType: "string",
                    validationRules: [{ type: "required", message: 'El primer apellido es obligatorio.', }]

                }, {
                    caption: "Apellido2",
                    dataField: "StrApellido2",
                    dataType: "string"

                }, {
                    caption: "Nombre1",
                    dataField: "StrNombre1",
                    dataType: "string",
                    validationRules: [{ type: "required", message: 'El primer nombre es obligatorio.', }]

                }, {
                    caption: "Nombre2",
                    dataField: "StrNombre2",
                    dataType: "string"
                }, {
                    caption: "Nombre Comercial",
                    dataField: "StrNombreComercial",
                    dataType: "string",

                }, {
                    caption: "Email FE",
                    dataField: "StrMailFE",
                    dataType: "string",
                    validationRules: [{ type: "required", message: 'El Email FE es obligatorio.', type: "email", message: "El Email no tiene el formato correcto." }],

                }]
                });


            });

        }


    }




    function CambiarTabEmpresas(Tab) {

        if (sessionStorage.getItem("AplicacionCodigo") == 25) {

            cerrarModal("panelfondoComboTabla");
            $("#tabs_empresas_General").removeClass("active");
            $("#tabs_empresas_content_General").removeClass("active");

            $("#tabs_empresas_Tercero").removeClass("active");
            $("#tabs_empresas_content_Tercero").removeClass("active");

            $("#tabs_empresas_" + Tab).addClass("active");
            $("#tabs_empresas_content_" + Tab).addClass("active");
            $("#tabs_empresas_" + Tab).click();

        }
    }


});



//Gestionar consulta y edición
function EmpresasIrAConsulta() {
    $("#PnlGridEmpresas").show();
    $("#PnlGestionEmpresas").hide();
}

function EmpresasIrAGestion() {
    $("#PnlGridEmpresas").hide();
    $("#PnlGestionEmpresas").show();
}