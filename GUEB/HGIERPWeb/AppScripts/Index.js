/// <reference path="E:\Desarrollo\jflores\Proyectos\HGIERPWeb\Tronco3\HGIERPWeb\Views/Pages/Documentacion/DocAyuda.html" />
/// <reference path="E:\Desarrollo\jflores\Proyectos\HGIERPWeb\Tronco3\HGIERPWeb\Views/Pages/Documentacion/DocAyuda.html" />
/// <reference path="E:\Desarrollo\jzea\Proyectos\HGIERPWeb\Codigo\HGIERPWeb\Views/Pages/Contable/Procesos/ActualizaMovimiento.html" />
/// <reference path="E:\Desarrollo\nmarin\TroncoHappgiParaMergeNatalia\HGIERPWeb\Views/Pages/General/Perfiles/PerfilesConsulta.html" />
/// <reference path="E:\Desarrollo\nmarin\TroncoHappgiParaMergeNatalia\HGIERPWeb\Views/Pages/Nomina/Procesos/LiquidarPeriodoGestion.html" />
/// <reference path="E:\Desarrollo\nmarin\Proyectos\Rama Happgi\HGIERPWeb\Views/Pages/General/Terceros/VendedoresConsulta.html" />

DevExpress.config({ decimalSeparator: '.' });
DevExpress.config({ thousandsSeparator: ',' });

DevExpress.localization.locale('es');

var dataSourceAyuda = [];

UsuariosConectados_Storage = [];


var app = angular.module("app", ["AppSrvMenu", "ngRoute", "AppSrvComboTabla", "AppSrvUnidades", "AppSrvTarifasIva", "AppSrvTarifasImpto1", "AppSrvMonedas", "AppSrvUsuarios", "AppSrvDocumentos", "AppSrvProductos", "AppSrvTransacciones", "AppSrvEmpresas", "AppSrvConceptosNotasDIAN", "AppSrvConceptosDocAdicionalDIAN", "AppSrvTerceros", "AppSrvDatosFijos", "AppSrvOpcionesPorUsuario", "AppSrvRegimenTrib", "AppSrvTarifasRetenciones", "AppSrvFormasPago", "AppSrvFEResolucion", "AppSrvPSConfiguraciones", "AppSrvCalendario", "AppSrvDocumentosElectronicos", "AppSrvCiudades", "AppSrvActividadesEconomicas", "AppSrvAyuda", "AppSrvFormatosNet", "AppSrvComprobantes", "AppSrvLicenciamiento", "AppSrvConceptosPago", "AppSrvTiposTerceros", "AppSrvEntidadesFinancieras", "AppSrvTarifasCree", "AppSrvBancos", "AppSrvVendedores", "AppSrvTurnos", "AppSrvEmpleadosContratos", "AppSrvNetos", "AppSrvCalendarioNom", "AppSrvFestivos"]);

