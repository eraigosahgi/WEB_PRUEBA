/// <reference path="D:\DESAROLLO\jflores\Happgi\Ramas\2024.1Rev5\HGIERPWeb\Views/Pages/Wms/Autorizar/WmsGestionarDocumento.html" />
/// <reference path="D:\DESAROLLO\jflores\Happgi\TroncoMigracionesDemo\HGIERPWeb\Views/Pages/Nomina/Utilitarios/PlanillaUnica.html" />
/// <reference path="D:\DESAROLLO\jflores\Happgi\TroncoMigracionesDemo\HGIERPWeb\Views/Pages/Nomina/Utilitarios/PlanillaUnica.html" />
/// <reference path="E:\Desarrollo\jflores\Proyectos\HGIERPWeb\Tronco3\HGIERPWeb\Views/Pages/Documentacion/DocAyuda.html" />
/// <reference path="E:\Desarrollo\jflores\Proyectos\HGIERPWeb\Tronco3\HGIERPWeb\Views/Pages/Documentacion/DocAyuda.html" />
/// <reference path="E:\Desarrollo\jzea\Proyectos\HGIERPWeb\Codigo\HGIERPWeb\Views/Pages/Contable/Procesos/ActualizaMovimiento.html" />
/// <reference path="E:\Desarrollo\nmarin\TroncoHappgiParaMergeNatalia\HGIERPWeb\Views/Pages/General/Perfiles/PerfilesConsulta.html" />
/// <reference path="E:\Desarrollo\nmarin\TroncoHappgiParaMergeNatalia\HGIERPWeb\Views/Pages/Nomina/Procesos/LiquidarPeriodoGestion.html" />
/// <reference path="E:\Desarrollo\nmarin\Proyectos\Rama Happgi\HGIERPWeb\Views/Pages/General/Terceros/VendedoresConsulta.html" />


// Escucha el mensaje enviado desde la ventana principal
window.addEventListener('message', function (event) {
    if (event.origin !== window.location.origin) return; // Verifica el origen por seguridad
    const receivedData = event.data;


    SessionStorageToken(receivedData);
    window.location.assign("../../Views/Masters/Master.html");
}, false);


DevExpress.config({ decimalSeparator: '.' });
DevExpress.config({ thousandsSeparator: ',' });

DevExpress.localization.locale('es');

var dataSourceAyuda = [];
let planesSuscripcion = [];

UsuariosConectados_Storage = [];

var app = angular.module("app", ["AppSrvMenu", "ngRoute", "AppSrvComboTabla", "AppSrvListaGenerica", "AppSrvUnidades", "AppSrvTarifasIva", "AppSrvTarifasImpto1", "AppSrvMonedas", "AppSrvUsuarios", "AppSrvDocumentos", "AppSrvProductos", "AppSrvTransacciones", "AppSrvEmpresas", "AppSrvConceptosNotasDIAN", "AppSrvConceptosDocAdicionalDIAN", "AppSrvTerceros", "AppSrvDatosFijos", "AppSrvOpcionesPorUsuario", "AppSrvRegimenTrib", "AppSrvTarifasRetenciones", "AppSrvFormasPago", "AppSrvFEResolucion", "AppSrvPSConfiguraciones", "AppSrvCalendario", "AppSrvDocumentosElectronicos", "AppSrvCiudades", "AppSrvActividadesEconomicas", "AppSrvAyuda", "AppSrvFormatosNet", "AppSrvComprobantes", "AppSrvLicenciamiento", "AppSrvConceptosPago", "AppSrvTiposTerceros", "AppSrvEntidadesFinancieras", "AppSrvTarifasCree", "AppSrvBancos", "AppSrvVendedores", "AppSrvTurnos", "AppSrvEmpleadosContratos", "AppSrvNetos", "AppSrvCalendarioNom", "AppSrvFestivos"]);
const opcionesFormatoFecha = { year: 'numeric', month: 'long', day: 'numeric' };


