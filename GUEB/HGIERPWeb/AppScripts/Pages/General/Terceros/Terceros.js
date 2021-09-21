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

var Datos_Datos_Tercero_Codigo,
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
	Datos_Tercero_StrCelular = "",
	Datos_Tercero_Fax = "",
	Datos_Tercero_Web = "",
	Datos_Tercero_Email = "",
	Datos_Tercero_EmailFE,
	Datos_Tercero_CodigoPostal,
	Datos_Tercero_Resp05,
	Datos_Tercero_Resp07,
	Datos_Tercero_Resp09,
	Datos_Tercero_Resp13,
	Datos_Tercero_Resp15,
	Datos_Tercero_Resp35,
	Datos_Tercero_Estado,
	Datos_Tercero_LineaNegocio = "";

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
                            CargarTerceros(data);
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


    function CargarTerceros(data) {
        if (data != "") {
            data.forEach(function (d) {
                Terceros_Storage = d;
                AlmacenTerceros.push([{ type: "insert", data: Terceros_Storage }]);
            });
        }
    }

});

var txt_hgi_Tercero_FechaIng = new Date().toDateString();

app.controller('GestionTercerosController', function GestionTercerosController($scope, $rootScope, $location, SrvComboTabla, SrvTerceros) {


    $("#summary_Terceros").dxValidationSummary(
		{
		    validationGroup: GrupoValidarTerceroGestion
		});



    $("#txtTercero_Id").dxTextBox({
        tabIndex: 101211000,
        name: "controltxtTercero_Id",
        onValueChanged: function (data) {
            Datos_Tercero_Codigo = data.value;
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
		    message: "El numero de Identificación no puede ser mayor a 50 digitos ni menor a 6"
		}]

    });

    $("#txtTercero_Dv").dxTextBox({
        //tabIndex: 101211002,
        disabled: true,
        name: "controltxtTercero_Dv",
        onValueChanged: function (data) {
            Datos_Tercero_Dv = data.value;
        }
    });

    $("#txtTercero_Nombre").dxTextBox({
        //tabIndex: 101211003,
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
        index: 101211001,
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
        index: 101211002,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarTerceroGestion,
        Nombre_Function: "TeclaEnterTerceroTipoPersona();",
    }).then(function (Datos) {
        $scope.txtTercero_Tipo_Persona = Datos;
    });


    $("#txtTercero_PApellido").dxTextBox({
        tabIndex: 101211003,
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
        }]
    });

    $("#txtTercero_SApellido").dxTextBox({
        tabIndex: 101211004,
        name: "controltxtTercero_Tercero_SApellido",
        onValueChanged: function (data) {
            Datos_Tercero_SApellido = data.value;
            Concatenar();
        }
    });

    $("#txtTercero_PNombre").dxTextBox({
        tabIndex: 101211005,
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
        tabIndex: 101211006,
        name: "controltxtTercero_Tercero_SNombre",
        onValueChanged: function (data) {
            Datos_Tercero_SNombre = data.value;
            Concatenar();
        }
    });

    $("#txtTercero_NombreComercial").dxTextBox({
        tabIndex: 101211007,
        name: "controltxtTercero_Tercero_NombreComercial",
        onValueChanged: function (data) {
            Datos_Tercero_NombreCom = data.value;
        }
    });

    $("#txtTercero_FechaIng").dxDateBox({
        value: txt_hgi_Tercero_FechaIng,
        dataType: "date",
        accessKey: "txtTercero_FechaIng",
        displayFormat: "yyyy-MM-dd",
        tabIndex: 101211008
		, onValueChanged: function (data) {
		    if (data.value == "") {
		        txt_hgi_Tercero_FechaIng = "";
		    } else {
		        txt_hgi_Tercero_FechaIng = new Date(data.value).toDateString();
		    }
		}
    });

    $("#txtTercero_Direccion").dxTextBox({
        tabIndex: 101211009,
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
            min: 9,
            message: "La dirección es requerida."
        }]
    });



    $("#txtTercero_Telefono").dxTextBox({
        tabIndex: 101211010,
        name: "controltxtTercero_Telefono",
        onValueChanged: function (data) {
            Datos_Tercero_StrTelefono = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "El Teléfono es requerido."
        }]
    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: "Tipo Tercero",
        Nombre: 'TipoTercero',
        urlapi: '/api/TiposTerceros/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 101211011,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarTerceroGestion
    }).then(function (Datos) {
        $scope.txtTercero_Tipo_Tercero = Datos;
    });

    $("#txtTercero_Fax").dxTextBox({
        tabIndex: 101211012,
        name: "controltxtTercero_Fax",
        onValueChanged: function (data) {
            Datos_Tercero_Fax = data.value;
        }
    });

    $("#txtTercero_Celular").dxTextBox({
        tabIndex: 101211013,
        name: "controltxtTercero_Celular",
        onValueChanged: function (data) {
            Datos_Tercero_StrCelular = data.value;
        }
    });

    $("#txtTercero_Web").dxTextBox({
        tabIndex: 101211014,
        name: "controltxtTercero_Web",
        onValueChanged: function (data) {
            Datos_Tercero_Web = data.value;
        }
    });

    SrvComboTabla.ObtenerFiltro({
        Nombre: 'Ciudades',
        urlapi: '/api/Ciudades/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 101211015,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarTerceroGestion
    }).then(function (Datos) {
        $scope.txtTercero_Ciudad = Datos;
    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Estado',
        Nombre: 'TerceroEstado',
        urlapi: '/api/EstadoTerceros/Consultar',
        ValidarVacio: true,
        index: 101211016,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarTerceroGestion
    }).then(function (Datos) {
        $scope.txtTercero_Estado = Datos;
    });


    $("#txtTercero_EmailFE").dxTextBox({
        tabIndex: 101211017,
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
            message: "El campo EmailFE no tiene el formato correcto"
        }]
    });


    //Códigos Postales DIAN
    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Código Postal DIAN',
        Nombre: 'PostalCodigoDIAN',
        urlapi: '/api/FEListasApi/Consultar?codigo_lista=1',
        ValidarVacio: true,
        index: 101211018,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarTerceroGestion
    }
	).then(function (Datos) {
	    $scope.txtTercero_CodigoPostalDIAN = Datos;
	});

    $("#txtTercero_Email").dxTextBox({
        tabIndex: 101211019,
        name: "controltxtTercero_Email",
        onValueChanged: function (data) {
            Datos_Tercero_Email = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "email",
            message: "El campo EmailFE no tiene el formato correcto"
        }]
    });

    $("#txtTercero_LineaNegocio").dxTextBox({
        tabIndex: 101211020,
        name: "controltxtTercero_LineaNegocio",
        onValueChanged: function (data) {
            Datos_Tercero_LineaNegocio = data.value;
        },
        onKeyDown: function (data) {
            if (data.event.keyCode == "13") {
                CambiarTabTerceros("Tributaria");
            }
        },
    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Regimen Ventas',
        Nombre: 'RegimenVentas',
        urlapi: 'api/RegimenVentas/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 101211021,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarTerceroGestion
    }).then(function (Datos) {
        $scope.txtTercero_Regimen_Ventas = Datos;
    });

    $("#txtTercero_Resp05").dxCheckBox({
        tabIndex: 101211022,
        value: false,
        text: '05 - Impto. renta y compl. régimen ordinario',
        onValueChanged: function (data) {
            Datos_Tercero_Resp05 = data.value;
        }
    });

    $("#txtTercero_Resp07").dxCheckBox({
        tabIndex: 101211023,
        value: false,
        text: '07 - Retención en la fuente a título de renta',
        onValueChanged: function (data) {
            Datos_Tercero_Resp07 = data.value;
        }
    });

    $("#txtTercero_Resp09").dxCheckBox({
        tabIndex: 101211024,
        value: false,
        text: '09 - Retención en la fuente en el IVA',
        onValueChanged: function (data) {
            Datos_Tercero_Resp09 = data.value;
        }
    });

    $("#txtTercero_Resp13").dxCheckBox({
        tabIndex: 101211025,
        value: false,
        text: '13 - Gran Contribuyente',
        onValueChanged: function (data) {
            Datos_Tercero_Resp13 = data.value;
        }
    });

    $("#txtTercero_Resp15").dxCheckBox({
        tabIndex: 101211026,
        value: false,
        text: '15 - Auto Retenedor',
        onValueChanged: function (data) {
            Datos_Tercero_Resp15 = data.value;
        }
    });

    $("#txtTercero_Resp35").dxCheckBox({
        tabIndex: 101211027,
        value: false,
        text: '35 - Impuesto sobre la renta para la equidad CREE',
        onValueChanged: function (data) {
            Datos_Tercero_Resp35 = data.value;
        }
    });

    SrvComboTabla.ObtenerFiltro({
        Titulo: 'Actividad Económica',
        Nombre: 'ActividadEconomica',
        urlapi: '/api/ActividadesEconomicas/Consultar?valida_permiso=false',
        ValidarVacio: true,
        index: 101211028,
        LargoCodigo: 3,
        LargoTexto: 9,
        Grupo_Validacion: GrupoValidarTerceroGestion
    }).then(function (Datos) {
        $scope.txtTercero_Actividad_Economica = Datos;
    });

    //Botoón guardar
    $("#BtnGuardarTercero").dxButton({
        tabIndex: 101211029,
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
                IntTipoTercero: txt_hgi_TipoTercero,
                StrTelefono: Datos_Tercero_StrTelefono,
                StrCelular: Datos_Tercero_StrCelular,
                IntTipoPersona: txt_hgi_TipoPersona,
                StrActividadEco: txt_hgi_ActividadEconomica,
                StrCiudad: txt_hgi_Ciudades,
                StrTipoId: txt_hgi_TipoId,
                StrWeb: Datos_Tercero_Web,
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
                IntTEstado: txt_hgi_TerceroEstado,
                StrLineaNegocio: Datos_Tercero_LineaNegocio,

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
                    IntTipoTercero: data.IntTipoTercero,
                    StrTelefono: data.StrTelefono,
                    StrCelular: data.StrCelular,
                    IntTipoPersona: data.IntTipoPersona,
                    StrActividadEco: data.StrActividadEco,
                    StrCiudad: data.StrCiudad,
                    Nombre_ciudad: data.Nombre_ciudad,
                    StrTipoId: data.StrTipoId,
                    StrWeb: data.StrWeb,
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
                    StrLineaNegocio: Datos_Tercero_LineaNegocio,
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
                IntTipoTercero: txt_hgi_TipoTercero,
                StrTelefono: Datos_Tercero_StrTelefono,
                StrCelular: Datos_Tercero_StrCelular,
                IntTipoPersona: txt_hgi_TipoPersona,
                StrActividadEco: txt_hgi_ActividadEconomica,
                StrCiudad: txt_hgi_Ciudades,
                StrTipoId: txt_hgi_TipoId,
                StrWeb: Datos_Tercero_Web,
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
                IntTEstado: txt_hgi_TerceroEstado,
                StrLineaNegocio: Datos_Tercero_LineaNegocio,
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
                    IntTipoTercero: data.IntTipoTercero,
                    StrTelefono: data.StrTelefono,
                    StrCelular: data.StrCelular,
                    IntTipoPersona: txt_hgi_TipoPersona,
                    StrActividadEco: txt_hgi_ActividadEconomica,
                    StrCiudad: txt_hgi_Ciudades,
                    Nombre_ciudad: data.Nombre_ciudad,
                    StrTipoId: txt_hgi_TipoId,
                    StrWeb: data.StrWeb,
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
                    IntTEstado: txt_hgi_TerceroEstado,
                    StrLineaNegocio: data.LineaNegocio,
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

        $("#tabs_tercero_Tributaria").removeClass("active");
        $("#tabs_tercero_General").addClass("active");
        $("#tabs_tercero_General").click();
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
        //Deshabilitamos el control de cogido
        $("#txtTercero_Id").dxTextBox({ disabled: true, value: data.StrIdTercero });
        $("#txtTercero_Nombre").dxTextBox({ value: data.StrNombre });
        $("#txtTercero_PApellido").dxTextBox({ value: data.StrApellido1 });
        $("#txtTercero_PNombre").dxTextBox({ value: data.StrNombre1 });
        $("#txtTercero_SApellido").dxTextBox({ value: data.StrApellido2 });
        $("#txtTercero_SNombre").dxTextBox({ value: data.StrNombre2 });
        $("#txtTercero_NombreComercial").dxTextBox({ value: data.StrNombreComercial });
        Set_TipoId(data.StrTipoId);
        $("#txtTercero_Dv").dxTextBox({ value: data.IntDv });
        $("#txtTercero_Direccion").dxTextBox({ value: data.StrDireccion });
        Set_TipoTercero(data.IntTipoTercero);
        $("#txtTercero_Telefono").dxTextBox({ value: data.StrTelefono });
        $("#txtTercero_Celular").dxTextBox({ value: data.StrCelular });
        $("#txtTercero_FechaIng").dxDateBox({ value: data.DatFechaIngreso });
        Set_TipoPersona(data.IntTipoPersona);
        $("#txtTercero_Fax").dxTextBox({ value: data.StrFax });
        $("#txtTercero_Web").dxTextBox({ value: data.StrWeb });
        Set_Ciudades(data.StrCiudad);
        $("#txtTercero_Email").dxTextBox({ value: data.StrMail });
        $("#txtTercero_EmailFE").dxTextBox({ value: data.StrMailFE });
        Set_ActividadEconomica(data.StrActividadEco);
        Set_PostalCodigoDIAN(data.StrCodPostal);
        Set_RegimenVentas(data.IntRegimen);
        $("#txtTercero_Resp05").dxCheckBox({ value: data.IntResp05 });
        $("#txtTercero_Resp07").dxCheckBox({ value: data.IntResp07 });
        $("#txtTercero_Resp09").dxCheckBox({ value: data.IntResp09 });
        $("#txtTercero_Resp13").dxCheckBox({ value: data.IntGranContribuyente });
        $("#txtTercero_Resp15").dxCheckBox({ value: data.IntAutoRetenedor });
        $("#txtTercero_Resp35").dxCheckBox({ value: data.IntResp35 });
        Set_TerceroEstado(data.IntTEstado);
        $("#txtTercero_LineaNegocio").dxTextBox({ value: data.StrLineaNegocio });


        $("#tabs_tercero_General").click();

        $("#tabs_tercero_Mvto").removeClass("active");
        $("#tabs_tercero_General").addClass("active");

        $("#tabs_tercero_Tributaria").removeClass("active");
        $("#tabs_tercero_General").addClass("active");


        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $("input[name=txt_filtro_TipoId]").focus();
        }, 500);
    }

    limpiarTercero = function () {

        $("#txtTercero_Id").dxTextBox({ disabled: false, value: "" });
        $("#txtTercero_Nombre").dxTextBox({ value: "" });
        $("#txtTercero_PApellido").dxTextBox({ value: "" });
        $("#txtTercero_PNombre").dxTextBox({ value: "" });
        $("#txtTercero_SApellido").dxTextBox({ value: "" });
        $("#txtTercero_SNombre").dxTextBox({ value: "" });
        $("#txtTercero_NombreComercial").dxTextBox({ value: "" });
        Set_TipoId("");
        $("#txtTercero_Dv").dxTextBox({ value: "" });
        $("#txtTercero_Direccion").dxTextBox({ value: "" });
        Set_TipoTercero("");
        $("#txtTercero_Telefono").dxTextBox({ value: "" });
        $("#txtTercero_Celular").dxTextBox({ value: "" });
        //$("#txtTercero_FechaIng").dxDateBox({ value: "" });
        Set_TipoPersona("");
        $("#txtTercero_Fax").dxTextBox({ value: "" });
        $("#txtTercero_Web").dxTextBox({ value: "" });
        Set_Ciudades("");
        $("#txtTercero_Email").dxTextBox({ value: "" });
        $("#txtTercero_EmailFE").dxTextBox({ value: "" });
        Set_ActividadEconomica("");
        Set_PostalCodigoDIAN("");
        Set_RegimenVentas("");
        $("#txtTercero_Resp05").dxCheckBox({ value: "" });
        $("#txtTercero_Resp07").dxCheckBox({ value: "" });
        $("#txtTercero_Resp09").dxCheckBox({ value: "" });
        $("#txtTercero_Resp13").dxCheckBox({ value: "" });
        $("#txtTercero_Resp15").dxCheckBox({ value: "" });
        $("#txtTercero_Resp35").dxCheckBox({ value: "" });
        Set_TerceroEstado("");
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

        $("#tabs_tercero_" + Tab).addClass("active");
        $("#tabs_tercero_content_" + Tab).addClass("active");
        $("#tabs_tercero_" + Tab).click();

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