//Configuración de posibles rutas de la aplicación
app.config(function ($routeProvider) {
    $routeProvider



	.when("/Productos", {
	    templateUrl: "/Views/Pages/Administrativo/Productos/ProductosConsulta.html"
	})
	.when("/Tipos", {
	    templateUrl: "/Views/Pages/Administrativo/Productos/TiposConsulta.html"
	})

    .when("/Lineas", {
        templateUrl: "/Views/Pages/Administrativo/Productos/LineasConsulta.html"
    })

     .when("/Clases", {
         templateUrl: "/Views/Pages/Administrativo/Productos/ClasesConsulta.html"
     })

    .when("/Grupos", {
        templateUrl: "/Views/Pages/Administrativo/Productos/GruposConsulta.html"
    })
    .when("/ProductosParametro1", {
        templateUrl: "/Views/Pages/Administrativo/Productos/ProdParametro1Consulta.html"
    })
	.when("/ProductosGestion", {
	    templateUrl: "/Views/Pages/Administrativo/Productos/ProductosGestion.html"
	})
	.when("/CambioPeriodo", {
	    templateUrl: "/Views/Pages/Administracion/CambioPeriodo.html"
	})

	.when("/Demo", {
	    templateUrl: "/Views/Pages/Demo/Demo.html"
	})
	.when("/Documentacion", {
		templateUrl: "/Views/Pages/Documentacion/Documentacion.html"
	})
	.when("/", {
	    template: '<img src="../../assets/img/LogoAplicacion.png" class="img-responsive" style="width: 70%; height: 70%; margin-left: 15%; margin-right: 15%; opacity: 0.1;" />',
	    controller: 'homeController'
	})

	/*IMPUESTOS Y UNIDADES*/
	.when("/Monedas", {
	    templateUrl: "/Views/Pages/General/ImpuestosUnidades/MonedasConsulta.html"
	})
	.when("/Unidades", {
	    templateUrl: "/Views/Pages/General/ImpuestosUnidades/UnidadesConsulta.html"
	})
	.when("/Unidades_Consulta.html", {
	    templateUrl: "/Views/Pages/General/ImpuestosUnidades/UnidadesGestion.html"
	})
	.when("/TarifasIva", {
	    templateUrl: "/Views/Pages/General/ImpuestosUnidades/TarifasIvaConsulta.html"
	})
	.when("/TarifasRtFte", {
	    templateUrl: "/Views/Pages/General/ImpuestosUnidades/TarifasRetencionesConsulta.html"
	})
	.when("/TarifasImpuesto1", {
	    templateUrl: "/Views/Pages/General/ImpuestosUnidades/TarifasImpto1Consulta.html"
	})
	.when("/FormasPago", {
	    templateUrl: "/Views/Pages/General/ImpuestosUnidades/FormasPagoConsulta.html"
	})

	.when("/ConceptosPago", {
	    templateUrl: "/Views/Pages/General/ImpuestosUnidades/ConceptosPagoConsulta.html"
	})

 	.when("/EntidadesFinancieras", {
 	    templateUrl: "/Views/Pages/General/ImpuestosUnidades/EntidadesFinancierasConsulta.html"
 	})

 	.when("/TarifasCree", {
 	    templateUrl: "/Views/Pages/General/ImpuestosUnidades/TarifasCreeConsulta.html"
 	})

 	.when("/Bancos", {
 	    templateUrl: "/Views/Pages/General/ImpuestosUnidades/BancosConsulta.html"
 	})

	/*DOCUMENTOS*/
	.when("/Documentos", {
	    templateUrl: '/Views/Pages/Administrativo/Documentos/DocumentosConsulta.html'
	})
	.when("/DocumentosGestion/:IdSeguridad", {
	    templateUrl: '/Views/Pages/Administrativo/Documentos/DocumentosGestion.html'
	})
	.when("/DocumentosGestion", {
	    templateUrl: '/Views/Pages/Administrativo/Documentos/DocumentosGestion.html'
	})
	.when("/FacturaE", {
	    templateUrl: '/Views/Pages/Administrativo/Movimientos/DocumentosElectronicosConsulta.html'
	})
	.when("/AdquirienteFE", {
	    templateUrl: '/Views/Pages/Administrativo/Movimientos/DocumentosElectronicosAdquiriente.html'
	})
	.when("/DocumentosPago", {
	    templateUrl: '/Views/Pages/Administrativo/Movimientos/DocumentosPagoConsulta.html'
	})
	.when("/Causaciones", {
		templateUrl: '/Views/Pages/Administrativo/Movimientos/DocumentosCausacionesConsulta.html'
	})
	.when("/DocumentosCausacionesGestion/:IdSeguridad", {
		templateUrl: '/Views/Pages/Administrativo/Movimientos/DocumentosCausacionesGestion.html'
	})
	.when("/DocumentosCausacionesGestion", {
		templateUrl: '/Views/Pages/Administrativo/Movimientos/DocumentosCausacionesGestion.html'
	})
	

   /*MOVIMIENTOS*/
        /*HERRAMIENTAS*/

.when("/TomaFisica", {
    templateUrl: '/Views/Pages/Administrativo/Movimientos/Herramientas/TomaFisicaConsulta.html'
})


    /*UTILITARIOS*/

	.when("/Activar", {
	    templateUrl: '/Views/Pages/General/Utilitarios/ActivarDocumentos.html'
	})


	/*TRANSACCIONES*/
	.when("/Transacciones", {
	    templateUrl: '/Views/Pages/General/Transacciones/TransaccionesConsulta.html'
	})
	.when("/TransaccionesGestion/:IdSeguridad", {
	    templateUrl: '/Views/Pages/General/Transacciones/TransaccionesGestion.html'
	})
	.when("/TransaccionesGestion", {
	    templateUrl: '/Views/Pages/General/Transacciones/TransaccionesGestion.html'
	})

	/*CONFIGURACIÓN*/
	.when("/Empresas", {
	    templateUrl: '/Views/Pages/General/Configuracion/EmpresasConsulta.html'
	})
	.when("/Calendario", {
	    templateUrl: '/Views/Pages/General/Configuracion/CalendarioConsulta.html'
	})
	.when("/Formatos", {
	    templateUrl: "/Views/Pages/Administracion/FormatosConsulta.html"
	}).when("/ParametrosGenerales", {
	    templateUrl: '/Views/Pages/General/Configuracion/ParametrosGenerales.html'
	})


	/*USUARIOS Y PERMISOS*/
	.when("/Usuarios", {
	    templateUrl: '/Views/Pages/General/Usuarios/UsuariosConsulta.html'
	})

	.when("/UsuariosPermisos", {
	    templateUrl: '/Views/Pages/General/Usuarios/UsuariosPermisos.html'
	})

	/*PERFILES*/
	.when("/Perfiles", {
	    templateUrl: '/Views/Pages/General/Perfiles/PerfilesConsulta.html'
	})

	.when("/PermisosPerfil", {
	    templateUrl: '/Views/Pages/General/Perfiles/PermisosPerfilConsulta.html'
	})

	.when("/UsuariosPerfil", {
	    templateUrl: '/Views/Pages/General/Perfiles/UsuariosPerfil.html'
	})

   /*INTERFAZ*/

	.when("/Contabilidad", {
	    templateUrl: '/Views/Pages/General/Interfaz/Contabilidad.html'
	})

	.when("/Archivos", {
	    templateUrl: '/Views/Pages/General/Interfaz/Archivos.html'
	})

	.when("/Movimiento", {
	    templateUrl: '/Views/Pages/General/Interfaz/Movimiento.html'
	})

	/*LOCALIZACIÓN*/
	.when("/Ciudades", {
	    templateUrl: '/Views/Pages/General/Localizacion/CiudadesConsulta.html'
	})

   .when("/CentrosCostos", {
       templateUrl: '/Views/Pages/General/Localizacion/CentrosCostosConsulta.html'
   })

   .when("/SubCentrosCostos", {
       templateUrl: '/Views/Pages/General/Localizacion/SubCentrosCostosConsulta.html'
   })

   .when("/Bodegas", {
       templateUrl: '/Views/Pages/General/Localizacion/BodegasConsulta.html'
   })

	/*TERCEROS*/
	.when("/Terceros", {
	    templateUrl: '/Views/Pages/General/Terceros/TercerosConsulta.html'
	})
	.when("/ActividadesEconomicas", {
	    templateUrl: '/Views/Pages/General/Terceros/ActividadesEconomicasConsulta.html'
	})
	.when("/TiposTercero", {
	    templateUrl: '/Views/Pages/General/Terceros/TiposTercerosConsulta.html'
	})

    .when("/Vendedores", {
        templateUrl: '/Views/Pages/General/Terceros/VendedoresConsulta.html'
    })

	/*INFORMES ADMINISTRATIVO*/
	.when("/InformesDeDocumentos", {
	    templateUrl: '/Views/Pages/General/Informes/InformesDocumentos.html'
	})
	.when("/InformesInventario", {
	    templateUrl: '/Views/Pages/General/Informes/InformesInventarios.html'
	})
	.when("/InformesCostos", {
	    templateUrl: '/Views/Pages/General/Informes/InformesCostos.html'
	})
	.when("/InformesCartera", {
	    templateUrl: '/Views/Pages/General/Informes/InformesCartera.html'
	})
	.when("/InformesTesoreria", {
	    templateUrl: '/Views/Pages/General/Informes/InformesTesoreria.html'
	})
	.when("/InformesPedidos", {
	    templateUrl: '/Views/Pages/General/Informes/InformesPedidos.html'
	})

	/*CONTABILIDAD*/
	.when("/ConDocumentos", {
	    templateUrl: '/Views/Pages/Contable/Movimientos/ConDocumentosConsulta.html'
	})
	.when("/Comprobantes", {
	    templateUrl: '/Views/Pages/Contable/Comprobantes/ComprobantesConsulta.html'
	})
	.when("/PlanContable", {
	    templateUrl: '/Views/Pages/General/Contable/PlanContableConsulta.html'
	})
	.when("/GruposContables", {
	    templateUrl: '/Views/Pages/Contable/Procesos/GruposContablesConsulta.html'
	})
	.when("/CierreAnual", {
	    templateUrl: '/Views/Pages/Contable/Procesos/CierreAnualGestion.html'
	})
	.when("/ActualizaMovimiento", {
	    templateUrl: '/Views/Pages/Contable/Procesos/ActualizaMovimiento.html'
	})

	/*INFORMES CONTABLES*/
	.when("/InformesContables", {
	    templateUrl: '/Views/Pages/Contable/Informes/InformesContables.html'
	})
	.when("/InformesTributarios", {
	    templateUrl: '/Views/Pages/Contable/Informes/InformesTributarios.html'
	})


	.when("/Ciudades", {
	    templateUrl: '/Views/Pages/General/Localizacion/CiudadesConsulta.html'
	})
	 .when("/Barrios", {
	     templateUrl: '/Views/Pages/General/Localizacion/BarriosConsulta.html'
	 })

    .when("/Sucursales", {
        templateUrl: '/Views/Pages/General/Localizacion/SucursalesConsulta.html'
    })

   .when("/Zonas", {
       templateUrl: '/Views/Pages/General/Localizacion/ZonasConsulta.html'
   })

   .when("/Sectores", {
       templateUrl: '/Views/Pages/General/Localizacion/SectoresConsulta.html'
   })

     /* NOMINA */
	 .when("/ConceptosNomina", {
	     templateUrl: '/Views/Pages/Nomina/Configuracion/ConceptosNomConsulta.html'
	 })

	 /* NOVEDADES NÓMINA */
   .when("/Novedades/:Tipo", {
       templateUrl: '/Views/Pages/Nomina/Novedades/NovedadesConsulta.html',
   })

    /* MAESTROS NÓMINA*/
   .when("/Turnos", {
       templateUrl: '/Views/Pages/Nomina/Maestros/TurnosConsulta.html'
   })
   .when("/Empleados", {
       templateUrl: '/Views/Pages/Nomina/Maestros/EmpleadosConsulta.html'
   })

    /* CONFIGURACIÓN NÓMINA */
    .when("/CalendarioNomina", {
        templateUrl: '/Views/Pages/Nomina/Configuracion/CalendarioNomConsulta.html'
    })
	.when("/ConceptosNomina", {
	    templateUrl: '/Views/Pages/Nomina/Configuracion/ConceptosNomConsulta.html'
	})

    /* PROCESOS NÓMINA */
	.when("/LiquidacionPeriodo", {
	    templateUrl: '/Views/Pages/Nomina/Procesos/LiquidarPeriodoGestion.html'
	})

	/* INFORMES NÓMINA */
	.when("/PlanillaPago", {
	    templateUrl: '/Views/Pages/Nomina/Informes/PlanillaPago.html'
	})
	.when("/InformesNomina", {
	    templateUrl: '/Views/Pages/Nomina/Informes/InformeLiquidacion.html'
	})

	/* UTILIDADES/REGISTRO */
	.when("/Registro", {
	    templateUrl: '/Views/Pages/Utilitarios/Hgi/Registro.html'
	})

    /* HERRAMIENTAS */

        //ADMINISTRACIÓN

	.when("/NominaE", {
	    templateUrl: '/Views/Pages/Nomina/NominaE/DocumentosNominaElectronicaConsulta.html'
	})

	.when("/ParametrosAño", {
	    templateUrl: '/Views/Pages/Nomina/Herramientas/Administracion/ParametrosAnoConsulta.html'
	})
	.when("/Procesos/:Proceso", {
	    templateUrl: '/Views/Pages/General/ProcesosGenerales.html'
	})
	.when("/Procesos/:Proceso", {
	    templateUrl: '/Views/Pages/General/ProcesosGenerales.html'
	})

	.when("/Cartera", {
	    templateUrl: '/Views/Pages/General/ProcesosCartera.html'
	})

	.when("/Pedidos", {
	    templateUrl: '/Views/Pages/General/ProcesosPedidos.html'
	})

	//REPORTES
	.when("/Reportes", {
		templateUrl: '/Views/Pages/General/Reportes/Reportes.html'
	})
	.when("/ReportesConsulta", {
		templateUrl: '/Views/Pages/General/Reportes/ReportesConsulta.html'
	})

	//DocAyuda
	
	.when("/DocAyuda", {
		templateUrl: '/Views/Pages/Documentacion/DocAyuda.html'
	})
	.when("/LiquidacionNom", {
	    templateUrl: '/Views/Pages/Nomina/Movimientos/LiquidacionNom.html'
	})

	.otherwise({
	    templateUrl: '/Views'
	});



});

