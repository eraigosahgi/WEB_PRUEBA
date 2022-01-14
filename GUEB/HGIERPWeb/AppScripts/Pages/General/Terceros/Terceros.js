//DevExpress.localization.locale(navigator.language);

var Terceros = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoTerceroGlobal;
var GrupoValidarTerceroGestion = "GrupoValidarTerceroGestion";

Terceros_Storage = [];
AlmacenTerceros = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Terceros_Storage
});

var Desde = 0;
var Hasta = 20;
var TotalRegistros = 20000;
var CantRegCargados = 0;

var
Datos_Datos_Tercero_Codigo,
Datos_Tercero_Nombre,
Datos_Tercero_PApellido = "",
Datos_Tercero_SApellido = "",
Datos_Tercero_PNombre = "",
Datos_Tercero_SNombre = "",
Datos_Tercero_NombreCom = "",
Datos_Tercero_Dv,
Datos_Tercero_FechaIng,
Datos_Tercero_Direccion,
Datos_Tercero_StrTelefono,
Datos_Tercero_Celular = "",
Datos_Tercero_Fax = "",
Datos_Tercero_Web = "",
Datos_Tercero_Email = "",
Datos_Tercero_EmailFE,
Datos_Tercero_Resp05,
Datos_Tercero_Resp07,
Datos_Tercero_Resp09,
Datos_Tercero_Resp13,
Datos_Tercero_Resp15,
Datos_Tercero_Resp35,
Datos_Tercero_Observaciones,
Datos_Tercero_Estado,
Datos_Tercero_LineaNegocio = "";
Datos_Tercero_RetenedorIca = 0,
Datos_Tercero_NoManejaBaseReteIva = 0,
Datos_Tercero_NoManejaBaseReteFte = 0,
Datos_Tercero_ContratoEstabilidadJuridica = 0,
Datos_Tercero_CodigoBanco = "",
Datos_Tercero_Cuenta = "",
Datos_Tercero_Direccion2 = "",
Datos_Tercero_Tipo = "";
Datos_Tercero_Descuento = 0;
Datos_Tercero_DocumentoAuxiliar = 0;
Datos_Tercero_LineaNegocio = "";
Datos_Tercero_IdSeguridad = "",
txt_hgi_Tercero_FechaIng = new Date().toDateString();
txt_hgi_txtTercero_FechaRe = new Date().toDateString();


var now = new Date().toDateString();

Proceso = "Nuevo";

app.controller('ConsultaTercerosController', function ConsultaTercerosController($scope, $rootScope, $location, SrvComboTabla, SrvTerceros, SrvCiudades) {

    $('#lbltituloPagina').text("Maestro de Terceros");
    $('#lblRutaPagina').text("Terceros");

    var Lista_Ciudades = [];

    Maestro_Terceros_Obtener();



    function Maestro_Terceros_Obtener() {
        Terceros_Storage = [];
        AlmacenTerceros = new DevExpress.data.ArrayStore({
            key: "IdSeguridad",
            data: Terceros_Storage
        });
        SrvCiudades.Obtener(false).then(function (ciudades) {
            Lista_Ciudades = ciudades;
            SrvTerceros.ObtenerConPaginacion(Desde, Hasta).then(function (response) {
                Eliminar = response.Eliminar;
                Agregar = response.Ingresar;
                Editar = response.Editar
                $rootScope.Edicion = response.Edicion;

                $rootScope.ValidaEdicionAplicativoTercero($rootScope.Edicion)

                $rootScope.consultarTerceros(response);
                //*************************************************************************				
                CantRegCargados = AlmacenTerceros._array.length;
                CargarAsyn();
                imagen_de_carga = false;
                function CargarAsyn() {
                    SrvTerceros.ObtenerConPaginacion(CantRegCargados, TotalRegistros).then(function (data) {
                        CantRegCargados += data.Datos.length;
                        data = data.Datos;
                        if (data.length > 0) {
                            $rootScope.CargarTerceros(data);
                            CargarAsyn();
                        } else {
                            imagen_de_carga = true;
                            $('#waitRegistros').hide();
                        }

                    });
                }
                //*************************************************************************	
            });
        });
    }



    $scope.CodigoTercero;
    //Consultar Terceros

    $rootScope.consultarTerceros = function (data) {

        Agregar = data.Ingresar;
        Editar = data.Editar;
        Eliminar = data.Eliminar;

        data = data.Datos;
        Terceros = data;

        $rootScope.CargarTerceros(Terceros);
        $("#gridTerceros").dxDataGrid({
            dataSource: {
                store: AlmacenTerceros,
                reshapeOnPush: true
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
            keyExpr: "StrIdTercero",
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            columnChooser: {
                enabled: true,
                mode: "select",
                title: "Selector de Columnas"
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
                            Maestro_Terceros_Obtener();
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
				            TercerosIrAGestion();
				            $rootScope.NuevoTercero();
				        }
				    }
				})
            },
            onFocusedRowChanged: function (e) {
                try {
                    CodigoTerceroGlobal = e.row.key;
                } catch (e) {
                    $("#gridTerceros").dxDataGrid("instance").refresh();
                }
            },
            columns: [
			{
			    caption: "Gestión",
			    width: "auto",
			    cellTemplate: function (container, options) {



			        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
			        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

			        $("<div>")
						.append(
							$("<a style='display: inline-block; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
							    elementAttr: { title: "Editar" },
							    onClick: function () {
							        TercerosIrAGestion();
							        $rootScope.editarTercero(options.data);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
					.append(
							$("<a style='display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
							    elementAttr: { title: "Eliminar" },
							    onClick: function () {
							        LoadSwalConfirm('error', 'Proceso', '¿Desea eliminar el registro ' + options.data.StrIdTercero + '?', 'btn btn-danger', 'Aceptar', 'btn btn-light', 'Cancelar', $rootScope.EliminarTercero, options.data.IdSeguridad);
							    }
							}).removeClass("dx-button dx-button-normal dx-widget")
					)
						.append($(""))
						.appendTo(container);
			    }
			},

			{
			    caption: "Tipo Id.",
			    dataField: "StrTipoId",
			    dataType: "string",
			    visible: false
			}, {
			    dataField: "StrIdTercero",
			    caption: "Número Identificación",
			    dataType: "string",
			    visible: false
			}, {
			    dataField: "Identificacion",
			    caption: "Identificación",
			    dataType: "string"
			}, {
			    caption: "Nombre",
			    dataField: "StrNombre",
			    dataType: "string"
			}, {
			    caption: "Dirección",
			    dataField: "StrDireccion",
			    dataType: "string"
			}, {
			    caption: "Teléfono",
			    dataField: "StrTelefono",
			    dataType: "string"
			},

			{
			    caption: "Ciudad",
			    dataField: "StrCiudad",
			    lookup: {
			        dataSource: Lista_Ciudades,
			        valueExpr: "Codigo",
			        displayExpr: "Descripcion"
			    }
			},
			{
			    caption: "Código Ciudad",
			    dataField: "StrCiudad",
			    dataType: "string",
			    visible: false
			}, {
			    caption: "Email Fac. E",
			    dataField: "StrMailFE",
			    dataType: "string",
			    visible: false
			}, {
			    caption: "Fecha Ingreso",
			    dataField: "DatFechaIngreso",
			    dataType: "datetime",
			    displayFormat: "yyyy-MM-dd HH:mm:ss",
			    visible: false
			}, {
			    caption: "Fecha Actualización",
			    dataField: "DatFechaAct",
			    dataType: "date",
			    displayFormat: "yyyy-MM-dd HH:mm:ss",
			    visible: false
			}
			, {
			    caption: "Tipo Persona",
			    dataField: "IntTipoPersona",
			    dataType: "string",
			    visible: false
			},
			{
			    caption: "Estado",
			    dataField: "IntTEstado",
			    dataType: "string",
			    visible: false
			}
            ]
        });
        $("#gridTerceros").dxDataGrid("instance").refresh();

    }





    //Eliminar Tercero
    $rootScope.EliminarTercero = function (Tercero) {
        SrvTerceros.Eliminar(Tercero).then(function (data) {
            AlmacenTerceros.push([{
                type: "remove",
                key: Tercero
            }]);

            $("#gridTerceros").dxDataGrid("instance").refresh();
        });
    }

    //Carga los Datos al array
    $rootScope.CargarTerceros = function (data) {
        if (data != "") {
            data.forEach(function (d) {
                Terceros_Storage = d;
                AlmacenTerceros.push([{ type: "insert", data: Terceros_Storage }]);
            });
        }
    }


    //function CargarTerceros(data) {
    //    if (data != "") {
    //        data.forEach(function (d) {
    //            Terceros_Storage = d;
    //            AlmacenTerceros.push([{ type: "insert", data: Terceros_Storage }]);
    //        });
    //    }
    //}

});

var txt_hgi_Tercero_FechaIng = new Date().toDateString();

