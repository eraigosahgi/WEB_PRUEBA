//DevExpress.localization.locale(navigator.language);

var Terceros = [];
var Agregar = false;
var Editar = false;
var Eliminar = false;
var CodigoTerceroGlobal;
var GrupoValidarTerceroGestion = "GrupoValidarTerceroGestion";
var codpermiso_Terceros = 10122;


Terceros_Storage = [];
AlmacenTerceros = new DevExpress.data.ArrayStore({
    key: "IdSeguridad",
    data: Terceros_Storage
});

var Desde = 0;
var Hasta = 20;
var TotalRegistros = 20;
var CantRegCargados = 0;

var
Datos_Tercero_Codigo,
Datos_Tercero_Nombre,
Datos_Tercero_PApellido = "",
Datos_Tercero_SApellido = "",
Datos_Tercero_PNombre = "",
Datos_Tercero_SNombre = "",
Datos_Tercero_NombreCom = "",
Datos_Tercero_Dv,
Datos_Tercero_TipoIden,
Datos_Tercero_TipoPersona,
Datos_Tercero_TipoTercero,
Datos_Tercero_Ciudad,
Datos_Tercero_Sector,
Datos_Tercero_Sucursal,
Datos_Tercero_Barrio,
Datos_Tercero_Vendedor,
Datos_Tercero_Entidad,
Datos_Tercero_CiudadBanco,
Datos_Tercero_FechaIng,
Datos_Tercero_Direccion,
Datos_Tercero_StrTelefono,
Datos_Tercero_Celular = "",
Datos_Tercero_Fax = "",
Datos_Tercero_Web = "",
Datos_Tercero_Email = "",
Datos_Tercero_EmailFE = "",
Datos_Tercero_Resp05,
Datos_Tercero_Resp07,
Datos_Tercero_Resp09,
Datos_Tercero_Resp13,
Datos_Tercero_Resp15,
Datos_Tercero_Resp35,
Datos_Tercero_Dato1,
Datos_Tercero_Observaciones,
Datos_Tercero_Estado,
Datos_Tercero_LineaNegocio = "",
Datos_Tercero_RetenedorIca = 0,
Datos_Tercero_NoManejaBaseReteIva = 0,
Datos_Tercero_NoManejaBaseReteFte = 0,
Datos_Tercero_ContratoEstabilidadJuridica = 0,
Datos_Tercero_CodigoBanco = "",
Datos_Tercero_Cuenta = "",
Datos_Tercero_Direccion2 = "",
Datos_Tercero_Tipo = "",
Datos_Tercero_Descuento = 0,
Datos_Tercero_DocumentoAuxiliar = 0,
Datos_Tercero_CodigoPostalDIAN,
Datos_Tercero_CausaRetiro,
Datos_Tercero_RegimenVentas,
Datos_Tercero_LineaNegocio = "",
Datos_Tercero_IdSeguridad = "",
Datos_Tercero_Parametro1 = "",
txt_hgi_Tercero_FechaIng = new Date().toDateString(),
txt_hgi_txtTercero_FechaRe = null;


var now = new Date().toDateString();

Proceso = "Nuevo";