//Controlador principal del route
app.controller("indexController", function ($scope, $location, $route, $rootScope, $timeout, SrvMenu, SrvComboTabla, SrvUsuarios, SrvAyuda, SrvCalendario, SrvParametrosGenerales) {


    $('#lblRutaPagina').text("Inicio");

    $scope.VersionAplicativo = "2022.1";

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
        	} catch (e) {

        	}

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

                try {
                    if (response != null) {

                        if (response.Notificacion != null) {
                            if (response.Notificacion.Codigo == 7 || response.Notificacion.Codigo == 8) {
                                sessionStorage.setItem("AplicacionCodigo", datos_app.AplicacionCodigo)
                                SessionStorageToken(response);
                                sessionStorage.setItem("TipoAlerta", response.Notificacion.Codigo);
                                sessionStorage.setItem("CargaAlerta", 1);
                                sessionStorage.setItem("MensajeCargaAlerta", response.Notificacion.Mensaje);
                                window.location.assign('Master.html');
                            } else if (response.Notificacion.Codigo == 9) {
                                datos = JSON.parse(response.Notificacion.Mensaje);
                                UsuariosConectados(datos.Usuarios);
                                sessionStorage.setItem("Token", datos.respuesta_token.JwtToken);
                                abrirModal("modal_No_hay_Conexiones_Disponibles");
                            }
                            else
                                throw new Error(response.Notificacion.Mensaje);
                        }
                        else {
                            if (response.JwtToken != null && response.JwtToken != "") {
                                sessionStorage.setItem("AplicacionCodigo", datos_app.AplicacionCodigo)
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

                for (var i = 0; i < lista_empresas.length; i++) {
                    if (datos_usuario[0].IntEmpresaAd == lista_empresas[i].IntIdEmpresa)
                        $('#LblEmpresaAutenticada').text(lista_empresas[i].StrEmpresa);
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
            }
            else {
                for (var i = 0; i < lista_modulos.length; i++) {
                    if (lista_modulos[i].AplicacionCodigo == cod_app) {
                        $("#IconoModulo").addClass(lista_modulos[i].AplicacionIcono);
                        $('#LblAplicacionActual').text(lista_modulos[i].AplicacionDescripcion);
                        CargarLogoApp(lista_modulos[i].EdicionAplicativo);
                        CargarManualApp(lista_modulos[i].AplicacionCodigo);
                    }
                }
            }
        }

        CargarAlertaNofificacion();
    };

    function CargarLogoApp(edicion_app) {

        var imgtag = document.getElementById("ImgLogoApp");

        if (edicion_app == -1) {
            imgtag.src = "../../assets/img/LogoAppBlancoLite.png";
        }
        else if (edicion_app == 1) {
            imgtag.src = "../../assets/img/LogoAppBlancoPlus.png";
        } else {
            imgtag.src = "../../assets/img/LogoAppBlanco.png";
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
    	} catch (e) {

    	}
    }

    function CargarAlertaNofificacion() {
        if (sessionStorage.getItem("CargaAlerta") == 1) {
            if (sessionStorage.getItem("TipoAlerta") == 7) {
                LoadSwalRedirect('warning', 'Notificación', sessionStorage.getItem("MensajeCargaAlerta") + "<br />¿Desea Actualizar la Información?", 'btn btn-warning', 'Aceptar', 'Master.html#!/CambioPeriodo');
            } else if (sessionStorage.getItem("TipoAlerta") == 8)
                LoadSwalBasic('warning', 'Notificación', sessionStorage.getItem("MensajeCargaAlerta") + "<br />Seleccione una empresa en el menú superior para continuar.", 'btn btn-warning', 'Aceptar');

            sessionStorage.removeItem("TipoAlerta");
            sessionStorage.removeItem("CargaAlerta");
            sessionStorage.removeItem("MensajeCargaAlerta");

        }
    }

    $scope.CerrarSession = function () {
        SrvUsuarios.CerrarSession().then(function (Datos) {
            sessionStorage.clear();
            window.location.assign("../../Views/Pages/Login/Autenticacion.html");
        });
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
                ptro_gen_IntDecimalesNom = d.IntDecimalesNom;
                sessionStorage.setItem("Valores_Defecto", JSON.stringify(data.Datos));

                if (d.Logo != undefined && d.Logo != "") {
                    $('#logo_empresa').attr("src", "data:image/png;base64, " + d.Logo);
                    $('#logo_empresa').show();
                }

            });
        }
        //Actualizar 
        $rootScope.ActualizarParametrosGeneralesConfig();

    } catch (e) {

    }

});