//Controlador principal del route
app.controller("indexController", function ($http, $scope, $routeParams, $compile, $location, $route, $rootScope, $timeout, SrvMenu, SrvComboTabla, SrvUsuarios, SrvAyuda, SrvCalendario, SrvParametrosGenerales, SrvEmpresas, SrvUsuariosPerfil, SrvCajas, SrvRegistro) {

    sessionStorage.removeItem("Token_add");

    var HabilitarMovCajas = false;

    if (sessionStorage.getItem("AplicacionCodigo") == 26) {
        SrvUsuariosPerfil.ObtenerPerfilAdmin().then(function (resp) {
            var PerfilAdmin = resp;
            if (PerfilAdmin) {
                HabilitarMovCajas = true;
            } else {
                // Consulta si tiene cajas asignadas
                SrvCajas.ObtenerAsignado().then(function (resp2) {
                    if (resp2.length != 0) {
                        HabilitarMovCajas = true;
                    } else {
                        HabilitarMovCajas = false;
                    }
                })
            }
        });
    }

    //Validacion ERP o happgi
    //#ff5100 -> Happgi
    //#001689 -> HGI
    var URLactual = window.location;
    let happgi = URLactual.href.includes("happgi");
    var newPageTitle = "";
    document.title = newPageTitle;

    if (happgi) {
        $rootScope.AplicativoW = 1;
        newPageTitle = 'Happgi';
        document.title = newPageTitle;
        $scope.color_aplicativo = "#f05b41";
        $scope.AplicacionERPHappgi = newPageTitle;
        document.getElementById('estilos').href = 'https://cdn3.devexpress.com/jslib/22.2.4/css/dx.carmine.compact.css';

        document.getElementById('cuerpo').src = '../../assets/img/LogoAplicacion.png';

        document.getElementById('divpanelmaster').style.background = '#f05b41';

        document.getElementById('divImgLoading').src = '../../assets/img/Loading.gif';
        document.getElementById('divImgLoading2').src = '../../assets/img/Loading.gif';


        document.getElementById('cuerpoimgCliente').style.display = 'none';

    } else {
        $rootScope.AplicativoW = 0;
        newPageTitle = 'HGI ERP';
        document.title = newPageTitle;
        $scope.color_aplicativo = "#001689";
        $scope.AplicacionERPHappgi = newPageTitle;
        document.getElementById('estilos').href = 'https://cdn3.devexpress.com/jslib/21.2.3/css/dx.light.compact.css';

        try {
            document.getElementById('estilos2').href = '../../assets/css/components.min.hgi.css';
            document.getElementById('estilos3').href = '../../assets/css/bootstrap.min.hgi.css';
        } catch (e) { }

        //document.getElementById('cuerpo').style.display = 'none';
        document.getElementById('cuerpo').style.display = 'block';
        //document.getElementById('cuerpo').src = '../../../assets/img/FondoERPWeb.png';
        document.getElementById('cuerpo').src = '../../assets/img/LogoAplicacionERP.png';

        //document.getElementById('cuerpo').style.opacity = '1';
        //document.getElementById('cuerpo').style.width = '100%';
        //document.getElementById('cuerpo').style.marginLeft = '0px';
        //document.getElementById('cuerpo').style.marginRight = '0px';
        //document.getElementById('cuerpo').style.maxHeight = '500px';

        document.getElementById('divpanelmaster').style.background = '#001689';

        try {
            document.getElementById('lstMisServicios').style.display = 'none'
        } catch (e) { }

        document.getElementById('divImgLoading').src = '../../assets/img/LoadingERP.gif';
        document.getElementById('divImgLoading2').src = '../../assets/img/LoadingERP.gif';

        document.getElementById('ImgLogoApp').src = '../../../assets/img/LogoAplicacionBlanco.png';

        //**** Cambiar imagen de la empresa
        document.getElementById('cuerpoimgCliente').style.margin = '0%';
        document.getElementById('cuerpoimgCliente').style.maxWidth = '300px';
        document.getElementById('cuerpoimgCliente').style.opacity = '1';
        //****

        $(document).ready(function () {
            // Eliminar ícono Info aplicación del menú principal
            $("#itemMenu_InfoAplicacion").remove();

            // Eliminar ícono Manuales del menú principal
            $("#LinkManualUsuarioApp").remove();
        });
    }

    const TabsMenu = $('#TabsMenu').dxTabPanel({
        itemTitleTemplate: titleTemplate,
        itemTemplate,
        deferRendering: false,
        showNavButtons: true,
        repaintChangesOnly: true,
        onSelectionChanged(e) {
            // Mover scroll 1px para quitar efecto (loading) gris en los registros de los grid ocacionado por scroll virtual del DataGrid
            var scrollPosition = $(window).scrollTop();
            $(window).scrollTop(scrollPosition + 1);
            //window.scrollTo(0, 0);

            // Ocultar Selector de columnas de los DataGrids al cambiar de pestaña
            $("body > div.dx-overlay-wrapper.dx-datagrid-column-chooser.dx-popup-wrapper.dx-datagrid-column-chooser-mode-select > div > div.dx-toolbar.dx-widget.dx-visibility-change-handler.dx-collection.dx-popup-title.dx-has-close-button > div > div.dx-toolbar-after > div > div > div").click();

            if (e.addedItems.length > 0) {
                var info_pagina = GetRutaUrl(e.addedItems[0].Ruta);
                $('#lbltituloPagina').text(info_pagina.tituloPagina);
                $('#lblRutaPagina').text(info_pagina.rutaPagina);

                generar_analytics("CambioTabs", info_pagina.tituloPagina);
            }
        },
    }).dxTabPanel('instance');
    $('#TabsMenu').hide();

    $rootScope.ListaTabsMenu = function (permiso, titulo, ruta, elimina, Icono) {
        var lista_tabs = [], agrega_item = true;

        var cod_app = sessionStorage.getItem("AplicacionCodigo");

        if (ruta == "MovimientosDeCaja") {
            SrvUsuariosPerfil.ObtenerPerfilAdmin().then(function (resp) {
                var PerfilAdmin = resp;
                if (PerfilAdmin) {
                    HabilitarMovCajas = true;
                    agregarListaMenu(lista_tabs, agrega_item, cod_app, permiso, titulo, ruta, elimina, Icono);
                } else {
                    // Consulta si tiene cajas asignadas
                    SrvCajas.ObtenerAsignado().then(function (resp2) {
                        if (resp2.length != 0) {
                            HabilitarMovCajas = true;
                            agregarListaMenu(lista_tabs, agrega_item, cod_app, permiso, titulo, ruta, elimina, Icono);
                        } else {
                            HabilitarMovCajas = false;
                            LoadSwalBasic('warning', 'Notificación', 'El usuario actual no tiene cajas asociadas para realizar movimientos', 'btn btn-warning', 'Aceptar');
                        }
                    })
                }
            });
        } else {
            agregarListaMenu(lista_tabs, agrega_item, cod_app, permiso, titulo, ruta, elimina, Icono);
        }

    };

    function agregarListaMenu(lista_tabs, agrega_item, cod_app, permiso, titulo, ruta, elimina, Icono) {
        if (ruta == "MovimientosDeCaja" && HabilitarMovCajas == false) {
            LoadSwalBasic('warning', 'Notificación', 'El usuario actual no tiene cajas asociadas para realizar movimientos', 'btn btn-warning', 'Aceptar');
        } else {
            if (cod_app == null) {
                var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
                cod_app = datos_usuario[0].Aplicacion;
            }

            switch (cod_app) {
                case "23":
                    //Administración
                    lista_tabs = sessionStorage.getItem("TabsAdm");
                    break;
                case "24":
                    //Contabilidad
                    lista_tabs = sessionStorage.getItem("TabsCon");
                    break;
                case "25":
                    //Nómina
                    lista_tabs = sessionStorage.getItem("TabsNom");
                    break;
                case "26":
                    //POS
                    lista_tabs = sessionStorage.getItem("TabsPos");
                    break;
                case "27":
                    //CRM
                    lista_tabs = sessionStorage.getItem("TabsCrm");
                    break;
                case "28":
                    //WMS
                    lista_tabs = sessionStorage.getItem("TabsWms");
                    break;
            }

            lista_tabs = JSON.parse(lista_tabs);

            if (elimina) {
                for (var i = 0; i < lista_tabs.length; i++) {
                    if (lista_tabs[i].Permiso == permiso) {
                        lista_tabs.splice(i, 1);

                        const index = TabsMenu.option('dataSource').indexOf(lista_tabs[i]);

                        TabsMenu.option('dataSource', lista_tabs)
                        if (index >= lista_tabs.length && index > 0)
                            TabsMenu.option('selectedIndex', index - 1);

                        break;
                    }
                }
            } else {
                var item = { Permiso: permiso, Ruta: ruta, Titulo: titulo, Icon: Icono };

                if (lista_tabs == null || lista_tabs == undefined || lista_tabs == '') {
                    lista_tabs = [];
                    agrega_item = true;
                }
                else {
                    for (var i = 0; i < lista_tabs.length; i++) {
                        if (lista_tabs[i].Permiso == permiso) {
                            agrega_item = false;

                            TabsMenu.option('selectedIndex', i);
                            break;
                        }
                    }
                }

                if (agrega_item) {
                    lista_tabs.push(item);

                    var tabPanelItems = TabsMenu.option('dataSource');

                    if (tabPanelItems == null) {
                        tabPanelItems = [];
                    }

                    tabPanelItems.push(item);
                    TabsMenu.option('dataSource', tabPanelItems);
                    TabsMenu.option('selectedIndex', tabPanelItems.length - 1);
                }
            }

            if (lista_tabs.length == 0) {
                $('#lbltituloPagina').text("");
                $('#lblRutaPagina').text("Inicio");

                $('#FondoIndex').show();
                $('#TabsMenu').hide();

                switch (cod_app) {
                    case "23":
                        //Administración
                        sessionStorage.removeItem("TabsAdm"), agrega_item = true;
                        break;
                    case "24":
                        //Contabilidad
                        sessionStorage.removeItem("TabsCon"), agrega_item = true;
                        break;
                    case "25":
                        //Nómina
                        sessionStorage.removeItem("TabsNom"), agrega_item = true;
                        break;
                    case "26":
                        //Pos
                        sessionStorage.removeItem("TabsPos"), agrega_item = true;
                        break;
                    case "27":
                        //Crm
                        sessionStorage.removeItem("TabsCrm"), agrega_item = true;
                        break;
                    case "28":
                        //Wms
                        sessionStorage.removeItem("TabsWms"), agrega_item = true;
                        break;
                }

            } else {
                $('#FondoIndex').hide();
                $('#TabsMenu').show();

                switch (cod_app) {
                    case "23":
                        //Administración
                        sessionStorage.setItem("TabsAdm", JSON.stringify(lista_tabs));
                        break;
                    case "24":
                        //Contabilidad
                        sessionStorage.setItem("TabsCon", JSON.stringify(lista_tabs));
                        break;
                    case "25":
                        //Nómina
                        sessionStorage.setItem("TabsNom", JSON.stringify(lista_tabs));
                        break;
                    case "26":
                        //Pos
                        sessionStorage.setItem("TabsPos", JSON.stringify(lista_tabs));
                        break;
                    case "27":
                        //Crm
                        sessionStorage.setItem("TabsCrm", JSON.stringify(lista_tabs));
                        break;
                    case "28":
                        //Crm
                        sessionStorage.setItem("TabsWms", JSON.stringify(lista_tabs));
                        break;
                }
            }
        }
    }

    $rootScope.CargarTabs = function () {
        var lista_tabs = [];

        var cod_app = sessionStorage.getItem("AplicacionCodigo");

        if (cod_app == null) {
            var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

            // Validar si usuario inició sesión
            if (datos_usuario != null) {
                cod_app = datos_usuario[0].Aplicacion;
            } else {
                // Regirecionar usuario al login
                location.href = "/";
            }
        }

        switch (cod_app) {
            case "23":
                //Administración
                sessionStorage.removeItem("TabsAdm"), agrega_item = true;
                break;
            case "24":
                //Contabilidad
                sessionStorage.removeItem("TabsCon"), agrega_item = true;
                break;
            case "25":
                //Nómina
                sessionStorage.removeItem("TabsNom"), agrega_item = true;
                break;
            case "26":
                //Pos
                sessionStorage.removeItem("TabsPos"), agrega_item = true;
                break;
            case "27":
                //Crm
                sessionStorage.removeItem("TabsCrm"), agrega_item = true;
                break;
            case "28":
                //Wms
                sessionStorage.removeItem("TabsWms"), agrega_item = true;
                break;
        }

        //lista_tabs = JSON.parse(lista_tabs);

        if (lista_tabs == null || lista_tabs.length == 0) {
            $('#FondoIndex').show();
            $('#TabsMenu').hide();
        }
        else {
            $('#FondoIndex').hide();
            $('#TabsMenu').show();
            TabsMenu.option('dataSource', lista_tabs);
            TabsMenu.option('selectedIndex', 0);
        }
    };

    function itemTemplate(itemData, itemIndex, itemElement) {
        var info_pagina = GetRutaUrl(itemData.Ruta);
        var ruta = "'" + info_pagina.templateUrl + "'";

        $('<div id="TabC' + itemData.Permiso + '">').append($compile('<ng-include id="Include' + itemData.Permiso + '" src="' + ruta + '"></ng-include>')($scope)).appendTo(itemElement);
    }

    function titleTemplate(itemData, itemIndex, itemElement) {
        itemElement.append($('<i style="margin: -10px 5px -10px 0px; font-size: 14px !important">').addClass(itemData.Icon));
        itemElement.append($('<span>').text(`${itemData.Titulo}`));
        if (!itemData.isLast) {
            itemElement.append(
                $('<i style="margin-left: 5px !important; font-size:14px !important; color: red !important">').addClass('dx-icon').addClass('dx-icon-close').click(() => {
                    $rootScope.ListaTabsMenu(itemData.Permiso, itemData.Ruta, itemData.Titulo, true);
                }));
        }

    };

    function GetRutaUrl(pagina) {
        var PageInfo = {};
        var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

        switch (pagina) {

            case "Productos":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/ProductosConsulta.html", tituloPagina: "Maestro de Productos", rutaPagina: "", rutaPagina: "Productos" };
                break;
            case "Tipos":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/TiposConsulta.html", tituloPagina: "Maestro de Tipos", rutaPagina: "Tipos" };
                break;
            case "Lineas":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/LineasConsulta.html", tituloPagina: "Maestro de Líneas", rutaPagina: "Líneas" };
                break;
            case "Ensamble":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/EnsambleConsulta.html", tituloPagina: "Productos Ensamblados", rutaPagina: "Ensamble" };
                break;
            case "Clases":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/ClasesConsulta.html", tituloPagina: "Maestro de Clases", rutaPagina: "Clases" };
                break;
            case "Grupos":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/GruposConsulta.html", tituloPagina: "Maestro de Grupos de Productos", rutaPagina: "Grupos de Productos" };
                break;
            case "Estaciones":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/EstacionesPosConsulta.html", tituloPagina: "Maestro de Estaciones", rutaPagina: "Estaciones" };
                break;
            case "Colores":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/ColoresConsulta.html", tituloPagina: "Maestro de Colores", rutaPagina: "Colores" };
                break;
            case "Tallas":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/TallasConsulta.html", tituloPagina: "Maestro de Tallas", rutaPagina: "Tallas" };
                break;
            case "Establecimientos":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/EstablecimientosConsulta.html", tituloPagina: "Maestro de Establecimientos", rutaPagina: "Establecimientos" };
                break;
            case "ProdParametro1":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/ProdParametro1Consulta.html", tituloPagina: "Maestro de Producto Parametro1", rutaPagina: "Producto Parametro1" };
                break;
            case "ProdParametro2":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/ProdParametro2Consulta.html", tituloPagina: "Maestro de Producto Parametro2", rutaPagina: "Producto Parametro2" };
                break;
            case "ProdParametro3":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/ProdParametro3Consulta.html", tituloPagina: "Maestro de Producto Parametro3", rutaPagina: "Producto Parametro3" };
                break;
            case "ProdParametro4":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/ProdParametro4Consulta.html", tituloPagina: "Maestro de Producto Parametro4", rutaPagina: "Producto Parametro4" };
                break;
            case "ProdParametro5":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/ProdParametro5Consulta.html", tituloPagina: "Maestro de Producto Parametro5", rutaPagina: "Producto Parametro5" };
                break;
            case "ProdParametro6":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/ProdParametro6Consulta.html", tituloPagina: "Maestro de Producto Parametro6", rutaPagina: "Producto Parametro6" };
                break;
            case "ProductosGestion":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/ProductosGestion.html", tituloPagina: "", rutaPagina: "" };
                break;
            case "CambioPeriodo":
                PageInfo = { templateUrl: "../Pages/Administracion/CambioPeriodo.html", tituloPagina: "Cambio Periodo", rutaPagina: "Cambio Periodo" };
                break;
            case "CategoriasProd":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/Generales/CategoriasProdConsulta.html", tituloPagina: "Categorias", rutaPagina: "Categorias" };
                break;
            case "Caracteristicas":
                PageInfo = { templateUrl: "../Pages/Administrativo/Productos/Generales/CaracteristicasConsulta.html", tituloPagina: "Caracteristicas", rutaPagina: "Caracteristicas" };
                break;

                /*IMPUESTOS Y UNIDADES*/
            case "Monedas":
                PageInfo = { templateUrl: "../Pages/General/ImpuestosUnidades/MonedasConsulta.html", tituloPagina: "Maestro de Monedas", rutaPagina: "Monedas" };
                break;
            case "Unidades":
                PageInfo = { templateUrl: "../Pages/General/ImpuestosUnidades/UnidadesConsulta.html", tituloPagina: "Maestro de Unidades", rutaPagina: "Unidades" };
                break;
            case "Unidades_Consulta.html":
                PageInfo = { templateUrl: "../Pages/General/ImpuestosUnidades/UnidadesGestion.html", tituloPagina: "", rutaPagina: "" };
                break;
            case "TarifasIva":
                PageInfo = { templateUrl: "../Pages/General/ImpuestosUnidades/TarifasIvaConsulta.html", tituloPagina: "Maestro de Tarifas de IVA", rutaPagina: "Tarifas de IVA" };
                break;
            case "TarifasRtFte":
                PageInfo = { templateUrl: "../Pages/General/ImpuestosUnidades/TarifasRetencionesConsulta.html", tituloPagina: "Maestro de Retenciones", rutaPagina: "Retenciones" };
                break;
            case "TarifasImpuesto1":
                PageInfo = { templateUrl: "../Pages/General/ImpuestosUnidades/TarifasImpto1Consulta.html", tituloPagina: "Maestro de Tarifas de Impuestos 1", rutaPagina: "Tarifas de Impuestos 1" };
                break;
            case "FormasPago":
                PageInfo = { templateUrl: "../Pages/General/ImpuestosUnidades/FormasPagoConsulta.html", tituloPagina: "Maestro Formas de Pago", rutaPagina: "Formas Pago" };
                break;
            case "ConceptosPago":
                PageInfo = { templateUrl: "../Pages/General/ImpuestosUnidades/ConceptosPagoConsulta.html", tituloPagina: "Maestro de Conceptos de Pago", rutaPagina: "Conceptos Pago" };
                break;
            case "EntidadesFinancieras":
                PageInfo = { templateUrl: "../Pages/General/ImpuestosUnidades/EntidadesFinancierasConsulta.html", tituloPagina: "Maestro de Entidades Financieras", rutaPagina: "Entidades Financieras" };
                break;
            case "TarifasCree":
                PageInfo = { templateUrl: "../Pages/General/ImpuestosUnidades/TarifasCreeConsulta.html", tituloPagina: "Maestro de Tarifas Cree", rutaPagina: "Tarifas Cree" };
                break;
            case "Bancos":
                PageInfo = { templateUrl: "../Pages/General/ImpuestosUnidades/BancosConsulta.html", tituloPagina: "Maestro de Bancos", rutaPagina: "Bancos" };
                break;
            case "Denominaciones":
                PageInfo = { templateUrl: "../Pages/Pos/Archivos/ImpuestosUnidades/DenominacionesConsulta.html", tituloPagina: "Maestro de Denominaciones", rutaPagina: "Denominaciones" };
                break;

                /*DOCUMENTOS*/
            case "Documentos":
                PageInfo = { templateUrl: "../Pages/Administrativo/Documentos/DocumentosConsulta.html", tituloPagina: "Consulta de Documentos", rutaPagina: "Consulta de Documentos" };
                break;
            case "DocumentosGestion/:IdSeguridad":
                PageInfo = { templateUrl: "../Pages/Administrativo/Documentos/DocumentosGestion.html", tituloPagina: "Documentos", rutaPagina: "Documentos" };
                break;
            case "DocumentosGestion":
                PageInfo = { templateUrl: "../Pages/Administrativo/Documentos/DocumentosGestion.html", tituloPagina: "Documentos", rutaPagina: "Documentos" };
                break;
            case "FacturaE":
                PageInfo = { templateUrl: "../Pages/Administrativo/Movimientos/DocumentosElectronicosConsulta.html", tituloPagina: "Facturación Electrónica", rutaPagina: "Facturación Electrónica" };
                break;
            case "AdquirienteFE":
                PageInfo = { templateUrl: "../Pages/Administrativo/Movimientos/DocumentosElectronicosAdquiriente.html", tituloPagina: "Consulta de Documentos por Adquiriente", rutaPagina: "Consulta de Documentos por Adquiriente" };
                break;
            case "DocumentosPago":
                PageInfo = { templateUrl: "../Pages/Administrativo/Movimientos/DocumentosPagoConsulta.html", tituloPagina: "Consulta de Pagos", rutaPagina: "Consulta de Pagos" };
                break;
            case "Causaciones":
                PageInfo = { templateUrl: "../Pages/Administrativo/Movimientos/DocumentosCausacionesConsulta.html", tituloPagina: "Consulta de Causaciones", rutaPagina: "Consulta de Causaciones" };
                break;
            case "DocumentosCausacionesGestion/:IdSeguridad":
                PageInfo = { templateUrl: "../Pages/Administrativo/Movimientos/DocumentosCausacionesGestion.html", tituloPagina: "Causaciones", rutaPagina: "Causaciones" }; //REVISAR REDIRECCIÓN
                break;
            case "DocumentosCausacionesGestion":
                PageInfo = { templateUrl: "../Pages/Administrativo/Movimientos/DocumentosCausacionesGestion.html", tituloPagina: "Causaciones", rutaPagina: "Causaciones" }; //REVISAR REDIRECCIÓN
                break;

                /*MOVIMIENTOS*/
                /*HERRAMIENTAS*/
            case "TomaFisica":
                PageInfo = { templateUrl: "../Pages/Administrativo/Movimientos/Herramientas/TomaFisicaConsulta.html", tituloPagina: "Toma Fisica", rutaPagina: "Toma Fisica" };
                break;

                /*UTILITARIOS*/
            case "Activar":
                PageInfo = { templateUrl: "../Pages/General/Utilitarios/ActivarDocumentos.html", tituloPagina: "Activación de Documentos", rutaPagina: "Activar" };
                break;
            case "UtilidadesGenerales":
                PageInfo = { templateUrl: "../Pages/General/Utilitarios/UtilidadesGenerales.html", tituloPagina: "Utilidades Generales", rutaPagina: "UtilidadesGenerales" };
                break;
            case "DispersionFondosAd":
                PageInfo = { templateUrl: "../Pages/Administrativo/Utilitarios/Tesoreria/DispersionFondosAd.html", tituloPagina: "Dispersión de Fondos", rutaPagina: "DispersionFondosAd" };
                break;
            case "ParametrizacionPuntos":
                PageInfo = { templateUrl: "../Pages/General/Utilitarios/ParametrizacionPuntos.html", tituloPagina: "Parametrización Puntos", rutaPagina: "ParametrizacionPuntos" };
                break;
            case "GestionOfertas":
                PageInfo = { templateUrl: "../Pages/General/Utilitarios/PromocionConsulta.html", tituloPagina: "Ofertas", rutaPagina: "GestionOfertas" };
                break;
            case "ImpresionEtiquetas":
                PageInfo = { templateUrl: "../Pages/General/Utilitarios/ImpresionEtiquetas.html", tituloPagina: "Impresión de etiquetas", rutaPagina: "ImpresionEtiquetas" };
                break;
            case "GestionTemporales":
                PageInfo = { templateUrl: "../Pages/General/Utilitarios/GestionTemporales.html", tituloPagina: "Gestion de Temporales", rutaPagina: "GestionTemporales" };
                break;

                /*TRANSACCIONES*/
            case "Transacciones":
                PageInfo = { templateUrl: "../Pages/General/Transacciones/TransaccionesConsulta.html", tituloPagina: "Maestro de Transacciones", rutaPagina: "Transacciones" };
                break;
            case "TransaccionesGestion/:IdSeguridad":
                PageInfo = { templateUrl: "../Pages/General/Transacciones/TransaccionesGestion.html", tituloPagina: "Maestro de Transacciones", rutaPagina: "Transacciones" };
                break;
            case "TransaccionesGestion":
                PageInfo = { templateUrl: "../Pages/General/Transacciones/TransaccionesGestion.html", tituloPagina: "Maestro de Transacciones", rutaPagina: "Transacciones" };
                break;

                /*CONFIGURACIÓN*/
            case "Empresas":
                PageInfo = { templateUrl: "../Pages/General/Configuracion/EmpresasConsulta.html", tituloPagina: "Maestro de Empresas", rutaPagina: "Empresas" };
                break;
            case "Calendario":
                PageInfo = { templateUrl: "../Pages/General/Configuracion/CalendarioConsulta.html", tituloPagina: "Calendario " + datos_usuario[0].IntAnoAd, rutaPagina: "Calendario" };
                break;
            case "Formatos":
                PageInfo = { templateUrl: "../Pages/Administracion/FormatosConsulta.html", tituloPagina: "Formatos", rutaPagina: "Formatos" };
                break;
            case "ParametrosGenerales":

                var ruta_prm = (sessionStorage.getItem("AplicacionCodigo") == 23) ? "Administración"
				: (sessionStorage.getItem("AplicacionCodigo") == 24) ? "Contabilidad"
				: (sessionStorage.getItem("AplicacionCodigo") == 25) ? "Nómina"
				: "ParametrosGenerales";

                PageInfo = { templateUrl: "../Pages/General/Configuracion/ParametrosGenerales.html", tituloPagina: "Parámetros Generales", rutaPagina: ruta_prm };
                break;

                /*USUARIOS Y PERMISOS*/
            case "Usuarios":
                PageInfo = { templateUrl: "../Pages/General/Usuarios/UsuariosConsulta.html", tituloPagina: "Maestro de Usuarios", rutaPagina: "Usuarios" };
                break;
            case "UsuariosPermisos":
                PageInfo = { templateUrl: "../Pages/General/Usuarios/UsuariosPermisos.html", tituloPagina: "Permisos X Usuario", rutaPagina: "Permisos X Usuario" };
                break;

                /*PERFILES*/
            case "Perfiles":
                PageInfo = { templateUrl: "../Pages/General/Perfiles/PerfilesConsulta.html", tituloPagina: "Maestro de Perfiles", rutaPagina: "Perfiles" };
                break;
            case "PermisosPerfil":
                PageInfo = { templateUrl: "../Pages/General/Perfiles/PermisosPerfilConsulta.html", tituloPagina: "Permisos X Perfil", rutaPagina: "Permisos X Perfil" };
                break;
            case "UsuariosPerfil":
                PageInfo = { templateUrl: "../Pages/General/Perfiles/UsuariosPerfil.html", tituloPagina: "Usuarios X Perfil", rutaPagina: "Usuarios Perfil" };
                break;

                /*INTERFAZ*/
            case "Contabilidad":
                PageInfo = { templateUrl: "../Pages/General/Interfaz/Contabilidad.html", tituloPagina: "Interfaz Contable", rutaPagina: "Interfaz Contable" };
                break;
            case "Archivos":
                PageInfo = { templateUrl: "../Pages/General/Interfaz/Archivos.html", tituloPagina: "Interfaz", rutaPagina: "Interfaz" };
                break;
            case "Movimiento":
                PageInfo = { templateUrl: "../Pages/General/Interfaz/Movimiento.html", tituloPagina: "Movimiento", rutaPagina: "Interfaz Movimiento" };
                break;

                /*LOCALIZACIÓN*/
            case "Barrios":
                PageInfo = { templateUrl: "../Pages/General/Localizacion/BarriosConsulta.html", tituloPagina: "Maestro de Barrios", rutaPagina: "Barrios" };
                break;
            case "Bodegas":
                PageInfo = { templateUrl: "../Pages/General/Localizacion/BodegasConsulta.html", tituloPagina: "Maestro de Bodegas", rutaPagina: "Bodegas" };
                break;
            case "CentrosCostos":
                PageInfo = { templateUrl: "../Pages/General/Localizacion/CentrosCostosConsulta.html", tituloPagina: "Maestro de Centros de Costos", rutaPagina: "Centros Costos" };
                break;
            case "Ciudades":
                PageInfo = { templateUrl: "../Pages/General/Localizacion/CiudadesConsulta.html", tituloPagina: "Maestro de Ciudades", rutaPagina: "Ciudades" };
                break;
            case "Sectores":
                PageInfo = { templateUrl: "../Pages/General/Localizacion/SectoresConsulta.html", tituloPagina: "Maestro de Sectores", rutaPagina: "Sectores" };
                break;
            case "SubCentrosCostos":
                PageInfo = { templateUrl: "../Pages/General/Localizacion/SubCentrosCostosConsulta.html", tituloPagina: "Maestro de SubCentros de Costos", rutaPagina: "SubCentros Costos" };
                break;
            case "Sucursales":
                PageInfo = { templateUrl: "../Pages/General/Localizacion/SucursalesConsulta.html", tituloPagina: "Maestro de Sucursales", rutaPagina: "Sucursales" };
                break;
            case "Zonas":
                PageInfo = { templateUrl: "../Pages/General/Localizacion/ZonasConsulta.html", tituloPagina: "Maestro de Zonas", rutaPagina: "Zonas" };
                break;

                /*TERCEROS*/
            case "ActividadesEconomicas":
                PageInfo = { templateUrl: "../Pages/General/Terceros/ActividadesEconomicasConsulta.html", tituloPagina: "Maestro de Actividades Económicas", rutaPagina: "Actividades Económicas" };
                break;
            case "Cargos":
                PageInfo = { templateUrl: "../Pages/General/Terceros/CargosConsulta.html", tituloPagina: "Maestro de Cargos", rutaPagina: "Cargos" };
                break;
            case "Terceros":
                PageInfo = { templateUrl: "../Pages/General/Terceros/TercerosConsulta.html", tituloPagina: "Maestro de Terceros", rutaPagina: "Terceros" };
                break;
            case "TiposTercero":
                PageInfo = { templateUrl: "../Pages/General/Terceros/TiposTercerosConsulta.html", tituloPagina: "Maestro de Tipos de Terceros", rutaPagina: "Tipos Terceros" };
                break;
            case "Vendedores":
                PageInfo = { templateUrl: "../Pages/General/Terceros/VendedoresConsulta.html", tituloPagina: "Maestro de Vendedores", rutaPagina: "Vendedores" };
                break;
            case "TerParametro1":
                PageInfo = { templateUrl: "../Pages/General/Terceros/TerParametro1Consulta.html", tituloPagina: "Maestro de Parametro 1", rutaPagina: "Parametro 1" };
                break;
            case "TerParametro2":
                PageInfo = { templateUrl: "../Pages/General/Terceros/TerParametro2Consulta.html", tituloPagina: "Maestro de Parametro 2", rutaPagina: "Parametro 2" };
                break;
            case "TerParametro3":
                PageInfo = { templateUrl: "../Pages/General/Terceros/TerParametro3Consulta.html", tituloPagina: "Maestro de Parametro 3", rutaPagina: "Parametro 3" };
                break;
            case "TerParametro4":
                PageInfo = { templateUrl: "../Pages/General/Terceros/TerParametro4Consulta.html", tituloPagina: "Maestro de Parametro 4", rutaPagina: "Parametro 4" };
                break;
            case "TerParametro5":
                PageInfo = { templateUrl: "../Pages/General/Terceros/TerParametro5Consulta.html", tituloPagina: "Maestro de Parametro 5", rutaPagina: "Parametro 5" };
                break;
            case "Parentesco":
                PageInfo = { templateUrl: "../Pages/General/Terceros/ParentescoConsulta.html", tituloPagina: "Parentesco", rutaPagina: "Parentesco" };
                break;
            case "CategoriasPuntos":
                PageInfo = { templateUrl: "../Pages/General/Terceros/CategoriaPuntosConsulta.html", tituloPagina: "Caterogias Puntos", rutaPagina: "Categorias Puntos" };
                break;
                /*INFORMES ADMINISTRATIVO*/
            case "InformesCartera":
                PageInfo = { templateUrl: "../Pages/General/Informes/InformesCartera.html", tituloPagina: "Informes de Cartera", rutaPagina: "Informes" };
                break;
            case "InformesCostos":
                PageInfo = { templateUrl: "../Pages/General/Informes/InformesCostos.html", tituloPagina: "Informes de Costos", rutaPagina: "Informes" };
                break;
            case "InformesDeDocumentos":
                PageInfo = { templateUrl: "../Pages/General/Informes/InformesDocumentos.html", tituloPagina: "Informes de Documentos", rutaPagina: "Informes" };
                break;
            case "InformesInventario":
                PageInfo = { templateUrl: "../Pages/General/Informes/InformesInventarios.html", tituloPagina: "Informes de Inventarios", rutaPagina: "Informes" };
                break;
            case "InformesPedidos":
                PageInfo = { templateUrl: "../Pages/General/Informes/InformesPedidos.html", tituloPagina: "Informes de Pedidos", rutaPagina: "Informes" };
                break;
            case "InformesTesoreria":
                PageInfo = { templateUrl: "../Pages/General/Informes/InformesTesoreria.html", tituloPagina: "Informes de Tesorería", rutaPagina: "Informes" };
                break;

                /*CONTABILIDAD*/
            case "ConDocumentos":
                PageInfo = { templateUrl: "../Pages/Contable/Movimientos/ConDocumentosConsulta.html", tituloPagina: "Consulta de Documentos Contables", rutaPagina: "Consulta de Documentos Contables" };
                break;
            case "Comprobantes":
                PageInfo = { templateUrl: "../Pages/Contable/Comprobantes/ComprobantesConsulta.html", tituloPagina: "Maestro de Comprobantes", rutaPagina: "Maestro de Comprobantes" };
                break;
            case "PlanContable":
                PageInfo = { templateUrl: "../Pages/General/Contable/PlanContableConsulta.html", tituloPagina: "Plan Contable", rutaPagina: "Plan Contable" };
                break;
            case "GruposContables":
                PageInfo = { templateUrl: "../Pages/Contable/Procesos/GruposContablesConsulta.html", tituloPagina: "Maestro Grupos Contables", rutaPagina: "Grupos Contables" };
                break;
            case "CierreAnual":
                PageInfo = { templateUrl: "../Pages/Contable/Procesos/CierreAnualGestion.html", tituloPagina: "Cierre Anual", rutaPagina: "Cierre Anual" }; //REVISAR REDIRECCIÓN
                break;
            case "ActualizaMovimiento":
                PageInfo = { templateUrl: "../Pages/Contable/Procesos/ActualizaMovimiento.html", tituloPagina: "Actualiza Movimiento", rutaPagina: "ActualizaMovimiento" }; //REVISAR REDIRECCIÓN
                break;
            case "ExtractosBancarios":
                PageInfo = { templateUrl: "../Pages/Contable/Utilitarios/ExtractoGestion.html", tituloPagina: "Extractos Bancarios", rutaPagina: "ExtractosBancarios" };
                break;
            case "ConciliacionBancaria":
                PageInfo = { templateUrl: "../Pages/Contable/Utilitarios/ConciliacionBancaria.html", tituloPagina: "Conciliacion Bancaria", rutaPagina: "ConciliacionBancaria" };
                break;


                /*INFORMES CONTABLES*/
            case "InformesContables":
                PageInfo = { templateUrl: "../Pages/Contable/Informes/InformesContables.html", tituloPagina: "Informes Contables", rutaPagina: "Informes" };
                break;
            case "InformesTributarios":
                PageInfo = { templateUrl: "../Pages/Contable/Informes/InformesTributarios.html", tituloPagina: "Informes Tributarios", rutaPagina: "Informes" };
                break;

                /* NOMINA */
            case "ConceptosNomina":
                PageInfo = { templateUrl: "../Pages/Nomina/Configuracion/ConceptosNomConsulta.html", tituloPagina: "Maestro de Conceptos", rutaPagina: "Conceptos Nómina" };
                break;

                /* NOVEDADES NÓMINA */
            case "Novedades/Empleados":
                PageInfo = { templateUrl: "../Pages/Nomina/Novedades/NovedadesConsulta.html", tituloPagina: "Novedades Empleados", rutaPagina: "" };
                break;
            case "Novedades/Conceptos":
                PageInfo = { templateUrl: "../Pages/Nomina/Novedades/NovedadesConceptosConsulta.html", tituloPagina: "Novedades Conceptos", rutaPagina: "" };
                break;

                /* MAESTROS NÓMINA*/
            case "Empleados":
                PageInfo = { templateUrl: "../Pages/Nomina/Maestros/EmpleadosConsulta.html", tituloPagina: "Maestro de Empleados", rutaPagina: "Empleados" };
                break;
            case "Turnos":
                PageInfo = { templateUrl: "../Pages/Nomina/Maestros/TurnosConsulta.html", tituloPagina: "Maestro de Turnos", rutaPagina: "Turnos" };
                break;

                /* CONFIGURACIÓN NÓMINA */
            case "CalendarioNomina":
                PageInfo = { templateUrl: "../Pages/Nomina/Configuracion/CalendarioNomConsulta.html", tituloPagina: "Calendario " + datos_usuario[0].IntAnoAd, rutaPagina: "Calendario Nómina" };
                break;

                /* PROCESOS NÓMINA */
            case "LiquidacionPeriodo":
                PageInfo = { templateUrl: "../Pages/Nomina/Procesos/LiquidarPeriodoGestion.html", tituloPagina: "Proceso de Liquidación de Nómina", rutaPagina: "Liquidación" };
                break;

                /* INFORMES NÓMINA */
            case "PlanillaPago":
                PageInfo = { templateUrl: "../Pages/Nomina/Informes/PlanillaPago.html", tituloPagina: "Informes Nómina", rutaPagina: "Planilla Pago" };
                break;
            case "InformesNomina":
                PageInfo = { templateUrl: "../Pages/Nomina/Informes/InformeLiquidacion.html", tituloPagina: "Informes Liquidación", rutaPagina: "Informes" };
                break;

                /* UTILIDADES/REGISTRO */
            case "Registro":
                PageInfo = { templateUrl: "../Pages/Utilitarios/Hgi/Registro.html", tituloPagina: "Registro de Aplicativos", rutaPagina: "Registro" };
                break;
            case "NuevoCliente":
                PageInfo = { templateUrl: "../Pages/Utilitarios/Hgi/NuevoCliente.html", tituloPagina: "Crear nuevo Cliente", rutaPagina: "NuevoCliente" };
                break;
            case "PlanillaUnica":
                PageInfo = { templateUrl: "../Pages/Nomina/Utilitarios/PlanillaUnica.html", tituloPagina: "Planílla Única", rutaPagina: "PlanillaUnica" };
                break;

                /* UTILITARIOS NÓMINA */
            case "DispersionFondos":
                PageInfo = { templateUrl: "../Pages/Nomina/Utilitarios/DispersionFondos.html", tituloPagina: "Dispersión de Fondos", rutaPagina: "DispersionFondos" };
                break;

                /* HERRAMIENTAS */
                //ADMINISTRACIÓN
            case "NominaE":
                PageInfo = { templateUrl: "../Pages/Nomina/NominaE/DocumentosNominaElectronicaConsulta.html", tituloPagina: "Envío Nomina Electrónica", rutaPagina: "Envío Nomina Electrónica" };
                break;
            case "ParametrosAño":
                PageInfo = { templateUrl: "../Pages/Nomina/Herramientas/Administracion/ParametrosAnoConsulta.html", tituloPagina: "Parámetros Año", rutaPagina: "Parámetros Año" };
                break;
            case "Procesos/Inventario":
                PageInfo = { templateUrl: "../Pages/General/ProcesosGenerales.html", tituloPagina: "Inventario", rutaPagina: "ProcesosGenerales" }; //REVISAR REDIRECCIÓN
                sessionStorage.setItem("ProcesosGenerales", 0);
                break;
            case "Procesos/Inventarioconsaldoinicial":
                PageInfo = { templateUrl: "../Pages/General/ProcesosGenerales.html", tituloPagina: "Inventario Saldo Inicial", rutaPagina: "ProcesosGenerales" }; //REVISAR REDIRECCIÓN
                sessionStorage.setItem("ProcesosGenerales", 1);
                break;
            case "Cartera":
                PageInfo = { templateUrl: "../Pages/General/ProcesosCartera.html", tituloPagina: "Procesos Cartera", rutaPagina: "ProcesosCartera" };
                break;
            case "Pedidos":
                PageInfo = { templateUrl: "../Pages/General/ProcesosPedidos.html", tituloPagina: "Procesos Pedidos", rutaPagina: "ProcesosPedidos" };
                break;

                //REPORTES
            case "Reportes":
                //$routeParams.reporte = 2350011;
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;

                //REPORTES ADMINISTRATIVO
            case "ADRMaestros":
                $routeParams.reporte = 2350001;
                $routeParams.reporte_ruta = 'MAESTROS'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;
            case "ADRDocumentos":
                $routeParams.reporte = 2350011;
                $routeParams.reporte_ruta = 'DOCUMENTOS'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                //PageInfo = { templateUrl: "../Pages/General/Reportes/Administrativo/ADRDocumentos.html", tituloPagina: "Reportes Documentos Administrativo", rutaPagina: "Reportes Documentos Administrativo" };
                break;
            case "ADSRCartera":
                $routeParams.reporte = 2350012;
                $routeParams.reporte_ruta = 'CARTERA'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                //PageInfo = { templateUrl: "../Pages/General/Reportes/Administrativo/ADSRCartera.html", tituloPagina: "Reportes Cartera Administrativo", rutaPagina: "Reportes Cartera Administrativo" };
                break;
            case "ADRInventarios":
                $routeParams.reporte = 2350013;
                $routeParams.reporte_ruta = 'INVENTARIOS'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                //PageInfo = { templateUrl: "../Pages/General/Reportes/Administrativo/ADRInventarios.html", tituloPagina: "Reportes Inventarios Administrativo", rutaPagina: "Reportes Inventarios Administrativo" };
                break;
            case "ADRPedidos":
                $routeParams.reporte = 2350014;
                $routeParams.reporte_ruta = 'PEDIDOS'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                //PageInfo = { templateUrl: "../Pages/General/Reportes/Administrativo/ADRPedidos.html", tituloPagina: "Reportes Pedidos Administrativo", rutaPagina: "Reportes Pedidos Administrativo" };
                break;
            case "ADRTesoreria":
                $routeParams.reporte = 2350015;
                $routeParams.reporte_ruta = 'TESORERIA'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                //PageInfo = { templateUrl: "../Pages/General/Reportes/Administrativo/ADRTesoreria.html", tituloPagina: "Reportes Tesoreria Administrativo", rutaPagina: "Reportes Tesoreria Administrativo" };
                break;
            case "ADRProduccion":
                $routeParams.reporte = 2350016;
                $routeParams.reporte_ruta = 'PRODUCIÓN'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;
            case "ADRCostos":
                $routeParams.reporte = 2350022;
                $routeParams.reporte_ruta = 'COSTOS'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                //PageInfo = { templateUrl: "../Pages/General/Reportes/Administrativo/ADRCostos.html", tituloPagina: "Reportes Costos Administrativo", rutaPagina: "Reportes Costos Administrativo" };
                break;
            case "ADRSeguridad":
                $routeParams.reporte = 2350051;
                $routeParams.reporte_ruta = 'SEGURIDAD'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;


                //REPORTES CONTABLES
            case "CONRMaestros":
                $routeParams.reporte = 2450001;
                $routeParams.reporte_ruta = 'MAESTROS'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;
            case "CONRContables":
                $routeParams.reporte = 2450011;
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                //PageInfo = { templateUrl: "../Pages/General/Reportes/Contable/CONRContables.html", tituloPagina: "Reportes Contables Contable", rutaPagina: "Reportes Contables Contable" };
                break;
            case "CONRAdministrativos":
                $routeParams.reporte = 2450012;
                $routeParams.reporte_ruta = 'ADMINISTRACIÓN'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;
            case "CONRTributarios":
                $routeParams.reporte = 2450013;
                $routeParams.reporte_ruta = ''; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                //PageInfo = { templateUrl: "../Pages/General/Reportes/Contable/CONRTributarios.html", tituloPagina: "Reportes Tributarios Contable", rutaPagina: "Reportes Tributarios Contable" };
                break;
            case "CONRSeguridad":
                $routeParams.reporte = 2450021;
                $routeParams.reporte_ruta = 'SEGURIDAD'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;


                //REPORTES NÓMINA
            case "NOMRMaestros":
                $routeParams.reporte = 2550011;
                $routeParams.reporte_ruta = 'MAESTROS'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;
            case "NOMRInformesNomina":
                $routeParams.reporte = 2550021;
                $routeParams.reporte_ruta = 'NOMINA'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                //PageInfo = { templateUrl: "../Pages/General/Reportes/Nomina/NOMRInformesNomina.html", tituloPagina: "Reportes Informes Nomina", rutaPagina: "Reportes Informes Nomina" };
                break;
            case "NOMRPlanillaPago":
                $routeParams.reporte = 2550022;
                $routeParams.reporte_ruta = 'PLANILLA DE PAGO'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                //PageInfo = { templateUrl: "../Pages/General/Reportes/Nomina/NOMRPlanillaPago.html", tituloPagina: "Reportes Plantilla Pago", rutaPagina: "Reportes Plantilla Pago" };
                break;
            case "NOMRPrestaciones":
                $routeParams.reporte = 2550031;
                $routeParams.reporte_ruta = 'PRESTACIONES'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;
            case "NOMRSaldoContable":
                $routeParams.reporte = 2550032;
                $routeParams.reporte_ruta = 'SALDOS CONTABLES'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;
            case "NOMRSeguridadSocial":
                $routeParams.reporte = 2550041;
                $routeParams.reporte_ruta = 'SEGURIDAD SOCIAL'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;
            case "NOMRCertificados":
                $routeParams.reporte = 2550051;
                $routeParams.reporte_ruta = 'CERTIFICADOS'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;
            case "NOMROtros":
                $routeParams.reporte = 2550052;
                $routeParams.reporte_ruta = 'OTROS'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;
            case "POSRSeguridad":
                $routeParams.reporte = 2550061;
                $routeParams.reporte_ruta = 'SEGURIDAD'; 
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;


                //REPORTES POS
            case "POSRCartera":
                $routeParams.reporte = 2650024;
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                //PageInfo = { templateUrl: "../Pages/General/Reportes/POS/POSRCartera.html", tituloPagina: "Reportes Cartera", rutaPagina: "Reportes Cartera" };
                break;
            case "POSRCostos":
                $routeParams.reporte = 2650031;
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                //PageInfo = { templateUrl: "../Pages/General/Reportes/POS/POSRCostos.html", tituloPagina: "Reportes Costos", rutaPagina: "Reportes Costos" };
                break;
            case "POSRDocumentos":
                $routeParams.reporte = 2650021;
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                //PageInfo = { templateUrl: "../Pages/General/Reportes/POS/POSRDocumentos.html", tituloPagina: "Reportes Documentos", rutaPagina: "Reportes Documentos" };
                break;
            case "POSRPuntodeVenta":
                $routeParams.reporte = 2650022;
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                //PageInfo = { templateUrl: "../Pages/General/Reportes/POS/POSRPuntoDeVenta.html", tituloPagina: "Reportes de Punto de venta", rutaPagina: "Reportes de Punto de venta" };
                break;
            case "POSRInventarios":
                $routeParams.reporte = 2650023;
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                //PageInfo = { templateUrl: "../Pages/General/Reportes/POS/POSRInventarios.html", tituloPagina: "Reportes Inventarios", rutaPagina: "Reportes Inventarios" };
                break;
            case "POSRMaestros":
                $routeParams.reporte = 2650011;
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                //PageInfo = { templateUrl: "../Pages/General/Reportes/POS/POSRMaestros.html", tituloPagina: "Reportes Maestros", rutaPagina: "Reportes Maestros" };
                break;
            case "POSRSeguridad":
                $routeParams.reporte = 2650041;
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                //PageInfo = { templateUrl: "../Pages/General/Reportes/POS/POSRSeguridad.html", tituloPagina: "Reportes Seguridad", rutaPagina: "Reportes Seguridad" };
                break;

                //REPORTES CRM
            case "CRMRMaestros":
                $routeParams.reporte = 2750001;
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;
            case "CRMRServicios":
                $routeParams.reporte = 2750011;
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;
            case "CRMRGestionComercial":
                $routeParams.reporte = 2750012;
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;
            case "CRMRSeguridad":
                $routeParams.reporte = 2750021;
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;

                //REPORTES WMS
            case "WMSRMaestros":
                $routeParams.reporte = 2850001;
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;
            case "WMSRPedidos":
                $routeParams.reporte = 2850021;
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;
            case "WMSRSeguridad":
                $routeParams.reporte = 2850031;
                PageInfo = { templateUrl: "../Pages/General/Reportes/Reportes.html", tituloPagina: "Reportes", rutaPagina: "Reportes" };
                break;

            case "ReportesConsulta":
                PageInfo = { templateUrl: "../Pages/General/Reportes/ReportesConsulta.html", tituloPagina: "Maestro de Reportes", rutaPagina: "Reportes" };
                break;

                //PROPIEDAD HORIZONTAL
            case "InmueblesPH":
                PageInfo = { templateUrl: "../Pages/Administrativo/PropiedadHorizontal/Generales/LocalesConsulta.html", tituloPagina: "Inmuebles", rutaPagina: "Locales" };
                break;
            case "HorariosPH":
                PageInfo = { templateUrl: "../Pages/Administrativo/PropiedadHorizontal/Generales/LocalesAperturaConsulta.html", tituloPagina: "Horarios", rutaPagina: "LocalesApertura" };
                break;
            case "FacturacionPH":
                PageInfo = { templateUrl: "../Pages/Administrativo/PropiedadHorizontal/Generales/FacturaSerieConsulta.html", tituloPagina: "Facturación", rutaPagina: "FacturaSerie" };
                break;
            case "NovedadesPH":
                PageInfo = { templateUrl: "../Pages/Administrativo/PropiedadHorizontal/Generales/NovedadesDocumentosConsulta.html", tituloPagina: "Novedades", rutaPagina: "NovedadesDocumentos" };
                break;


            case "IA":
                PageInfo = { templateUrl: "../Pages/IA/IA.html", tituloPagina: "Inteligencia Artificial", rutaPagina: "IA" };
                break;


                //DocAyuda
            case "Demo":
                PageInfo = { templateUrl: "../Pages/Demo/Demo.html", tituloPagina: "", rutaPagina: "" };
                break;
            case "DocAyuda":
                PageInfo = { templateUrl: "../Pages/Documentacion/DocAyuda.html", tituloPagina: "Documentación de Happgi", rutaPagina: "Happgi" };
                break;
            case "Documentacion":
                PageInfo = { templateUrl: "../Pages/Documentacion/Documentacion.html", tituloPagina: "Documentación de Happgi", rutaPagina: "Happgi" };
                break;

            case "LiquidacionNom":
                PageInfo = { templateUrl: "../Pages/Nomina/Movimientos/LiquidacionNom.html", tituloPagina: "Liquidación por empleado", rutaPagina: "Liquidación Empleado" };
                break;

                // Lista servicios/planes contratatos
            case "Suscripcion":
                PageInfo = { templateUrl: "../Pages/Suscripcion/Planes.html", tituloPagina: "Mis servicios", rutaPagina: "Mis servicios" };
                break;

                /**
                * POS
                */
                // Productos
            case "Cajas":
                PageInfo = { templateUrl: "../Pages/Pos/Archivos/Productos/CajasConsulta.html", tituloPagina: "Maestro de Cajas", rutaPagina: "Cajas" };
                break;
                // Movimientos
            case "MovimientosDeCaja":
                PageInfo = { templateUrl: "../Pages/Pos/Movimiento/Movimientos/MovimientosCajaConsulta.html", tituloPagina: "Movimientos de Caja", rutaPagina: "Movimientos de Caja" };
                break;
            case "PuntoDeVenta":
                $routeParams.ConsultaProd = false;
                PageInfo = { templateUrl: "../Pages/Pos/Movimiento/Movimientos/PuntoDeVenta.html", tituloPagina: "Punto de Venta", rutaPagina: "Punto de Venta" };
                break;
            case "ConsultaProductos":
                $routeParams.ConsultaProd = true;
                PageInfo = { templateUrl: "../Pages/Pos/Movimiento/Movimientos/ConsultaProductos.html", tituloPagina: "Consulta de Productos", rutaPagina: "Consulta de Productos" };
                break;
            case "DocParametro1":
                PageInfo = { templateUrl: "../Pages/General/Localizacion/DocParametro1Consulta.html", tituloPagina: "Parámetro 1", rutaPagina: "Parámetro 1" };
                break;
            case "PosParametro1":
                PageInfo = { templateUrl: "../Pages/Pos/Archivos/Productos/POSParametro1Consulta.html", tituloPagina: "Maestro de Producto Parametro1", rutaPagina: "POS Parametro1" };
                break;
            case "PosParametro2":
                PageInfo = { templateUrl: "../Pages/Pos/Archivos/Productos/POSParametro2Consulta.html", tituloPagina: "Maestro de Producto Parametro2", rutaPagina: "POS Parametro2" };
                break;

                /**
                * CRM
                */
                // Maestros CRM
            case "Areas":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/AreasConsulta.html", tituloPagina: "Areas", rutaPagina: "Areas" };
                break;
            case "EstadosCrm":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/EstadosConsulta.html", tituloPagina: "Estados", rutaPagina: "Estados" };
                break;
            case "ReferenciasCasos":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/ReferenciasConsulta.html", tituloPagina: "Referencias Casos", rutaPagina: "ReferenciasCasos" };
                break;
            case "Causas":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/CausasConsulta.html", tituloPagina: "Causas", rutaPagina: "Causas" };
                break;
            case "Fuentes":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/FuentesConsulta.html", tituloPagina: "Fuentes", rutaPagina: "Fuentes" };
                break;
            case "Resultados":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/ResultadosConsulta.html", tituloPagina: "Resultados", rutaPagina: "Resultados" };
                break;
            case "Niveles":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/NivelEventoConsulta.html", tituloPagina: "Niveles", rutaPagina: "Niveles" };
                break;
            case "TiposCasos":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/TiposEventoConsulta.html", tituloPagina: "Tipos de Casos", rutaPagina: "TiposCasos" };
                break;
            case "Versiones":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/VersionesConsulta.html", tituloPagina: "Versiones", rutaPagina: "Versiones" };
                break;
            case "Diagnosticos":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/DiagnosticosConsulta.html", tituloPagina: "Diagnosticos", rutaPagina: "Diagnosticos" };
                break;
            case "ActividadesCasos":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/ActividadesConsulta.html", tituloPagina: "Actividades", rutaPagina: "ActividadesCasos" };
                break;
            case "Proveedores":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/CompetidoresConsulta.html", tituloPagina: "Proveedores", rutaPagina: "Proveedores" };
                break;
            case "MarcasRef":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/ReferenciaMarcaConsulta.html", tituloPagina: "Marcas Referencia", rutaPagina: "MarcasRef" };
                break;
            case "LineasRef":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/ReferenciaLineaConsulta.html", tituloPagina: "Lineas Referencia", rutaPagina: "LineasRef" };
                break;
            case "Descuentos":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/DescuentosConsulta.html", tituloPagina: "Descuentos", rutaPagina: "Descuentos" };
                break;

                // Parametros CRM
            case "CrmParametro1":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/CrmParametro1Consulta.html", tituloPagina: "Parametro 1 CRM", rutaPagina: "CrmParametro1" };
                break;
            case "CrmParametro2":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/CrmParametro2Consulta.html", tituloPagina: "Parametro 2 CRM", rutaPagina: "CrmParametro2" };
                break;
            case "CrmParametro3":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/CrmParametro3Consulta.html", tituloPagina: "Parametro 3 CRM", rutaPagina: "CrmParametro3" };
                break;
            case "CrmParametro4":
                PageInfo = { templateUrl: "../Pages/Crm/Maestros/CrmParametro4Consulta.html", tituloPagina: "Parametro 4 CRM", rutaPagina: "CrmParametro4" };
                break;
                // Servicio
            case "Contratos":
                PageInfo = { templateUrl: "../Pages/Crm/Servicio/ReferenciasTerceroConsulta.html", tituloPagina: "Contratos", rutaPagina: "Contratos" };
                break;
            case "Casos":
                PageInfo = { templateUrl: "../Pages/Crm/Servicio/CasosConsulta.html", tituloPagina: "Casos", rutaPagina: "Casos" };
                break;
            case "Agenda":
                PageInfo = { templateUrl: "../Pages/Crm/Servicio/CitasConsulta.html", tituloPagina: "Agenda", rutaPagina: "Agenda" };
                break;
            case "PrioridadesEventos":
                PageInfo = { templateUrl: "../Pages/Crm/Servicio/PrioridadesEventosConsulta.html", tituloPagina: "Prioridades", rutaPagina: "PrioridadesEventos" };
                break;
                // Gestion Comercial
            case "Oportunidades":
                PageInfo = { templateUrl: "../Pages/Crm/Gestion_Comercial/OportunidadesConsulta.html", tituloPagina: "Oportunidades", rutaPagina: "Oportunidades" };
                break;
            case "GestionTerceros":
                PageInfo = { templateUrl: "../Pages/Crm/Gestion_Comercial/GestionTerceros.html", tituloPagina: "Gestión Terceros", rutaPagina: "GestionTerceros" };
                break;
                // Gestion Documental
            case "ClasesGestionDoc":
                PageInfo = { templateUrl: "../Pages/Crm/Gestion_Documental/ClasesDocConsulta.html", tituloPagina: "Clases", rutaPagina: "ClasesGestionDoc" };
                break;
            case "TiposGestionDoc":
                PageInfo = { templateUrl: "../Pages/Crm/Gestion_Documental/TiposDocConsulta.html", tituloPagina: "Tipos", rutaPagina: "TiposGestionDoc" };
                break;
                // Visor Gerencial
            case "VisorGerencial":
                PageInfo = { templateUrl: "../Pages/Crm/VisorGerencial/VisorGerencial.html", tituloPagina: "Visor Gerencial", rutaPagina: "VisorGerencial" };
                break;
                //WMS
            case "WmsGestionarDocumento":
                PageInfo = { templateUrl: "../Pages/Wms/Autorizar/WmsGestionarDocumento.html", tituloPagina: "Gestionar Documento", rutaPagina: "WmsGestionarDocumento" };
                break;
            case "WmsOrdenDeCompra":
                PageInfo = { templateUrl: "../Pages/Wms/Recepcion/WmsOrdenDeCompra.html", tituloPagina: "Orden De Compra", rutaPagina: "WmsOrdenDeCompra" };
                break;
            case "WmsUbicar":
                PageInfo = { templateUrl: "../Pages/Wms/Recepcion/WmsUbicar.html", tituloPagina: "Ubicar", rutaPagina: "WmsUbicar" };
                break;
            case "WmsPedidos":
                PageInfo = { templateUrl: "../Pages/Wms/Alistamiento/WmsPedidos.html", tituloPagina: "Pedidos", rutaPagina: "WmsPedidos" };
                break;
            case "WmsPicking":
                PageInfo = { templateUrl: "../Pages/Wms/Alistamiento/WmsPicking.html", tituloPagina: "Picking", rutaPagina: "WmsPicking" };
                break;
            default:
                //window.location.assign("Master.html");
                break;
        }

        return PageInfo;
    };

    $rootScope.CargarTabs();

    //************************************************
    var GoogleAnalytics = 'G-8Q9FGDP5NN';

    try {


        gtag('create', GoogleAnalytics, {
            'clientId': 'Autenticacion'
        });

        gtag('send', 'pageview');

        ///var pagina = self.location.href.match(/\/([^/]+)$/)[1];

        ///pagina = pagina.split('.')[0];

        gtag('send', 'event', 'Pagina Vista', 'index', 'Desarrollo');

    } catch (e) { }

    //************************************************

    $('#lblRutaPagina').text("Inicio");

    //Obtener version aplicativo
    SrvRegistro.ObtenerSinPermiso().then(function (data) {
        VersionAplicativoBD = data.Datos[0].IntVersionBd;
        VADigitos = Array.from(String(VersionAplicativoBD), Number);
        VADS1 = VADigitos[0].toString();
        VADS2 = VADigitos[1].toString();
        VADS3 = VADigitos[2].toString();
        VADS4 = VADigitos[3].toString();
        VADS5 = VADigitos[4].toString();
        VADS6 = VADigitos[5].toString();
        VADS7 = VADigitos[6].toString();
        VADS8 = VADigitos[7].toString();

        var tipoVersion = "";
        var Revision = "";

        if (VADS6 == 0) {
            tipoVersion = " Beta";
        } else if (VADS6 == 1) {
            tipoVersion = " ";
        } else if (VADS6 == 2) {
            tipoVersion = " RTM";
        }

        if (VADS7 == 0 && VADS8 == 0) {
            Revision = "";
        } else if (VADS7 == 0 && VADS8 != 0) {
            Revision = " Rev" + VADS8;
        } else if (VADS7 != 0 && VADS8 != 0) {
            Revision = " Rev" + VADS7 + VADS8;
        }

        $scope.VersionAplicativo = VADS1 + VADS2 + VADS3 + VADS4 + "." + VADS5 + tipoVersion + Revision;
    });

    SrvMenu.ObtenerMenu().then(function (Datos) {
        $scope.Menu = Datos;
        CargarDatosMaster();

        SrvAyuda.ObtenerDiccionarioAyuda().then(function (Datos) {
            sessionStorage.setItem("DiccionarioAyuda", JSON.stringify(Datos));

            //DIccionario de Ayuda
            dataSourceAyuda = new DevExpress.data.DataSource({
                store: {
                    type: "array",
                    key: "Etiqueta",
                    data: JSON.parse(sessionStorage.getItem("DiccionarioAyuda"))
                    //data: sessionStorage.getItem("DiccionarioAyuda")
                },
                pageSize: 10000
            });

            try {
                CargarManualApp(sessionStorage.getItem("AplicacionCodigo"));
            } catch (e) { }

        });
    });

    $scope.CambiarEmpresa = function CambiarEmpresa(datos_empresa) {

        var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

        var
		anyo = datos_usuario[0].IntAnoAd,
		periodo = datos_usuario[0].IntPeriodoAd,
		empresa_codigo = datos_usuario[0].IntEmpresaAd,
		modo = datos_usuario[0].IntModoCo,
		valor_letras = datos_usuario[0].StrMoneda;
        aplicacion = datos_usuario[0].Aplicacion;

        //anyo, periodo, empresa_codigo, modo, valor_letras, empresa_identificacion
        SrvUsuarios.CambioEmpresa(anyo, periodo, datos_empresa.IntIdEmpresa, modo, valor_letras, aplicacion).then(function (response) {

            try {
                if (response != null) {

                    if (response.Notificacion != null) {
                        if (response.Notificacion.Codigo == 7 || response.Notificacion.Codigo == 8) {
                            SessionStorageToken(response);
                            sessionStorage.setItem("TipoAlerta", response.Notificacion.Codigo);
                            sessionStorage.setItem("CargaAlerta", 1);
                            sessionStorage.setItem("MensajeCargaAlerta", response.Notificacion.Mensaje);
                            window.location.assign('Master.html');
                        }
                        else
                            throw new Error(response.Notificacion.Mensaje);
                    }
                    else {
                        if (response.JwtToken != null && response.JwtToken != "") {
                            SessionStorageToken(response);
                            //#!/Master.html
                            window.location.assign('Master.html');

                        } else {
                            LoadSwalRedirect('warning', 'Notificación', 'Autenticación inválida.', 'btn btn-warning', 'Aceptar', 'Autenticacion.html');
                        }
                    }

                }
            } catch (e) {
                $('#wait').hide();
                swal.fire({
                    title: 'Notificación', text: e.message, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
                });
            }

        }, function errorCallback(response) {
            $('#wait').hide();
            swal.fire({
                title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
            });
        });

    };

    $scope.CambiarAplicacion = function CambiarAplicacion(datos_app) {

        if (datos_app.Notificacion)

            SrvUsuarios.CambioModulo(datos_app.AplicacionCodigo).then(function (response) {

                // Abre una nueva pestaña
                const newWindow = window.open('../Masters/Master.html', '_blank');

                newWindow.onload = function () {
                    // Envía los datos a la nueva pestaña usando postMessage
                    newWindow.postMessage(response, '*');
                };

                try {
                    //if (response != null) {

                    //	if (response.Notificacion != null) {
                    //		if (response.Notificacion.Codigo == 7 || response.Notificacion.Codigo == 8) {
                    //			sessionStorage.setItem("AplicacionCodigo", datos_app.AplicacionCodigo)
                    //			SessionStorageToken(response);
                    //			sessionStorage.setItem("TipoAlerta", response.Notificacion.Codigo);
                    //			sessionStorage.setItem("CargaAlerta", 1);
                    //			sessionStorage.setItem("MensajeCargaAlerta", response.Notificacion.Mensaje);
                    //			window.location.assign('Master.html');
                    //		} else if (response.Notificacion.Codigo == 9) {
                    //			datos = JSON.parse(response.Notificacion.Mensaje);
                    //			UsuariosConectados(datos.Usuarios);
                    //			sessionStorage.setItem("Token", datos.respuesta_token.JwtToken);
                    //			abrirModal("modal_No_hay_Conexiones_Disponibles");
                    //		}
                    //		else
                    //			throw new Error(response.Notificacion.Mensaje);
                    //	}
                    //	else {
                    //		if (response.JwtToken != null && response.JwtToken != "") {
                    //			sessionStorage.setItem("AplicacionCodigo", datos_app.AplicacionCodigo);
                    //			SessionStorageToken(response);
                    //			//#!/Master.html
                    //			window.location.assign('Master.html');

                    //		} else {
                    //			LoadSwalRedirect('warning', 'Notificación', 'Autenticación inválida.', 'btn btn-warning', 'Aceptar', 'Autenticacion.html');
                    //		}
                    //	}

                    //}
                } catch (e) {
                    $('#wait').hide();
                    swal.fire({
                        title: 'Notificación', text: e.message, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
                    });
                }
            }, function errorCallback(response) {
                $('#wait').hide();
                swal.fire({
                    title: 'Notificación', text: response, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
                });
            });
    };

    var AlmacenUsuariosConectados = new DevExpress.data.ArrayStore({
        key: "Codigo"
    });

    function UsuariosConectados(data) {
        AlmacenUsuariosConectados = new DevExpress.data.ArrayStore({
            key: "Codigo",
            data: data
        });

        $("#Grid_Conexiones_Disponibles").dxDataGrid({
            dataSource: {
                store: AlmacenUsuariosConectados,
                reshapeOnPush: true
            },
            keyExpr: "Codigo",
            showBorders: true,
            selection: {
                mode: "single"
            },
            onSelectionChanged: function (selectedItems) {
                var data = selectedItems.selectedRowsData[0];

                $("#Btn_Descontar_Usuario").dxButton({
                    text: "Desconectar",
                    onClick: function (e) {
                        SrvUsuarios.DesconectarUsuario(data.Codigo).then(function (response) {
                            //cerrarModal("modal_No_hay_Conexiones_Disponibles");
                            swal.fire({ title: 'Notificación', text: "Usuario " + data.Usuario + " desconectado de manera correcta", type: 'sussess', buttonsStyling: false, confirmButtonClass: 'btn btn-success' });
                            AlmacenUsuariosConectados.push([{
                                type: "remove",
                                key: data.Codigo
                            }]);
                        });
                    }
                });
            },
            columns: [
			{
			    dataField: "Codigo",
			    caption: "Codigo",
			    width: "30%"
			}, {
			    caption: "Usuario",
			    dataField: "Usuario"
			}]
        });
    }

    $scope.UsuariosConectados = function () {

        var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

        SrvUsuarios.NumUsuariosConectados().then(function (response) {
            abrirModal('modal_UsuariosConectados');

            ObtenerUsuariosConectados(response.Datos);
        });
    }

    /* FESTIVOS */
    ObtenerUsuariosConectados(true)
    // Obtener información
    function ObtenerUsuariosConectados() {
        UsuariosConectados_Storage = [];

        SrvUsuarios.NumUsuariosConectados().then(function (response) {

            //AlmacenFestivos = new DevExpress.data.ArrayStore({
            //    key: "IdSeguridad",
            //    data: response
            //});

            //Cargar Grid Festivos
            $("#gridUsuariosConectados").dxDataGrid({
                dataSource: response,
                rowAlternationEnabled: true,
                showRowLines: true,
                showColumnLines: true,
                showBorders: true,
                //focusedRowEnabled: true,
                // keyExpr: "IdSeguridad",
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
                columns: [

				{
				    caption: "Modulo",
				    dataField: "Modulo",
				    dataType: "string",

				},
				{
				    caption: "Usuario",
				    dataField: "Usuario",
				    dataType: "string",

				}]
            });


        });

    }

    function CargarDatosMaster() {

        var lista_empresas = JSON.parse(sessionStorage.getItem("ListadoEmpresas"));
        var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
        var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));

        if (lista_empresas != undefined || lista_empresas != null) {
            $scope.ListadoEmpresas = lista_empresas;

            if (datos_usuario != undefined || datos_usuario != null) {
                $('#LblUsuarioNombre').text(datos_usuario[0].StrNombre);
                $('#LblUsuarioCodigo').text(datos_usuario[0].StrIdUsuario);
                $('#LblUsuarioMail').text(datos_usuario[0].StrMail);

                //***En caso de que sea erp, va a mostrar la imagen del cliente

                if (!happgi) {
                    try {
                        if (lista_empresas[0].Logo) {
                            document.getElementById('cuerpoimgCliente').src = "data:image/png;base64, " + lista_empresas[0].Logo;
                        }
                    } catch (e) {

                    }
                }

                for (var i = 0; i < lista_empresas.length; i++) {
                    if (datos_usuario[0].IntEmpresaAd == lista_empresas[i].IntIdEmpresa)
                    {
                        $('#LblEmpresaAutenticadaHappgi').text(lista_empresas[i].StrEmpresa);
                        $('#LblEmpresaAutenticada').text(lista_empresas[i].StrEmpresa);
                    }
                }
            }
        }

        if (datos_usuario != undefined || datos_usuario != null)
            sessionStorage.setItem("AplicacionCodigo", datos_usuario[0].Aplicacion);

        if (lista_modulos != undefined || lista_modulos != null) {
            $scope.ListadoAplicaciones = lista_modulos;

            var cod_app = sessionStorage.getItem("AplicacionCodigo");
            if (cod_app == null) {
                $("#IconoModulo").addClass(lista_modulos[0].AplicacionIcono);
                $('#LblAplicacionActual').text(lista_modulos[0].AplicacionDescripcion);
                CargarLogoApp(lista_modulos[0].EdicionAplicativo);
                CargarManualApp(lista_modulos[0].AplicacionCodigo);
                document.title = lista_modulos[0].AplicacionDescripcion + " / " + newPageTitle;
                $rootScope.Edicion = lista_modulos[0].EdicionAplicativo;
            }
            else {
                for (var i = 0; i < lista_modulos.length; i++) {
                    if (lista_modulos[i].AplicacionCodigo == cod_app) {
                        $("#IconoModulo").addClass(lista_modulos[i].AplicacionIcono);
                        $('#LblAplicacionActual').text(lista_modulos[i].AplicacionDescripcion);
                        CargarLogoApp(lista_modulos[i].EdicionAplicativo);
                        CargarManualApp(lista_modulos[i].AplicacionCodigo);
                        document.title = lista_modulos[i].AplicacionDescripcion + " / " + newPageTitle;
                        $rootScope.Edicion = lista_modulos[i].EdicionAplicativo;
                        break;
                    }
                }
            }
        }

        CargarAlertaNofificacion();
        if (happgi) {
            CargarAlertaPlan();
        } else {
            $('#LinkSpanAlertaPlan').hide();
        }
    };

    function CargarAlertaPlan() {

        $('#LinkSpanAlertaPlan').hide();

        $.ajax({
            url: '/Api/Licenciamiento/ValidacionLicencia?identificacion_empresa=' + sessionStorage.getItem("NitEmpresa"),
            type: 'GET',
            success: function (resp) {
                var fechaVencimientoContrato = new Date(resp.FechaVencimiento);

                const fecha_actual = new Date();

                if (fecha_actual > fechaVencimientoContrato) {

                    $('#LinkSpanAlertaPlan').show();
                    document.getElementById("SpanAlertaPlan").style.color = "red";

                    $scope.ObtenerMisServicios(true);

                } else {
                    var meses_pendientes = MesesPlanRestante(fechaVencimientoContrato);

                    if (meses_pendientes <= meses_validacion_plan) {
                        $('#LinkSpanAlertaPlan').show();
                        document.getElementById("SpanAlertaPlan").style.color = "orange";
                    }
                }

            }
        });
    }

    function CargarLogoApp(edicion_app) {

        var imgtag = document.getElementById("ImgLogoApp");

        if (edicion_app == -1) {
            imgtag.src = "../../assets/img/LogoAppBlancoLite.png";
        }
        else if (edicion_app == 1) {
            imgtag.src = "../../assets/img/LogoAppBlancoPlus.png";
        } else {
            if (edicion_app == 3) {
                imgtag.src = "../../assets/img/LogoAplicacionBlanco.png";
            } else {
                imgtag.src = "../../assets/img/LogoAppBlanco.png";
            }
        }
    }

    function CargarManualApp(codigo_app) {
        try {
            var link_manual = document.getElementById("LinkManualUsuarioApp");

            switch (codigo_app) {
                case "23":
                    link_manual.href = "https://mi.happgi.com/Manuales/ManualUsuarioHappgiAdministracion.pdf";
                    $('#link_Manual_Usuario_Menu').attr('href', 'https://mi.happgi.com/Manuales/ManualUsuarioHappgiAdministracion.pdf');
                    break;
                case "24":
                    link_manual.href = "https://mi.happgi.com/Manuales/ManualUsuarioHappgiContable.pdf";
                    $('#link_Manual_Usuario_Menu').attr('href', 'https://mi.happgi.com/Manuales/ManualUsuarioHappgiContable.pdf');
                    break;
                case "25":
                    link_manual.href = "https://mi.happgi.com/Manuales/ManualUsuarioHappgiNomina.pdf";
                    $('#link_Manual_Usuario_Menu').attr('href', 'https://mi.happgi.com/Manuales/ManualUsuarioHappgiNomina.pdf');
                    break;
                default:
                    link_manual.href = "https://mi.happgi.com/Manuales/ManualUsuarioHappgiAdministracion.pdf";
                    $('#link_Manual_Usuario_Menu').attr('href', 'https://mi.happgi.com/Manuales/ManualUsuarioHappgiAdministracion.pdf');
                    break;
            }
        } catch (e) { }
    }

    function CargarAlertaNofificacion() {
        if (sessionStorage.getItem("CargaAlerta") == 1) {
            if (sessionStorage.getItem("TipoAlerta") == 7) {

                swal.fire({
                    type: 'warning',
                    title: 'Notificación',
                    html: sessionStorage.getItem("MensajeCargaAlerta") + "<br />¿Desea Actualizar la Información?",
                    buttonsStyling: false,
                    confirmButtonClass: 'btn btn-warning',
                    confirmButtonText: 'Aceptar',
                    showCancelButton: false,
                }).then(function (result) {
                    if (result.value) {

                        $rootScope.ListaTabsMenu('2310524', 'Cambio Periodo', 'CambioPeriodo', false);

                        if (!$scope.$$phase)
                            $scope.$apply();

                    }
                });

            } else if (sessionStorage.getItem("TipoAlerta") == 8)
                LoadSwalBasic('warning', 'Notificación', sessionStorage.getItem("MensajeCargaAlerta") + "<br />Seleccione una empresa en el menú superior para continuar.", 'btn btn-warning', 'Aceptar');

            sessionStorage.removeItem("TipoAlerta");
            sessionStorage.removeItem("CargaAlerta");
            sessionStorage.removeItem("MensajeCargaAlerta");

        }
    }

    $scope.CerrarSession = function () {
        try {
            SrvUsuarios.CerrarSession().then(function (Datos) {
                sessionStorage.clear();
                window.location.assign("../../Views/Pages/Login/Autenticacion.html");
            });
        } catch (e) {
            window.location.assign("../../Views/Pages/Login/Autenticacion.html");
        }
    }

    var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));

    SrvCalendario.ConsultarEstado(datos_usuario[0].IntAnoAd, datos_usuario[0].IntPeriodoAd, datos_usuario[0].IntEmpresaAd).then(function (data) {
        Actualizar_Periodo_Master_Page(datos_usuario[0].IntPeriodoAd, datos_usuario[0].IntAnoAd, data.Datos.IntCerrado, datos_usuario[0].IntModoCo);
    });

    try {
        //Actualizar Parametros Generales Config
        $rootScope.ActualizarParametrosGeneralesConfig = function () {
            SrvParametrosGenerales.Obtener().then(function (data) {
                var d = data.Datos;
                ptro_gen_valor_decimales = d.IntDecimalesAdm;
                ptro_gen_valor_decimales_d = d.IntDecimalesAdmD;
                ptro_gen_precio_decimales = d.IntDecimalesPrecio;
                ptro_gen_cantidad_decimales = d.IntDecimalesCan;
                ptro_gen_porcentaje_decimales = d.IntDecimalesPorcentaje;
                ptro_gen_IntInventarioLote = d.IntInventarioLote;
                ptro_gen_IntInvTalla = d.IntInvTalla;
                ptro_gen_IntInvColor = d.IntInvColor;
                ptro_gen_StrNombreLote = d.StrNombreLote;
                ptro_gen_StrInvDesTalla = d.StrInvDesTalla;
                ptro_gen_StrInvDesColor = d.StrInvDesColor;
                ptro_gen_IntDecimalesNom = d.IntDecimalesNom;
                ptro_gen_StrDescSerie = d.StrDescSerie;
                ptro_gen_StrDescSerie1 = d.StrDescSerie1;
                ptro_gen_StrDescSerie2 = d.StrDescSerie2;
                ptro_gen_StrDescSerie3 = d.StrDescSerie3;


                data.Datos.Logo = '';
                data.Datos.Logo1 = '';
                data.Datos.LogoEnInformes = '';
                data.Datos.LogoSmart = '';

                sessionStorage.setItem("Valores_Defecto", JSON.stringify(data.Datos));

                if (d.Logo != undefined && d.Logo != "") {
                    $('#logo_empresa').attr("src", "data:image/png;base64, " + d.Logo);
                    $('#logo_empresa').show();
                }

            });
        }
        //Actualizar 
        $rootScope.ActualizarParametrosGeneralesConfig();

    } catch (e) { }

    function MesesPlanRestante(fecha_fin_contrato) {
        const fecha_actual = new Date();
        fecha_fin_contrato = new Date(fecha_fin_contrato);
        var months; months = (fecha_fin_contrato.getFullYear() - fecha_actual.getFullYear()) * 12;
        months -= fecha_actual.getMonth();
        months += fecha_fin_contrato.getMonth();
        months = months <= 0 ? 0 : months;

        return months;
    }

    //tipo_proceso = 0: No operación - 1: Mejoras - 2: Renovación
    var codigoPlanSeleccionado = "", datos_plan_actual = {}, tipo_proceso = 0;
    $scope.ObtenerMisServicios = function (muestra_modal) {

        planesSuscripcion = obtenerListaPlanes();

        sessionStorage.removeItem("PlanActual");
        // Obtener iten menú por medio del ID
        $.ajax({
            url: '/Api/Licenciamiento/ValidacionLicencia?identificacion_empresa=' + sessionStorage.getItem("NitEmpresa"),
            type: 'GET',
            success: function (resp) {

                if (resp) {
                    tipo_proceso = 0;

                    $scope.ListadodeServicios = resp.LicenciasRegistradas;

                    // Formatear fecha inicio contrato                    
                    const fechaInicioContrato = new Date(resp.FechaContrato);
                    let fechaIniContrato = fechaInicioContrato.toLocaleDateString('es-co', opcionesFormatoFecha);
                    $scope.MisServicios_FechaInicio = fechaIniContrato;
                    datos_plan_actual.DatInicioContrato = fechaInicioContrato;

                    // Formatear fecha vencimiento contrato                    
                    const fechaVencimientoContrato = new Date(resp.FechaVencimiento);
                    let fechaFinContrato = fechaVencimientoContrato.toLocaleDateString('es-co', opcionesFormatoFecha);
                    $scope.MisServicios_FechaVencimiento = fechaFinContrato;
                    datos_plan_actual.DatFinContrato = fechaVencimientoContrato;

                    var meses_activos = MesesPlanRestante(datos_plan_actual.DatFinContrato);
                    if (meses_activos <= meses_validacion_plan) {

                        $('#btnRenovarPlan').show();
                        $('#btnCambiarPlan').hide();

                        // Cargar botón Renovar plan
                        $("#btnRenovarPlan").dxButton({
                            text: "Renovar plan",
                            stylingMode: 'contained',
                            type: 'default',
                            onClick: function (e) {
                                tipo_proceso = 2;
                                FormularioCambioPlan(3);
                            }
                        });
                    } else {
                        $('#btnRenovarPlan').hide();
                        $('#btnCambiarPlan').show();

                        // Cargar botón Cambiar plan
                        $("#btnCambiarPlan").dxButton({
                            text: "Mejorar mi plan",
                            stylingMode: 'contained',
                            type: 'default',
                            onClick: function (e) {
                                tipo_proceso = 1;
                                FormularioCambioPlan(1);
                            }
                        });
                    }

                    $("#btnCancelarCambioPlan").dxButton({
                        text: "Cancelar",
                        onClick: function (e) {
                            FormularioCambioPlan(2);
                        }
                    });

                    $("#btnAceptarCambioPlan").dxButton({
                        visible: true,
                        text: "Continuar",
                        stylingMode: 'contained',
                        type: 'default',
                    });

                    $('#LblCantUsuariosPlan').text(resp.LicenciasRegistradas[0].NumeroAccesos);
                    datos_plan_actual.UsuariosContratados = resp.LicenciasRegistradas[0].NumeroAccesos;
                    datos_plan_actual.ModulosContratados = resp.LicenciasRegistradas;
                    datos_plan_actual.NumeroDocumento = resp.NumeroDocumento;

                    if (muestra_modal) {
                        // Abrir modal detalles plan actual
                        abrirModal('modal_MisServicios');

                        // Cargar logo y nombre plan
                        CargarLogoPlan(resp.ProductoCodigo);

                        //let planesSuscripcion = obtenerListaPlanes();

                        // Cargar lista de planes
                        $('#listaPlanes').dxLookup({
                            //dataSource: DevExpress.data.AspNet.createStore({
                            //    key: "Codigo",
                            //    loadUrl: "/api/planrecarga/consultar?id_plan=" + resp.ProductoCodigo,
                            //}),
                            searchExpr: ['nombrePlan'],
                            valueExpr: 'idPlan',
                            displayExpr: 'nombrePlan',
                            showPopupTitle: false,
                            placeholder: "Seleccionar plan",
                            useNativeScrolling: true,
                            cancelButtonText: "Cerrar",
                            dropDownOptions: {
                                hideOnOutsideClick: true,
                                showTitle: true,
                            },
                            onValueChanged: function (e) {

                                let codigoPlan = e.value;

                                if (typeof codigoPlan === "object")
                                    codigoPlan = e.value.idPlan;

                                // Obtener datos plan actual
                                let datosPlanActual = planActual(codigoPlan);
                                codigoPlanSeleccionado = datosPlanActual;

                                datos_plan_actual.PlanActual = codigoPlanSeleccionado;
                                var datos_plan_actual_session = JSON.parse(sessionStorage.getItem("PlanActual"));

                                // Cambiar texto plan
                                $("#lblplanMisServicios").text(datosPlanActual.nombrePlan);

                                // Cargar campo Módulos
                                $('#modulosPlan').dxList({
                                    //rtlEnabled: false,
                                    dataSource: new DevExpress.data.DataSource({
                                        store: new DevExpress.data.ArrayStore({
                                            key: 'AplicacionCodigo',
                                            data: codigoPlanSeleccionado.modulosPlan.detallesModulo,
                                        }),
                                    }),
                                    selectedItemKeys: null,
                                    keyExpr: 'AplicacionCodigo',
                                    displayExpr: 'AplicacionDescripcion',
                                    selectAllText: 'Todos',
                                    showSelectionControls: true,
                                    selectionMode: 'multiple',
                                    itemTemplate(data) {
                                        return $("<label style='margin-bottom: 0 !important;' id='LblModulo" + data.AplicacionCodigo + "'>" + data.AplicacionDescripcion + "</label>").append($());
                                    },
                                    onSelectionChanged() {
                                        if (tipo_proceso == 1)
                                            CalcularExcedente();
                                        else if (tipo_proceso == 2)
                                            CalculadoraPlan();
                                    },
                                });

                                var cant_usuarios = 0;
                                if (tipo_proceso == 2)
                                    cant_usuarios = datosPlanActual.usuariosPlan.numUsuarios;
                                else {
                                    if (datos_plan_actual.UsuariosContratados < codigoPlanSeleccionado.usuariosPlan.numUsuarios) {
                                        cant_usuarios = codigoPlanSeleccionado.usuariosPlan.numUsuarios;
                                    } else {
                                        cant_usuarios = datos_plan_actual.UsuariosContratados;
                                    }
                                }

                                // Cambiar cantidad de usuarios del plan
                                $('#cantUsuariosPlan').dxNumberBox({
                                    value: cant_usuarios,
                                    readOnly: (datosPlanActual.usuariosPlan.permiteAddUsuario) ? false : true,
                                    showSpinButtons: true,
                                    min: cant_usuarios,
                                    onValueChanged: function (e) {
                                        if (tipo_proceso == 1)
                                            CalcularExcedente();
                                        else if (tipo_proceso == 2)
                                            CalculadoraPlan();
                                    }
                                });

                                $("#maxUsuariosPlan").text(datosPlanActual.usuariosPlan.numUsuarios);

                                $("#lblcantidadDocumentos").text(datosPlanActual.numDocumentos);

                                if (tipo_proceso == 1) {
                                    if (datos_plan_actual_session != undefined) {
                                        SeleccionarModulos(datos_plan_actual_session.ModulosContratados);
                                    }

                                    var datos_plan_nuevo = {
                                        ModulosContratados: [],
                                        PlanActual: codigoPlanSeleccionado,
                                        UsuariosContratados: 0,
                                    };

                                    CargarValoresPlan(datos_plan_nuevo);
                                    CalcularExcedente();
                                } else if (tipo_proceso == 2)
                                    CalculadoraPlan();

                            },
                            items: planesSuscripcion,
                        });

                        $("#listaPlanes").dxLookup({ value: resp.ProductoCodigo, readOnly: true });

                        SeleccionarModulos(resp.LicenciasRegistradas);

                        // Cargar ícono Historial recargas plan
                        $('#btnHistorialRecargasPlan').dxButton({
                            icon: 'icon icon-history',
                            hint: 'Haz click para ver el historial de recargas de documentos de tu plan.',
                            onClick() {
                                //DevExpress.ui.notify('Abrir modal con Historial del plan.');

                                // Abrir modal Historial recargas de documentos de tu plan
                                abrirModal('modal_HistorialCompraPlan');

                                // Cambiar título modal
                                $("#modal_HistorialCompraPlan h5.modal-title").text("Historial recargas de documentos de tu plan");

                                // Cargar Historial recargas de documentos de tu plan
                                cargarHistoriaRecargaPlan(resp.TerceroIdentificacion);
                                //cargarHistoriaRecargaPlan(98499043);
                                //cargarHistoriaRecargaPlan('');
                            },
                        });

                        // Cargar detalles de consumo documentos del plan
                        cargarConsumoPlan(resp.TerceroIdentificacion);

                        // Invocar función para validar si contrato está vencido
                        const contratoEstaVencido = contratoVencido(resp.FechaVencimiento);

                        // Validar que el plan sea diferente al Plan 24 y no esté vencido
                        if (resp.ProductoCodigo != '1419' && !contratoEstaVencido) {
                            let paqueteDocumentos;

                            // Mostrar botón Recargar documentos
                            $("#btnRecargarDocPlan").dxButton({
                                text: "Recargar documentos",
                                stylingMode: 'contained',
                                type: 'default',
                                onClick: function (e) {
                                    // Cerrar modal Detalles plan
                                    cerrarModal('modal_MisServicios');

                                    // Abrir modal Recarga documentos
                                    abrirModal('modal_RecargaDocumento');

                                    // Cambiar texto Header modal
                                    $("#modal_RecargaDocumento h5.modal-title").text("Recargas");

                                    // Limpiar ventana Recargas
                                    limpiarRecargas();

                                    // Cargar lista de paquetes de documentos 
                                    paqueteDocumentos = $('#listaDocumentos').dxLookup({
                                        dataSource: DevExpress.data.AspNet.createStore({
                                            key: "Codigo",
                                            loadUrl: "/api/planrecarga/consultar?id_plan=" + resp.ProductoCodigo,
                                        }),
                                        //items: paquetesDocumento,
                                        searchExpr: ['cantidad'],
                                        //valueExpr: 'cantidad',
                                        //displayExpr: 'cantidad',
                                        displayExpr(item) {
                                            if (!item) {
                                                return '';
                                            }

                                            //return `${item.cantidad} ${item.LastName}`;
                                            return `${item.cantidad + ' DOCUMENTOS'}`;
                                        },
                                        showPopupTitle: false,
                                        placeholder: "Elegir paquete",
                                        useNativeScrolling: true,
                                        cancelButtonText: "Cerrar",
                                        dropDownOptions: {
                                            hideOnOutsideClick: true,
                                            showTitle: true,
                                        },
                                        onValueChanged: function (e) {

                                            // Validar si hay datos
                                            if (!e.value) {
                                                return;
                                            }

                                            // Obtener número de documentos a recargar
                                            let cantidadDocRecargar = e.value.cantidad;

                                            // Obtener valor paquete documentos sin IVA
                                            let valorPaqueteDocumentos = e.value.valor;

                                            // Obtener IVA recarga
                                            let ivaRecargaDoc = e.value.Impuesto;

                                            // Obtener valor total recarga
                                            let valorTotalRecarga = e.value.Total;

                                            // Actualizar valor recarga sin IVA
                                            $('#valorRecargaDoc').text(formatearNumeroAMoneda(valorPaqueteDocumentos));

                                            // Actualizar IVA
                                            $('#ivaRecargaDoc').text(formatearNumeroAMoneda(ivaRecargaDoc));

                                            // Actualizar valor total recarga
                                            $('#valorTotalRecarga').text(formatearNumeroAMoneda(valorTotalRecarga));

                                            // Habilitar botón Continuar
                                            $("#btnAceptarRecarga").dxButton({ disabled: false });
                                        },
                                    }).dxLookup('instance');
                                }
                            });

                            // Mostrar botón Cancelar
                            $("#btnCancelarRecarga").dxButton({
                                visible: true,
                                text: "Cancelar",
                                stylingMode: 'contained',
                                type: 'normal',
                                onClick: function (e) {
                                    // Ejecutar función para cancelar la recarga de documentos.
                                    cancelarRecargaDocPlan();
                                }
                            });

                            // Mostrar botón Continuar
                            $("#btnAceptarRecarga").dxButton({
                                visible: true,
                                disabled: true,
                                text: "Continuar",
                                stylingMode: 'contained',
                                type: 'default',
                                onClick: function (e) {
                                    // Obtener datos paquete documentos
                                    let paqueteDocumentosRecargar = paqueteDocumentos.option().value;

                                    // Abrir ventana de confirmación recarga
                                    abrirModalConfirmacionRecarga(paqueteDocumentosRecargar, fechaVencimientoContrato);
                                }
                            });
                        }

                        sessionStorage.setItem("PlanActual", JSON.stringify(datos_plan_actual));



                        FormularioCambioPlan(2);
                    }
                }
            }
        });

    };

    /** 
     * Función para consultar lista de planes.
     * @return   {Objeto} | Lista de planes en formato JSON.
     *
     * @author  Walter Rodriguez C.
     */
    function obtenerListaPlanes() {

        let lista_planes = [];

        // Obtener detalle consumo documentos plan con AJAX
        $.ajax({
            url: '/api/planes/consultar',
            dataType: 'JSON',
            async: false,
            success: function (planes) {
                // Validar que se haga obtenido datos desde servicio
                if (planes) {
                    lista_planes = planes;
                }
            },
            error: function () {
                console.log("Ocurrió un error al tratar de obtener los detalles de consumo del plan.");

                return;
            }
        });

        return lista_planes;
    }

    /** 
     * Función para obtener los datos del plan actual seleccionado
     * 
     * @param   {string}    | Código plan.
     * @return  {Array}     | Datos plan actual.
     *
     * @author  Walter Rodriguez C.
     */
    function planActual(codigoPlan) {
        let datosPlanActual = planesSuscripcion.find(plan => {
            if (plan.idPlan === codigoPlan) {
                return true;
            }
        });

        return datosPlanActual;
    }

    /** 
     * Limpiar los datos de la ventana de Recargas.
     * 
     * @author  Walter Rodriguez C.
     */
    function limpiarRecargas() {
        // Limpiar lista documentos
        $('#listaDocumentos').dxLookup({ value: null });

        // Limpiar valor recarga sin IVA
        $('#valorRecargaDoc').text("$ 0");

        // Limpiar IVA
        $('#ivaRecargaDoc').text("$ 0");

        // Limpiar valor total recarga
        $('#valorTotalRecarga').text("$ 0");
    }

    /** 
     * Función para validar si contrato está vencido.
     * @param   {Date} | fechaVencimientoContrato   - Fecha de vencimiento del contrato.
     * @return  {Bool}                              - Retorna verdadero (true) si el contrato está vencido sino falso (false).
     * 
     * @author  Walter Rodriguez C.
     */
    function contratoVencido(fechaVencimiento) {
        // Obtener fecha de vencimiento contrato
        let fechaContrato = new Date();

        fechaVencimiento = new Date(fechaVencimiento).toLocaleDateString();
        let fechaContratoFormateada = fechaVencimiento.split("/");
        fechaContrato.setFullYear(fechaContratoFormateada[2], fechaContratoFormateada[1] - 1, fechaContratoFormateada[0]);

        // Obtener fecha actual
        var fechaActual = new Date();

        // Comprar fechas para validar si contrato está vencido
        if (fechaActual >= fechaContrato) {
            return true;
        } else {
            return false;
        }
    }

    /** 
     * Función para formatear números en moneda COP.
     * @param   {Number} | precio - Valor o número al que se le dará formato de moneda COP.
     * @return  {Number} - Retorna el valor formateado en pesos colombianos.
     * 
     * @author  Walter Rodriguez C.
     */
    function formatearNumeroAMoneda(precio) {
        // Formatear valor
        return new Intl.NumberFormat('es-CO', { style: 'currency', currency: 'COP', maximumSignificantDigits: 3, }).format(precio);
    }

    /** 
     * Función para cargar historial de recargas de documentos del plan.
     * @param   {Number} | idFacturador - NIT del facturador.
     *
     * @author  Walter Rodriguez C.
     */
    function cargarHistoriaRecargaPlan(idFacturador) {

        // Instanciar objeto del grid
        HistorialRecargasPlan_Storage = [];
        AlmacenHistorialRecargasPlan = new DevExpress.data.ArrayStore({
            key: "ID",
            data: HistorialRecargasPlan_Storage
        });

        // Mostrar grid
        $('#gridHistorialRecargasPlan').dxDataGrid({
            dataSource: {
                store: AlmacenHistorialRecargasPlan,
                reshapeOnPush: true,
                pushAggregationTimeout: 100,
            },
            //keyExpr: 'ID',
            showColumnLines: true,
            showRowLines: true,
            rowAlternationEnabled: true,
            showBorders: true,
            noDataText: "Sin datos",
            paging: {
                pageSize: 10
            },
            pager: {
                showPageSizeSelector: true,
                allowedPageSizes: [10, 15, 20],
                showInfo: true
            }, onCellPrepared: function (options) {
                var fieldData = options.value,
                    fieldHtml = "";
                try {

                    if (options.column.dataField == "Valor") {
                        if (fieldData != undefined) {
                            var resultado = FormatoHgi.monto(fieldData, ptro_gen_valor_decimales);
                            options.cellElement.html(resultado);
                        }
                    }
                } catch (err) {
                }

            },
            columns: [
                // Consecutivo
                {
                    caption: "ID",
                    width: 30,
                    visible: true,
                    allowFiltering: false,
                    allowSorting: false,
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        if (!options.row.isNewRow) {
                            // Obtener consecutivo
                            consecutivoPago = (options.row.loadIndex + 1);

                            // Mostrar consecutivo
                            $('<span>' + (consecutivoPago) + '</span>').appendTo(container);
                        }
                    },
                    allowEditing: false,
                    cssClass: "centrarTextoVerticalmente"
                },
                {
                    dataField: 'FechaCompra',
                    caption: 'Fecha de compra',
                    dataType: 'date',
                    cssClass: "centrarTextoVerticalmente",
                    format: "yyyy-MM-dd",
                },
                {
                    dataField: 'FechaFin',
                    caption: 'Fecha de vencimiento',
                    dataType: 'date',
                    cssClass: "centrarTextoVerticalmente",
                    format: "yyyy-MM-dd",
                },
                {
                    dataField: 'TCompra',
                    caption: 'Comprados',
                    cssClass: "centrarTextoVerticalmente"
                },
                {
                    dataField: 'TProcesadas',
                    caption: 'Consumidos',
                    cssClass: "centrarTextoVerticalmente"
                },
                {
                    dataField: 'TDisponible',
                    caption: 'Disponibles',
                    cssClass: "centrarTextoVerticalmente"
                },
                {
                    dataField: 'Porcentaje',
                    caption: 'Estado',
                    cellTemplate: function (container, options) {
                        // Obtener porcentaje consumo
                        let porcentajeConsumoPlan = options.data.Porcentaje;

                        // Mostrar porcentaje de consumo plan
                        $('<div />').dxBullet(CrearGrafico(porcentajeConsumoPlan, 'Consumo actual ', ' %', nivelPlanes(porcentajeConsumoPlan, 1), 130)).appendTo(container);
                    },
                    cssClass: "centrarTextoVerticalmente"
                },
                {
                    dataField: 'Valor',
                    caption: 'Costo',
                    cssClass: "centrarTextoVerticalmente"
                },
            ],
        });

        // Validar que el NIT del facturador no esté vacío
        if (!idFacturador) {
            // Mostrar aviso
            //$('#detalle_plan').text('Datos de consumo del plan no disponibles.');

            return;
        }

        // Obtener historial recargas documentos plan con AJAX
        $.ajax({
            url: '/api/ObtenerPlanesHgiDocs?Facturador=' + idFacturador,
            //before:
            success: function (historialRecargasPlan) {
                console.log('historialRecargasPlan: ', historialRecargasPlan);

                // Validar que se hayan obtenido datos desde el servicio
                if (historialRecargasPlan) {
                    // Cargar datos al grid
                    historialRecargasPlan.forEach(function (d) {
                        HistorialRecargasPlan_Storage = d;
                        AlmacenHistorialRecargasPlan.push([{ type: "insert", data: HistorialRecargasPlan_Storage }]);
                    });
                }
            },
            error: function () {
                console.log("Ocurrió un error al tratar de obtener el historial de consumo del plan.");
            }
        });
    }

    /** 
     * Función para abrir modal de confirmación de recarga de documentos del plan.
     * @param   {Objeto} | paqueteDocumentos        - Datos del paquete de documentos a recargar.
     * @param   {String} | fechaVencimientoContrato - Fecha de vencimiento del contrato.
     *
     * @author  Walter Rodriguez C.
     */
    function abrirModalConfirmacionRecarga(paqueteDocumentos, fechaVencimientoContrato) {

        // Obtener valor total recarga con IVA
        valorTotalRecarga = paqueteDocumentos.Total;

        // Armar mensaje
        mensaje_alerta_recarga = "Estas a punto de recargar la siguiente cantidad de documentos a tu plan: ";

        detalle_recarga = "<br /><br /><b>DETALLE</b>";
        detalle_recarga = detalle_recarga + "<br />" + paqueteDocumentos.cantidad + " DOCUMENTOS";
        detalle_recarga = detalle_recarga + "<br />Valor: " + "$ " + FormatoHgi.monto(valorTotalRecarga);

        detalle_recarga = detalle_recarga + "<br /><br />NOTA: Esta recarga se vence el mismo día que tu plan.";
        detalle_recarga = detalle_recarga + "<br />Tu plan actual se vencerá el <b>" + fechaVencimientoContrato.toLocaleDateString('es-co', { year: "numeric", month: "long", day: "numeric" }) + "</b>.";

        mensaje_alerta_recarga = mensaje_alerta_recarga + detalle_recarga;
        mensaje_alerta_recarga = mensaje_alerta_recarga + "<br /><br />¿Deseas continuar?";

        swal.fire({
            type: 'warning',
            title: 'RECARGA DE DOCUMENTOS',
            html: mensaje_alerta_recarga,
            buttonsStyling: false,
            confirmButtonClass: 'btn btn-warning',
            confirmButtonText: 'Aceptar',
            cancelButtonText: 'Cancelar',
            cancelButtonClass: 'btn btn-default',
            showCancelButton: true,
        }).then(function (result) {

            if (result.value) {
                SrvEmpresas.ConsultarAutenticadaSinPermiso().then(function (response) {

                    var datos_recarga = {
                        TerceroIdentificacion: sessionStorage.getItem("NitEmpresa"),
                        CantidadDocumentos: paqueteDocumentos.cantidad,
                        ValorTotal: valorTotalRecarga,
                        FechaVencimiento: fechaVencimientoContrato,
                    };

                    var DatosPago = ({
                        StrClienteTipoId: response.StrTipoId,
                        StrClienteIdentificacion: response.StrNit,
                        StrClienteNombre: response.StrEmpresa,
                        StrClienteTelefono: response.StrTelefono,
                        StrClienteEmail: response.StrMail,
                        StrRutaSync: 'tic@hgi.com.co',
                        StrDescripcionPago: 'RECARGA DE DOCUMENTOS' + "<br />Cantidad Documentos: " + paqueteDocumentos.cantidad + "<br />Valor: $" + FormatoHgi.monto(valorTotalRecarga) + "<br />Fecha Vencimiento: " + fechaVencimientoContrato.toLocaleDateString('es-co', { year: "numeric", month: "long", day: "numeric" }),
                        IntValor: valorTotalRecarga,
                        recarga_docs_FE: datos_recarga
                    });

                    $http({ url: '/Api/PagosElectronicos/IniciarPagoHGIPay?completar=true&tipo_proceso=2', data: DatosPago, method: 'Post' }).then(function (response) {

                        //var datos_recarga = {
                        //    TerceroIdentificacion: sessionStorage.getItem("NitEmpresa"),
                        //    CantidadDocumentos: paqueteDocumentos.cantidad,
                        //    ValorTotal: valorTotalRecarga,
                        //    FechaVencimiento: fechaVencimientoContrato,
                        //};

                        //$http({ url: '/Api/Licenciamiento/RecargaDocsFETemporal/', data: datos_recarga, method: 'Post' }).then(function (datos) {
                        //    cerrarModal("modal_RecargaDocumento");
                        //    window.open(response.data, '_blank');
                        //});

                        //Se sustituye proceso anterior por este nuevo
                        cerrarModal("modal_RecargaDocumento");
                        window.open(response.data, '_blank');

                    }, function (response) {
                        $('#wait').hide();
                        swal.fire({
                            title: 'Notificación', text: response.data, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
                        });
                    });
                }, function errorCallback(response) {
                    $('#wait').hide();
                    swal.fire({
                        title: 'Notificación', text: response.data, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
                    });
                });
            } else {
                abrirModal('modal_MisServicios');
            }


        });
    }

    /** 
     * Función para cancelar la recarga de documentos al plan volviendo al modal con los detalles del plan.
     *
     * @author  Walter Rodriguez C.
     */
    function cancelarRecargaDocPlan() {
        // Cerrar modal Recarga documentos
        cerrarModal('modal_RecargaDocumento');

        // Abrir modal Detalles plan
        abrirModal('modal_MisServicios');
    }

    /** 
     * Función para cargar el detalle de consumo de documentos del plan.
     * @param   {Number} | idFacturador - NIT del facturador.
     *
     * @author  Walter Rodriguez C.
     */
    function cargarConsumoPlan(idFacturador) {
        // Validar que el NIT del facturador no esté vacío
        //if (!idFacturador) {
        //    // Aviso
        //    //$('#detalle_plan').text('Datos de consumo del plan no disponibles.');

        //    return;
        //}

        // Obtener detalle consumo documentos plan con AJAX
        $.ajax({
            url: '/api/ObtenerSaldoHgiDocs?Facturador=' + idFacturador,
            success: function (detalleConsumoPlan) {
                // Validar que se haga obtenido datos desde servicio
                if (detalleConsumoPlan) {
                    // Porcentaje de consumo
                    $('#porcentaje_consumo_plan').dxBullet(CrearGrafico(detalleConsumoPlan.Porcentaje, 'Consumo actual ', ' %', nivelPlanes(detalleConsumoPlan.Porcentaje, 1), 220));
                    $('#lblPorcentajeConsumo').text(detalleConsumoPlan.Porcentaje + ' %');

                    // Cantidad de documentos comprados
                    $('#lblDocComprados').text('Comprados: ' + detalleConsumoPlan.TCompra);

                    // Cantidad de documentos procesados
                    $('#lblDocProcesados').text('Consumidos: ' + detalleConsumoPlan.TProcesadas);

                    // Cantidad de documentos disponibles
                    $('#lblDocDisponibles').text('Disponibles: ' + detalleConsumoPlan.TDisponible);
                }
            },
            error: function () {
                console.log("Ocurrió un error al tratar de obtener los detalles de consumo del plan.");
            }
        });
    }

    function CrearGrafico(porcentaje, titulo, simbolo, color, ancho) {
        //Configuración de la barra de porcentaje
        var BarraPorcentaje = {
            startScaleValue: 0,
            endScaleValue: 100,
            tooltip: {
                customizeTooltip: function (arg) {
                    return {
                        text: titulo + Number(arg.target).toFixed(2) + simbolo
                    };
                },
                zIndex: 9999,
            },
            size: {
                width: ancho,
                //height: 300,
            }
        };

        return datos = $.extend({ value: 100, target: porcentaje, color: color }, BarraPorcentaje);
        //return datos = $.extend({ value: porcentaje, target: porcentaje, color: color }, BarraPorcentaje);
    }

    function nivelPlanes(nivel, tipo) {
        if (tipo == 3) {
            nivel = 100;
            color = '#5cb85c'; //Verde
        } else {
            var color = '#FE2E2E';
            if (nivel >= 71 && nivel <= 90) {
                color = '#E8BE0C';
            }

            if (nivel > 90) {
                color = '#FE2E2E';
            }

            if (nivel <= 70) {
                color = '#5cb85c';
            }
        }

        return color;
    }

    //tipo_proceso 1: Renovar plan - 2 Mejorar plan
    function ProcesoPagoPlan(datos_plan, tipo_proceso) {

        var modulos = "";

        for (var i = 0; i < datos_plan.ModulosContratados.length; i++) {
            modulos = modulos + datos_plan.ModulosContratados[i].AplicacionDescripcion;

            if (i < (datos_plan.ModulosContratados.length - 1))
                modulos = modulos + "/";
        }

        var titulo_alerta, mensaje_alerta, detalle_plan = "", valor_plan_pago = 0, descripcion_pago = "";

        if (tipo_proceso == 1) {

            valor_plan_pago = ObtenerValorPlan(datos_plan.PlanActual, datos_plan.ModulosContratados, datos_plan.UsuariosContratados);
            titulo_alerta = "RENOVACIÓN DE PLAN";
            mensaje_alerta = "Estas a punto de iniciar la renovación de tu plan.";

            detalle_plan = "<br /><br /><b>DETALLES</b><br />Edición: " + datos_plan.PlanActual.edicionPlan + "<br />Plan: " + datos_plan.PlanActual.nombrePlan + "<br />Módulos: " + modulos + "<br />Número Documentos: "
			+ datos_plan.PlanActual.numDocumentos + "<br />Número Usuarios: " + datos_plan.UsuariosContratados + "<br />Valor: $" + FormatoHgi.monto(valor_plan_pago);
        }
        else {
            var datos_plan_actual = JSON.parse(sessionStorage.getItem("PlanActual"));
            valor_plan_pago = CalcularExcedente(datos_plan);

            titulo_alerta = "MEJORAS DE PLAN";
            mensaje_alerta = "Estas a punto de realizar mejoras a tu plan, incluyendo las siguientes características:";

            detalle_plan = "<br /><br /><b>DETALLE</b>";

            if (datos_plan.PlanActual.idPlan != datos_plan_actual.PlanActual.idPlan) {
                detalle_plan = detalle_plan + "<br />Nuevo Plan: " + datos_plan.PlanActual.nombrePlan;
            }

            if (datos_plan.UsuariosContratados != datos_plan_actual.UsuariosContratados) {
                var usuarios_nuevos = datos_plan.UsuariosContratados - datos_plan_actual.UsuariosContratados;
                detalle_plan = detalle_plan + "<br />Usuarios adicionales: " + usuarios_nuevos;
            }

            if (datos_plan.ModulosContratados.length != datos_plan_actual.ModulosContratados.length) {
                detalle_plan = detalle_plan + "<br />Módulos adicionales: ";
                for (var i = 0; i < datos_plan.ModulosContratados.length; i++) {
                    var modulo_existe = false;

                    for (var e = 0; e < datos_plan_actual.ModulosContratados.length; e++) {
                        if (datos_plan.ModulosContratados[i].AplicacionCodigo == datos_plan_actual.ModulosContratados[e].AplicacionCodigo) {
                            modulo_existe = true;
                        }
                    }

                    if (modulo_existe == false) {
                        detalle_plan = detalle_plan + datos_plan.ModulosContratados[i].AplicacionDescripcion;

                        if (i < (datos_plan.ModulosContratados.length - 1))
                            detalle_plan = detalle_plan + "/";
                    }
                }
            }

            detalle_plan = detalle_plan + "<br />Valor: " + "$ " + FormatoHgi.monto(valor_plan_pago);
        }

        mensaje_alerta = mensaje_alerta + detalle_plan;

        mensaje_alerta = mensaje_alerta + "<br /><br />¿Deseas continuar?";

        descripcion_pago = descripcion_pago + " - Edición: " + datos_plan.PlanActual.edicionPlan
				+ " - Número usuarios: " + datos_plan.UsuariosContratados
				+ " - Módulos: " + modulos;

        swal.fire({
            type: 'warning',
            title: titulo_alerta,
            html: mensaje_alerta,
            buttonsStyling: false,
            confirmButtonClass: 'btn btn-warning',
            confirmButtonText: 'Aceptar',
            cancelButtonText: 'Cancelar',
            cancelButtonClass: 'btn btn-default',
            showCancelButton: true,
        }).then(function (result) {
            if (result.value) {
                SrvEmpresas.ConsultarAutenticadaSinPermiso().then(function (response) {


                    var licencias_modulos = [];

                    for (var i = 0; i < datos_plan.ModulosContratados.length; i++) {
                        var item_licenia = {
                            AplicacionCodigo: datos_plan.ModulosContratados[i].AplicacionCodigo,
                            AplicacionDescripcion: datos_plan.ModulosContratados[i].AplicacionDescripcion,
                            EdicionAplicativo: datos_plan.PlanActual.edicionCodigoPlan,
                            EdicionDescripcion: datos_plan.PlanActual.edicionPlan,
                            NumeroAccesos: datos_plan.UsuariosContratados,
                        };

                        licencias_modulos.push(item_licenia);
                    }

                    var datos_plan_actual = JSON.parse(sessionStorage.getItem("PlanActual"));

                    var fecha_vencimiento = new Date(datos_plan_actual.DatFinContrato);

                    if (tipo_proceso == 1) {
                        fecha_vencimiento = new Date(fecha_vencimiento.getFullYear() + 1, fecha_vencimiento.getMonth(), fecha_vencimiento.getDate());
                    }

                    fecha_vencimiento = fecha_vencimiento.toISOString();

                    var datos_licencia = {
                        TerceroIdentificacion: sessionStorage.getItem("NitEmpresa"),
                        ProductoCodigo: datos_plan.PlanActual.idPlan,
                        ProductoDescripcion: datos_plan.PlanActual.nombrePlan,
                        LicenciasRegistradas: licencias_modulos,
                        FechaVencimiento: fecha_vencimiento,
                    };


                    var DatosPago = ({
                        StrClienteTipoId: response.StrTipoId,
                        StrClienteIdentificacion: response.StrNit,
                        StrClienteNombre: response.StrEmpresa,
                        StrClienteTelefono: response.StrTelefono,
                        StrClienteEmail: response.StrMail,
                        StrRutaSync: 'tic@hgi.com.co',
                        StrDescripcionPago: titulo_alerta + "<br />" + detalle_plan,
                        IntValor: valor_plan_pago,
                        Respuesta_Licencia_Happgi: datos_licencia
                    });



                    $http({ url: '/Api/PagosElectronicos/IniciarPagoHGIPay?completar=true&tipo_proceso=0', data: DatosPago, method: 'Post' }).then(function (response) {


                        //$http({ url: '/Api/Licenciamiento/LicenciaTemporal/', data: datos_licencia, method: 'Post' }).then(function (datos) {
                        cerrarModal("modal_MisServicios");
                        sessionStorage.removeItem("PlanActual");

                        swal.fire({
                            type: 'warning',
                            title: titulo_alerta,
                            html: 'Para aplicar los cambios debes cerrar sesión.<br />¿Desear Continuar?',
                            buttonsStyling: false,
                            confirmButtonClass: 'btn btn-warning',
                            confirmButtonText: 'Aceptar',
                            cancelButtonText: 'Cancelar',
                            cancelButtonClass: 'btn btn-default',
                            showCancelButton: true,
                        }).then(function (result) {
                            if (result.value) {
                                $scope.CerrarSession();
                            }
                        });

                        window.open(response.data, '_blank');
                        //});
                    }, function (response) {
                        $('#wait').hide();
                        swal.fire({
                            title: 'Notificación', text: response.data, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
                        });
                    });
                }, function errorCallback(response) {
                    $('#wait').hide();
                    swal.fire({
                        title: 'Notificación', text: response.data, type: 'warning', buttonsStyling: false, confirmButtonClass: 'btn btn-warning',
                    });
                });
            } else {
                abrirModal('modal_MisServicios');
            }
        });
    }

    function CalcularExcedente() {

        var datos_plan_actual = JSON.parse(sessionStorage.getItem("PlanActual"));
        var valor_plan_pago = 0, meses_pendientes = MesesPlanRestante(datos_plan_actual.DatFinContrato);
        var plan_seleccionado = planActual($('#listaPlanes').dxLookup("instance").option().value);

        if (datos_plan_actual != undefined) {

            $('#LblUsuariosTotal').text("$ 0");
            $('#LblPlanTotal').text("$ 0");
            $('#LblPlanActual').text("");

            var modulos_plan = datos_plan_actual.PlanActual.modulosPlan.detallesModulo
            for (var i = 0; i < modulos_plan.length; i++) {
                $('#LblModuloTotal' + modulos_plan[i].AplicacionCodigo).text("$ 0");
            }

            //VALIDACIÓN PLAN NUEVO
            if (plan_seleccionado.ordenPlan < datos_plan_actual.PlanActual.ordenPlan) {

                swal.fire({
                    type: 'error',
                    title: 'Notificación',
                    html: 'Debes seleccionar un plan con características superiores al actual.',
                    buttonsStyling: false,
                    confirmButtonClass: 'btn btn-danger',
                    confirmButtonText: 'Aceptar',
                }).then(function (result) {
                    if (result.value) {
                        $('#listaPlanes').dxLookup({ value: datos_plan_actual.PlanActual.idPlan });
                        FormularioCambioPlan(1);
                    }
                });

            } else {

                if (plan_seleccionado.idPlan != datos_plan_actual.PlanActual.idPlan) {

                    var valor_plan_actual = datos_plan_actual.PlanActual.valorPlan;
                    var valor_plan_seleccionado = plan_seleccionado.valorPlan;
                    var valor_plan = (valor_plan_seleccionado - valor_plan_actual) * meses_pendientes;
                    valor_plan_pago += valor_plan;
                    $('#LblPlanTotal').text("$ " + FormatoHgi.monto(valor_plan));
                    $('#LblPlanActual').text("Plan actual: " + datos_plan_actual.PlanActual.nombrePlan);
                }

                //VALIDACIÓN USUARIOS NUEVOS
                var usuarios_contratados = $('#cantUsuariosPlan').dxNumberBox("instance").option().value;

                var cantidad_usuarios_excedente = datos_plan_actual.UsuariosContratados - datos_plan_actual.PlanActual.usuariosPlan.numUsuarios;
                var valor_excedente_usuario = ((plan_seleccionado.usuariosPlan.valorUsuarioAdd - datos_plan_actual.PlanActual.usuariosPlan.valorUsuarioAdd) * cantidad_usuarios_excedente) * meses_pendientes;
                valor_plan_pago += valor_excedente_usuario;

                var valor_usuarios = 0;

                if (usuarios_contratados > datos_plan_actual.UsuariosContratados) {

                    var usuarios_comprados = usuarios_contratados - datos_plan_actual.UsuariosContratados;

                    if (usuarios_contratados > plan_seleccionado.usuariosPlan.numUsuarios) {
                        valor_usuarios = (usuarios_comprados * plan_seleccionado.usuariosPlan.valorUsuarioAdd) * meses_pendientes
                        valor_plan_pago += valor_usuarios;
                    }
                }

                $('#LblUsuariosTotal').text("$ " + FormatoHgi.monto(valor_usuarios + valor_excedente_usuario));

                //VALIDACIÓN MODULOS NUEVOS
                var modulos_contratados = $('#modulosPlan').dxList("instance").option().selectedItems;

                for (var i = 0; i < modulos_contratados.length; i++) {
                    var modulo_existe = false;

                    for (var e = 0; e < datos_plan_actual.ModulosContratados.length; e++) {
                        if (modulos_contratados[i].AplicacionCodigo == datos_plan_actual.ModulosContratados[e].AplicacionCodigo) {
                            modulo_existe = true;
                        }
                    }

                    if (modulo_existe == false) {
                        var valor_modulo = modulos_contratados[i].valorModuloAdd * meses_pendientes;
                        valor_plan_pago += valor_modulo;
                        $('#LblModuloTotal' + modulos_contratados[i].AplicacionCodigo).text("$ " + FormatoHgi.monto(valor_modulo));
                    } else {
                        //realiza el calculo de la diferencia de valores según el plan
                        for (var o = 1; o < datos_plan_actual.PlanActual.modulosPlan.detallesModulo.length; o++) {
                            if (modulos_contratados[i].AplicacionCodigo == datos_plan_actual.PlanActual.modulosPlan.detallesModulo[o].AplicacionCodigo) {
                                var valor_excedente_modulo = (modulos_contratados[i].valorModuloAdd - datos_plan_actual.PlanActual.modulosPlan.detallesModulo[o].valorModuloAdd) * meses_pendientes;
                                $('#LblModuloTotal' + modulos_contratados[i].AplicacionCodigo).text("$ " + FormatoHgi.monto(valor_excedente_modulo));
                                valor_plan_pago += valor_excedente_modulo;
                                break;
                            }
                        }
                    }
                }

            }

            valor_plan_pago = valor_plan_pago;

            $('#LblPlanValorTotal').text("$" + FormatoHgi.monto(valor_plan_pago));


        } else {
            CalculadoraPlan();
        }

        return valor_plan_pago;
    }

    function MejorarPlan() {
        var modulos = $('#modulosPlan').dxList("instance").option().selectedItemKeys;
        var datos_plan_actual_session = JSON.parse(sessionStorage.getItem("PlanActual"));

        var continua_proceso = true;

        var valor_pago = CalcularExcedente();

        if (valor_pago == 0) {
            continua_proceso = false;
            LoadSwalBasic('error', 'Notificación', 'Debes realizar al menos una mejora para continuar.', 'btn btn-danger', 'Aceptar');
        } else if (codigoPlanSeleccionado.ordenPlan < datos_plan_actual_session.PlanActual.ordenPlan) {
            continua_proceso = false;
            $('#listaPlanes').dxLookup({ value: datos_plan_actual_session.PlanActual.idPlan });
            FormularioCambioPlan(1);
            LoadSwalBasic('error', 'Notificación', 'Debes seleccionar un plan con características superiores al actual.', 'btn btn-danger', 'Aceptar');
        } else if (modulos.length == 0) {
            continua_proceso = false;
            LoadSwalBasic('error', 'Notificación', 'Debes seleccionar al menos un módulo.', 'btn btn-danger', 'Aceptar');
        } else if (modulos.length == 1) {
            if (modulos[0] == "24") {
                continua_proceso = false;
                LoadSwalBasic('error', 'Notificación', 'Para incluir el módulo Contabilidad, debes seleccionar también el módulo Nómina Electrónica o Facturación Electrónica.', 'btn btn-danger', 'Aceptar');
            }
        } else if ($('#cantUsuariosPlan').dxNumberBox("instance").option().value < datos_plan_actual_session.UsuariosContratados) {
            continua_proceso = false;
            $('#cantUsuariosPlan').dxNumberBox({ value: datos_plan_actual_session.UsuariosContratados, });
            LoadSwalBasic('error', 'Notificación', 'El número de usuarios debe ser mayor o igual a los del plan actual.', 'btn btn-danger', 'Aceptar');
        }

        if (continua_proceso) {
            for (var e = 0; e < datos_plan_actual_session.ModulosContratados.length; e++) {

                var modulo_existe = false;

                for (var i = 0; i < modulos.length; i++) {
                    if (modulos[i] == datos_plan_actual_session.ModulosContratados[e].AplicacionCodigo) {
                        modulo_existe = true;
                        break
                    }
                }

                if (modulo_existe == false) {
                    continua_proceso = false;
                    LoadSwalBasic('error', 'Notificación', 'No se permite desasociar módulos.<br />Por favor selecciona el módulo ' + datos_plan_actual_session.ModulosContratados[e].AplicacionDescripcion + " para continuar.", 'btn btn-danger', 'Aceptar');

                    break;
                }
            }
        }

        if (continua_proceso) {

            var datos_plan_renovacion = {
                ModulosContratados: $('#modulosPlan').dxList("instance").option().selectedItems,
                PlanActual: codigoPlanSeleccionado,
                UsuariosContratados: $('#cantUsuariosPlan').dxNumberBox("instance").option().value,
            };
            ProcesoPagoPlan(datos_plan_renovacion, 2);
        }

    }

    function RenovarPlan() {
        var continua_proceso = true;
        var modulos = $('#modulosPlan').dxList("instance").option().selectedItemKeys;

        if (modulos == null || modulos.length == 0) {
            continua_proceso = false;
            LoadSwalBasic('error', 'Notificación', 'Debes seleccionar al menos un módulo.', 'btn btn-danger', 'Aceptar');
        } else if (modulos.length == 1) {
            if (modulos[0] == "24") {
                continua_proceso = false;
                LoadSwalBasic('error', 'Notificación', 'Para incluir el módulo Contabilidad, debes seleccionar también el módulo Nómina Electrónica o Facturación Electrónica.', 'btn btn-danger', 'Aceptar');
            }
        }

        if (continua_proceso) {
            var datos_plan_cambio = {
                ModulosContratados: $('#modulosPlan').dxList("instance").option().selectedItems,
                PlanActual: codigoPlanSeleccionado,
                UsuariosContratados: $('#cantUsuariosPlan').dxNumberBox("instance").option().value,
            };
            ProcesoPagoPlan(datos_plan_cambio, 1);
        }
    }

    function SeleccionarModulos(modulos) {

        var modulos_seleccion = [];

        for (var i = 0; i < modulos.length; i++) {
            modulos_seleccion.push(modulos[i].AplicacionCodigo);
        }

        $("#modulosPlan").dxList({ selectedItemKeys: modulos_seleccion });
    }

    function CargarLogoPlan(codigo_plan) {

        switch (codigo_plan) {
            case "1419":
                $('#lblplanMisServicios').text('PLAN 24');
                $('#imgMisServicios').attr("src", "../../../assets/img/happgi-lite-1.png");
                break;
            case "1415":
                $('#lblplanMisServicios').text('PLAN 100');
                $('#imgMisServicios').attr("src", "../../../assets/img/happgi-lite-1.png");
                break;
            case "1408":
                $('#lblplanMisServicios').text('PLAN 500');
                $('#imgMisServicios').attr("src", "../../../assets/img/happgi-lite-1.png");
                break;
            case "1409":
                $('#lblplanMisServicios').text('PLAN PLUS');
                $('#imgMisServicios').attr("src", "../../../assets/img/happgi-plus-1.png");
                break;
            case "0":
                $('#lblplanMisServicios').text('');
                $('#imgMisServicios').attr("src", "../../../assets/img/LogoAplicacion.png");
                break;
            default:
                $('#lblplanMisServicios').text('');
                $('#imgMisServicios').attr("src", "../../../assets/img/LogoAplicacion.png");
                break;
        }
    }

    //1: Mejorar plan - 2: Detalles Plan - 3: Renovar Plan
    function FormularioCambioPlan(cambio_plan) {

        var datos_plan = JSON.parse(sessionStorage.getItem("PlanActual"));

        try {
            CargarLogoPlan(datos_plan.PlanActual.idPlan);
        } catch (e) {

        }

        $('#LblPlanActual').text("");

        if (cambio_plan == 1) {

            $("#btnCambiarPlan").dxButton({ visible: false });
            $("#btnRenovarPlan").dxButton({ visible: false });

            $("#btnCancelarCambioPlan").dxButton({ visible: true });

            $("#btnAceptarCambioPlan").dxButton({
                visible: true,
                onClick: function (e) {
                    MejorarPlan();
                }
            });

            //Planes
            $('#pnlPlanesLabel').show();
            //Modulos
            $('#pnlModulosLabel').hide();
            $('#modulosPlan').show();
            //Usuarios								
            $('#pnlUsuariosLabel').hide();
            $('#cantUsuariosPlan').show();

            // Cambiar texto Header modal por Detalles de tu nuevo plan
            $("h5.modal-title").text("Mejoras de tu plan");

            // Habilitar edición campos
            $("#listaPlanes").dxLookup({ readOnly: false });
            $('#modulosPlan').dxList({ readOnly: false });

            $('#listaPlanes').dxLookup({ value: datos_plan.PlanActual.idPlan });
            SeleccionarModulos(datos_plan.ModulosContratados);

            // ((datos_plan_actual.UsuariosContratados < datosPlanActual.usuariosPlan.numUsuarios) ? datosPlanActual.usuariosPlan.numUsuarios : datos_plan_actual.UsuariosContratados)

            if (datos_plan.UsuariosContratados < datos_plan_actual.PlanActual.usuariosPlan.numUsuarios) {
                $('#cantUsuariosPlan').dxNumberBox({ value: datos_plan_actual.PlanActual.usuariosPlan.numUsuarios, min: datos_plan_actual.PlanActual.usuariosPlan.numUsuarios });
            } else {
                $('#cantUsuariosPlan').dxNumberBox({ value: datos_plan.UsuariosContratados, min: datos_plan_actual.PlanActual.usuariosPlan.numUsuarios });
            }

            document.getElementById('LblCantUsuariosPlan').innerHTML = "";
        }
        else if (cambio_plan == 2) {

            $('#TblPreciosPlan').hide();

            $("#btnCambiarPlan").dxButton({ visible: true });
            $("#btnRenovarPlan").dxButton({ visible: true });

            $("#btnCancelarCambioPlan").dxButton({ visible: false });
            $("#btnAceptarCambioPlan").dxButton({ visible: false });

            //Planes
            $('#pnlPlanesLabel').hide();
            $('#LblValorPlan').text("");
            $('#LblDesPlanCampo').text("Planes: ");

            //Modulos
            $('#pnlModulosLabel').show();
            $('#modulosPlan').hide();

            //Usuarios								
            $('#pnlUsuariosLabel').show();
            $('#cantUsuariosPlan').hide();
            if (datos_plan.UsuariosContratados < datos_plan_actual.PlanActual.usuariosPlan.numUsuarios) {
                document.getElementById('LblCantUsuariosPlan').innerHTML = "<span>" + datos_plan_actual.PlanActual.usuariosPlan.numUsuarios + "</span>";
            } else {
                document.getElementById('LblCantUsuariosPlan').innerHTML = "<span>" + datos_plan.UsuariosContratados + "</span>";
            }

            //Documentos
            $("#lblcantidadDocumentos").text(datos_plan.PlanActual.numDocumentos);

            // Tachar fecha contrato
            $("#modal_MisServicios #fechaContrato span").removeAttr("style");

            // Cambiar texto Header modal por Detalles de tu nuevo plan
            $("h5.modal-title").text("Detalles de tu plan actual");

            // Deshabilitar edición campos
            $("#listaPlanes").dxLookup({ readOnly: true });
            $('#modulosPlan').dxList({ readOnly: true });
        }
        else if (cambio_plan == 3) {

            $("#btnCambiarPlan").dxButton({ visible: false });
            $("#btnRenovarPlan").dxButton({ visible: false });

            $("#btnCancelarCambioPlan").dxButton({ visible: true });

            $("#btnAceptarCambioPlan").dxButton({
                visible: true,
                onClick: function (e) {
                    RenovarPlan();
                }
            });

            //Planes
            $('#pnlPlanesLabel').show();
            //Modulos
            $('#pnlModulosLabel').hide();
            $('#modulosPlan').show();
            //Usuarios								
            $('#pnlUsuariosLabel').hide();
            $('#cantUsuariosPlan').show();


            // Cambiar texto Header modal por Detalles de tu nuevo plan
            $("h5.modal-title").text("Renovación de tu plan");

            // Habilitar edición campos
            $("#listaPlanes").dxLookup({ readOnly: false });
            $('#modulosPlan').dxList({ readOnly: false });

            $('#listaPlanes').dxLookup({ value: datos_plan.PlanActual.idPlan });
            SeleccionarModulos(datos_plan.ModulosContratados);

            if (datos_plan.UsuariosContratados < datos_plan_actual.PlanActual.usuariosPlan.numUsuarios) {
                $('#cantUsuariosPlan').dxNumberBox({ value: datos_plan_actual.PlanActual.usuariosPlan.numUsuarios, min: datos_plan.PlanActual.usuariosPlan.numUsuarios });
            } else {
                $('#cantUsuariosPlan').dxNumberBox({ value: datos_plan.UsuariosContratados, min: datos_plan.PlanActual.usuariosPlan.numUsuarios });
            }


            document.getElementById('LblCantUsuariosPlan').innerHTML = "";
        }

        //Carga los Precios de cada item del plan
        if (cambio_plan == 1 || cambio_plan == 3) {
            CargarValoresPlan(datos_plan);
        }
    }

    function CargarValoresPlan(datos_plan) {
        $('#TblPreciosPlan').show();

        var precio_plan = datos_plan.PlanActual.valorPlan * meses_vigencia_plan;
        $('#LblPlanPrecio').text("$ " + FormatoHgi.monto(precio_plan));

        var total_plan = (tipo_proceso == 2) ? precio_plan : 0;
        $('#LblPlanTotal').text("$ " + FormatoHgi.monto(total_plan));

        var precio_usuarios = 0;

        if (datos_plan.PlanActual.usuariosPlan.valorUsuarioAdd > 0) {
            precio_usuarios = datos_plan.PlanActual.usuariosPlan.valorUsuarioAdd * meses_vigencia_plan;
        }

        $('#LblUsuariosPrecio').text("$ " + FormatoHgi.monto(precio_usuarios));

        if (datos_plan.UsuariosContratados < datos_plan.PlanActual.usuariosPlan.numUsuarios) {
            datos_plan.UsuariosContratados = datos_plan.PlanActual.usuariosPlan.numUsuarios;
        }
        var total_usuarios = (tipo_proceso == 2) ? (precio_usuarios * (datos_plan.UsuariosContratados - datos_plan.PlanActual.usuariosPlan.numUsuarios)) : 0;

        if (total_usuarios < 0) {
            total_usuarios = 0;
        }

        $('#LblUsuariosTotal').text("$ " + FormatoHgi.monto(total_usuarios));

        var precios_modulos = [];
        var modulos_plan = datos_plan.PlanActual.modulosPlan.detallesModulo;
        for (var i = 0; i < modulos_plan.length; i++) {

            var valor_item_existe = 0;

            if (tipo_proceso == 2 && datos_plan.ModulosContratados.length > 1) {
                var modulos = datos_plan.ModulosContratados;
                for (var e = 1; e < modulos.length; e++) {
                    valor_item_existe = 0;
                    if (modulos_plan[i].AplicacionCodigo == modulos[e].AplicacionCodigo) {
                        valor_item_existe = modulos_plan[i].valorModuloAdd * meses_vigencia_plan;
                        break;
                    }
                }
            }

            precios_item = {
                CodigoApp: modulos_plan[i].AplicacionCodigo,
                ModuloPrecio: "$ " + FormatoHgi.monto(modulos_plan[i].valorModuloAdd * meses_vigencia_plan),
                ModuloTotal: "$ " + FormatoHgi.monto(valor_item_existe),
            };

            precios_modulos.push(precios_item);
        }

        $scope.ListaModulosPrecio = precios_modulos;
        $scope.ListaModulosTotal = precios_modulos;

        if (!$scope.$$phase)
            $scope.$apply();

        var valor_plan = (tipo_proceso == 2) ? ObtenerValorPlan(datos_plan.PlanActual, datos_plan.ModulosContratados, datos_plan.UsuariosContratados) : 0;
        $('#LblPlanValorTotal').text("$ " + FormatoHgi.monto(valor_plan));

    }

    var resultadoTotalPlan = 0;
    function CalculadoraPlan() {
        var modulos_contratados = $('#modulosPlan').dxList("instance").option().selectedItems,
		usuarios_contratados = $('#cantUsuariosPlan').dxNumberBox("instance").option().value;

        var datos_plan_nuevo = {
            ModulosContratados: modulos_contratados,
            PlanActual: codigoPlanSeleccionado,
            UsuariosContratados: usuarios_contratados,
        };

        CargarValoresPlan(datos_plan_nuevo);
    }

    //obtiene los valores del plan
    function ObtenerValorPlan(datos_plan_seleccionado, modulos_contratados, usuarios_contratados, meses_plan) {

        if (meses_plan == undefined)
            meses_plan = meses_vigencia_plan;

        resultadoTotalPlan = 0;
        //Calcular valor Plan

        resultadoTotalPlan = datos_plan_seleccionado.valorPlan;
        //Calcular Valor modulo adicional

        var i = 0;
        if (modulos_contratados.length > 1) {

            modulos_contratados.forEach((element) => {
                if (i >= 1) {
                    var valor_modulo = valormodulo(datos_plan_seleccionado.modulosPlan, element);
                    if (valor_modulo != undefined)
                        resultadoTotalPlan += valor_modulo;
                }
                i++;
            });
        }

        //Calcular valor Usuario Adicional	
        var cantidadUsuarios = usuarios_contratados - datos_plan_seleccionado.usuariosPlan.numUsuarios;
        resultadoTotalPlan = resultadoTotalPlan + (cantidadUsuarios * datos_plan_seleccionado.usuariosPlan.valorUsuarioAdd);
        return resultadoTotalPlan * meses_plan;
    }
    ///En el caso de que sea happgi, es que si debe ir a consultar los planes
    if (happgi) {
        $scope.ObtenerMisServicios(false);
    }
    //Inicializamos una de las rutas de la documentacion, para que muestre mas rapidamente

    function valormodulo(modulos_plan, modulo_contratado) {

        var valor_modulo = 0;

        for (var i = 0; i < modulos_plan.detallesModulo.length; i++) {
            if (modulo_contratado.AplicacionCodigo == modulos_plan.detallesModulo[i].AplicacionCodigo) {
                valor_modulo = modulos_plan.detallesModulo[i].valorModuloAdd;
                break;
            }
        }

        return valor_modulo;
    };

	//Valida la intensidad del internet	
	setTimeout(function () {
	    try {
	        validarInternet();
	    } catch (e) {

	    }
	}, 1000);
});

