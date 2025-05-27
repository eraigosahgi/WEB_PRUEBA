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
Datos_Tercero_Codigo = "",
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
Datos_Tercero_Observaciones,
Datos_Tercero_StrDato0 = "",
Datos_Tercero_StrDato1 = "",
Datos_Tercero_StrDato2 = "",
Datos_Tercero_StrDato3 = "",
Datos_Tercero_StrDato4 = "",
Datos_Tercero_StrDato5 = "",
Datos_Tercero_StrDato6 = "",
Datos_Tercero_StrDato7 = "",
Datos_Tercero_StrContactoTecnico1 = "",
Datos_Tercero_StrContactoTecnico2 = "",
Datos_Tercero_StrRepLegal = "",
Datos_Tercero_StrContactoComercal = "",
Datos_Tercero_StrContactoCartera = "",
Datos_Tercero_StrEan = "",
Datos_Tercero_IntDato1 = 0,
Datos_Tercero_IntDato2 = 0,
Datos_Tercero_StrRepresentante = "0",
Datos_Tercero_StrProvTecnologico = "0",
Datos_Tercero_StrParametro1 = "0",
Datos_Tercero_StrParametro2 = "0",
Datos_Tercero_StrParametro3 = "0",
Datos_Tercero_StrParametro4 = "0",
Datos_Tercero_StrParametro5 = "0",
Datos_Tercero_Estado,
Datos_Tercero_LineaNegocio = "",
Datos_Tercero_RetenedorIca = 0,
Datos_Tercero_NoManejaBaseReteIva = 0,
Datos_Tercero_NoManejaBaseReteFte = 0,
Datos_Tercero_ContratoEstabilidadJuridica = 0,
Datos_Tercero_ActividadEconomicaTercero = "",
Datos_Tercero_CodigoBanco = "",
Datos_Tercero_Cuenta = "",
Datos_Tercero_Direccion2 = "",
Datos_Tercero_Tipo = "",
Datos_Tercero_Descuento = 0,
Datos_Tercero_DocumentoAuxiliar = 0,
Datos_Tercero_Cupo = 0,
Datos_Tercero_Plazo = 0,
Datos_Tercero_DiasGracia = 0,
Datos_Tercero_BloqueaCupo = 0,
Datos_Tercero_CodigoPostalDIAN,
Datos_Tercero_CausaRetiro,
Datos_Tercero_RegimenVentas,
Datos_Tercero_LineaNegocio = "",
Datos_Tercero_IdSeguridad = "",
txt_hgi_Tercero_FechaIng = new Date().toDateString(),
txt_hgi_txtTercero_FechaRe = null,
Datos_Tercero_StrCategoriaPuntos = "0";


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

		        Editar = (Editar == true || Editar == "inline-block") ? "inline-block" : "none";
		        Eliminar = (Eliminar == true || Eliminar == "inline-block") ? "inline-block" : "none";

		        $("<div style='display: flex; justify-content: space-around; flex-wrap: nowrap;'>")
                    .append(
                        $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:inline-block' title='Ver' class='dx-link dx-link-edit dx-icon-info dx-ver-gestion'></a>&nbsp;&nbsp; ").dxButton({
                            elementAttr: { title: "Ver" },
                            onClick: function () {
                                TercerosIrAGestion();
                                $rootScope.editarTercero(options.data, true);
                            }
                        }).removeClass("dx-button dx-button-normal dx-widget")
                    )
                    .append(
                        $("<a style='scale: 1.2; text-decoration: none; margin-right:10px; display:" + Editar + " ' title='Editar' class='dx-link dx-link-edit dx-icon-edit' ></a>&nbsp;&nbsp; ").dxButton({
                            elementAttr: { title: "Editar" },
                            onClick: function () {
                                TercerosIrAGestion();
                                $rootScope.editarTercero(options.data);
                            }
                        }).removeClass("dx-button dx-button-normal dx-widget")
                    )
                    .append(
                        $("<a style='scale: 1.2; text-decoration: none; display:" + Eliminar + "' class='dx-link dx-link-delete dx-icon-trash dx-eliminar-gestion'></a>&nbsp;&nbsp;").dxButton({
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

app.controller('GestionTercerosController', function GestionTercerosController($scope, $rootScope, $location, SrvTerceros, SrvContactos, SrvComboTabla, SrvListaGenerica, SrvDatosFijos, SrvSectores, SrvTiposTerceros, SrvSucursales, SrvBarrios, SrvVendedores, SrvEntidadesFinancieras, SrvCiudades, SrvCausas, SrvTerParametro1, SrvParametrosGenerales, SrvDocumentos) {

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
                    $("#txtTercero_LineaNegocio").dxTextBox({ tabIndex: codpermiso_Terceros + 23 });
                    $("#txtTercero_CodigoPostalDIAN").dxLookup({ tabIndex: codpermiso_Terceros + 24 });
                    $("#txtTercero_Direccion2").dxTextBox({ tabIndex: codpermiso_Terceros + 25 });
                    $("#txtTercero_Estado").dxLookup({ tabIndex: codpermiso_Terceros + 26 });
                    $("#txtTercero_CausaRetiro").dxLookup({ tabIndex: codpermiso_Terceros + 27 });
                    $("#txtTercero_FechaRetiro").dxDateBox({ tabIndex: codpermiso_Terceros + 28 });
                    $("#txtTercero_Regimen_Ventas").dxLookup({ tabIndex: codpermiso_Terceros + 29 });
                    $("#txtTercero_Resp05").dxCheckBox({ tabIndex: codpermiso_Terceros + 30 });
                    $("#txtTercero_Resp07").dxCheckBox({ tabIndex: codpermiso_Terceros + 31 });
                    $("#txtTercero_Resp09").dxCheckBox({ tabIndex: codpermiso_Terceros + 32 });
                    $("#txtTercero_Resp13").dxCheckBox({ tabIndex: codpermiso_Terceros + 33 });
                    $("#txtTercero_Resp15").dxCheckBox({ tabIndex: codpermiso_Terceros + 34 });
                    $("#txtTercero_Resp35").dxCheckBox({ tabIndex: codpermiso_Terceros + 35 });
                    $("#txtTercero_RetenedorIca").dxCheckBox({ tabIndex: codpermiso_Terceros + 36 });
                    $("#txtTercero_NoManejaBaseReteIva").dxCheckBox({ tabIndex: codpermiso_Terceros + 37 });
                    $("#txtTercero_NoManejaBaseReteFte").dxCheckBox({ tabIndex: codpermiso_Terceros + 38 });
                    $("#txtTercero_ContratoEstabilidadJuridica").dxCheckBox({ tabIndex: codpermiso_Terceros + 39 });
                    $("#txtTercero_Actividad_Economica").dxLookup({ tabIndex: codpermiso_Terceros + 40 });
                    $("#TxtTerceros_Observaciones").dxTextArea({ tabIndex: codpermiso_Terceros + 41 });
                    $("#txtTercero_Cuenta").dxTextBox({ tabIndex: codpermiso_Terceros + 42 });
                    $("#txtTipo").dxLookup({ tabIndex: codpermiso_Terceros + 43 });
                    $("#txtTercero_Entidad").dxLookup({ tabIndex: codpermiso_Terceros + 44 });
                    $("#txtTercero_CiudadBanco").dxLookup({ tabIndex: codpermiso_Terceros + 45 });
                    $("#txtTercero_CodigoBanco").dxTextBox({ tabIndex: codpermiso_Terceros + 46 });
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
                $("#txtTercero_LineaNegocio").dxTextBox({ tabIndex: codpermiso_Terceros + 23 });

                //Condiciones comerciales
                $("#txtTercero_Descuento").dxNumberBox({ tabIndex: codpermiso_Terceros + 24 });
                $("#txtTercero_DocumentoAuxiliar").dxNumberBox({ tabIndex: codpermiso_Terceros + 25 });
                $("#txtTercero_Cupo").dxNumberBox({ tabIndex: codpermiso_Terceros + 26 });
                $("#txtTercero_BloqueaCupo").dxCheckBox({ tabIndex: codpermiso_Terceros + 27 });
                $("#txtTercero_Plazo").dxNumberBox({ tabIndex: codpermiso_Terceros + 28 });
                $("#txtTercero_DiasGracia").dxNumberBox({ tabIndex: codpermiso_Terceros + 29 });

                $("#txtTercero_CodigoPostalDIAN").dxLookup({ tabIndex: codpermiso_Terceros + 30 });
                $("#txtTercero_Direccion2").dxTextBox({ tabIndex: codpermiso_Terceros + 31 });
                $("#txtTercero_Estado").dxLookup({ tabIndex: codpermiso_Terceros + 32 });
                $("#txtTercero_CausaRetiro").dxLookup({ tabIndex: codpermiso_Terceros + 33 });
                $("#txtTercero_FechaRetiro").dxDateBox({ tabIndex: codpermiso_Terceros + 34 });
                //$("#txtTercero_Marcado").dxCheckBox({ tabIndex: 34 });
                //$("#txtTercero_ActualizaNombre").dxCheckBox({ tabIndex: 35 });
                //$("#txtTercero_SMS").dxCheckBox({ tabIndex: 36 });
                //$("#txtTercero_EmailHabeasData").dxCheckBox({ tabIndex: 37 });
                //$("#txtTercero_TelefonoHabeasData").dxCheckBox({ tabIndex: 38 });
                //$("#txtTercero_DireccionHabeasData").dxCheckBox({ tabIndex: 39 });
                $("#txtTercero_Regimen_Ventas").dxLookup({ tabIndex: codpermiso_Terceros + 35 });
                //$("#txtTercero_Regimen_Fiscal").dxSelectBox({ tabIndex: 41 });
                $("#txtTercero_Resp05").dxCheckBox({ tabIndex: codpermiso_Terceros + 36 });
                $("#txtTercero_Resp07").dxCheckBox({ tabIndex: codpermiso_Terceros + 37 });
                $("#txtTercero_Resp09").dxCheckBox({ tabIndex: codpermiso_Terceros + 38 });
                $("#txtTercero_Resp13").dxCheckBox({ tabIndex: codpermiso_Terceros + 39 });
                $("#txtTercero_Resp15").dxCheckBox({ tabIndex: codpermiso_Terceros + 40 });
                $("#txtTercero_Resp35").dxCheckBox({ tabIndex: codpermiso_Terceros + 41 });
                $("#txtTercero_RetenedorIca").dxCheckBox({ tabIndex: codpermiso_Terceros + 42 });
                $("#txtTercero_NoManejaBaseReteIva").dxCheckBox({ tabIndex: codpermiso_Terceros + 43 });
                $("#txtTercero_NoManejaBaseReteFte").dxCheckBox({ tabIndex: codpermiso_Terceros + 44 });
                $("#txtTercero_ContratoEstabilidadJuridica").dxCheckBox({ tabIndex: codpermiso_Terceros + 45 });
                $("#txtTercero_Actividad_Economica").dxLookup({ tabIndex: codpermiso_Terceros + 46 });
                $("#TxtTerceros_Observaciones").dxTextArea({ tabIndex: codpermiso_Terceros + 47 });
                $("#txtTercero_Cuenta").dxTextBox({ tabIndex: codpermiso_Terceros + 48 });
                $("#txtTipo").dxLookup({ tabIndex: codpermiso_Terceros + 49 });
                $("#txtTercero_Entidad").dxLookup({ tabIndex: codpermiso_Terceros + 50 });
                $("#txtTercero_CiudadBanco").dxLookup({ tabIndex: codpermiso_Terceros + 51 });
                $("#txtTercero_CodigoBanco").dxTextBox({ tabIndex: codpermiso_Terceros + 52 });
                $("#TxtTerceros_StrDato0").dxTextBox({ tabIndex: codpermiso_Terceros + 53 });
                $("#TxtTerceros_StrDato1").dxTextBox({ tabIndex: codpermiso_Terceros + 54 });
                $("#TxtTerceros_StrDato2").dxTextBox({ tabIndex: codpermiso_Terceros + 55 });
                $("#TxtTerceros_StrDato3").dxTextBox({ tabIndex: codpermiso_Terceros + 56 });
                $("#TxtTerceros_StrDato4").dxTextBox({ tabIndex: codpermiso_Terceros + 57 });
                $("#TxtTerceros_StrDato5").dxTextBox({ tabIndex: codpermiso_Terceros + 58 });
                $("#TxtTerceros_StrDato6").dxTextBox({ tabIndex: codpermiso_Terceros + 59 });
                $("#TxtTerceros_StrDato7").dxTextBox({ tabIndex: codpermiso_Terceros + 60 });
                $("#TxtTerceros_StrContactoTecnico1").dxTextBox({ tabIndex: codpermiso_Terceros + 61 });
                $("#TxtTerceros_StrContactoTecnico2").dxTextBox({ tabIndex: codpermiso_Terceros + 62 });
                $("#TxtTerceros_StrRepLegal").dxTextBox({ tabIndex: codpermiso_Terceros + 63 });
                $("#TxtTerceros_StrContactoComercal").dxTextBox({ tabIndex: codpermiso_Terceros + 64 });
                $("#TxtTerceros_StrContactoCartera").dxTextBox({ tabIndex: codpermiso_Terceros + 65 });
                $("#TxtTerceros_StrEan").dxTextBox({ tabIndex: codpermiso_Terceros + 66 });
                $("#TxtTerceros_IntDato1").dxNumberBox({ tabIndex: codpermiso_Terceros + 67 });
                $("#TxtTerceros_IntDato2").dxNumberBox({ tabIndex: codpermiso_Terceros + 68 });
                $("#txtTercero_StrRepresentante").dxLookup({ tabIndex: codpermiso_Terceros + 69 });
                $("#txtTercero_StrProvTecnologico").dxLookup({ tabIndex: codpermiso_Terceros + 70 });
                $("#txtTercero_StrParametro1").dxLookup({ tabIndex: codpermiso_Terceros + 71 });
                $("#txtTercero_StrParametro2").dxLookup({ tabIndex: codpermiso_Terceros + 72 });
                $("#txtTercero_StrParametro3").dxLookup({ tabIndex: codpermiso_Terceros + 73 });
                $("#txtTercero_StrParametro4").dxLookup({ tabIndex: codpermiso_Terceros + 74 });
                $("#txtTercero_StrParametro5").dxLookup({ tabIndex: codpermiso_Terceros + 75 });
                $("#BtnGuardarTercero").dxButton({ tabIndex: codpermiso_Terceros + 76 });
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

            if (Datos_Tercero_Codigo != "" && Datos_Tercero_Codigo != undefined && Datos_Tercero_Codigo.length <= 50) {
                CalcularDV();
                $("#BtnTercero_ConsultaDatosDian").dxButton({ disabled: false })

            } else {
                $("#BtnTercero_ConsultaDatosDian").dxButton({ disabled: true })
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
                        min: 0,
                        message: "El número de identificación no puede ser mayor a 50 digitos."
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
    $("#txtTercero_Telefono").dxTextBox({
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
    $("#txtTercero_Fax").dxTextBox({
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

    //***** CONDICIONES COMERCIALES *****//
    //Campo Descuento 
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

    //Campo Documento Auxiliar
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

    $("#txtTercero_Cupo").dxNumberBox({
        label: "Cupo",
        tabIndex: codpermiso_Terceros + 100,
        value: 0,
        min: 0,
        format: {
            type: "fixedPoint",
            precision: ptro_gen_cantidad_decimales,
        },
        onValueChanged: function (data) {
            Datos_Tercero_Cupo = data.value;
        }
    });

    $("#txtTercero_BloqueaCupo").dxCheckBox({
        tabIndex: codpermiso_Terceros + 100,
        value: false,
        text: 'No Bloquea x Cupo',
        onValueChanged: function (data) {
            Datos_Tercero_BloqueaCupo = (data.value) ? 1 : 0;
        }
    });

    $("#txtTercero_Plazo").dxNumberBox({
        label: "Plazo",
        tabIndex: codpermiso_Terceros + 100,
        value: 0,
        min: 0,
        onValueChanged: function (data) {
            Datos_Tercero_Plazo = data.value;
        }
    });

    $("#txtTercero_DiasGracia").dxNumberBox({
        label: "Dias de gracia",
        tabIndex: codpermiso_Terceros + 100,
        value: 0,
        min: 0,
        onValueChanged: function (data) {
            Datos_Tercero_DiasGracia = data.value;
        }
    });

    //***** FIN CONDICIONES COMERCIALES *****//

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

    //Pestaña Parametros
    $("#TxtTerceros_Observaciones").dxTextArea({
        label: "Observaciones",
        tabIndex: codpermiso_Terceros + 20,
        name: "control_Observaciones",
        onValueChanged: function (data) {
            Datos_Tercero_Observaciones = data.value;
        },
    });

    $("#TxtTerceros_StrDato0").dxTextBox({
        label: (Valores_Defecto.StrTerceroDato0 == "" || Valores_Defecto.StrTerceroDato0 == null) ? "Dato 0" : Valores_Defecto.StrTerceroDato0,
        onValueChanged: function (data) {
            Datos_Tercero_StrDato0 = data.value;
        },
    });

    $("#TxtTerceros_StrDato1").dxTextBox({
        label: (Valores_Defecto.StrTerceroDato1 == "" || Valores_Defecto.StrTerceroDato1 == null) ? "Dato 1" : Valores_Defecto.StrTerceroDato1,
        onValueChanged: function (data) {
            Datos_Tercero_StrDato1 = data.value;
        },
    });

    $("#TxtTerceros_StrDato2").dxTextBox({
        label: (Valores_Defecto.StrTerceroDato2 == "" || Valores_Defecto.StrTerceroDato2 == null) ? "Dato 2" : Valores_Defecto.StrTerceroDato2,
        onValueChanged: function (data) {
            Datos_Tercero_StrDato2 = data.value;
        },
    });

    $("#TxtTerceros_StrDato3").dxTextBox({
        label: (Valores_Defecto.StrTerceroDato3 == "" || Valores_Defecto.StrTerceroDato3 == null) ? "Dato 3" : Valores_Defecto.StrTerceroDato3,
        onValueChanged: function (data) {
            Datos_Tercero_StrDato3 = data.value;
        },
    });

    $("#TxtTerceros_StrDato4").dxTextBox({
        label: (Valores_Defecto.StrTerceroDato4 == "" || Valores_Defecto.StrTerceroDato4 == null) ? "Dato 4" : Valores_Defecto.StrTerceroDato4,
        onValueChanged: function (data) {
            Datos_Tercero_StrDato4 = data.value;
        },
    });

    $("#TxtTerceros_StrDato5").dxTextBox({
        label: (Valores_Defecto.StrTerceroDato5 == "" || Valores_Defecto.StrTerceroDato5 == null) ? "Dato 5" : Valores_Defecto.StrTerceroDato5,
        onValueChanged: function (data) {
            Datos_Tercero_StrDato5 = data.value;
        },
    });

    $("#TxtTerceros_StrDato6").dxTextBox({
        label: (Valores_Defecto.StrTerceroDato6 == "" || Valores_Defecto.StrTerceroDato6 == null) ? "Dato 6" : Valores_Defecto.StrTerceroDato6,
        onValueChanged: function (data) {
            Datos_Tercero_StrDato6 = data.value;
        },
    });

    $("#TxtTerceros_StrDato7").dxTextBox({
        label: (Valores_Defecto.StrTerceroDato7 == "" || Valores_Defecto.StrTerceroDato7 == null) ? "Dato 7" : Valores_Defecto.StrTerceroDato7,
        onValueChanged: function (data) {
            Datos_Tercero_StrDato7 = data.value;
        },
    });

    $("#TxtTerceros_StrContactoTecnico1").dxTextBox({
        label: (Valores_Defecto.StrNombreContactoTecnico1 == "" || Valores_Defecto.StrNombreContactoTecnico1 == null) ? "Tecnico 1" : Valores_Defecto.StrNombreContactoTecnico1,
        onValueChanged: function (data) {
            Datos_Tercero_StrContactoTecnico1 = data.value;
        },
    });

    $("#TxtTerceros_StrContactoTecnico2").dxTextBox({
        label: (Valores_Defecto.StrNombreContactoTecnico2 == "" || Valores_Defecto.StrNombreContactoTecnico2 == null) ? "Tecnico 2" : Valores_Defecto.StrNombreContactoTecnico2,
        onValueChanged: function (data) {
            Datos_Tercero_StrContactoTecnico2 = data.value;
        },
    });

    $("#TxtTerceros_StrRepLegal").dxTextBox({
        label: (Valores_Defecto.StrNombreContactoTecnico3 == "" || Valores_Defecto.StrNombreContactoTecnico3 == null) ? "Tecnico 3" : Valores_Defecto.StrNombreContactoTecnico3,
        onValueChanged: function (data) {
            Datos_Tercero_StrRepLegal = data.value;
        },
    });

    $("#TxtTerceros_StrContactoComercal").dxTextBox({
        label: (Valores_Defecto.StrNombreContactoTecnico4 == "" || Valores_Defecto.StrNombreContactoTecnico4 == null) ? "Tecnico 4" : Valores_Defecto.StrNombreContactoTecnico4,
        onValueChanged: function (data) {
            Datos_Tercero_StrContactoComercal = data.value;
        },
    });

    $("#TxtTerceros_StrContactoCartera").dxTextBox({
        label: (Valores_Defecto.StrNombreContactoTecnico5 == "" || Valores_Defecto.StrNombreContactoTecnico5 == null) ? "Tecnico 5" : Valores_Defecto.StrNombreContactoTecnico5,
        onValueChanged: function (data) {
            Datos_Tercero_StrContactoCartera = data.value;
        },
    });

    $("#TxtTerceros_StrEan").dxTextBox({
        label: "Código EAN",
        onValueChanged: function (data) {
            Datos_Tercero_StrEan = data.value;
        },
    });

    $("#TxtTerceros_IntDato1").dxNumberBox({
        label: (Valores_Defecto.StrTerceroDatoN1 == "" || Valores_Defecto.StrTerceroDatoN1 == null) ? "Dato N1" : Valores_Defecto.StrTerceroDatoN1,
        onValueChanged: function (data) {
            Datos_Tercero_IntDato1 = data.value;
        },
    });

    $("#TxtTerceros_IntDato2").dxNumberBox({
        label: (Valores_Defecto.StrTerceroDatoN2 == "" || Valores_Defecto.StrTerceroDatoN2 == null) ? "Dato N2" : Valores_Defecto.StrTerceroDatoN2,
        onValueChanged: function (data) {
            Datos_Tercero_IntDato2 = data.value;
        },
    });

    CargarListaLookup("/api/Terceros/Obtener?valida_permiso=false", "txtTercero_StrRepresentante", "", "StrIdTercero", "StrNombre", 38);
    $("#txtTercero_StrRepresentante").dxLookup({
        label: "Rep. Legal",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_StrRepresentante = e.value;

            if (Datos_Tercero_StrRepresentante == '' || Datos_Tercero_StrRepresentante == null) {
                $('#txtTercero_StrRepresentante').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: "Rep. Legal requerido."
                    }]
                });
            }
        },
        onClosed: function (e) {
            var index = $("#txtTercero_StrRepresentante").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
    });

    CargarListaLookup("/api/ProvTecnologico/ConsultarNew?valida_permiso=false", "txtTercero_StrProvTecnologico", "", "StrNit", "StrDescripcion", codpermiso_Terceros + 38);
    $("#txtTercero_StrProvTecnologico").dxLookup({
        label: "P. Tecnológico",
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_StrProvTecnologico = e.value;

            if (Datos_Tercero_StrProvTecnologico == '' || Datos_Tercero_StrProvTecnologico == null) {
                $('#txtTercero_StrProvTecnologico').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: "P. Tecnológico requerido."
                    }]
                });
            }
        },
        onClosed: function (e) {
            var index = $("#txtTercero_StrProvTecnologico").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
    });

    //Campo Parametro 1 Tercero
    CargarListaLookup("/api/TerParametro1/ConsultarNew?valida_permiso=false", "txtTercero_StrParametro1", "", "StrIdParametro", "StrDescripcion", codpermiso_Terceros + 38);
    $("#txtTercero_StrParametro1").dxLookup({
        label: (Valores_Defecto.StrTerceroParametro1 == "" || Valores_Defecto.StrTerceroParametro1 == null) ? "Parametro 1" : Valores_Defecto.StrTerceroParametro1,
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_StrParametro1 = e.value;

            if (Datos_Tercero_StrParametro1 == '' || Datos_Tercero_StrParametro1 == null) {
                $('#txtTercero_StrParametro1').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: ((Valores_Defecto.StrTerceroParametro1 == "" || Valores_Defecto.StrTerceroParametro1 == null) ? "Parametro 1" : Valores_Defecto.StrTerceroParametro1) + " requerido."
                    }]
                });
            }
        },
        onClosed: function (e) {
            var index = $("#txtTercero_StrParametro1").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
    });

    CargarListaLookup("/api/Parametro2Terceros/ConsultarNew?valida_permiso=false", "txtTercero_StrParametro2", "", "StrIdParametro", "StrDescripcion", codpermiso_Terceros + 39);
    $("#txtTercero_StrParametro2").dxLookup({
        label: (Valores_Defecto.StrTerceroParametro2 == "" || Valores_Defecto.StrTerceroParametro2 == null) ? "Parametro 2" : Valores_Defecto.StrTerceroParametro2,
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_StrParametro2 = e.value;

            if (Datos_Tercero_StrParametro2 == '' || Datos_Tercero_StrParametro2 == null) {
                $('#txtTercero_StrParametro2').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: ((Valores_Defecto.StrTerceroParametro2 == "" || Valores_Defecto.StrTerceroParametro2 == null) ? "Parametro 2" : Valores_Defecto.StrTerceroParametro2) + " requerido."
                    }]
                });
            }
        },
        onClosed: function (e) {
            var index = $("#txtTercero_StrParametro2").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
    });


    CargarListaLookup("/api/TerParametro3/ConsultarNew?valida_permiso=false", "txtTercero_StrParametro3", "", "StrIdParametro", "StrDescripcion", codpermiso_Terceros + 40);
    $("#txtTercero_StrParametro3").dxLookup({
        label: (Valores_Defecto.StrTerceroParametro3 == "" || Valores_Defecto.StrTerceroParametro3 == null) ? "Parametro 3" : Valores_Defecto.StrTerceroParametro3,
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_StrParametro3 = e.value;

            if (Datos_Tercero_StrParametro3 == '' || Datos_Tercero_StrParametro3 == null) {
                $('#txtTercero_StrParametro3').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: ((Valores_Defecto.StrTerceroParametro3 == "" || Valores_Defecto.StrTerceroParametro3 == null) ? "Parametro 3" : Valores_Defecto.StrTerceroParametro3) + " requerido."
                    }]
                });
            }
        },
        onClosed: function (e) {
            var index = $("#txtTercero_StrParametro3").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
    });


    CargarListaLookup("/api/TerParametro4/ConsultarNew?valida_permiso=false", "txtTercero_StrParametro4", "", "StrIdParametro", "StrDescripcion", codpermiso_Terceros + 41);
    $("#txtTercero_StrParametro4").dxLookup({
        label: (Valores_Defecto.StrTerceroParametro4 == "" || Valores_Defecto.StrTerceroParametro4 == null) ? "Parametro 4" : Valores_Defecto.StrTerceroParametro4,
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_StrParametro4 = e.value;

            if (Datos_Tercero_StrParametro4 == '' || Datos_Tercero_StrParametro4 == null) {
                $('#txtTercero_StrParametro4').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: ((Valores_Defecto.StrTerceroParametro4 == "" || Valores_Defecto.StrTerceroParametro4 == null) ? "Parametro 4" : Valores_Defecto.StrTerceroParametro4) + " requerido."
                    }]
                });
            }
        },
        onClosed: function (e) {
            var index = $("#txtTercero_StrParametro4").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
    });


    CargarListaLookup("/api/TerParametro5/ConsultarNew?valida_permiso=false", "txtTercero_StrParametro5", "", "StrIdParametro", "StrDescripcion", codpermiso_Terceros + 42);
    $("#txtTercero_StrParametro5").dxLookup({
        label: (Valores_Defecto.StrTerceroParametro5 == "" || Valores_Defecto.StrTerceroParametro5 == null) ? "Parametro 5" : Valores_Defecto.StrTerceroParametro5,
        placeholder: '',
        dropDownOptions: {
            hideOnOutsideClick: true,
            showTitle: true,
        },
        onValueChanged: function (e) {
            Datos_Tercero_StrParametro5 = e.value;

            if (Datos_Tercero_StrParametro5 == '' || Datos_Tercero_StrParametro5 == null) {
                $('#txtTercero_StrParametro5').dxLookup({}).dxValidator({
                    validationGroup: GrupoValidarTerceroGestion,
                    validationRules: [{
                        type: "required",
                        message: ((Valores_Defecto.StrTerceroParametro5 == "" || Valores_Defecto.StrTerceroParametro5 == null) ? "Parametro 3" : Valores_Defecto.StrTerceroParametro5) + " requerido."
                    }]
                });
            }
        },
        onClosed: function (e) {
            var index = $("#txtTercero_StrParametro5").dxLookup("instance").option().tabIndex;
            envia_foco_al_siguiente_campo(Number(index));
        }
    }).dxValidator({
        validationGroup: GrupoValidarTerceroGestion,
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
            Datos_Tercero_ActividadEconomicaTercero = e.value;

            if (Datos_Tercero_ActividadEconomicaTercero == '' || Datos_Tercero_ActividadEconomicaTercero == null) {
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
            message: "Actividad Económica requerido."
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

            if (Datos_Tercero_Codigo == "" || Datos_Tercero_Codigo == undefined || Datos_Tercero_Codigo.length > 50) {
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
                        min: 0,
                        message: "El número de identificación no puede ser mayor a 50 digitos."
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

    $("#BtnTercero_ConsultaDatosDian").dxButton({
        icon: "search",
        text: "Consulta Dian",
        type: "normal",
        onClick: function (e) {

            const idValidator = $("#txtTercero_Id").dxValidator("instance");
            const tipoDocValidator = $("#txtTercero_Tipo_Id").dxValidator("instance");

            const idResult = idValidator.validate();
            const tipoDocResult = tipoDocValidator.validate();

            if (idResult.isValid && tipoDocResult.isValid) {
                SrvTerceros.ObtenerDatosDian(Datos_Tercero_Codigo, Datos_Tercero_TipoIden).then(function (response) {
                    descomponerNombre(response.RazonSocial)
                    $("#txtTercero_Email").dxTextBox({ value: response.EmailAdmin });
                    $("#txtTercero_EmailFE").dxTextBox({ value: response.EmailAdmin });
                });
            }
        }
    });

    function descomponerNombre(razonSocial) {
        const partes = razonSocial.trim().split(" ");

        if (partes.length > 0 && partes.length < 5) {
            const primerApellido = partes[0] || "";
            const segundoApellido = partes[1] || "";
            const primerNombre = partes[2] || "";
            const segundoNombre = partes[3] || "";

            $("#txtTercero_PApellido").dxTextBox({ value: primerApellido });
            $("#txtTercero_SApellido").dxTextBox({ value: segundoApellido });
            $("#txtTercero_PNombre").dxTextBox({ value: primerNombre });
            $("#txtTercero_SNombre").dxTextBox({ value: segundoNombre });
        } else {
            $("#txtTercero_PApellido").dxTextBox({ value: razonSocial });
            $("#txtTercero_SApellido").dxTextBox({ value: "" });
            $("#txtTercero_PNombre").dxTextBox({ value: "" });
            $("#txtTercero_SNombre").dxTextBox({ value: "" });
        }
    }

    function Concatenar() {

        Datos_Tercero_PApellido = Datos_Tercero_PApellido == null ? "" : Datos_Tercero_PApellido;
        Datos_Tercero_SApellido = Datos_Tercero_SApellido == null ? "" : Datos_Tercero_SApellido;
        Datos_Tercero_PNombre = Datos_Tercero_PNombre == null ? "" : Datos_Tercero_PNombre;
        Datos_Tercero_SNombre = Datos_Tercero_SNombre == null ? "" : Datos_Tercero_SNombre;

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
                StrActividadEco: Datos_Tercero_ActividadEconomicaTercero,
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
                StrCuenta: Datos_Tercero_Cuenta,
                IntTipoCuenta: Datos_Tercero_Tipo,
                StrCodigoBanco: Datos_Tercero_CodigoBanco,
                IntDescuento: Datos_Tercero_Descuento,
                IntPorGenDocAux: Datos_Tercero_DocumentoAuxiliar,
                IntCupo: Datos_Tercero_Cupo,
                IntNoBloqueaxCupo: Datos_Tercero_BloqueaCupo,
                IntPlazo: Datos_Tercero_Plazo,
                IntDiasGracia: Datos_Tercero_DiasGracia,
                StrDireccion2: Datos_Tercero_Direccion2,
                DatFechaRetiro: txt_hgi_txtTercero_FechaRe,
                IntRetenedorIca: Datos_Tercero_RetenedorIca,
                IntNoManejaBasesReteIva: Datos_Tercero_NoManejaBaseReteIva,
                IntNoManejaBases: Datos_Tercero_NoManejaBaseReteFte,
                IntContratoEstabilidad: Datos_Tercero_ContratoEstabilidadJuridica,
                StrDato0: Datos_Tercero_StrDato0,
                StrDato1: Datos_Tercero_StrDato1,
                StrDato2: Datos_Tercero_StrDato2,
                StrDato3: Datos_Tercero_StrDato3,
                StrDato4: Datos_Tercero_StrDato4,
                StrDato5: Datos_Tercero_StrDato5,
                StrDato6: Datos_Tercero_StrDato6,
                StrDato7: Datos_Tercero_StrDato7,
                StrContactoTecnico1: Datos_Tercero_StrContactoTecnico1,
                StrContactoTecnico2: Datos_Tercero_StrContactoTecnico2,
                StrRepLegal: Datos_Tercero_StrRepLegal,
                StrContactoComercal: Datos_Tercero_StrContactoComercal,
                StrContactoCartera: Datos_Tercero_StrContactoCartera,
                StrEan: Datos_Tercero_StrEan,
                IntDato1: Datos_Tercero_IntDato1,
                IntDato2: Datos_Tercero_IntDato2,
                StrRepresentante: Datos_Tercero_StrRepresentante,
                StrProvTecnologico: Datos_Tercero_StrProvTecnologico,
                StrParametro1: Datos_Tercero_StrParametro1,
                StrParametro2: Datos_Tercero_StrParametro2,
                StrParametro3: Datos_Tercero_StrParametro3,
                StrParametro4: Datos_Tercero_StrParametro4,
                StrParametro5: Datos_Tercero_StrParametro5,
                StrOtrosDatos: Datos_Tercero_Observaciones,
                StrCategoriaPuntos: Datos_Tercero_StrCategoriaPuntos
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
                        StrDato0: data.StrDato0,
                        StrDato1: data.StrDato1,
                        StrDato2: data.StrDato2,
                        StrDato3: data.StrDato3,
                        StrDato4: data.StrDato4,
                        StrDato5: data.StrDato5,
                        StrDato6: data.StrDato6,
                        StrDato7: data.StrDato7,
                        StrContactoTecnico1: data.StrContactoTecnico1,
                        StrContactoTecnico2: data.StrContactoTecnico2,
                        StrRepLegal: data.StrRepLegal,
                        StrContactoComercal: data.StrContactoComercal,
                        StrContactoCartera: data.StrContactoCartera,
                        StrEan: data.StrEan,
                        IntDato1: data.IntDato1,
                        IntDato2: data.IntDato2,
                        StrRepresentante: data.StrRepresentante,
                        StrProvTecnologico: data.StrProvTecnologico,
                        StrParametro1: data.StrParametro1,
                        StrParametro2: data.StrParametro2,
                        StrParametro3: data.StrParametro3,
                        StrParametro4: data.StrParametro4,
                        StrParametro5: data.StrParametro5,
                        StrOtrosDatos: data.StrOtrosDatos,
                        StrCategoriaPuntos: data.StrCategoriaPuntos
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
                StrActividadEco: Datos_Tercero_ActividadEconomicaTercero,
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
                StrCuenta: Datos_Tercero_Cuenta,
                IntTipoCuenta: Datos_Tercero_Tipo,
                StrCodigoBanco: Datos_Tercero_CodigoBanco,
                IntDescuento: Datos_Tercero_Descuento,
                IntPorGenDocAux: Datos_Tercero_DocumentoAuxiliar,
                IntCupo: Datos_Tercero_Cupo,
                IntNoBloqueaxCupo: Datos_Tercero_BloqueaCupo,
                IntPlazo: Datos_Tercero_Plazo,
                IntDiasGracia: Datos_Tercero_DiasGracia,
                StrDireccion2: Datos_Tercero_Direccion2,
                DatFechaRetiro: txt_hgi_txtTercero_FechaRe,
                IntRetenedorIca: Datos_Tercero_RetenedorIca,
                IntNoManejaBasesReteIva: Datos_Tercero_NoManejaBaseReteIva,
                IntNoManejaBases: Datos_Tercero_NoManejaBaseReteFte,
                IntContratoEstabilidad: Datos_Tercero_ContratoEstabilidadJuridica,
                StrDato0: Datos_Tercero_StrDato0,
                StrDato1: Datos_Tercero_StrDato1,
                StrDato2: Datos_Tercero_StrDato2,
                StrDato3: Datos_Tercero_StrDato3,
                StrDato4: Datos_Tercero_StrDato4,
                StrDato5: Datos_Tercero_StrDato5,
                StrDato6: Datos_Tercero_StrDato6,
                StrDato7: Datos_Tercero_StrDato7,
                StrContactoTecnico1: Datos_Tercero_StrContactoTecnico1,
                StrContactoTecnico2: Datos_Tercero_StrContactoTecnico2,
                StrRepLegal: Datos_Tercero_StrRepLegal,
                StrContactoComercal: Datos_Tercero_StrContactoComercal,
                StrContactoCartera: Datos_Tercero_StrContactoCartera,
                StrEan: Datos_Tercero_StrEan,
                IntDato1: Datos_Tercero_IntDato1,
                IntDato2: Datos_Tercero_IntDato2,
                StrRepresentante: Datos_Tercero_StrRepresentante,
                StrProvTecnologico: Datos_Tercero_StrProvTecnologico,
                StrParametro1: Datos_Tercero_StrParametro1,
                StrParametro2: Datos_Tercero_StrParametro2,
                StrParametro3: Datos_Tercero_StrParametro3,
                StrParametro4: Datos_Tercero_StrParametro4,
                StrParametro5: Datos_Tercero_StrParametro5,
                StrOtrosDatos: Datos_Tercero_Observaciones,
                StrCategoriaPuntos: Datos_Tercero_StrCategoriaPuntos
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
                    StrDato0: data.StrDato0,
                    StrDato1: data.StrDato1,
                    StrDato2: data.StrDato2,
                    StrDato3: data.StrDato3,
                    StrDato4: data.StrDato4,
                    StrDato5: data.StrDato5,
                    StrDato6: data.StrDato6,
                    StrDato7: data.StrDato7,
                    StrContactoTecnico1: data.StrContactoTecnico1,
                    StrContactoTecnico2: data.StrContactoTecnico2,
                    StrRepLegal: data.StrRepLegal,
                    StrContactoComercal: data.StrContactoComercal,
                    StrContactoCartera: data.StrContactoCartera,
                    StrEan: data.StrEan,
                    IntDato1: data.IntDato1,
                    IntDato2: data.IntDato2,
                    StrRepresentante: data.StrRepresentante,
                    StrProvTecnologico: data.StrProvTecnologico,
                    StrParametro1: data.StrParametro1,
                    StrParametro2: data.StrParametro2,
                    StrParametro3: data.StrParametro3,
                    StrParametro4: data.StrParametro4,
                    StrParametro5: data.StrParametro5,
                    StrOtrosDatos: data.StrOtrosDatos,
                    StrCategoriaPuntos: data.StrCategoriaPuntos,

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

        $("#tabs_tercero_Precios").hide();
        $("#tabs_tercero_Precios").removeClass("active");

        $("#tabs_tercero_Mvto").hide();
        $("#tabs_tercero_content_Mvto").removeClass("active");

        $("#tabs_tercero_Otros").hide();
        $("#tabs_tercero_Otros").removeClass("active");

        $("#tabs_tercero_Puntos").hide();
        $("#tabs_tercero_Puntos").removeClass("active");

        //SubTabs
        LimpiarProductos("");
        LimpiarPagos("");

    }

    $rootScope.dependencias = function () {
        return new DevExpress.data.AspNet.createStore({
            key: 'IntIdVinculado',
            loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Vinculados/ConsultarNew?tercero=' + Datos_Tercero_Codigo + '&valida_permiso=false',
            onBeforeSend(method, ajaxOptions) {
                ajaxOptions.headers = {
                    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                };
            }
        });
    };

    $rootScope.editarTercero = function (data, solo_ver) {

        Datos_Tercero_Codigo = data.StrIdTercero;

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        if (solo_ver == undefined) {
            solo_ver = false;
        }

        //Consultar Contactos
        function ConsultarContactos(parametro_filtro, limpia, solo_ver) {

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
                    allowUpdating: !solo_ver,
                    allowAdding: !solo_ver,
                    allowDeleting: !solo_ver,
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
                allowColumnResizing: true,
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
                        $('#gridContactos').dxDataGrid('instance').columnOption('StrMail', 'validationRules', [{ type: 'required', message: 'Email es requerido.' }, { type: "email", message: "El Email no tiene el formato correcto" }]);
                    }

                    if (e.parentType === 'dataRow' && e.dataField === "StrCiudad") {
                        $('#gridContactos').dxDataGrid('instance').columnOption('StrCiudad', 'validationRules', [{ type: 'required', message: 'Ciudad es requerido.' }]);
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
                            ConsultarContactosCargo(data[0].StrTercero, data[0].StrIdContacto, solo_ver)
                            ConsultarContactosReferencia(data[0].StrTercero, data[0].StrIdContacto, solo_ver)
                        } else {
                            $("#gridContactosCargo").dxDataGrid("instance").refresh();
                            $("#gridContactosReferencia").dxDataGrid("instance").refresh();
                        }
                    }
                },
                onSelectionChanged: function (e) {
                    var data = e.selectedRowsData[0];
                    if (data) {
                        ConsultarContactosCargo(data.StrTercero, data.StrIdContacto, solo_ver)
                        ConsultarContactosReferencia(data.StrTercero, data.StrIdContacto, solo_ver)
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
                                message: 'Contacto es requerido',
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
                                loadParams: { select: "[ 'IntIdProfesion','Strnombre']" },
                                onBeforeSend(method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                    };
                                },
                            }),
                            valueExpr: 'IntIdProfesion',
                            displayExpr: function (item) {
                                return item.IntIdProfesion + ' - ' + item.Strnombre;
                            },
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
                                loadParams: { select: "[ 'StrIdParentesco','StrDescripcion']" },
                                onBeforeSend(method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                    };
                                },
                            }),
                            valueExpr: 'StrIdParentesco',
                            displayExpr: function (item) {
                                return item.StrIdParentesco + ' - ' + item.StrDescripcion;
                            },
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
                        width: "10%",
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'StrIdCiudad',
                                loadUrl: `${sessionStorage.getItem("RutaServicios")}api/Ciudades/ConsultarNew`,
                                loadParams: { select: "[ 'StrIdCiudad','StrDescripcion']" },
                                onBeforeSend(method, ajaxOptions) {
                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                    };
                                },
                            }),
                            valueExpr: 'StrIdCiudad',
                            displayExpr: function (item) {
                                return item.StrIdCiudad + ' - ' + item.StrDescripcion;
                            },
                            searchExpr: ['StrIdCiudad', 'StrDescripcion']
                        },
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Ciudad es requerido',
                            },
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
                        caption: 'Perfil',
                        dataField: 'IntPerfil',
                        dataType: 'number',
                        width: "5%",
                    },
                    {
                        caption: 'Mail',
                        dataField: 'StrMail',
                        width: "15%",
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Campo email es requerido',
                            },
                            {
                                type: "stringLength",
                                max: 200,
                                message: "Email no puede ser mayor a 200 caracteres."
                            },
                            {
                                type: "email",
                                message: "El Email no tiene el formato correcto"
                            }
                        ],
                    },
                ]
            });

        }

        //Consultar Precios
        function consultarPrecios(parametro_filtro, solo_ver) {

            //Grid precios
            $("#gridTercerosPrecios").dxDataGrid({
                dataSource: DevExpress.data.AspNet.createStore({
                    key: 'IdSeguridad',
                    loadUrl: sessionStorage.getItem("RutaServicios") + 'api/ProductosTercero/ConsultarNew',
                    insertUrl: sessionStorage.getItem("RutaServicios") + 'api/ProductosTercero/Insertar?param_filtro=' + parametro_filtro + '&productos=false',
                    updateUrl: sessionStorage.getItem("RutaServicios") + 'api/ProductosTercero/ActualizarNew',
                    deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/ProductosTercero/Eliminar',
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
                    allowUpdating: !solo_ver,
                    allowAdding: !solo_ver,
                    allowDeleting: !solo_ver,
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
                allowColumnResizing: true,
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
                onRowInserted: function (e) {
                    $("#gridTercerosPrecios").dxDataGrid({ focusedRowKey: "" });
                    DevExpress.ui.notify("Registro guardado", 'success', 3000);
                },

                //Actualizar
                onRowUpdated: function (e) {
                    DevExpress.ui.notify("Registro actualizado", 'success', 3000);
                },

                //Eliminar
                onRowRemoved: function (e) {
                    DevExpress.ui.notify("Registro eliminado con éxito", 'success', 3000);
                    var rows = $('#gridTercerosPrecios').dxDataGrid('instance').getVisibleRows();
                    if (rows.length == 0) {
                        $('#gridTercerosPrecios').dxDataGrid('instance').addRow();
                    }
                },

                onInitNewRow: function (e) {
                    e.data = {
                        IntPrecio: 0,
                        IntDescuento: 0.0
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
                                $("#gridTercerosPrecios").dxDataGrid("instance").refresh();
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
                        caption: 'Linea',
                        dataField: 'StrLinea',
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'StrIdLinea',
                                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Lineas/ConsultarNew?valida_permiso=false&todos=true',
                                loadParams: { select: "[ 'StrIdLinea','StrDescripcion']" },
                                onBeforeSend(method, ajaxOptions) {

                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                    };
                                },
                            }),
                            valueExpr: 'StrIdLinea',
                            displayExpr: function (item) {
                                return item.StrIdLinea + ' - ' + item.StrDescripcion;
                            },
                            searchExpr: ['StrIdLinea', 'StrDescripcion']
                        },
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Este campo es requerido.',
                            },
                        ],
                    },
                    {
                        caption: 'Grupo',
                        dataField: 'StrGrupo',
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'StrIdGrupo',
                                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Grupos/Obtener?valida_permiso=false&todos=true',
                                loadParams: { select: "[ 'StrIdGrupo','StrDescripcion']" },
                                onBeforeSend(method, ajaxOptions) {

                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                    };
                                },
                            }),
                            valueExpr: 'StrIdGrupo',
                            displayExpr: function (item) {
                                return item.StrIdGrupo + ' - ' + item.StrDescripcion;
                            },
                            searchExpr: ['StrIdGrupo', 'StrDescripcion']
                        },
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Este campo es requerido.',
                            },
                        ],
                    },
                    {
                        caption: 'Producto',
                        dataField: 'StrProducto',
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'StrIdProducto',
                                loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Productos/Obtener?valida_permiso=false&todos=true',
                                loadParams: { select: "[ 'StrIdProducto','StrDescripcion']" },
                                onBeforeSend(method, ajaxOptions) {

                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                    };
                                },
                            }),
                            dropDownOptions: {
                                hideOnOutsideClick: true,
                                showTitle: true,
                                width: 500
                            },
                            valueExpr: 'StrIdProducto',
                            displayExpr: function (item) {
                                return item.StrIdProducto + ' - ' + item.StrDescripcion;
                            },
                            searchExpr: ['StrIdProducto', 'StrDescripcion']
                        },
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Este campo es requerido.',
                            },
                        ],
                    },
                    {
                        caption: 'Precio',
                        dataField: 'IntPrecio',
                        dataType: "number",
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_precio_decimales,
                        },
                        editorOptions: {
                            format: {
                                type: "fixedPoint",
                                precision: ptro_gen_precio_decimales,
                            }
                        }
                    },
                    {
                        caption: 'Lista',
                        dataField: 'IntLista',
                    },
                    {
                        caption: 'Porcentaje',
                        dataField: 'IntDescuento',
                        dataType: "number",
                        format: {
                            type: "percent",
                            precision: ptro_gen_porcentaje_decimales,
                        },
                        editorOptions: {
                            format: {
                                type: "percent",
                                precision: ptro_gen_porcentaje_decimales,
                            }
                        }
                    },
                    {
                        caption: 'Dependencia',
                        dataField: 'StrVinculado',
                        editCellTemplate: dropDownBoxEditorTemplate,
                        lookup: {
                            dataSource: $rootScope.dependencias(),
                            valueExpr: "IntIdVinculado",
                            displayExpr: function (item) {
                                return item.IntIdVinculado + ' - ' + item.StrNombre;
                            },
                        },
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Este campo es requerido.',
                            },
                        ],
                    }
                ]
            });
        }

        function dropDownBoxEditorTemplate(cellElement, cellInfo) {
            const selectedRowKeys = cellInfo.value !== null && cellInfo.value !== undefined ? [cellInfo.value] : []
            return $('<div>').dxDropDownBox({
                dropDownOptions: { width: 500, hideOnOutsideClick: true },
                value: cellInfo.value,
                valueExpr: 'IntIdVinculado',
                displayExpr: function (item) {
                    return item.IntIdVinculado + ' - ' + item.StrNombre;
                }, placeholder: "",
                showClearButton: false,
                dataSource: $rootScope.dependencias(),
                contentTemplate(e) {
                    var value = e.component.option("value");
                    $dataGrid = $("<div>").dxDataGrid({
                        dataSource: e.component.option("dataSource"),
                        allowColumnResizing: true,
                        columns:
                        [{
                            caption: "Codigo",
                            dataField: "IntIdVinculado",

                        },
                        {
                            caption: "Descripción",
                            dataField: "StrNombre",

                        },
                        {
                            caption: "Dirección",
                            dataField: "StrDireccion",

                        },
                        {
                            caption: "Ciudad",
                            dataField: "StrZona",

                        },
                        {
                            caption: "Bodega",
                            dataField: "StrBodega",

                        }],
                        hoverStateEnabled: true,
                        paging: { enabled: true, pageSize: 10 },
                        filterRow: { visible: true },
                        scrolling: { mode: 'virtual' },
                        selection: { mode: 'single' },
                        selectedRowKeys: value,
                        height: '100%',
                        showBorders: true,
                        onSelectionChanged(selectedItems) {

                            e.component.option('value', selectedItems.selectedRowKeys[0]);
                            cellInfo.setValue(selectedItems.selectedRowKeys[0]);

                        },
                    });

                    dataGrid = $dataGrid.dxDataGrid('instance');

                    e.component.on('valueChanged', (args) => {
                        dataGrid.selectRows(args.value, false);
                        e.component.close();
                    });

                    return $dataGrid;
                },
            });
        }

        //Consutlar Cargos de contactos
        function ConsultarContactosCargo(parametro_filtro, parametro_filtro2, solo_ver) {

            //Grid Contactos
            $("#gridContactosCargo").dxDataGrid({
                dataSource: DevExpress.data.AspNet.createStore({
                    key: 'IdSeguridad',
                    loadUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosCargo/ConsultarNew',
                    insertUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosCargo/Insertar?param_filtro=' + parametro_filtro + '&param_filtro2=' + parametro_filtro2,
                    updateUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosCargo/ActualizarNew',
                    deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosCargo/Eliminar',
                    onBeforeSend: function (method, ajaxOptions) {

                        var filtros = [
                            ['StrTercero', '=', parametro_filtro],
                            'and',
                            ['StrContacto', '=', parametro_filtro2]
                        ];

                        ajaxOptions.data.filter = JSON.stringify(filtros);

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
                    allowUpdating: !solo_ver,
                    allowAdding: !solo_ver,
                    allowDeleting: !solo_ver,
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
        function ConsultarContactosReferencia(parametro_filtro, parametro_filtro2, solo_ver) {

            //Grid Contactos
            $("#gridContactosReferencia").dxDataGrid({
                dataSource: DevExpress.data.AspNet.createStore({
                    key: 'IdSeguridad',
                    loadUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosReferencia/ConsultarNew',
                    insertUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosReferencia/Insertar?param_filtro1=' + parametro_filtro + '&param_filtro2=' + parametro_filtro2,
                    updateUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosReferencia/ActualizarNew',
                    deleteUrl: sessionStorage.getItem("RutaServicios") + 'api/ContactosReferencia/Eliminar',
                    onBeforeSend: function (method, ajaxOptions) {

                        var filtros = [
                            ['StrTercero', '=', parametro_filtro],
                            'and',
                            ['StrContacto', '=', parametro_filtro2]
                        ];

                        ajaxOptions.data.filter = JSON.stringify(filtros);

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
                    allowUpdating: !solo_ver,
                    allowAdding: !solo_ver,
                    allowDeleting: !solo_ver,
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
        function consultarVinculados(parametro_filtro, solo_ver) {

            //Grid vinculados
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
                    allowUpdating: !solo_ver,
                    allowAdding: !solo_ver,
                    allowDeleting: !solo_ver,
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
                allowColumnResizing: true,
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
                            StrZona: Datos_Tercero_Ciudad,
                            StrSector: Datos_Tercero_Sector,
                            StrBarrio: Datos_Tercero_Barrio,
                            StrVendedor: Datos_Tercero_Vendedor,
                            IntTipoTercero: Datos_Tercero_TipoTercero,
                            IntEstado: true
                        }

                        setTimeout(function () {
                            $('#gridTercerosVinculados').dxDataGrid('instance').saveEditData()
                        }, 200);
                    } else {
                        e.data = {
                            StrBodega: "0",
                            StrZona: Datos_Tercero_Ciudad,
                            StrSector: Datos_Tercero_Sector,
                            StrBarrio: Datos_Tercero_Barrio,
                            StrVendedor: Datos_Tercero_Vendedor,
                            IntEstado: true
                        }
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
                        lookup: {
                            dataSource: DevExpress.data.AspNet.createStore({
                                key: 'StrIdCiudad',
                                loadUrl: sessionStorage.getItem("RutaServicios") + '/api/Ciudades/ConsultarNew?valida_permiso=false',

                                onBeforeSend(method, ajaxOptions) {

                                    ajaxOptions.headers = {
                                        'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                    };
                                },
                            }),
                            valueExpr: 'StrIdCiudad',
                            displayExpr: 'StrDescripcion',
                            searchExpr: ['StrIdCiudad', 'StrDescripcion']
                        },
                        validationRules: [
                            {
                                type: 'required',
                                message: 'Este campo es requerido.',
                            },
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
                                type: 'required',
                                message: 'Este campo es requerido.',
                            },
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
                                type: 'required',
                                message: 'Este campo es requerido.',
                            },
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
                                type: 'required',
                                message: 'Este campo es requerido.',
                            },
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
                        caption: 'Estado',
                        dataField: 'IntEstado',
                        dataType: 'boolean',
                        value: 0,
                    },
                    {
                        caption: 'Tipo Tercero',
                        dataField: 'IntTipoTercero',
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
                                type: 'required',
                                message: 'Este campo es requerido.',
                            },
                            {
                                type: "stringLength",
                                max: 50,
                                min: 0,
                                message: "El tipo de tercero no puede tener mas de 50 caracteres."
                            }
                        ],
                    },

                ]
            });
        }

        //Consultar Puntos
        function consultarInfoPuntos(parametro_filtro, solo_ver) {

            CargarListaLookup("api/CategoriaPuntos/ConsultarNew", "txtTercero_StrCategoriaPuntos", "", "StrIdCategoriaPuntos", "StrDescripcion", -1);
            $("#txtTercero_StrCategoriaPuntos").dxLookup({
                value: data.StrCategoriaPuntos,
                label: "Categoría",
                placeholder: '',
                disabled: solo_ver,
                dropDownOptions: {
                    hideOnOutsideClick: true,
                    showTitle: true,
                },
                onValueChanged: function (e) {
                    Datos_Tercero_StrCategoriaPuntos = e.value;
                },
            });

            $("#BtnTercero_ImprimirPuntos").dxButton({
                tabIndex: -1,
                icon: 'print',
                text: "Imprimir",
                type: "default",
                onClick: function (e) {

                    var reporte = {
                        InformePadre: "2310122",
                        Informe: "2310122",

                        IdentificacionTercero: Datos_Tercero_Codigo
                    }

                    $.ajax({
                        url: sessionStorage.getItem("RutaServicios") + '/api/ObtenerAutenticacion', type: 'GET',
                        headers:
						{
						    'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
						},
                        success: function (datos) {
                            OpenNewWindowPost(sessionStorage.getItem("RutaServicios") + "/Views/Informes.aspx", {
                                auth: JSON.stringify(datos),
                                grupo_reporte: JSON.stringify(reporte)
                            });
                        }
                    });

                }
            });

            $("#BtnTercero_ActualizarPuntos").dxButton({
                tabIndex: -1,
                icon: 'refresh',
                text: "Actualizar",
                onClick: function (e) {
                    Cargar_DatosPuntos();
                    Cargar_PuntosAcum();
                    Cargar_PuntosRedim();
                }
            });

            Cargar_DatosPuntos();
            Cargar_PuntosAcum();
            Cargar_PuntosRedim();

            function Cargar_DatosPuntos() {
                SrvTerceros.ObtenerDatosPuntos(parametro_filtro, false, false).then(function (response) {

                    $("#txtTercero_TotalPuntos").dxNumberBox({
                        label: "Total Puntos",
                        value: response.PuntosTotales,
                        readOnly: true,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_cantidad_decimales,
                        },
                    })

                    $("#txtTercero_TotalPuntosRedi").dxNumberBox({
                        label: "Total Puntos Redimidos",
                        value: response.PuntosRedimidos,
                        readOnly: true,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_cantidad_decimales,
                        },
                    })

                    $("#txtTercero_PuntosDisponibles").dxNumberBox({
                        label: "Puntos Disponibles",
                        value: response.puntosDisponibles,
                        readOnly: true,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_cantidad_decimales,
                        },
                    })

                    $("#txtTercero_PuntosVencidos").dxNumberBox({
                        label: "Puntos Vencidos",
                        value: response.PuntosVencidos,
                        readOnly: true,
                        format: {
                            type: "fixedPoint",
                            precision: ptro_gen_cantidad_decimales,
                        },
                    })
                });
            }

            function Cargar_PuntosAcum() {
                SrvDocumentos.ObtenerPuntosAcum(parametro_filtro, false).then(function (response) {
                    //Grid vinculados
                    $("#gridTercerosPuntosAcumulados").dxDataGrid({
                        dataSource: response.Datos,
                        sorting: {
                            mode: 'multiple',
                        },
                        scrolling: {
                            mode: 'Standard',
                            showScrollbar: 'onHover'
                        },
                        paging: {
                            pageSize: 5
                        },
                        pager: {
                            showInfo: true
                        },
                        remoteOperations: true,
                        allowColumnResizing: true,
                        rowAlternationEnabled: true,
                        showRowLines: true,
                        showColumnLines: true,
                        showBorders: true,
                        focusedRowEnabled: true,
                        keyExpr: ["IdSeguridad"],
                        filterRow: {
                            visible: true,
                        },
                        headerFilter: {
                            visible: true
                        },
                        //onToolbarPreparing: function (e) {
                        //    var dataGrid = e.component;

                        //    e.toolbarOptions.items.unshift({
                        //        location: "after",
                        //        widget: "dxButton",
                        //        options: {
                        //            icon: "refresh", elementAttr: { title: "Actualizar" },
                        //            onClick: function () {
                        //                Cargar_PuntosAcum();
                        //            }
                        //        }
                        //    })
                        //},
                        columns: [
                            {
                                caption: 'Transacción',
                                dataField: 'IntTransaccion',
                                lookup: {
                                    dataSource: DevExpress.data.AspNet.createStore({
                                        key: 'IntIdTransaccion',
                                        loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Transacciones/ObtenerLista',
                                        loadParams: { select: "[ 'IntIdTransaccion','StrDescripcion']" },
                                        onBeforeSend(method, ajaxOptions) {

                                            ajaxOptions.headers = {
                                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                            };
                                        },
                                    }),
                                    valueExpr: 'IntIdTransaccion',
                                    displayExpr: function (item) {
                                        return item.IntIdTransaccion + ' - ' + item.StrDescripcion;
                                    },
                                    searchExpr: ['IntIdTransaccion', 'StrDescripcion']
                                },
                            },
                            {
                                caption: 'Documento',
                                dataField: 'IntDocumento',
                            },
                            {
                                caption: 'Fecha',
                                dataField: 'DatFecha',
                                dataType: "date",
                                format: "yyyy-MM-dd",
                            },
                            {
                                caption: 'Puntos',
                                dataField: 'IntPuntos',
                                dataType: "number",
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_cantidad_decimales
                                },
                            },
                        ]
                    });
                });
            }

            function Cargar_PuntosRedim() {
                SrvDocumentos.ObtenerPuntosRedim(parametro_filtro, false).then(function (response) {
                    //Grid vinculados
                    $("#gridTercerosPuntosRedimidos").dxDataGrid({
                        dataSource: response,
                        sorting: {
                            mode: 'multiple',
                        },
                        scrolling: {
                            mode: 'Standard',
                            showScrollbar: 'onHover'
                        },
                        remoteOperations: true,
                        allowColumnResizing: true,
                        rowAlternationEnabled: true,
                        showRowLines: true,
                        showColumnLines: true,
                        showBorders: true,
                        focusedRowEnabled: true,
                        paging: {
                            pageSize: 5
                        },
                        pager: {
                            showInfo: true
                        },
                        keyExpr: ["IdSeguridad"],
                        filterRow: {
                            visible: true,
                        },
                        headerFilter: {
                            visible: true
                        },
                        //onToolbarPreparing: function (e) {
                        //    var dataGrid = e.component;

                        //    e.toolbarOptions.items.unshift({
                        //        location: "after",
                        //        widget: "dxButton",
                        //        options: {
                        //            icon: "refresh", elementAttr: { title: "Actualizar" },
                        //            onClick: function () {
                        //                Cargar_PuntosRedim();
                        //            }
                        //        }
                        //    })
                        //},
                        columns: [
                            {
                                caption: 'Transacción',
                                dataField: 'Transaccion',
                                lookup: {
                                    dataSource: DevExpress.data.AspNet.createStore({
                                        key: 'IntIdTransaccion',
                                        loadUrl: sessionStorage.getItem("RutaServicios") + 'api/Transacciones/ObtenerLista',
                                        loadParams: { select: "[ 'IntIdTransaccion','StrDescripcion']" },
                                        onBeforeSend(method, ajaxOptions) {

                                            ajaxOptions.headers = {
                                                'Authorization': 'Bearer ' + sessionStorage.getItem('Token')
                                            };
                                        },
                                    }),
                                    valueExpr: 'IntIdTransaccion',
                                    displayExpr: function (item) {
                                        return item.IntIdTransaccion + ' - ' + item.StrDescripcion;
                                    },
                                    searchExpr: ['IntIdTransaccion', 'StrDescripcion']
                                },
                            },
                            {
                                caption: 'Documento',
                                dataField: 'Documento',
                            },
                            {
                                caption: 'Fecha',
                                dataField: 'Fecha',
                                dataType: "date",
                                format: "yyyy-MM-dd",
                            },
                            {
                                caption: 'Puntos',
                                dataField: 'Puntos',
                                dataType: "number",
                                format: {
                                    type: "fixedPoint",
                                    precision: ptro_gen_cantidad_decimales
                                },
                            },
                        ]
                    });
                });
            }
        }

        CodigoTerceroGlobal = data.IdSeguridad;

        Proceso = "Editar";

        // Proceso para limpiar el tab mvto
        LimpiarMovimientos(data.StrIdTercero);
        LimpiarProductos(data.StrIdTercero);
        LimpiarPagos(data.StrIdTercero);

        if ($rootScope.Edicion > 1) {
            $rootScope.dependencias();

            //Consultar Contactos
            ConsultarContactos(data.StrIdTercero, false, solo_ver);

            //Consultar vinculados
            consultarPrecios(data.StrIdTercero, solo_ver);

            //Consultar cargos de contactos
            ConsultarContactosCargo("", "", solo_ver);

            //Consultar referencias de contactos
            ConsultarContactosReferencia("", "", solo_ver);

            //Consultar vinculados
            consultarVinculados(data.StrIdTercero, solo_ver);

            //Consultar puntos
            consultarInfoPuntos(data.StrIdTercero, solo_ver);
        }

        $("#tabs_tercero_General").addClass("active");
        $("#tabs_tercero_General").click();

        $("#tabs_tercero_Tributaria").show();
        $("#tabs_tercero_Tributaria").removeClass("active");

        $("#tabs_tercero_Contactos").show();
        $("#tabs_tercero_Contactos").removeClass("active");

        $("#tabs_tercero_Parametros").show();
        $("#tabs_tercero_Parametros").removeClass("active");

        $("#tabs_tercero_Precios").show();
        $("#tabs_tercero_Precios").removeClass("active");

        $("#tabs_tercero_Mvto").show();
        $("#tabs_tercero_Mvto").removeClass("active");

        $("#tabs_tercero_Otros").show();
        $("#tabs_tercero_Otros").removeClass("active");

        $("#tabs_tercero_Puntos").show();
        $("#tabs_tercero_Puntos").removeClass("active");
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
            $("#txtTercero_Direccion2").dxTextBox({ value: data.StrDireccion2, disabled: solo_ver });
            $("#txtTercero_FechaRetiro").dxDateBox({ value: data.DatFechaRetiro, disabled: solo_ver });
            $("#txtTercero_NoManejaBaseReteIva").dxCheckBox({ value: data.IntNoManejaBasesReteIva, disabled: solo_ver });
            $("#txtTercero_NoManejaBaseReteFte").dxCheckBox({ value: data.IntNoManejaBases, disabled: solo_ver });
            $("#txtTercero_ContratoEstabilidadJuridica").dxCheckBox({ value: data.IntContratoEstabilidad, disabled: solo_ver });
            $("#TxtTerceros_Observaciones").dxTextArea({ value: data.StrOtrosDatos, disabled: solo_ver });

        }

        if ($rootScope.Edicion > 1) {
            //Condiciones Comerciales
            $("#txtTercero_Descuento").dxNumberBox({ value: data.IntDescuento, disabled: solo_ver });
            $("#txtTercero_DocumentoAuxiliar").dxNumberBox({ value: data.IntPorGenDocAux, disabled: solo_ver });
            $("#txtTercero_Cupo").dxNumberBox({ value: data.IntCupo, disabled: solo_ver });
            $("#txtTercero_BloqueaCupo").dxCheckBox({ value: data.IntNoBloqueaxCupo, disabled: solo_ver });
            $("#txtTercero_Plazo").dxNumberBox({ value: data.IntPlazo, disabled: solo_ver });
            $("#txtTercero_DiasGracia").dxNumberBox({ value: data.IntDiasGracia, disabled: solo_ver });

            $("#TxtTerceros_StrDato0").dxTextBox({ value: data.StrDato0, disabled: solo_ver });
            $("#TxtTerceros_StrDato1").dxTextBox({ value: data.StrDato1, disabled: solo_ver });
            $("#TxtTerceros_StrDato2").dxTextBox({ value: data.StrDato2, disabled: solo_ver });
            $("#TxtTerceros_StrDato3").dxTextBox({ value: data.StrDato3, disabled: solo_ver });
            $("#TxtTerceros_StrDato4").dxTextBox({ value: data.StrDato4, disabled: solo_ver });
            $("#TxtTerceros_StrDato5").dxTextBox({ value: data.StrDato5, disabled: solo_ver });
            $("#TxtTerceros_StrDato6").dxTextBox({ value: data.StrDato6, disabled: solo_ver });
            $("#TxtTerceros_StrDato7").dxTextBox({ value: data.StrDato7, disabled: solo_ver });
            $("#TxtTerceros_StrContactoTecnico1").dxTextBox({ value: data.StrContactoTecnico1, disabled: solo_ver });
            $("#TxtTerceros_StrContactoTecnico2").dxTextBox({ value: data.StrContactoTecnico2, disabled: solo_ver });
            $("#TxtTerceros_StrRepLegal").dxTextBox({ value: data.StrRepLegal, disabled: solo_ver });
            $("#TxtTerceros_StrContactoComercal").dxTextBox({ value: data.StrContactoComercal, disabled: solo_ver });
            $("#TxtTerceros_StrContactoCartera").dxTextBox({ value: data.StrContactoCartera, disabled: solo_ver });
            $("#TxtTerceros_StrEan").dxTextBox({ value: data.StrEan, disabled: solo_ver });
            $("#TxtTerceros_IntDato1").dxNumberBox({ value: data.IntDato1, disabled: solo_ver });
            $("#TxtTerceros_IntDato2").dxNumberBox({ value: data.IntDato2, disabled: solo_ver });

            $("#txtTercero_StrRepresentante").dxLookup({ value: data.StrRepresentante, disabled: solo_ver });
            $("#txtTercero_StrProvTecnologico").dxLookup({ value: data.StrProvTecnologico, disabled: solo_ver });
            $("#txtTercero_StrParametro1").dxLookup({ value: data.StrParametro1, disabled: solo_ver });
            $("#txtTercero_StrParametro2").dxLookup({ value: data.StrParametro2, disabled: solo_ver });
            $("#txtTercero_StrParametro3").dxLookup({ value: data.StrParametro3, disabled: solo_ver });
            $("#txtTercero_StrParametro4").dxLookup({ value: data.StrParametro4, disabled: solo_ver });
            $("#txtTercero_StrParametro5").dxLookup({ value: data.StrParametro5, disabled: solo_ver });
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
        $("#txtTercero_Telefono").dxTextBox({ value: data.StrTelefono, disabled: solo_ver });
        $("#txtTercero_Celular").dxNumberBox({ value: data.StrCelular, disabled: solo_ver });
        $("#txtTercero_FechaIng").dxDateBox({ value: data.DatFechaIngreso, disabled: solo_ver });
        $("#txtTercero_Tipo_Persona").dxLookup({ value: data.IntTipoPersona.toString(), disabled: solo_ver });
        $("#txtTercero_Fax").dxTextBox({ value: data.StrFax, disabled: solo_ver });
        $("#txtTercero_Web").dxTextBox({ value: data.StrWeb, disabled: solo_ver });
        $("#txtTercero_Ciudad").dxLookup({ value: data.StrCiudad, disabled: solo_ver });
        $("#txtTercero_Email").dxTextBox({ value: data.StrMail, disabled: solo_ver });
        $("#txtTercero_EmailFE").dxTextBox({ value: data.StrMailFE, disabled: solo_ver });
        $("#txtTercero_Actividad_Economica").dxLookup({ value: data.StrActividadEco, disabled: solo_ver });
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

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        $("#BtnGuardarTercero").dxButton({ visible: !solo_ver });
        $("#BtnTercero_ConsultaDatosDian").dxButton({ visible: !solo_ver });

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
            $("#txtTercero_Direccion2").dxTextBox({ value: "", disabled: false });
            $("#txtTercero_FechaRetiro").dxDateBox({ value: "", disabled: false });

            $("#txtTercero_NoManejaBaseReteIva").dxCheckBox({ value: 0, disabled: false });
            $("#txtTercero_NoManejaBaseReteFte").dxCheckBox({ value: 0, disabled: false });
            $("#txtTercero_ContratoEstabilidadJuridica").dxCheckBox({ value: 0, disabled: false });
            $("#TxtTerceros_Observaciones").dxTextArea({ value: "", disabled: false });
        }

        if ($rootScope.Edicion > 1) {
            //Condiciones Comerciales
            $("#txtTercero_Descuento").dxNumberBox({ value: 0, disabled: false });
            $("#txtTercero_DocumentoAuxiliar").dxNumberBox({ value: 0, disabled: false });
            $("#txtTercero_Cupo").dxNumberBox({ value: 0, disabled: false });
            $("#txtTercero_BloqueaCupo").dxCheckBox({ value: 0, disabled: false });
            $("#txtTercero_Plazo").dxNumberBox({ value: 0, disabled: false });
            $("#txtTercero_DiasGracia").dxNumberBox({ value: 0, disabled: false });

            $("#TxtTerceros_StrDato0").dxTextBox({ value: "", disabled: false });
            $("#TxtTerceros_StrDato1").dxTextBox({ value: "", disabled: false });
            $("#TxtTerceros_StrDato2").dxTextBox({ value: "", disabled: false });
            $("#TxtTerceros_StrDato3").dxTextBox({ value: "", disabled: false });
            $("#TxtTerceros_StrDato4").dxTextBox({ value: "", disabled: false });
            $("#TxtTerceros_StrDato5").dxTextBox({ value: "", disabled: false });
            $("#TxtTerceros_StrDato6").dxTextBox({ value: "", disabled: false });
            $("#TxtTerceros_StrDato7").dxTextBox({ value: "", disabled: false });
            $("#TxtTerceros_StrContactoTecnico1").dxTextBox({ value: "", disabled: false });
            $("#TxtTerceros_StrContactoTecnico2").dxTextBox({ value: "", disabled: false });
            $("#TxtTerceros_StrRepLegal").dxTextBox({ value: "", disabled: false });
            $("#TxtTerceros_StrContactoComercal").dxTextBox({ value: "", disabled: false });
            $("#TxtTerceros_StrContactoCartera").dxTextBox({ value: "", disabled: false });
            $("#TxtTerceros_StrEan").dxTextBox({ value: "", disabled: false });
            $("#TxtTerceros_IntDato1").dxNumberBox({ value: "", disabled: false });
            $("#TxtTerceros_IntDato2").dxNumberBox({ value: "", disabled: false });

            $("#txtTercero_StrRepresentante").dxLookup({ value: "0", disabled: false });
            $("#txtTercero_StrProvTecnologico").dxLookup({ value: "0", disabled: false });
            $("#txtTercero_StrParametro1").dxLookup({ value: "0", disabled: false });
            $("#txtTercero_StrParametro2").dxLookup({ value: "0", disabled: false });
            $("#txtTercero_StrParametro3").dxLookup({ value: "0", disabled: false });
            $("#txtTercero_StrParametro4").dxLookup({ value: "0", disabled: false });
            $("#txtTercero_StrParametro5").dxLookup({ value: "0", disabled: false });

            $("#txtTercero_StrCategoriaPuntos").dxLookup({ value: "0", disabled: false });
        }

        $("#txtTercero_RetenedorIca").dxCheckBox({ value: 0, disabled: false });
        $("#txtTercero_Id").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtTercero_Nombre").dxTextBox({ value: "" });
        $("#txtTercero_PApellido").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtTercero_PNombre").dxTextBox({ value: "", disabled: false }).dxValidator({ validationRules: [] });
        $("#txtTercero_SApellido").dxTextBox({ value: "", disabled: false });
        $("#txtTercero_SNombre").dxTextBox({ value: "", disabled: false });
        $("#txtTercero_NombreComercial").dxTextBox({ value: "", disabled: false });
        $("#txtTercero_Tipo_Id").dxLookup({ value: Valores_Defecto.StrTerTipoIdDef, disabled: false });
        $("#txtTercero_TipoTercero").dxLookup({ value: Valores_Defecto.TblTiposDef, disabled: false });
        $("#txtTercero_Dv").dxTextBox({ value: "" });
        $("#txtTercero_Telefono").dxTextBox({ value: Valores_Defecto.StrTerTelefonoDef, disabled: false });
        $("#txtTercero_Celular").dxNumberBox({ value: "", disabled: false });
        $("#txtTercero_FechaIng").dxDateBox({ value: now, disabled: false });
        $("#txtTercero_Tipo_Persona").dxLookup({ value: (Valores_Defecto.IntTipoPersonaDef).toString(), disabled: false });
        $("#txtTercero_Fax").dxTextBox({ value: "", disabled: false });
        $("#txtTercero_Web").dxTextBox({ value: "", disabled: false });
        $("#txtTercero_Ciudad").dxLookup({ value: Valores_Defecto.TblCiudadesDef, disabled: false });
        $("#txtTercero_Email").dxTextBox({ value: "", disabled: false });
        $("#txtTercero_Actividad_Economica").dxLookup({ value: "01", disabled: false });
        $("#txtTercero_CodigoPostalDIAN").dxLookup({ value: Valores_Defecto.StrTerCodPostalDef, disabled: false });
        $("#txtTercero_Regimen_Ventas").dxLookup({ value: Valores_Defecto.IntRegimenDef, disabled: false });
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
            $("#txtTercero_Telefono").dxTextBox({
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
            $("#txtTercero_Telefono").dxTextBox({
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

        //Se agrega este proceso para validar si el usuario le dio ver o editar
        $("#BtnGuardarTercero").dxButton({ visible: true });
        $("#BtnTercero_ConsultaDatosDian").dxButton({ visible: true, disabled: true })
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
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
            onSelectionChanged(selectedItems) {
                const data = selectedItems.selectedRowsData[0];
                if (data) {
                    //console.log(data.Transaccion);
                    //console.log(data.Documento);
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
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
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
            showRowLines: true,
            showColumnLines: true,
            showBorders: true,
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