app.controller("homeController", function ($scope, $location, $route) {
    $('#lbltituloPagina').text("");
    $('#lblRutaPagina').text("Inicio");
});

//controlador para procesos generales
app.controller('ProcesosGeneralesController', function ProcesosGeneralesController($scope, $location, $routeParams, SrvProcesosGenerales) {

    if ($routeParams.Proceso == "Inventario" || $routeParams.Proceso == "Inventarioconsaldoinicial") {

        var tipo = ($routeParams.Proceso == "Inventario") ? 0 : 1;
        SrvProcesosGenerales.ProcesarInvetario(tipo).then(function (data) {
            if (data != "Proceso Realizado con Existo") {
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
app.controller('ProcesosCarteraController', function ProcesosCarteraController($scope, $location, $routeParams, SrvProcesosCartera) {


    SrvProcesosCartera.ProcesarCartera().then(function (data) {

    });

});


//controlador para procesos pedidos
app.controller('ProcesosPedidosController', function ProcesosCarteraController($scope, $location, $routeParams, SrvProcesosPedidos) {


    SrvProcesosPedidos.ProcesarPedidos().then(function (data) {

    });

});

//controlador para Actualizar Movimiento Contable
app.controller('ActualizaMovimientoController', function ActualizaMovimientoController($scope, $location, $routeParams, SrvActualizaMovimiento) {


    SrvActualizaMovimiento.Actualizar().then(function (data) {

    });

});