///------
app.controller("homeController", function ($scope, $location, $route) {
    $('#lbltituloPagina').text("");
    $('#lblRutaPagina').text("Inicio");
});

//controlador para procesos generales
app.controller('ProcesosGeneralesController', function ProcesosGeneralesController($rootScope, $scope, $location, SrvProcesosGenerales) {

    var tipo_proceso = sessionStorage.getItem("ProcesosGenerales");
    var cod_app = sessionStorage.getItem("AplicacionCodigo");

    if (tipo_proceso != undefined && tipo_proceso != null) {

        SrvProcesosGenerales.ProcesarInvetario(tipo_proceso).then(function (data) {

            sessionStorage.removeItem("ProcesosGenerales");

            if (tipo_proceso == 0) {
                if (cod_app == "26")
                    $rootScope.ListaTabsMenu('2640311', 'Inventario', 'Procesos/Inventario', true);
                else
                    $rootScope.ListaTabsMenu('2310311', 'Inventario', 'Procesos/Inventario', true);
            }
            else {
                if (cod_app == "26")
                    $rootScope.ListaTabsMenu('26403111', 'Inventario con saldo inicial', 'Procesos/Inventarioconsaldoinicial', true);
                else
                    $rootScope.ListaTabsMenu('23103111', 'Inventario con saldo inicial', 'Procesos/Inventarioconsaldoinicial', true);
            }

            if (data != "Proceso Realizado con Exito") {
                index_validaciones_inventario = 0;
                var datos = JSON.parse(data);
                lista_validaciones_inventario = datos;
                LoadSwalMensajeValidaciones(lista_validaciones_inventario[index_validaciones_inventario]["Mensaje"]);
            } else {
                LoadSwalBasic('success', 'Notificación', 'Proceso realizado con éxito.', 'btn btn-success', 'Aceptar');
                setTimeout(function () {
                    window.location.assign('Master.html');
                }, 3000);
            }
        });
    }
});