app.controller('ConsultaTercerosController', function ConsultaTercerosController($scope, $rootScope, $location, SrvComboTabla, SrvTerceros, SrvCiudades) {

    var Permisos_Usuario;

    SrvTerceros.ObtenerPermisos().then(function (permisos) {

        Permisos_Usuario = permisos[0];
        if (Permisos_Usuario.Activado) {
            SrvCiudades.Obtener(false).then(function (ciudades) {
                Lista_Ciudades = ciudades;

                var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
                if (lista_modulos != undefined || lista_modulos != null) {

                    for (var i = 0; i < lista_modulos.length; i++) {
                        if (lista_modulos[i].AplicacionCodigo == sessionStorage.getItem("AplicacionCodigo")) {
                            $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                            break;
                        }
                    }

                }

                try {
                    $rootScope.ValidaEdicionAplicativoTercero($rootScope.Edicion);
                } catch (e) {

                }

                ConsultarTerceros();

            });

        } else {
            LoadSwalBasic('error', 'Notificación', " Acceso Denegado", 'btn btn-danger', 'Aceptar');
        }
    });

    function ConsultarTerceros() {
        $('#gridTerceros').dxDataGrid({
            columnAutoWidth: true,
            showColumnLines: true,
            rowAlternationEnabled: true,
            allowColumnResizing: true,
            showBorders: true,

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
            remoteOperations: true,
            selection: { mode: 'single' },
            focusedRowEnabled: true, export: {
                enabled: true,
                fileName: 'Maestro',
                ignoreExcelErrors: true,
                texts: {
                    exportAll: 'Exportar a Excel',
                    exportTo: 'Exportar'
                },
            },
            filterPanel: { visible: true },
            headerFilter: {
                visible: true
            },
            pager: {
                allowedPageSizes: [10, 15, 20],
                infoText: 'Pagina {0} de {1} ({2} registros)',
                showInfo: true,
                showNavigationButtons: true,
                showPageSizeSelector: true,
                visible: true
            },
            columnChooser: {
                enabled: true,
                mode: "select",
                title: "Selector de columnas"
            },
            paging: {
                enabled: true,
                pageSize: 10
            },
            filterRow: {
                visible: true,
                applyFilter: 'auto'
            },
            onToolbarPreparing: function (e) {
                datagrid_Clientes = e.component;
                e.toolbarOptions.items.unshift({
                    location: 'after',
                    widget: 'dxButton',
                    options:
						{
						    icon: 'refresh',
						    onClick: function () {
						        datagrid_Clientes.refresh();
						    }
						}
                }, {
                    location: 'after',
                    widget: 'dxButton',
                    options:
						{
						    icon: 'add',
						    visible: Permisos_Usuario.Ingresar,
						    onClick: function () {
						        TercerosIrAGestion();
						        $rootScope.NuevoTercero();
						    }
						},
                });
            },
            dataSource: DevExpress.data.AspNet.createStore({
                key: 'IdSeguridad',
                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Terceros/ObtenerGrid'
			, onBeforeSend: function (method, ajaxOptions) {
			    ajaxOptions.headers = {
			        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
			    };
			}
            }),
            columns: [
		{
		    caption: "Gestión",
		    width: 100,
		    showInColumnChooser: false,
		    cellTemplate: function (container, options) {

		        Editar = Permisos_Usuario.Editar;
		        Eliminar = Permisos_Usuario.Eliminar;

		        Editar = (Editar == true || Editar == "visibility") ? "visibility" : "hidden";
		        Eliminar = (Eliminar == true || Eliminar == "visibility") ? "visibility" : "hidden";

		        $("<div style='text-align: center;'>")
                    .append(
                                $("<a style='color:#0f0f0f; scale: 1.2; padding: 0px 10px 0px 0px; display: inline-block; text-decoration: none;  margin-right:10px; visibility:visibility'  title='Ver' class='dx-link dx-link-edit dx-icon-info'></a>&nbsp;&nbsp; ").dxButton({
                                    elementAttr: { title: "Ver" },
                                    onClick: function () {
                                        TercerosIrAGestion();
                                        var data =
                                        {
                                            StrIdTercero: options.data.SrtIdTercero,
                                            IntDv: options.data.IntDv,
                                            StrNombre: options.data.StrNombre,
                                            StrTipoId: options.data.StrTipoId,
                                            StrApellido1: options.data.StrApellido1,
                                            StrNombre1: options.data.StrNombre1,
                                            StrNombreComercial: options.data.StrNombreComercial,
                                            StrDireccion: options.data.StrDireccion,
                                            StrMail: options.data.StrMail,
                                            StrMailFE: options.data.StrMailFE,
                                            IntTipoTercero: options.data.IntTipoTercero,
                                            StrCiudad: options.data.StrCiudad,
                                            StrSector: options.data.StrSector,
                                            StrSucursal: options.data.StrSucursal,
                                            StrBarrio: options.data.StrBarrio,
                                            StrVendedor: options.data.StrVendedor,
                                            StrCuenta: options.data.StrCuenta,
                                            IntTipoCuenta: options.data.IntTipoCuenta,
                                            StrEntidad: options.data.StrEntidad,
                                            StrCiudadBanco: options.data.StrCiudadBanco,
                                            StrCodigoBanco: options.data.StrCodigoBanco,
                                            StrLineaNegocio: options.data.StrLineaNegocio,
                                            IntTipoPersona: options.data.IntTipoPersona,
                                            StrApellido2: options.data.StrApellido2,
                                            StrNombre2: options.data.StrNombre2,
                                            DatFechaIngreso: options.data.DatFechaIngreso,
                                            StrCelular: options.data.StrCelular,
                                            StrTelefono: options.data.StrTelefono,
                                            StrFax: options.data.StrFax,
                                            StrWeb: options.data.StrWeb,
                                            IntDescuento: options.data.IntDescuento,
                                            IntPorGenDocAux: options.data.IntPorGenDocAux,
                                            StrCodPostal: options.data.StrCodPostal,
                                            StrDireccion2: options.data.StrDireccion2,
                                            IntTEstado: options.data.IntTEstado,
                                            StrCausaRetiro: options.data.StrCausaRetiro,
                                            DatFechaRetiro: options.data.DatFechaRetiro,
                                            IntRegimen: options.data.IntRegimen,
                                            IntResp05: options.data.IntResp05,
                                            IntResp07: options.data.IntResp07,
                                            IntResp09: options.data.IntResp09,
                                            IntGranContribuyente: options.data.IntGranContribuyente,
                                            IntAutoRetenedor: options.data.IntAutoRetenedor,
                                            IntResp35: options.data.IntResp35,
                                            IntRetenedorIca: options.data.IntRetenedorIca,
                                            IntNoManejaBasesReteIva: options.data.IntNoManejaBasesReteIva,
                                            IntNoManejaBases: options.data.IntNoManejaBases,
                                            IntContratoEstabilidad: options.data.IntContratoEstabilidad,
                                            StrActividadEco: options.data.StrActividadEco,
                                            StrOtrosDatos: options.data.StrOtrosDatos,
                                            StrParametro1: options.data.StrParametro1,
                                            StrDato1: options.data.StrDato1
                                    };
		                            $rootScope.editarTercero(data, true);
		                        }
		                    }).removeClass("dx-button dx-button-normal dx-widget")
                        )
        .append(
            $("<a style='display: inline-block; scale: 1.2; padding: 0px 10px 0px 0px; text-decoration: none;  margin-right:10px; visibility:" + Editar + " '  title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                elementAttr: { title: "Editar" },
                onClick: function () {
                    TercerosIrAGestion();
                    $rootScope.editarTercero(options.data);
                }
            }).removeClass("dx-button dx-button-normal dx-widget")
    )
    .append(
            $("<a style='color:red; scale: 1.2; display: inline-block; text-decoration: none; visibility:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash'></a>&nbsp;&nbsp;").dxButton({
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
		    //visible: false
		}, {
		    dataField: "StrIdTercero",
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
		}, {
		    caption: "Email Fac. E",
		    dataField: "StrMailFE",
		    dataType: "string",
		    visible: true
		}
		, {
		    caption: "Email",
		    dataField: "StrMail",
		    dataType: "string",
		    visible: true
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

}

//Eliminar Tercero
$rootScope.EliminarTercero = function (Tercero) {
    SrvTerceros.Eliminar(Tercero).then(function (data) {
        ConsultarTerceros();
        //AlmacenTerceros.push([{
        //	type: "remove",
        //	key: Tercero
        //}]);

        //$("#gridTerceros").dxDataGrid("instance").refresh();
    });
}


});

var txt_hgi_Tercero_FechaIng = new Date().toDateString();

app.controller('GestionTercerosController', function GestionTercerosController($scope, $rootScope, $location, SrvTerceros, SrvContactos, SrvComboTabla, SrvListaGenerica, SrvDatosFijos, SrvSectores, SrvTiposTerceros, SrvSucursales, SrvBarrios, SrvVendedores, SrvEntidadesFinancieras, SrvCiudades, SrvCausas, SrvTerParametro1, SrvParametrosGenerales) {

    var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

    $("#summary_Terceros").dxValidationSummary({
        validationGroup: GrupoValidarTerceroGestion
    });

    $scope.Edicion;

    //Validar Edición
    $rootScope.ValidaEdicionAplicativoTercero = function (edicion) {

        $scope.Edicion = edicion;
        //Controlar Tab según la edición del aplicativo		
        switch (edicion) {
            case -1: //Happgi Factura	

                $("#txtTercero_TipoTercero").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtTercero_Sector").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtTercero_Sucursal").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtTercero_Barrio").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtTercero_Vendedor").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtTercero_Entidad").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtTercero_CiudadBanco").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });
                $("#txtTercero_CausaRetiro").dxLookup({ tabIndex: -1 }).dxValidator({ validationRules: [] });


                $("#txtTercero_Regimen_Ventas").dxLookup({ tabIndex: codpermiso_Terceros + 21 });
                $("#txtTercero_Resp05").dxCheckBox({ tabIndex: codpermiso_Terceros + 22 });
                $("#txtTercero_Resp07").dxCheckBox({ tabIndex: codpermiso_Terceros + 23 });
                $("#txtTercero_Resp09").dxCheckBox({ tabIndex: codpermiso_Terceros + 24 });
                $("#txtTercero_Resp13").dxCheckBox({ tabIndex: codpermiso_Terceros + 25 });
                $("#txtTercero_Resp15").dxCheckBox({ tabIndex: codpermiso_Terceros + 26 });
                $("#txtTercero_Resp35").dxCheckBox({ tabIndex: codpermiso_Terceros + 27 });
                $("#txtTercero_RetenedorIca").dxCheckBox({ tabIndex: codpermiso_Terceros + 28 });
                $("#txtTercero_Actividad_Economica").dxLookup({ tabIndex: codpermiso_Terceros + 29 });
                $("#BtnGuardarTercero").dxButton({ tabIndex: codpermiso_Terceros + 30 });

                break;

            case 1://Happgi Plus
                setTimeout(function () {
                    $("#txtTercero_TipoTercero").dxLookup({ tabIndex: codpermiso_Terceros + 17 });
                    $("#txtTercero_Ciudad").dxLookup({ tabIndex: codpermiso_Terceros + 18 });
                    $("#txtTercero_Sector").dxLookup({ tabIndex: codpermiso_Terceros + 19 });
                    $("#txtTercero_Sucursal").dxLookup({ tabIndex: codpermiso_Terceros + 20 });
                    $("#txtTercero_Barrio").dxLookup({ tabIndex: codpermiso_Terceros + 21 });
                    $("#txtTercero_Vendedor").dxLookup({ tabIndex: codpermiso_Terceros + 22 });
                    $("#txtTercero_Cuenta").dxTextBox({ tabIndex: codpermiso_Terceros + 23 });
                    $("#txtTipo").dxLookup({ tabIndex: codpermiso_Terceros + 24 });
                    $("#txtTercero_Entidad").dxLookup({ tabIndex: codpermiso_Terceros + 25 });
                    $("#txtTercero_CiudadBanco").dxLookup({ tabIndex: codpermiso_Terceros + 26 });
                    $("#txtTercero_CodigoBanco").dxTextBox({ tabIndex: codpermiso_Terceros + 27 });
                    $("#txtTercero_LineaNegocio").dxTextBox({ tabIndex: codpermiso_Terceros + 28 });
                    //$("#txtTercero_Descuento").dxNumberBox({ tabIndex: 29 });
                    //$("#txtTercero_DocumentoAuxiliar").dxNumberBox({ tabIndex: 30 });
                    $("#txtTercero_CodigoPostalDIAN").dxLookup({ tabIndex: codpermiso_Terceros + 29 });
                    $("#txtTercero_Direccion2").dxTextBox({ tabIndex: codpermiso_Terceros + 30 });
                    $("#txtTercero_Estado").dxLookup({ tabIndex: codpermiso_Terceros + 31 });
                    $("#txtTercero_CausaRetiro").dxLookup({ tabIndex: codpermiso_Terceros + 32 });
                    $("#txtTercero_FechaRetiro").dxDateBox({ tabIndex: codpermiso_Terceros + 33 });
                    //$("#txtTercero_Marcado").dxCheckBox({ tabIndex: 34 });
                    //$("#txtTercero_ActualizaNombre").dxCheckBox({ tabIndex: 35 });
                    //$("#txtTercero_SMS").dxCheckBox({ tabIndex: 36 });
                    //$("#txtTercero_EmailHabeasData").dxCheckBox({ tabIndex: 37 });
                    //$("#txtTercero_TelefonoHabeasData").dxCheckBox({ tabIndex: 38 });
                    //$("#txtTercero_DireccionHabeasData").dxCheckBox({ tabIndex: 39 });
                    $("#txtTercero_Regimen_Ventas").dxLookup({ tabIndex: codpermiso_Terceros + 34 });
                    //$("#txtTercero_Regimen_Fiscal").dxSelectBox({ tabIndex: 41 });
                    $("#txtTercero_Resp05").dxCheckBox({ tabIndex: codpermiso_Terceros + 35 });
                    $("#txtTercero_Resp07").dxCheckBox({ tabIndex: codpermiso_Terceros + 36 });
                    $("#txtTercero_Resp09").dxCheckBox({ tabIndex: codpermiso_Terceros + 37 });
                    $("#txtTercero_Resp13").dxCheckBox({ tabIndex: codpermiso_Terceros + 38 });
                    $("#txtTercero_Resp15").dxCheckBox({ tabIndex: codpermiso_Terceros + 39 });
                    $("#txtTercero_Resp35").dxCheckBox({ tabIndex: codpermiso_Terceros + 40 });
                    $("#txtTercero_RetenedorIca").dxCheckBox({ tabIndex: codpermiso_Terceros + 41 });
                    $("#txtTercero_NoManejaBaseReteIva").dxCheckBox({ tabIndex: codpermiso_Terceros + 42 });
                    $("#txtTercero_NoManejaBaseReteFte").dxCheckBox({ tabIndex: codpermiso_Terceros + 43 });
                    $("#txtTercero_ContratoEstabilidadJuridica").dxCheckBox({ tabIndex: codpermiso_Terceros + 44 });
                    $("#txtTercero_Actividad_Economica").dxLookup({ tabIndex: codpermiso_Terceros + 45 });
                    $("#TxtTerceros_Observaciones").dxTextArea({ tabIndex: codpermiso_Terceros + 46 });
                    $("#BtnGuardarTercero").dxButton({ tabIndex: codpermiso_Terceros + 47 });
                }, 500);
                break;
            case 3:
                $("#txtTercero_TipoTercero").dxLookup({ tabIndex: codpermiso_Terceros + 17 });
                $("#txtTercero_Ciudad").dxLookup({ tabIndex: codpermiso_Terceros + 18 });
                $("#txtTercero_Sector").dxLookup({ tabIndex: codpermiso_Terceros + 19 });
                $("#txtTercero_Sucursal").dxLookup({ tabIndex: codpermiso_Terceros + 20 });
                $("#txtTercero_Barrio").dxLookup({ tabIndex: codpermiso_Terceros + 21 });
                $("#txtTercero_Vendedor").dxLookup({ tabIndex: codpermiso_Terceros + 22 });
                $("#txtTercero_Cuenta").dxTextBox({ tabIndex: codpermiso_Terceros + 23 });
                $("#txtTipo").dxLookup({ tabIndex: codpermiso_Terceros + 24 });
                $("#txtTercero_Entidad").dxLookup({ tabIndex: codpermiso_Terceros + 25 });
                $("#txtTercero_CiudadBanco").dxLookup({ tabIndex: codpermiso_Terceros + 26 });
                $("#txtTercero_CodigoBanco").dxTextBox({ tabIndex: codpermiso_Terceros + 27 });
                $("#txtTercero_LineaNegocio").dxTextBox({ tabIndex: codpermiso_Terceros + 28 });
                $("#txtTercero_Descuento").dxNumberBox({ tabIndex: codpermiso_Terceros + 29 });
                $("#txtTercero_DocumentoAuxiliar").dxNumberBox({ tabIndex: codpermiso_Terceros + 30 });
                $("#txtTercero_CodigoPostalDIAN").dxLookup({ tabIndex: codpermiso_Terceros + 31 });
                $("#txtTercero_Direccion2").dxTextBox({ tabIndex: codpermiso_Terceros + 32 });
                $("#txtTercero_Estado").dxLookup({ tabIndex: codpermiso_Terceros + 33 });
                $("#txtTercero_CausaRetiro").dxLookup({ tabIndex: codpermiso_Terceros + 34 });
                $("#txtTercero_FechaRetiro").dxDateBox({ tabIndex: codpermiso_Terceros + 35 });
                //$("#txtTercero_Marcado").dxCheckBox({ tabIndex: 34 });
                //$("#txtTercero_ActualizaNombre").dxCheckBox({ tabIndex: 35 });
                //$("#txtTercero_SMS").dxCheckBox({ tabIndex: 36 });
                //$("#txtTercero_EmailHabeasData").dxCheckBox({ tabIndex: 37 });
                //$("#txtTercero_TelefonoHabeasData").dxCheckBox({ tabIndex: 38 });
                //$("#txtTercero_DireccionHabeasData").dxCheckBox({ tabIndex: 39 });
                $("#txtTercero_Regimen_Ventas").dxLookup({ tabIndex: codpermiso_Terceros + 36 });
                //$("#txtTercero_Regimen_Fiscal").dxSelectBox({ tabIndex: 41 });
                $("#txtTercero_Resp05").dxCheckBox({ tabIndex: codpermiso_Terceros + 37 });
                $("#txtTercero_Resp07").dxCheckBox({ tabIndex: codpermiso_Terceros + 38 });
                $("#txtTercero_Resp09").dxCheckBox({ tabIndex: codpermiso_Terceros + 39 });
                $("#txtTercero_Resp13").dxCheckBox({ tabIndex: codpermiso_Terceros + 40 });
                $("#txtTercero_Resp15").dxCheckBox({ tabIndex: codpermiso_Terceros + 41 });
                $("#txtTercero_Resp35").dxCheckBox({ tabIndex: codpermiso_Terceros + 42 });
                $("#txtTercero_RetenedorIca").dxCheckBox({ tabIndex: codpermiso_Terceros + 43 });
                $("#txtTercero_NoManejaBaseReteIva").dxCheckBox({ tabIndex: codpermiso_Terceros + 44 });
                $("#txtTercero_NoManejaBaseReteFte").dxCheckBox({ tabIndex: codpermiso_Terceros + 45 });
                $("#txtTercero_ContratoEstabilidadJuridica").dxCheckBox({ tabIndex: codpermiso_Terceros + 46 });
                $("#txtTercero_Actividad_Economica").dxLookup({ tabIndex: codpermiso_Terceros + 47 });
                $("#TxtTerceros_Observaciones").dxTextArea({ tabIndex: codpermiso_Terceros + 48 });
                $("#txtTercero_Parametro1").dxLookup({ tabIndex: codpermiso_Terceros + 49 });
                $("#TxtTerceros_Dato1").dxTextBox({ tabIndex: codpermiso_Terceros + 50 });
                $("#BtnGuardarTercero").dxButton({ tabIndex: codpermiso_Terceros + 51 });
            default:
        }

    }

    //***********************************************
    // Identificación
    $("#txtTercero_Id").dxTextBox({
        label: "Identificación",
        tabIndex: codpermiso_Terceros + 1,
        name: "controltxtTercero_Id",
        onValueChanged: function (data) {
            Datos_Tercero_Codigo = data.value;

            if (Datos_Tercero_Codigo != "" && Datos_Tercero_Codigo != undefined && Datos_Tercero_Codigo.length >= 6 && Datos_Tercero_Codigo.length <= 50) {
                CalcularDV();
            } else {
                // Validar campo vacío
                $('#txtTercero_Id').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: "La Identificación es requerida."
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 6,
                        message: "El número de identificación no puede ser mayor a 50 digitos ni menor a 6"
                    }]
                });

            }
        },
        //onFocusOut: function (data) {
        //	if (Proceso == "Nuevo") {
        //		MaestroExiste(AlmacenTerceros, "StrIdTercero", "StrNombre", data.component._changedValue);
        //	}
        //}
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
    });

    // Digito de verificación
    $("#txtTercero_Dv").dxTextBox({
        label: "Dígito Verificación",
        disabled: true,
        name: "controltxtTercero_Dv",
        onValueChanged: function (data) {
            Datos_Tercero_Dv = data.value;
        }
    });

    // Nombre
    $("#txtTercero_Nombre").dxTextBox({
        label: "Nombre",
        disabled: true,
        name: "controltxtTercero_Nombre",
        onValueChanged: function (data) {
            Datos_Tercero_Nombre = data.value;
        }
    });

    // Tipo de identificación
    CargarListaLookup("api/DatosFijos/TipoIdentificacionNew/", "txtTercero_Tipo_Id", "Tipo de identificación", "Codigo", "Descripcion", codpermiso_Terceros + 2);
    $("#txtTercero_Tipo_Id").dxLookup({
        label: "Tipo de identificación",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_TipoIden = e.value;

            if (Datos_Tercero_TipoIden == '' || Datos_Tercero_TipoIden == null) {
                $('#txtTercero_Tipo_Id').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: "Tipo de identificación requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "Tipo de identificación requerido."
        }]
    });

    // Tipo de Persona
    CargarListaLookup("/api/DatosFijos/TipoPersonaNew/", "txtTercero_Tipo_Persona", "Tipo de persona", "Codigo", "Descripcion", codpermiso_Terceros + 3);
    $("#txtTercero_Tipo_Persona").dxLookup({
        label: "Tipo de persona",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_TipoPersona = e.value;

            TeclaEnterTerceroTipoPersona();

            if (Datos_Tercero_TipoPersona == '' || Datos_Tercero_TipoPersona == null) {
                $('#txtTercero_Tipo_Persona').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: "Tipo de persona requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "Tipo de persona requerido."
        }]
    });


    // Primer apellido
    $("#txtTercero_PApellido").dxTextBox({
        label: "Primer apellido / Razón social",
        tabIndex: codpermiso_Terceros + 4,
        name: "controltxtTercero_Tercero_PApellido",
        onValueChanged: function (data) {
            Datos_Tercero_PApellido = data.value;
            Concatenar();

            // Validar campo vacío
            if (Datos_Tercero_PApellido == '' || Datos_Tercero_PApellido == null || Datos_Tercero_PApellido.length > 150) {
                $('#txtTercero_PApellido').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: "required",
                        message: "El primer Apellido es requerido."

                    },
                    {
                        type: "stringLength",
                        max: 150,
                        min: 0,
                        message: "El primer apellido no puede ser mayor a los 150 caracteres"

                    }]
                });
            }
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
    });

    // Segundo apellido
    $("#txtTercero_SApellido").dxTextBox({
        label: "Segundo apellido",
        tabIndex: codpermiso_Terceros + 5,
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

    // Primer nombre
    $("#txtTercero_PNombre").dxTextBox({
        label: "Primer nombre",
        tabIndex: codpermiso_Terceros + 6,
        name: "controltxtTercero_Tercero_PNombre",
        onValueChanged: function (data) {
            Datos_Tercero_PNombre = data.value;
            Concatenar();
            // Validar campo vacío
            if (Datos_Tercero_PNombre == '' || Datos_Tercero_PNombre == null) {
                $('#txtTercero_PNombre').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: 'custom', validationCallback: function (options) {
                            var nombre = $('input:text[name=controltxtTercero_Tercero_PNombre]').val();
                            if ((Datos_Tercero_TipoPersona == '1') && (nombre == '')) {
                                options.rule.message = "El primer Nombre es requerido.";
                                return false;
                            } else {
                                return true;
                            }
                        }
                    }]
                });
            }
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
    });

    // Segundo nombre
    $("#txtTercero_SNombre").dxTextBox({
        label: "Segundo nombre",
        tabIndex: codpermiso_Terceros + 7,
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

    // Nombre comercial
    $("#txtTercero_NombreComercial").dxTextBox({
        label: "Nombre comercial",
        tabIndex: codpermiso_Terceros + 8,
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

    let enterCount_fechaIng = 0;

    // Fecha de ingreso
    $("#txtTercero_FechaIng").dxDateBox({
        label: "Fecha de ingreso",
        value: txt_hgi_Tercero_FechaIng,
        dataType: "date",
        useMaskBehavior: true,
        value: now,
        accessKey: "txtTercero_FechaIng",
        displayFormat: "yyyy-MM-dd",
        tabIndex: codpermiso_Terceros + 9,
        onValueChanged: function (data) {
            txt_hgi_Tercero_FechaIng = new Date(data.value).toDateString();
        },
        onFocusIn: function (e) {
            const inputElement = e.component._input().get(0);
            if (inputElement) {
                inputElement.setSelectionRange(0, 4);
            }
        },
        onKeyDown: function (e) {
            if (e.event.key === "Enter") {
                const inputElement = e.event.target;
                const startPosition = inputElement.selectionStart;
                const endPosition = inputElement.selectionEnd;
                var index = Number($("#txtTercero_FechaIng").dxDateBox("instance").option().tabIndex);

                if (endPosition == 10 || startPosition == 8) {
                    if (enterCount_fechaIng === 0) {
                        enterCount_fechaIng++;
                        e.event.preventDefault();
                    } else if (enterCount_fechaIng === 1) {
                        envia_foco_al_siguiente_campo(index);
                        enterCount_fechaIng = 0;
                        e.event.preventDefault();
                    }
                    else {
                        enterCount_fechaIng = 0;
                        e.event.stopPropagation();
                        e.event.preventDefault();
                    }
                }
            }
        }
    });

    // Dirección
    $("#txtTercero_Direccion").dxTextBox({
        label: "Dirección",
        tabIndex: codpermiso_Terceros + 10,
        name: "controltxtTercero_Direccion",
        onValueChanged: function (data) {
            Datos_Tercero_Direccion = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [
        {
            type: "stringLength",
            max: 80,
            message: "La dirección no puede ser mayor a los 80 caracteres."
        }]
    });

    // Celular
    $("#txtTercero_Celular").dxNumberBox({
        label: "Celular",
        tabIndex: codpermiso_Terceros + 11,
        name: "controltxtTercero_Celular",
        min: 0,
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

    // Correo electrónico
    $("#txtTercero_Email").dxTextBox({
        label: "Correo electrónico principal",
        tabIndex: codpermiso_Terceros + 12,
        name: "controltxtTercero_Email",
        onValueChanged: function (data) {
            Datos_Tercero_Email = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "email",
            message: "El  Email no tiene el formato correcto"
        },
        {
            type: "stringLength",
            max: 50,
            min: 0,
            message: "El Email no puede ser mayor a los 50 caracteres"
        }]
    });

    // Teléfono
    $("#txtTercero_Telefono").dxNumberBox({
        label: "Teléfono",
        tabIndex: codpermiso_Terceros + 13,
        name: "controltxtTercero_Telefono",
        min: 0,
        onValueChanged: function (data) {
            Datos_Tercero_StrTelefono = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [
        {

            type: "stringLength",
            max: 80,
            message: "El teléfono no puede ser mayor a los 80 caracteres."
        }]
    });

    // Fax
    $("#txtTercero_Fax").dxNumberBox({
        label: "Fax",
        tabIndex: codpermiso_Terceros + 14,
        min: 0,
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


    // Correo Facturación Electrónica
    $("#txtTercero_EmailFE").dxTextBox({
        label: "Correo Facturación Electrónica",
        tabIndex: codpermiso_Terceros + 15,
        name: "controltxtTercero_EmailFE",
        onValueChanged: function (data) {
            Datos_Tercero_EmailFE = data.value;
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [
		{
		    type: "email",
		    message: "El Email de Factura Electrónica no tiene el formato correcto"
		}, {

		    type: "stringLength",
		    max: 200,
		    message: "El Email de Factura Electrónica no puede ser mayor a los 200 caracteres"

		}]
    });


    // Sitio web
    $("#txtTercero_Web").dxTextBox({
        label: "Sitio web",
        tabIndex: codpermiso_Terceros + 16,
        placeholder: "www.misitioweb.com",
        elementAttr: { title: "Ingrese la dirección de su sitio web. Por ejemplo: www.misitioweb.com" },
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
            message: "La dirección del sitio web no puede ser mayor a los 200 caracteres."
        }]
    });

    // Tipo de tercero
    CargarListaLookup("/api/TiposTerceros/ConsultarNew?valida_permiso=false", "txtTercero_TipoTercero", "Tipo de tercero", "IntIdTipoTercero", "StrDescripcion", codpermiso_Terceros + 17);
    $("#txtTercero_TipoTercero").dxLookup({
        label: "Tipo de tercero",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_TipoTercero = e.value;

            if (Datos_Tercero_TipoTercero == '' || Datos_Tercero_TipoTercero == null) {
                $('#txtTercero_TipoTercero').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: "Tipo de tercero requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "Tipo de tercero requerido."
        }]
    });

    // Ciudad
    CargarListaLookup("/api/Ciudades/ConsultarNew?valida_permiso=false", "txtTercero_Ciudad", "Ciudad", "StrIdCiudad", "StrDescripcion", codpermiso_Terceros + 17);
    $("#txtTercero_Ciudad").dxLookup({
        label: "Ciudad",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_Ciudad = e.value;

            if (Datos_Tercero_Ciudad == '' || Datos_Tercero_Ciudad == null) {
                $('#txtTercero_Ciudad').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: "Ciudad es requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "Ciudad es requerido."
        }]
    });

    //Códigos Postales DIAN
    CargarListaLookup("/api/FEListasApi/ConsultarListaNew?codigo_lista=1", "txtTercero_CodigoPostalDIAN", "Códigos Postales DIAN", "CodigoItem", "CodigoItem", codpermiso_Terceros + 19);
    $("#txtTercero_CodigoPostalDIAN").dxLookup({
        label: "Código Postal",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_CodigoPostalDIAN = e.value;
        },
    });

    //Campo Sector Edición Plus
    CargarListaLookup("api/Sectores/ConsultarNew?valida_permiso=false", "txtTercero_Sector", "Sector", "StrIdSector", "StrDescripcion", codpermiso_Terceros + 100);
    $("#txtTercero_Sector").dxLookup({
        label: "Sector",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_Sector = e.value;

            if (Datos_Tercero_Sector == '' || Datos_Tercero_Sector == null) {
                $('#txtTercero_Sector').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: "Sector es requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "Sector es requerido."
        }]
    });

    //Campo Sucursal Edición Plus
    CargarListaLookup("api/Sucursales/ObtenerLista?valida_permiso=false", "txtTercero_Sucursal", "Sucursal", "StrIdSucursal", "StrDescripcion", codpermiso_Terceros + 100);
    $("#txtTercero_Sucursal").dxLookup({
        label: "Sucursal",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_Sucursal = e.value;

            if (Datos_Tercero_Sucursal == '' || Datos_Tercero_Sucursal == null) {
                $('#txtTercero_Sucursal').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: "Sucursal es requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "Sucursal es requerido."
        }]
    });

    //Campo Barrio Edición Plus
    CargarListaLookup("api/Barrios/ConsultarNew?valida_permiso=false", "txtTercero_Barrio", "Barrio", "StrIdBarrio", "StrDescripcion", codpermiso_Terceros + 100);
    $("#txtTercero_Barrio").dxLookup({
        label: "Barrio",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_Barrio = e.value;

            if (Datos_Tercero_Barrio == '' || Datos_Tercero_Barrio == null) {
                $('#txtTercero_Barrio').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: "Barrio es requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "Barrio es requerido."
        }]
    });

    //Campo Vendedor Edición Plus
    CargarListaLookup("api/Vendedores/ObtenerLista?valida_permiso=false", "txtTercero_Vendedor", "Vendedor", "StrIdVendedor", "StrNombre", codpermiso_Terceros + 100);
    $("#txtTercero_Vendedor").dxLookup({
        label: "Vendedor",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_Vendedor = e.value;

            if (Datos_Tercero_Vendedor == '' || Datos_Tercero_Vendedor == null) {
                $('#txtTercero_Vendedor').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: "Vendedor es requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "Vendedor es requerido."
        }]
    });

    //Campo Cuenta Edición Plus
    $("#txtTercero_Cuenta").dxTextBox({
        label: "Cuenta",
        tabIndex: codpermiso_Terceros + 100,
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
    CargarListaLookupC("", "txtTipo", "", "ID", "Descripcion", codpermiso_Terceros + 100);
    $("#txtTipo").dxLookup({
        label: "Tipo",
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        tabIndex: codpermiso_Terceros + 100,
        items: tipo_tercero_cuenta,
        displayExpr: "Descripcion",
        valueExpr: "ID",
        value: 1,
        searchEnabled: true,
        onValueChanged: function (data) {
            Datos_Tercero_Tipo = data.value;
        },
    });

    //Campo Entidad Edición Plus
    CargarListaLookup("api/EntidadesFinancieras/ConsultarNew?valida_permiso=false", "txtTercero_Entidad", "Entidad financiera", "StrIdEntidad", "StrDescripcion", codpermiso_Terceros + 100);
    $("#txtTercero_Entidad").dxLookup({
        label: "Entidad financiera",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_Entidad = e.value;

            if (Datos_Tercero_Entidad == '' || Datos_Tercero_Entidad == null) {
                $('#txtTercero_Entidad').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: "Entidad financiera es requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "Entidad financiera es requerido."
        }]
    });

    //Campo Ciudad Movimiento Edición Plus
    CargarListaLookup("/api/Ciudades/ConsultarNew?valida_permiso=false", "txtTercero_CiudadBanco", "Ciudad", "StrIdCiudad", "StrDescripcion", codpermiso_Terceros + 100);
    $("#txtTercero_CiudadBanco").dxLookup({
        label: "Ciudad del banco",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_CiudadBanco = e.value;

            if (Datos_Tercero_CiudadBanco == '' || Datos_Tercero_CiudadBanco == null) {
                $('#txtTercero_CiudadBanco').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: "Ciudad del banco es requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "Ciudad del banco es requerido."
        }]
    });


    //Campo CodigoBanco Edición Plus
    $("#txtTercero_CodigoBanco").dxTextBox({
        label: "Código del banco",
        tabIndex: codpermiso_Terceros + 100,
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
        label: "Línea de negocio",
        tabIndex: codpermiso_Terceros + 18,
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
            message: "La línea de negocio no puede ser mayor a los 50 caracteres."
        }]
    });

    //Campo Descuento Edición Plus
    $("#txtTercero_Descuento").dxNumberBox({
        label: "Descuento",
        hint: "Porcentaje de descuento (porcentual) permanente que se le van a realizar a las transacciones relacionadas con el Tercero.",
        tabIndex: codpermiso_Terceros + 100,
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

    //Campo Documento Auxiliar Edición Plus
    $("#txtTercero_DocumentoAuxiliar").dxNumberBox({
        label: "Porcentaje documento auxiliar",
        tabIndex: codpermiso_Terceros + 100,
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
    CargarListaLookup("/api/Causas/ConsultarNew?valida_permiso=false", "txtTercero_CausaRetiro", "Causas", "StrIdCausa", "StrDescripcion", codpermiso_Terceros + 32);
    $("#txtTercero_CausaRetiro").dxLookup({
        label: "Causa de retiro",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_CausaRetiro = e.value;

            if (Datos_Tercero_CausaRetiro == '' || Datos_Tercero_CausaRetiro == null) {
                $('#txtTercero_CausaRetiro').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: "Causa de retiro es requerido."
                    }]
                });
            }
        },
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "Causa de retiro es requerido."
        }]
    });



    //Campo Dirección Alternativa Edición Plus
    $("#txtTercero_Direccion2").dxTextBox({
        label: "Dirección alternativa",
        tabIndex: codpermiso_Terceros + 100,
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

    // Estado
    CargarListaLookup("/api/EstadoTerceros/ConsultarNew", "txtTercero_Estado", "", "IntIdEstado", "StrDescripcion", codpermiso_Terceros + 20);
    $("#txtTercero_Estado").dxLookup({
        label: "Estado",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_Estado = e.value;

            if (txt_hgi_Estado == '' || txt_hgi_Estado == null) {
                $('#txtTercero_Estado').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: "Estado requerido."
                    }]
                });
            }
        },
        onClosed: function (e) {
            var index = $("#txtTercero_Estado").dxLookup("instance").option().tabIndex;

            if ($scope.Edicion < 1) {
                CambiarTabTerceros("Tributaria");
                envia_foco_al_siguiente_campo(Number(index));
            } else {
                envia_foco_al_siguiente_campo(Number(index));
            }
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "Estado requerido."
        }]
    });

    //Campo Fecha Retiro Edición Plus
    $("#txtTercero_FechaRetiro").dxDateBox({
        label: "Fecha de retiro",
        dataType: "date",
        useMaskBehavior: true,
        accessKey: "txtTercero_FechaRetiro",
        displayFormat: "yyyy-MM-dd",
        tabIndex: codpermiso_Terceros + 100,
        onValueChanged: function (data) {
            console.log(data.value)
            if (data.value == "" || data.value == null) {
                txt_hgi_txtTercero_FechaRe = null;
            } else {
                txt_hgi_txtTercero_FechaRe = new Date(data.value).toDateString();
            }
        },
        onFocusIn: function (e) {
            const inputElement = e.component._input().get(0);
            if (inputElement) {
                inputElement.setSelectionRange(0, 4);
            }
        },
        onKeyDown: function (e) {
            if (e.event.key === "Enter") {
                const inputElement = e.event.target;
                const startPosition = inputElement.selectionStart;
                const endPosition = inputElement.selectionEnd;
                var index = Number($("#txtTercero_FechaRetiro").dxDateBox("instance").option().tabIndex);

                if (endPosition == 0 && startPosition == 0) {
                    CambiarTabTerceros("Tributaria");
                    envia_foco_al_siguiente_campo(index);
                    e.event.preventDefault();
                }

                if (endPosition == 10 && startPosition == 8) {
                    CambiarTabTerceros("Tributaria");
                    envia_foco_al_siguiente_campo(index);
                    e.event.preventDefault();
                }
            }
        }
    });

    //Campo  Marcado Edición Plus
    //$("#txtTercero_Marcado").dxCheckBox({
    //    tabIndex: codpermiso_Terceros + 100,
    //    value: false,
    //    text: 'Marcado',
    //    onValueChanged: function (data) {
    //        Datos_Tercero_Marcado = (data.value) ? 1 : 0;
    //    }
    //});

    ////Campo  Actualiza Nombre Edición Plus
    //$("#txtTercero_ActualizaNombre").dxCheckBox({
    //    tabIndex: codpermiso_Terceros + 100,
    //    value: false,
    //    text: 'Actualiza Nombre',
    //    onValueChanged: function (data) {
    //        Datos_Tercero_ActualizaNombre = (data.value) ? 1 : 0;
    //    }
    //});

    //Habeas Data
    //Campo SMS para la edición 1 de Happgi PLus 
    $("#txtTercero_SMS").dxCheckBox({
        tabIndex: codpermiso_Terceros + 100,
        value: false,
        text: 'SMS',
        onValueChanged: function (data) {
            Datos_Tercero_SMS = (data.value) ? 1 : 0;
        }
    });

    $("#txtTercero_EmailHabeasData").dxCheckBox({
        tabIndex: codpermiso_Terceros + 100,
        value: false,
        text: 'Email',
        onValueChanged: function (data) {
            Datos_Tercero_EmailHabeasData = (data.value) ? 1 : 0;
        }
    });

    $("#txtTercero_TelefonoHabeasData").dxCheckBox({
        tabIndex: codpermiso_Terceros + 100,
        value: false,
        text: 'Teléfono',
        onValueChanged: function (data) {
            Datos_Tercero_TelefonoHabeasData = (data.value) ? 1 : 0;
        }
    });

    $("#txtTercero_DireccionHabeasData").dxCheckBox({
        tabIndex: codpermiso_Terceros + 100,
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
                        $("#txt_filtro_RegimenVentasTercero").focus();
                    }, 400);

                }
            });

        }
    });

    /// Tab Información Administrativa
    // Régimen de Ventas
    CargarListaLookup("api/RegimenVentas/ConsultarNew?valida_permiso=false", "txtTercero_Regimen_Ventas", "Régimen de venta", "IntIdRegimen", "StrDescripcion", codpermiso_Terceros + 20);
    $("#txtTercero_Regimen_Ventas").dxLookup({
        label: "Régimen de venta",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_RegimenVentas = e.value;

            if (Datos_Tercero_RegimenVentas == '' || Datos_Tercero_RegimenVentas == null) {
                $('#txtTercero_Regimen_Ventas').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: "Régimen de venta es requerido."
                    }]
                });
            }
        },
        onClosed: function (e) {
            var index = $("#txtTercero_Regimen_Ventas").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "Régimen de venta es requerido."
        }]
    });


    //Campo Regimen Fiscal Edición 1 Happgi Plus
    //SrvDatosFijos.RegimenFiscal().then(function (Datos) {
    //    $("#txtTercero_Regimen_Fiscal").dxSelectBox({
    //        tabIndex: codpermiso_Terceros + 100,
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
        tabIndex: codpermiso_Terceros + 21,
        value: false,
        text: '05 - Impto. renta y compl. régimen ordinario',
        onValueChanged: function (data) {
            Datos_Tercero_Resp05 = data.value;
        }
    });

    $("#txtTercero_Resp07").dxCheckBox({
        tabIndex: codpermiso_Terceros + 22,
        value: false,
        text: '07 - Retención en la fuente a título de renta',
        onValueChanged: function (data) {
            Datos_Tercero_Resp07 = data.value;
        }
    });

    $("#txtTercero_Resp09").dxCheckBox({
        tabIndex: codpermiso_Terceros + 23,
        value: false,
        text: '09 - Retención en la fuente en el IVA',
        onValueChanged: function (data) {
            Datos_Tercero_Resp09 = data.value;
        }
    });

    $("#txtTercero_Resp13").dxCheckBox({
        tabIndex: codpermiso_Terceros + 24,
        value: false,
        text: '13 - Gran Contribuyente',
        onValueChanged: function (data) {
            Datos_Tercero_Resp13 = data.value;
        }
    });

    $("#txtTercero_Resp15").dxCheckBox({
        tabIndex: codpermiso_Terceros + 25,
        value: false,
        text: '15 - Auto Retenedor',
        onValueChanged: function (data) {
            Datos_Tercero_Resp15 = data.value;
        }
    });

    $("#txtTercero_Resp35").dxCheckBox({
        tabIndex: codpermiso_Terceros + 26,
        value: false,
        text: '35 - Impuesto sobre la renta para la equidad CREE',
        onValueChanged: function (data) {
            Datos_Tercero_Resp35 = data.value;
        }
    });

    $("#TxtTerceros_Observaciones").dxTextArea({
        label: "Observaciones",
        tabIndex: codpermiso_Terceros + 20,
        name: "control_Observaciones",
        onValueChanged: function (data) {
            Datos_Tercero_Observaciones = data.value;
        },
    });

    //Campo Parametro 1
    CargarListaLookup("/api/TerParametro1/ConsultarNew?valida_permiso=false", "txtTercero_Parametro1", "", "StrIdParametro", "StrDescripcion", codpermiso_Terceros + 21);
    $("#txtTercero_Parametro1").dxLookup({
        label: (Valores_Defecto.StrTerceroDato1 == "" || Valores_Defecto.StrTerceroDato1 == null) ? "Dato 1" : Valores_Defecto.StrTerceroDato1,
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_Parametro1 = e.value;

            if (Datos_Tercero_Parametro1 == '' || Datos_Tercero_Parametro1 == null) {
                $('#txtTercero_Parametro1').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: ((Valores_Defecto.StrTerceroParametro1 == "" || Valores_Defecto.StrTerceroParametro1 == null) ? "Parametro 1" : Valores_Defecto.StrTerceroParametro1) + " requerido."
                    }]
                });
            }
        },
        onClosed: function (e) {
            var index = $("#txtTercero_Parametro1").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
    });


    $("#TxtTerceros_Dato1").dxTextBox({
        label: (Valores_Defecto.StrTerceroParametro1 == "" || Valores_Defecto.StrTerceroParametro1 == null) ? "Parametro 1" : Valores_Defecto.StrTerceroParametro1,
        tabIndex: codpermiso_Terceros + 22,
        name: "parametros_dato1",
        onValueChanged: function (data) {
            Datos_Tercero_Dato1 = data.value;
        },
    });

    // Campos Edición 1 Happgi Plus
    /**
     * Pestaña Otros
     */
    // Retención ICA
    $("#txtTercero_RetenedorIca").dxCheckBox({
        tabIndex: codpermiso_Terceros + 100,
        value: false,
        text: 'Retención ICA',
        //elementAttr: { title: "Retención del Impuesto de Industria y Comercio (ReteICA)" },
        onValueChanged: function (data) {
            Datos_Tercero_RetenedorIca = (data.value) ? 1 : 0;
        }
    });

    // No maneja base ReteIVA
    $("#txtTercero_NoManejaBaseReteIva").dxCheckBox({
        tabIndex: codpermiso_Terceros + 100,
        value: false,
        text: 'No maneja base ReteIVA',
        onValueChanged: function (data) {
            Datos_Tercero_NoManejaBaseReteIva = (data.value) ? 1 : 0;
        }
    });

    // No maneja base ReteFTE
    $("#txtTercero_NoManejaBaseReteFte").dxCheckBox({
        tabIndex: codpermiso_Terceros + 100,
        value: false,
        text: 'No maneja base ReteFTE',
        onValueChanged: function (data) {
            Datos_Tercero_NoManejaBaseReteFte = (data.value) ? 1 : 0;
        }
    });

    // Contrato de Estabilidad Jurídica
    $("#txtTercero_ContratoEstabilidadJuridica").dxCheckBox({
        tabIndex: codpermiso_Terceros + 100,
        value: false,
        text: 'Contrato de estabilidad jurídica',
        onValueChanged: function (data) {
            Datos_Tercero_ContratoEstabilidadJuridica = (data.value) ? 1 : 0;
        }
    });

    // Actividad económica
    CargarListaLookup("/api/ActividadesEconomicas/ConsultarNew?valida_permiso=false", "txtTercero_Actividad_Economica", "", "StrIdActividadEco", "StrDescripcion", 27);
    $("#txtTercero_Actividad_Economica").dxLookup({
        label: "Actividad económica",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            txt_hgi_ActividadEconomicaTercero = e.value;

            if (txt_hgi_ActividadEconomicaTercero == '' || txt_hgi_ActividadEconomicaTercero == null) {
                $('#txtTercero_Actividad_Economica').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: "Actividad Economica requerido."
                    }]
                });
            }
        },
        onClosed: function (e) {
            var index = $("#txtTercero_Actividad_Economica").dxLookup("instance").option().tabIndex;

            if ($scope.Edicion > 1) {
                if (Proceso == "Nuevo") {
                    CambiarTabTerceros("Parametros");
                    envia_foco_al_siguiente_campo(Number(index));
                } else {
                    CambiarTabTerceros("Contactos");
                }
            } else if ($scope.Edicion == 1) {
                CambiarTabTerceros("Parametros");
                envia_foco_al_siguiente_campo(Number(index));
            } else {
                envia_foco_al_siguiente_campo(Number(index));
            }
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
        validationRules: [{
            type: "required",
            message: "Actividad Economica requerido."
        }]
    });

    //Botón guardar
    $("#BtnGuardarTercero").dxButton({
        tabIndex: codpermiso_Terceros + 28,
        icon: 'save',
        text: "Guardar",
        type: "default",
        validationGroup: GrupoValidarTerceroGestion,
        onClick: function (e) {

            if (Datos_Tercero_Codigo == "" || Datos_Tercero_Codigo == undefined || Datos_Tercero_Codigo.length >= 6 || Datos_Tercero_Codigo.length <= 50) {
                // Validar campo vacío
                $('#txtTercero_Id').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: 'required',
                        message: "La Identificación es requerida."
                    },
                    {
                        type: "stringLength",
                        max: 50,
                        min: 6,
                        message: "El número de identificación no puede ser mayor a 50 digitos ni menor a 6"
                    }]
                });
            }

            // Validar campo vacío
            if (Datos_Tercero_PApellido == '' || Datos_Tercero_PApellido == null || Datos_Tercero_PApellido.length > 150) {
                $('#txtTercero_PApellido').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    //VERIFICAR LAS VALIDACIONES DEL CAMPO
                    validationRules: [
                    {
                        type: "required",
                        message: "El primer Apellido es requerido."

                    },
                    {
                        type: "stringLength",
                        max: 150,
                        min: 0,
                        message: "El primer apellido no puede ser mayor a los 150 caracteres"

                    }]
                });
            }

            // Validar campo vacío
            if (Datos_Tercero_PNombre == '' || Datos_Tercero_PNombre == null) {
                $('#txtTercero_PNombre').dxTextBox({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: 'custom', validationCallback: function (options) {
                            var nombre = $('input:text[name=controltxtTercero_Tercero_PNombre]').val();
                            if ((Datos_Tercero_TipoPersona == '1') && (nombre == '')) {
                                options.rule.message = "El primer Nombre es requerido.";
                                return false;
                            } else {
                                return true;
                            }
                        }
                    }]
                });
            }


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
        // Validar tipo de identificación sea NI si tipo de persona es jurídica
        if (Datos_Tercero_TipoPersona === "2" && Datos_Tercero_TipoIden != "NI") {
            // Mostrar alerta
            LoadSwalBasic('error', 'Notificación', 'Las personas jurídicas no deben de tener como tipo de documento una cédula.', 'btn btn-danger', 'Aceptar');

            return;
        }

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
                IntTipoPersona: Datos_Tercero_TipoPersona,
                StrActividadEco: txt_hgi_ActividadEconomicaTercero,
                IntTipoTercero: Datos_Tercero_TipoTercero,
                StrCiudad: Datos_Tercero_Ciudad,
                StrTipoId: Datos_Tercero_TipoIden,
                StrWeb: Datos_Tercero_Web,
                StrFax: Datos_Tercero_Fax,
                IntRegimen: Datos_Tercero_RegimenVentas,
                StrMailFE: Datos_Tercero_EmailFE,
                StrMail: Datos_Tercero_Email,
                StrCodPostal: Datos_Tercero_CodigoPostalDIAN,
                IntAutoRetenedor: (Datos_Tercero_Resp15 == true) ? 1 : 0,
                IntGranContribuyente: (Datos_Tercero_Resp13 == true) ? 1 : 0,
                IntResp05: (Datos_Tercero_Resp05 == true) ? 1 : 0,
                IntResp07: (Datos_Tercero_Resp07 == true) ? 1 : 0,
                IntResp09: (Datos_Tercero_Resp09 == true) ? 1 : 0,
                IntResp35: (Datos_Tercero_Resp35 == true) ? 1 : 0,
                IntTEstado: txt_hgi_Estado,
                StrLineaNegocio: Datos_Tercero_LineaNegocio,
                ///Happgi Plus
                StrSector: Datos_Tercero_Sector,
                StrSucursal: Datos_Tercero_Sucursal,
                StrBarrio: Datos_Tercero_Barrio,
                StrVendedor: Datos_Tercero_Vendedor,
                StrEntidad: Datos_Tercero_Entidad,
                StrCiudadBanco: Datos_Tercero_CiudadBanco,
                StrCausaRetiro: Datos_Tercero_CausaRetiro,
                StrParametro1: Datos_Tercero_Parametro1,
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
                StrDato1: Datos_Tercero_Dato1,
                StrOtrosDatos: Datos_Tercero_Observaciones,
                //IdSeguridad: Datos_Tercero_IdSeguridad

            });

            var existe_tercero = MaestroExiste(AlmacenTerceros, "StrIdTercero", "StrNombre", Datos_Tercero_Codigo);

            if (!existe_tercero) {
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
                        StrDato1: data.StrDato1,
                        StrOtrosDatos: data.StrOtrosDatos,
                        SrtParametro1: data.StrParametro1,

                    }];

                    CodigoTerceroGlobal = data.IdSeguridad;
                    //$rootScope.CargarTerceros(NuevoTercero);
                    //FocoRegistro(data.StrIdTercero);


                    $("#gridTerceros").dxDataGrid("instance").refresh();
                    $("#gridTerceros").dxDataGrid("instance").focus();

                    TercerosIrAConsulta();
                    //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                    DevExpress.ui.notify("Registro almacenado con éxito", 'success', 3000);

                }, function (response) {
                    //$('#txtTercero_Id').focus();
                });
            }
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
                IntTipoPersona: Datos_Tercero_TipoPersona,
                StrActividadEco: txt_hgi_ActividadEconomicaTercero,
                IntTipoTercero: Datos_Tercero_TipoTercero,
                StrCiudad: Datos_Tercero_Ciudad,
                StrTipoId: Datos_Tercero_TipoIden,
                StrWeb: Datos_Tercero_Web,
                StrFax: Datos_Tercero_Fax,
                IntRegimen: Datos_Tercero_RegimenVentas,
                StrMailFE: Datos_Tercero_EmailFE,
                StrMail: Datos_Tercero_Email,
                StrCodPostal: Datos_Tercero_CodigoPostalDIAN,
                IntAutoRetenedor: (Datos_Tercero_Resp15 == true) ? 1 : 0,
                IntGranContribuyente: (Datos_Tercero_Resp13 == true) ? 1 : 0,
                IntResp05: (Datos_Tercero_Resp05 == true) ? 1 : 0,
                IntResp07: (Datos_Tercero_Resp07 == true) ? 1 : 0,
                IntResp09: (Datos_Tercero_Resp09 == true) ? 1 : 0,
                IntResp35: (Datos_Tercero_Resp35 == true) ? 1 : 0,
                IntTEstado: txt_hgi_Estado,
                StrLineaNegocio: Datos_Tercero_LineaNegocio,
                ///Happgi Plus
                StrSector: Datos_Tercero_Sector,
                StrSucursal: Datos_Tercero_Sucursal,
                StrBarrio: Datos_Tercero_Barrio,
                StrVendedor: Datos_Tercero_Vendedor,
                StrEntidad: Datos_Tercero_Entidad,
                StrCiudadBanco: Datos_Tercero_CiudadBanco,
                StrCausaRetiro: Datos_Tercero_CausaRetiro,
                StrParametro1: Datos_Tercero_Parametro1,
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
                StrDato1: Datos_Tercero_Dato1,
                StrOtrosDatos: Datos_Tercero_Observaciones,
                //IdSeguridad: Datos_Tercero_IdSeguridad

            });

            SrvTerceros.Editar(ObjTercero).then(function (data) {

                data = data.Datos;

                var TerceroActualizada = {
                    IntDv: data.IntDv,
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
                    StrDato1: data.StrDato1,
                    StrOtrosDatos: data.StrOtrosDatos,
                    StrParametro1: data.StrParametro1,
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
                //LoadSwalBasic('success', 'Notificación', 'Registro almacenado correctamente.', 'btn btn-success', 'Aceptar');
                DevExpress.ui.notify("Registro actualizado con éxito", 'success', 3000);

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

        $("#tabs_tercero_General").addClass("active");
        $("#tabs_tercero_General").click();

        $("#tabs_tercero_Tributaria").show();
        $("#tabs_tercero_Tributaria").removeClass("active");

        $("#tabs_tercero_Contactos").hide();
        $("#tabs_tercero_Contactos").removeClass("active");

        $("#tabs_tercero_Parametros").show();
        $("#tabs_tercero_Parametros").removeClass("active");

        $("#tabs_tercero_Mvto").hide();
        $("#tabs_tercero_content_Mvto").removeClass("active");

        $("#tabs_tercero_Otros").hide();
        $("#tabs_tercero_Otros").removeClass("active");

        //SubTabs
        LimpiarProductos("");
        LimpiarPagos("");

    }

    $rootScope.editarTercero = function (data, solo_ver) {
        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        //Se agrega validacion para bloquear listas genericas y grids al ver 
        if (solo_ver == true) {

            //Consultar Contactos
            function ConsultarContactos(parametro_filtro, limpia) {

                //Grid Contactos
                $("#gridContactos").dxDataGrid({
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IdSeguridad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Contactos/ConsultarNew',
                        insertUrl: sessionStorage.getItem("RutaServicios") + 'api/Contactos/Insertar?param_filtro=' + parametro_filtro,
                        updateUrl: sessionStorage.getItem("RutaServicios") + 'api/Contactos/ActualizarNew',
                        deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/Contactos/Eliminar',
                        onBeforeSend: function (method, ajaxOptions) {

                            ajaxOptions.data.filter = "['StrTercero','" + parametro_filtro + "']"

                            ajaxOptions.headers = {
                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                            };
                        }
                    }),
                    sorting: {
                        mode: 'multiple',
                    },
                    keyboardNavigation: {
                        enterKeyAction: 'startEdit',
                        enterKeyDirection: 'row',
                        editOnKeyPress: true,
                    },
                    editing: {
                        mode: "row",
                        startEditAction: 'dblClick',
                        allowUpdating: false,
                        allowAdding: false,
                        allowDeleting: false,
                        useIcons: true,
                        newRowPosition: 'last',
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
                    rowAlternationEnabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                    focusedRowEnabled: true,
                    key: ["IdSeguridad"],
                    filterRow: {
                        visible: true,
                        //applyFilter: "auto"
                    },
                    headerFilter: {
                        visible: true
                    },

                    // Insertar
                    onRowInserting: function (e) {
                        $("#gridContactos").dxDataGrid({ focusedRowKey: "" });
                        DevExpress.ui.notify("Registro guardado", 'success', 3000);
                    },

                    //Actualizar
                    onRowUpdating: function (e) {
                        DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                    },

                    //Eliminar
                    onRowRemoved: function (e) {
                        DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
                    },
                    onEditorPreparing(e) {

                        if (e.parentType === 'dataRow' && e.dataField === "StrIdContacto") {
                            $('#gridContactos').dxDataGrid('instance').columnOption('StrIdContacto', 'validationRules', [{ type: 'required', message: 'Contacto es requerido.' }]);
                        }

                        if (e.parentType === 'dataRow' && e.dataField === "StrMail") {
                            $('#gridContactos').dxDataGrid('instance').columnOption('StrMail', 'validationRules', [{ type: 'required', message: 'Email es requerido.' }]);
                        }

                        //if (e.parentType === 'dataRow' && e.dataField === "IntPerfil") {
                        //    $('#gridContactos').dxDataGrid('instance').columnOption('IntPerfil', 'validationRules', [{ type: 'required', message: 'Perfil es requerido.' }]);
                        //}

                    },
                    onToolbarPreparing: function (e) {
                        var dataGrid = e.component;

                        e.toolbarOptions.items.unshift({
                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "refresh", elementAttr: { title: "Actualizar" },
                                onClick: function () {
                                    $("#gridContactos").dxDataGrid("instance").refresh();
                                }
                            }
                        })
                    },
                    selection: {
                        mode: 'single',
                    },
                    onContentReady: function (e) {
                        if (!limpia) {
                            var data = $("#gridContactos").dxDataGrid("instance").getDataSource()._items;
                            if (data.length > 0) {
                                ConsultarContactosCargo(data[0].StrTercero, data[0].StrIdContacto)
                                ConsultarContactosReferencia(data[0].StrTercero, data[0].StrIdContacto)
                            } else {
                                $("#gridContactosCargo").dxDataGrid("instance").refresh();
                                $("#gridContactosReferencia").dxDataGrid("instance").refresh();
                            }
                        }
                    },
                    onSelectionChanged: function (e) {
                        var data = e.selectedRowsData[0];
                        if (data) {
                            ConsultarContactosCargo(data.StrTercero, data.StrIdContacto)
                            ConsultarContactosReferencia(data.StrTercero, data.StrIdContacto)
                        }
                    },
                    columns: [
                        {
                            caption: 'Contacto',
                            dataField: 'StrIdContacto',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: 'required',
                                    message: 'Este campo es requerido',
                                },
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Contacto no puede ser mayor a 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Apellidos',
                            dataField: 'StrApellidos',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 100,
                                    message: "Apellidos no puede ser mayor a 100 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Nombres',
                            dataField: 'StrNombres',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 100,
                                    message: "Nombres no puede ser mayor a 100 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Fecha Nac',
                            dataField: 'DatFechaNac',
                            dataType: 'datetime'
                        },
                        {
                            caption: 'Cargo',
                            dataField: 'StrCargo',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Cargo no puede ser mayor a 50 caracteres."
                                }
                            ],
                            visible: false
                        },
                        {
                            caption: 'Profesion',
                            dataField: 'StrProfesion',
                            dataType: 'string',
                            setCellValue(rowData, value) {
                                rowData.StrProfesion = value;
                            },
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'IntIdProfesion',
                                    loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Profesiones/ConsultarNew`,
                                    onBeforeSend(method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'IntIdProfesion',
                                displayExpr: 'Strnombre',
                                searchExpr: ['IntIdProfesion', 'Strnombre']
                            },
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Profesion no puede ser mayor a 50 caracteres."
                                }
                            ],

                        },
                        {
                            caption: 'Parentesco',
                            dataField: 'StrParentesco',
                            dataType: 'string',
                            setCellValue(rowData, value) {
                                rowData.StrParentesco = value;
                            },
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdParentesco',
                                    loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Parentesco/ConsultarNew`,
                                    onBeforeSend(method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'StrIdParentesco',
                                displayExpr: 'StrDescripcion',
                                searchExpr: ['StrIdParentesco', 'StrDescripcion']
                            },
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Parentesco no puede ser mayor a 50 caracteres."
                                }
                            ],

                        },
                        {
                            caption: 'Direccion',
                            dataField: 'StrDireccion',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 80,
                                    message: "Dirección no puede ser mayor a 80 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Ciudad',
                            dataField: 'StrCiudad',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Ciudad no puede ser mayor a 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Teléfono',
                            dataField: 'StrTelefono',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Teléfono no puede ser mayor a 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Celular',
                            dataField: 'StrCelular',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Celular no puede ser mayor a 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Mail',
                            dataField: 'StrMail',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 200,
                                    message: "Emial no puede ser mayor a 200 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Perfil',
                            dataField: 'IntPerfil',
                            dataType: 'number'
                        }
                    ]
                });

            }

            //Consutlar Cargos de contactos
            function ConsultarContactosCargo(parametro_filtro, parametro_filtro2) {

                //Grid Contactos
                $("#gridContactosCargo").dxDataGrid({
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IdSeguridad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosCargo/ConsultarNew',
                        insertUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosCargo/Insertar?param_filtro=' + parametro_filtro + '&param_filtro2=' + parametro_filtro2,
                        updateUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosCargo/ActualizarNew',
                        deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosCargo/Eliminar',
                        onBeforeSend: function (method, ajaxOptions) {

                            ajaxOptions.data.filter = "['StrTercero','" + parametro_filtro + "']"

                            ajaxOptions.data.filter = "['StrContacto','" + parametro_filtro2 + "']"

                            ajaxOptions.headers = {
                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                            };
                        }
                    }),
                    sorting: {
                        mode: 'multiple',
                    },
                    keyboardNavigation: {
                        enterKeyAction: 'startEdit',
                        enterKeyDirection: 'row',
                        editOnKeyPress: true,
                    },
                    editing: {
                        mode: "row",
                        startEditAction: 'dblClick',
                        allowUpdating: false,
                        allowAdding: false,
                        allowDeleting: false,
                        useIcons: true,
                        newRowPosition: 'last',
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
                    rowAlternationEnabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                    focusedRowEnabled: true,
                    key: ["IdSeguridad"],
                    filterRow: {
                        visible: true,
                        //applyFilter: "auto"
                    },
                    headerFilter: {
                        visible: true
                    },

                    // Insertar
                    onRowInserting: function (e) {
                        $("#gridContactosCargo").dxDataGrid({ focusedRowKey: "" });
                        DevExpress.ui.notify("Registro guardado", 'success', 3000);
                    },

                    //Actualizar
                    onRowUpdating: function (e) {
                        DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                    },

                    //Eliminar
                    onRowRemoved: function (e) {
                        DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
                    },

                    onToolbarPreparing: function (e) {
                        var dataGrid = e.component;

                        e.toolbarOptions.items.unshift({
                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "refresh", elementAttr: { title: "Actualizar" },
                                onClick: function () {
                                    $("#gridContactosCargo").dxDataGrid("instance").refresh();
                                }
                            }
                        })
                    },
                    columns: [
                        {
                            caption: 'Cargo',
                            dataField: 'StrCargo',
                            dataType: 'string',
                            setCellValue(rowData, value) {
                                rowData.StrCargo = value;
                            },
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdCargo',
                                    loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Cargos/ConsultarNew?valida_permiso=false`,
                                    onBeforeSend(method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'StrIdCargo',
                                displayExpr: 'StrNombre',
                                searchExpr: ['StrIdCargo', 'StrNombre']
                            },
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Cargo no puede ser mayor a 50 caracteres."
                                }
                            ],

                        }
                    ]
                });

            }

            //Consutlar referencias de contactos
            function ConsultarContactosReferencia(parametro_filtro, parametro_filtro2) {

                //Grid Contactos
                $("#gridContactosReferencia").dxDataGrid({
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IdSeguridad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosReferencia/ConsultarNew',
                        insertUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosReferencia/Insertar?param_filtro1=' + parametro_filtro + '&param_filtro2=' + parametro_filtro2,
                        updateUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosReferencia/ActualizarNew',
                        deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosReferencia/Eliminar',
                        onBeforeSend: function (method, ajaxOptions) {

                            ajaxOptions.data.filter = "['StrTercero','" + parametro_filtro + "']"

                            ajaxOptions.data.filter = "['StrContacto','" + parametro_filtro2 + "']"

                            ajaxOptions.headers = {
                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                            };
                        }
                    }),
                    sorting: {
                        mode: 'multiple',
                    },
                    keyboardNavigation: {
                        enterKeyAction: 'startEdit',
                        enterKeyDirection: 'row',
                        editOnKeyPress: true,
                    },
                    editing: {
                        mode: "row",
                        startEditAction: 'dblClick',
                        allowUpdating: false,
                        allowAdding: false,
                        allowDeleting: false,
                        useIcons: true,
                        newRowPosition: 'last',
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
                    rowAlternationEnabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                    focusedRowEnabled: true,
                    key: ["IdSeguridad"],
                    filterRow: {
                        visible: true,
                        //applyFilter: "auto"
                    },
                    headerFilter: {
                        visible: true
                    },

                    // Insertar
                    onRowInserting: function (e) {
                        $("#gridContactosReferencia").dxDataGrid({ focusedRowKey: "" });
                        DevExpress.ui.notify("Registro guardado", 'success', 3000);
                    },

                    //Actualizar
                    onRowUpdating: function (e) {
                        DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                    },

                    //Eliminar
                    onRowRemoved: function (e) {
                        DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
                    },
                    onEditorPreparing(e) {

                        if (e.parentType === 'dataRow' && e.dataField === "IntChequeo2") {
                            $('#gridContactosReferencia').dxDataGrid('instance').columnOption('IntChequeo2', 'validationRules', [{ type: 'required', message: 'Perfil es requerido.' }]);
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
                                    $("#gridContactosReferencia").dxDataGrid("instance").refresh();
                                }
                            }
                        })
                    },
                    columns: [
                        {
                            caption: 'Referencias',
                            dataField: 'StrReferencia',
                            dataType: 'string',
                            setCellValue(rowData, value) {
                                rowData.StrReferencia = value;
                            },
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdReferencia',
                                    loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Referencias/ObtenerLista`,
                                    onBeforeSend(method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'StrIdReferencia',
                                displayExpr: 'StrDescripcion',
                                searchExpr: ['StrIdReferencia', 'StrDescripcion']
                            },
                            validationRules: [
                                {
                                    type: 'required',
                                    message: 'Referencia requerida.'
                                },
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Referencia no puede ser mayor a 50 caracteres."
                                }
                            ]
                        },
                        {
                            caption: 'Cap',
                            dataField: 'IntChequeo1',
                            dataType: 'number'
                        },
                        {
                            caption: 'Fecha C',
                            dataField: 'DatFecha1',
                            dataType: 'datetime'
                        },
                        {
                            caption: 'Fecha',
                            dataField: 'DatFecha2',
                            dataType: 'datetime'
                        },
                        {
                            caption: 'Perfil',
                            dataField: 'IntChequeo2',
                            dataType: 'number',
                            lookup: {
                                dataSource: listaPerfiles,
                                valueExpr: 'ID',
                                displayExpr: 'Descripcion'
                            }
                        },
                    ]
                });

            }

            //Consultar Vinculados
            function consultarVinculados(parametro_filtro) {

                //Grid usuarios caja
                $("#gridTercerosVinculados").dxDataGrid({
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IdSeguridad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Vinculados/ConsultarNew',
                        insertUrl: sessionStorage.getItem("RutaServicios") + 'api/Vinculados/Insertar?param_filtro=' + parametro_filtro,
                        updateUrl: sessionStorage.getItem("RutaServicios") + 'api/Vinculados/ActualizarNew',
                        deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/Vinculados/Eliminar',
                        onBeforeSend: function (method, ajaxOptions) {

                            ajaxOptions.data.filter = "['StrTercero','" + parametro_filtro + "']"

                            ajaxOptions.headers = {
                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                            };
                        }
                    }),
                    sorting: {
                        mode: 'multiple',
                    },
                    scrolling: {
                        mode: 'Standard',
                        showScrollbar: 'onHover'
                    },
                    keyboardNavigation: {
                        enterKeyAction: 'startEdit',
                        enterKeyDirection: 'row',
                        editOnKeyPress: true,
                    },
                    editing: {
                        mode: "row",
                        startEditAction: 'dblClick',
                        allowUpdating: false,
                        allowAdding: false,
                        allowDeleting: false,
                        useIcons: true,
                        newRowPosition: 'last',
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
                    rowAlternationEnabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                    focusedRowEnabled: true,
                    key: ["IdSeguridad"],
                    filterRow: {
                        visible: true,
                        //applyFilter: "auto"
                    },
                    headerFilter: {
                        visible: true
                    },

                    // Insertar
                    onRowInserting: function (e) {
                        $("#gridTercerosVinculados").dxDataGrid({ focusedRowKey: "" });
                        DevExpress.ui.notify("Registro guardado", 'success', 3000);

                        if (e.data.IntEstado != true) {
                            e.data.IntEstado = 0;
                        } else {
                            e.data.IntEstado = 1;
                        }
                    },

                    //Actualizar
                    onRowUpdating: function (e) {
                        DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                        if (e.newData.IntEstado != undefined) {
                            if (e.newData.IntEstado != true) {
                                e.newData.IntEstado = 0;
                            } else {
                                e.newData.IntEstado = 1;
                            }
                        }
                    },

                    //Eliminar
                    onRowRemoved: function (e) {
                        DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
                        var rows = $('#gridTercerosVinculados').dxDataGrid('instance').getVisibleRows();
                        if (rows.length == 0) {
                            $('#gridTercerosVinculados').dxDataGrid('instance').addRow();
                        }
                    },

                    onInitNewRow: function (e) {
                        var rows = $('#gridTercerosVinculados').dxDataGrid('instance').getVisibleRows();
                        if (rows.length == 0) {
                            e.data = {
                                IntIdVinculado: 0,
                                StrNombre: "Dependencia",
                                StrBodega: "0",
                                StrZona: "0",
                                StrSector: txt_hgi_Sector,
                                StrBarrio: txt_hgi_Barrio,
                                StrVendedor: txt_hgi_Vendedor,
                                IntTipoTercero: Datos_Tercero_TipoTercero,
                                IntEstado: true
                            }

                            setTimeout(function () {
                                $('#gridTercerosVinculados').dxDataGrid('instance').saveEditData()
                            }, 200);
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
                                    $("#gridTercerosVinculados").dxDataGrid("instance").refresh();
                                }
                            }
                        })
                    },
                    columns: [
                        {
                            caption: 'StrTercero',
                            dataField: 'StrTercero',
                            visible: false
                        },
                        {
                            caption: 'Codigo',
                            dataField: 'IntIdVinculado',
                            width: 80,
                            validationRules: [
                                {
                                    type: 'required',
                                    message: 'Este campo es requerido.',
                                },
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 1,
                                    message: "El codigo no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Descripcion',
                            dataField: 'StrNombre',
                            width: 100,
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 150,
                                    min: 0,
                                    message: "La descripcion no puede tener mas de 150 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Direccion',
                            dataField: 'StrDireccion',
                            width: 100,
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 80,
                                    min: 0,
                                    message: "La direccion no puede tener mas de 80 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Correo',
                            dataField: 'StrMail',
                            width: 80,
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "El correo no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Contacto',
                            dataField: 'StrContacto',
                            width: 100,
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "El correo no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Telefono',
                            dataField: 'StrTelefono',
                            width: 100,
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "El telefono no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Bodega',
                            dataField: 'StrBodega',
                            width: 80,
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'IntIdBodega',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Bodegas/ObtenerListaNew',

                                    onBeforeSend(method, ajaxOptions) {

                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'IntIdBodega',
                                displayExpr: 'StrBodega',
                                searchExpr: ['IntIdBodega', 'StrBodega']
                            },
                            validationRules: [
                                {
                                    type: 'required',
                                    message: 'Este campo es requerido.',
                                },
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 1,
                                    message: "La bodega no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Ciudad',
                            dataField: 'StrZona',
                            width: 80,
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdZona',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Zonas/ConsultarNew',

                                    onBeforeSend(method, ajaxOptions) {

                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'StrIdZona',
                                displayExpr: 'StrDescripcion',
                                searchExpr: ['StrIdZona', 'StrDescripcion']
                            },
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "La zona no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Sector',
                            dataField: 'StrSector',
                            width: 80,
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdSector',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Sectores/ConsultarNew',

                                    onBeforeSend(method, ajaxOptions) {

                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'StrIdSector',
                                displayExpr: 'StrDescripcion',
                                searchExpr: ['StrIdSector', 'StrDescripcion']
                            },
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "El sector no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Barrio',
                            dataField: 'StrBarrio',
                            width: 80,
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdBarrio',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Barrios/ConsultarNew',

                                    onBeforeSend(method, ajaxOptions) {

                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'StrIdBarrio',
                                displayExpr: 'StrDescripcion',
                                searchExpr: ['StrIdBarrio', 'StrDescripcion']
                            },
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "El barrio no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Vendedor',
                            dataField: 'StrVendedor',
                            width: 100,
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdVendedor',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Vendedores/ObtenerLista',

                                    onBeforeSend(method, ajaxOptions) {

                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'StrIdVendedor',
                                displayExpr: 'StrNombre',
                                searchExpr: ['StrIdVendedor', 'StrNombre']
                            },
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "El vendedor no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Ean',
                            dataField: 'StrEan',
                            width: 60,
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "El Ean no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Cupo',
                            dataField: 'IntCupo',
                            width: 80,
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_porcentaje_decimales,
                            },
                            editorOptions: {
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_porcentaje_decimales,
                                }
                            }
                        },

                        {
                            caption: 'Tipo Tercero',
                            dataField: 'IntTipoTercero',
                            width: 100,
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'IntIdTipoTercero',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/TiposTerceros/ConsultarNew',

                                    onBeforeSend(method, ajaxOptions) {

                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'IntIdTipoTercero',
                                displayExpr: 'StrDescripcion',
                                searchExpr: ['IntIdTipoTercero', 'StrDescripcion']
                            },
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "El tipo de tercero no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Estado',
                            dataField: 'IntEstado',
                            dataType: 'boolean',
                            value: 0,
                            width: 80,
                        }
                    ]
                });
            }

        } else {

            //Consultar Contactos
            function ConsultarContactos(parametro_filtro, limpia) {

                //Grid Contactos
                $("#gridContactos").dxDataGrid({
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IdSeguridad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Contactos/ConsultarNew',
                        insertUrl: sessionStorage.getItem("RutaServicios") + 'api/Contactos/Insertar?param_filtro=' + parametro_filtro,
                        updateUrl: sessionStorage.getItem("RutaServicios") + 'api/Contactos/ActualizarNew',
                        deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/Contactos/Eliminar',
                        onBeforeSend: function (method, ajaxOptions) {

                            ajaxOptions.data.filter = "['StrTercero','" + parametro_filtro + "']"

                            ajaxOptions.headers = {
                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                            };
                        }
                    }),
                    sorting: {
                        mode: 'multiple',
                    },
                    keyboardNavigation: {
                        enterKeyAction: 'startEdit',
                        enterKeyDirection: 'row',
                        editOnKeyPress: true,
                    },
                    editing: {
                        mode: "row",
                        startEditAction: 'dblClick',
                        allowUpdating: true,
                        allowAdding: true,
                        allowDeleting: true,
                        useIcons: true,
                        newRowPosition: 'last',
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
                    rowAlternationEnabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                    focusedRowEnabled: true,
                    key: ["IdSeguridad"],
                    filterRow: {
                        visible: true,
                        //applyFilter: "auto"
                    },
                    headerFilter: {
                        visible: true
                    },

                    // Insertar
                    onRowInserting: function (e) {
                        $("#gridContactos").dxDataGrid({ focusedRowKey: "" });
                        DevExpress.ui.notify("Registro guardado", 'success', 3000);
                    },

                    //Actualizar
                    onRowUpdating: function (e) {
                        DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                    },

                    //Eliminar
                    onRowRemoved: function (e) {
                        DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
                    },
                    onEditorPreparing(e) {

                        if (e.parentType === 'dataRow' && e.dataField === "StrIdContacto") {
                            $('#gridContactos').dxDataGrid('instance').columnOption('StrIdContacto', 'validationRules', [{ type: 'required', message: 'Contacto es requerido.' }]);
                        }

                        if (e.parentType === 'dataRow' && e.dataField === "StrMail") {
                            $('#gridContactos').dxDataGrid('instance').columnOption('StrMail', 'validationRules', [{ type: 'required', message: 'Email es requerido.' }]);
                        }

                        //if (e.parentType === 'dataRow' && e.dataField === "IntPerfil") {
                        //    $('#gridContactos').dxDataGrid('instance').columnOption('IntPerfil', 'validationRules', [{ type: 'required', message: 'Perfil es requerido.' }]);
                        //}

                    },
                    onToolbarPreparing: function (e) {
                        var dataGrid = e.component;

                        e.toolbarOptions.items.unshift({
                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "refresh", elementAttr: { title: "Actualizar" },
                                onClick: function () {
                                    $("#gridContactos").dxDataGrid("instance").refresh();
                                }
                            }
                        })
                    },
                    selection: {
                        mode: 'single',
                    },
                    onContentReady: function (e) {
                        if (!limpia) {
                            var data = $("#gridContactos").dxDataGrid("instance").getDataSource()._items;
                            if (data.length > 0) {
                                ConsultarContactosCargo(data[0].StrTercero, data[0].StrIdContacto)
                                ConsultarContactosReferencia(data[0].StrTercero, data[0].StrIdContacto)
                            } else {
                                $("#gridContactosCargo").dxDataGrid("instance").refresh();
                                $("#gridContactosReferencia").dxDataGrid("instance").refresh();
                            }
                        }
                    },
                    onSelectionChanged: function (e) {
                        var data = e.selectedRowsData[0];
                        if (data) {
                            ConsultarContactosCargo(data.StrTercero, data.StrIdContacto)
                            ConsultarContactosReferencia(data.StrTercero, data.StrIdContacto)
                        }
                    },
                    columns: [
                        {
                            caption: 'Contacto',
                            dataField: 'StrIdContacto',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: 'required',
                                    message: 'Este campo es requerido',
                                },
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Contacto no puede ser mayor a 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Apellidos',
                            dataField: 'StrApellidos',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 100,
                                    message: "Apellidos no puede ser mayor a 100 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Nombres',
                            dataField: 'StrNombres',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 100,
                                    message: "Nombres no puede ser mayor a 100 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Fecha Nac',
                            dataField: 'DatFechaNac',
                            dataType: 'datetime'
                        },
                        {
                            caption: 'Cargo',
                            dataField: 'StrCargo',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Cargo no puede ser mayor a 50 caracteres."
                                }
                            ],
                            visible: false
                        },
                        {
                            caption: 'Profesion',
                            dataField: 'StrProfesion',
                            dataType: 'string',
                            setCellValue(rowData, value) {
                                rowData.StrProfesion = value;
                            },
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'IntIdProfesion',
                                    loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Profesiones/ConsultarNew`,
                                    onBeforeSend(method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'IntIdProfesion',
                                displayExpr: 'Strnombre',
                                searchExpr: ['IntIdProfesion', 'Strnombre']
                            },
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Profesion no puede ser mayor a 50 caracteres."
                                }
                            ],

                        },
                        {
                            caption: 'Parentesco',
                            dataField: 'StrParentesco',
                            dataType: 'string',
                            setCellValue(rowData, value) {
                                rowData.StrParentesco = value;
                            },
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdParentesco',
                                    loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Parentesco/ConsultarNew`,
                                    onBeforeSend(method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'StrIdParentesco',
                                displayExpr: 'StrDescripcion',
                                searchExpr: ['StrIdParentesco', 'StrDescripcion']
                            },
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Parentesco no puede ser mayor a 50 caracteres."
                                }
                            ],

                        },
                        {
                            caption: 'Direccion',
                            dataField: 'StrDireccion',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 80,
                                    message: "Dirección no puede ser mayor a 80 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Ciudad',
                            dataField: 'StrCiudad',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Ciudad no puede ser mayor a 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Teléfono',
                            dataField: 'StrTelefono',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Teléfono no puede ser mayor a 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Celular',
                            dataField: 'StrCelular',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Celular no puede ser mayor a 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Mail',
                            dataField: 'StrMail',
                            dataType: 'string',
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 200,
                                    message: "Emial no puede ser mayor a 200 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Perfil',
                            dataField: 'IntPerfil',
                            dataType: 'number'
                        }
                    ]
                });

            }

            //Consutlar Cargos de contactos
            function ConsultarContactosCargo(parametro_filtro, parametro_filtro2) {

                //Grid Contactos
                $("#gridContactosCargo").dxDataGrid({
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IdSeguridad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosCargo/ConsultarNew',
                        insertUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosCargo/Insertar?param_filtro=' + parametro_filtro + '&param_filtro2=' + parametro_filtro2,
                        updateUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosCargo/ActualizarNew',
                        deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosCargo/Eliminar',
                        onBeforeSend: function (method, ajaxOptions) {

                            ajaxOptions.data.filter = "['StrTercero','" + parametro_filtro + "']"

                            ajaxOptions.data.filter = "['StrContacto','" + parametro_filtro2 + "']"

                            ajaxOptions.headers = {
                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                            };
                        }
                    }),
                    sorting: {
                        mode: 'multiple',
                    },
                    keyboardNavigation: {
                        enterKeyAction: 'startEdit',
                        enterKeyDirection: 'row',
                        editOnKeyPress: true,
                    },
                    editing: {
                        mode: "row",
                        startEditAction: 'dblClick',
                        allowUpdating: true,
                        allowAdding: true,
                        allowDeleting: true,
                        useIcons: true,
                        newRowPosition: 'last',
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
                    rowAlternationEnabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                    focusedRowEnabled: true,
                    key: ["IdSeguridad"],
                    filterRow: {
                        visible: true,
                        //applyFilter: "auto"
                    },
                    headerFilter: {
                        visible: true
                    },

                    // Insertar
                    onRowInserting: function (e) {
                        $("#gridContactosCargo").dxDataGrid({ focusedRowKey: "" });
                        DevExpress.ui.notify("Registro guardado", 'success', 3000);
                    },

                    //Actualizar
                    onRowUpdating: function (e) {
                        DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                    },

                    //Eliminar
                    onRowRemoved: function (e) {
                        DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
                    },

                    onToolbarPreparing: function (e) {
                        var dataGrid = e.component;

                        e.toolbarOptions.items.unshift({
                            location: "after",
                            widget: "dxButton",
                            options: {
                                icon: "refresh", elementAttr: { title: "Actualizar" },
                                onClick: function () {
                                    $("#gridContactosCargo").dxDataGrid("instance").refresh();
                                }
                            }
                        })
                    },
                    columns: [
                        {
                            caption: 'Cargo',
                            dataField: 'StrCargo',
                            dataType: 'string',
                            setCellValue(rowData, value) {
                                rowData.StrCargo = value;
                            },
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdCargo',
                                    loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Cargos/ConsultarNew?valida_permiso=false`,
                                    onBeforeSend(method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'StrIdCargo',
                                displayExpr: 'StrNombre',
                                searchExpr: ['StrIdCargo', 'StrNombre']
                            },
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Cargo no puede ser mayor a 50 caracteres."
                                }
                            ],

                        }
                    ]
                });

            }

            //Consutlar referencias de contactos
            function ConsultarContactosReferencia(parametro_filtro, parametro_filtro2) {

                //Grid Contactos
                $("#gridContactosReferencia").dxDataGrid({
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IdSeguridad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosReferencia/ConsultarNew',
                        insertUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosReferencia/Insertar?param_filtro1=' + parametro_filtro + '&param_filtro2=' + parametro_filtro2,
                        updateUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosReferencia/ActualizarNew',
                        deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosReferencia/Eliminar',
                        onBeforeSend: function (method, ajaxOptions) {

                            ajaxOptions.data.filter = "['StrTercero','" + parametro_filtro + "']"

                            ajaxOptions.data.filter = "['StrContacto','" + parametro_filtro2 + "']"

                            ajaxOptions.headers = {
                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                            };
                        }
                    }),
                    sorting: {
                        mode: 'multiple',
                    },
                    keyboardNavigation: {
                        enterKeyAction: 'startEdit',
                        enterKeyDirection: 'row',
                        editOnKeyPress: true,
                    },
                    editing: {
                        mode: "row",
                        startEditAction: 'dblClick',
                        allowUpdating: true,
                        allowAdding: true,
                        allowDeleting: true,
                        useIcons: true,
                        newRowPosition: 'last',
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
                    rowAlternationEnabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                    focusedRowEnabled: true,
                    key: ["IdSeguridad"],
                    filterRow: {
                        visible: true,
                        //applyFilter: "auto"
                    },
                    headerFilter: {
                        visible: true
                    },

                    // Insertar
                    onRowInserting: function (e) {
                        $("#gridContactosReferencia").dxDataGrid({ focusedRowKey: "" });
                        DevExpress.ui.notify("Registro guardado", 'success', 3000);
                    },

                    //Actualizar
                    onRowUpdating: function (e) {
                        DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                    },

                    //Eliminar
                    onRowRemoved: function (e) {
                        DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
                    },
                    onEditorPreparing(e) {

                        if (e.parentType === 'dataRow' && e.dataField === "IntChequeo2") {
                            $('#gridContactosReferencia').dxDataGrid('instance').columnOption('IntChequeo2', 'validationRules', [{ type: 'required', message: 'Perfil es requerido.' }]);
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
                                    $("#gridContactosReferencia").dxDataGrid("instance").refresh();
                                }
                            }
                        })
                    },
                    columns: [
                        {
                            caption: 'Referencias',
                            dataField: 'StrReferencia',
                            dataType: 'string',
                            setCellValue(rowData, value) {
                                rowData.StrReferencia = value;
                            },
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdReferencia',
                                    loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Referencias/ObtenerLista`,
                                    onBeforeSend(method, ajaxOptions) {
                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'StrIdReferencia',
                                displayExpr: 'StrDescripcion',
                                searchExpr: ['StrIdReferencia', 'StrDescripcion']
                            },
                            validationRules: [
                                {
                                    type: 'required',
                                    message: 'Referencia requerida.'
                                },
                                {
                                    type: "stringLength",
                                    max: 50,
                                    message: "Referencia no puede ser mayor a 50 caracteres."
                                }
                            ]
                        },
                        {
                            caption: 'Cap',
                            dataField: 'IntChequeo1',
                            dataType: 'number'
                        },
                        {
                            caption: 'Fecha C',
                            dataField: 'DatFecha1',
                            dataType: 'datetime'
                        },
                        {
                            caption: 'Fecha',
                            dataField: 'DatFecha2',
                            dataType: 'datetime'
                        },
                        {
                            caption: 'Perfil',
                            dataField: 'IntChequeo2',
                            dataType: 'number',
                            lookup: {
                                dataSource: listaPerfiles,
                                valueExpr: 'ID',
                                displayExpr: 'Descripcion'
                            }
                        },
                    ]
                });

            }

            //Consultar Vinculados
            function consultarVinculados(parametro_filtro) {

                //Grid usuarios caja
                $("#gridTercerosVinculados").dxDataGrid({
                    dataSource: DevExpress.data.AspNet.createStore({
                        key: 'IdSeguridad',
                        loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Vinculados/ConsultarNew',
                        insertUrl: sessionStorage.getItem("RutaServicios") + 'api/Vinculados/Insertar?param_filtro=' + parametro_filtro,
                        updateUrl: sessionStorage.getItem("RutaServicios") + 'api/Vinculados/ActualizarNew',
                        deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/Vinculados/Eliminar',
                        onBeforeSend: function (method, ajaxOptions) {

                            ajaxOptions.data.filter = "['StrTercero','" + parametro_filtro + "']"

                            ajaxOptions.headers = {
                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                            };
                        }
                    }),
                    sorting: {
                        mode: 'multiple',
                    },
                    scrolling: {
                        mode: 'Standard',
                        showScrollbar: 'onHover'
                    },
                    keyboardNavigation: {
                        enterKeyAction: 'startEdit',
                        enterKeyDirection: 'row',
                        editOnKeyPress: true,
                    },
                    editing: {
                        mode: "row",
                        startEditAction: 'dblClick',
                        allowUpdating: true,
                        allowAdding: true,
                        allowDeleting: true,
                        useIcons: true,
                        newRowPosition: 'last',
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
                    rowAlternationEnabled: true,
                    showRowLines: true,
                    showColumnLines: true,
                    showBorders: true,
                    focusedRowEnabled: true,
                    key: ["IdSeguridad"],
                    filterRow: {
                        visible: true,
                        //applyFilter: "auto"
                    },
                    headerFilter: {
                        visible: true
                    },

                    // Insertar
                    onRowInserting: function (e) {
                        $("#gridTercerosVinculados").dxDataGrid({ focusedRowKey: "" });
                        DevExpress.ui.notify("Registro guardado", 'success', 3000);

                        if (e.data.IntEstado != true) {
                            e.data.IntEstado = 0;
                        } else {
                            e.data.IntEstado = 1;
                        }
                    },

                    //Actualizar
                    onRowUpdating: function (e) {
                        DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                        if (e.newData.IntEstado != undefined) {
                            if (e.newData.IntEstado != true) {
                                e.newData.IntEstado = 0;
                            } else {
                                e.newData.IntEstado = 1;
                            }
                        }
                    },

                    //Eliminar
                    onRowRemoved: function (e) {
                        DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
                        var rows = $('#gridTercerosVinculados').dxDataGrid('instance').getVisibleRows();
                        if (rows.length == 0) {
                            $('#gridTercerosVinculados').dxDataGrid('instance').addRow();
                        }
                    },

                    onInitNewRow: function (e) {
                        var rows = $('#gridTercerosVinculados').dxDataGrid('instance').getVisibleRows();
                        if (rows.length == 0) {
                            e.data = {
                                IntIdVinculado: 0,
                                StrNombre: "Dependencia",
                                StrBodega: "0",
                                StrZona: "0",
                                StrSector: txt_hgi_Sector,
                                StrBarrio: txt_hgi_Barrio,
                                StrVendedor: txt_hgi_Vendedor,
                                IntTipoTercero: Datos_Tercero_TipoTercero,
                                IntEstado: true
                            }

                            setTimeout(function () {
                                $('#gridTercerosVinculados').dxDataGrid('instance').saveEditData()
                            }, 200);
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
                                    $("#gridTercerosVinculados").dxDataGrid("instance").refresh();
                                }
                            }
                        })
                    },
                    columns: [
                        {
                            caption: 'StrTercero',
                            dataField: 'StrTercero',
                            visible: false
                        },
                        {
                            caption: 'Codigo',
                            dataField: 'IntIdVinculado',
                            width: 80,
                            validationRules: [
                                {
                                    type: 'required',
                                    message: 'Este campo es requerido.',
                                },
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 1,
                                    message: "El codigo no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Descripcion',
                            dataField: 'StrNombre',
                            width: 100,
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 150,
                                    min: 0,
                                    message: "La descripcion no puede tener mas de 150 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Direccion',
                            dataField: 'StrDireccion',
                            width: 100,
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 80,
                                    min: 0,
                                    message: "La direccion no puede tener mas de 80 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Correo',
                            dataField: 'StrMail',
                            width: 80,
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "El correo no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Contacto',
                            dataField: 'StrContacto',
                            width: 100,
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "El correo no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Telefono',
                            dataField: 'StrTelefono',
                            width: 100,
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "El telefono no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Bodega',
                            dataField: 'StrBodega',
                            width: 80,
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'IntIdBodega',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Bodegas/ObtenerListaNew',

                                    onBeforeSend(method, ajaxOptions) {

                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'IntIdBodega',
                                displayExpr: 'StrBodega',
                                searchExpr: ['IntIdBodega', 'StrBodega']
                            },
                            validationRules: [
                                {
                                    type: 'required',
                                    message: 'Este campo es requerido.',
                                },
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 1,
                                    message: "La bodega no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Ciudad',
                            dataField: 'StrZona',
                            width: 80,
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdZona',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Zonas/ConsultarNew',

                                    onBeforeSend(method, ajaxOptions) {

                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'StrIdZona',
                                displayExpr: 'StrDescripcion',
                                searchExpr: ['StrIdZona', 'StrDescripcion']
                            },
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "La zona no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Sector',
                            dataField: 'StrSector',
                            width: 80,
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdSector',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Sectores/ConsultarNew',

                                    onBeforeSend(method, ajaxOptions) {

                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'StrIdSector',
                                displayExpr: 'StrDescripcion',
                                searchExpr: ['StrIdSector', 'StrDescripcion']
                            },
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "El sector no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Barrio',
                            dataField: 'StrBarrio',
                            width: 80,
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdBarrio',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Barrios/ConsultarNew',

                                    onBeforeSend(method, ajaxOptions) {

                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'StrIdBarrio',
                                displayExpr: 'StrDescripcion',
                                searchExpr: ['StrIdBarrio', 'StrDescripcion']
                            },
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "El barrio no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Vendedor',
                            dataField: 'StrVendedor',
                            width: 100,
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'StrIdVendedor',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Vendedores/ObtenerLista',

                                    onBeforeSend(method, ajaxOptions) {

                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'StrIdVendedor',
                                displayExpr: 'StrNombre',
                                searchExpr: ['StrIdVendedor', 'StrNombre']
                            },
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "El vendedor no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Ean',
                            dataField: 'StrEan',
                            width: 60,
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "El Ean no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Cupo',
                            dataField: 'IntCupo',
                            width: 80,
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_porcentaje_decimales,
                            },
                            editorOptions: {
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_porcentaje_decimales,
                                }
                            }
                        },

                        {
                            caption: 'Tipo Tercero',
                            dataField: 'IntTipoTercero',
                            width: 100,
                            lookup: {
                                dataSource: DevExpress.data.AspNet.createStore({
                                    key: 'IntIdTipoTercero',
                                    loadUrl: sessionStorage.getItem("RutaServicios") + '/api/TiposTerceros/ConsultarNew',

                                    onBeforeSend(method, ajaxOptions) {

                                        ajaxOptions.headers = {
                                            'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                        };
                                    },
                                }),
                                valueExpr: 'IntIdTipoTercero',
                                displayExpr: 'StrDescripcion',
                                searchExpr: ['IntIdTipoTercero', 'StrDescripcion']
                            },
                            validationRules: [
                                {
                                    type: "stringLength",
                                    max: 50,
                                    min: 0,
                                    message: "El tipo de tercero no puede tener mas de 50 caracteres."
                                }
                            ],
                        },
                        {
                            caption: 'Estado',
                            dataField: 'IntEstado',
                            dataType: 'boolean',
                            value: 0,
                            width: 80,
                        }
                    ]
                });
            }

        }
        //try {
        //    if (txt_Error_hgi_PostalCodigoDIAN != "") {
        //        $("#lbl_Terceros_Error_Serial_Factura").text(txt_Error_hgi_PostalCodigoDIAN);
        //    }
        //} catch (e) {
        //    $("#lbl_Terceros_Error_Serial_Factura").text(txt_Error_hgi_PostalCodigoDIAN);
        //}

        CodigoTerceroGlobal = data.IdSeguridad;


        Proceso = "Editar";

        // Proceso para limpiar el tab mvto
        LimpiarMovimientos(data.StrIdTercero);
        LimpiarProductos(data.StrIdTercero);
        LimpiarPagos(data.StrIdTercero);

        //Consultar Contactos
        ConsultarContactos(data.StrIdTercero, false);

        //Consultar cargos de contactos
        ConsultarContactosCargo();

        //Consultar referencias de contactos
        ConsultarContactosReferencia();

        //Consultar vinculados
        consultarVinculados(data.StrIdTercero);
        //Aqui debe mostrar el tab de movimiento

        $("#tabs_tercero_General").addClass("active");
        $("#tabs_tercero_General").click();

        $("#tabs_tercero_Tributaria").show();
        $("#tabs_tercero_Tributaria").removeClass("active");

        $("#tabs_tercero_Contactos").show();
        $("#tabs_tercero_Contactos").removeClass("active");

        $("#tabs_tercero_Parametros").show();
        $("#tabs_tercero_Parametros").removeClass("active");

        $("#tabs_tercero_Mvto").show();
        $("#tabs_tercero_Mvto").removeClass("active");

        $("#tabs_tercero_Otros").show();
        $("#tabs_tercero_Otros").removeClass("active");

        //SubTabs

        $("#tabs_tercero_content_Productos").removeClass("active");

        $("#tabs_tercero_content_Pagos").removeClass("active");

        if ($rootScope.Edicion >= 1) {

            $("#txtTercero_Sector").dxLookup({ value: data.StrSector, disabled: solo_ver });
            $("#txtTercero_Sucursal").dxLookup({ value: data.StrSucursal, disabled: solo_ver });
            $("#txtTercero_Barrio").dxLookup({ value: data.StrBarrio, disabled: solo_ver });
            $("#txtTercero_Vendedor").dxLookup({ value: data.StrVendedor, disabled: solo_ver });
            $("#txtTercero_Entidad").dxLookup({ value: data.StrEntidad, disabled: solo_ver });
            $("#txtTercero_CiudadBanco").dxLookup({ value: (data.StrCiudadBanco == 0) ? "0" : data.StrCiudadBanco, disabled: solo_ver });
            $("#txtTercero_CausaRetiro").dxLookup({ value: (data.StrCausaRetiro == 0) ? "0" : data.StrCausaRetiro, disabled: solo_ver });
            $("#txtTipo").dxLookup({ value: data.IntTipoCuenta, disabled: solo_ver });
            $("#txtTercero_CodigoBanco").dxTextBox({ value: data.StrCodigoBanco, disabled: solo_ver });
            $("#txtTercero_Cuenta").dxTextBox({ value: data.StrCuenta, disabled: solo_ver });
            $("#txtTercero_Descuento").dxNumberBox({ value: data.IntDescuento, disabled: solo_ver });
            $("#txtTercero_DocumentoAuxiliar").dxNumberBox({ value: data.IntPorGenDocAux, disabled: solo_ver });
            $("#txtTercero_Direccion2").dxTextBox({ value: data.StrDireccion2, disabled: solo_ver });
            $("#txtTercero_FechaRetiro").dxDateBox({ value: data.DatFechaRetiro, disabled: solo_ver });
            $("#txtTercero_NoManejaBaseReteIva").dxCheckBox({ value: data.IntNoManejaBasesReteIva, disabled: solo_ver });
            $("#txtTercero_NoManejaBaseReteFte").dxCheckBox({ value: data.IntNoManejaBases, disabled: solo_ver });
            $("#txtTercero_ContratoEstabilidadJuridica").dxCheckBox({ value: data.IntContratoEstabilidad, disabled: solo_ver });
            $("#TxtTerceros_Observaciones").dxTextArea({ value: data.StrOtrosDatos, disabled: solo_ver });

        }

        if ($rootScope.Edicion > 1) {
            $("#TxtTerceros_Dato1").dxTextBox({ value: data.StrDato1, disabled: solo_ver });
            $("#txtTercero_Parametro1").dxLookup({ value: data.StrParametro1, disabled: solo_ver });
        }

        //Deshabilitamos el control de cogido
        $("#txtTercero_RetenedorIca").dxCheckBox({ value: data.IntRetenedorIca, disabled: solo_ver });
        $("#txtTercero_Id").dxTextBox({ value: data.StrIdTercero, disabled: true });
        $("#txtTercero_Nombre").dxTextBox({ value: data.StrNombre });
        $("#txtTercero_PApellido").dxTextBox({ value: data.StrApellido1, disabled: solo_ver });
        $("#txtTercero_PNombre").dxTextBox({ value: data.StrNombre1, disabled: solo_ver });
        $("#txtTercero_SApellido").dxTextBox({ value: data.StrApellido2, disabled: solo_ver });
        $("#txtTercero_SNombre").dxTextBox({ value: data.StrNombre2, disabled: solo_ver });
        $("#txtTercero_NombreComercial").dxTextBox({ value: data.StrNombreComercial, disabled: solo_ver });
        $("#txtTercero_Tipo_Id").dxLookup({ value: data.StrTipoId, disabled: solo_ver });
        $("#txtTercero_TipoTercero").dxLookup({ value: data.IntTipoTercero.toString(), disabled: solo_ver });
        $("#txtTercero_Dv").dxTextBox({ value: data.IntDv });
        $("#txtTercero_Direccion").dxTextBox({ value: data.StrDireccion, disabled: solo_ver });
        $("#txtTercero_Telefono").dxNumberBox({ value: data.StrTelefono, disabled: solo_ver });
        $("#txtTercero_Celular").dxNumberBox({ value: data.StrCelular, disabled: solo_ver });
        $("#txtTercero_FechaIng").dxDateBox({ value: data.DatFechaIngreso, disabled: solo_ver });
        $("#txtTercero_Tipo_Persona").dxLookup({ value: data.IntTipoPersona.toString(), disabled: solo_ver });
        $("#txtTercero_Fax").dxNumberBox({ value: data.StrFax, disabled: solo_ver });
        $("#txtTercero_Web").dxTextBox({ value: data.StrWeb, disabled: solo_ver });
        $("#txtTercero_Ciudad").dxLookup({ value: data.StrCiudad, disabled: solo_ver });
        $("#txtTercero_Email").dxTextBox({ value: data.StrMail, disabled: solo_ver });
        $("#txtTercero_EmailFE").dxTextBox({ value: data.StrMailFE, disabled: solo_ver });
        $("#txtTercero_Actividad_Economica").dxLookup({ value: data.StrActividadEc, disabled: solo_ver });
        $("#txtTercero_CodigoPostalDIAN").dxLookup({ value: (data.StrCodPostal != null) ? data.StrCodPostal.toString() : "", disabled: solo_ver });
        $("#txtTercero_Regimen_Ventas").dxLookup({ value: (data.IntRegimen == 0) ? 0 : data.IntRegimen, disabled: solo_ver });
        $("#txtTercero_Resp05").dxCheckBox({ value: data.IntResp05, disabled: solo_ver });
        $("#txtTercero_Resp07").dxCheckBox({ value: data.IntResp07, disabled: solo_ver });
        $("#txtTercero_Resp09").dxCheckBox({ value: data.IntResp09, disabled: solo_ver });
        $("#txtTercero_Resp13").dxCheckBox({ value: data.IntGranContribuyente, disabled: solo_ver });
        $("#txtTercero_Resp15").dxCheckBox({ value: data.IntAutoRetenedor, disabled: solo_ver });
        $("#txtTercero_Resp35").dxCheckBox({ value: data.IntResp35, disabled: solo_ver });
        $("#txtTercero_Estado").dxLookup({ value: data.IntTEstado, disabled: solo_ver });
        $("#txtTercero_LineaNegocio").dxTextBox({ value: data.StrLineaNegocio, disabled: solo_ver });


        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $("#txtTercero_Tipo_Id").dxLookup("instance").focus();
        }, 500);
        $("#BtnGuardarTercero").dxButton({
            visible: !solo_ver//Se agrega este proceso para validar si el usuario le dio ver o editar
        });

        //Validar Digito verificador
        if (data.IntDv === null || data.IntDv === "" || data.IntDv === undefined) {
            LoadSwalBasic('error', 'Notificación', 'El Tercero no tiene el dígito verificador, por favor grabar para actualizar esta información', 'btn btn-danger', 'Aceptar');
            if (Datos_Tercero_Codigo != "" && Datos_Tercero_Codigo != undefined) {
                CalcularDV();
            }
        }
    }

    limpiarTercero = function () {

        $("#tabs_tercero_Mvto").hide();

        //Valores por defecto de los campos en Parámetros Generales.
        var Valores_Defecto = JSON.parse(sessionStorage.getItem("Valores_Defecto"));

        if ($rootScope.Edicion >= 1) {

            $("#txtTercero_Sector").dxLookup({ value: Valores_Defecto.TblSectoresDef, disabled: false });
            $("#txtTercero_Sucursal").dxLookup({ value: Valores_Defecto.TblSucursalesDef, disabled: false });
            $("#txtTercero_Barrio").dxLookup({ value: Valores_Defecto.TblBarriosDef, disabled: false });
            $("#txtTercero_Vendedor").dxLookup({ value: Valores_Defecto.TblVendedoresDef, disabled: false });
            $("#txtTercero_Entidad").dxLookup({ value: Valores_Defecto.TblEntidadesDef, disabled: false });
            $("#txtTercero_CiudadBanco").dxLookup({ value: Valores_Defecto.TblCiudadesDef, disabled: false });
            $("#txtTercero_CausaRetiro").dxLookup({ value: "0", disabled: false });
            $("#txtTipo").dxLookup({ value: 1, disabled: false });
            $("#txtTercero_CodigoBanco").dxTextBox({ value: "", disabled: false });
            $("#txtTercero_Cuenta").dxTextBox({ value: "", disabled: false });
            $("#txtTercero_Descuento").dxNumberBox({ value: "0", disabled: false });
            $("#txtTercero_DocumentoAuxiliar").dxNumberBox({ value: "0", disabled: false });
            $("#txtTercero_Direccion2").dxTextBox({ value: "", disabled: false });
            $("#txtTercero_FechaRetiro").dxDateBox({ value: "", disabled: false });

            $("#txtTercero_NoManejaBaseReteIva").dxCheckBox({ value: 0, disabled: false });
            $("#txtTercero_NoManejaBaseReteFte").dxCheckBox({ value: 0, disabled: false });
            $("#txtTercero_ContratoEstabilidadJuridica").dxCheckBox({ value: 0, disabled: false });
            $("#TxtTerceros_Observaciones").dxTextArea({ value: "", disabled: false });
        }

        if ($rootScope.Edicion > 1) {
            $("#TxtTerceros_Dato1").dxTextBox({ value: "", disabled: false });
            $("#txtTercero_Parametro1").dxLookup({ value: "0", disabled: false });
        }

        $("#txtTercero_RetenedorIca").dxCheckBox({ value: 0, disabled: false });
        $("#txtTercero_Id").dxTextBox({ value: "", disabled: false, });
        $("#txtTercero_Nombre").dxTextBox({ value: "" });
        $("#txtTercero_PApellido").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtTercero_PNombre").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtTercero_SApellido").dxTextBox({ value: "", disabled: false });
        $("#txtTercero_SNombre").dxTextBox({ value: "", disabled: false });
        $("#txtTercero_NombreComercial").dxTextBox({ value: "", disabled: false });
        $("#txtTercero_Tipo_Id").dxLookup({ value: Valores_Defecto.StrTerTipoIdDef, disabled: false });
        $("#txtTercero_TipoTercero").dxLookup({ value: Valores_Defecto.TblTiposDef, disabled: false });
        $("#txtTercero_Dv").dxTextBox({ value: "" });
        $("#txtTercero_Telefono").dxNumberBox({ value: Valores_Defecto.StrTerTelefonoDef, disabled: false });
        $("#txtTercero_Celular").dxNumberBox({ value: "", disabled: false });
        $("#txtTercero_FechaIng").dxDateBox({ value: now, disabled: false });
        $("#txtTercero_Tipo_Persona").dxLookup({ value: "1", disabled: false });
        $("#txtTercero_Fax").dxNumberBox({ value: "", disabled: false });
        $("#txtTercero_Web").dxTextBox({ value: "", disabled: false });
        $("#txtTercero_Ciudad").dxLookup({ value: Valores_Defecto.TblCiudadesDef, disabled: false });
        $("#txtTercero_Email").dxTextBox({ value: "", disabled: false });
        $("#txtTercero_Actividad_Economica").dxLookup({ value: "01", disabled: false });
        $("#txtTercero_CodigoPostalDIAN").dxLookup({ value: Valores_Defecto.StrTerCodPostalDef, disabled: false });
        $("#txtTercero_Regimen_Ventas").dxLookup({ value: 0, disabled: false });
        $("#txtTercero_Resp05").dxCheckBox({ value: "", disabled: false });
        $("#txtTercero_Resp07").dxCheckBox({ value: "", disabled: false });
        $("#txtTercero_Resp09").dxCheckBox({ value: "", disabled: false });
        $("#txtTercero_Resp13").dxCheckBox({ value: "", disabled: false });
        $("#txtTercero_Resp15").dxCheckBox({ value: "", disabled: false });
        $("#txtTercero_Resp35").dxCheckBox({ value: "", disabled: false });
        $("#txtTercero_Estado").dxLookup({ value: 1, disabled: false });
        $("#txtTercero_LineaNegocio").dxTextBox({ value: "", disabled: false });

        // Correo Facturación Electrónica
        if (Valores_Defecto.IntTerMailDef) {
            $("#txtTercero_EmailFE").dxTextBox({
                tabIndex: codpermiso_Terceros + 15,
                value: Valores_Defecto.StrTerMailDef,
                disabled: false,
                name: "controltxtTercero_EmailFE",
                onValueChanged: function (data) {
                    Datos_Tercero_EmailFE = data.value;
                }
            }).dxValidator({
                validationGroup: GrupoValidarTerceroGestion,
                validationRules: [{
                    type: "required",
                    message: "El Email de Factura Electrónica es requerido."
                }, {
                    type: "email",
                    message: "El Email de Factura Electrónica no tiene el formato correcto"
                }, {

                    type: "stringLength",
                    max: 200,
                    message: "El Email de Factura Electrónica no puede ser mayor a los 200 caracteres"

                }]
            });

        } else {
            $("#txtTercero_EmailFE").dxTextBox({
                tabIndex: codpermiso_Terceros + 15,
                value: Valores_Defecto.StrTerMailDef,
                disabled: false,
                name: "controltxtTercero_EmailFE",
                onValueChanged: function (data) {
                    Datos_Tercero_EmailFE = data.value;
                }
            }).dxValidator({
                validationGroup: GrupoValidarTerceroGestion,
                validationRules: [
                {
                    type: "email",
                    message: "El Email de Factura Electrónica no tiene el formato correcto"
                }, {

                    type: "stringLength",
                    max: 200,
                    message: "El Email de Factura Electrónica no puede ser mayor a los 200 caracteres"

                }]
            });
        }

        if (Valores_Defecto.IntTerDireccionDef) {
            $("#txtTercero_Direccion").dxTextBox({
                tabIndex: codpermiso_Terceros + 10,
                value: Valores_Defecto.StrTerDireccionDef,
                disabled: false,
                name: "controltxtTercero_Direccion",
                onValueChanged: function (data) {
                    Datos_Tercero_Direccion = data.value;
                }
            }).dxValidator({
                validationGroup: GrupoValidarTerceroGestion,
                validationRules: [{

                    type: "required",
                    message: "La dirección es requerida."
                },
                {
                    type: "stringLength",
                    max: 80,
                    message: "La dirección no puede ser mayor a los 80 caracteres."
                }]
            });
        } else {
            $("#txtTercero_Direccion").dxTextBox({
                tabIndex: codpermiso_Terceros + 10,
                value: Valores_Defecto.StrTerDireccionDef,
                disabled: false,
                name: "controltxtTercero_Direccion",
                onValueChanged: function (data) {
                    Datos_Tercero_Direccion = data.value;
                }
            }).dxValidator({
                validationGroup: GrupoValidarTerceroGestion,
                validationRules: [
                {
                    type: "stringLength",
                    max: 80,
                    message: "La dirección no puede ser mayor a los 80 caracteres."
                }]
            });
        }

        if (Valores_Defecto.IntTerTelefonoDef) {
            // Teléfono
            $("#txtTercero_Telefono").dxNumberBox({
                tabIndex: codpermiso_Terceros + 13,
                name: "controltxtTercero_Telefono",
                min: 0,
                onValueChanged: function (data) {
                    Datos_Tercero_StrTelefono = data.value;
                }
            }).dxValidator({
                validationGroup: GrupoValidarTerceroGestion,
                validationRules: [{
                    type: "required",
                    message: "El Teléfono es requerido."
                },
                {
                    type: "stringLength",
                    max: 80,
                    message: "El teléfono no puede ser mayor a los 80 caracteres."
                }]
            });
        } else {
            // Teléfono
            $("#txtTercero_Telefono").dxNumberBox({
                tabIndex: codpermiso_Terceros + 13,
                name: "controltxtTercero_Telefono",
                min: 0,
                onValueChanged: function (data) {
                    Datos_Tercero_StrTelefono = data.value;
                }
            }).dxValidator({
                validationGroup: GrupoValidarTerceroGestion,
                validationRules: [
                {
                    type: "stringLength",
                    max: 80,
                    message: "El teléfono no puede ser mayor a los 80 caracteres."
                }]
            });
        }

        //Validamos si el codigo postal es requerido
        if (Valores_Defecto.IntTerCodPostalDef) {
            $("#txtTercero_CodigoPostalDIAN").dxLookup({
                label: "Código Postal",
                placeholder: '',
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                onValueChanged: function (e) {
                    Datos_Tercero_CodigoPostalDIAN = e.value;

                    if (Datos_Tercero_CodigoPostalDIAN == '' || Datos_Tercero_CodigoPostalDIAN == null) {
                        $('#txtTercero_CodigoPostalDIAN').dxLookup({}).dxValidator({
                            validationGroup: GrupoValidarTerceroGestion,
                            validationRules: [{
                                type: "required",
                                message: "Códigos Postal es requerido."
                            }]
                        });
                    }
                },
                onClosed: function (e) {
                    var index = $("#txtTercero_CodigoPostalDIAN").dxLookup("instance").option().tabIndex;
                    let itemSeleccionado = e.component._options._optionManager._options.value;
                    if (itemSeleccionado) {
                        envia_foco_al_siguiente_campo(Number(index));
                        return;
                    }
                    envia_foco_al_siguiente_campo(Number(index) - 1);
                }
            }).dxValidator({
                validationGroup: GrupoValidarTerceroGestion,
                validationRules: [{
                    type: "required",
                    message: "Códigos Postal es requerido."
                }]
            });
        } else {
            $("#txtTercero_CodigoPostalDIAN").dxLookup({
                label: "Código Postal",
                placeholder: '',
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                onValueChanged: function (e) {
                    Datos_Tercero_CodigoPostalDIAN = e.value;
                },
                onClosed: function (e) {
                    var index = $("#txtTercero_CodigoPostalDIAN").dxLookup("instance").option().tabIndex;
                    envia_foco_al_siguiente_campo(Number(index));
                }
            });
        }

        setTimeout(function () {
            //Enviamos el foco a la descripción del registro
            $("input[name=controltxtTercero_Id]").focus();
        }, 100);

        Proceso = "Nuevo";
        $('.validation-summary-errors').remove();
        $("#BtnGuardarTercero").dxButton({
            visible: true//Se agrega este proceso para validar si el usuario le dio ver o editar
        });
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



    $scope.TeclaEnterTerceroTipoPersonaCtrl = function (Datos_Tercero_TipoPersona) {

        $("#txtTercero_PNombre").dxValidator({
            validationGroup: GrupoValidarTerceroGestion,
            validationRules: [{
                type: 'custom', validationCallback: function (options) {
                    var nombre = $('input:text[name=controltxtTercero_Tercero_PNombre]').val();
                    if ((Datos_Tercero_TipoPersona == '1') && (nombre == '')) {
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

        $("#tabs_tercero_Contactos").removeClass("active");
        $("#tabs_tercero_content_Contactos").removeClass("active");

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
            selection: {
                mode: 'single',
            },
            keyExpr: "IdSeguridad",
            onSelectionChanged(selectedItems) {
                const data = selectedItems.selectedRowsData[0];
                if (data) {
                    console.log(data.Transaccion);
                    console.log(data.Documento);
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




        // Obtener información de la grid Movimientos
        function ObtenerMovimientos(idTercero) {
            Movimientos_Storage = [];
            $("#tabs_tercero_content_Productos").addClass("active");
            SrvTerceros.ObtenerMovimientos(idTercero).then(function (response) {
                AlmacenMovimientos = new DevExpress.data.ArrayStore({
                    key: "IdSeguridad",
                    data: response
                });

                //Cargar Grid gridTerceros
                $("#gridTercerosMvto").dxDataGrid({
                    selection: {
                        mode: 'single',
                    },
                    dataSource:
                    {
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

                            if (options.column.dataField == "Valor" || options.column.dataField == "Iva" || options.column.dataField == "Total") {
                                if (fieldData != undefined) {
                                    var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                    options.cellElement.html(resultado);
                                }
                            }
                        } catch (error) {
                        }

                    },
                    onSelectionChanged(selectedItems) {
                        const data = selectedItems.selectedRowsData[0];
                        if (data) {
                            ObtenerProductos(data.Transaccion, data.Documento);
                            ObtenerPagos(data.Transaccion, data.Documento);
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
                        //dataType: "decimal",
                        alignment: 'right',

                    }, {

                        caption: "Iva",
                        dataField: "Iva",
                        //dataType: "decimal",
                        alignment: 'right',

                    }, {

                        caption: "Total",
                        dataField: "Total",
                        //dataType: "decimal",
                        alignment: 'right',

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
            //onToolbarPreparing: function (e) {
            //	var dataGrid = e.component;

            //	e.toolbarOptions.items.unshift({

            //		location: "after",
            //		widget: "dxButton",
            //		options: {
            //			icon: "refresh", elementAttr: { title: "Actualizar" },
            //			onClick: function () {
            //				ObtenerProductos(idTercero);
            //			}
            //		}
            //	})
            //},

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
    function ObtenerProductos(transaccion, documento) {
        Productos_Storage = [];

        SrvTerceros.ObtenerProductos(transaccion, documento).then(function (response) {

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

                        if (options.column.dataField == "valor" || options.column.dataField == "cantidad" || options.column.dataField == "costo") {
                            if (fieldData != undefined) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }
                    } catch (error) {
                    }

                },
                //onToolbarPreparing: function (e) {
                //	var dataGrid = e.component;

                //	e.toolbarOptions.items.unshift({

                //		location: "after",
                //		widget: "dxButton",
                //		options: {
                //			icon: "refresh", elementAttr: { title: "Actualizar" },
                //			onClick: function () {
                //				ObtenerProductos(transaccion, documento);
                //			}
                //		}
                //	})
                //},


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
                            //dataType: "int",
                            alignment: 'right',

                        }, {
                            caption: "Valor",
                            dataField: "valor",
                            //dataType: "decimal"
                            alignment: 'right',

                        }, {

                            caption: "Costo",
                            dataField: "costo",
                            //dataType: "decimal"
                            alignment: 'right',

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
            //onToolbarPreparing: function (e) {
            //	var dataGrid = e.component;

            //	e.toolbarOptions.items.unshift({

            //		location: "after",
            //		widget: "dxButton",
            //		options: {
            //			icon: "refresh", elementAttr: { title: "Actualizar" },
            //			onClick: function () {
            //				ObtenerPagos(idTercero);
            //			}
            //		}
            //	})
            //},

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
    function ObtenerPagos(transaccion, documento) {
        Pagos_Storage = [];

        SrvTerceros.ObtenerPagos(transaccion, documento).then(function (response) {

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

                        if (options.column.dataField == "valor") {
                            if (fieldData != undefined) {
                                var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                                options.cellElement.html(resultado);
                            }
                        }
                    } catch (error) {
                    }

                },
                //onToolbarPreparing: function (e) {
                //	var dataGrid = e.component;

                //	e.toolbarOptions.items.unshift({

                //		location: "after",
                //		widget: "dxButton",
                //		options: {
                //			icon: "refresh", elementAttr: { title: "Actualizar" },
                //			onClick: function () {
                //				ObtenerPagos(transaccion, documento);
                //			}
                //		}
                //	})
                //},


                columns: [

                     {
                         caption: "Transacción",
                         dataField: "transaccion",
                         //dataType: "int"

                     }, {

                         caption: "Descripción",
                         dataField: "descripcion",
                         dataType: "string"

                     }, {
                         caption: "Documento",
                         dataField: "documento",
                         dataType: "string"

                     }, {
                         caption: "Fecha",
                         dataField: "fecha",
                         dataType: "datetime",
                         format: "yyyy-MM-dd"

                     }, {

                         caption: "Concepto",
                         dataField: "concepto",
                         dataType: "int"

                     }, {

                         caption: "Valor",
                         dataField: "valor",
                         //dataType: "decimal"
                         alignment: 'right',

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
    angular.element('#GestionTercerosController').scope().TeclaEnterTerceroTipoPersonaCtrl(Datos_Tercero_TipoPersona);
}

const listaPerfiles = [{
    ID: 0,
    Descripcion: 'Ninguno',
}, {
    ID: 1,
    Descripcion: 'DPP',
}, {
    ID: 2,
    Descripcion: 'DPS',
}, {
    ID: 3,
    Descripcion: 'Tecnico',
}, {
    ID: 4,
    Descripcion: 'Contacto Soporte',
}];

const tipo_tercero_cuenta = [{
    ID: 1,
    Descripcion: 'Corriente',
}, {
    ID: 2,
    Descripcion: 'Ahorros',
}, {
    ID: 3,
    Descripcion: 'Virtual',
}];

//Gestionar consulta y edición
function TercerosIrAConsulta() {
    $("#PnlGridTerceros").show();
    $("#PnlGestionTerceros").hide();
}

function TercerosIrAGestion() {
    $("#PnlGridTerceros").hide();
    $("#PnlGestionTerceros").show();
}