app.controller('GestionTercerosController', function GestionTercerosController($scope, $rootScope, $location, SrvTerceros, SrvComboTabla, SrvDatosFijos, SrvSectores, SrvTiposTerceros, SrvSucursales, SrvBarrios, SrvVendedores, SrvEntidadesFinancieras, SrvCiudades, SrvCausas) {


    $("#summary_Terceros").dxValidationSummary(
		{
		    validationGroup: GrupoValidarTerceroGestion
		});

    $scope.Edicion;

    //Validar Edición
    $rootScope.ValidaEdicionAplicativoTercero = function (edicion) {

        $scope.Edicion = edicion;
        //Controlar Tab según la edición del aplicativo		
        switch (edicion) {
            case -1: //Happgi Factura	

                $('#Estado').keydown(function (data) {
                    if (data.keyCode == 13 || data.keyCode == 113) {
                        CambiarTabTerceros("Tributaria");
                        setTimeout(function (e) {
                            $("#txt_filtro_RegimenVentas").focus();
                        }, 400);

                    }
                });

                break;

            case 1://Happgi Plus
                setTimeout(function () {

                    CargarTipoTercero(16);
                    Actualiza_TabIndex_Ciudad(17);
                    CargarSector(18);
                    CargarSucursal(19);
                    CargarBarrio(20);
                    CargarVendedor(21);
                    $("#txtTercero_Cuenta").dxTextBox({
                        tabIndex: 22
                    });
                    $("#txtTipo").dxSelectBox({
                        tabIndex: 23
                    });
                    CargarEntidad(24);
                    CargarCiudadBanco(25);
                    $("#txtTercero_CodigoBanco").dxTextBox({
                        tabIndex: 26
                    });
                    $("#txtTercero_LineaNegocio").dxTextBox({
                        tabIndex: 27
                    });
                    $("#txtTercero_Descuento").dxNumberBox({
                        tabIndex: 28
                    });
                    $("#txtTercero_DocumentoAuxiliar").dxNumberBox({ tabIndex: 29 });

                    CargarPostalCodigoDIAN(30);

                    $("#txtTercero_Direccion2").dxTextBox({
                        tabIndex: 31
                    });
                    Actualiza_TabIndex_Estado(32);
                    CargarCausaRetiro(33);
                    $("#txtTercero_FechaRetiro").dxDateBox({
                        tabIndex: 34
                    });
                    //$("#txtTercero_Marcado").dxCheckBox({ tabIndex: 34 });
                    //$("#txtTercero_ActualizaNombre").dxCheckBox({ tabIndex: 35 });
                    //$("#txtTercero_SMS").dxCheckBox({ tabIndex: 36 });
                    //$("#txtTercero_EmailHabeasData").dxCheckBox({ tabIndex: 37 });
                    //$("#txtTercero_TelefonoHabeasData").dxCheckBox({ tabIndex: 38 });
                    //$("#txtTercero_DireccionHabeasData").dxCheckBox({ tabIndex: 39 });
                    Actualiza_TabIndex_RegimenVentas(35);
                    //$("#txtTercero_Regimen_Fiscal").dxSelectBox({ tabIndex: 41 });
                    $("#txtTercero_Resp05").dxCheckBox({
                        tabIndex: 36
                    });
                    $("#txtTercero_Resp07").dxCheckBox({ tabIndex: 37 });
                    $("#txtTercero_Resp09").dxCheckBox({ tabIndex: 38 });
                    $("#txtTercero_Resp13").dxCheckBox({
                        tabIndex: 39
                    });
                    $("#txtTercero_Resp15").dxCheckBox({ tabIndex: 40 });
                    $("#txtTercero_Resp35").dxCheckBox({ tabIndex: 41 });
                    $("#txtTercero_RetenedorIca").dxCheckBox({ tabIndex: 42 });
                    $("#txtTercero_NoManejaBaseReteIva").dxCheckBox({ tabIndex: 43 });
                    $("#txtTercero_NoManejaBaseReteFte").dxCheckBox({
                        tabIndex: 44
                    });
                    $("#txtTercero_ContratoEstabilidadJuridica").dxCheckBox({ tabIndex: 45 });
                    Actualiza_TabIndex_ActividadEconomica(46);

                    $('#ActividadEconomica').keydown(function (data) {
                        if (data.keyCode == 13 || data.keyCode == 113) {
                            CambiarTabTerceros("Parametros");
                            setTimeout(function (e) {
                                $("#TxtTerceros_Observaciones").focus();
                            }, 400);

                        }
                    });

                    $("#TxtTerceros_Observaciones").dxTextArea({ tabIndex: 47});
                    $("#BtnGuardarTercero").dxButton({
                        tabIndex: 48
                    });


                }, 500);
                break;
            case 3:
                CargarSector(18);
            default:
        }


        //Funciones de Carga de maestros 
        //Sector
        function CargarSector(index) {
            SrvSectores.ObtenerSinPermiso().then(function (data) {
                Actualiza_Maestro_Sector(data);
                Campo_Requerido_Sector("ValidarGestionTerceros");
                Actualiza_TabIndex_Sector(index);
            });
        }
        //TipoTercero
        function CargarTipoTercero(index) {
            SrvTiposTerceros.ObtenerSinPermiso().then(function (data) {
                Actualiza_Maestro_TipoTercero(data);
                Campo_Requerido_TipoTercero("ValidarGestionTerceros");
                Actualiza_TabIndex_TipoTercero(index);
            });
        }
        //Sucursal
        function CargarSucursal(index) {
            SrvSucursales.ObtenerSinPermiso().then(function (data) {
                Actualiza_Maestro_Sucursal(data);
                Campo_Requerido_Sucursal("ValidarGestionTerceros");
                Actualiza_TabIndex_Sucursal(index);
            });
        }
        //Barrio
        function CargarBarrio(index) {
            SrvBarrios.ObtenerSinPermiso().then(function (data) {
                Actualiza_Maestro_Barrio(data);
                Campo_Requerido_Barrio("ValidarGestionTerceros");
                Actualiza_TabIndex_Barrio(index);
            });
        }

        //Vendedor
        function CargarVendedor(index) {
            SrvVendedores.ObtenerSinPermiso().then(function (data) {
                Actualiza_Maestro_Vendedor(data);
                Campo_Requerido_Vendedor("ValidarGestionTerceros");
                Actualiza_TabIndex_Vendedor(index);
            });
        }


        //CargarCiudadBanco
        function CargarCiudadBanco(index) {
            SrvCiudades.ObtenerSinPermiso().then(function (data) {
                Actualiza_Maestro_CiudadBanco(data);
                Campo_Requerido_CiudadBanco("ValidarGestionTerceros");
                Actualiza_TabIndex_CiudadBanco(index);
            });
        }

        //Entidad Financiera
        function CargarEntidad(index) {
            SrvEntidadesFinancieras.ObtenerSinPermiso().then(function (data) {
                Actualiza_Maestro_EntidadFinanciera(data);
                Campo_Requerido_EntidadFinanciera("ValidarGestionTerceros");
                Actualiza_TabIndex_EntidadFinanciera(index);
            });
        }

        //Causa Codigo Postal DIAN
        function CargarPostalCodigoDIAN(index) {
            //SrvEntidadesFinancieras.ObtenerSinPermiso().then(function (data) {
            //Actualiza_Maestro_PostalCodigoDIAN(data);
            Campo_Requerido_PostalCodigoDIAN("ValidarGestionTerceros");
            Actualiza_TabIndex_PostalCodigoDIAN(index);
            //});
        }


        //Causa Retiro
        function CargarCausaRetiro(index) {
            SrvCausas.ObtenerSinPermiso().then(function (data) {
                Actualiza_Maestro_CausaRetiro(data);
                Campo_Requerido_CausaRetiro("ValidarGestionTerceros");
                Actualiza_TabIndex_CausaRetiro(index);
            });
        }
    }

    //***********************************************

    $("#txtTercero_Id").dxTextBox({
        tabIndex: 0,
        name: "controltxtTercero_Id",
        onValueChanged: function (data) {
        	
        	Datos_Tercero_Codigo = data.value.replace(/ /g, "");

        	$("#txtTercero_Id").dxTextBox({ value: Datos_Tercero_Codigo });

            if (Datos_Tercero_Codigo != "" && Datos_Tercero_Codigo != undefined) {
                CalcularDV();
            }
        }
			, onFocusOut: function (data) {

			    if (Proceso == "Nuevo") {
			        MaestroExiste(AlmacenTerceros, "StrIdTercero", "StrNombre", data.component._changedValue);
			    }
			}
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "La Identificación es requerida."
        },
			//{
			////Valida que el campo solo contenga números
			//type: "pattern",
			//pattern: "^[0-9]+$",
			//message: "El código no debe contener letras ni caracteres especiales."
			//}, 
		{
		    type: "stringLength",
		    max: 50,
		    min: 6,
		    message: "El número de identificación no puede ser mayor a 50 digitos ni menor a 6"
		}]

    });

    $("#txtTercero_Dv").dxTextBox({
        //tabIndex: 1,
        disabled: true,
        name: "controltxtTercero_Dv",
        onValueChanged: function (data) {
            Datos_Tercero_Dv = data.value;
        }
    });

    $("#txtTercero_Nombre").dxTextBox({
        //tabIndex: 2,
        readOnly: true,
        name: "controltxtTercero_Nombre",
        onValueChanged: function (data) {
            Datos_Tercero_Nombre = data.value;
        }
    });

    SrvComboTabla.ObtenerFiltro({
        Nombre: 'TipoId',
        urlapi: 'api/DatosFijos/TipoIdentificacion/',
        ValidarVacio: true,
        index: 1,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarTerceroGestion,
    }).then(function (Datos) {
        $scope.txtTercero_Tipo_Id = Datos;
    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Tipo de Persona',
        Nombre: 'TipoPersona',
        urlapi: '/api/DatosFijos/TipoPersona/',
        ValidarVacio: true,
        index: 2,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarTerceroGestion,
        Nombre_Function: "TeclaEnterTerceroTipoPersona();",
    }).then(function (Datos) {
        $scope.txtTercero_Tipo_Persona = Datos;
    });


    $("#txtTercero_PApellido").dxTextBox({
        tabIndex: 3,
        name: "controltxtTercero_Tercero_PApellido",
        onValueChanged: function (data) {
            Datos_Tercero_PApellido = data.value;
            Concatenar();
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "El primer Apellido es requerido."

        }, {
            type: "stringLength",
            max: 150,
            min: 0,
            message: "El primer apellido no puede ser mayor a los 150 caracteres"

        }]
    });


    $("#txtTercero_SApellido").dxTextBox({
        tabIndex: 4,
        name: "controltxtTercero_Tercero_SApellido",
        onValueChanged: function (data) {
            Datos_Tercero_SApellido = data.value;
            Concatenar();
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El segundo apellido no puede ser mayor a los 50 caracteres"

        }]
    });

    $("#txtTercero_PNombre").dxTextBox({
        tabIndex: 5,
        name: "controltxtTercero_Tercero_PNombre",
        onValueChanged: function (data) {
            Datos_Tercero_PNombre = data.value;
            Concatenar();
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: 'custom', validationCallback: function (options) {
                if ((txt_hgi_TipoPersona == '1') && (Datos_Tercero_PNombre == '')) {
                    options.rule.message = "El primer Nombre es requerido.";
                    return false;
                } else {
                    return true;
                }
            }
        }]
    });


    $("#txtTercero_SNombre").dxTextBox({
        tabIndex: 6,
        name: "controltxtTercero_Tercero_SNombre",
        onValueChanged: function (data) {
            Datos_Tercero_SNombre = data.value;
            Concatenar();
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El segundo nombre no puede ser mayor a los 50 caracteres"

        }]
    });


    $("#txtTercero_NombreComercial").dxTextBox({
        tabIndex: 7,
        name: "controltxtTercero_Tercero_NombreComercial",
        onValueChanged: function (data) {
            Datos_Tercero_NombreCom = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "stringLength",
            max: 150,
            min: 0,
            message: "El nombre comercial no puede ser mayor a los 150 caracteres"

        }]
    });


    $("#txtTercero_FechaIng").dxDateBox({
        value: txt_hgi_Tercero_FechaIng,
        dataType: "date",
        value: now,
        accessKey: "txtTercero_FechaIng",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 8,
        onValueChanged: function (data) {
            txt_hgi_Tercero_FechaIng = new Date(data.value).toDateString();
        }
    });



    $("#txtTercero_Direccion").dxTextBox({
        tabIndex: 9,
        name: "controltxtTercero_Direccion",
        onValueChanged: function (data) {
            Datos_Tercero_Direccion = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{

            type: "required",
            message: "La dirección es requerida."
        }, {
            type: "stringLength",
            max: 80,
            min: 5,
            message: "La dirección no puede ser mayor a los 80 caracteres."
        }]

    });


    $("#txtTercero_Celular").dxNumberBox({
        tabIndex: 10,
        name: "controltxtTercero_Celular",
        onValueChanged: function (data) {
            Datos_Tercero_Celular = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El celular no puede ser mayor a los 50 digitos"

        }]
    });



    $("#txtTercero_Email").dxTextBox({
        tabIndex: 11,
        name: "controltxtTercero_Email",
        onValueChanged: function (data) {
            Datos_Tercero_Email = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "email",
            message: "El  Email no tiene el formato correcto"
        }, {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El Email no puede ser mayor a los 50 caracteres"
        }]
    });

    $("#txtTercero_Telefono").dxTextBox({
        tabIndex: 12,
        name: "controltxtTercero_Telefono",
        onValueChanged: function (data) {
            Datos_Tercero_StrTelefono = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "El Teléfono es requerido."
        }, {

            type: "stringLength",
            max: 80,
            min: 0,
            message: "El teléfono no puede ser mayor a los 80 caracteres."
        }]
    });


    $("#txtTercero_Fax").dxTextBox({
        tabIndex: 13,
        name: "controltxtTercero_Fax",
        onValueChanged: function (data) {
            Datos_Tercero_Fax = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El fax no puede ser mayor a los 50 caracteres."

        }]
    });

    $("#txtTercero_EmailFE").dxTextBox({
        tabIndex: 14,
        name: "controltxtTercero_EmailFE",
        onValueChanged: function (data) {
            Datos_Tercero_EmailFE = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "El EmailFE es requerido."
        }, {
            type: "email",
            message: "El EmailFE no tiene el formato correcto"
        }, {

            type: "stringLength",
            max: 200,
            message: "El EmailFE no puede ser mayor a los 200 caracteres"

        }]
    });

    $("#txtTercero_Web").dxTextBox({
        tabIndex: 15,
        name: "controltxtTercero_Web",
        onValueChanged: function (data) {
            Datos_Tercero_Web = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "stringLength",
            max: 200,
            min: 0,
            message: "La página web no puede ser mayor a los 200 caracteres."

        }]
    });




    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Tipo Tercero',
        Nombre: 'TipoTercero',
        urlapi: '/api/TiposTerceros/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 16,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarTerceroGestion
    }).then(function (Datos) {
        $scope.txtTercero_TipoTercero = Datos;
    });


    SrvComboTabla.ObtenerFiltro({
        Nombre: 'Ciudad',
        urlapi: '/api/Ciudades/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 17,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarTerceroGestion
    }).then(function (Datos) {
        $scope.txtTercero_Ciudad = Datos;
    });

    //Códigos Postales DIAN
    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Códigos Postales DIAN',
        Nombre: 'PostalCodigoDIAN',
        urlapi: '/api/FEListasApi/Consultar?codigo_lista=1',
        ValidarVacio: true,
        index: 19,
        LargoCodigo: 3,
        LargoTexto: 9,
        //Grupo_Validacion: GrupoValidarTerceroGestion
    }
	).then(function (Datos) {
	    $scope.txtTercero_CodigoPostalDIAN = Datos;
	});

    //Campo Sector Edición Plus
    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Sector',
        Nombre: 'Sector',
        //urlapi: 'api/Sectores/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 100,
        LargoCodigo: 3,
        LargoTexto: 9,
        //Grupo_Validacion: GrupoValidarTerceroGestion
    }).then(function (Datos) {
        $scope.txtTercero_Sector = Datos;
    });

    //Campo Sucursal Edición Plus
    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Sucursal',
        Nombre: 'Sucursal',
        //urlapi: 'api/Sucursales/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 100,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: ($rootScope.Edicion >= 1) ? GrupoValidarTerceroGestion : ""
    }).then(function (Datos) {
        $scope.txtTercero_Sucursal = Datos;
    });


    //Campo Barrio Edición Plus
    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Barrio',
        Nombre: 'Barrio',
        //urlapi: 'api/Barrios/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 100,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: ($rootScope.Edicion >= 1) ? GrupoValidarTerceroGestion : ""
    }).then(function (Datos) {
        $scope.txtTercero_Barrio = Datos;
    });

    //Campo Vendedor Edición Plus
    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Vendedor',
        Nombre: 'Vendedor',
        //urlapi: 'api/Vendedores/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 100,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: ($rootScope.Edicion >= 1) ? GrupoValidarTerceroGestion : ""
    }).then(function (Datos) {
        $scope.txtTercero_Vendedor = Datos;
    });


    //Campo Cuenta Edición Plus
    $("#txtTercero_Cuenta").dxTextBox({
        tabIndex: 100,
        name: "controltxtTercero_Cuenta",
        onValueChanged: function (data) {
            Datos_Tercero_Cuenta = data.value;
        }
    }).dxValidator({
        Grupo_Validacion: ($rootScope.Edicion >= 1) ? GrupoValidarTerceroGestion : "",
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La cuenta no puede ser mayor a los 50 caracteres."

        }]
    });


    //Campo Tipo Edición Plus
    SrvDatosFijos.TipoTercero().then(function (Datos) {
        $("#txtTipo").dxSelectBox({
            tabIndex: 100,
            dataSource: Datos,
            displayExpr: "Descripcion",
            valueExpr: "Codigo",
            value: 0,
            searchEnabled: true,
            onValueChanged: function (data) {
                Datos_Tercero_Tipo = data.value;

            }
        });
    });


    //Campo Entidad Edición Plus
    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Entidad Financiera',
        Nombre: 'EntidadFinanciera',
        //urlapi: 'api/EntidadesFinancieras/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 100,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: ($rootScope.Edicion >= 1) ? GrupoValidarTerceroGestion : ""
    }).then(function (Datos) {
        $scope.txtTercero_Entidad = Datos;
    });

    //Campo Ciudad Movimiento Edición Plus
    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Ciudad Banco',
        Nombre: 'CiudadBanco',
        //urlapi: '/api/Ciudades/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 100,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: ($rootScope.Edicion >= 1) ? GrupoValidarTerceroGestion : ""
    }).then(function (Datos) {
        $scope.txtTercero_CiudadBanco = Datos;
    });




    //Campo  CodigoBanco Edición Plus
    $("#txtTercero_CodigoBanco").dxTextBox({
        tabIndex: 100,
        name: "controltxtTercero_CodigoBanco",
        onValueChanged: function (data) {
            Datos_Tercero_CodigoBanco = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El código del Movimiento no puede ser mayor a los 50 caracteres."

        }]
    });


    $("#txtTercero_LineaNegocio").dxTextBox({
        tabIndex: 18,
        name: "controltxtTercero_LineaNegocio",
        inputAttr: {
            id: "controltxtTercero_LineaNegocio",
        },
        onValueChanged: function (data) {
            Datos_Tercero_LineaNegocio = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "stringLength",
            max: 50,
            min: 0,
            message: "La linea de negocio no puede ser mayor a los 50 caracteres."

        }]
    });


    //Campo  Descuento Edición Plus
    $("#txtTercero_Descuento").dxNumberBox({
        tabIndex: 100,
        value: 0,
        max: 100,
        min: 0,
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        onValueChanged: function (data) {
            Datos_Tercero_Descuento = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "stringLength",
            max: 9,
            min: 0,
            message: "El descuento no puede tener más de 9 digitos."

        }]
    });


    //Campo  Documento Auxiliar Edición Plus
    $("#txtTercero_DocumentoAuxiliar").dxNumberBox({
        tabIndex: 100,
        value: 0,
        max: 100,
        min: 0,
        format: {
            type: "percent",
            precision: ptro_gen_porcentaje_decimales,
        },
        onValueChanged: function (data) {
            Datos_Tercero_DocumentoAuxiliar = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "stringLength",
            max: 9,
            min: 0,
            message: "El documento auxiliar no puede tener más de 9 digitos."

        }]
    });


    //Campo Causa retiro Edición  1 Happgi Plus
    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Causa Retiro',
        Nombre: 'CausaRetiro',
        urlapi: '/api/Causas/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 32,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: ($rootScope.Edicion >= 1) ? GrupoValidarTerceroGestion : ""
    }).then(function (Datos) {
        $scope.txtTercero_CausaRetiro = Datos;
    });


    //Campo Dirección Alternativa Edición Plus
    $("#txtTercero_Direccion2").dxTextBox({
        tabIndex: 100,
        name: "controltxtTercero_Direccion2",
        onValueChanged: function (data) {
            Datos_Tercero_Direccion2 = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "stringLength",
            max: 80,
            min: 0,
            message: "La dirección alternativa no puede ser mayor a los 80 caracteres."
        }]

    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Estado',
        Nombre: 'Estado',
        urlapi: 'api/EstadoTerceros/Consultar',
        ValidarVacio: true,
        index: 20,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarTerceroGestion,
    }).then(function (Datos) {
        $scope.txtTercero_Estado = Datos;
    });


    //Campo Fecha Retiro Edición Plus

    $("#txtTercero_FechaRetiro").dxDateBox({
        value: txt_hgi_txtTercero_FechaRe,
        dataType: "date",
        accessKey: "txtTercero_FechaRetiro",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 100
    , onValueChanged: function (data) {
        if (data.value == "") {
            txt_hgi_txtTercero_FechaRe = "";
        } else {
            txt_hgi_txtTercero_FechaRe = new Date(data.value).toDateString();
        }
    }, onContentReady: function (e) {

        $('#txtTercero_FechaRetiro').keydown(function (data) {
            if (data.keyCode == 13 || data.keyCode == 113) {
                CambiarTabTerceros("Tributaria");
                setTimeout(function (e) {
                    $("#txt_filtro_RegimenVentas").focus();
                }, 400);

            }
        });

    }
    });



    //Campo  Marcado Edición Plus

    //$("#txtTercero_Marcado").dxCheckBox({
    //    tabIndex: 100,
    //    value: false,
    //    text: 'Marcado',
    //    onValueChanged: function (data) {
    //        Datos_Tercero_Marcado = (data.value) ? 1 : 0;
    //    }
    //});


    ////Campo  Actualiza Nombre Edición Plus

    //$("#txtTercero_ActualizaNombre").dxCheckBox({
    //    tabIndex: 100,
    //    value: false,
    //    text: 'Actualiza Nombre',
    //    onValueChanged: function (data) {
    //        Datos_Tercero_ActualizaNombre = (data.value) ? 1 : 0;
    //    }
    //});



    //Habeas Data
    //Campo SMS para la edición 1 de Happgi PLus 

    $("#txtTercero_SMS").dxCheckBox({
        tabIndex: 100,
        value: false,
        text: 'SMS',
        onValueChanged: function (data) {
            Datos_Tercero_SMS = (data.value) ? 1 : 0;
        }
    });

    $("#txtTercero_EmailHabeasData").dxCheckBox({
        tabIndex: 100,
        value: false,
        text: 'Email',
        onValueChanged: function (data) {
            Datos_Tercero_EmailHabeasData = (data.value) ? 1 : 0;
        }
    });

    $("#txtTercero_TelefonoHabeasData").dxCheckBox({
        tabIndex: 100,
        value: false,
        text: 'Teléfono',
        onValueChanged: function (data) {
            Datos_Tercero_TelefonoHabeasData = (data.value) ? 1 : 0;
        }
    });

    $("#txtTercero_DireccionHabeasData").dxCheckBox({
        tabIndex: 100,
        value: false,
        text: 'Dirección',
        onValueChanged: function (data) {
            Datos_Tercero_DireccionHabeasData = (data.value) ? 1 : 0;
        },
        onContentReady: function (e) {

            $('#txtTercero_DireccionHabeasData').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    CambiarTabTerceros("Tributaria");
                    setTimeout(function (e) {
                        $("#txt_filtro_RegimenVentas").focus();
                    }, 400);

                }
            });

        }
    });



    // Tab Información Administrativa

    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Regimen Ventas',
        Nombre: 'RegimenVentas',
        urlapi: 'api/RegimenVentas/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 20,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarTerceroGestion
    }).then(function (Datos) {
        $scope.txtTercero_Regimen_Ventas = Datos;
    });


    //Campo Regimen Fiscal Edición 1 Happgi Plus
    //SrvDatosFijos.RegimenFiscal().then(function (Datos) {
    //    $("#txtTercero_Regimen_Fiscal").dxSelectBox({
    //        tabIndex: 100,
    //        dataSource: Datos,
    //        displayExpr: "Descripcion",
    //        valueExpr: "Codigo",
    //        value: 0,
    //        searchEnabled: true,
    //        onValueChanged: function (data) {
    //            Datos_Tercero_RegimenFiscal = data.value;

    //        }
    //    });
    //});


    $("#txtTercero_Resp05").dxCheckBox({
        tabIndex: 21,
        value: false,
        text: '05 - Impto. renta y compl. régimen ordinario',
        onValueChanged: function (data) {
            Datos_Tercero_Resp05 = data.value;
        }
    });

    $("#txtTercero_Resp07").dxCheckBox({
        tabIndex: 22,
        value: false,
        text: '07 - Retención en la fuente a título de renta',
        onValueChanged: function (data) {
            Datos_Tercero_Resp07 = data.value;
        }
    });

    $("#txtTercero_Resp09").dxCheckBox({
        tabIndex: 23,
        value: false,
        text: '09 - Retención en la fuente en el IVA',
        onValueChanged: function (data) {
            Datos_Tercero_Resp09 = data.value;
        }
    });

    $("#txtTercero_Resp13").dxCheckBox({
        tabIndex: 24,
        value: false,
        text: '13 - Gran Contribuyente',
        onValueChanged: function (data) {
            Datos_Tercero_Resp13 = data.value;
        }
    });

    $("#txtTercero_Resp15").dxCheckBox({
        tabIndex: 25,
        value: false,
        text: '15 - Auto Retenedor',
        onValueChanged: function (data) {
            Datos_Tercero_Resp15 = data.value;
        }
    });

    $("#txtTercero_Resp35").dxCheckBox({
        tabIndex: 26,
        value: false,
        text: '35 - Impuesto sobre la renta para la equidad CREE',
        onValueChanged: function (data) {
            Datos_Tercero_Resp35 = data.value;
        }
    });


    $("#TxtTerceros_Observaciones").dxTextArea({
        tabIndex: 20,
        name: "control_Observaciones",
        onValueChanged: function (data) {
            Datos_Tercero_Observaciones = data.value;
        },
    });





    // Campos Edición 1 Happgi Plus
    // Otros

    $("#txtTercero_RetenedorIca").dxCheckBox({
        tabIndex: 100,
        value: false,
        text: 'Retención Ica',
        onValueChanged: function (data) {
            Datos_Tercero_RetenedorIca = (data.value) ? 1 : 0;
        }
    });


    $("#txtTercero_NoManejaBaseReteIva").dxCheckBox({
        tabIndex: 100,
        value: false,
        text: 'No Maneja Base Rete Iva',
        onValueChanged: function (data) {
            Datos_Tercero_NoManejaBaseReteIva = (data.value) ? 1 : 0;
        }
    });

    $("#txtTercero_NoManejaBaseReteFte").dxCheckBox({
        tabIndex: 100,
        value: false,
        text: 'No Maneja Base Rete Fte',
        onValueChanged: function (data) {
            Datos_Tercero_NoManejaBaseReteFte = (data.value) ? 1 : 0;
        }
    });

    $("#txtTercero_ContratoEstabilidadJuridica").dxCheckBox({
        tabIndex: 100,
        value: false,
        text: 'Contrato Estabilidad Jurídica',
        onValueChanged: function (data) {
            Datos_Tercero_ContratoEstabilidadJuridica = (data.value) ? 1 : 0;
        }
    });


    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Actividad Económica',
        Nombre: 'ActividadEconomica',
        urlapi: '/api/ActividadesEconomicas/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 27,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarTerceroGestion
    }).then(function (Datos) {
        $scope.txtTercero_Actividad_Economica = Datos;
    });



    //Botoón guardar
    $("#BtnGuardarTercero").dxButton({
        tabIndex: 28,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: GrupoValidarTerceroGestion,
        onClick: function (e) {
            var result = e.validationGroup.validate();
            if (result.isValid) {
                GuardarTercero();
            }
        }

    });

    $("#BtnCancelarTercero").dxButton({
        icon: "close",
        text: "Cerrar",
        type: "normal",
        onClick: function (e) {
            TercerosIrAConsulta();
        }
    });

    function Concatenar() {
        var nombre_tercero = Datos_Tercero_PApellido + " " + Datos_Tercero_SApellido + " " + Datos_Tercero_PNombre + " " + Datos_Tercero_SNombre;

        $("#txtTercero_Nombre").dxTextBox({
            value: nombre_tercero
        });
    }

    function CalcularDV() {
        SrvTerceros.ObtenerDv(Datos_Tercero_Codigo).then(function (response) {
            $("#txtTercero_Dv").dxTextBox({
                value: response.dv
            });
        });
    }

    function GuardarTercero() {
        //Nuevo
        if (Proceso == "Nuevo") {

            var ObjTercero = ({

                StrIdTercero: Datos_Tercero_Codigo,
                IntDv: Datos_Tercero_Dv,
                StrNombre: Datos_Tercero_Nombre,
                StrApellido1: Datos_Tercero_PApellido,
                StrApellido2: Datos_Tercero_SApellido,
                StrNombre1: Datos_Tercero_PNombre,
                StrNombre2: Datos_Tercero_SNombre,
                StrNombreComercial: Datos_Tercero_NombreCom,
                DatFechaIngreso: txt_hgi_Tercero_FechaIng,
                StrDireccion: Datos_Tercero_Direccion,
                StrTelefono: Datos_Tercero_StrTelefono,
                StrCelular: Datos_Tercero_Celular,
                IntTipoPersona: txt_hgi_TipoPersona,
                StrActividadEco: txt_hgi_ActividadEconomica,
                IntTipoTercero: txt_hgi_TipoTercero,
                StrCiudad: txt_hgi_Ciudad,
                StrTipoId: txt_hgi_TipoId,
                StrWeb: Datos_Tercero_Web,
                StrFax: Datos_Tercero_Fax,
                IntRegimen: txt_hgi_RegimenVentas,
                StrMailFE: Datos_Tercero_EmailFE,
                StrMail: Datos_Tercero_Email,
                StrCodPostal: txt_hgi_PostalCodigoDIAN,
                IntAutoRetenedor: (Datos_Tercero_Resp15 == true) ? 1 : 0,
                IntGranContribuyente: (Datos_Tercero_Resp13 == true) ? 1 : 0,
                IntResp05: (Datos_Tercero_Resp05 == true) ? 1 : 0,
                IntResp07: (Datos_Tercero_Resp07 == true) ? 1 : 0,
                IntResp09: (Datos_Tercero_Resp09 == true) ? 1 : 0,
                IntResp35: (Datos_Tercero_Resp35 == true) ? 1 : 0,
                IntTEstado: txt_hgi_Estado,
                StrLineaNegocio: Datos_Tercero_LineaNegocio,
                ///Happgi Plus
                StrSector: txt_hgi_Sector,
                StrSucursal: txt_hgi_Sucursal,
                StrBarrio: txt_hgi_Barrio,
                StrVendedor: txt_hgi_Vendedor,
                StrEntidad: txt_hgi_EntidadFinanciera,
                StrCiudadBanco: txt_hgi_CiudadBanco,
                StrCausaRetiro: txt_hgi_CausaRetiro,
                StrCuenta: Datos_Tercero_Cuenta,
                IntTipoCuenta: Datos_Tercero_Tipo,
                StrCodigoBanco: Datos_Tercero_CodigoBanco,
                IntDescuento: Datos_Tercero_Descuento,
                IntPorGenDocAux: Datos_Tercero_DocumentoAuxiliar,
                StrDireccion2: Datos_Tercero_Direccion2,
                DatFechaRetiro: txt_hgi_txtTercero_FechaRe,
                IntRetenedorIca: Datos_Tercero_RetenedorIca,
                IntNoManejaBasesReteIva: Datos_Tercero_NoManejaBaseReteIva,
                IntNoManejaBases: Datos_Tercero_NoManejaBaseReteFte,
                IntContratoEstabilidad: Datos_Tercero_ContratoEstabilidadJuridica,
                StrOtrosDatos: Datos_Tercero_Observaciones,
                //IdSeguridad: Datos_Tercero_IdSeguridad

            });

            SrvTerceros.Guardar(ObjTercero).then(function (data) {

                data = data.Datos;

                var NuevoTercero = [{
                    IdSeguridad: data.IdSeguridad,
                    Identificacion: data.Identificacion,
                    StrIdTercero: data.StrIdTercero,
                    StrNombre: data.StrNombre,
                    StrApellido1: data.StrApellido1,
                    StrApellido2: data.StrApellido2,
                    StrNombre1: data.StrNombre1,
                    StrNombre2: data.StrNombre2,
                    StrNombreComercial: data.StrNombreComercial,
                    DatFechaIngreso: data.DatFechaIngreso,
                    StrDireccion: data.StrDireccion,
                    StrTelefono: data.StrTelefono,
                    StrCelular: data.StrCelular,
                    IntTipoPersona: data.IntTipoPersona,
                    StrActividadEco: data.StrActividadEco,
                    StrCiudad: data.StrCiudad,
                    IntTipoTercero: data.IntTipoTercero,
                    Nombre_ciudad: data.Nombre_ciudad,
                    StrTipoId: data.StrTipoId,
                    StrWeb: data.StrWeb,
                    StrFax: data.StrFax,
                    IntRegimen: data.IntRegimen,
                    StrMailFE: data.StrMailFE,
                    StrMail: data.StrMail,
                    StrCodPostal: data.StrCodPostal,
                    IntAutoRetenedor: data.IntAutoRetenedor,
                    IntGranContribuyente: data.IntGranContribuyente,
                    IntResp05: data.IntResp05,
                    IntResp07: data.IntResp07,
                    IntResp09: data.IntResp09,
                    IntResp35: data.IntResp35,
                    IntTEstado: data.IntTEstado,
                    StrLineaNegocio: data.StrLineaNegocio,
                    //Happgi Plus
                    StrSector: data.StrSector,
                    StrSucursal: data.StrSucursal,
                    StrVendedor: data.StrVendedor,
                    StrBarrio: data.StrBarrio,
                    StrEntidad: data.StrEntidad,
                    StrCiudadBanco: data.StrCiudadBanco,
                    StrCausaRetiro: data.StrCausaRetiro,
                    StrCuenta: data.StrCuenta,
                    IntTipoCuenta: data.IntTipoCuenta,
                    StrCodigoBanco: data.StrCodigoBanco,
                    IntDescuento: data.IntDescuento,
                    IntPorGenDocAux: data.IntPorGenDocAux,
                    StrDireccion2: data.StrDireccion2,
                    DatFechaRetiro: data.DatFechaRetiro,
                    IntRetenedorIca: data.IntRetenedorIca,
                    IntNoManejaBasesReteIva: data.IntNoManejaBasesReteIva,
                    IntNoManejaBases: data.IntNoManejaBases,
                    IntContratoEstabilidad: data.IntContratoEstabilidad,
                    StrOtrosDatos: data.StrOtrosDatos,

                }];

                CodigoTerceroGlobal = data.IdSeguridad;
                $rootScope.CargarTerceros(NuevoTercero);
                FocoRegistro(data.StrIdTercero);


                $("#gridTerceros").dxDataGrid("instance").refresh();
                $("#gridTerceros").dxDataGrid("instance").focus();

                TercerosIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');

            }, function (response) {
                //$('#txtTercero_Id').focus();
            });
        }
        //Editar
        if (Proceso == "Editar") {

            var ObjTercero = ({

                IdSeguridad: CodigoTerceroGlobal,
                StrIdTercero: Datos_Tercero_Codigo,
                IntDv: Datos_Tercero_Dv,
                StrNombre: Datos_Tercero_Nombre,
                StrApellido1: Datos_Tercero_PApellido,
                StrApellido2: Datos_Tercero_SApellido,
                StrNombre1: Datos_Tercero_PNombre,
                StrNombre2: Datos_Tercero_SNombre,
                StrNombreComercial: Datos_Tercero_NombreCom,
                DatFechaIngreso: txt_hgi_Tercero_FechaIng,
                StrDireccion: Datos_Tercero_Direccion,
                StrTelefono: Datos_Tercero_StrTelefono,
                StrCelular: Datos_Tercero_Celular,
                IntTipoPersona: txt_hgi_TipoPersona,
                StrActividadEco: txt_hgi_ActividadEconomica,
                IntTipoTercero: txt_hgi_TipoTercero,
                StrCiudad: txt_hgi_Ciudad,
                StrTipoId: txt_hgi_TipoId,
                StrWeb: Datos_Tercero_Web,
                StrFax: Datos_Tercero_Fax,
                IntRegimen: txt_hgi_RegimenVentas,
                StrMailFE: Datos_Tercero_EmailFE,
                StrMail: Datos_Tercero_Email,
                StrCodPostal: txt_hgi_PostalCodigoDIAN,
                IntAutoRetenedor: (Datos_Tercero_Resp15 == true) ? 1 : 0,
                IntGranContribuyente: (Datos_Tercero_Resp13 == true) ? 1 : 0,
                IntResp05: (Datos_Tercero_Resp05 == true) ? 1 : 0,
                IntResp07: (Datos_Tercero_Resp07 == true) ? 1 : 0,
                IntResp09: (Datos_Tercero_Resp09 == true) ? 1 : 0,
                IntResp35: (Datos_Tercero_Resp35 == true) ? 1 : 0,
                IntTEstado: txt_hgi_Estado,
                StrLineaNegocio: Datos_Tercero_LineaNegocio,
                ///Happgi Plus
                StrSector: txt_hgi_Sector,
                StrSucursal: txt_hgi_Sucursal,
                StrBarrio: txt_hgi_Barrio,
                StrVendedor: txt_hgi_Vendedor,
                StrEntidad: txt_hgi_EntidadFinanciera,
                StrCiudadBanco: txt_hgi_CiudadBanco,
                StrCausaRetiro: txt_hgi_CausaRetiro,
                StrCuenta: Datos_Tercero_Cuenta,
                IntTipoCuenta: Datos_Tercero_Tipo,
                StrCodigoBanco: Datos_Tercero_CodigoBanco,
                IntDescuento: Datos_Tercero_Descuento,
                IntPorGenDocAux: Datos_Tercero_DocumentoAuxiliar,
                StrDireccion2: Datos_Tercero_Direccion2,
                DatFechaRetiro: txt_hgi_txtTercero_FechaRe,
                IntRetenedorIca: Datos_Tercero_RetenedorIca,
                IntNoManejaBasesReteIva: Datos_Tercero_NoManejaBaseReteIva,
                IntNoManejaBases: Datos_Tercero_NoManejaBaseReteFte,
                IntContratoEstabilidad: Datos_Tercero_ContratoEstabilidadJuridica,
                StrOtrosDatos: Datos_Tercero_Observaciones,
                //IdSeguridad: Datos_Tercero_IdSeguridad

            });

            SrvTerceros.Editar(ObjTercero).then(function (data) {

                data = data.Datos;

                var TerceroActualizada = {

                    IdSeguridad: data.IdSeguridad,
                    Identificacion: data.Identificacion,
                    StrIdTercero: data.StrIdTercero,
                    StrNombre: data.StrNombre,
                    StrApellido1: data.StrApellido1,
                    StrApellido2: data.StrApellido2,
                    StrNombre1: data.StrNombre1,
                    StrNombre2: data.StrNombre2,
                    StrNombreComercial: data.StrNombreComercial,
                    DatFechaIngreso: data.DatFechaIngreso,
                    StrDireccion: data.StrDireccion,
                    StrTelefono: data.StrTelefono,
                    StrCelular: data.StrCelular,
                    IntTipoPersona: txt_hgi_TipoPersona,
                    StrActividadEco: txt_hgi_ActividadEconomica,
                    StrCiudad: txt_hgi_Ciudad,
                    IntTipoTercero: txt_hgi_TipoTercero,
                    Nombre_ciudad: data.Nombre_ciudad,
                    StrTipoId: data.StrTipoId,
                    StrWeb: data.StrWeb,
                    StrFax: data.StrFax,
                    IntRegimen: txt_hgi_RegimenVentas,
                    StrMailFE: data.StrMailFE,
                    StrMail: data.StrMail,
                    StrCodPostal: data.StrCodPostal,
                    IntAutoRetenedor: data.IntAutoRetenedor,
                    IntGranContribuyente: data.IntGranContribuyente,
                    IntResp05: data.IntResp05,
                    IntResp07: data.IntResp07,
                    IntResp09: data.IntResp09,
                    IntResp35: data.IntResp35,
                    IntTEstado: data.IntTEstado,
                    StrLineaNegocio: data.StrLineaNegocio,
                    //Happgi Plus
                    StrSector: data.StrSector,
                    StrSucursal: data.StrSucursal,
                    StrVendedor: data.StrVendedor,
                    StrBarrio: data.StrBarrio,
                    StrEntidad: data.StrEntidad,
                    StrCiudadBanco: data.StrCiudadBanco,
                    StrCausaRetiro: data.StrCausaRetiro,
                    StrCuenta: data.StrCuenta,
                    IntTipoCuenta: data.IntTipoCuenta,
                    StrCodigoBanco: data.StrCodigoBanco,
                    IntDescuento: data.IntDescuento,
                    IntPorGenDocAux: data.IntPorGenDocAux,
                    StrDireccion2: data.StrDireccion2,
                    DatFechaRetiro: data.DatFechaRetiro,
                    IntRetenedorIca: data.IntRetenedorIca,
                    IntNoManejaBasesReteIva: data.IntNoManejaBasesReteIva,
                    IntNoManejaBases: data.IntNoManejaBases,
                    IntContratoEstabilidad: data.IntContratoEstabilidad,
                    StrOtrosDatos: data.StrOtrosDatos,
                };

                //Si solo cambio datos de la unidad, entonces solo hacemos update
                AlmacenTerceros.push([{
                    type: "update",
                    key: data.IdSeguridad,
                    data: TerceroActualizada
                }]);

                limpiarTercero();
                FocoRegistro(data.StrIdTercero);
                $("#gridTerceros").dxDataGrid("instance").refresh();
                $("#gridTerceros").dxDataGrid("instance").focus();

                TercerosIrAConsulta();
                LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
            }, function (response) {
                //$('#txtTercero_Id').focus();
            });
        }
    }

    $rootScope.NuevoTercero = function () {
        limpiarTercero();
        Proceso = "Nuevo";
        $('input[accesskey="StrIdTercero"]').attr('id', 'txtTercero_Id');
        setTimeout(function () {
            $("input[name=controltxtTercero_Id]").focus();
        }, 300);

        LimpiarMovimientos("");
        //Aqui debe ocultar el tab de Movimiento
        $("#tabs_tercero_Mvto").hide();
        $("#tabs_tercero_content_Mvto").removeClass("active");


        $("#tabs_tercero_Parametros").removeClass("active");
        $("#tabs_tercero_General").addClass("active");


        $("#tabs_tercero_Tributaria").removeClass("active");
        $("#tabs_tercero_General").addClass("active");
        $("#tabs_tercero_General").click();

        //SubTabs
        LimpiarProductos("");
        LimpiarPagos("");

    }

    $rootScope.editarTercero = function (data) {


        try {
            if (txt_Error_hgi_PostalCodigoDIAN != "") {
                $("#lbl_Terceros_Error_Serial_Factura").text(txt_Error_hgi_PostalCodigoDIAN);
            }
        } catch (e) {
            $("#lbl_Terceros_Error_Serial_Factura").text(txt_Error_hgi_PostalCodigoDIAN);
        }

        CodigoTerceroGlobal = data.IdSeguridad;


        Proceso = "Editar";

        //Deshabilitamos el control de cógido
        $("#txtTercero_Id").dxTextBox({ disabled: true });

        // Proceso para limpiar el tab mvto
        LimpiarMovimientos(data.StrIdTercero);
        LimpiarProductos(data.StrIdTercero);
        LimpiarPagos(data.StrIdTercero);

        //Aqui debe mostrar el tab de movimiento

        $("#tabs_tercero_Mvto").show();
        $("#tabs_tercero_General").click();

        $("#tabs_tercero_Parametros").removeClass("active");
        $("#tabs_tercero_General").addClass("active");

        $("#tabs_tercero_Mvto").removeClass("active");
        $("#tabs_tercero_General").addClass("active");

        $("#tabs_tercero_Tributaria").removeClass("active");
        $("#tabs_tercero_General").addClass("active");

        //SubTabs

        $("#tabs_tercero_content_Productos").removeClass("active");
        $("#tabs_tercero_General").addClass("active");

        $("#tabs_tercero_content_Pagos").removeClass("active");
        $("#tabs_tercero_General").addClass("active");

        if ($rootScope.Edicion >= 1) {

            Set_Sector(data.StrSector);
            Set_Sucursal(data.StrSucursal);
            Set_Barrio(data.StrBarrio);
            Set_Vendedor(data.StrVendedor);
            Set_EntidadFinanciera(data.StrEntidad);
            Set_CiudadBanco((data.StrCiudadBanco == 0) ? "0" : data.StrCiudadBanco);
            Set_CausaRetiro((data.StrCausaRetiro == 0) ? "0" : data.StrCausaRetiro);
            $("#txtTipo").dxSelectBox({ value: data.IntTipoCuenta });
            $("#txtTercero_CodigoBanco").dxTextBox({ value: data.StrCodigoBanco });
            $("#txtTercero_Cuenta").dxTextBox({ value: data.StrCuenta });
            $("#txtTercero_Descuento").dxNumberBox({ value: data.IntDescuento });
            $("#txtTercero_DocumentoAuxiliar").dxNumberBox({ value: data.IntPorGenDocAux });
            $("#txtTercero_Direccion2").dxTextBox({ value: data.StrDireccion2 });
            $("#txtTercero_FechaRetiro").dxDateBox({ value: data.DatFechaRetiro });
            $("#txtTercero_RetenedorIca").dxCheckBox({ value: data.IntRetenedorIca });
            $("#txtTercero_NoManejaBaseReteIva").dxCheckBox({ value: data.IntNoManejaBasesReteIva });
            $("#txtTercero_NoManejaBaseReteFte").dxCheckBox({ value: data.IntNoManejaBases });
            $("#txtTercero_ContratoEstabilidadJuridica").dxCheckBox({ value: data.IntContratoEstabilidad });
            $("#TxtTerceros_Observaciones").dxTextArea({ value: data.StrOtrosDatos });

            $('#ActividadEconomica').keydown(function (data) {
                if (data.keyCode == 13 || data.keyCode == 113) {
                    CambiarTabTerceros("Parametros");
                    setTimeout(function (e) {
                        $("#TxtTerceros_Observaciones").focus();
                    }, 400);

                }
            });

        }

        //Deshabilitamos el control de cogido
        $("#txtTercero_Id").dxTextBox({ disabled: true, value: data.StrIdTercero });
        $("#txtTercero_Nombre").dxTextBox({ value: data.StrNombre });
        $("#txtTercero_PApellido").dxTextBox({ value: data.StrApellido1 });
        $("#txtTercero_PNombre").dxTextBox({ value: data.StrNombre1 });
        $("#txtTercero_SApellido").dxTextBox({ value: data.StrApellido2 });
        $("#txtTercero_SNombre").dxTextBox({ value: data.StrNombre2 });
        $("#txtTercero_NombreComercial").dxTextBox({ value: data.StrNombreComercial });
        Set_TipoId(data.StrTipoId);
        Set_TipoTercero(data.IntTipoTercero);
        $("#txtTercero_Dv").dxTextBox({ value: data.IntDv });
        $("#txtTercero_Direccion").dxTextBox({ value: data.StrDireccion });
        $("#txtTercero_Telefono").dxTextBox({ value: data.StrTelefono });
        $("#txtTercero_Celular").dxNumberBox({ value: data.StrCelular });
        $("#txtTercero_FechaIng").dxDateBox({ value: data.DatFechaIngreso });
        Set_TipoPersona(data.IntTipoPersona);
        $("#txtTercero_Fax").dxTextBox({ value: data.StrFax });
        $("#txtTercero_Web").dxTextBox({ value: data.StrWeb });
        Set_Ciudad(data.StrCiudad);
        $("#txtTercero_Email").dxTextBox({ value: data.StrMail });
        $("#txtTercero_EmailFE").dxTextBox({ value: data.StrMailFE });
        Set_ActividadEconomica(data.StrActividadEco);
        Set_PostalCodigoDIAN(data.StrCodPostal);
        Set_RegimenVentas((data.IntRegimen == 0) ? "0" : data.IntRegimen);
        $("#txtTercero_Resp05").dxCheckBox({ value: data.IntResp05 });
        $("#txtTercero_Resp07").dxCheckBox({ value: data.IntResp07 });
        $("#txtTercero_Resp09").dxCheckBox({ value: data.IntResp09 });
        $("#txtTercero_Resp13").dxCheckBox({ value: data.IntGranContribuyente });
        $("#txtTercero_Resp15").dxCheckBox({ value: data.IntAutoRetenedor });
        $("#txtTercero_Resp35").dxCheckBox({ value: data.IntResp35 });
        Set_Estado(data.IntTEstado);
        $("#txtTercero_LineaNegocio").dxTextBox({ value: data.StrLineaNegocio });


        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $("input[name=txt_filtro_TipoId]").focus();
        }, 500);
    }

    limpiarTercero = function () {

        $("#tabs_tercero_Mvto").hide();

        //Valores por defecto de los campos en Parámetros Generales.
        var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

        if ($rootScope.Edicion >= 1) {

            Set_Sector(Valores_Defecto.TblSectoresDef);
            Set_Sucursal(Valores_Defecto.TblSucursalesDef);
            Set_Barrio(Valores_Defecto.TblBarriosDef);
            Set_Vendedor(Valores_Defecto.TblVendedoresDef);
            Set_EntidadFinanciera(Valores_Defecto.TblEntidadesDef);
            Set_CiudadBanco(Valores_Defecto.TblCiudadesDef);
            Set_CausaRetiro("0");
            $("#txtTipo").dxSelectBox({ value: 1 });
            $("#txtTercero_CodigoBanco").dxTextBox({ value: "" });
            $("#txtTercero_Cuenta").dxTextBox({ value: "" });
            $("#txtTercero_Descuento").dxNumberBox({ value: "0" });
            $("#txtTercero_DocumentoAuxiliar").dxNumberBox({ value: "0" });
            $("#txtTercero_Direccion2").dxTextBox({ value: "" });
            $("#txtTercero_FechaRetiro").dxDateBox({ value: "" });
            $("#txtTercero_RetenedorIca").dxCheckBox({ value: 0 });
            $("#txtTercero_NoManejaBaseReteIva").dxCheckBox({ value: 0 });
            $("#txtTercero_NoManejaBaseReteFte").dxCheckBox({ value: 0 });
            $("#txtTercero_ContratoEstabilidadJuridica").dxCheckBox({ value: 0 });
            $("#TxtTerceros_Observaciones").dxTextArea({ value: "" });
        }

        $("#txtTercero_Id").dxTextBox({ disabled: false, value: "" });
        $("#txtTercero_Nombre").dxTextBox({ value: "" });
        $("#txtTercero_PApellido").dxTextBox({ value: "" });
        $("#txtTercero_PNombre").dxTextBox({ value: "" });
        $("#txtTercero_SApellido").dxTextBox({ value: "" });
        $("#txtTercero_SNombre").dxTextBox({ value: "" });
        $("#txtTercero_NombreComercial").dxTextBox({ value: "" });
        Set_TipoId("CC");
        Set_TipoTercero(Valores_Defecto.TblTiposDef);
        $("#txtTercero_Dv").dxTextBox({ value: "" });
        $("#txtTercero_Direccion").dxTextBox({ value: "" });
        $("#txtTercero_Telefono").dxTextBox({ value: "" });
        $("#txtTercero_Celular").dxNumberBox({ value: "" });
        $("#txtTercero_FechaIng").dxDateBox({ value: now });
        Set_TipoPersona("1");
        $("#txtTercero_Fax").dxTextBox({ value: "" });
        $("#txtTercero_Web").dxTextBox({ value: "" });
        Set_Ciudad(Valores_Defecto.TblCiudadesDef);
        $("#txtTercero_Email").dxTextBox({ value: "" });
        $("#txtTercero_EmailFE").dxTextBox({ value: "" });
        Set_ActividadEconomica("01");
        Set_PostalCodigoDIAN("");
        Set_RegimenVentas("0");
        $("#txtTercero_Resp05").dxCheckBox({ value: "" });
        $("#txtTercero_Resp07").dxCheckBox({ value: "" });
        $("#txtTercero_Resp09").dxCheckBox({ value: "" });
        $("#txtTercero_Resp13").dxCheckBox({ value: "" });
        $("#txtTercero_Resp15").dxCheckBox({ value: "" });
        $("#txtTercero_Resp35").dxCheckBox({ value: "" });
        Set_Estado(1);
        $("#txtTercero_LineaNegocio").dxTextBox({ value: "" });


        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $("input[name=controltxtTercero_Id]").focus();
        }, 100);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
    }


    document.addEventListener('keyup', function (evt) {
        //Validamos tecla F2 para actualizar
        if (evt.key == 'F2' && Editar == "visibility") {
            //Validamos si la clave primaria del maestro esta llena
            if (CodigoTerceroGlobal != undefined && CodigoTerceroGlobal != "") {
                AlmacenTerceros.byKey(CodigoTerceroGlobal)
                    .done(function (data) {
                        TercerosIrAGestion();
                        $rootScope.editarTercero(data);
                    })
                    .fail(function (error) {
                        console.log(error);
                    });
            }
        }
    });



    $scope.TeclaEnterTerceroTipoPersonaCtrl = function (txt_hgi_TipoPersona) {

        $("#txtTercero_PNombre").dxValidator({
            validationGroup: GrupoValidarTerceroGestion,
            validationRules: [{
                type: 'custom', validationCallback: function (options) {
                    if ((txt_hgi_TipoPersona == '1') && (Datos_Tercero_PNombre == '')) {
                        options.rule.message = "El primer Nombre es requerido.";
                        return false;
                    } else {
                        return true;
                    }
                }
            }]
        });

    }



    function CambiarTabTerceros(Tab) {

        cerrarModal("panelfondoComboTabla");
        $("#tabs_tercero_General").removeClass("active");
        $("#tabs_tercero_content_General").removeClass("active");

        $("#tabs_tercero_Tributaria").removeClass("active");
        $("#tabs_tercero_content_Tributaria").removeClass("active");

        $("#tabs_tercero_Parametros").removeClass("active");
        $("#tabs_tercero_content_Parametros").removeClass("active");

        $("#tabs_tercero_Mvto").removeClass("active");
        $("#tabs_tercero_content_Mvto").removeClass("active");


        $("#tabs_tercero_" + Tab).addClass("active");
        $("#tabs_tercero_content_" + Tab).addClass("active");
        $("#tabs_tercero_" + Tab).click();

    }

    /**************************************************************/

    // Tab Movimiento //


    function LimpiarMovimientos(idTercero) {
        Movimientos_Storage = [];

        AlmacenMovimientos = new DevExpress.data.ArrayStore({
            key: "StridSeguridad",
            data: []
        });


        //Cargar Grid gridTerceros
        $("#gridTercerosMvto").dxDataGrid({
            dataSource: {
                store: AlmacenMovimientos,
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
                            ObtenerMovimientos(idTercero);
                        }
                    }
                })
            },

            columns: [

            {
                caption: "Transacción",
                dataField: "Transaccion",
                dataType: "int"

            }, {
                caption: "Descripción",
                dataField: "Descripcion",
                dataType: "string"

            }, {
                caption: "Documento",
                dataField: "Documento",
                dataType: "string"
            }, {
                caption: "Doc Ref",
                dataField: "DocRef",
                dataType: "int"

            }, {

                caption: "Fecha",
                dataField: "Fecha",
                dataType: "datetime",
                format: "yyyy-MM-dd"

            }, {

                caption: "Valor",
                dataField: "Valor",
                dataType: "decimal"

            }, {

                caption: "Iva",
                dataField: "Iva",
                dataType: "decimal"

            }, {

                caption: "Total",
                dataField: "Total",
                dataType: "decimal"

            }]
        });




        // Obtener información de la grid Movimientos
        function ObtenerMovimientos(idTercero) {
            Movimientos_Storage = [];

            SrvTerceros.ObtenerMovimientos(idTercero).then(function (response) {

                AlmacenMovimientos = new DevExpress.data.ArrayStore({
                    key: "IdSeguridad",
                    data: response
                });

                //Cargar Grid gridTerceros
                $("#gridTercerosMvto").dxDataGrid({
                    dataSource: {
                        store: AlmacenMovimientos,
                        reshapeOnPush: true
                    },
                    "export": {
                        enabled: true,
                        fileName: "Movimiento",
                        id: "BtnExportar",
                        allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                    },
                    rowAlternationEnabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                    focusedRowEnabled: true,
                    allowColumnResizing: true,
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

                    onCellPrepared: function (options) {
                        var fieldData = options.value,
                        fieldHtml = "";
                        try {

                            if (options.column.dataField == "SaldoI" || options.column.dataField == "SaldoF") {
                                if (fieldData != undefined) {
                                    var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                    options.cellElement.html(resultado);
                                }
                            }
                        } catch (error) {
                        }

                    },
                    onToolbarPreparing: function (e) {
                        var dataGrid = e.component;

                        e.toolbarOptions.items.unshift({

                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "refresh", elementAttr: { title: "Actualizar" },
                                onClick: function () {
                                    ObtenerMovimientos(idTercero);
                                }
                            }
                        })
                    },





                    columns: [

                    {
                        caption: "Transacción",
                        dataField: "Transaccion",
                        dataType: "int"

                    }, {
                        caption: "Descripción",
                        dataField: "Descripcion",
                        dataType: "string"

                    }, {
                        caption: "Documento",
                        dataField: "Documento",
                        dataType: "string"

                    }, {
                        caption: "Doc Ref",
                        dataField: "DocRef",
                        dataType: "int"

                    }, {

                        caption: "Fecha",
                        dataField: "Fecha",
                        dataType: "datetime",
                        format: "yyyy-MM-dd"

                    }, {

                        caption: "Valor",
                        dataField: "Valor",
                        dataType: "decimal"

                    }, {

                        caption: "Iva",
                        dataField: "Iva",
                        dataType: "decimal"

                    }, {

                        caption: "Total",
                        dataField: "Total",
                        dataType: "decimal"

                    }]

                });


            });

        }

    }

    //---------------------------------------------//

    // SubTab Productos


    function LimpiarProductos(idTercero) {
        Productos_Storage = [];

        AlmacenProductos = new DevExpress.data.ArrayStore({
            key: "StridSeguridad",
            data: []
        });

        //Cargar Grid Productos
        $("#gridTercerosProductos").dxDataGrid({
            dataSource: {
                store: AlmacenProductos,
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
                            ObtenerProductos(idTercero);
                        }
                    }
                })
            },

            columns: [

            {
                caption: "Producto",
                dataField: "producto",
                dataType: "int"

            }, {
                caption: "Descripción",
                dataField: "descripcion",
                dataType: "string"

            }, {
                caption: "Cantidad",
                dataField: "cantidad",
                dataType: "int"

            }, {
                caption: "Valor",
                dataField: "valor",
                dataType: "decimal"

            }, {

                caption: "Costo",
                dataField: "costo",
                dataType: "decimal"

            }]
        });

    }

    // Obtener información de la grid Productos
    function ObtenerProductos(idTercero) {
        Productos_Storage = [];

        SrvTerceros.ObtenerProductos(idTercero).then(function (response) {

            AlmacenProductos = new DevExpress.data.ArrayStore({
                key: "IdSeguridad",
                data: response
            });

            //Cargar Grid gridTerceros
            $("#gridTercerosProductos").dxDataGrid({
                dataSource: {
                    store: AlmacenProductos,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "Productos",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                allowColumnResizing: true,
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

                onCellPrepared: function (options) {
                    var fieldData = options.value,
                    fieldHtml = "";
                    try {

                        if (options.column.dataField == "SaldoI" || options.column.dataField == "SaldoF") {
                            if (fieldData != undefined) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }
                    } catch (error) {
                    }

                },
                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({

                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                ObtenerProductos(idTercero);
                            }
                        }
                    })
                },


                columns: [

                        {
                            caption: "Producto",
                            dataField: "producto",
                            dataType: "int"

                        }, {
                            caption: "Descripción",
                            dataField: "descripcion",
                            dataType: "string"

                        }, {
                            caption: "Cantidad",
                            dataField: "cantidad",
                            dataType: "int"

                        }, {
                            caption: "Valor",
                            dataField: "valor",
                            dataType: "decimal"

                        }, {

                            caption: "Costo",
                            dataField: "costo",
                            dataType: "decimal"

                        }]

            });


        });

    }



    //--------------------------------------------//

    /// SubTab Pagos


    function LimpiarPagos(idTercero) {
        Pagos_Storage = [];

        AlmacenPagos = new DevExpress.data.ArrayStore({
            key: "StridSeguridad",
            data: []
        });

        //Cargar Grid Productos
        $("#gridTercerosPagos").dxDataGrid({
            dataSource: {
                store: AlmacenPagos,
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
                            ObtenerPagos(idTercero);
                        }
                    }
                })
            },

            columns: [

            {
                caption: "Transacción",
                dataField: "transaccion",
                dataType: "int"

            }, {
                caption: "Descripción",
                dataField: "descripcionn",
                dataType: "string"

            }, {
                caption: "Documento",
                dataField: "documentoo",
                dataType: "string"

            }, {
                caption: "Fecha",
                dataField: "fecha",
                dataType: "datetime",
                format: "yyyy-MM-dd"


            }, {

                caption: "Concepto",
                dataField: "conceptoo",
                dataType: "int"

            }, {

                caption: "Valor",
                dataField: "valorr",
                dataType: "decimal"

            }]
        });

    }

    // Obtener información de la grid Pagos
    function ObtenerPagos(idTercero) {
        Pagos_Storage = [];

        SrvTerceros.ObtenerPagos(idTercero).then(function (response) {

            AlmacenPagos = new DevExpress.data.ArrayStore({
                key: "IdSeguridad",
                data: response
            });

            //Cargar Grid gridTerceros
            $("#gridTercerosPagos").dxDataGrid({
                dataSource: {
                    store: AlmacenPagos,
                    reshapeOnPush: true
                },
                "export": {
                    enabled: true,
                    fileName: "Pagos",
                    id: "BtnExportar",
                    allowExportSelectedData: false, texts: { exportAll: "Exportar a Excel" }
                },
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                focusedRowEnabled: true,
                allowColumnResizing: true,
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

                onCellPrepared: function (options) {
                    var fieldData = options.value,
                    fieldHtml = "";
                    try {

                        if (options.column.dataField == "SaldoI" || options.column.dataField == "SaldoF") {
                            if (fieldData != undefined) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }
                    } catch (error) {
                    }

                },
                onToolbarPreparing: function (e) {
                    var dataGrid = e.component;

                    e.toolbarOptions.items.unshift({

                        location: "after",
                        widget: "dxButton",
                        options: {
                            icon: "refresh", elementAttr: { title: "Actualizar" },
                            onClick: function () {
                                ObtenerPagos(idTercero);
                            }
                        }
                    })
                },


                columns: [

                     {
                         caption: "Transacción",
                         dataField: "transaccion",
                         dataType: "int"

                     }, {

                         caption: "Descripción",
                         dataField: "descripcionn",
                         dataType: "string"

                     }, {
                         caption: "Documento",
                         dataField: "documentoo",
                         dataType: "string"

                     }, {
                         caption: "Fecha",
                         dataField: "fecha",
                         dataType: "datetime",
                         format: "yyyy-MM-dd"

                     }, {

                         caption: "Concepto",
                         dataField: "conceptoo",
                         dataType: "int"

                     }, {

                         caption: "Valor",
                         dataField: "valorr",
                         dataType: "decimal"

                     }]

            });


        });

    }


});

function FocoRegistro(registro) {
    setTimeout(function () {
        $("#gridTerceros").dxDataGrid({ focusedRowKey: registro });
    }, 500);
}

function TeclaEnterTerceroTipoPersona() {

    angular.element('#GestionTercerosController').scope().TeclaEnterTerceroTipoPersonaCtrl(txt_hgi_TipoPersona);
}

//Gestionar consulta y edición
function TercerosIrAConsulta() {
    $("#PnlGridTerceros").show();
    $("#PnlGestionTerceros").hide();
}

function TercerosIrAGestion() {
    $("#PnlGridTerceros").hide();
    $("#PnlGestionTerceros").show();
}