//controlador para procesos cartera
app.controller('ProcesosCarteraController', function ProcesosCarteraController($rootScope, $scope, $location, $routeParams, SrvProcesosCartera) {

    SrvProcesosCartera.ProcesarCartera().then(function (data) {

        var cod_app = sessionStorage.getItem("AplicacionCodigo");

        if (cod_app == "26")
            $rootScope.ListaTabsMenu('2640312', 'Cartera', 'Cartera', true);
        else
            $rootScope.ListaTabsMenu('2310312', 'Cartera', 'Cartera', true);
    });

});

//controlador para procesos pedidos
app.controller('ProcesosPedidosController', function ProcesosCarteraController($rootScope, $scope, $location, $routeParams, SrvProcesosPedidos) {

    SrvProcesosPedidos.ProcesarPedidos().then(function (data) {

        var cod_app = sessionStorage.getItem("AplicacionCodigo");

        if (cod_app == "26")
            $rootScope.ListaTabsMenu('2640312', 'Cartera', 'Cartera', true);
        else
            $rootScope.ListaTabsMenu('2310313', 'Pedidos', 'Pedidos', true);
    });

});

//controlador para Actualizar Movimiento Contable
app.controller('ActualizaMovimientoController', function ActualizaMovimientoController($rootScope, $scope, $location, $routeParams, SrvActualizaMovimiento) {

    SrvActualizaMovimiento.Actualizar().then(function (data) {
        $rootScope.ListaTabsMenu('2420311', 'Actualiza Movimiento', 'ActualizaMovimiento', true);
    });

});

////Funcion para almacenar datos de google analytics
function generar_analytics(evento, adicional) {

    try {
        var lista_empresas = JSON.parse(sessionStorage.getItem("ListadoEmpresas"));
        var datos_usuario = JSON.parse(sessionStorage.getItem("DatosUsuario"));
        var lista_modulos = JSON.parse(sessionStorage.getItem("ListadoModulos"));
        var empresa = "";
        var usuario = "";
        var nombre_usuario = "";
        var correo_usuario = "";
        var id_empresa = "";
        if (lista_empresas != undefined || lista_empresas != null) {

            if (datos_usuario != undefined || datos_usuario != null) {
                nombre_usuario = datos_usuario[0].StrNombre;
                usuario = datos_usuario[0].StrIdUsuario;
                correo_usuario = datos_usuario[0].StrMail;

                for (var i = 0; i < lista_empresas.length; i++) {
                    if (datos_usuario[0].IntEmpresaAd == lista_empresas[i].IntIdEmpresa) {
                        empresa = lista_empresas[i].StrEmpresa;
                        id_empresa = lista_empresas[i].IntIdEmpresa;
                    }
                }
            }
        }

        gtag('create', GoogleAnalytics, {
            'clientId': empresa
        });

        gtag('event', evento, {
            'id_empresa': id_empresa,
            'tercero': empresa,
            'usuario': usuario,
            'nombre': nombre_usuario,
            'correo_usuario': correo_usuario,
            'adicional': adicional,
        });

    } catch (e) { }

}